namespace Atc.Wpf.Tests.Controls.Media;

public sealed class SvgImageTests : IDisposable
{
    /// <summary>
    /// A square filled through the paint server "fillBrush" (a blue gradient).
    /// </summary>
    private const string GradientSquareSvg = """
        <svg viewBox="0 0 10 10" xmlns="http://www.w3.org/2000/svg">
          <defs>
            <linearGradient id="fillBrush">
              <stop offset="0" stop-color="#0000FF" />
              <stop offset="1" stop-color="#0000FF" />
            </linearGradient>
          </defs>
          <rect width="10" height="10" fill="url(#fillBrush)" />
        </svg>
        """;

    /// <summary>
    /// A diagonal line with a 2 wide red stroke.
    /// </summary>
    private const string StrokedLineSvg = """
        <svg viewBox="0 0 10 10" xmlns="http://www.w3.org/2000/svg">
          <line x1="0" y1="0" x2="10" y2="10" stroke="#FF0000" stroke-width="2" />
        </svg>
        """;

    private readonly string svgFile;

    public SvgImageTests()
    {
        svgFile = Path.Combine(Path.GetTempPath(), $"atc-svgimage-{Guid.NewGuid():N}.svg");
        File.WriteAllText(svgFile, GradientSquareSvg);
    }

    public void Dispose()
    {
        File.Delete(svgFile);
        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
    }

    [StaFact]
    public void LoadedLikeXaml_WithoutCustomBrushes_UsesThePaintServerFromTheSvg()
    {
        var sut = LoadLikeXaml(customBrushes: null);

        Assert.Equal(Colors.Blue, CenterColor(sut));
    }

    [StaFact]
    public void LoadedLikeXaml_CustomBrushForAPaintServer_IsUsedInsteadOfTheSvgBrush()
    {
        var sut = LoadLikeXaml(new Dictionary<string, Brush>(StringComparer.Ordinal) { ["fillBrush"] = Brushes.Red });

        Assert.Equal(Colors.Red, CenterColor(sut));
    }

    [StaFact]
    public void LoadedLikeXaml_CustomBrushForAPaintServer_IsKeptInCustomBrushes()
    {
        var sut = LoadLikeXaml(new Dictionary<string, Brush>(StringComparer.Ordinal) { ["fillBrush"] = Brushes.Red });

        Assert.Same(Brushes.Red, sut.CustomBrushes["fillBrush"]);
    }

    [StaFact]
    public void LoadedLikeXaml_WithoutCustomBrushes_ExposesTheSvgPaintServersInCustomBrushes()
    {
        var sut = LoadLikeXaml(customBrushes: null);

        Assert.True(sut.CustomBrushes.ContainsKey("fillBrush"));
    }

    [StaFact]
    public void LoadedLikeXaml_CustomBrushEditedInPlaceThenReRendered_IsUsed()
    {
        var sut = LoadLikeXaml(customBrushes: null);

        sut.CustomBrushes["fillBrush"] = Brushes.Red;
        sut.ReRenderSvg();

        Assert.Equal(Colors.Red, CenterColor(sut));
    }

    [StaFact]
    public void FileSource_MissingFile_RaisesImageFailedInsteadOfThrowing()
    {
        var sut = new SvgImage();
        var failures = new List<Exception>();
        sut.ImageFailed += (_, e) => failures.Add(e.ErrorException);
        var missingFile = Path.Combine(Path.GetTempPath(), $"atc-svgimage-missing-{Guid.NewGuid():N}.svg");

        sut.BeginInit();
        sut.FileSource = missingFile;
        sut.EndInit();

        Assert.IsType<FileNotFoundException>(Assert.Single(failures));
        Assert.Empty(Assert.IsType<DrawingGroup>(sut.CurrentDrawing).Children);
    }

    [StaFact]
    public void FileSource_MalformedSvg_RaisesImageFailedInsteadOfThrowing()
    {
        File.WriteAllText(svgFile, "<svg xmlns=\"http://www.w3.org/2000/svg\"><rect");
        var failures = new List<Exception>();
        var sut = new SvgImage { Width = 20, Height = 20 };
        sut.BeginInit();
        sut.ImageFailed += (_, e) => failures.Add(e.ErrorException);
        sut.FileSource = svgFile;

        sut.EndInit();

        Assert.IsType<XmlException>(Assert.Single(failures));
        Assert.Empty(Assert.IsType<DrawingGroup>(sut.CurrentDrawing).Children);
    }

