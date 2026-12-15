namespace Atc.Wpf.Controls.Zoom;

/// <summary>
/// A ruler control that displays zoom-aware tick marks and position labels.
/// Bind to a <see cref="ZoomBox"/> to synchronize with its viewport.
/// </summary>
/// <remarks>
/// <para>
/// By default the ruler counts in the zoom box's content units. With <see cref="ContentUnitsPerMillimeter"/> it counts
/// in a unit of length instead (millimetres, metres, inches, feet ...), its ticks on round values of that unit at every
/// zoom. <see cref="Origin"/> puts 0 anywhere, and <see cref="IsReversed"/> makes the values grow leftwards or upwards,
/// for drawings whose y axis points up.
/// </para>
/// <para>
/// <see cref="ShowPointerMarker"/> marks the pointer's position on the ruler while it is over the zoom box, and
/// <see cref="ShowPointerLine"/> draws a thin line across the content there too.
/// </para>
/// </remarks>
public sealed partial class ZoomRuler : FrameworkElement
{
    private const int MaxCachedLabels = 256;

    private static readonly Typeface LabelTypeface = new("Segoe UI");

    /// <summary>
    /// Label layouts by text; valid while the font size, label brush and DPI they were made with stay the same.
    /// </summary>
    private readonly Dictionary<string, FormattedText> cachedLabels = new(StringComparer.Ordinal);

    /// <summary>
    /// Gets or sets the <see cref="ZoomBox"/> this ruler tracks.
    /// </summary>
    [DependencyProperty(
        MetadataType = DependencyPropertyMetadataType.FrameworkPropertyMetadata,
        PropertyChangedCallback = nameof(OnZoomBoxChanged))]
    private ZoomBox? zoomBox;

    /// <summary>
    /// Gets or sets the ruler orientation.
    /// </summary>
    [DependencyProperty(
        DefaultValue = ZoomRulerOrientation.Horizontal,
        Flags = FrameworkPropertyMetadataOptions.AffectsRender,
        PropertyChangedCallback = nameof(OnPointerAppearanceChanged))]
    private ZoomRulerOrientation orientation;

    /// <summary>
    /// Gets or sets the brush for tick marks.
    /// </summary>
    [DependencyProperty(
        DefaultValueExpression = "Brushes.Gray",
        Flags = FrameworkPropertyMetadataOptions.AffectsRender,
        GeneratePartialHooks = true)]
    private Brush tickBrush;

