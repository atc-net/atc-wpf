namespace Atc.Wpf.Controls.Zoom;

/// <content>
/// The pointer marker of the <see cref="ZoomRuler"/>, and the line over the zoom box's content.
/// </content>
public sealed partial class ZoomRuler
{
    private const double MarkerSize = 5;

    /// <summary>
    /// Drawn once and moved with its transform, so a mouse move does not render the ticks and labels again.
    /// </summary>
    private readonly DrawingVisual pointerMarker = new();
    private readonly TranslateTransform pointerMarkerTransform = new();

    private Point? pointerPoint;
    private bool isPointerMarkerDrawn;
    private Size pointerMarkerDrawnSize;
    private ZoomPointerLineAdorner? pointerLine;

    /// <summary>
    /// Gets the position of the pointer marker along the ruler, or <see langword="null"/> while it is hidden.
    /// </summary>
    internal double? PointerMarkerPosition
        => isPointerMarkerDrawn ? GetAxisPosition(pointerPoint) : null;

    /// <summary>
    /// Gets the line over the zoom box's content, while <see cref="ShowPointerLine"/> shows one.
    /// </summary>
    internal ZoomPointerLineAdorner? PointerLine => pointerLine;

    /// <inheritdoc />
    protected override int VisualChildrenCount => 1;

    /// <inheritdoc />
    protected override Visual GetVisualChild(int index)
        => index == 0
            ? pointerMarker
            : throw new ArgumentOutOfRangeException(nameof(index));

    /// <summary>
    /// Moves the marker and the line to the pointer, given in the zoom box's coordinates, or hides them with
    /// <see langword="null"/>.
    /// </summary>
    internal void UpdatePointerPosition(Point? positionInZoomBox)
    {
        pointerPoint = positionInZoomBox;
        UpdatePointer();
    }

    /// <inheritdoc />
    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        UpdatePointer();
    }

    private static void OnPointerAppearanceChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var ruler = (ZoomRuler)d;
        ruler.isPointerMarkerDrawn = false;
        ruler.pointerMarkerDrawnSize = Size.Empty;
        ruler.UpdatePointer();
    }

    private void OnZoomBoxMouseMove(
        object sender,
        MouseEventArgs e)
    {
        if (ShowPointerMarker || ShowPointerLine)
        {
            UpdatePointerPosition(e.GetPosition((IInputElement)sender));
        }
    }

    private void OnZoomBoxMouseLeave(
        object sender,
        MouseEventArgs e)
        => UpdatePointerPosition(positionInZoomBox: null);

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
        => UpdatePointer();

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
    {
        // Not loaded any more, so the line is taken off the zoom box too.
        pointerPoint = null;
        UpdatePointer();
    }

    private double? GetAxisPosition(Point? point)
        => point is { } p
            ? Orientation == ZoomRulerOrientation.Horizontal ? p.X : p.Y
            : null;

    private void UpdatePointer()
    {
        var position = GetAxisPosition(pointerPoint);
        UpdatePointerMarker(ShowPointerMarker ? position : null);
        UpdatePointerLine(position);
    }

    private void UpdatePointerMarker(double? position)
    {
        if (position is not { } at)
        {
            if (isPointerMarkerDrawn || pointerMarkerDrawnSize != Size.Empty)
            {
                using (pointerMarker.RenderOpen())
                {
                    // Empty: the marker is hidden.
                }

                isPointerMarkerDrawn = false;
                pointerMarkerDrawnSize = Size.Empty;
            }

            return;
        }

        var size = RenderSize;
        if (!isPointerMarkerDrawn || pointerMarkerDrawnSize != size)
        {
            DrawPointerMarker(size);
            pointerMarker.Transform = pointerMarkerTransform;
            isPointerMarkerDrawn = true;
            pointerMarkerDrawnSize = size;
        }

        if (Orientation == ZoomRulerOrientation.Horizontal)
        {
            pointerMarkerTransform.X = at;
            pointerMarkerTransform.Y = 0;
        }
        else
        {
            pointerMarkerTransform.X = 0;
            pointerMarkerTransform.Y = at;
        }
    }

    /// <summary>
    /// A line across the ruler at 0, with a small triangle pointing at the content; moved by its transform.
    /// </summary>
    private void DrawPointerMarker(Size size)
    {
        var brush = PointerMarkerBrush;
        var pen = new Pen(brush, 1);
        if (pen.CanFreeze)
        {
            pen.Freeze();
        }

        var triangle = new StreamGeometry();
        using (var context = triangle.Open())
        {
            if (Orientation == ZoomRulerOrientation.Horizontal)
            {
                context.BeginFigure(new Point(-MarkerSize, size.Height - MarkerSize), isFilled: true, isClosed: true);
                context.LineTo(new Point(MarkerSize, size.Height - MarkerSize), isStroked: false, isSmoothJoin: false);
                context.LineTo(new Point(0, size.Height), isStroked: false, isSmoothJoin: false);
            }
            else
            {
                context.BeginFigure(new Point(size.Width - MarkerSize, -MarkerSize), isFilled: true, isClosed: true);
                context.LineTo(new Point(size.Width - MarkerSize, MarkerSize), isStroked: false, isSmoothJoin: false);
                context.LineTo(new Point(size.Width, 0), isStroked: false, isSmoothJoin: false);
            }
        }

        triangle.Freeze();

        using var dc = pointerMarker.RenderOpen();

        if (Orientation == ZoomRulerOrientation.Horizontal)
        {
            dc.DrawLine(pen, new Point(0, 0), new Point(0, size.Height));
        }
        else
        {
            dc.DrawLine(pen, new Point(0, 0), new Point(size.Width, 0));
        }

        dc.DrawGeometry(brush, pen: null, triangle);
    }

    private void UpdatePointerLine(double? position)
    {
        var box = ZoomBox;
        if (!ShowPointerLine || box is null || !IsLoaded)
        {
            DetachPointerLine();
            return;
        }

        if (pointerLine is not null && !ReferenceEquals(pointerLine.AdornedElement, box))
        {
            DetachPointerLine();
        }

        if (pointerLine is null)
        {
            if (AdornerLayer.GetAdornerLayer(box) is not { } layer)
            {
                return;
            }

            pointerLine = new ZoomPointerLineAdorner(box);
            layer.Add(pointerLine);
        }

        pointerLine.Update(position, Orientation, PointerMarkerBrush);
    }

    private void DetachPointerLine()
    {
        if (pointerLine is null)
        {
            return;
        }

        (VisualTreeHelper.GetParent(pointerLine) as AdornerLayer)?.Remove(pointerLine);
        pointerLine = null;
    }
}