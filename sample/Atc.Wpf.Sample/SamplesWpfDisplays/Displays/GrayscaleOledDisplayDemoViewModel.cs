namespace Atc.Wpf.Sample.SamplesWpfDisplays.Displays;

public sealed partial class GrayscaleOledDisplayDemoViewModel : DisplayFamilyDemoViewModelBase
{
    /// <summary>
    /// Text mode shows a still picture, Frame mode streams into another buffer and Replay mode emulates the chip on a third,
    /// so the three never disturb each other (the control has no text of its own).
    /// </summary>
    private readonly GrayscaleFrameBuffer stillBuffer = new(256, 64);
    private readonly GrayscaleFrameBuffer frameBuffer = new(256, 64);
    private readonly GrayscaleFrameBuffer replayBuffer = new(256, 64);
    private readonly GrayscaleFrameBuffer scratch = new(256, 64);
    private double ballX = 40;
    private double ballY = 20;
    private double ballVelocityX = 2.3;
    private double ballVelocityY = 1.1;
    private int frameCount;

    [ObservableProperty(AfterChangedCallback = nameof(ApplyPreset))]
    private GrayscaleOledDisplayPreset selectedPreset = GrayscaleOledDisplayPreset.All[0];

    [PropertyDisplay("Size and Chip", "Module", 1)]
    [PropertyEditorHint(EditorHint.ReadOnly)]
    [ObservableProperty]
    private string moduleInfo = "256 x 64, SSD1322";

    [ObservableProperty]
    private int pixelColumns = 256;

    [ObservableProperty]
    private int pixelRows = 64;

    [PropertyDisplay("Color", "Module", 2)]
    [ObservableProperty]
    private OledDisplayColor color = OledDisplayColor.White;

    [PropertyDisplay("Unlit Pixel Opacity", "Module", 3)]
    [PropertyRange(0, 0.3, 0.01)]
    [PropertyEditorHint(EditorHint.Slider)]
    [ObservableProperty]
    private double ghostOpacity;

    [PropertyDisplay("Show Bezel", "Module", 4)]
    [ObservableProperty]
    private bool showBezel = true;

    [PropertyDisplay("Contrast (Text and Frame)", "Display", 1)]
    [PropertyRange(0, 255, 1)]
    [PropertyEditorHint(EditorHint.Slider)]
    [ObservableProperty(AfterChangedCallback = nameof(ApplyDisplayState))]
    private int contrast = 0x9F;

    [PropertyDisplay("Display On (Text and Frame)", "Display", 2)]
    [ObservableProperty(AfterChangedCallback = nameof(ApplyDisplayState))]
    private bool isDisplayOn = true;

    [PropertyDisplay("Inverted", "Display", 3)]
    [ObservableProperty]
    private bool isInverted;

    [PropertyDisplay("Text", "Content", 2)]
    [PropertyEditorHint(EditorHint.MultiLineText)]
    [ObservableProperty(AfterChangedCallback = nameof(DrawStill))]
    private string text = "Hello, ESP32!\n16 grey levels";

    public GrayscaleOledDisplayDemoViewModel()
        : base(TimeSpan.FromMilliseconds(1000.0 / 30))
    {
        ApplyDisplayState();
        DrawStill();
    }

    /// <summary>
    /// Gets the presets of the common modules.
    /// </summary>
    public IReadOnlyList<GrayscaleOledDisplayPreset> Presets
        => GrayscaleOledDisplayPreset.All;

    /// <summary>
    /// Gets the buffer the control shows: the still picture in Text mode, the frame stream or the emulator's buffer.
    /// </summary>
    public GrayscaleFrameBuffer ActiveBuffer
        => FeedMode switch
        {
            GraphicDisplayFeedMode.Frame => frameBuffer,
            GraphicDisplayFeedMode.Replay => replayBuffer,
            _ => stillBuffer,
        };

    /// <inheritdoc />
    protected override void OnFeedModeChanged()
        => RaisePropertyChanged(nameof(ActiveBuffer));