    /// <summary>
    /// Gets or sets the brush for position labels.
    /// </summary>
    [DependencyProperty(
        DefaultValueExpression = "Brushes.Gray",
        Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private Brush labelBrush;

    [DependencyProperty(DefaultValue = 10.0, Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private double fontSize;

    /// <summary>
    /// Gets or sets how many content units of the zoom box make one millimetre of the drawing, for example 0.25 when
    /// one content unit is 4 mm. 0 (the default) labels the ruler in content units.
    /// </summary>
    [DependencyProperty(DefaultValue = 0.0, Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private double contentUnitsPerMillimeter;

    /// <summary>
    /// Gets or sets the unit of the labels when <see cref="ContentUnitsPerMillimeter"/> is set. <see langword="null"/>
    /// (the default) picks one per zoom from <see cref="MeasurementSystem"/>: millimetres, metres or kilometres; or
    /// inches and feet.
    /// </summary>
    [DependencyProperty(Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private LengthUnitType? unit;

    /// <summary>
    /// Gets or sets the system the unit is picked from when <see cref="Unit"/> is not set (default metric).
    /// </summary>
    [DependencyProperty(
        DefaultValue = MeasurementSystemType.Metric,
        Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private MeasurementSystemType measurementSystem;

    /// <summary>
    /// Gets or sets the position, in content units of the zoom box, that is 0 on the ruler (default 0).
    /// </summary>
    [DependencyProperty(DefaultValue = 0.0, Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private double origin;

    /// <summary>
    /// Gets or sets a value indicating whether the values grow leftwards on a horizontal ruler and upwards on a vertical
    /// one, for drawings whose y axis points up.
    /// </summary>
    [DependencyProperty(Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private bool isReversed;

    /// <summary>
    /// Gets or sets a value indicating whether the labels show the unit symbol (<c>2.5 m</c>) when the ruler counts in a
    /// unit of length (default <see langword="true"/>).
    /// </summary>
    [DependencyProperty(DefaultValue = true, Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private bool showUnitOnMajorTicks;

    /// <summary>
    /// Gets or sets a function that makes the label text, for example the application's own length formatter. It gets
    /// the value in millimetres when <see cref="ContentUnitsPerMillimeter"/> is set, otherwise in content units, after
    /// <see cref="Origin"/> and <see cref="IsReversed"/> are applied.
    /// </summary>
    [DependencyProperty(Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private Func<double, string>? labelFormatter;

    /// <summary>
    /// Gets or sets a value indicating whether a marker on the ruler follows the pointer while it is over the zoom box.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnPointerAppearanceChanged))]
    private bool showPointerMarker;

    /// <summary>
    /// Gets or sets a value indicating whether a thin line runs across the zoom box's content at the pointer
    /// (vertical for a horizontal ruler, horizontal for a vertical one; two rulers draw a cross).
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnPointerAppearanceChanged))]
    private bool showPointerLine;

    /// <summary>
    /// Gets or sets the brush of the pointer marker and the pointer line.
    /// </summary>
    [DependencyProperty(
        DefaultValueExpression = "Brushes.OrangeRed",
        PropertyChangedCallback = nameof(OnPointerAppearanceChanged))]
    private Brush pointerMarkerBrush;

    /// <summary>
    /// Rendered on every pan/zoom frame: the pen is rebuilt only when TickBrush changes.
    /// </summary>
    private Pen? cachedTickPen;

    private double cachedLabelFontSize;
    private Brush? cachedLabelBrush;
    private double cachedLabelPixelsPerDip;

    /// <summary>
    /// Initializes a new instance of the <see cref="ZoomRuler"/> class.
    /// </summary>
    public ZoomRuler()
    {
        AddVisualChild(pointerMarker);

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        CultureManager.FormatCultureChanged += OnFormatCultureChanged;
    }

    /// <inheritdoc />
    protected override void OnRender(DrawingContext drawingContext)
    {
        ArgumentNullException.ThrowIfNull(drawingContext);

        base.OnRender(drawingContext);

        if (ZoomBox is null)
        {
            return;
        }

        var zoom = ZoomBox.ViewportZoom;
        if (zoom <= 0)
        {
            return;
        }

        var pixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;

        if (Orientation == ZoomRulerOrientation.Horizontal)
        {
            RenderHorizontal(drawingContext, zoom, pixelsPerDip);
        }
        else
        {
            RenderVertical(drawingContext, zoom, pixelsPerDip);
        }
    }

    private void RenderHorizontal(
        DrawingContext dc,
        double zoom,
        double pixelsPerDip)
    {
        var height = ActualHeight;
        var tickPen = CreateTickPen();

        foreach (var tick in GetTicks(zoom, ZoomBox!.ViewToContent(default).X, ActualWidth))
        {
            var tickHeight = tick.IsMajor ? height * 0.7 : height * 0.35;

            dc.DrawLine(
                tickPen,
                new Point(tick.ScreenPosition, height - tickHeight),
                new Point(tick.ScreenPosition, height));

            if (tick.Label is not null)
            {
                DrawLabel(dc, LayoutLabel(tick.Label, pixelsPerDip), new Point(tick.ScreenPosition + 2, 1));
            }
        }
    }

    private void RenderVertical(
        DrawingContext dc,
        double zoom,
        double pixelsPerDip)
    {
        var width = ActualWidth;
        var tickPen = CreateTickPen();

        foreach (var tick in GetTicks(zoom, ZoomBox!.ViewToContent(default).Y, ActualHeight))
        {
            var tickWidth = tick.IsMajor ? width * 0.7 : width * 0.35;
            var screenPos = tick.ScreenPosition;

            dc.DrawLine(
                tickPen,
                new Point(width - tickWidth, screenPos),
                new Point(width, screenPos));

            if (tick.Label is not null)
            {
                var text = LayoutLabel(tick.Label, pixelsPerDip);
                var rotateTransform = new RotateTransform(-90, 2, screenPos + 2);
                dc.PushTransform(rotateTransform);
                DrawLabel(dc, text, new Point(2, screenPos + 2));
                dc.Pop();
            }
        }
    }

    /// <summary>
    /// Lists the ticks of the ruler, with the label of each major tick, for a zoom and the content offset along its axis.
    /// </summary>
    internal List<ZoomRulerTick> GetTicks(
        double zoom,
        double offset,
        double extent)
    {
        var ticks = new List<ZoomRulerTick>();

        if (!(zoom > 0) || double.IsInfinity(zoom))
        {
            return ticks;
        }

        var scale = ContentUnitsPerMillimeter;
        var step = scale > 0 && !double.IsInfinity(scale)
            ? ZoomRulerScale.Choose(
                zoom * scale,
                Unit,
                MeasurementSystem,
                minimumMajorSpacing: FontSize * 7)
            : null;

        var millimetersPerValue = step is { } s
            ? LengthUnitTypeHelper.ToMillimeters(1, s.Unit)
            : 0;
        var contentUnitsPerValue = step is null
            ? 1
            : scale * millimetersPerValue;

        var formatter = LabelFormatter;
        var culture = CultureManager.FormatCulture;
        var showUnit = ShowUnitOnMajorTicks;

        foreach (var (value, screenPosition, isMajor) in EnumerateTicks(
                     offset,
                     extent,
                     zoom,
                     Origin,
                     IsReversed,
                     contentUnitsPerValue,
                     step?.MinorStep ?? CalculateTickSpacing(zoom),
                     step?.MajorEvery ?? 5))
        {
            string? label = null;

            if (isMajor)
            {
                label = (formatter, step) switch
                {
                    ({ } own, { }) => own(value * millimetersPerValue),
                    ({ } own, null) => own(value),
                    (null, { } unitStep) => ZoomRulerScale.FormatValue(
                        value,
                        unitStep.Decimals,
                        unitStep.Unit,
                        showUnit,
                        culture),
                    _ => FormatContentUnits(value),
                };
            }

            ticks.Add(new ZoomRulerTick(value, screenPosition, isMajor, label));
        }

        return ticks;
    }

    /// <summary>
    /// Lists the ticks visible in a ruler of the given extent (in screen units), counted in content units from 0.
    /// </summary>
    /// <remarks>
    /// Each tick position is computed from its integer index, not by adding the spacing up, so a fractional
    /// spacing does not drift and every 5th tick is reliably major.
    /// </remarks>
    internal static IEnumerable<(double Position, double ScreenPosition, bool IsMajor)> EnumerateTicks(
        double offset,
        double extent,
        double zoom)
        => EnumerateTicks(
            offset,
            extent,
            zoom,
            origin: 0,
            isReversed: false,
            contentUnitsPerValue: 1,
            CalculateTickSpacing(zoom),
            majorEvery: 5);

    /// <summary>
    /// Lists the ticks visible in a ruler of the given extent (in screen units): every <paramref name="minorStep"/> of
    /// the ruler's value, counted from 0 at <paramref name="origin"/>, every <paramref name="majorEvery"/>th one major.
    /// </summary>
    /// <param name="offset">The content position at the start of the ruler.</param>
    /// <param name="extent">The length of the ruler, in screen units.</param>
    /// <param name="zoom">Screen units per content unit.</param>
    /// <param name="origin">The content position that is 0 on the ruler.</param>
    /// <param name="isReversed">Whether the values grow towards the start of the ruler.</param>
    /// <param name="contentUnitsPerValue">Content units per unit of the ruler's value.</param>
    /// <param name="minorStep">The value between two ticks.</param>
    /// <param name="majorEvery">Every how many ticks one is major.</param>
    /// <returns>The ruler value, the screen position and whether the tick is major, from the start of the ruler.</returns>
    /// <remarks>
    /// Each tick is computed from its integer index, not by adding the step up, so a fractional step does not drift,
    /// and the major ticks fall on multiples of the major step, also left of the origin.
    /// </remarks>
    internal static IEnumerable<(double Value, double ScreenPosition, bool IsMajor)> EnumerateTicks(
        double offset,
        double extent,
        double zoom,
        double origin,
        bool isReversed,
        double contentUnitsPerValue,
        double minorStep,
        int majorEvery)
    {
        if (!(zoom > 0) || !(minorStep > 0) || !(contentUnitsPerValue > 0) || majorEvery < 1)
        {
            yield break;
        }

        var direction = isReversed ? -1.0 : 1.0;

        // The ruler values at both ends of the ruler; the ticks between them are found by their index.
        var startValue = (offset - origin) * direction / contentUnitsPerValue;
        var endValue = (offset + (extent / zoom) - origin) * direction / contentUnitsPerValue;
        var firstIndex = (long)System.Math.Floor(System.Math.Min(startValue, endValue) / minorStep);
        var lastIndex = (long)System.Math.Ceiling(System.Math.Max(startValue, endValue) / minorStep);

        // Too many ticks to draw (a step far too small for the zoom): nothing rather than a hang.
        if (lastIndex - firstIndex > 100_000)
        {
            yield break;
        }

        for (var i = 0L; i <= lastIndex - firstIndex; i++)
        {
            // From the start of the ruler: ascending indexes, or descending ones when the values grow backwards.
            var index = isReversed ? lastIndex - i : firstIndex + i;
            var value = index * minorStep;
            var position = origin + (direction * value * contentUnitsPerValue);
            var screenPosition = (position - offset) * zoom;

            if (screenPosition >= 0 && screenPosition <= extent)
            {
                yield return (value, screenPosition, index % majorEvery == 0);
            }
        }
    }

    /// <summary>
    /// In a right-to-left layout the ruler is mirrored, so flip each label back around its own center.
    /// </summary>
    private void DrawLabel(
        DrawingContext dc,
        FormattedText text,
        Point origin)
    {
        if (FlowDirection != FlowDirection.RightToLeft)
        {
            dc.DrawText(text, origin);
            return;
        }

        dc.PushTransform(new ScaleTransform(-1, 1, origin.X + (text.Width / 2), origin.Y));
        dc.DrawText(text, origin);
        dc.Pop();
    }

    partial void OnTickBrushChanged(
        Brush oldValue,
        Brush newValue)
        => cachedTickPen = null;

    private Pen CreateTickPen()
    {
        if (cachedTickPen is null)
        {
            var pen = new Pen(TickBrush, 0.5);
            pen.Freeze();
            cachedTickPen = pen;
        }

        return cachedTickPen;
    }

    /// <summary>
    /// Lays out the label of a value in content units, as the ruler shows it without a unit of length.
    /// </summary>
    internal FormattedText FormatLabel(
        double value,
        double pixelsPerDip)
        => LayoutLabel(FormatContentUnits(value), pixelsPerDip);

    private static string FormatContentUnits(double value)
        => System.Math.Abs(value) < 0.01
            ? "0"
            : value.ToString("F0", CultureInfo.InvariantCulture);

    private FormattedText LayoutLabel(
        string label,
        double pixelsPerDip)
    {
        var labelFontSize = FontSize;
        var currentLabelBrush = LabelBrush;
        if (System.Math.Abs(labelFontSize - cachedLabelFontSize) > 0.001 ||
            !ReferenceEquals(currentLabelBrush, cachedLabelBrush) ||
            System.Math.Abs(pixelsPerDip - cachedLabelPixelsPerDip) > 0.001 ||
            cachedLabels.Count >= MaxCachedLabels)
        {
            cachedLabels.Clear();
            cachedLabelFontSize = labelFontSize;
            cachedLabelBrush = currentLabelBrush;
            cachedLabelPixelsPerDip = pixelsPerDip;
        }

        if (!cachedLabels.TryGetValue(label, out var formatted))
        {
            formatted = new FormattedText(
                label,
                CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight,
                LabelTypeface,
                labelFontSize,
                currentLabelBrush,
                pixelsPerDip);
            cachedLabels[label] = formatted;
        }

        return formatted;
    }

    private static double CalculateTickSpacing(double zoom)
    {
        var baseSpacing = 10.0;
        var screenSpacing = baseSpacing * zoom;

        while (screenSpacing > 150)
        {
            baseSpacing /= 5;
            screenSpacing = baseSpacing * zoom;
        }

        while (screenSpacing < 15)
        {
            baseSpacing *= 5;
            screenSpacing = baseSpacing * zoom;
        }

        return baseSpacing;
    }

    private static void OnZoomBoxChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var ruler = (ZoomRuler)d;

        if (e.OldValue is ZoomBox oldBox)
        {
            oldBox.ContentOffsetXChanged -= ruler.OnZoomBoxChanged;
            oldBox.ContentOffsetYChanged -= ruler.OnZoomBoxChanged;
            oldBox.ContentZoomChanged -= ruler.OnZoomBoxChanged;
            oldBox.ContentPlacementChanged -= ruler.OnZoomBoxChanged;
            oldBox.MouseMove -= ruler.OnZoomBoxMouseMove;
            oldBox.MouseLeave -= ruler.OnZoomBoxMouseLeave;
        }

        if (e.NewValue is ZoomBox newBox)
        {
            newBox.ContentOffsetXChanged += ruler.OnZoomBoxChanged;
            newBox.ContentOffsetYChanged += ruler.OnZoomBoxChanged;
            newBox.ContentZoomChanged += ruler.OnZoomBoxChanged;
            newBox.ContentPlacementChanged += ruler.OnZoomBoxChanged;
            newBox.MouseMove += ruler.OnZoomBoxMouseMove;
            newBox.MouseLeave += ruler.OnZoomBoxMouseLeave;
        }

        ruler.pointerPoint = null;
        ruler.UpdatePointer();
        ruler.InvalidateVisual();
    }

    private void OnZoomBoxChanged(
        object? sender,
        EventArgs e)
        => InvalidateVisual();

    private void OnFormatCultureChanged(
        object? sender,
        EventArgs e)
    {
        // The labels are numbers, in the format culture (the app's numbers and a binding's StringFormat are too).
        if (!Dispatcher.CheckAccess())
        {
            _ = Dispatcher.BeginInvoke(new Action(InvalidateVisual));
            return;
        }

        InvalidateVisual();
    }
}