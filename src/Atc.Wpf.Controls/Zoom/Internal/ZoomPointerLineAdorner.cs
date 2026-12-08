namespace Atc.Wpf.Controls.Zoom.Internal;

/// <summary>
/// A thin line over a <see cref="ZoomBox"/> at the pointer, across the axis of a <see cref="ZoomRuler"/>: a vertical
/// line for a horizontal ruler, a horizontal line for a vertical one. The two rulers together draw a cross.
/// </summary>
internal sealed class ZoomPointerLineAdorner : Adorner
{
    private Pen? pen;
    private double? position;
    private ZoomRulerOrientation orientation;

    public ZoomPointerLineAdorner(ZoomBox zoomBox)
        : base(zoomBox)
    {
        IsHitTestVisible = false;
    }

    /// <summary>Gets the position of the line along the ruler's axis, in the zoom box's coordinates.</summary>
    public double? Position => position;

    /// <summary>
    /// Moves the line, or hides it with <see langword="null"/>.
    /// </summary>
    public void Update(
        double? newPosition,
        ZoomRulerOrientation newOrientation,
        Brush brush)
    {
        var isNewPen = pen is null || !ReferenceEquals(pen.Brush, brush);
        if (isNewPen)
        {
            var newPen = new Pen(brush, 1);
            if (newPen.CanFreeze)
            {
                newPen.Freeze();
            }

            pen = newPen;
        }

        if (!isNewPen && Nullable.Equals(position, newPosition) && orientation == newOrientation)
        {
            return;
        }

        position = newPosition;
        orientation = newOrientation;
        InvalidateVisual();
    }

    /// <inheritdoc />
    protected override void OnRender(DrawingContext drawingContext)
    {
        ArgumentNullException.ThrowIfNull(drawingContext);

        if (position is not { } at || pen is null)
        {
            return;
        }

        var size = AdornedElement.RenderSize;

        if (orientation == ZoomRulerOrientation.Horizontal)
        {
            drawingContext.DrawLine(pen, new Point(at, 0), new Point(at, size.Height));
        }
        else
        {
            drawingContext.DrawLine(pen, new Point(0, at), new Point(size.Width, at));
        }
    }
}