"""Wire codec of the display mirroring protocol (version 1). See docs/Displays/DisplayMirrorProtocol.md."""
from __future__ import annotations

import binascii
import struct
from enum import IntEnum
from typing import List, Tuple

MAGIC = b"\xa7\xc0"
VERSION = 1
MAX_SMALL_PAYLOAD = 65536
MAX_FRAME_PAYLOAD = 4194304
# Bytes a ColorRectangle or GrayArea packet adds to its pixels: header, CRC, then x, y, width and height.
RECTANGLE_OVERHEAD = 12 + 8


class MessageType(IntEnum):
    DESCRIBE = 0x01
    MONO_FRAME = 0x10
    COLOR_FRAME = 0x11
    EPAPER_FRAME = 0x12
    COLOR_RECTANGLE = 0x13
    GRAY_AREA = 0x14
    COMMANDS = 0x20
    DATA = 0x21
    I2C_WRITE = 0x22
    RESET = 0x23
    LATCH = 0x24


class DisplayKind(IntEnum):
    CHARACTER_LCD = 1
    MONO_OLED = 2
    COLOR_PANEL = 3
    EPAPER = 4
    LED_MATRIX = 5
    SEVEN_SEGMENT = 6
    GRAPHIC_LCD = 7
    GRAY_OLED = 8


class Chip(IntEnum):
    UNKNOWN = 0x00
    HD44780 = 0x01
    SSD1306 = 0x10
    SSD1309 = 0x11
    SH1106 = 0x12
    SH1107 = 0x13
    SSD1322 = 0x14
    SSD1327 = 0x15
    ST7735 = 0x20
    ST7789 = 0x21
    ILI9341 = 0x22
    SSD1331 = 0x23
    SSD1351 = 0x24
    GC9A01 = 0x25
    ST7796 = 0x26
    ILI9488 = 0x27
    SSD1680 = 0x30
    MAX7219 = 0x40
    ST7920 = 0x50


def crc16(data: bytes) -> int:
    """CRC-16/CCITT-FALSE (poly 0x1021, init 0xFFFF)."""
    return binascii.crc_hqx(bytes(data), 0xFFFF)


def max_payload(msg_type: int) -> int:
    """Default payload cap of a message type."""
    if msg_type in (MessageType.MONO_FRAME, MessageType.COLOR_FRAME, MessageType.EPAPER_FRAME,
                    MessageType.COLOR_RECTANGLE, MessageType.GRAY_AREA):
        return MAX_FRAME_PAYLOAD
    return MAX_SMALL_PAYLOAD


def encode_packet(display_id: int, msg_type: int, payload: bytes, flags: int = 0) -> bytes:
    """Builds one packet: magic, header, payload, little-endian CRC over header bytes 2..9 and the payload."""
    if not 0 <= display_id <= 255:
        raise ValueError("display_id must be 0..255")
    if not 0 <= flags <= 255:
        raise ValueError("flags must be 0..255")
    if not 0 <= int(msg_type) <= 255:
        raise ValueError("msg_type must be 0..255")
    payload = bytes(payload)
    cap = max_payload(msg_type)
    if len(payload) > cap:
        raise ValueError("payload of %d bytes is over the cap of %d" % (len(payload), cap))
    body = struct.pack("<BBBBI", VERSION, display_id, int(msg_type), flags, len(payload))
    return MAGIC + body + payload + struct.pack("<H", crc16(body + payload))


def _check_dim(value: int, name: str) -> None:
    if not 1 <= value <= 65535:
        raise ValueError("%s must be 1..65535" % name)


