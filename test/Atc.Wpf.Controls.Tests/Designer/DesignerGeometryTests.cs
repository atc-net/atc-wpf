namespace Atc.Wpf.Controls.Tests.Designer;

public sealed class DesignerGeometryTests
{
    private const double Precision = 1e-9;

    private static readonly Rect Box = new(100, 100, 100, 50);
    private static readonly Size NoMinimum = new(0, 0);

    [Theory]
    [InlineData(nameof(DesignerHandle.BottomRight), 10, 20, 100, 100, 110, 70)]
    [InlineData(nameof(DesignerHandle.TopLeft), 10, 20, 110, 120, 90, 30)]
    [InlineData(nameof(DesignerHandle.Right), 10, 20, 100, 100, 110, 50)]
    [InlineData(nameof(DesignerHandle.Top), 10, -20, 100, 80, 100, 70)]
    [InlineData(nameof(DesignerHandle.BottomLeft), -10, 5, 90, 100, 110, 55)]
    [InlineData(nameof(DesignerHandle.Left), 30, 0, 130, 100, 70, 50)]
    public void An_upright_item_moves_only_the_sides_of_its_handle(
        string handle,
        double dx,
        double dy,
        double left,
        double top,
        double width,
        double height)
    {
        var bounds = DesignerGeometry.Resize(Box, 0, Enum.Parse<DesignerHandle>(handle), new Vector(dx, dy), NoMinimum, keepAspectRatio: false, gridSize: 0);

        Assert.Equal(new Rect(left, top, width, height), bounds);
    }

    [Theory]
    [InlineData(30)]
    [InlineData(90)]
    [InlineData(135)]
    [InlineData(270)]
    [InlineData(-45)]
    public void A_turned_item_keeps_the_point_opposite_the_handle_where_it_was(
        double angle)
    {
        foreach (var handle in DesignerGeometry.ResizeHandles)
        {
            var bounds = DesignerGeometry.Resize(Box, angle, handle, new Vector(13, -7), NoMinimum, keepAspectRatio: false, gridSize: 0);

            var at = DesignerGeometry.HandlePoint(handle, Box.Size);
            var opposite = new Vector(0.5 - (at.X / Box.Width), 0.5 - (at.Y / Box.Height));

            AssertClose(OnCanvas(Box, angle, opposite), OnCanvas(bounds, angle, opposite));
        }
    }

    [Fact]
    public void A_turned_item_grows_along_its_own_sides()
    {
        // Turned a quarter, the item's right side faces down: dragging its right handle down widens it.
        var start = new Rect(0, 0, 100, 50);

        var bounds = DesignerGeometry.Resize(start, 90, DesignerHandle.Right, new Vector(0, 10), NoMinimum, keepAspectRatio: false, gridSize: 0);

        Assert.Equal(110, bounds.Width, Precision);
        Assert.Equal(50, bounds.Height, Precision);
        AssertClose(new Point(-5, 5), bounds.TopLeft);
    }

    [Fact]
    public void A_corner_keeps_the_proportions_when_asked()
    {
        var bounds = DesignerGeometry.Resize(Box, 0, DesignerHandle.BottomRight, new Vector(50, 0), NoMinimum, keepAspectRatio: true, gridSize: 0);

        Assert.Equal(new Rect(100, 100, 150, 75), bounds);

        // A side does not: it has only one dimension to change.
        var side = DesignerGeometry.Resize(Box, 0, DesignerHandle.Right, new Vector(50, 0), NoMinimum, keepAspectRatio: true, gridSize: 0);

        Assert.Equal(new Rect(100, 100, 150, 50), side);
    }

    [Fact]
    public void An_item_is_never_smaller_than_its_minimum_nor_than_one_unit()
    {
        var bounds = DesignerGeometry.Resize(Box, 0, DesignerHandle.BottomRight, new Vector(-500, -500), new Size(20, 10), keepAspectRatio: false, gridSize: 0);

        Assert.Equal(new Rect(100, 100, 20, 10), bounds);

        var tiny = DesignerGeometry.Resize(Box, 0, DesignerHandle.TopLeft, new Vector(500, 500), NoMinimum, keepAspectRatio: false, gridSize: 0);

        Assert.Equal(new Rect(199, 149, 1, 1), tiny);
    }

    [Fact]
    public void The_moving_sides_of_an_upright_item_snap_to_the_grid()
    {
        Assert.Equal(
            new Rect(100, 100, 110, 60),
            DesignerGeometry.Resize(Box, 0, DesignerHandle.BottomRight, new Vector(13, 7), NoMinimum, keepAspectRatio: false, gridSize: 10));

        Assert.Equal(
            new Rect(110, 110, 90, 40),
            DesignerGeometry.Resize(Box, 0, DesignerHandle.TopLeft, new Vector(13, 7), NoMinimum, keepAspectRatio: false, gridSize: 10));

        // The side that moves snaps; the other stays where it was, also off the grid.
        Assert.Equal(
            new Rect(120, 110, 83, 44),
            DesignerGeometry.Resize(new Rect(103, 104, 100, 50), 0, DesignerHandle.TopLeft, new Vector(13, 7), NoMinimum, keepAspectRatio: false, gridSize: 10));

        // A turned item has no sides along the grid.
        Assert.Equal(
            DesignerGeometry.Resize(Box, 30, DesignerHandle.BottomRight, new Vector(13, 7), NoMinimum, keepAspectRatio: false, gridSize: 0),
            DesignerGeometry.Resize(Box, 30, DesignerHandle.BottomRight, new Vector(13, 7), NoMinimum, keepAspectRatio: false, gridSize: 10));
    }

