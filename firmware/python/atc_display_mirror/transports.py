"""Transports: each has send(packet) and close()."""
from __future__ import annotations

import collections
import socket
import threading
import time
from typing import Callable, Optional, Tuple

from ._errors import ErrorReporter


class CallbackTransport:
    """Hands every packet to a function, for example an MQTT client's publish."""

    def __init__(self, fn: Callable[[bytes], None]) -> None:
        self._fn = fn

    def send(self, packet: bytes) -> None:
        self._fn(bytes(packet))

    def close(self) -> None:
        pass


class SerialTransport:
    """Writes whole packets to a serial port (needs the 'serial' extra: pyserial)."""

    def __init__(self, port: str, baudrate: int = 115200) -> None:
        try:
            import serial  # type: ignore
        except ImportError as ex:
            raise ImportError("SerialTransport needs pyserial: pip install atc-display-mirror[serial]") from ex
        self._serial = serial.Serial(port, baudrate)

    def send(self, packet: bytes) -> None:
        self._serial.write(bytes(packet))

    def close(self) -> None:
        self._serial.close()


class TcpTransport:
    """Sends from a thread of its own, so a slow or unreachable PC never delays the caller (the real display).

    send() puts the packet in a queue and returns at once. The sender thread connects lazily (connect timeout
    `timeout`), sends the packets in order, and reconnects once and resends when the connection was broken. After a
    failed connect, or a send that failed or timed out, it waits `retry_interval` seconds before it connects again;
    packets that come meanwhile are dropped, so mirroring picks up with fresh packets once the PC can be reached.
    When more than `max_queue` packets wait, the oldest is dropped (`dropped` counts the dropped packets).

    Errors never reach the caller: each is passed to `on_error(exception)`; without one, a warning is logged once per
    exception type (logger `atc_display_mirror`). `flush(timeout)` waits until the queue is sent; `close(timeout)`
    sends what is queued for at most `timeout` seconds, then closes the connection.
    """

    def __init__(self, host: str, port: int, timeout: float = 5.0, *, max_queue: int = 256,
                 retry_interval: float = 2.0, on_error: Optional[Callable[[BaseException], None]] = None,
                 connect: Optional[Callable[[Tuple[str, int], float], object]] = None) -> None:
        if max_queue < 1:
            raise ValueError("max_queue must be at least 1")
        self._address = (host, port)
        self._timeout = timeout
        self._retry_interval = retry_interval
        self._connect_fn = connect or (lambda address, t: socket.create_connection(address, timeout=t))
        self._errors = ErrorReporter(on_error)
        self._queue = collections.deque()
        self._max_queue = max_queue
        self._cond = threading.Condition()
        self._busy = False
        self._closing = False
        self._closed = False
        self._thread = None
        self._sock = None
        self._next_connect = 0.0
        self.dropped = 0

    def send(self, packet: bytes) -> None:
        data = bytes(packet)
        with self._cond:
            if self._closing:
                return
            if len(self._queue) >= self._max_queue:
                self._queue.popleft()
                self.dropped += 1
            self._queue.append(data)
            if self._thread is None:
                self._thread = threading.Thread(target=self._run, name="atc-display-mirror-tcp", daemon=True)
                self._thread.start()
            self._cond.notify_all()

    def flush(self, timeout: Optional[float] = None) -> bool:
        """Waits until every queued packet has been sent or dropped; False when the timeout ran out first."""
        with self._cond:
            return self._cond.wait_for(lambda: not self._queue and not self._busy, timeout)

    def close(self, timeout: float = 1.0) -> None:
        """Sends what is queued for at most `timeout` seconds, then stops the sender and closes the connection."""
        with self._cond:
            if self._closing:
                return
            self._closing = True
            thread = self._thread
            self._cond.notify_all()
        if thread is not None:
            thread.join(timeout)
        with self._cond:
            self._queue.clear()
            if thread is None or not thread.is_alive():
                self._drop()
            # else: the sender is still inside a connect or a send; it closes the socket when that returns.

    def _run(self) -> None:
        while True:
            with self._cond:
                self._cond.wait_for(lambda: self._queue or self._closing)
                if not self._queue:
                    break
                packet = self._queue.popleft()
                self._busy = True
            try:
                self._deliver(packet)
            except Exception as ex:  # the sender thread must survive anything
                self._errors.report(ex)
            finally:
                with self._cond:
                    self._busy = False
                    self._cond.notify_all()
        with self._cond:
            self._drop()

    def _deliver(self, data: bytes) -> None:
        if self._sock is None and not self._try_connect():
            self._count_dropped()
            return
        try:
            self._sock.sendall(data)
            return
        except (BrokenPipeError, ConnectionResetError, ConnectionAbortedError):
            self._drop()  # the PC closed the connection: connect again once and resend
        except OSError as ex:  # e.g. a send that timed out on a stalled connection
            self._fail(ex)
            return
        if not self._try_connect():
            self._count_dropped()
            return
        try:
            self._sock.sendall(data)
        except OSError as ex:
            self._fail(ex)

    def _try_connect(self) -> bool:
        if time.monotonic() < self._next_connect:
            return False
        try:
            self._sock = self._connect_fn(self._address, self._timeout)
            return True
        except OSError as ex:
            self._next_connect = time.monotonic() + self._retry_interval
            self._errors.report(ex)
            return False

    def _fail(self, ex: BaseException) -> None:
        self._drop()
        self._next_connect = time.monotonic() + self._retry_interval
        self._count_dropped()
        self._errors.report(ex)

    def _count_dropped(self) -> None:
        with self._cond:
            self.dropped += 1

    def _drop(self) -> None:
        if self._sock is not None:
            try:
                self._sock.close()
            except OSError:
                pass
        self._sock = None


class UdpTransport:
    """One packet per datagram. The host is resolved with getaddrinfo (IPv4 or IPv6)."""

    MAX_DATAGRAM = 65507
    # Read by Mirror.send_color_rectangle to split a rectangle into datagrams.
    max_packet = MAX_DATAGRAM

    def __init__(self, host: str, port: int) -> None:
        family, socktype, proto, _, address = socket.getaddrinfo(host, port, type=socket.SOCK_DGRAM)[0]
        self._address = address
        self._sock = socket.socket(family, socktype, proto)

    def send(self, packet: bytes) -> None:
        data = bytes(packet)
        if len(data) > self.MAX_DATAGRAM:
            raise ValueError("a packet of %d bytes does not fit in one UDP datagram (max %d); "
                             "use TCP (TcpTransport) or serial (SerialTransport) for large frames" % (len(data), self.MAX_DATAGRAM))
        self._sock.sendto(data, self._address)

    def close(self) -> None:
        self._sock.close()
