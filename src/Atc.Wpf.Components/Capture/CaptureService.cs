namespace Atc.Wpf.Components.Capture;

/// <summary>
/// Default implementation of <see cref="ICaptureService"/> that provides
/// visual element, region, and window capture with file and clipboard output.
/// </summary>
[SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Capture operations should not throw.")]
public class CaptureService : ICaptureService
{
    /// <inheritdoc />
    public BitmapSource CaptureVisual(
        Visual visual,
        CaptureSettings? settings = null)
    {
        ArgumentNullException.ThrowIfNull(visual);

        settings ??= new CaptureSettings();

        return RenderVisual(visual, settings);
    }

    /// <inheritdoc />
    public BitmapSource CaptureRegion(
        Visual visual,
        Int32Rect region,
        CaptureSettings? settings = null)
    {
        ArgumentNullException.ThrowIfNull(visual);

        settings ??= new CaptureSettings();

        var fullBitmap = RenderVisual(visual, settings);

        // Cut the region to the image; nothing left gives one transparent pixel instead of an exception.
        var left = System.Math.Max(region.X, 0);
        var top = System.Math.Max(region.Y, 0);
        var right = System.Math.Min((long)region.X + region.Width, fullBitmap.PixelWidth);
        var bottom = System.Math.Min((long)region.Y + region.Height, fullBitmap.PixelHeight);
        if (right <= left || bottom <= top)
        {
            return CreateEmptyBitmap(fullBitmap.DpiX, fullBitmap.DpiY);
        }

        return new CroppedBitmap(
            fullBitmap,
            new Int32Rect(left, top, (int)(right - left), (int)(bottom - top)));
    }

    /// <inheritdoc />
    public BitmapSource CaptureWindow(
        Window window,
        CaptureSettings? settings = null)
    {
        ArgumentNullException.ThrowIfNull(window);

        settings ??= new CaptureSettings();

        return RenderVisual(window, settings);
    }

    /// <inheritdoc />
    public CaptureResult SaveToFile(
        BitmapSource bitmap,
        string filePath,
        ImageFormatType format = ImageFormatType.Png)
    {
        ArgumentNullException.ThrowIfNull(bitmap);
        ArgumentNullException.ThrowIfNull(filePath);

        try
        {
            var fileInfo = new FileInfo(filePath);

            var directory = fileInfo.DirectoryName;
            if (directory is not null && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using var stream = new FileStream(fileInfo.FullName, FileMode.Create);
            var encoder = BitmapEncoderFactory.Create(format);
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            encoder.Save(stream);

            return CaptureResult.FileSuccess(
                bitmap.PixelWidth,
                bitmap.PixelHeight,
                fileInfo.FullName,
                stream.Length);
        }
        catch (Exception ex)
        {
            return CaptureResult.Failed(ex.Message);
        }
    }

    /// <inheritdoc />
    public CaptureResult CopyToClipboard(BitmapSource bitmap)
    {
        ArgumentNullException.ThrowIfNull(bitmap);

        try
        {
            System.Windows.Clipboard.SetImage(bitmap);

            return CaptureResult.ClipboardSuccess(
                bitmap.PixelWidth,
                bitmap.PixelHeight);
        }
        catch (Exception ex)
        {
            return CaptureResult.Failed(ex.Message);
        }
    }

    private static BitmapSource RenderVisual(
        Visual visual,
        CaptureSettings settings)
    {
        // A DPI below 1 (the default): the visual's own, so the image is as sharp as the screen shows it.
        var visualDpi = VisualTreeHelper.GetDpi(visual);
        var dpiX = settings.DpiX < 1 ? visualDpi.PixelsPerInchX : settings.DpiX;
        var dpiY = settings.DpiY < 1 ? visualDpi.PixelsPerInchY : settings.DpiY;

        var bounds = VisualTreeHelper.GetDescendantBounds(visual);
        if (bounds.IsEmpty)
        {
            return CreateEmptyBitmap(dpiX, dpiY);
        }

        var pixelWidth = (int)System.Math.Round(bounds.Width * dpiX / 96.0);
        var pixelHeight = (int)System.Math.Round(bounds.Height * dpiY / 96.0);
        if (pixelWidth < 1 || pixelHeight < 1)
        {
            return CreateEmptyBitmap(dpiX, dpiY);
        }

        var renderTargetBitmap = new RenderTargetBitmap(
            pixelWidth,
            pixelHeight,
            dpiX,
            dpiY,
            PixelFormats.Pbgra32);

        var drawingVisual = new DrawingVisual();
        using (var drawingContext = drawingVisual.RenderOpen())
        {
            var visualBrush = new VisualBrush(visual);
            drawingContext.DrawRectangle(
                visualBrush,
                pen: null,
                new Rect(new Point(0, 0), bounds.Size));
        }

        renderTargetBitmap.Render(drawingVisual);

        return renderTargetBitmap;
    }

    /// <summary>
    /// One transparent pixel: what a capture with nothing to show gives.
    /// </summary>
    private static BitmapSource CreateEmptyBitmap(
        double dpiX,
        double dpiY)
    {
        var bitmap = BitmapSource.Create(
            1,
            1,
            dpiX,
            dpiY,
            PixelFormats.Pbgra32,
            palette: null,
            new byte[4],
            4);
        bitmap.Freeze();
        return bitmap;
    }
}