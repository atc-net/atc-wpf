# atc-display-mirror

The Raspberry Pi side of display mirroring. It sends what a program draws on a display (or the picture itself) to the
Atc.Wpf.Displays controls over serial, TCP, UDP or MQTT. Wire format: [DisplayMirrorProtocol](../../docs/Displays/DisplayMirrorProtocol.md).

## Install

```bash
pip install -e "firmware/python"              # no runtime dependencies
pip install -e "firmware/python[serial]"      # pyserial, for SerialTransport
pip install -e "firmware/python[image]"       # Pillow, for send_image
pip install -e "firmware/python[smbus]"       # smbus2, for the I2C tee
pip install -e "firmware/python[test]"        # pytest + Pillow
```

Python 3.9 or newer. pyserial, Pillow, smbus2 and paho-mqtt are imported only where they are used.

## Transports

```python
from atc_display_mirror import Mirror, SerialTransport, TcpTransport, UdpTransport, CallbackTransport

Mirror(SerialTransport("/dev/ttyUSB0", 115200))   # writes whole packets
Mirror(TcpTransport("pc.local", 5555))            # sends from a thread of its own; see "Error handling" below
Mirror(UdpTransport("pc.local", 5556))            # one packet per datagram
Mirror(CallbackTransport(lambda p: client.publish("display/0", p)))   # MQTT via paho, see examples/mqtt_paho.py
```

## luma.oled

`MirroredSerialInterface` wraps a luma serial interface. Every `command(...)` and `data(...)` is sent as Commands and Data
for the display id, then passed to the real interface.

```python
serial = MirroredSerialInterface(i2c(port=1, address=0x3C), mirror, display_id=0)
device = ssd1306(serial)
```

See `examples/oled_luma_frame.py`.

## smbus tee

`MirroredSMBus(bus, mirror, {0x3C: 0})` forwards `write_byte`, `write_byte_data`, `write_i2c_block_data` and the write
messages of `i2c_rdwr` for mapped addresses as I2cWrite (address, then the bytes after the address byte), then calls the real
bus. See `examples/smbus_tee.py`.

## Error handling and ordering

The wrappers (`MirroredSMBus`, `MirroredSerialInterface`) call the real bus or interface first and mirror afterwards, so a
dead link never breaks the real display. With `TcpTransport` it never delays it either: `send` only puts the packet in a
queue, and a thread of its own connects and sends. While the PC can't be reached, the sender tries to connect once every
`retry_interval` seconds (default 2) and drops the packets in between; when more than `max_queue` packets (default 256)
wait, the oldest is dropped. `dropped` counts them, `flush(timeout)` waits until the queue is sent, and `close(timeout=1.0)`
sends what is queued for at most that long; the sender is a daemon thread, so close or flush before the program
ends. Serial writes and UDP datagrams are sent by the caller's thread.

An exception of the mirror or its transport is caught and passed to the optional `on_error(exception)` callback; without
one, a warning is logged once per exception type (logger `atc_display_mirror`). An error of the real bus propagates as
usual and that write is not mirrored. Calling `Mirror` directly raises as normal, except for `TcpTransport`, whose link
errors go to its own `on_error`.

```python
bus = MirroredSMBus(SMBus(1), mirror, {0x3C: 0}, on_error=lambda ex: print("mirror:", ex))
```

`UdpTransport` rejects packets over 65,507 bytes (use TCP or serial for large frames, or `send_color_rectangle` for a
colour frame).
`TcpTransport(host, port, timeout=5.0, *, max_queue=256, retry_interval=2.0, on_error=None)`: `timeout` is the connect and
send timeout; its errors go to its own `on_error` (called on the sender thread), or are logged once per type.
`MirroredSMBus` also mirrors `write_word_data` (little-endian) and `write_block_data` (register, count, bytes) and works in a `with` block.

## Pillow frames

```python
mirror.send_image(0, image, DisplayKind.MONO_OLED)      # pages: byte page * width + x, bit y % 8, lit when >= 128
mirror.send_image(1, image, DisplayKind.COLOR_PANEL)    # RGB565 big-endian
```

## Colour rectangles

`send_color_rectangle` sends only the part of a colour frame that changed, as ColorRectangle packets: the place, the size
and the rectangle's RGB565 pixels, high byte first, rows top to bottom. The receiver keeps the rest of the picture.

```python
mirror.send_color_rectangle(1, x, y, width, height, rgb565_be)                    # split to fit the transport
mirror.send_color_rectangle(1, x, y, width, height, rgb565_be, max_packet=1460)   # or a limit of your own
```

A rectangle goes out in as many packets as it takes to keep each within `max_packet` bytes: bands of whole rows, or pieces
of one row when a row alone is too large. Without `max_packet` the transport's own limit is used (`UdpTransport`: one
datagram); serial, TCP and callback transports send the whole rectangle as one packet. `split_color_rectangle(width,
height, max_packet)` gives the pieces as `(x, y, width, height)` inside the rectangle. Send a whole frame
(`send_color_frame`) now and then, so a receiver that starts later gets the rest of the picture.

## E-paper

Planes are in the panel's native (portrait) orientation, rows padded to whole bytes, the most significant bit is the
leftmost pixel, with the SSD1680 RAM polarity: black plane (RAM 0x24) 0 = black, 1 = white; red plane (RAM 0x26) 1 = red,
0 = no red. In `send_image` a pixel with luminance below 128 is black (black image) or red (red image). A GxEPD2_3C
colour buffer is 0 = red: invert the red plane (`bytes(~b & 0xFF for b in red)`) before sending it; Adafruit_EPD buffers
go out unchanged.

The width is the buffer's, not the glass's: the 2.13" panels (122 x 250 visible) are sent **128 x 250** (16 bytes per
row; columns 122 to 127 are padding, as in GxEPD2 and Adafruit_EPD), the 2.9" panels 128 x 296. Show a 2.13" panel with
`PixelColumns = 128` and `VisibleColumns = 122` on the `EPaperDisplay`.

```python
mirror.send_image(2, black_image, DisplayKind.EPAPER, red_image=red_image, partial=False)
mirror.send_epaper_frame(2, 128, 296, black_plane, red_plane, partial=True)   # raw planes
```

## Tests

```bash
python -m pytest firmware/python
```

The golden vectors in `firmware/protocol/test-vectors.json` are checked byte for byte.
