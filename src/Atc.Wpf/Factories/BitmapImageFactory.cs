namespace Atc.Wpf.Factories;

/// <summary>
/// Factory for creating <see cref="BitmapImage"/> instances.
/// </summary>
public static class BitmapImageFactory
{
    /// <summary>
    /// Creates a frozen <see cref="BitmapImage"/> from the specified URI location.
    /// </summary>
    [SuppressMessage("Design", "CA1054:URI-like parameters should not be strings", Justification = "OK.")]
    public static BitmapImage Create(
        string uriLocation,
        UriKind uriKind = UriKind.RelativeOrAbsolute)
    {
        ArgumentNullException.ThrowIfNull(uriLocation);

        var uri = new Uri(uriLocation, uriKind);

        if (uriKind is UriKind.Absolute)
        {
            // Load synchronously and freeze so the bitmap is thread-safe
            // and avoids per-access copy-on-write costs.
            var absoluteImage = new BitmapImage();
            absoluteImage.BeginInit();
            absoluteImage.UriSource = uri;
            absoluteImage.CacheOption = BitmapCacheOption.OnLoad;
            absoluteImage.EndInit();
            absoluteImage.Freeze();
            return absoluteImage;
        }

        // Relative path: ToBitmapImage() re-encodes through a MemoryStream
        // and freezes the result, so no extra Freeze call is needed here.
        return new BitmapImage(uri)
            .EnsureRelativeUriLocation()
            .ToBitmapImage();
    }

    /// <summary>
    /// Loads a picture from a stream like <see cref="TryCreate(Stream?, int?, int?)"/>, but tells why it can't: for a
    /// caller that reports or logs the reason. The stream is read from its current position and is not closed.
    /// </summary>
    /// <param name="stream">The stream with the picture.</param>
    /// <param name="decodePixelWidth">
    /// The width to decode at, or null for the picture's own width. Give the width or the height only, to keep the
    /// picture's aspect ratio.
    /// </param>
    /// <param name="decodePixelHeight">The height to decode at, or null for the picture's own height.</param>
    /// <returns>The frozen picture.</returns>
    /// <exception cref="ArgumentException">The stream can't be read.</exception>
    /// <exception cref="NotSupportedException">
    /// The stream does not hold a picture WPF can decode: not a picture, a damaged one, or one cut short. The message
    /// is the decoder's, and <see cref="Exception.InnerException"/> is the decoder's own exception (such as a
    /// <see cref="FileFormatException"/>). An error of the stream itself while the picture is read comes this way too.
    /// </exception>
    public static BitmapImage Create(
        Stream stream,
        int? decodePixelWidth = null,
        int? decodePixelHeight = null)
    {
        ArgumentNullException.ThrowIfNull(stream);

        if (!stream.CanRead)
        {
            throw new ArgumentException("The stream can't be read.", nameof(stream));
        }

        return DecodeOrThrowNotSupported(stream, decodePixelWidth, decodePixelHeight);
    }

    /// <summary>
    /// Loads a picture from a file into memory, for a thumbnail list or a preview: the file is not kept open (it can
    /// be moved or deleted while the picture shows), the picture is decoded at the size it is shown, and it is
    /// frozen, so it can be made on a background thread and shown on the UI thread.
    /// </summary>
    /// <param name="filePath">The path of the picture file (PNG, JPEG, BMP, GIF, TIFF, ...).</param>
    /// <param name="decodePixelWidth">
    /// The width to decode at, or null for the picture's own width. Give the width or the height only, to keep the
    /// picture's aspect ratio.
    /// </param>
    /// <param name="decodePixelHeight">The height to decode at, or null for the picture's own height.</param>
    /// <returns>The frozen picture, or <see langword="null"/> when the file is missing, can't be read or is not a picture.</returns>
    public static BitmapImage? TryCreateFromFile(
        string? filePath,
        int? decodePixelWidth = null,
        int? decodePixelHeight = null)
    {
        if (string.IsNullOrWhiteSpace(filePath) ||
            !File.Exists(filePath))
        {
            return null;
        }

        try
        {
            using var stream = OpenRead(filePath);
            return TryCreate(stream, decodePixelWidth, decodePixelHeight);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException)
        {
            return null;
        }
    }

