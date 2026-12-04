// ReSharper disable once CheckNamespace
namespace System.Windows.Media.Imaging;

/// <summary>
/// Extension methods for <see cref="BitmapSource"/>.
/// </summary>
public static class BitmapSourceExtensions
{
    /// <summary>
    /// Gets the number of bytes used per pixel by the bitmap's pixel format.
    /// </summary>
    public static int GetBytesPerPixel(this BitmapSource bitmapSource)
    {
        ArgumentNullException.ThrowIfNull(bitmapSource);

        bitmapSource = bitmapSource.EnsureRelativeUriLocation();

        return (bitmapSource.Format.BitsPerPixel + 7) / 8;
    }

    /// <summary>
    /// Gets the stride (bytes per row, padded to a 4-byte boundary) of the bitmap.
    /// </summary>
    public static int GetStride(this BitmapSource bitmapSource)
    {
        ArgumentNullException.ThrowIfNull(bitmapSource);

        bitmapSource = bitmapSource.EnsureRelativeUriLocation();

        var bytesForPixelWidth = bitmapSource.PixelWidth * bitmapSource.GetBytesPerPixel();
        return 4 * ((bytesForPixelWidth + 3) / 4);
    }

    /// <summary>
    /// Copies the raw pixel bytes of the bitmap into a new array.
    /// </summary>
    public static byte[] GetBytes(this BitmapSource bitmapSource)
    {
        ArgumentNullException.ThrowIfNull(bitmapSource);

        bitmapSource = bitmapSource.EnsureRelativeUriLocation();

        var height = bitmapSource.PixelHeight;
        var stride = bitmapSource.GetStride();
        var pixels = new byte[height * stride];
        bitmapSource.CopyPixels(pixels, stride, 0);
        return pixels;
    }

    /// <summary>
    /// Gets the RGB color of the pixel at the specified position.
    /// </summary>
    public static Color GetPixelColor(
        this BitmapSource source,
        int x,
        int y)
    {
        ArgumentNullException.ThrowIfNull(source);

        if (x < 0 || x >= source.PixelWidth)
        {
            throw new ArgumentOutOfRangeException(nameof(x));
        }

        if (y < 0 || y >= source.PixelHeight)
        {
            throw new ArgumentOutOfRangeException(nameof(y));
        }

        var pixels = new byte[4];
        source.CopyPixels(new Int32Rect(x, y, 1, 1), pixels, 4, 0);

        return Color.FromRgb(pixels[2], pixels[1], pixels[0]);
    }

    /// <summary>
    /// Gets the colors of all pixels as a [width, height] array, converting to Bgra32 first if needed.
    /// </summary>
    [SuppressMessage("Performance", "CA1814:Prefer jagged arrays over multidimensional", Justification = "OK.")]
    public static PixelColor[,] GetPixelColors(this BitmapSource source)
    {
        ArgumentNullException.ThrowIfNull(source);

        if (source.Format != PixelFormats.Bgra32)
        {
            source = new FormatConvertedBitmap(
                source,
                PixelFormats.Bgra32,
                destinationPalette: null,
                0);
        }

        var pixels = new PixelColor[source.PixelWidth, source.PixelHeight];
        var stride = source.PixelWidth * source.GetBytesPerPixel();
        var pinnedPixels = GCHandle.Alloc(pixels, GCHandleType.Pinned);

        source.CopyPixels(
            new Int32Rect(
                0,
                0,
                source.PixelWidth,
                source.PixelHeight),
            pinnedPixels.AddrOfPinnedObject(),
            pixels.GetLength(0) * pixels.GetLength(1) * 4,
            stride);

        pinnedPixels.Free();

        return pixels;
    }

