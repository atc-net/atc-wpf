// ReSharper disable once CheckNamespace
#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.Designer;

/// <summary>
/// The arithmetic of moving, resizing and turning an item that turns about its centre: pure functions, so they are
/// tested without a window.
/// </summary>
internal static class DesignerGeometry
{
    /// <summary>
    /// The resize handles, in the order they are drawn and hit: corners first, so a corner wins over the side it
    /// lies on.
    /// </summary>
    public static readonly DesignerHandle[] ResizeHandles =
    [
        DesignerHandle.TopLeft,
        DesignerHandle.TopRight,
        DesignerHandle.BottomRight,
        DesignerHandle.BottomLeft,
        DesignerHandle.Top,
        DesignerHandle.Right,
        DesignerHandle.Bottom,
        DesignerHandle.Left,
    ];

    /// <summary>
    /// Gets where a resize handle sits on an item of a size, in the item's own (unturned) coordinates.
    /// </summary>
    /// <param name="handle">The handle.</param>
    /// <param name="size">The item's size.</param>
    /// <returns>The handle's centre.</returns>
    public static Point HandlePoint(
        DesignerHandle handle,
        Size size)
    {
        var (x, y) = Sides(handle);
        return new Point((x + 1) / 2d * size.Width, (y + 1) / 2d * size.Height);
    }

    /// <summary>
    /// Turns a vector by an angle in degrees, clockwise as WPF turns.
    /// </summary>
    /// <param name="vector">The vector.</param>
    /// <param name="degrees">The angle.</param>
    /// <returns>The turned vector.</returns>
    public static Vector Rotate(
        Vector vector,
        double degrees)
    {
        var radians = degrees * System.Math.PI / 180;
        var cos = System.Math.Cos(radians);
        var sin = System.Math.Sin(radians);
        return new Vector((vector.X * cos) - (vector.Y * sin), (vector.X * sin) + (vector.Y * cos));
    }

    /// <summary>
    /// Gets the bounds an item covers on its canvas once turned about its centre.
    /// </summary>
    /// <param name="bounds">The item's unturned bounds: its left, top, width and height.</param>
    /// <param name="angle">The item's angle in degrees.</param>
    /// <returns>The smallest upright rectangle round the turned item.</returns>
    public static Rect TurnedBounds(
        Rect bounds,
        double angle)
    {
        if (IsUpright(angle))
        {
            return bounds;
        }

        var center = new Point(bounds.Left + (bounds.Width / 2), bounds.Top + (bounds.Height / 2));
        var half = new Vector(bounds.Width / 2, bounds.Height / 2);
        var corners = new[]
        {
            center + Rotate(new Vector(-half.X, -half.Y), angle),
            center + Rotate(new Vector(half.X, -half.Y), angle),
            center + Rotate(new Vector(half.X, half.Y), angle),
            center + Rotate(new Vector(-half.X, half.Y), angle),
        };

        var result = new Rect(corners[0], corners[1]);
        result.Union(corners[2]);
        result.Union(corners[3]);
        return result;
    }

    /// <summary>
    /// Resizes an item by dragging one of its handles: the opposite corner (or side) stays where it is on the canvas,
    /// also when the item is turned.
    /// </summary>
    /// <param name="start">The item's bounds when the drag started.</param>
    /// <param name="angle">The item's angle in degrees.</param>
    /// <param name="handle">The handle dragged.</param>
    /// <param name="delta">How far the pointer moved since the drag started, in canvas units.</param>
    /// <param name="minimum">The smallest size the item may get.</param>
    /// <param name="keepAspectRatio">Whether a corner keeps the item's proportions.</param>
    /// <param name="gridSize">The grid the moving sides snap to when the item is upright; 0 for none.</param>
    /// <returns>The item's new bounds.</returns>
    public static Rect Resize(
        Rect start,
        double angle,
        DesignerHandle handle,
        Vector delta,
        Size minimum,
        bool keepAspectRatio,
        double gridSize)
    {
        var (x, y) = Sides(handle);
        var local = Rotate(delta, -angle);

        var width = start.Width + (x * local.X);
        var height = start.Height + (y * local.Y);

        var isCorner = x != 0 && y != 0;
        if (keepAspectRatio && isCorner && start.Width > 0 && start.Height > 0)
        {
            var factor = System.Math.Max(width / start.Width, height / start.Height);
            width = start.Width * factor;
            height = start.Height * factor;
        }
        else if (gridSize > 0 && IsUpright(angle))
        {
            (width, height) = SnapSides(start, x, y, width, height, gridSize);
        }

        width = System.Math.Max(width, System.Math.Max(minimum.Width, 1));
        height = System.Math.Max(height, System.Math.Max(minimum.Height, 1));

        // The point opposite the handle stays put on the canvas.
        var anchor = new Vector(-x / 2d, -y / 2d);
        var center = new Point(start.Left + (start.Width / 2), start.Top + (start.Height / 2));
        var anchorPoint = center + Rotate(new Vector(anchor.X * start.Width, anchor.Y * start.Height), angle);
        var newCenter = anchorPoint - Rotate(new Vector(anchor.X * width, anchor.Y * height), angle);

        return new Rect(newCenter.X - (width / 2), newCenter.Y - (height / 2), width, height);
    }

