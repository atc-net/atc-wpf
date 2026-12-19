"""ColorRectangle: a part of a colour frame, and its split into packets that each fit one datagram."""
import json
import pathlib
import struct

import pytest

from atc_display_mirror import protocol
from atc_display_mirror.mirror import Mirror
from atc_display_mirror.protocol import MessageType, crc16
from atc_display_mirror.transports import UdpTransport
from tests.conftest import Recorder

VECTORS = json.loads(
    (pathlib.Path(__file__).resolve().parents[2] / "protocol" / "test-vectors.json").read_text(encoding="utf-8"))
BY_NAME = {v["name"]: v for v in VECTORS["vectors"]}


def _decode(packet):
    """Checks one ColorRectangle packet and returns (x, y, width, height, pixels)."""
    assert packet[:3] == b"\xa7\xc0\x01" and packet[4] == MessageType.COLOR_RECTANGLE
    assert struct.unpack_from("<I", packet, 6)[0] == len(packet) - 12
    assert struct.unpack_from("<H", packet, len(packet) - 2)[0] == crc16(packet[2:-2])
    x, y, w, h = struct.unpack_from("<HHHH", packet, 10)
    pixels = packet[18:-2]
    assert len(pixels) == w * h * 2
    return x, y, w, h, pixels


def _paint(packets, frame_width, frame_height):
    """Applies the packets to a blank frame of 2-byte pixels, as a receiver does."""
    frame = bytearray(frame_width * frame_height * 2)
    for p in packets:
        x, y, w, h, pixels = _decode(p)
        for row in range(h):
            start = ((y + row) * frame_width + x) * 2
            frame[start:start + w * 2] = pixels[row * w * 2:(row + 1) * w * 2]
    return bytes(frame)


def _place(pixels, x, y, w, h, frame_width, frame_height):
    """The frame a receiver should end with: the rectangle's pixels at (x, y) in a blank frame."""
    frame = bytearray(frame_width * frame_height * 2)
    for row in range(h):
        start = ((y + row) * frame_width + x) * 2
        frame[start:start + w * 2] = pixels[row * w * 2:(row + 1) * w * 2]
    return bytes(frame)


def _pattern(count):
    """Pixel bytes that differ from their neighbours, so a piece in the wrong place shows."""
    return bytes((i * 7 + 3) & 0xFF for i in range(count * 2))


def test_the_payload_matches_the_vector():
    assert protocol.color_rectangle_payload(1, 2, 2, 1, bytes.fromhex("f80007e0")).hex() == \
        BY_NAME["color-rectangle-2x1-at-1-2"]["payloadHex"]


def test_a_rectangle_has_the_frame_cap():
    assert MessageType.COLOR_RECTANGLE == 0x13
    assert protocol.max_payload(MessageType.COLOR_RECTANGLE) == protocol.MAX_FRAME_PAYLOAD
    protocol.encode_packet(0, MessageType.COLOR_RECTANGLE, bytes(65537))


def test_the_payload_checks_its_arguments():
    with pytest.raises(ValueError):
        protocol.color_rectangle_payload(-1, 0, 1, 1, b"\x00\x00")
    with pytest.raises(ValueError):
        protocol.color_rectangle_payload(0, 65536, 1, 1, b"\x00\x00")
    with pytest.raises(ValueError):
        protocol.color_rectangle_payload(0, 0, 0, 1, b"")
    with pytest.raises(ValueError):
        protocol.color_rectangle_payload(0, 0, 2, 2, bytes(7))


def test_the_mirror_sends_the_vector():
    rec = Recorder()
    Mirror(rec).send_color_rectangle(1, 1, 2, 2, 1, bytes.fromhex("f80007e0"))
    assert [p.hex() for p in rec.packets] == [BY_NAME["color-rectangle-2x1-at-1-2"]["packetHex"]]


def test_without_a_limit_a_rectangle_is_one_packet():
    rec = Recorder()
    Mirror(rec).send_color_rectangle(0, 0, 0, 320, 240, _pattern(320 * 240))
    assert len(rec.packets) == 1


def test_a_flush_area_is_split_into_packets_of_whole_rows_that_fit_an_esp32_datagram():
    rec = Recorder()
    pixels = _pattern(320 * 240)

    # 1,460 bytes leave 720 pixels after the 20 bytes of header, x, y, size and CRC: 2 rows of 320.
    Mirror(rec).send_color_rectangle(0, 0, 0, 320, 240, pixels, max_packet=1460)

    assert len(rec.packets) == 120
    assert all(len(p) <= 1460 for p in rec.packets)
    assert [_decode(p)[:4] for p in rec.packets[:2]] == [(0, 0, 320, 2), (0, 2, 320, 2)]
    assert _paint(rec.packets, 320, 240) == pixels


def test_the_last_band_holds_the_rows_that_are_left():
    rec = Recorder()
    pixels = _pattern(10 * 7)
    Mirror(rec).send_color_rectangle(0, 3, 4, 10, 7, pixels, max_packet=20 + 2 * 30)
    assert [_decode(p)[:4] for p in rec.packets] == [(3, 4, 10, 3), (3, 7, 10, 3), (3, 10, 10, 1)]
    assert _paint(rec.packets, 20, 20) == _place(pixels, 3, 4, 10, 7, 20, 20)


def test_a_row_wider_than_a_packet_is_split_into_pieces_of_the_row():
    rec = Recorder()
    pixels = _pattern(30 * 3)
    Mirror(rec).send_color_rectangle(0, 5, 7, 30, 3, pixels, max_packet=20 + 2 * 12)
    assert [_decode(p)[:4] for p in rec.packets[:4]] == [(5, 7, 12, 1), (17, 7, 12, 1), (29, 7, 6, 1), (5, 8, 12, 1)]
    assert len(rec.packets) == 9
    assert _paint(rec.packets, 40, 10) == _place(pixels, 5, 7, 30, 3, 40, 10)


def test_a_transport_with_a_packet_limit_sets_the_default():
    class Limited(Recorder):
        max_packet = 1000

    rec = Limited()
    Mirror(rec).send_color_rectangle(0, 0, 0, 100, 100, _pattern(100 * 100))
    assert all(len(p) <= 1000 for p in rec.packets)
    assert len(rec.packets) == 25
    assert UdpTransport.max_packet == UdpTransport.MAX_DATAGRAM


def test_a_limit_too_small_for_one_pixel_is_refused():
    with pytest.raises(ValueError):
        Mirror(Recorder()).send_color_rectangle(0, 0, 0, 1, 1, b"\x00\x00", max_packet=21)
