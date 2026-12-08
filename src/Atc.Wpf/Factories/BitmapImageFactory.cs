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
            using var stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete);

            return TryCreate(stream, decodePixelWidth, decodePixelHeight);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException)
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
            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.CreateOptions = createOptions;
            image.StreamSource = stream;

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
        catch (Exception ex) when (ex is IOException or NotSupportedException or ArgumentException or InvalidOperationException or FileFormatException or COMException or OverflowException)
        {
            return null;
        }
    }
}