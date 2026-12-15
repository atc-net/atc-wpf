// ReSharper disable once CheckNamespace
#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.Designer;

/// <summary>
/// Draws a selected item's outline, and its handles while it is the only one selected. It takes no input: the canvas
/// finds the handles itself. The lines and handles keep their size on screen at any zoom, and turn with the item.
/// </summary>
internal sealed class DesignerSelectionAdorner : Adorner
{
    private const double RotateHandleDistance = 24;
    private const double MeasurementFontSize = 11;

    private static readonly SolidColorBrush FallbackSelectionBrush = Frozen(Color.FromRgb(0x1B, 0xA1, 0xE2));
    private static readonly SolidColorBrush FallbackHandleFillBrush = Frozen(Colors.White);
    private static readonly Typeface MeasurementTypeface = new(
        SystemFonts.MessageFontFamily,
        FontStyles.Normal,
        FontWeights.Normal,
        FontStretches.Normal);

    private readonly DesignerItem item;
    private readonly DesignerCanvas canvas;
    private double screenScale = 1;
    private Pen? cachedPen;

    /// <summary>
    /// Initializes a new instance of the <see cref="DesignerSelectionAdorner"/> class.
    /// </summary>
    /// <param name="item">The selected item.</param>
    /// <param name="canvas">The item's canvas.</param>
    public DesignerSelectionAdorner(
        DesignerItem item,
        DesignerCanvas canvas)
        : base(item)
    {
        this.item = item;
        this.canvas = canvas;
        IsHitTestVisible = false;
    }

    /// <summary>
    /// Gets how many times the adorner has drawn, for tests.
    /// </summary>
    internal int RenderCount { get; private set; }

    /// <summary>
    /// Gets how many pens the adorner made: one, until the selection brush or the scale changes. For tests.
    /// </summary>
    internal int PensMade { get; private set; }

    /// <summary>
    /// Gets the scale on screen the adorner last drew for, for tests.
    /// </summary>
    internal double DrawnScale { get; private set; }

    /// <inheritdoc />
    public override GeneralTransform GetDesiredTransform(
        GeneralTransform transform)
    {
        // The layer hands the item's transform to the screen on every layout: a new zoom draws the handles again.
        if (transform is not null)
        {
            var length = (transform.Transform(new Point(1, 0)) - transform.Transform(new Point(0, 0))).Length;
            if (length > 0 && double.IsFinite(length) && System.Math.Abs(length - screenScale) > 1e-9)
            {
                screenScale = length;
                InvalidateVisual();
            }
        }

        return base.GetDesiredTransform(transform);
    }

    /// <inheritdoc />
    protected override void OnRender(DrawingContext drawingContext)
    {
        ArgumentNullException.ThrowIfNull(drawingContext);

        RenderCount++;
        DrawnScale = screenScale;

        var size = item.RenderSize;
        var unit = 1 / screenScale;
        var stroke = canvas.SelectionBrush ?? FallbackSelectionBrush;
        var fill = canvas.HandleFillBrush ?? FallbackHandleFillBrush;
        var pen = PenFor(stroke, unit);

        drawingContext.DrawRectangle(null, pen, new Rect(size));

        var (resize, rotate) = canvas.HandlesOf(item);
        var handle = canvas.HandleSize * unit;

        if (rotate)
        {
            var at = new Point(size.Width / 2, -RotateHandleDistance * unit);
            drawingContext.DrawLine(pen, new Point(size.Width / 2, 0), at);
            drawingContext.DrawEllipse(fill, pen, at, handle / 2, handle / 2);
        }

        if (resize)
        {
            foreach (var kind in DesignerGeometry.ResizeHandles)
            {
                var at = DesignerGeometry.HandlePoint(kind, size);
                drawingContext.DrawRectangle(fill, pen, new Rect(at.X - (handle / 2), at.Y - (handle / 2), handle, handle));
            }
        }

        if (item.ShowMeasurements && (resize || rotate))
        {
            DrawMeasurements(drawingContext, size, unit, stroke, fill, rotate);
        }
    }

    private static SolidColorBrush Frozen(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

    /// <summary>
    /// During a zoom the outline is drawn every frame: the pen is made again only when the brush or the scale changes.
    /// </summary>
    private Pen PenFor(
        Brush stroke,
        double thickness)
    {
        if (cachedPen is not null &&
            ReferenceEquals(cachedPen.Brush, stroke) &&
            DesignerGeometry.AreClose(cachedPen.Thickness, thickness))
        {
            return cachedPen;
        }

        PensMade++;
        cachedPen = new Pen(stroke, thickness);
        if (cachedPen.CanFreeze)
        {
            cachedPen.Freeze();
        }

        return cachedPen;
    }

    /// <summary>
    /// The size under the item and the angle above its rotate handle, in the app's format culture.
    /// </summary>
    private void DrawMeasurements(
        DrawingContext drawingContext,
        Size size,
        double unit,
        Brush foreground,
        Brush background,
        bool rotate)
    {
        var culture = CultureManager.FormatCulture;
        var pixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;
        var bounds = item.Bounds;

        var sizeText = string.Create(culture, $"{bounds.Width:0.##} × {bounds.Height:0.##}");
        DrawLabel(drawingContext, sizeText, new Point(size.Width / 2, size.Height + (6 * unit)), unit, foreground, background, culture, pixelsPerDip, above: false);

        if (rotate)
        {
            var angleText = string.Create(culture, $"{item.Angle:0.#}°");
            var top = -(RotateHandleDistance + canvas.HandleSize + 4) * unit;
            DrawLabel(drawingContext, angleText, new Point(size.Width / 2, top), unit, foreground, background, culture, pixelsPerDip, above: true);
        }
    }

    private void DrawLabel(
        DrawingContext drawingContext,
        string text,
        Point anchor,
        double unit,
        Brush foreground,
        Brush background,
        CultureInfo culture,
        double pixelsPerDip,
        bool above)
    {
        var formatted = new FormattedText(
            text,
            culture,
            FlowDirection.LeftToRight,
            MeasurementTypeface,
            MeasurementFontSize * unit,
            foreground,
            pixelsPerDip);

        var padding = 3 * unit;
        var left = anchor.X - (formatted.Width / 2);
        var top = above ? anchor.Y - formatted.Height : anchor.Y;
        drawingContext.DrawRectangle(
            background,
            null,
            new Rect(left - padding, top - (padding / 2), formatted.Width + (2 * padding), formatted.Height + padding));
        drawingContext.DrawText(formatted, new Point(left, top));
    }
}