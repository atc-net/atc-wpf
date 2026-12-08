// ReSharper disable once CheckNamespace
#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.Designer;

/// <summary>
/// Draws the rubber band a drag on the empty canvas makes. It takes no input; the canvas runs the drag.
/// </summary>
internal sealed class DesignerRubberBandAdorner : Adorner
{
    private static readonly SolidColorBrush FallbackBrush = Frozen(Color.FromRgb(0x1B, 0xA1, 0xE2));
    private static readonly SolidColorBrush FallbackFillBrush = Frozen(Color.FromArgb(0x33, 0x1B, 0xA1, 0xE2));

    private readonly DesignerCanvas canvas;
    private Rect band = Rect.Empty;

    /// <summary>
    /// Initializes a new instance of the <see cref="DesignerRubberBandAdorner"/> class.
    /// </summary>
    /// <param name="canvas">The canvas the band is drawn on.</param>
    public DesignerRubberBandAdorner(DesignerCanvas canvas)
        : base(canvas)
    {
        this.canvas = canvas;
        IsHitTestVisible = false;
    }

    /// <summary>
    /// Shows the band over a rectangle of the canvas.
    /// </summary>
    /// <param name="bounds">The band, in canvas units.</param>
    public void Show(Rect bounds)
    {
        band = bounds;
        InvalidateVisual();
    }

    /// <inheritdoc />
    protected override void OnRender(DrawingContext drawingContext)
    {
        ArgumentNullException.ThrowIfNull(drawingContext);

        if (band.IsEmpty)
        {
            return;
        }

        var pen = new Pen(canvas.RubberBandBrush ?? FallbackBrush, 1 / canvas.ScreenScale());
        pen.Freeze();
        drawingContext.DrawRectangle(canvas.RubberBandFillBrush ?? FallbackFillBrush, pen, band);
    }

    private static SolidColorBrush Frozen(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }
}