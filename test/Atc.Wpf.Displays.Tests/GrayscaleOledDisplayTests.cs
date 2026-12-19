namespace Atc.Wpf.Displays.Tests;

public sealed class GrayscaleOledDisplayTests
{
    private const int RenderWidth = 640;
    private const int RenderHeight = 320;
    private static readonly Color PanelColor = Color.FromRgb(0x00, 0x00, 0x00);
    private static readonly Color LitColor = Color.FromRgb(0xFF, 0xFF, 0xFF);

    [StaFact]
    public void Level15_IsDrawnWithTheLitColour()
    {
        var sut = CreateSut();
        sut.Buffer.SetLevel(3, 2, 15);

        var pixels = Render(sut);
        var layout = CreateLayout(sut);

        Assert.Equal(LitColor, pixels(Centre(layout.GetDotRect(3, 2))));
    }

    [StaFact]
    public void Level8_IsDrawnAtAboutHalfBrightness()
    {
        var sut = CreateSut();
        sut.Buffer.SetLevel(3, 2, 8);

        var pixels = Render(sut);
        var layout = CreateLayout(sut);
        var dot = pixels(Centre(layout.GetDotRect(3, 2)));

        // 8 of 15 levels of white over a black panel.
        AssertChannel(255 * 8 / 15, dot.R);
        AssertChannel(255 * 8 / 15, dot.G);
        AssertChannel(255 * 8 / 15, dot.B);
    }

    [StaFact]
    public void Level0_IsUnlit()
    {
        var sut = CreateSut();
        sut.Buffer.SetLevel(3, 2, 15);
        sut.Buffer.SetLevel(3, 2, 0);

        var pixels = Render(sut);
        var layout = CreateLayout(sut);

        Assert.Equal(PanelColor, pixels(Centre(layout.GetDotRect(3, 2))));
    }

    [StaFact]
    public void EveryLevel_IsBrighterThanTheOneBelow()
    {
        var sut = CreateSut();

        for (var level = 0; level <= 15; level++)
        {
            sut.Buffer.SetLevel(level, 0, level);
        }

        var pixels = Render(sut);
        var layout = CreateLayout(sut);

        var previous = -1;

        for (var level = 0; level <= 15; level++)
        {
            int red = pixels(Centre(layout.GetDotRect(level, 0))).R;
            Assert.True(red > previous, $"level {level} is {red}, not brighter than {previous}");
            previous = red;
        }
    }

    [StaFact]
    public void Level8_WithAGradientLitBrush_IsDrawnAtAboutHalfBrightness()
    {
        var sut = CreateSut();
        sut.LitDotBrush = new LinearGradientBrush(LitColor, LitColor, 0);
        sut.Buffer.SetLevel(3, 2, 8);

        var pixels = Render(sut);
        var layout = CreateLayout(sut);

        AssertChannel(255 * 8 / 15, pixels(Centre(layout.GetDotRect(3, 2))).R);
    }

    [StaFact]
    public void Color_Yellow_DrawsLevel15WithTheYellowInk()
    {
        var sut = new GrayscaleOledDisplay { Color = OledDisplayColor.Yellow, ShowBezel = false };
        sut.Buffer.Contrast = 255;
        sut.Buffer.SetLevel(0, 0, 15);
        var (_, yellow) = OledDisplayPalette.Get(OledDisplayColor.Yellow);

        var pixels = Render(sut);
        var layout = CreateLayout(sut);

        Assert.Equal(yellow, pixels(Centre(layout.GetDotRect(0, 0))));
    }

    [StaFact]
    public void IsInverted_XorsWithTheBufferInvert()
    {
        var sut = CreateSut();
        sut.Buffer.SetLevel(0, 0, 15);
        sut.Buffer.SetLevel(1, 0, 4);

        sut.IsInverted = true;
        var pixels = Render(sut);
        var layout = CreateLayout(sut);

        Assert.Equal(PanelColor, pixels(Centre(layout.GetDotRect(0, 0))));
        AssertChannel(255 * 11 / 15, pixels(Centre(layout.GetDotRect(1, 0))).R);
        Assert.Equal(LitColor, pixels(Centre(layout.GetDotRect(2, 0))));

        sut.Buffer.IsInverted = true;
        pixels = Render(sut);

        Assert.Equal(LitColor, pixels(Centre(layout.GetDotRect(0, 0))));
        Assert.Equal(PanelColor, pixels(Centre(layout.GetDotRect(2, 0))));
    }

