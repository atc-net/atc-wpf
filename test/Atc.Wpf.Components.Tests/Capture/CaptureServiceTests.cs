namespace Atc.Wpf.Components.Tests.Capture;

/// <summary>
/// <see cref="CaptureService"/> captures at the DPI of the visual's screen by default (as sharp as the screen shows
/// it), at a given DPI when asked (96 for one pixel per device-independent unit), and never throws for a visual with
/// nothing to draw or a region that is partly or wholly outside the visual.
/// </summary>
public sealed class CaptureServiceTests
{
    [Fact]
    public void Settings_Default_IsTheScreensDpi()
    {
        var settings = new CaptureSettings();

        Assert.Equal(0, settings.DpiX);
        Assert.Equal(0, settings.DpiY);
    }

    [StaFact]
    public void CaptureVisual_DefaultSettings_UsesTheVisualsOwnDpi()
    {
        var visual = CreateArrangedBorder(100, 50);
        var dpi = VisualTreeHelper.GetDpi(visual);

        var bitmap = new CaptureService().CaptureVisual(visual);

        Assert.Equal(dpi.PixelsPerInchX, bitmap.DpiX, 3);
        Assert.Equal(dpi.PixelsPerInchY, bitmap.DpiY, 3);
        Assert.Equal((int)System.Math.Round(100 * dpi.DpiScaleX), bitmap.PixelWidth);
        Assert.Equal((int)System.Math.Round(50 * dpi.DpiScaleY), bitmap.PixelHeight);
    }

    [StaFact]
    public void CaptureVisual_96Dpi_HasOnePixelPerUnit()
    {
        var bitmap = new CaptureService().CaptureVisual(
            CreateArrangedBorder(100, 50),
            new CaptureSettings { DpiX = 96, DpiY = 96 });

        Assert.Equal(96, bitmap.DpiX, 3);
        Assert.Equal(100, bitmap.PixelWidth);
        Assert.Equal(50, bitmap.PixelHeight);
    }

    [StaFact]
    public void CaptureVisual_DpiBelowOne_UsesTheVisualsOwnDpi()
    {
        var visual = CreateArrangedBorder(100, 50);
        var dpi = VisualTreeHelper.GetDpi(visual);

        var bitmap = new CaptureService().CaptureVisual(visual, new CaptureSettings { DpiX = 0, DpiY = 0 });

        Assert.Equal(dpi.PixelsPerInchX, bitmap.DpiX, 3);
        Assert.Equal(dpi.PixelsPerInchY, bitmap.DpiY, 3);
        Assert.Equal((int)System.Math.Round(100 * dpi.DpiScaleX), bitmap.PixelWidth);
        Assert.Equal((int)System.Math.Round(50 * dpi.DpiScaleY), bitmap.PixelHeight);
    }

    [StaFact]
    public void CaptureVisual_GivenDpi_IsUsed()
    {
        var bitmap = new CaptureService().CaptureVisual(
            CreateArrangedBorder(100, 50),
            new CaptureSettings { DpiX = 192, DpiY = 192 });

        Assert.Equal(192, bitmap.DpiX, 3);
        Assert.Equal(200, bitmap.PixelWidth);
        Assert.Equal(100, bitmap.PixelHeight);
    }

    [StaFact]
    public void CaptureVisual_NothingToDraw_GivesOneTransparentPixel()
    {
        var bitmap = new CaptureService().CaptureVisual(new Border());

        Assert.Equal(1, bitmap.PixelWidth);
        Assert.Equal(1, bitmap.PixelHeight);
    }

    [StaFact]
    public void CaptureRegion_PartlyOutside_IsCutToTheVisual()
    {
        var bitmap = new CaptureService().CaptureRegion(
            CreateArrangedBorder(100, 50),
            new Int32Rect(80, 40, 50, 50),
            new CaptureSettings { DpiX = 96, DpiY = 96 });

        Assert.Equal(20, bitmap.PixelWidth);
        Assert.Equal(10, bitmap.PixelHeight);
    }

    [StaFact]
    public void CaptureRegion_WhollyOutside_GivesOneTransparentPixel()
    {
        var bitmap = new CaptureService().CaptureRegion(
            CreateArrangedBorder(100, 50),
            new Int32Rect(500, 500, 10, 10));

        Assert.Equal(1, bitmap.PixelWidth);
        Assert.Equal(1, bitmap.PixelHeight);
    }

    /// <summary>
    /// The region is in pixels of the captured image: at 192 DPI a 100 x 50 visual is 200 x 100 pixels.
    /// </summary>
    [StaFact]
    public void CaptureRegion_IsInPixelsOfTheCapturedImage()
    {
        var bitmap = new CaptureService().CaptureRegion(
            CreateArrangedBorder(100, 50),
            new Int32Rect(100, 50, 100, 50),
            new CaptureSettings { DpiX = 192, DpiY = 192 });

        Assert.Equal(100, bitmap.PixelWidth);
        Assert.Equal(50, bitmap.PixelHeight);
    }

    private static Border CreateArrangedBorder(
        double width,
        double height)
    {
        var border = new Border
        {
            Width = width,
            Height = height,
            Background = Brushes.SteelBlue,
        };

        border.Measure(new Size(width, height));
        border.Arrange(new Rect(0, 0, width, height));
        return border;
    }
}