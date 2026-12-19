# CaptureService

## Overview

`ICaptureService` / `CaptureService` provides MVVM-friendly screen and control capture functionality. It supports capturing any visual element, a rectangular region, or a full window to bitmap, file, or clipboard.

## Namespace

`Atc.Wpf.Capture` (interface, settings, result)
`Atc.Wpf.Components.Capture` (implementation)

## Usage

### Capture a control to file

```csharp
ICaptureService captureService = new CaptureService();

var bitmap = captureService.CaptureVisual(myPanel);
var result = captureService.SaveToFile(bitmap, "screenshot.png");
```

### Capture to clipboard

```csharp
var bitmap = captureService.CaptureVisual(myButton);
var result = captureService.CopyToClipboard(bitmap);
```

### Capture a region

```csharp
var region = new Int32Rect(10, 10, 200, 150);
var bitmap = captureService.CaptureRegion(myPanel, region);
var result = captureService.SaveToFile(bitmap, "region.png");
```

### Capture a window

```csharp
var bitmap = captureService.CaptureWindow(Application.Current.MainWindow);
var result = captureService.SaveToFile(bitmap, "window.png");
```

### Custom DPI

By default a capture has the DPI of the screen the visual is on. Give a DPI for another size, for example 96 for one
pixel per device-independent unit:

```csharp
var settings = new CaptureSettings { DpiX = 96, DpiY = 96 };
var bitmap = captureService.CaptureVisual(myPanel, settings);
```

### Format options

```csharp
var bitmap = captureService.CaptureVisual(myPanel);
captureService.SaveToFile(bitmap, "output.jpg", ImageFormatType.Jpeg);
captureService.SaveToFile(bitmap, "output.bmp", ImageFormatType.Bmp);
```

### Checking results

```csharp
var result = captureService.SaveToFile(bitmap, "output.png");
if (result.IsSuccess)
    Log($"Saved {result.Width}x{result.Height} ({result.FileSizeBytes} bytes)");
else
    Log($"Error: {result.ErrorMessage}");
```

## Properties

### CaptureSettings

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| DpiX | double | 0 | Horizontal rendering DPI; below 1 means the DPI of the visual's screen |
| DpiY | double | 0 | Vertical rendering DPI; below 1 means the DPI of the visual's screen |

### CaptureResult

| Property | Type | Description |
|----------|------|-------------|
| IsSuccess | bool | Capture completed successfully |
| FilePath | string? | Path where image was saved |
| Width | int | Captured image width in pixels |
| Height | int | Captured image height in pixels |
| FileSizeBytes | long | File size in bytes (file saves only) |
| ErrorMessage | string? | Error details if failed |

## Notes

- All capture methods are synchronous (WPF rendering APIs require the UI thread)
- The service renders visuals using `RenderTargetBitmap` with `VisualBrush`
- Region capture uses `CroppedBitmap` for zero-copy cropping
- Supported formats: PNG, JPEG, BMP, GIF, TIFF, WMP (via `ImageFormatType`)
- Higher DPI settings produce larger images with more detail
- By default the image has the DPI of the visual's screen, as sharp as the screen shows it: at 150 % a 100 x 50 element is 150 x 75 pixels, and a region is in those pixels. Shown in WPF, the image has the element's size on any screen, because it carries its DPI. Set `DpiX` and `DpiY` to 96 for one pixel per device-independent unit, so the pixel size and a region given in those units are the same on any screen
- A region is in pixels of the captured image (at the DPI used); the part of it outside the image is left out
- Capturing never throws for a visual with nothing to draw or a region wholly outside it: the result is one transparent pixel

## Related Controls

- [PrintService](../Printing/PrintService_Readme.md) - Similar service pattern for printing

## Sample Application

**Wpf.Components > Capture > CaptureService**