    /// <summary>
    /// Loads a picture from a file like <see cref="TryCreateFromFile"/>, but tells why it can't: for a caller that
    /// reports or logs the reason.
    /// </summary>
    /// <param name="filePath">The path of the picture file (PNG, JPEG, BMP, GIF, TIFF, ...).</param>
    /// <param name="decodePixelWidth">
    /// The width to decode at, or null for the picture's own width. Give the width or the height only, to keep the
    /// picture's aspect ratio.
    /// </param>
    /// <param name="decodePixelHeight">The height to decode at, or null for the picture's own height.</param>
    /// <returns>The frozen picture.</returns>
    /// <exception cref="FileNotFoundException">The file does not exist.</exception>
    /// <exception cref="NotSupportedException">
    /// The file does not hold a picture WPF can decode: not a picture, a damaged one, or one cut short. The message is
    /// the decoder's, and <see cref="Exception.InnerException"/> is the decoder's own exception (such as a
    /// <see cref="FileFormatException"/>). An error reading the file once it is open comes this way too.
    /// </exception>
    /// <exception cref="IOException">The file can't be opened, such as a folder that does not exist.</exception>
    /// <exception cref="UnauthorizedAccessException">The file may not be read.</exception>
    public static BitmapImage CreateFromFile(
        string filePath,
        int? decodePixelWidth = null,
        int? decodePixelHeight = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        using var stream = OpenRead(filePath);
        return DecodeOrThrowNotSupported(stream, decodePixelWidth, decodePixelHeight);
    }

    /// <summary>
    /// Loads a picture from a stream to fit a square box, such as a thumbnail of 256 pixels: its longest side is
    /// decoded at <paramref name="maxPixelSize"/> and the other side keeps the aspect ratio. A picture that fits the box
    /// already keeps its own size. The picture is frozen, and the stream is read from its current position and is not
    /// closed.
    /// </summary>
    /// <param name="stream">The stream with the picture; one that can't seek is read into memory first.</param>
    /// <param name="maxPixelSize">The size of the box: the most pixels on the longest side.</param>
    /// <returns>The frozen picture, or <see langword="null"/> when the stream does not hold a picture.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxPixelSize"/> is zero or less.</exception>
    public static BitmapImage? TryCreateThumbnail(
        Stream? stream,
        int maxPixelSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxPixelSize);

        if (stream is null ||
            !stream.CanRead)
        {
            return null;
        }

