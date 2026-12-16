namespace Atc.Wpf.Displays;

/// <summary>
/// A greyscale graphic OLED module (SSD1322 up to 256 x 64 and more, SSD1327 up to 128 x 128) with 16 grey levels per pixel, drawn
/// dot by dot, so a screen can mirror the display of an ESP32 or Raspberry Pi project exactly.
/// </summary>
/// <remarks>
/// <para>
/// The control shows a <see cref="GrayscaleFrameBuffer"/>, the picture and display state of the chip. An emulator that drives the
/// same buffer (<see cref="Ssd1322Controller"/>, <see cref="Ssd1327Controller"/>, a <see cref="DisplayMirrorReceiver"/>) is shown as
/// it writes.
/// </para>
/// <para>
/// A pixel of level 1 to 15 is drawn with the lit colour at that share of full brightness (level 8 at 8 / 15); level 0 is dark. When
/// the buffer's <see cref="GrayscaleFrameBuffer.IsInverted"/> XOR <see cref="IsInverted"/> is set, level <c>L</c> is drawn as
/// <c>15 - L</c>. When the display is off every pixel is dark.
/// </para>
/// <para>
/// The control drives <see cref="DotMatrixDisplayBase.Brightness"/> from the buffer's <see cref="GrayscaleFrameBuffer.Contrast"/>, as
/// <see cref="OledDisplay"/> does: <c>0.4 + 0.6 * Contrast / 255</c>.
/// </para>
/// <para>
/// The colours come from <see cref="Color"/>; a brush, dot shape or ghost opacity set on the control (locally, by a style or a
/// binding) wins over the preset. The grey levels are the lit brush drawn see-through, so a gradient brush works too. Greyscale
/// modules have one colour: <see cref="OledDisplayColor.YellowBlue"/> is drawn blue.
/// </para>
/// <para>
/// Buffer changes may come from any thread; they are drawn on the UI thread, at most once per frame.
/// </para>
/// </remarks>
public sealed partial class GrayscaleOledDisplay : DotMatrixDisplayBase
{
    private const int MinPixelColumns = 1;
    private const int MinPixelRows = 1;
    private const int LitLevelCount = GrayscaleFrameBuffer.MaxLevel;
    private const double DotGap = 0.15;
    private const double OledDotCornerRadius = 0.1;
    private const double MinContrastBrightness = 0.4;
    private const double ContrastBrightnessRange = 0.6;
    private const double MaxContrast = 255.0;
    private const int NoContrast = -1;
    private const int MaxBrightnessAttempts = 3;

    private readonly GrayscaleFrameBuffer ownBuffer;
    private readonly Brush?[] levelBrushes = new Brush?[LitLevelCount];

    /// <summary>The number of pixel columns of the module, 1 to 256.</summary>
    [DependencyProperty(
        DefaultValue = 256,
        Flags = FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender,
        PropertyChangedCallback = nameof(OnPixelSizeChanged),
        CoerceValueCallback = nameof(CoercePixelColumns))]
    private int pixelColumns;

    /// <summary>The number of pixel rows of the module, 1 to 128.</summary>
    [DependencyProperty(
        DefaultValue = 64,
        Flags = FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender,
        PropertyChangedCallback = nameof(OnPixelSizeChanged),
        CoerceValueCallback = nameof(CoercePixelRows))]
    private int pixelRows;

    /// <summary>The colour preset of the module.</summary>
    [DependencyProperty(
        DefaultValue = OledDisplayColor.White,
        PropertyChangedCallback = nameof(OnColorChanged))]
    private OledDisplayColor color;

    /// <summary>Whether the levels are shown inverted; XORed with the buffer's <see cref="GrayscaleFrameBuffer.IsInverted"/>.</summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnDotsAffectingChanged))]
    private bool isInverted;

    /// <summary>
    /// The picture to show. The control creates its own; set one (e.g. bound to a view model that runs an emulator) to show it.
    /// A supplied buffer is resized to <see cref="PixelColumns"/> by <see cref="PixelRows"/>; <see langword="null"/> returns to the
    /// control's own buffer.
    /// </summary>
    [DependencyProperty(
        PropertyChangedCallback = nameof(OnBufferChanged),
        CoerceValueCallback = nameof(CoerceBuffer))]
    private GrayscaleFrameBuffer buffer;

    private DotMatrixGeometry? geometry;
    private GrayscaleFrameBuffer? subscribedBuffer;
    private Brush? levelBrushesSource;
    private byte[] snapshotLevels = [];
    private int snapshotWidth;
    private int snapshotHeight;
    private bool isSnapshotDisplayOn;
    private bool isSnapshotInverted;
    private int contentVersion;
    private int appliedContrast = NoContrast;
    private int isBrightnessUpdatePending;