    /// <summary>
    /// As a device that sends its 4-bit frame buffer (Adafruit_SSD1327 getBuffer() as a GrayArea of the whole frame): the level bars
    /// scrolling along the bottom, a counter and a shaded ball.
    /// </summary>
    protected override void OnFrameTick()
    {
        var width = frameBuffer.Width;
        var height = frameBuffer.Height;
        var radius = BallRadius(width, height);
        var barHeight = System.Math.Max(height / 6, 4);
        var floor = height - barHeight - 1;

        ballX += ballVelocityX;
        ballY += ballVelocityY;

        if (ballX < radius || ballX > width - radius)
        {
            ballVelocityX = -ballVelocityX;
            ballX = System.Math.Clamp(ballX, radius, width - radius);
        }

        if (ballY < radius || ballY > floor - radius)
        {
            ballVelocityY = -ballVelocityY;
            ballY = System.Math.Clamp(ballY, radius, System.Math.Max(radius, floor - radius));
        }

        frameCount++;

        if (scratch.Width != width || scratch.Height != height)
        {
            scratch.Resize(width, height);
        }

        using (scratch.BeginBatch())
        {
            scratch.Clear();
            GrayscaleOledScene.DrawText(scratch, 2, 2, frameCount.ToString(CultureInfo.InvariantCulture), GrayscaleFrameBuffer.MaxLevel);
            GrayscaleOledScene.DrawLevelBars(scratch, height - barHeight, barHeight, frameCount);
            GrayscaleOledScene.FillShadedBall(scratch, ballX, ballY, radius);
        }

        frameBuffer.LoadFrame(scratch.GetFrame());
    }

    /// <summary>
    /// A new controller applies the power-on state (display off, dark RAM), as on a module that was just powered.
    /// </summary>
    protected override (IDisposable Owner, string Status) CreateReplay(
        ICollection<(string Description, Action Apply)> steps)
    {
        ArgumentNullException.ThrowIfNull(steps);

        var preset = SelectedPreset;
        var controller = preset.CreateController(replayBuffer);
        var picture = new GrayscaleFrameBuffer(preset.Columns, preset.Rows);
        var radius = BallRadius(preset.Columns, preset.Rows);

        using (picture.BeginBatch())
        {
            GrayscaleOledScene.DrawStill(picture, "Hello ESP32\n" + preset.Chip.ToString().ToUpperInvariant());
            GrayscaleOledScene.FillShadedBall(picture, preset.Columns - radius - 4, radius + 2, radius);
        }

        return (controller, GrayscaleOledDisplayCaptures.AddReplay(steps, preset, controller, picture));
    }

    private static double BallRadius(
        int width,
        int height)
        => System.Math.Max(4, System.Math.Min(width, height) / 6.0);

    private void ApplyPreset()
    {
        var preset = SelectedPreset;

        // The view model's buffers are resized first, so a frame tick never meets a buffer of the old size.
        stillBuffer.Resize(preset.Columns, preset.Rows);
        frameBuffer.Resize(preset.Columns, preset.Rows);
        replayBuffer.Resize(preset.Columns, preset.Rows);

        PixelColumns = preset.Columns;
        PixelRows = preset.Rows;
        Color = preset.Color;
        ModuleInfo = string.Create(
            CultureInfo.InvariantCulture,
            $"{preset.Columns} x {preset.Rows}, {preset.Chip.ToString().ToUpperInvariant()}");

        ballX = preset.Columns / 3.0;
        ballY = preset.Rows / 3.0;
        DrawStill();

        // The module's chip and wiring changed: play its library's capture again.
        ReloadReplayIfActive();
    }

    private void ApplyDisplayState()
    {
        foreach (var target in new[] { stillBuffer, frameBuffer })
        {
            target.Contrast = (byte)Contrast;
            target.IsDisplayOn = IsDisplayOn;
        }
    }

    private void DrawStill()
    {
        using (stillBuffer.BeginBatch())
        {
            GrayscaleOledScene.DrawStill(stillBuffer, Text);
        }
    }
}