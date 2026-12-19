# 🖥️ GrayscaleOledDisplay

A greyscale graphic OLED module with 16 levels (SSD1322 up to 256 x 64 on the common modules, SSD1327 up to 128 x 128) drawn pixel by pixel, so a desktop app can mirror the display of an ESP32 or Raspberry Pi project exactly.

## 🔍 Overview

`GrayscaleOledDisplay` draws the common 3.12" 256 x 64 SSD1322 modules and the 1.5" 128 x 128 and 1.12" 96 x 96 SSD1327 modules: the black panel, each pixel at one of 16 levels of the lit colour (white, blue, yellow or green), and an optional bezel. Level 0 is dark, level 15 full brightness, and the contrast the device sends dims the whole picture as on the real panel.

The control shows a `GrayscaleFrameBuffer`, one level (0 to 15) per pixel and the display state (on/off, inverted, contrast). Its packed form is the one the chips and the libraries use: two pixels per byte, the left one in the high nibble, each row padded to a whole byte. You can drive it in two ways:

- **Whole frames or parts of them** - send the 4-bit frame buffer of the device (Adafruit_SSD1327's `getBuffer()`) as a GrayArea packet, or load it with `GrayscaleFrameBuffer.LoadFrame` / `LoadArea`.
- **Emulator** - feed the exact bytes your firmware sends to the chip to an `Ssd1322Controller` or `Ssd1327Controller` (SPI: commands and data; I2C through an `Ssd1306I2cDecoder`).

## 📍 Namespace

```csharp
using Atc.Wpf.Displays;
```

In XAML the control is in the `atc` namespace: `xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"`.

## 🚀 Usage

### Modules in XAML

```xml
<!-- The default: a 3.12" 256 x 64 SSD1322 module in white -->
<atc:GrayscaleOledDisplay Buffer="{Binding Buffer}" />

<!-- A 1.5" 128 x 128 SSD1327 module -->
<atc:GrayscaleOledDisplay PixelColumns="128" PixelRows="128" Buffer="{Binding Buffer}" />

<!-- A yellow 256 x 64 module, without bezel -->
<atc:GrayscaleOledDisplay Color="Yellow" ShowBezel="False" Buffer="{Binding Buffer}" />
```

### Whole frames from a device

A 256 x 64 frame is 8,192 bytes and a 128 x 128 frame 8,192 bytes (two pixels per byte). Send it as a GrayArea packet of the [display mirroring protocol](../../docs/Displays/DisplayMirrorProtocol.md): an area at (0, 0) of the frame's size is the whole frame, and a smaller area replaces only its own pixels. With the Arduino library (Adafruit_SSD1327, whose 4-bit buffer has this layout):

```cpp
#include <Adafruit_SSD1327.h>
#include <AtcDisplayMirror.h>

Adafruit_SSD1327 display(128, 128, &Wire, -1);
AtcDisplayMirror mirror;

void setup() {
  Serial.begin(921600);
  display.begin(0x3D);
  mirror.begin(Serial);
}

void loop() {
  display.clearDisplay();
  display.fillCircle(64, 64, 40, 8);              // level 8 of 15
  display.display();
  mirror.sendGrayArea(0, 0, 0, 128, 128, display.getBuffer());   // display id 0, the whole frame
  delay(50);
}
```

From Python, `mirror.send_image(0, image, DisplayKind.GRAY_OLED)` converts a Pillow image (luminance / 16) and sends it the same way; `send_gray_area` sends packed levels. Over UDP both libraries split a large area into bands of whole rows that each fit a datagram.

The receiving side registers the buffer for the display id:

```csharp
public GrayscaleFrameBuffer Buffer { get; } = new(128, 128);

receiver.Register(0, DisplayMirrorTargets.For(Buffer));
```

```xml
<atc:GrayscaleOledDisplay PixelColumns="128" PixelRows="128" Buffer="{Binding Buffer}" />
```

An area that is not wholly inside the buffer is rejected (`SizeMismatch` in the receiver's statistics) and changes nothing. To load levels yourself, call `LoadFrame(packed)` (the whole frame), `LoadArea(x, y, width, height, packed)` (a part) or `SetLevel(x, y, level)`; `BeginBatch()` groups several changes into one `Changed` event (one redraw). `LoadFrame` and `LoadArea` throw on a wrong length and leave the picture as it was.

### Emulator: SSD1322 over SPI

The SSD1322 takes only the first byte of a command with D/C low; its arguments follow with D/C high. Pass the bytes with that split:

```csharp
public GrayscaleFrameBuffer Buffer { get; } = new(256, 64);

var controller = new Ssd1322Controller(Buffer);

// D/C low
controller.WriteCommand(0xA0);

// D/C high: the arguments of 0xA0, later the pixels after 0x5C
controller.WriteData([0x06, 0x11]);
```

The default wiring is the common 256 x 64 module that U8g2's NHD 3.12" driver draws upright (column offset `0x1C`, remap `0x06 0x11`). A column address holds 4 pixels in 2 bytes; a library writes them after the write RAM command `0x5C`.

### Emulator: SSD1327 over I2C or SPI

The SSD1327 takes a command and its arguments as command bytes, and every data byte is a RAM byte (two pixels). Its I2C framing is the SSD1306's, so the same decoder takes the raw write transactions:

```csharp
public GrayscaleFrameBuffer Buffer { get; } = new(128, 128);

var controller = new Ssd1327Controller(Buffer);
var decoder = new Ssd1306I2cDecoder(controller);

// On the capture thread, once per I2C write transaction (address byte removed):
decoder.Write(transaction);
```

The default wiring is the common 128 x 128 module that Adafruit_SSD1327 and U8g2 draw upright (remap `0x51`).

### Other modules: the wiring

Which segment a pixel column shows and which scan row a pixel row shows depends on how the module is wired, not on the chip. `GrayscaleOledWiring(LeftSegment, IsSegmentDescending, TopScanRow, IsScanRowDescending)` describes it; find the values from the init your library sends for the module:

| Module | Controller | Wiring |
|--------|------------|--------|
| NHD 3.12" 256 x 64 (U8g2 `ssd1322_nhd_256x64`) | `Ssd1322Controller` | `Ssd1322Controller.DefaultWiring` = `new(367, true, 0, false)` |
| ZJY 256 x 64 (U8g2 `ssd1322_zjy_256x64`) | `Ssd1322Controller` | `new(383, true, 63, true)` |
| 1.5" 128 x 128 (Adafruit_SSD1327, U8g2 `ssd1327_midas_128x128`) | `Ssd1327Controller` | `Ssd1327Controller.DefaultWiring` = `new(127, true, 127, true)` |
| Seeed Grove 1.12" 96 x 96 (U8g2 `ssd1327_seeed_96x96`) | `Ssd1327Controller` | `new(111, true, 127, true)` |

```csharp
var controller = new Ssd1322Controller(Buffer, new GrayscaleOledWiring(383, IsSegmentDescending: true, TopScanRow: 63, IsScanRowDescending: true));
```

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `PixelColumns` | `int` | `256` | Pixel columns of the module, 1 to 256 |
| `PixelRows` | `int` | `64` | Pixel rows of the module, 1 to 128 |
| `Color` | `OledDisplayColor` | `White` | `White`, `Blue`, `Yellow` or `Green` (`YellowBlue` is drawn blue: no greyscale module has two colour zones) |
| `IsInverted` | `bool` | `false` | Shows the levels inverted (15 - level); XORed with the buffer's `IsInverted` |
| `Buffer` | `GrayscaleFrameBuffer` | own buffer | The picture to show; it is resized to `PixelColumns` x `PixelRows`. `null` returns to the control's own buffer |
| `Brightness` | `double` | from contrast | Set from the buffer's `Contrast`: `0.4 + 0.6 * Contrast / 255` |
| `GhostOpacity` | `double` | `0` | Opacity of the dark pixels; above 0 shows the pixel grid |
| `ShowBezel` | `bool` | `true` | Draws a dark frame around the panel |
| `BezelBrush` | `Brush?` | `Black` | Colour of the bezel |
| `PanelBrush` | `Brush?` | from preset | Colour of the panel |
| `LitDotBrush` | `Brush?` | from preset | Colour of a pixel at level 15; level n is drawn at n / 15 of its opacity |
| `DotCornerRadius` | `double` | from preset | 0 (square) to 0.5 (round) |
| `Stretch` | `Stretch` | `Uniform` | How the module fills the size of the control |

`GrayscaleFrameBuffer` state: `IsDisplayOn` (default `true`), `IsInverted` and `Contrast` (default `0x7F`). An emulator sets `IsDisplayOn` from `0xAE`/`0xAF` and `Contrast` from the chip's contrast commands (SSD1322: `0xC1` scaled by the master current `0xC7`, `C1 x (C7 + 1) / 16`; SSD1327: `0x81`); it writes the display modes (all on, all off, inverse) into the levels.

## 📝 Notes

- **Remap and scan.** The column remap, nibble remap, COM remap, COM split, start line, display offset and multiplex ratio map the RAM to the panel when it is drawn, so a change re-maps the picture already shown (as on the SSD1351). U8g2's flip mode turns the picture by 180 degrees as on the module.
- **Derived row model** ⚠️. The rows follow the SSD1306's offset, multiplex and remap formula on 128 COM lines with the module's own COM split (on for SSD1327 modules, off for SSD1322 modules). It reproduces the SSD1327's Table 8-9; the SSD1322's partial display (`0xA8`) darkens the display rows outside its range, counted before the start line. Check a module that shows something else against these.
- **Grey scale table.** `0xB8` (a table of your own), `0xB9` and `0x00` are taken but not applied: the levels are shown linearly, so a module with a gamma of its own looks a little different from the mirror.
- **Scrolling.** The SSD1327's horizontal scroll (`0x26` / `0x27`, `0x2F`) is not emulated: the setup is taken, `0x2F` is written once to `Trace` and the picture stays where it is.
- **Command lock.** `0xFD 0x16` locks the chip: every command but `0xFD` and every RAM write is ignored until `0xFD 0x12`.
- **Stray data.** An SSD1322 data byte that is neither an argument nor RAM data after `0x5C` is ignored and written once to `Trace`; a command byte ends a RAM write and drops the arguments not yet received.
- **Unknown bytes.** A command byte the chip does not have is ignored and written once to `Trace`. No byte throws; only API misuse (a null buffer, a wiring outside the chip, a wrong length) does.
- **Reset and dispose.** `Reset` applies the power-on state (display off) and keeps the RAM; a new controller starts with dark RAM. A disposed controller ignores everything, and the buffer keeps the last picture.
- **Threading.** `GrayscaleFrameBuffer` and the controllers are thread-safe; `Changed` is raised on the thread that wrote, after the controller's lock is released. Feed a controller from one thread so the bytes stay in order. The control redraws on the UI thread, at most once per frame.
- **Accessibility.** The control is an image to UI Automation, named after its resolution (for example `Grayscale OLED 256x64`); set `AutomationProperties.Name` to describe the content.

## 🔗 Related Controls

- **OledDisplay** - monochrome OLED (SSD1306, SSD1309, SH1106, SH1107) with emulators and an I2C decoder
- **ColorGraphicDisplay** - colour TFT / OLED with RGB565 frames and chip emulators
- **DisplayMirrorReceiver** - receives the frames and the chip traffic from the device

## 🎮 Sample Application

See the GrayscaleOledDisplay sample in the Atc.Wpf.Sample application under **Wpf.Displays > Displays > GrayscaleOledDisplay**: presets for the 3.12" 256 x 64 SSD1322 and the 1.5" 128 x 128 and 1.12" 96 x 96 SSD1327 modules, the colour, contrast, display on and invert settings, and a gradient drawn through the emulator with the init the libraries send.