def mono_frame_payload(width: int, height: int, pages: bytes) -> bytes:
    """u16 width, u16 height, then width x ceil(height / 8) controller page bytes."""
    _check_dim(width, "width")
    _check_dim(height, "height")
    pages = bytes(pages)
    expected = width * ((height + 7) // 8)
    if len(pages) != expected:
        raise ValueError("pages must be %d bytes, got %d" % (expected, len(pages)))
    return struct.pack("<HH", width, height) + pages


def color_frame_payload(width: int, height: int, rgb565_be: bytes) -> bytes:
    """u16 width, u16 height, then width x height x 2 bytes of big-endian RGB565."""
    _check_dim(width, "width")
    _check_dim(height, "height")
    pixels = bytes(rgb565_be)
    expected = width * height * 2
    if len(pixels) != expected:
        raise ValueError("pixels must be %d bytes, got %d" % (expected, len(pixels)))
    return struct.pack("<HH", width, height) + pixels


def color_rectangle_payload(x: int, y: int, width: int, height: int, rgb565_be: bytes) -> bytes:
    """u16 x, u16 y, u16 width, u16 height, then width x height x 2 bytes of big-endian RGB565.

    The receiver replaces those pixels of its colour frame and leaves the rest of the picture as it is."""
    for v, n in ((x, "x"), (y, "y")):
        if not 0 <= v <= 65535:
            raise ValueError("%s must be 0..65535" % n)
    _check_dim(width, "width")
    _check_dim(height, "height")
    pixels = bytes(rgb565_be)
    expected = width * height * 2
    if len(pixels) != expected:
        raise ValueError("pixels must be %d bytes, got %d" % (expected, len(pixels)))
    return struct.pack("<HHHH", x, y, width, height) + pixels


def split_color_rectangle(width: int, height: int, max_packet: int) -> List[Tuple[int, int, int, int]]:
    """Splits a width x height rectangle into pieces whose ColorRectangle packets are at most max_packet bytes.

    Returns (x, y, width, height) of each piece, relative to the rectangle, in the order to send them: bands of
    whole rows, or, when one row alone does not fit, pieces of one row from left to right. The pixels of a piece
    are the bytes from ((y * width) + x) * 2, piece width x piece height x 2 of them."""
    _check_dim(width, "width")
    _check_dim(height, "height")
    max_pixels = min((max_packet - RECTANGLE_OVERHEAD) // 2, (MAX_FRAME_PAYLOAD - 8) // 2)
    if max_pixels < 1:
        raise ValueError("max_packet must leave room for one pixel: at least %d bytes" % (RECTANGLE_OVERHEAD + 2))
    rows = max_pixels // width
    if rows >= 1:
        return [(0, y, width, min(rows, height - y)) for y in range(0, height, rows)]
    return [(x, y, min(max_pixels, width - x), 1) for y in range(height) for x in range(0, width, max_pixels)]


def gray_area_payload(x: int, y: int, width: int, height: int, levels: bytes) -> bytes:
    """u16 x, u16 y, u16 width, u16 height, then ceil(width / 2) x height bytes of 4-bit levels (0 dark to 15 full).

    Two pixels per byte, the left one in the high nibble, each row padded to a whole byte. The receiver replaces
    those pixels of its greyscale frame and leaves the rest as it is; an area at (0, 0) of the frame's size is the
    whole frame."""
    for v, n in ((x, "x"), (y, "y")):
        if not 0 <= v <= 65535:
            raise ValueError("%s must be 0..65535" % n)
    _check_dim(width, "width")
    _check_dim(height, "height")
    levels = bytes(levels)
    expected = ((width + 1) // 2) * height
    if len(levels) != expected:
        raise ValueError("levels must be %d bytes, got %d" % (expected, len(levels)))
    return struct.pack("<HHHH", x, y, width, height) + levels


def split_gray_area(width: int, height: int, max_packet: int) -> List[Tuple[int, int, int, int]]:
    """Splits a width x height area into pieces whose GrayArea packets are at most max_packet bytes.

    Returns (x, y, width, height) of each piece, relative to the area, in the order to send them: bands of whole
    rows, or, when one row alone does not fit, pieces of one row from left to right that each start on an even
    column, so a piece's levels are whole bytes of the row: from y * ceil(width / 2) + x / 2, ceil(piece width / 2)
    x piece height of them."""
    _check_dim(width, "width")
    _check_dim(height, "height")
    max_bytes = min(max_packet - RECTANGLE_OVERHEAD, MAX_FRAME_PAYLOAD - 8)
    if max_bytes < 1:
        raise ValueError("max_packet must leave room for two pixels: at least %d bytes" % (RECTANGLE_OVERHEAD + 1))
    row_bytes = (width + 1) // 2
    rows = max_bytes // row_bytes
    if rows >= 1:
        return [(0, y, width, min(rows, height - y)) for y in range(0, height, rows)]
    max_pixels = max_bytes * 2
    return [(x, y, min(max_pixels, width - x), 1) for y in range(height) for x in range(0, width, max_pixels)]


def epaper_frame_payload(width: int, height: int, black: bytes, red: bytes = b"", partial: bool = False) -> bytes:
    """u16 width, u16 height, plane count, black plane, [red plane], refresh kind (0 full, 1 partial).

    Each plane is ceil(width / 8) x height bytes, MSB = leftmost pixel; SSD1680 RAM polarity
    (black plane: 0 = black, 1 = white; red plane: 1 = red, 0 = no red)."""
    _check_dim(width, "width")
    _check_dim(height, "height")
    black = bytes(black)
    red = bytes(red) if red else b""
    expected = ((width + 7) // 8) * height
    if len(black) != expected:
        raise ValueError("black plane must be %d bytes, got %d" % (expected, len(black)))
    if red and len(red) != expected:
        raise ValueError("red plane must be %d bytes, got %d" % (expected, len(red)))
    return (struct.pack("<HHB", width, height, 2 if red else 1) + black + red
            + bytes((1 if partial else 0,)))


def describe_payload(kind: int, chip: int, width: int, height: int, name: str = "") -> bytes:
    """kind, chip, u16 width, u16 height, UTF-8 name."""
    for v, n in ((kind, "kind"), (chip, "chip")):
        if not 0 <= int(v) <= 255:
            raise ValueError("%s must be 0..255" % n)
    for v, n in ((width, "width"), (height, "height")):
        if not 0 <= v <= 65535:
            raise ValueError("%s must be 0..65535" % n)
    return struct.pack("<BBHH", int(kind), int(chip), width, height) + name.encode("utf-8")