        try
        {
            return DecodeThumbnail(stream, maxPixelSize);
        }
        catch (Exception ex) when (IsPictureError(ex))
        {
            return null;
        }
    }

    /// <summary>
    /// Loads a picture from a file to fit a square box, such as a thumbnail of 256 pixels (see
    /// <see cref="TryCreateThumbnail"/>), without keeping the file open (see <see cref="TryCreateFromFile"/>).
    /// </summary>
    /// <param name="filePath">The path of the picture file (PNG, JPEG, BMP, GIF, TIFF, ...).</param>
    /// <param name="maxPixelSize">The size of the box: the most pixels on the longest side.</param>
    /// <returns>The frozen picture, or <see langword="null"/> when the file is missing, can't be read or is not a picture.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxPixelSize"/> is zero or less.</exception>
    public static BitmapImage? TryCreateThumbnailFromFile(
        string? filePath,
        int maxPixelSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxPixelSize);

        if (string.IsNullOrWhiteSpace(filePath) ||
            !File.Exists(filePath))
        {
            return null;
        }

        try
        {
            using var stream = OpenRead(filePath);
            return DecodeThumbnail(stream, maxPixelSize);
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException || IsPictureError(ex))
        {
            return null;
        }
    }

    /// <summary>
    /// Loads a picture from Base64 text, such as a thumbnail stored in a JSON file or a database: decoded at the size it
    /// is shown and frozen (see <see cref="TryCreateFromFile"/>). A data URI (<c>data:image/png;base64,...</c>) is
    /// accepted too.
    /// </summary>
    /// <param name="base64">The picture as Base64 text, or a data URI.</param>
    /// <param name="decodePixelWidth">
    /// The width to decode at, or null for the picture's own width. Give the width or the height only, to keep the
    /// picture's aspect ratio.
    /// </param>
    /// <param name="decodePixelHeight">The height to decode at, or null for the picture's own height.</param>
    /// <returns>
    /// The frozen picture, or <see langword="null"/> when the text is empty, is not Base64 or does not hold a picture.
    /// </returns>
    public static BitmapImage? TryCreateFromBase64(
        string? base64,
        int? decodePixelWidth = null,
        int? decodePixelHeight = null)
        => TryCreateFromBase64(base64, decodePixelWidth, decodePixelHeight, BitmapCreateOptions.None);

    /// <summary>
    /// Loads a picture from Base64 text with the given create options (see <see cref="TryCreateFromBase64(string?, int?, int?)"/>).
    /// </summary>
    internal static BitmapImage? TryCreateFromBase64(
        string? base64,
        int? decodePixelWidth,
        int? decodePixelHeight,
        BitmapCreateOptions createOptions)
    {
        if (string.IsNullOrWhiteSpace(base64))
        {
            return null;
        }

        const string dataUriMarker = "base64,";
        var index = base64.IndexOf(dataUriMarker, StringComparison.OrdinalIgnoreCase);
        if (index >= 0)
        {
            base64 = base64[(index + dataUriMarker.Length)..];
        }

        byte[] bytes;

        try
        {
            bytes = Convert.FromBase64String(base64.Trim());
        }
        catch (FormatException)
        {
            return null;
        }

        using var stream = new MemoryStream(bytes, writable: false);
        return TryCreate(stream, decodePixelWidth, decodePixelHeight, createOptions);
    }

    /// <summary>
    /// Loads a picture from a stream into memory, decoded at the size it is shown and frozen (see
    /// <see cref="TryCreateFromFile"/>). The stream is read from its current position and is not closed.
    /// </summary>
    /// <param name="stream">The stream with the picture.</param>
    /// <param name="decodePixelWidth">
    /// The width to decode at, or null for the picture's own width. Give the width or the height only, to keep the
    /// picture's aspect ratio.
    /// </param>
    /// <param name="decodePixelHeight">The height to decode at, or null for the picture's own height.</param>
    /// <returns>The frozen picture, or <see langword="null"/> when the stream does not hold a picture.</returns>
    public static BitmapImage? TryCreate(
        Stream? stream,
        int? decodePixelWidth = null,
        int? decodePixelHeight = null)
        => TryCreate(stream, decodePixelWidth, decodePixelHeight, BitmapCreateOptions.None);

    private static BitmapImage? TryCreate(
        Stream? stream,
        int? decodePixelWidth,
        int? decodePixelHeight,
        BitmapCreateOptions createOptions)
    {
        if (stream is null ||
            !stream.CanRead)
        {
            return null;
        }

        try
        {
            return Decode(stream, decodePixelWidth, decodePixelHeight, createOptions);
        }
        catch (Exception ex) when (IsPictureError(ex))
        {
            return null;
        }
    }

    /// <summary>
    /// WPF's decoder throws several types for a picture it can't read: NotSupportedException for bytes that are no
    /// picture, FileFormatException for a damaged one, even IOException for a bitmap cut inside its header. A caller
    /// of Create gets one type for all of them, with the decoder's own exception inside.
    /// </summary>
    private static BitmapImage DecodeOrThrowNotSupported(
        Stream stream,
        int? decodePixelWidth,
        int? decodePixelHeight)
    {
        try
        {
            return Decode(stream, decodePixelWidth, decodePixelHeight, BitmapCreateOptions.None);
        }
        catch (Exception ex) when (ex is not NotSupportedException && IsPictureError(ex))
        {
            throw new NotSupportedException(ex.Message, ex);
        }
    }

    private static BitmapImage Decode(
        Stream stream,
        int? decodePixelWidth,
        int? decodePixelHeight,
        BitmapCreateOptions createOptions)
    {
        // WPF reads a stream that can seek from its very start, so the rest from the current position goes into memory.
        using var rest = stream.CanSeek && stream.Position > 0 ? CopyToMemory(stream) : null;

        var image = new BitmapImage();
        image.BeginInit();
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.CreateOptions = createOptions;
        image.StreamSource = rest ?? stream;

        if (decodePixelWidth is > 0)
        {
            image.DecodePixelWidth = decodePixelWidth.Value;
        }

        if (decodePixelHeight is > 0)
        {
            image.DecodePixelHeight = decodePixelHeight.Value;
        }

        image.EndInit();
        image.Freeze();
        return image;
    }

    private static BitmapImage DecodeThumbnail(
        Stream stream,
        int maxPixelSize)
    {
        // The header tells which side is the longest, and then the picture is read again from its start: a stream that
        // can't go back, or is not at its start (WPF reads from the very start), is read into memory first.
        using var copy = stream.CanSeek && stream.Position == 0 ? null : CopyToMemory(stream);
        var seekable = copy ?? stream;
        var frame = BitmapDecoder.Create(seekable, BitmapCreateOptions.DelayCreation, BitmapCacheOption.None).Frames[0];
        var width = frame.PixelWidth;
        var height = frame.PixelHeight;
        seekable.Position = 0;

        return width >= height
            ? Decode(seekable, width > maxPixelSize ? maxPixelSize : null, decodePixelHeight: null, BitmapCreateOptions.None)
            : Decode(seekable, decodePixelWidth: null, height > maxPixelSize ? maxPixelSize : null, BitmapCreateOptions.None);
    }

    private static MemoryStream CopyToMemory(Stream stream)
    {
        var memory = new MemoryStream();
        stream.CopyTo(memory);
        memory.Position = 0;
        return memory;
    }

    private static FileStream OpenRead(string filePath)
        => new(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);

    private static bool IsPictureError(Exception exception)
        => exception is IOException or NotSupportedException or ArgumentException or InvalidOperationException or FileFormatException or COMException or OverflowException;
}