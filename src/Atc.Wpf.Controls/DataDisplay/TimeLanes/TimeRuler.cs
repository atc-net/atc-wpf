namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// The time labels and tick lines of a <see cref="TimeViewport"/>'s visible window, for a row of
/// <see cref="TimeLane"/>s or a media player's activity strip.
/// </summary>
/// <remarks>
/// Ticks fall on whole local units of <see cref="TimeViewport.TimeZone"/> (whole hours, local midnights, the 1st of a
/// month), right across daylight-saving changes, and the interval grows with the window so labels never come closer
/// than <see cref="MinimumLabelSpacing"/>. Clock labels are written in the app's format culture and follow a language
/// switch; <see cref="TimeRulerLabelMode.Elapsed"/> labels count from <see cref="Origin"/>. Where two labels would
/// overlap, the one of the larger unit (a day among hours) is kept. In a right-to-left layout time runs from right to
/// left and the labels still read normally. Screen readers get the ruler as text naming the visible window.
/// </remarks>
[DefaultStyleKey]
public sealed partial class TimeRuler : FrameworkElement
{
    private const int MaximumCachedLabels = 256;
    private const double LabelGap = 6;
    private const double LabelTop = 1;

    private static readonly SolidColorBrush FallbackTickBrush = Frozen(Color.FromRgb(0x9E, 0x9E, 0x9E));

    private readonly Dictionary<string, FormattedText> cachedLabels = new(StringComparer.Ordinal);
    private double cachedFontSize;
    private FontFamily? cachedFontFamily;
    private Brush? cachedForeground;
    private double cachedPixelsPerDip;
    private CultureInfo? cachedCulture;
    private Pen? tickPen;
    private Brush? tickPenBrush;
    private double tickPenPixelsPerDip;
    private List<PlacedLabel> labels = [];

    /// <summary>
    /// The shared time scale whose visible window the ruler shows. The ruler follows its changes weakly.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnViewportChanged))]
    private TimeViewport? viewport;