    [StaFact]
    public void DisplayOff_ShowsOnlyThePanel()
    {
        var sut = CreateSut();
        sut.Buffer.SetLevel(0, 0, 15);

        sut.Buffer.IsDisplayOn = false;
        var pixels = Render(sut);
        var layout = CreateLayout(sut);

        Assert.Equal(PanelColor, pixels(Centre(layout.GetDotRect(0, 0))));
    }

    [StaFact]
    public void Contrast_MapsToBrightness()
    {
        var sut = new GrayscaleOledDisplay();

        Assert.Equal(0.4 + (0.6 * 0x7F / 255.0), sut.Brightness, 6);

        sut.Buffer.Contrast = 0;
        Assert.Equal(0.4, sut.Brightness, 6);

        sut.Buffer.Contrast = 255;
        Assert.Equal(1.0, sut.Brightness, 6);
    }

    [StaFact]
    public void Contrast_ChangedOnAWorkerThread_ReachesBrightness()
    {
        var sut = new GrayscaleOledDisplay();
        var buffer = sut.Buffer;

        Task.Run(() => buffer.Contrast = 0).Wait();
        Pump();

        Assert.Equal(0.4, sut.Brightness, 6);
    }

    [StaFact]
    public void PixelSize_IsCoerced()
    {
        var sut = new GrayscaleOledDisplay { PixelColumns = 999, PixelRows = 0 };

        Assert.Equal(256, sut.PixelColumns);
        Assert.Equal(1, sut.PixelRows);
        Assert.Equal(256, sut.Buffer.Width);
        Assert.Equal(1, sut.Buffer.Height);
    }

    [StaFact]
    public void ExternalBuffer_IsResizedToThePixelSize()
    {
        var buffer = new GrayscaleFrameBuffer(16, 16);

        var sut = new GrayscaleOledDisplay { PixelColumns = 128, PixelRows = 128, Buffer = buffer };

        Assert.Same(buffer, sut.Buffer);
        Assert.Equal(128, buffer.Width);
        Assert.Equal(128, buffer.Height);
    }

    [StaFact]
    public void Buffer_SetToNull_ReturnsToTheOwnBuffer()
    {
        var sut = new GrayscaleOledDisplay();
        var own = sut.Buffer;
        sut.Buffer = new GrayscaleFrameBuffer();

        sut.Buffer = null!;

        Assert.Same(own, sut.Buffer);
    }

    [StaFact]
    public void OldBuffer_ChangesNoLongerReachTheControl()
    {
        var sut = CreateSut();
        var old = sut.Buffer;
        sut.Buffer = new GrayscaleFrameBuffer();

        old.SetLevel(0, 0, 15);
        var pixels = Render(sut);
        var layout = CreateLayout(sut);

        Assert.Equal(PanelColor, pixels(Centre(layout.GetDotRect(0, 0))));
    }

    [StaFact]
    public void FramesFromAWorkerThread_AreCoalescedIntoOneRedraw()
    {
        var sut = CreateSut();
        sut.Width = RenderWidth;
        sut.Height = RenderHeight;
        var window = CreateOffScreenWindow(sut);

        try
        {
            window.Show();
            Pump();

            var buffer = sut.Buffer;
            var snapshots = 0;
            sut.SnapshotTakenForTests = () => snapshots++;

            Task.Run(() =>
            {
                for (var i = 0; i < 100; i++)
                {
                    var frame = new byte[128 * 64];
                    frame[i] = 0xF0;
                    buffer.LoadFrame(frame);
                }
            }).Wait();

            Pump();

            Assert.Equal(1, snapshots);
            sut.SnapshotTakenForTests = null;

            // The last frame lit only pixel (198, 0).
            var pixels = Render(sut);
            var layout = CreateLayout(sut);
            Assert.Equal(LitColor, pixels(Centre(layout.GetDotRect(198, 0))));
            Assert.Equal(PanelColor, pixels(Centre(layout.GetDotRect(196, 0))));
        }
        finally
        {
            window.Close();
            Pump();
        }
    }