    [Fact]
    public void A_turn_adds_the_angle_the_pointer_turned_about_the_centre()
    {
        var center = new Point(0, 0);
        var up = new Point(0, -10);

        Assert.Equal(90, DesignerGeometry.Turn(center, 0, up, new Point(10, 0), snapAngle: 0), Precision);
        Assert.Equal(45, DesignerGeometry.Turn(center, 0, up, new Point(10, -10), snapAngle: 0), Precision);
        Assert.Equal(-90, DesignerGeometry.Turn(center, 0, up, new Point(-10, 0), snapAngle: 0), Precision);
        Assert.Equal(120, DesignerGeometry.Turn(center, 30, up, new Point(10, 0), snapAngle: 0), Precision);

        var fifty = center + DesignerGeometry.Rotate(new Vector(0, -10), 50);
        Assert.Equal(50, DesignerGeometry.Turn(center, 0, up, fifty, snapAngle: 0), 3);
        Assert.Equal(45, DesignerGeometry.Turn(center, 0, up, fifty, snapAngle: 15), Precision);
    }

    [Theory]
    [InlineData(-90, 270)]
    [InlineData(360, 0)]
    [InlineData(725, 5)]
    [InlineData(0, 0)]
    [InlineData(359.5, 359.5)]
    public void An_angle_is_brought_into_one_turn(
        double angle,
        double expected)
        => Assert.Equal(expected, DesignerGeometry.Normalize(angle), Precision);

    [Fact]
    public void Turned_bounds_cover_the_turned_item()
    {
        var item = new Rect(0, 0, 100, 50);

        Assert.Equal(item, DesignerGeometry.TurnedBounds(item, 0));
        Assert.Equal(item, DesignerGeometry.TurnedBounds(item, 360));

        var quarter = DesignerGeometry.TurnedBounds(item, 90);
        AssertClose(new Point(25, -25), quarter.TopLeft);
        AssertClose(new Point(75, 75), quarter.BottomRight);

        // At 45° each corner of a square reaches one side of the bounds.
        var diagonal = DesignerGeometry.TurnedBounds(new Rect(0, 0, 100, 100), 45);
        var reach = 50 * System.Math.Sqrt(2);
        AssertClose(new Point(50 - reach, 50 - reach), diagonal.TopLeft);
        AssertClose(new Point(50 + reach, 50 + reach), diagonal.BottomRight);
    }

    [Fact]
    public void A_move_is_kept_inside_the_canvas()
    {
        var covered = new Rect(10, 10, 50, 50);
        var canvas = new Size(200, 100);

        Assert.Equal(new Vector(-10, -10), DesignerGeometry.Clamp(new Vector(-20, -30), covered, canvas));
        Assert.Equal(new Vector(140, 40), DesignerGeometry.Clamp(new Vector(200, 100), covered, canvas));
        Assert.Equal(new Vector(5, 5), DesignerGeometry.Clamp(new Vector(5, 5), covered, canvas));
        Assert.Equal(new Vector(140, 40), DesignerGeometry.Clamp(new Vector(150, 45), covered, canvas));

        // A canvas without a size of its own limits only the left and the top.
        Assert.Equal(new Vector(500, 500), DesignerGeometry.Clamp(new Vector(500, 500), covered, new Size(double.NaN, double.NaN)));

        // Items wider than the canvas stay at its left.
        Assert.Equal(new Vector(0, 0), DesignerGeometry.Clamp(new Vector(10, 0), new Rect(0, 0, 300, 50), canvas));
    }

    [Theory]
    [InlineData(nameof(DesignerHandle.BottomRight), 0, "SizeNWSE")]
    [InlineData(nameof(DesignerHandle.TopLeft), 0, "SizeNWSE")]
    [InlineData(nameof(DesignerHandle.TopRight), 0, "SizeNESW")]
    [InlineData(nameof(DesignerHandle.Right), 0, "SizeWE")]
    [InlineData(nameof(DesignerHandle.Bottom), 0, "SizeNS")]
    [InlineData(nameof(DesignerHandle.Right), 90, "SizeNS")]
    [InlineData(nameof(DesignerHandle.BottomRight), 90, "SizeNESW")]
    [InlineData(nameof(DesignerHandle.Top), 45, "SizeNESW")]
    public void A_handle_shows_the_arrow_it_pulls_along(
        string handle,
        double angle,
        string cursor)
        => Assert.Equal(cursor, DesignerGeometry.ResizeCursor(Enum.Parse<DesignerHandle>(handle), angle).ToString());

    [Fact]
    public void The_handles_sit_on_the_corners_and_the_middles_of_the_sides()
    {
        var size = new Size(100, 50);

        Assert.Equal(new Point(0, 0), DesignerGeometry.HandlePoint(DesignerHandle.TopLeft, size));
        Assert.Equal(new Point(100, 0), DesignerGeometry.HandlePoint(DesignerHandle.TopRight, size));
        Assert.Equal(new Point(50, 50), DesignerGeometry.HandlePoint(DesignerHandle.Bottom, size));
        Assert.Equal(new Point(0, 25), DesignerGeometry.HandlePoint(DesignerHandle.Left, size));
        Assert.Equal(8, DesignerGeometry.ResizeHandles.Length);
    }

    /// <summary>
    /// A point of an item given as a fraction from its centre, on the canvas once turned.
    /// </summary>
    private static Point OnCanvas(
        Rect bounds,
        double angle,
        Vector fromCenter)
    {
        var center = new Point(bounds.Left + (bounds.Width / 2), bounds.Top + (bounds.Height / 2));
        return center + DesignerGeometry.Rotate(new Vector(fromCenter.X * bounds.Width, fromCenter.Y * bounds.Height), angle);
    }

    private static void AssertClose(
        Point expected,
        Point actual)
    {
        Assert.Equal(expected.X, actual.X, 6);
        Assert.Equal(expected.Y, actual.Y, 6);
    }
}