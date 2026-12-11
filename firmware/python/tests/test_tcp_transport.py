"""TcpTransport sends from a thread of its own: a slow or unreachable PC never delays the caller (the real display)."""
import socket
import threading
import time

from atc_display_mirror.i2c import MirroredSMBus
from atc_display_mirror.mirror import Mirror
from atc_display_mirror.transports import TcpTransport
import pytest


class RecordingSocket:
    def __init__(self, fail_first_send=None):
        self.sent = []
        self.closed = False
        self._fail = fail_first_send

    def sendall(self, data):
        if self._fail is not None:
            ex, self._fail = self._fail, None
            raise ex
        self.sent.append(bytes(data))

    def close(self):
        self.closed = True


class Connector:
    """A connect function for TcpTransport(connect=...): hands out the given sockets, or raises, and counts calls."""

    def __init__(self, *results, hold=None):
        self.results = list(results)
        self.calls = 0
        self.entered = threading.Event()
        self.hold = hold  # an Event the connect waits for, to play an unreachable host

    def __call__(self, address, timeout):
        self.calls += 1
        self.entered.set()
        if self.hold is not None:
            self.hold.wait(5)
        result = self.results.pop(0) if len(self.results) > 1 else self.results[0]
        if isinstance(result, BaseException):
            raise result
        return result


def test_send_returns_at_once_while_the_connect_hangs():
    hold = threading.Event()
    sock = RecordingSocket()
    t = TcpTransport("pc", 5555, connect=Connector(sock, hold=hold))
    try:
        started = time.monotonic()
        for i in range(20):
            t.send(bytes([i]))
        assert time.monotonic() - started < 0.5
    finally:
        hold.set()
        t.close()


def test_a_wrapper_over_an_unreachable_pc_does_not_delay_the_real_bus():
    class Bus:
        def __init__(self):
            self.writes = 0

        def write_byte_data(self, a, r, v):
            self.writes += 1

    hold = threading.Event()
    bus = Bus()
    t = TcpTransport("pc", 5555, connect=Connector(OSError("unreachable"), hold=hold))
    b = MirroredSMBus(bus, Mirror(t), {0x3C: 0})
    try:
        started = time.monotonic()
        for _ in range(50):
            b.write_byte_data(0x3C, 0x40, 0xFF)
        assert time.monotonic() - started < 0.5
        assert bus.writes == 50
    finally:
        hold.set()
        t.close()


def test_packets_go_out_in_order():
    sock = RecordingSocket()
    t = TcpTransport("pc", 5555, connect=Connector(sock))
    packets = [bytes([i % 256]) * (1 + i % 7) for i in range(200)]
    for p in packets:
        t.send(p)
    assert t.flush(5)
    assert sock.sent == packets
    t.close()


def test_the_oldest_packet_is_dropped_when_the_queue_is_full():
    hold = threading.Event()
    sock = RecordingSocket()
    connector = Connector(sock, hold=hold)
    t = TcpTransport("pc", 5555, connect=connector, max_queue=3)
    t.send(b"1")
    assert connector.entered.wait(2)  # the sender thread took packet 1 and is connecting
    for p in (b"2", b"3", b"4", b"5"):
        t.send(p)
    hold.set()
    assert t.flush(5)
    assert sock.sent == [b"1", b"3", b"4", b"5"]
    assert t.dropped == 1
    t.close()


def test_a_failed_connect_waits_the_retry_interval_and_drops_packets_meanwhile():
    errors = []
    connector = Connector(OSError("unreachable"))
    t = TcpTransport("pc", 5555, connect=connector, retry_interval=60, on_error=errors.append)
    for i in range(30):
        t.send(bytes([i]))
    assert t.flush(5)
    assert connector.calls == 1
    assert t.dropped == 30
    assert len(errors) == 1 and isinstance(errors[0], OSError)
    t.close()


def test_it_connects_again_after_the_retry_interval():
    sock = RecordingSocket()
    connector = Connector(OSError("not yet"), sock)
    t = TcpTransport("pc", 5555, connect=connector, retry_interval=0.05, on_error=lambda ex: None)
    t.send(b"lost")
    assert t.flush(5)
    time.sleep(0.1)
    t.send(b"sent")
    assert t.flush(5)
    assert sock.sent == [b"sent"]
    assert connector.calls == 2
    t.close()


@pytest.mark.parametrize("error", [BrokenPipeError, ConnectionResetError, ConnectionAbortedError])
def test_a_broken_connection_is_reconnected_once_and_the_packet_resent(error):
    broken = RecordingSocket(fail_first_send=error())
    fresh = RecordingSocket()
    t = TcpTransport("pc", 5555, connect=Connector(broken, fresh))
    t.send(b"again")
    assert t.flush(5)
    assert broken.closed
    assert fresh.sent == [b"again"]
    t.close()


def test_a_send_that_times_out_drops_the_connection_and_reports_it():
    errors = []
    stalled = RecordingSocket(fail_first_send=socket.timeout("timed out"))
    t = TcpTransport("pc", 5555, connect=Connector(stalled), retry_interval=60, on_error=errors.append)
    t.send(b"x")
    assert t.flush(5)
    assert stalled.closed
    assert len(errors) == 1
    t.close()


def test_close_sends_what_is_queued_and_closes_the_socket():
    hold = threading.Event()
    sock = RecordingSocket()
    connector = Connector(sock, hold=hold)
    t = TcpTransport("pc", 5555, connect=connector)
    t.send(b"a")
    assert connector.entered.wait(2)
    t.send(b"b")
    hold.set()
    t.close()
    assert sock.sent == [b"a", b"b"]
    assert sock.closed


def test_send_after_close_is_ignored():
    sock = RecordingSocket()
    t = TcpTransport("pc", 5555, connect=Connector(sock))
    t.close()
    t.send(b"late")
    assert sock.sent == []


def test_over_a_real_socket():
    srv = socket.socket()
    srv.bind(("127.0.0.1", 0))
    srv.listen(1)
    srv.settimeout(5)
    t = TcpTransport("127.0.0.1", srv.getsockname()[1])
    t.send(b"hello ")
    t.send(b"world")
    conn, _ = srv.accept()
    conn.settimeout(5)
    assert t.flush(5)
    got = b""
    while len(got) < 11:
        got += conn.recv(64)
    assert got == b"hello world"
    t.close()
    conn.close()
    srv.close()