    [StaFact]
    public void BoundBuffer_InAWindow_RaisesNoBindingErrors()
    {
        using var capture = Atc.Wpf.Testing.BindingTraceCapture.Start();
        var model = new BufferHolder { Buffer = new GrayscaleFrameBuffer(128, 128) };
        var sut = new GrayscaleOledDisplay { DataContext = model, PixelColumns = 128, PixelRows = 128 };
        sut.SetBinding(GrayscaleOledDisplay.BufferProperty, new Binding(nameof(BufferHolder.Buffer)));
        var window = CreateOffScreenWindow(sut);

        try
        {
            window.Show();
            model.Buffer.SetLevel(5, 5, 9);
            Pump();

            Assert.Same(model.Buffer, sut.Buffer);
            capture.ThrowIfAny();
        }
        finally
        {
            window.Close();
            Pump();
        }
    }

    [StaFact]
    public void Render_AtZeroSize_DoesNotThrow()
    {
        var sut = new GrayscaleOledDisplay();
        sut.Buffer.SetLevel(0, 0, 9);
        sut.Measure(new Size(0, 0));
        sut.Arrange(new Rect(0, 0, 0, 0));

        var bitmap = new RenderTargetBitmap(1, 1, 96, 96, PixelFormats.Pbgra32);
        var exception = Record.Exception(() => bitmap.Render(sut));

        Assert.Null(exception);
    }

    [StaFact]
    public void AutomationPeer_NamesTheResolution()
    {
        var sut = new GrayscaleOledDisplay { PixelColumns = 128, PixelRows = 128 };

        var peer = UIElementAutomationPeer.CreatePeerForElement(sut);

        Assert.IsType<GrayscaleOledDisplayAutomationPeer>(peer);
        Assert.Equal("Grayscale OLED 128x128", peer.GetName());
        Assert.Equal(nameof(GrayscaleOledDisplay), peer.GetClassName());
    }

    private static void AssertChannel(
        int expected,
        byte actual)
        => Assert.InRange(actual, expected - 3, expected + 3);

    private static GrayscaleOledDisplay CreateSut()
    {
        var sut = new GrayscaleOledDisplay
        {
            ShowBezel = false,
            PanelBrush = new SolidColorBrush(PanelColor),
            LitDotBrush = new SolidColorBrush(LitColor),
        };
        sut.Buffer.Contrast = 255;
        return sut;
    }

    private static Window CreateOffScreenWindow(GrayscaleOledDisplay content)
        => new()
        {
            Content = content,
            Left = -10000,
            Top = -10000,
            SizeToContent = SizeToContent.WidthAndHeight,
            ShowActivated = false,
            ShowInTaskbar = false,
            WindowStyle = WindowStyle.None,
        };

    private static void Pump()
        => Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);

    private static DotMatrixLayout CreateLayout(GrayscaleOledDisplay sut)
        => DotMatrixLayout.Create(sut.CurrentGeometry, sut.ShowBezel, new Size(RenderWidth, RenderHeight), sut.Stretch);

    private static Point Centre(Rect rect)
        => new(rect.X + (rect.Width / 2), rect.Y + (rect.Height / 2));

    private static Func<Point, Color> Render(FrameworkElement sut)
    {
        // Buffer changes are drawn by a redraw queued on the dispatcher.
        Pump();
        sut.Width = RenderWidth;
        sut.Height = RenderHeight;
        sut.Measure(new Size(RenderWidth, RenderHeight));
        sut.Arrange(new Rect(0, 0, RenderWidth, RenderHeight));
        sut.UpdateLayout();

        var bitmap = new RenderTargetBitmap(RenderWidth, RenderHeight, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(sut);
        var bytes = new byte[RenderWidth * RenderHeight * 4];
        bitmap.CopyPixels(bytes, RenderWidth * 4, 0);

        return point =>
        {
            var i = (((int)point.Y * RenderWidth) + (int)point.X) * 4;
            var alpha = bytes[i + 3];

            return alpha == 0
                ? Colors.Transparent
                : Color.FromArgb(
                    alpha,
                    (byte)System.Math.Min(255, bytes[i + 2] * 255 / alpha),
                    (byte)System.Math.Min(255, bytes[i + 1] * 255 / alpha),
                    (byte)System.Math.Min(255, bytes[i] * 255 / alpha));
        };
    }

    private sealed class BufferHolder
    {
        public GrayscaleFrameBuffer Buffer { get; init; } = null!;
    }
}