    /// <summary>
    /// Reloads a bitmap whose source path starts with <c>..</c> using a resolved relative path; otherwise returns it unchanged.
    /// </summary>
    public static BitmapSource EnsureRelativeUriLocation(
        this BitmapSource bitmapSource)
    {
        ArgumentNullException.ThrowIfNull(bitmapSource);

        var path = bitmapSource.ToString(GlobalizationConstants.EnglishCultureInfo);
        if (!path.StartsWith("..", StringComparison.Ordinal))
        {
            return bitmapSource;
        }

        if (DesignerProperties.GetIsInDesignMode(new DependencyObject()))
        {
            var location = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            path = path.Replace("..", location, StringComparison.Ordinal);
            return BitmapImageFactory.Create(path, UriKind.Relative);
        }

        path = path.Replace("..", ".", StringComparison.Ordinal);
        return BitmapImageFactory.Create(path, UriKind.Relative);
    }

    /// <summary>
    /// Creates a new <see cref="PixelFormats.Bgra32"/> bitmap with the color channels of every pixel inverted.
    /// The alpha channel is kept, so an opaque image stays opaque; premultiplied and non-32-bit sources are
    /// converted to <see cref="PixelFormats.Bgra32"/> first.
    /// </summary>
    public static BitmapSource InvertColors(this BitmapSource bitmapSource)
    {
        ArgumentNullException.ThrowIfNull(bitmapSource);

        bitmapSource = bitmapSource.EnsureRelativeUriLocation();

        BitmapSource source = bitmapSource.Format == PixelFormats.Bgra32
            ? bitmapSource
            : new FormatConvertedBitmap(bitmapSource, PixelFormats.Bgra32, destinationPalette: null, alphaThreshold: 0);

        const int bytesPerPixel = 4;
        var stride = source.PixelWidth * bytesPerPixel;
        var data = new byte[stride * source.PixelHeight];
        source.CopyPixels(data, stride, 0);

        // Byte 3 of every pixel is the alpha channel and is left as is.
        for (var i = 0; i < data.Length; i += bytesPerPixel)
        {
            data[i] = (byte)(255 - data[i]);            // B
            data[i + 1] = (byte)(255 - data[i + 1]);    // G
            data[i + 2] = (byte)(255 - data[i + 2]);    // R
        }

        return BitmapSource.Create(
            source.PixelWidth,
            source.PixelHeight,
            source.DpiX,
            source.DpiY,
            PixelFormats.Bgra32,
            palette: null,
            data,
            stride);
    }

    /// <summary>
    /// Save the bitmap into a file.
    /// </summary>
    /// <param name="bitmapSource">The bitmap.</param>
    /// <param name="fileName">The file.</param>
    public static void Save(
        this BitmapSource bitmapSource,
        string fileName)
    {
        ArgumentNullException.ThrowIfNull(bitmapSource);
        ArgumentNullException.ThrowIfNull(fileName);

        bitmapSource.Save(new FileInfo(fileName));
    }

    /// <summary>
    /// Save the bitmap into a file.
    /// </summary>
    /// <param name="bitmapSource">The bitmap.</param>
    /// <param name="fileInfo">The file information.</param>
    public static void Save(
        this BitmapSource bitmapSource,
        FileInfo fileInfo)
    {
        ArgumentNullException.ThrowIfNull(bitmapSource);
        ArgumentNullException.ThrowIfNull(fileInfo);

        switch (fileInfo.Extension.ToLower(GlobalizationConstants.EnglishCultureInfo))
        {
            case ".bmp":
                bitmapSource.Save(fileInfo, ImageFormatType.Bmp);
                break;
            case ".gif":
                bitmapSource.Save(fileInfo, ImageFormatType.Gif);
                break;
            case ".jpg":
            case ".jpeg":
                bitmapSource.Save(fileInfo, ImageFormatType.Jpeg);
                break;
            case ".png":
                bitmapSource.Save(fileInfo, ImageFormatType.Png);
                break;
            case ".tif":
            case ".tiff":
                bitmapSource.Save(fileInfo, ImageFormatType.Tiff);
                break;
            case ".wmp":
                bitmapSource.Save(fileInfo, ImageFormatType.Wmp);
                break;
        }
    }

