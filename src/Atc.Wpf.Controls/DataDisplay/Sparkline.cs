namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// A small bar chart for a list cell or a card: one bar per value, scaled to the element's height. A value at or
/// above <see cref="HighlightThreshold"/> is drawn with <see cref="HighlightBrush"/>.
/// </summary>
/// <remarks>
/// Made for a <c>DataGrid</c> column with hundreds of rows: the bars are two frozen geometries, made again only when
/// the values, the size, the settings or the DPI change, and snapped to device pixels. A list of values that raises
/// <see cref="INotifyCollectionChanged"/> is followed (weakly). With more values than pixels, one bar stands for the
/// largest of the values under its pixel. Screen readers get the element as an image, with a summary such as
/// "24 values, highest 87, 5 at or above 20".
/// </remarks>
[DefaultStyleKey]
public sealed partial class Sparkline : FrameworkElement
{
    private static readonly SolidColorBrush FallbackBrush = Frozen(Color.FromRgb(0x9E, 0x9E, 0x9E));
    private static readonly SolidColorBrush FallbackHighlightBrush = Frozen(Color.FromRgb(0xFF, 0x8C, 0x00));

    private INotifyCollectionChanged? watchedValues;
    private double[]? numbers;
    private List<SparklineBar>? bars;
    private Size barsSize;
    private StreamGeometry? normalGeometry;
    private StreamGeometry? highlightGeometry;

    /// <summary>
    /// The values, one bar each: any numbers (int, long, double, float, decimal, ...). <see langword="null"/> and
    /// NaN are gaps, not zero bars.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnValuesChanged))]
    private IEnumerable? values;

    /// <summary>
    /// The value of a full-height bar; <see langword="null"/> (the default) takes the largest value.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnLayoutChanged))]
    private double? maximum;

    /// <summary>
    /// The value of an empty bar; 0 by default. A value at or below it has no bar.
    /// </summary>
    [DependencyProperty(DefaultValue = 0d, PropertyChangedCallback = nameof(OnLayoutChanged))]
    private double minimum;

    /// <summary>
    /// How a value becomes the height of its bar: <see cref="ValueScale.Linear"/> (the default), or
    /// <see cref="ValueScale.SquareRoot"/> so a small value still shows.
    /// </summary>
    [DependencyProperty(DefaultValue = ValueScale.Linear, PropertyChangedCallback = nameof(OnLayoutChanged))]
    private ValueScale scale;

    /// <summary>
    /// A value at or above it is drawn with <see cref="HighlightBrush"/>; <see langword="null"/> (the default)
    /// highlights none.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnLayoutChanged))]
    private double? highlightThreshold;

    /// <summary>
    /// The space between two bars, in pixels; 1 by default.
    /// </summary>
    [DependencyProperty(DefaultValue = 1d, PropertyChangedCallback = nameof(OnLayoutChanged))]
    private double barSpacing;

    /// <summary>
    /// The height of the smallest bar, in pixels, so a value just above <see cref="Minimum"/> still shows; 1 by default.
    /// </summary>
    [DependencyProperty(DefaultValue = 1d, PropertyChangedCallback = nameof(OnLayoutChanged))]
    private double minimumBarHeight;

