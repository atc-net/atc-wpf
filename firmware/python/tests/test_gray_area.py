"""GrayArea: a part (or the whole) of a greyscale frame as 4-bit levels, and its split into packets that fit a datagram."""
import json
import pathlib
import struct

import pytest

from atc_display_mirror import Chip, DisplayKind, protocol
from atc_display_mirror.mirror import Mirror
from atc_display_mirror.protocol import MessageType, crc16
from tests.conftest import Recorder

VECTORS = json.loads(
    (pathlib.Path(__file__).resolve().parents[2] / "protocol" / "test-vectors.json").read_text(encoding="utf-8"))
BY_NAME = {v["name"]: v for v in VECTORS["vectors"]}


def _decode(packet):
    """Checks one GrayArea packet and returns (x, y, width, height, levels)."""
    assert packet[:3] == b"\xa7\xc0\x01" and packet[4] == MessageType.GRAY_AREA
    assert struct.unpack_from("<I", packet, 6)[0] == len(packet) - 12
    assert struct.unpack_from("<H", packet, len(packet) - 2)[0] == crc16(packet[2:-2])
    x, y, w, h = struct.unpack_from("<HHHH", packet, 10)
    levels = packet[18:-2]
    assert len(levels) == ((w + 1) // 2) * h
    return x, y, w, h, levels


def _unpack(levels, w, h):
    """One level per pixel from packed rows (left pixel in the high nibble, rows padded to whole bytes)."""
    row_bytes = (w + 1) // 2
    return [[(levels[r * row_bytes + c // 2] >> (4 if c % 2 == 0 else 0)) & 0x0F for c in range(w)] for r in range(h)]


def _paint(packets, frame_width, frame_height):
    """Applies the packets to a dark frame, as a receiver does; returns one level per pixel."""
    frame = [[0] * frame_width for _ in range(frame_height)]
    for p in packets:
        x, y, w, h, levels = _decode(p)
        for r, row in enumerate(_unpack(levels, w, h)):
            frame[y + r][x:x + w] = row
    return frame


def _pattern(w, h):
    """Packed levels that differ from their neighbours, so a piece in the wrong place shows."""
    row_bytes = (w + 1) // 2
    data = bytearray(row_bytes * h)
    for r in range(h):
        for c in range(w):
            level = (c * 7 + r * 3 + 1) & 0x0F
            data[r * row_bytes + c // 2] |= level << 4 if c % 2 == 0 else level
    return bytes(data)


def test_the_payload_matches_the_vector():
    assert protocol.gray_area_payload(1, 0, 3, 2, bytes.fromhex("f8100a50")).hex() == \
        BY_NAME["gray-area-3x2-at-1-0"]["payloadHex"]


def test_the_describe_of_a_grey_oled_matches_the_vector():
    assert protocol.describe_payload(DisplayKind.GRAY_OLED, Chip.SSD1322, 256, 64, "OLED").hex() == \
        BY_NAME["describe-gray-oled-256x64-ssd1322"]["payloadHex"]
    assert Chip.SSD1322 == 0x14 and Chip.SSD1327 == 0x15 and DisplayKind.GRAY_OLED == 8


def test_an_area_has_the_frame_cap():
    assert MessageType.GRAY_AREA == 0x14
    assert protocol.max_payload(MessageType.GRAY_AREA) == protocol.MAX_FRAME_PAYLOAD
    protocol.encode_packet(0, MessageType.GRAY_AREA, bytes(65537))


def test_the_payload_checks_its_arguments():
    with pytest.raises(ValueError):
        protocol.gray_area_payload(-1, 0, 1, 1, b"\x00")
    with pytest.raises(ValueError):
        protocol.gray_area_payload(0, 65536, 1, 1, b"\x00")
    with pytest.raises(ValueError):
        protocol.gray_area_payload(0, 0, 0, 1, b"")
    with pytest.raises(ValueError):
        protocol.gray_area_payload(0, 0, 3, 2, bytes(3))


def test_the_mirror_sends_the_vector():
    rec = Recorder()
    Mirror(rec).send_gray_area(5, 1, 0, 3, 2, bytes.fromhex("f8100a50"))
    assert [p.hex() for p in rec.packets] == [BY_NAME["gray-area-3x2-at-1-0"]["packetHex"]]


def test_without_a_limit_an_area_is_one_packet():
    rec = Recorder()
    Mirror(rec).send_gray_area(0, 0, 0, 256, 128, _pattern(256, 128))
    assert len(rec.packets) == 1


def test_a_frame_is_split_into_packets_of_whole_rows_that_fit_an_esp32_datagram():
    rec = Recorder()
    levels = _pattern(256, 64)

    # 1,460 bytes leave 1,440 bytes after the 20 bytes of header, x, y, size and CRC: 11 rows of 128 bytes.
    Mirror(rec).send_gray_area(0, 0, 0, 256, 64, levels, max_packet=1460)

    assert all(len(p) <= 1460 for p in rec.packets)
    assert [_decode(p)[:4] for p in rec.packets[:2]] == [(0, 0, 256, 11), (0, 11, 256, 11)]
    assert _decode(rec.packets[-1])[:4] == (0, 55, 256, 9)
    assert _paint(rec.packets, 256, 64) == _unpack(levels, 256, 64)


def test_a_row_wider_than_a_packet_is_split_into_pieces_that_start_on_a_whole_byte():
    rec = Recorder()
    levels = _pattern(41, 2)

    # 20 + 8 bytes hold 16 pixels: pieces of 16, 16 and 9 pixels per row, each starting on an even column.
    Mirror(rec).send_gray_area(0, 2, 3, 41, 2, levels, max_packet=28)

    assert [_decode(p)[:4] for p in rec.packets] == [
        (2, 3, 16, 1), (18, 3, 16, 1), (34, 3, 9, 1),
        (2, 4, 16, 1), (18, 4, 16, 1), (34, 4, 9, 1)]
    painted = _paint(rec.packets, 50, 10)
    expected = _unpack(levels, 41, 2)
    assert [row[2:43] for row in painted[3:5]] == expected


def test_a_limit_without_room_for_two_pixels_is_refused():
    with pytest.raises(ValueError):
        protocol.split_gray_area(4, 4, 20)


def test_an_image_is_sent_as_a_whole_grey_frame():
    pil = pytest.importorskip("PIL.Image")
    img = pil.new("L", (3, 2), 0)
    img.putpixel((0, 0), 255)
    img.putpixel((1, 0), 128)
    img.putpixel((2, 1), 17)
    rec = Recorder()

    Mirror(rec).send_image(4, img, DisplayKind.GRAY_OLED)

    x, y, w, h, levels = _decode(rec.packets[0])
    assert (x, y, w, h) == (0, 0, 3, 2)
    assert levels.hex() == "f800" "0010"