    /// <summary>
    /// Save the bitmap into a file.
    /// </summary>
    /// <param name="bitmapSource">The bitmap.</param>
    /// <param name="fileInfo">The file information.</param>
    /// <param name="imageFormatType">Type of the image format.</param>
    public static void Save(
        this BitmapSource bitmapSource,
        FileInfo fileInfo,
        ImageFormatType imageFormatType)
    {
        ArgumentNullException.ThrowIfNull(bitmapSource);
        ArgumentNullException.ThrowIfNull(fileInfo);

        using var stream = new FileStream(fileInfo.FullName, FileMode.Create);
        var encoder = BitmapEncoderFactory.Create(imageFormatType);
        encoder.Frames.Add(BitmapFrame.Create(bitmapSource));
        encoder.Save(stream);
    }

    /// <summary>
    /// Encodes the bitmap in the specified format and loads it into a frozen <see cref="BitmapImage"/>, optionally decoded to a new width.
    /// </summary>
    public static BitmapImage ToBitmapImage(
        this BitmapSource bitmapSource,
        ImageFormatType imageFormatType = ImageFormatType.Png,
        int? newWidth = null)
    {
        ArgumentNullException.ThrowIfNull(bitmapSource);

        bitmapSource = bitmapSource.EnsureRelativeUriLocation();

        var bitmapImage = new BitmapImage();
        var bitmapEncoder = BitmapEncoderFactory.Create(imageFormatType);
        using var memoryStream = new MemoryStream();

        var bitmapFrame = BitmapFrame.Create(bitmapSource);
        bitmapEncoder.Frames.Add(bitmapFrame);
        bitmapEncoder.Save(memoryStream);

        memoryStream.Seek(0, SeekOrigin.Begin);
        bitmapImage.BeginInit();
        bitmapImage.CacheOption = BitmapCacheOption.OnLoad;

        if (newWidth > 0)
        {
            bitmapImage.DecodePixelWidth = (int)newWidth;
        }

        bitmapImage.StreamSource = memoryStream;
        bitmapImage.EndInit();
        bitmapImage.Freeze();

        return bitmapImage;
    }

    /// <summary>
    /// Converts the bitmap to a PNG-encoded <see cref="BitmapImage"/> decoded to the specified width.
    /// </summary>
    public static BitmapImage ToResizedBitmapImage(
        this BitmapSource bitmapSource,
        int newWidth)
    {
        ArgumentNullException.ThrowIfNull(bitmapSource);

        bitmapSource = bitmapSource.EnsureRelativeUriLocation();

        return bitmapSource.ToBitmapImage(ImageFormatType.Png, newWidth);
    }

    /// <summary>
    /// Encodes the bitmap as a base64 <c>data:image/...</c> URI string.
    /// </summary>
    public static string ToBase64DataImage(
        this BitmapSource bitmapSource,
        ImageFormatType imageFormatType = ImageFormatType.Png)
    {
        ArgumentNullException.ThrowIfNull(bitmapSource);

        var encoder = BitmapEncoderFactory.Create(imageFormatType);

        encoder.Frames.Add(BitmapFrame.Create(bitmapSource));

        string base64String;

        using (var ms = new MemoryStream())
        {
            encoder.Save(ms);
            var imageBytes = ms.ToArray();
            base64String = Convert.ToBase64String(imageBytes);
        }

        return $"data:image/{imageFormatType.ToStringLowerCase()};base64,{base64String}";
    }

    /// <summary>
    /// Converts the bitmap to a 32-bit float grayscale bitmap.
    /// </summary>
    public static BitmapSource ToBitmapSourceAsGray32(
        this BitmapSource bitmapSource)
    {
        ArgumentNullException.ThrowIfNull(bitmapSource);

        bitmapSource = bitmapSource.EnsureRelativeUriLocation();

        return bitmapSource.ToFormatConvertedBitmapAsGray32();
    }