    /// <summary>
    /// Initializes a new instance of the <see cref="GrayscaleOledDisplay"/> class: a 256 x 64 white greyscale OLED.
    /// </summary>
    public GrayscaleOledDisplay()
    {
        ownBuffer = new GrayscaleFrameBuffer(PixelColumns, PixelRows);

        CoerceValue(BufferProperty);
        ApplyPreset();
    }

    /// <summary>Gets or sets an action run after the snapshot of the buffer is taken, once per redraw; tests only.</summary>
    internal Action? SnapshotTakenForTests { get; set; }

    /// <summary>Gets the dot grid the control draws.</summary>
    internal DotMatrixGeometry CurrentGeometry => GetGeometry();

    /// <inheritdoc />
    /// <remarks>One zone per lit level, 1 to 15.</remarks>
    protected override int ColorZoneCount
        => LitLevelCount;

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new GrayscaleOledDisplayAutomationPeer(this);

    /// <inheritdoc />
    protected override DotMatrixGeometry GetGeometry()
    {
        var columnCount = PixelColumns;
        var rowCount = PixelRows;
        if (geometry is null ||
            geometry.DotColumns != columnCount ||
            geometry.DotRows != rowCount)
        {
            geometry = new DotMatrixGeometry(
                columnCount,
                rowCount,
                CellWidth: 0,
                CellHeight: 0,
                DotGap,
                CellGapX: 0,
                CellGapY: 0);
        }

        return geometry;
    }

    /// <inheritdoc />
    protected override void OnRender(DrawingContext drawingContext)
    {
        // A buffer change that lands after the snapshot sets the base's dirty flag, which the base then clears while it draws
        // the older snapshot; the version check marks the dots dirty again so the next frame draws the change.
        var version = Volatile.Read(ref contentVersion);
        TakeSnapshot();
        SnapshotTakenForTests?.Invoke();
        base.OnRender(drawingContext);

        if (Volatile.Read(ref contentVersion) != version)
        {
            InvalidateDots();
        }
    }

    /// <inheritdoc />
    protected override bool IsDotLit(
        int x,
        int y)
        => GetShownLevel(x, y) > 0;

    /// <inheritdoc />
    protected override int GetDotColorZone(
        int x,
        int y)
        => GetShownLevel(x, y) - 1;

    /// <inheritdoc />
    /// <remarks>Zone <c>n</c> is level <c>n + 1</c>: the lit brush at <c>(n + 1) / 15</c> of its opacity.</remarks>
    protected override Brush? GetZoneLitDotBrush(int zone)
    {
        var lit = LitDotBrush;
        if (lit is null)
        {
            return null;
        }

        if (!ReferenceEquals(lit, levelBrushesSource))
        {
            Array.Clear(levelBrushes);
            levelBrushesSource = lit;
        }

        if (zone >= LitLevelCount - 1)
        {
            return lit;
        }

        if (levelBrushes[zone] is { } cached)
        {
            return cached;
        }

        var levelBrush = lit.CloneCurrentValue();
        levelBrush.Opacity = lit.Opacity * (zone + 1) / LitLevelCount;

        if (levelBrush.CanFreeze)
        {
            levelBrush.Freeze();
        }

        levelBrushes[zone] = levelBrush;
        return levelBrush;
    }

    private static object CoercePixelColumns(
        DependencyObject d,
        object? value)
        => System.Math.Clamp((int)value!, MinPixelColumns, GrayscaleFrameBuffer.MaxWidth);

    private static object CoercePixelRows(
        DependencyObject d,
        object? value)
        => System.Math.Clamp((int)value!, MinPixelRows, GrayscaleFrameBuffer.MaxHeight);

    private static object CoerceBuffer(
        DependencyObject d,
        object? value)
        => value ?? ((GrayscaleOledDisplay)d).ownBuffer;

