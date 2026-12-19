# 🖼️ Factories

Pictures from files, streams and Base64 text, loaded the way a list of thumbnails or a preview needs them, and the encoder to save a picture in a given format.

## 📍 Namespace

```csharp
using Atc.Wpf.Factories;
```

## 🖼️ BitmapImageFactory

Every picture it gives is frozen, so it can be made on a background thread and shown on the UI thread. A picture from a file or a stream is read into memory: the file is not kept open, so it can be moved or deleted while the picture shows.

```csharp
// A thumbnail for a list: decoded 256 pixels wide, null when the file is not a picture
var thumbnail = await Task.Run(() => BitmapImageFactory.TryCreateFromFile(filePath, decodePixelWidth: 256));

// A thumbnail that fits a 256 x 256 box on its longest side
var preview = BitmapImageFactory.TryCreateThumbnailFromFile(filePath, maxPixelSize: 256);

// A picture stored as Base64 text in a JSON file or a database; a data URI works too
var avatar = BitmapImageFactory.TryCreateFromBase64(user.AvatarBase64, decodePixelWidth: 64);

// The reason when it can't be read, for a message or a log
try
{
    var picture = BitmapImageFactory.CreateFromFile(filePath);
}
catch (NotSupportedException ex)
{
    logger.LogWarning(ex, "Not a picture: {FilePath}", filePath);
}
```

| Method | Gives | When it can't |
|---|---|---|
| `TryCreateFromFile(filePath, decodePixelWidth, decodePixelHeight)` | The picture from a file, decoded at the given size | `null` |
| `CreateFromFile(filePath, decodePixelWidth, decodePixelHeight)` | The same | Throws (see below) |
| `TryCreate(stream, decodePixelWidth, decodePixelHeight)` | The picture from a stream, read from its current position; the stream is not closed | `null` |
| `Create(stream, decodePixelWidth, decodePixelHeight)` | The same | Throws (see below) |
| `TryCreateThumbnailFromFile(filePath, maxPixelSize)` | The picture from a file with its longest side decoded at `maxPixelSize`; a smaller picture keeps its own size | `null` |
| `TryCreateThumbnail(stream, maxPixelSize)` | The same from a stream, also one that can't seek | `null` |
| `TryCreateFromBase64(text, decodePixelWidth, decodePixelHeight)` | The picture from Base64 text or a data URI (`data:image/png;base64,...`) | `null` |
| `Create(uriLocation, uriKind)` | The picture at a URI, such as a `pack://` resource, loaded at once | Throws |

### Notes

- Give the decode width or the height, not both, to keep the picture's aspect ratio. A picture decoded at the size it is shown takes far less memory than the full picture.
- `Create(stream)` and `CreateFromFile` throw `NotSupportedException` for anything that is not a picture WPF can decode: not a picture, a damaged one or one cut short, of any format. The message is the decoder's, and `InnerException` is the decoder's own exception. `CreateFromFile` also throws `FileNotFoundException`, `IOException` and `UnauthorizedAccessException` when the file can't be opened.
- `maxPixelSize` must be more than 0.

## 💾 BitmapEncoderFactory

`Create(ImageFormatType)` gives a new encoder for `Bmp`, `Gif`, `Jpeg`, `Png`, `Tiff` or `Wmp`.

```csharp
var encoder = BitmapEncoderFactory.Create(ImageFormatType.Png);
encoder.Frames.Add(BitmapFrame.Create(picture));
using var file = File.Create(path);
encoder.Save(file);
```

## 🔗 Related

- **AutoGreyableImage** - An image that turns grey when disabled: [AutoGreyableImage_Readme.md](../Controls/Media/AutoGreyableImage_Readme.md)
- **CaptureService** (`Atc.Wpf.Components`) - Pictures of an element, a region or a window, saved with these encoders: [CaptureService_Readme.md](../../Atc.Wpf.Components/Capture/CaptureService_Readme.md)