    [StaFact]
    public void ImageFailed_IsARoutedEventThatBubbles()
    {
        var sut = new SvgImage();
        var parent = new Border { Child = sut };
        Exception? failure = null;
        parent.AddHandler(SvgImage.ImageFailedEvent, new EventHandler<SvgImageFailedEventArgs>((_, e) => failure = e.ErrorException));

        sut.BeginInit();
        sut.FileSource = Path.Combine(Path.GetTempPath(), $"atc-svgimage-missing-{Guid.NewGuid():N}.svg");
        sut.EndInit();

        Assert.IsType<FileNotFoundException>(failure);
    }

    [StaFact]
    public void Source_AbsolutePackUri_IsAcceptedAndAMissingResourceRaisesImageFailed()
    {
        var sut = new SvgImage();
        var failures = new List<Exception>();
        sut.ImageFailed += (_, e) => failures.Add(e.ErrorException);

        sut.BeginInit();
        sut.Source = "pack://application:,,,/Atc.Wpf.Tests;component/Missing.svg";
        sut.EndInit();

        var failure = Assert.Single(failures);
        Assert.IsNotType<UriFormatException>(failure);
    }

    [StaFact]
    public void FileSource_FixedAfterAFailure_ShowsTheImage()
    {
        var sut = new SvgImage { Width = 20, Height = 20 };
        sut.BeginInit();
        sut.FileSource = Path.Combine(Path.GetTempPath(), $"atc-svgimage-missing-{Guid.NewGuid():N}.svg");
        sut.EndInit();

        sut.FileSource = svgFile;

        Assert.NotEmpty(Assert.IsType<DrawingGroup>(sut.CurrentDrawing).Children);
    }

    [StaFact]
    public void OverrideStrokeWidth_ClearedAfterLoad_RestoresTheSvgStrokeWidth()
    {
        File.WriteAllText(svgFile, StrokedLineSvg);
        var sut = LoadLikeXaml(customBrushes: null);
        sut.OverrideStrokeWidth = 5;
        Assert.Equal(5d, PenThickness(sut.CurrentDrawing!));

        sut.OverrideStrokeWidth = null;

        Assert.Equal(2d, PenThickness(sut.CurrentDrawing!));
    }

    /// <summary>
    /// XAML sets the properties between BeginInit and EndInit, so the image loads in OnInitialized.
    /// </summary>
    private SvgImage LoadLikeXaml(Dictionary<string, Brush>? customBrushes)
    {
        var svgImage = new SvgImage { Width = 20, Height = 20 };
        svgImage.BeginInit();

        if (customBrushes is not null)
        {
            svgImage.CustomBrushes = customBrushes;
        }

        svgImage.FileSource = svgFile;
        svgImage.EndInit();
        return svgImage;
    }

    private static double PenThickness(Drawing drawing)
        => drawing switch
        {
            GeometryDrawing geometryDrawing => geometryDrawing.Pen.Thickness,
            DrawingGroup group => PenThickness(group.Children.Single()),
            _ => throw new InvalidOperationException("No geometry drawing"),
        };

    /// <summary>
    /// Hosted in a window that is never shown, so the image renders as it does in an application.
    /// </summary>
    private static Color CenterColor(FrameworkElement element)
    {
        var root = new Border { Width = 20, Height = 20, Child = element };
        using var source = new HwndSource(new HwndSourceParameters("SvgImageTests") { WindowStyle = 0 })
        {
            SizeToContent = SizeToContent.WidthAndHeight,
            RootVisual = root,
        };
        Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);

        var bitmap = new RenderTargetBitmap(20, 20, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(root);

        var pixel = new byte[4];
        bitmap.CopyPixels(new Int32Rect(10, 10, 1, 1), pixel, 4, 0);
        return Color.FromArgb(pixel[3], pixel[2], pixel[1], pixel[0]);
    }
}