    private static void OnPixelSizeChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var display = (GrayscaleOledDisplay)d;
        display.Buffer.Resize(display.PixelColumns, display.PixelRows);
        display.InvalidateDots();
    }

    private static void OnColorChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((GrayscaleOledDisplay)d).ApplyPreset();

    private static void OnDotsAffectingChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((GrayscaleOledDisplay)d).InvalidateDots();

    private static void OnBufferChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var display = (GrayscaleOledDisplay)d;

        if (e.OldValue is GrayscaleFrameBuffer oldBuffer)
        {
            WeakEventManager<GrayscaleFrameBuffer, EventArgs>.RemoveHandler(
                oldBuffer,
                nameof(GrayscaleFrameBuffer.Changed),
                display.OnBufferContentChanged);
        }

        if (e.NewValue is GrayscaleFrameBuffer newBuffer)
        {
            Volatile.Write(ref display.subscribedBuffer, newBuffer);
            WeakEventManager<GrayscaleFrameBuffer, EventArgs>.AddHandler(
                newBuffer,
                nameof(GrayscaleFrameBuffer.Changed),
                display.OnBufferContentChanged);

            newBuffer.Resize(display.PixelColumns, display.PixelRows);
        }

        display.UpdateBrightness();
        display.InvalidateDots();
    }

    /// <summary>
    /// The level the dot shows in the snapshot: 0 when the display is off or the dot is outside the picture, inverted when set.
    /// </summary>
    private int GetShownLevel(
        int x,
        int y)
    {
        if (!isSnapshotDisplayOn)
        {
            return 0;
        }

        var level = x < snapshotWidth && y < snapshotHeight
            ? snapshotLevels[(y * snapshotWidth) + x]
            : 0;

        return isSnapshotInverted
            ? GrayscaleFrameBuffer.MaxLevel - level
            : level;
    }

    private void ApplyPreset()
    {
        var (panel, ink) = OledDisplayPalette.Get(Color);

        SetPresetValue(PanelBrushProperty, OledDisplayPalette.CreateBrush(panel));
        SetPresetValue(LitDotBrushProperty, OledDisplayPalette.CreateBrush(ink));
        SetPresetValue(GhostOpacityProperty, 0.0);
        SetPresetValue(DotCornerRadiusProperty, OledDotCornerRadius);

        InvalidateDots();
    }

    /// <summary>
    /// A value set locally, by a style or by a binding wins: only a property still on its default (or on a preset value) is changed.
    /// </summary>
    private void SetPresetValue(
        DependencyProperty property,
        object value)
    {
        if (DependencyPropertyHelper.GetValueSource(this, property).BaseValueSource == BaseValueSource.Default)
        {
            SetCurrentValue(property, value);
        }
    }

    /// <summary>
    /// UI thread only. The contrast is read again after it was recorded as applied, so a worker that set it back meanwhile is caught
    /// (the same scheme as <see cref="OledDisplay"/>).
    /// </summary>
    private void UpdateBrightness()
    {
        for (var attempt = 0; attempt < MaxBrightnessAttempts; attempt++)
        {
            int contrast = Buffer.Contrast;
            Interlocked.Exchange(ref appliedContrast, contrast);
            SetCurrentValue(
                BrightnessProperty,
                MinContrastBrightness + (ContrastBrightnessRange * contrast / MaxContrast));

            if (Buffer.Contrast == contrast)
            {
                return;
            }
        }

        // The contrast keeps changing: apply it again from the dispatcher.
        PostBrightnessUpdate();
    }

    /// <summary>
    /// Reads the buffer once per render, so the dots are answered from a consistent copy without locking per dot.
    /// </summary>
    private void TakeSnapshot()
    {
        var source = Buffer;
        snapshotLevels = source.GetLevels(out snapshotWidth, out snapshotHeight);
        isSnapshotDisplayOn = source.IsDisplayOn;
        isSnapshotInverted = source.IsInverted ^ IsInverted;
    }

    /// <summary>
    /// Raised on the thread that changed the buffer.
    /// </summary>
    private void OnBufferContentChanged(
        object? sender,
        EventArgs e)
    {
        if (sender is not GrayscaleFrameBuffer source ||
            !ReferenceEquals(source, Volatile.Read(ref subscribedBuffer)))
        {
            return;
        }

        Interlocked.Increment(ref contentVersion);
        InvalidateDots();

        if (source.Contrast == Volatile.Read(ref appliedContrast))
        {
            return;
        }

        if (Dispatcher.CheckAccess())
        {
            UpdateBrightness();
            return;
        }

        PostBrightnessUpdate();
    }

    /// <summary>
    /// Any thread: one brightness update at a time is queued on the dispatcher; it reads the latest contrast when it runs.
    /// </summary>
    private void PostBrightnessUpdate()
    {
        if (Interlocked.CompareExchange(ref isBrightnessUpdatePending, 1, 0) != 0 ||
            Dispatcher.HasShutdownStarted)
        {
            return;
        }

        _ = Dispatcher.BeginInvoke(
            DispatcherPriority.Render,
            new Action(() =>
            {
                Interlocked.Exchange(ref isBrightnessUpdatePending, 0);
                UpdateBrightness();
            }));
    }
}