    /// <summary>
    /// Creates a <see cref="BitmapImage"/> from the bitmap with its pixels replaced by the specified colors.
    /// </summary>
    [SuppressMessage("Performance", "CA1814:Prefer jagged arrays over multidimensional", Justification = "OK.")]
    [SuppressMessage("Blocker Code Smell", "S2368:Public methods should not have multidimensional array parameters", Justification = "OK.")]
    public static BitmapImage ToBitmapImageWithPixelColors(
        this BitmapSource source,
        PixelColor[,] pixelColors)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(pixelColors);

        if (source.PixelWidth != pixelColors.GetLength(0))
        {
            throw new ArgumentOutOfRangeException(nameof(pixelColors));
        }

        if (source.PixelHeight != pixelColors.GetLength(1))
        {
            throw new ArgumentOutOfRangeException(nameof(pixelColors));
        }

        var writeableBitmap = source.ToWriteableBitmapWithPixelColors(pixelColors);

        return writeableBitmap.ToBitmapImage();
    }

    /// <summary>
    /// Creates a <see cref="FormatConvertedBitmap"/> of the bitmap in the <c>Gray32Float</c> pixel format.
    /// </summary>
    public static FormatConvertedBitmap ToFormatConvertedBitmapAsGray32(
        this BitmapSource bitmapSource)
    {
        ArgumentNullException.ThrowIfNull(bitmapSource);

        bitmapSource = bitmapSource.EnsureRelativeUriLocation();

        return new FormatConvertedBitmap(
            bitmapSource,
            PixelFormats.Gray32Float,
            destinationPalette: null,
            alphaThreshold: 0);
    }

    /// <summary>
    /// Creates a <see cref="WriteableBitmap"/> from the bitmap, converting to <c>Pbgra32</c> if needed.
    /// </summary>
    public static WriteableBitmap ToWriteableBitmap(
        this BitmapSource bitmapSource)
    {
        ArgumentNullException.ThrowIfNull(bitmapSource);

        bitmapSource = bitmapSource.EnsureRelativeUriLocation();

        if (bitmapSource.Format == PixelFormats.Pbgra32)
        {
            return new WriteableBitmap(bitmapSource);
        }

        var formattedBitmapSource = new FormatConvertedBitmap();
        formattedBitmapSource.BeginInit();
        formattedBitmapSource.Source = bitmapSource;
        formattedBitmapSource.DestinationFormat = PixelFormats.Pbgra32;
        formattedBitmapSource.EndInit();
        return new WriteableBitmap(formattedBitmapSource);
    }

    /// <summary>
    /// Creates a <see cref="WriteableBitmap"/> from the bitmap with its pixels replaced by the specified colors.
    /// </summary>
    [SuppressMessage("Performance", "CA1814:Prefer jagged arrays over multidimensional", Justification = "OK.")]
    [SuppressMessage("Blocker Code Smell", "S2368:Public methods should not have multidimensional array parameters", Justification = "OK.")]
    public static WriteableBitmap ToWriteableBitmapWithPixelColors(
        this BitmapSource source,
        PixelColor[,] pixelColors)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(pixelColors);

        if (source.PixelWidth != pixelColors.GetLength(0))
        {
            throw new ArgumentOutOfRangeException(nameof(pixelColors));
        }

        if (source.PixelHeight != pixelColors.GetLength(1))
        {
            throw new ArgumentOutOfRangeException(nameof(pixelColors));
        }

        if (source.Format != PixelFormats.Bgra32)
        {
            source = new FormatConvertedBitmap(
                source,
                PixelFormats.Bgra32,
                destinationPalette: null,
                0);
        }

        var stride = source.PixelWidth * source.GetBytesPerPixel();
        var writeableBitmap = new WriteableBitmap(source);

        writeableBitmap.WritePixels(
            new Int32Rect(
                0,
                0,
                source.PixelWidth,
                source.PixelHeight),
            pixelColors,
            stride,
            0);

        return writeableBitmap;
    }
}