    /// <summary>
    /// The brush of the bars; the theme's <c>AtcApps.Brushes.Gray2</c> by default.
    /// </summary>
    [DependencyProperty(Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private System.Windows.Media.Brush? brush;

    /// <summary>
    /// The brush of the bars at or above <see cref="HighlightThreshold"/>; the theme's <c>AtcApps.Brushes.Accent</c>
    /// by default.
    /// </summary>
    [DependencyProperty(Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private System.Windows.Media.Brush? highlightBrush;

    static Sparkline()
    {
        OverrideDefaultStyleKey();
    }

    /// <summary>
    /// Gets the bars as last drawn.
    /// </summary>
    internal IReadOnlyList<SparklineBar> Bars => bars ?? [];

    /// <summary>
    /// Gets how many times the bars have been worked out, for tests.
    /// </summary>
    internal int LayoutCount { get; private set; }

    /// <summary>
    /// Gets a summary of the values for screen readers, such as "24 values, highest 87, 5 at or above 20", in the
    /// app's language.
    /// </summary>
    /// <returns>The summary.</returns>
    public string GetSummary()
    {
        var all = GetNumbers();
        var count = 0;
        var highest = double.NaN;
        var highlighted = 0;
        var threshold = HighlightThreshold;

        foreach (var number in all)
        {
            if (double.IsNaN(number))
            {
                continue;
            }

            count++;
            highest = double.IsNaN(highest) || number > highest ? number : highest;

            if (number >= threshold)
            {
                highlighted++;
            }
        }

        if (count == 0)
        {
            return Atc.Wpf.Controls.Resources.Miscellaneous.SparklineNoValues;
        }

        // The words follow the app's language, the numbers its format culture.
        var culture = Atc.Wpf.Translation.CultureManager.FormatCulture;

        return threshold is { } value
            ? string.Format(
                culture,
                Atc.Wpf.Controls.Resources.Miscellaneous.SparklineSummaryHighlighted4,
                count,
                highest.ToString("G", culture),
                highlighted,
                value.ToString("G", culture))
            : string.Format(
                culture,
                Atc.Wpf.Controls.Resources.Miscellaneous.SparklineSummary2,
                count,
                highest.ToString("G", culture));
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        // Stretches to the space it is given; without a size of its own it asks for a small natural one.
        var count = System.Math.Max(GetNumbers().Length, 1);
        var width = double.IsInfinity(availableSize.Width) ? count * (3 + System.Math.Max(0, BarSpacing)) : 0;
        var height = double.IsInfinity(availableSize.Height) ? 16 : 0;
        return new Size(width, height);
    }

    /// <inheritdoc />
    protected override void OnRender(DrawingContext drawingContext)
    {
        ArgumentNullException.ThrowIfNull(drawingContext);

        EnsureGeometry();

        if (normalGeometry is not null)
        {
            drawingContext.DrawGeometry(Brush ?? FallbackBrush, pen: null, normalGeometry);
        }

        if (highlightGeometry is not null)
        {
            drawingContext.DrawGeometry(HighlightBrush ?? FallbackHighlightBrush, pen: null, highlightGeometry);
        }
    }

    /// <inheritdoc />
    protected override void OnDpiChanged(
        DpiScale oldDpi,
        DpiScale newDpi)
    {
        base.OnDpiChanged(oldDpi, newDpi);
        InvalidateBars();
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new SparklineAutomationPeer(this);

    private static SolidColorBrush Frozen(Color color)
    {
        var solid = new SolidColorBrush(color);
        solid.Freeze();
        return solid;
    }

    private static void OnValuesChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var sparkline = (Sparkline)d;

        if (sparkline.watchedValues is not null)
        {
            CollectionChangedEventManager.RemoveHandler(sparkline.watchedValues, sparkline.OnValuesCollectionChanged);
            sparkline.watchedValues = null;
        }

        // Weak: the values usually belong to a row that lives longer than its cell.
        if (e.NewValue is INotifyCollectionChanged changing)
        {
            sparkline.watchedValues = changing;
            CollectionChangedEventManager.AddHandler(changing, sparkline.OnValuesCollectionChanged);
        }

        sparkline.InvalidateNumbers();
    }

    private static void OnLayoutChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((Sparkline)d).InvalidateBars();

    private void OnValuesCollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
        => InvalidateNumbers();

    private void InvalidateNumbers()
    {
        numbers = null;
        InvalidateMeasure();
        InvalidateBars();
    }

    private void InvalidateBars()
    {
        bars = null;
        InvalidateVisual();
    }

    private double[] GetNumbers()
        => numbers ??= SparklineLayout.ReadNumbers(Values);

    private void EnsureGeometry()
    {
        // A move keeps the bars; a new size, new values or settings (and a DPI change) work them out again.
        var size = RenderSize;

        if (bars is not null && size == barsSize)
        {
            return;
        }

        bars = SparklineLayout.Compute(
            GetNumbers(),
            size.Width,
            size.Height,
            VisualTreeHelper.GetDpi(this).PixelsPerDip,
            Minimum,
            Maximum,
            Scale,
            HighlightThreshold,
            BarSpacing,
            MinimumBarHeight);
        barsSize = size;
        LayoutCount++;

        normalGeometry = BuildGeometry(bars, isHighlighted: false);
        highlightGeometry = BuildGeometry(bars, isHighlighted: true);
    }

    private static StreamGeometry? BuildGeometry(
        List<SparklineBar> all,
        bool isHighlighted)
    {
        if (!all.Exists(bar => bar.IsHighlighted == isHighlighted))
        {
            return null;
        }

        var geometry = new StreamGeometry();

        using (var context = geometry.Open())
        {
            foreach (var bar in all)
            {
                if (bar.IsHighlighted != isHighlighted)
                {
                    continue;
                }

                var r = bar.Bounds;
                context.BeginFigure(r.TopLeft, isFilled: true, isClosed: true);
                context.PolyLineTo([r.TopRight, r.BottomRight, r.BottomLeft], isStroked: false, isSmoothJoin: false);
            }
        }

        geometry.Freeze();
        return geometry;
    }
}