    /// <summary>
    /// Gets the angle an item gets when its rotate handle is dragged: the start angle plus the angle the pointer
    /// turned about the item's centre.
    /// </summary>
    /// <param name="center">The item's centre on the canvas.</param>
    /// <param name="startAngle">The item's angle when the drag started.</param>
    /// <param name="from">Where the drag started.</param>
    /// <param name="to">Where the pointer is now.</param>
    /// <param name="snapAngle">The step the angle snaps to; 0 for none.</param>
    /// <returns>The new angle in degrees, not yet brought into [0, 360).</returns>
    public static double Turn(
        Point center,
        double startAngle,
        Point from,
        Point to,
        double snapAngle)
    {
        var angle = startAngle + Vector.AngleBetween(from - center, to - center);

        if (snapAngle > 0)
        {
            angle = System.Math.Round(angle / snapAngle) * snapAngle;
        }

        return System.Math.Round(angle, 3);
    }

    /// <summary>
    /// Brings an angle into [0, 360).
    /// </summary>
    /// <param name="angle">The angle in degrees.</param>
    /// <returns>The same direction in [0, 360).</returns>
    public static double Normalize(double angle)
        => ((angle % 360) + 360) % 360;

    /// <summary>
    /// Snaps a value to a grid.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="gridSize">The grid size; 0 or less leaves the value as it is.</param>
    /// <returns>The nearest multiple of the grid size.</returns>
    public static double Snap(
        double value,
        double gridSize)
        => gridSize > 0
            ? System.Math.Round(value / gridSize) * gridSize
            : value;

    /// <summary>
    /// Keeps a move inside the canvas: no item goes left of or above 0, nor (when the canvas has a size) past its
    /// right or bottom edge.
    /// </summary>
    /// <param name="delta">The move.</param>
    /// <param name="covered">The bounds the moving items cover together, before the move.</param>
    /// <param name="canvasSize">The canvas size; a NaN or infinite side is not a limit.</param>
    /// <returns>The move, shortened where it would leave the canvas.</returns>
    public static Vector Clamp(
        Vector delta,
        Rect covered,
        Size canvasSize)
    {
        var x = System.Math.Max(delta.X, -covered.Left);
        var y = System.Math.Max(delta.Y, -covered.Top);

        if (double.IsFinite(canvasSize.Width) && covered.Right + x > canvasSize.Width)
        {
            x = System.Math.Max(canvasSize.Width - covered.Right, -covered.Left);
        }

        if (double.IsFinite(canvasSize.Height) && covered.Bottom + y > canvasSize.Height)
        {
            y = System.Math.Max(canvasSize.Height - covered.Bottom, -covered.Top);
        }

        return new Vector(x, y);
    }

    /// <summary>
    /// Gets the resize cursor of a handle on an item turned by an angle: the arrow that points the way the handle
    /// pulls.
    /// </summary>
    /// <param name="handle">The handle.</param>
    /// <param name="angle">The item's angle in degrees.</param>
    /// <returns>One of the four resize cursors.</returns>
    public static Cursor ResizeCursor(
        DesignerHandle handle,
        double angle)
    {
        var (x, y) = Sides(handle);
        var direction = Rotate(new Vector(x, y), angle);
        var degrees = Normalize(System.Math.Atan2(direction.Y, direction.X) * 180 / System.Math.PI) % 180;

        return degrees switch
        {
            < 22.5 or >= 157.5 => Cursors.SizeWE,
            < 67.5 => Cursors.SizeNWSE,
            < 112.5 => Cursors.SizeNS,
            _ => Cursors.SizeNESW,
        };
    }

    /// <summary>
    /// Gets a value indicating whether an angle leaves an item upright.
    /// </summary>
    /// <param name="angle">The angle in degrees.</param>
    /// <returns><see langword="true"/> for a whole number of turns.</returns>
    public static bool IsUpright(double angle)
        => System.Math.Abs(angle % 360) < 1e-9;

    /// <summary>
    /// Gets a value indicating whether two lengths or angles are the same, but for rounding.
    /// </summary>
    /// <param name="a">One value.</param>
    /// <param name="b">The other value.</param>
    /// <returns><see langword="true"/> when they differ by less than a billionth.</returns>
    public static bool AreClose(
        double a,
        double b)
        => System.Math.Abs(a - b) < 1e-9;

    /// <summary>
    /// The sides a handle moves: -1 the left or top, 1 the right or bottom, 0 neither.
    /// </summary>
    private static (int X, int Y) Sides(DesignerHandle handle)
        => handle switch
        {
            DesignerHandle.TopLeft => (-1, -1),
            DesignerHandle.Top => (0, -1),
            DesignerHandle.TopRight => (1, -1),
            DesignerHandle.Right => (1, 0),
            DesignerHandle.BottomRight => (1, 1),
            DesignerHandle.Bottom => (0, 1),
            DesignerHandle.BottomLeft => (-1, 1),
            DesignerHandle.Left => (-1, 0),
            _ => (0, 0),
        };

    /// <summary>
    /// An upright item: the sides that move go to the nearest grid line.
    /// </summary>
    private static (double Width, double Height) SnapSides(
        Rect start,
        int x,
        int y,
        double width,
        double height,
        double gridSize)
    {
        if (x > 0)
        {
            width = Snap(start.Left + width, gridSize) - start.Left;
        }
        else if (x < 0)
        {
            width = start.Right - Snap(start.Right - width, gridSize);
        }

        if (y > 0)
        {
            height = Snap(start.Top + height, gridSize) - start.Top;
        }
        else if (y < 0)
        {
            height = start.Bottom - Snap(start.Bottom - height, gridSize);
        }

        return (width, height);
    }
}