    /// <summary>
    /// Clock times in the viewport's time zone (the default), or the time elapsed since <see cref="Origin"/>.
    /// </summary>
    [DependencyProperty(DefaultValue = TimeRulerLabelMode.Clock, Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private TimeRulerLabelMode labelMode;

    /// <summary>
    /// The moment elapsed labels count from; <see langword="null"/> (the default) takes the viewport's
    /// <see cref="TimeViewport.Minimum"/>.
    /// </summary>
    [DependencyProperty(Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private DateTimeOffset? origin;

    /// <summary>
    /// The least distance between two ticks, in pixels; 70 by default. The interval grows until the ticks are this far
    /// apart.
    /// </summary>
    [DependencyProperty(DefaultValue = 70d, Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private double minimumLabelSpacing;

    /// <summary>
    /// Whether the tick lines are drawn under the labels; <see langword="true"/> by default.
    /// </summary>
    [DependencyProperty(DefaultValue = true, Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private bool showTicks;

    /// <summary>
    /// The brush of the tick lines; the theme's <c>AtcApps.Brushes.Gray6</c> by default.
    /// </summary>
    [DependencyProperty(Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private Brush? tickBrush;

    /// <summary>
    /// The brush of the labels; the theme's <c>AtcApps.Brushes.Text</c> by default, else inherited.
    /// </summary>
    [DependencyProperty(
        AddOwnerOf = typeof(TextElement),
        DefaultValueExpression = "SystemColors.ControlTextBrush",
        Flags = FrameworkPropertyMetadataOptions.Inherits | FrameworkPropertyMetadataOptions.AffectsRender)]
    private Brush foreground;

    /// <summary>
    /// The size of the labels; inherited.
    /// </summary>
    [DependencyProperty(
        AddOwnerOf = typeof(TextElement),
        DefaultValueExpression = "SystemFonts.MessageFontSize",
        Flags = FrameworkPropertyMetadataOptions.Inherits | FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender)]
    private double fontSize;

    /// <summary>
    /// The font of the labels; inherited.
    /// </summary>
    [DependencyProperty(
        AddOwnerOf = typeof(TextElement),
        DefaultValueExpression = "SystemFonts.MessageFontFamily",
        Flags = FrameworkPropertyMetadataOptions.Inherits | FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender)]
    private FontFamily fontFamily;

    static TimeRuler()
    {
        OverrideDefaultStyleKey();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TimeRuler"/> class.
    /// </summary>
    public TimeRuler()
    {
        // Weak: a ruler does not live as long as the app because of the language.
        CultureManager.UiCultureChanged += OnUiCultureChanged;
    }

    /// <summary>
    /// Gets the ticks as last drawn.
    /// </summary>
    internal IReadOnlyList<TimeTick> Ticks { get; private set; } = [];

    /// <summary>
    /// Gets the labels as last drawn: their tick, left edge and width.
    /// </summary>
    internal IReadOnlyList<PlacedLabel> Labels => labels;

    /// <summary>
    /// Gets how many times the ruler has been drawn, for tests.
    /// </summary>
    internal int RenderCount { get; private set; }

    /// <summary>
    /// Gets the visible window as text, such as "01-06-2026 06:00 – 18:00", in the app's format culture; empty
    /// without a viewport.
    /// </summary>
    /// <returns>The visible window as text.</returns>
    public string GetVisibleWindowText()
        => Viewport is { } current
            ? TimeText.Window(current.VisibleStart, current.VisibleEnd, current.TimeZone, LabelMode, Origin ?? current.Minimum, CultureManager.FormatCulture)
            : string.Empty;

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new TimeRulerAutomationPeer(this);

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
        => new(0, System.Math.Ceiling(FontSize * 1.6) + 4);

    /// <inheritdoc />
    protected override void OnDpiChanged(
        DpiScale oldDpi,
        DpiScale newDpi)
    {
        base.OnDpiChanged(oldDpi, newDpi);
        InvalidateVisual();
    }

    /// <inheritdoc />
    protected override void OnRender(DrawingContext drawingContext)
    {
        ArgumentNullException.ThrowIfNull(drawingContext);

        RenderCount++;
        var size = RenderSize;

        // Transparent rather than nothing, so the whole ruler takes the mouse.
        drawingContext.DrawRectangle(Brushes.Transparent, pen: null, new Rect(size));

        if (Viewport is not { } current ||
            size.Width <= 0 ||
            size.Height <= 0)
        {
            Ticks = [];
            labels = [];
            return;
        }

        var pixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;
        var culture = CultureManager.FormatCulture;

        Ticks = TimeTickGenerator.For(
            current.VisibleStart,
            current.VisibleEnd,
            current.TimeZone,
            size.Width,
            System.Math.Max(1, MinimumLabelSpacing),
            LabelMode,
            Origin ?? current.Minimum,
            culture);
        labels = PlaceLabels(Ticks, size.Width, pixelsPerDip, current.TimeZone, culture);

        var labelBottom = LabelTop + (labels.Count > 0 ? labels[0].Text.Height : FontSize * 1.3);

        if (ShowTicks)
        {
            DrawTicks(drawingContext, size, labelBottom, pixelsPerDip);
        }

        foreach (var label in labels)
        {
            DrawLabel(drawingContext, label);
        }
    }

    private static SolidColorBrush Frozen(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

    private static void OnViewportChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var ruler = (TimeRuler)d;

        if (e.OldValue is TimeViewport oldViewport)
        {
            WeakEventManager<TimeViewport, EventArgs>.RemoveHandler(oldViewport, nameof(TimeViewport.Changed), ruler.OnViewportWindowChanged);
        }

        if (e.NewValue is TimeViewport newViewport)
        {
            WeakEventManager<TimeViewport, EventArgs>.AddHandler(newViewport, nameof(TimeViewport.Changed), ruler.OnViewportWindowChanged);
        }

        ruler.Redraw();
    }

    /// <summary>
    /// The window, the extent or the time zone changed.
    /// </summary>
    private void OnViewportWindowChanged(
        object? sender,
        EventArgs e)
    {
        if (CheckAccess())
        {
            Redraw();
        }
        else
        {
            _ = Dispatcher.BeginInvoke(Redraw);
        }
    }

    private void OnUiCultureChanged(
        object? sender,
        UiCultureEventArgs e)
        => Redraw();

    private void Redraw()
    {
        InvalidateVisual();

        if (AutomationPeer.ListenerExists(AutomationEvents.PropertyChanged) &&
            UIElementAutomationPeer.FromElement(this) is { } peer)
        {
            peer.RaisePropertyChangedEvent(AutomationElementIdentifiers.NameProperty, oldValue: null, GetVisibleWindowText());
        }
    }

    /// <summary>
    /// Labels centred on their tick and kept inside the ruler. The labels of major ticks that start a day are placed
    /// first, then the other major ticks, then the rest, so a day's label wins over the hour next to it; a label that
    /// would come too close to one already placed is left out.
    /// </summary>
    private List<PlacedLabel> PlaceLabels(
        IReadOnlyList<TimeTick> ticks,
        double width,
        double pixelsPerDip,
        TimeZoneInfo zone,
        CultureInfo culture)
    {
        var placed = new List<PlacedLabel>();

        for (var rank = 0; rank < 3; rank++)
        {
            foreach (var tick in ticks)
            {
                if (LabelRank(tick, zone) != rank ||
                    tick.Label.Length == 0)
                {
                    continue;
                }

                var text = LayoutLabel(tick.Label, pixelsPerDip, culture);
                var left = System.Math.Clamp(tick.X - (text.Width / 2), 0, System.Math.Max(0, width - text.Width));
                var index = FirstAtOrRight(placed, left);

                if ((index > 0 && placed[index - 1].Left + placed[index - 1].Width + LabelGap > left) ||
                    (index < placed.Count && left + text.Width + LabelGap > placed[index].Left))
                {
                    continue;
                }

                placed.Insert(index, new PlacedLabel(tick, left, text.Width, text));
            }
        }

        return placed;
    }

    private static int LabelRank(
        TimeTick tick,
        TimeZoneInfo zone)
    {
        if (!tick.IsMajor)
        {
            return 2;
        }

        return TimeZoneInfo.ConvertTime(tick.At, zone).TimeOfDay == TimeSpan.Zero ? 0 : 1;
    }

    private static int FirstAtOrRight(
        List<PlacedLabel> placed,
        double left)
    {
        var low = 0;
        var high = placed.Count;

        while (low < high)
        {
            var middle = (low + high) / 2;

            if (placed[middle].Left < left)
            {
                low = middle + 1;
            }
            else
            {
                high = middle;
            }
        }

        return low;
    }

    /// <summary>
    /// Lines one device pixel wide on whole device pixels: a major tick from under the labels to the bottom, a minor
    /// tick half as long.
    /// </summary>
    private void DrawTicks(
        DrawingContext drawingContext,
        Size size,
        double labelBottom,
        double pixelsPerDip)
    {
        var pen = TickPen(pixelsPerDip);
        var majorTop = System.Math.Min(labelBottom, size.Height - 4);
        var minorTop = majorTop + ((size.Height - majorTop) / 2);
        var half = 0.5 / pixelsPerDip;

        foreach (var tick in Ticks)
        {
            var x = (System.Math.Floor(tick.X * pixelsPerDip) / pixelsPerDip) + half;
            drawingContext.DrawLine(pen, new Point(x, tick.IsMajor ? majorTop : minorTop), new Point(x, size.Height));
        }
    }

    /// <summary>
    /// In a right-to-left layout the ruler is mirrored, so flip each label back around its own centre.
    /// </summary>
    private void DrawLabel(
        DrawingContext drawingContext,
        PlacedLabel label)
    {
        var topLeft = new Point(label.Left, LabelTop);

        if (FlowDirection != FlowDirection.RightToLeft)
        {
            drawingContext.DrawText(label.Text, topLeft);
            return;
        }

        drawingContext.PushTransform(new ScaleTransform(-1, 1, label.Left + (label.Width / 2), LabelTop));
        drawingContext.DrawText(label.Text, topLeft);
        drawingContext.Pop();
    }

    private Pen TickPen(double pixelsPerDip)
    {
        var brush = TickBrush ?? FallbackTickBrush;

        if (tickPen is null ||
            !ReferenceEquals(brush, tickPenBrush) ||
            System.Math.Abs(pixelsPerDip - tickPenPixelsPerDip) > 0.001)
        {
            var pen = new Pen(brush, 1 / pixelsPerDip);
            pen.Freeze();
            tickPen = pen;
            tickPenBrush = brush;
            tickPenPixelsPerDip = pixelsPerDip;
        }

        return tickPen;
    }

    /// <summary>
    /// Laid-out labels are kept until the font, the brush, the DPI or the culture change.
    /// </summary>
    private FormattedText LayoutLabel(
        string label,
        double pixelsPerDip,
        CultureInfo culture)
    {
        var size = FontSize;
        var family = FontFamily;
        var brush = Foreground;

        if (System.Math.Abs(size - cachedFontSize) > 0.001 ||
            !ReferenceEquals(family, cachedFontFamily) ||
            !ReferenceEquals(brush, cachedForeground) ||
            System.Math.Abs(pixelsPerDip - cachedPixelsPerDip) > 0.001 ||
            !ReferenceEquals(culture, cachedCulture) ||
            cachedLabels.Count >= MaximumCachedLabels)
        {
            cachedLabels.Clear();
            cachedFontSize = size;
            cachedFontFamily = family;
            cachedForeground = brush;
            cachedPixelsPerDip = pixelsPerDip;
            cachedCulture = culture;
        }

        if (!cachedLabels.TryGetValue(label, out var formatted))
        {
            formatted = new FormattedText(
                label,
                culture,
                FlowDirection.LeftToRight,
                new Typeface(family, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal),
                size,
                brush,
                pixelsPerDip);
            cachedLabels[label] = formatted;
        }

        return formatted;
    }

    /// <summary>
    /// A label as drawn: its tick, its left edge and width, and its text.
    /// </summary>
    internal readonly record struct PlacedLabel(
        TimeTick Tick,
        double Left,
        double Width,
        FormattedText Text);
}