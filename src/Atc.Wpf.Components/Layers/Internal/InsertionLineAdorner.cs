// ReSharper disable once CheckNamespace
#pragma warning disable IDE0130
namespace Atc.Wpf.Components.Layers;

/// <summary>
/// A line on the top or bottom edge of a row of a <see cref="LayersPanel"/>, with a dot where it starts: where a
/// dragged layer lands.
/// </summary>
internal sealed class InsertionLineAdorner : Adorner
{
    private readonly Pen pen;

    /// <summary>
    /// Initializes a new instance of the <see cref="InsertionLineAdorner"/> class.
    /// </summary>
    /// <param name="adornedElement">The row.</param>
    /// <param name="below">Whether the line is on the row's bottom edge.</param>
    /// <param name="brush">The line's colour.</param>
    public InsertionLineAdorner(
        UIElement adornedElement,
        bool below,
        Brush brush)
        : base(adornedElement)
    {
        Below = below;
        IsHitTestVisible = false;
        pen = new Pen(brush, 2)
        {
            StartLineCap = PenLineCap.Round,
            EndLineCap = PenLineCap.Round,
        };

        if (pen.CanFreeze)
        {
            pen.Freeze();
        }
    }

    /// <summary>
    /// Gets a value indicating whether the line is on the row's bottom edge.
    /// </summary>
    public bool Below { get; }

    /// <inheritdoc />
    protected override void OnRender(DrawingContext drawingContext)
    {
        var size = AdornedElement.RenderSize;
        var y = Below ? size.Height - 1 : 1;
        drawingContext.DrawEllipse(pen.Brush, pen: null, new Point(5, y), 3, 3);
        drawingContext.DrawLine(pen, new Point(5, y), new Point(System.Math.Max(5, size.Width - 4), y));
    }
}