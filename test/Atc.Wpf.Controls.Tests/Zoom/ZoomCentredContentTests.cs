namespace Atc.Wpf.Controls.Tests.Zoom;

/// <summary>
/// Content smaller than the view is drawn centred in it. 410 × 310 in a 1000 × 600 view at zoom 1 puts the content's 0
/// at 295 across and 145 down: no tick step or grid spacing of the view's own edge lands there.
/// </summary>
public sealed class ZoomCentredContentTests
{
    [StaFact]
    public void The_zoom_box_maps_content_to_where_it_draws_it_centred()
    {
        using var host = ShowZoomBox(out var zoomBox, ruler: null);

        Assert.Equal(new Point(295, 145), zoomBox.ContentToView(new Point(0, 0)));
        Assert.Equal(new Point(705, 455), zoomBox.ContentToView(new Point(410, 310)));
        Assert.Equal(new Point(0, 0), zoomBox.ViewToContent(new Point(295, 145)));
        Assert.Equal(new Point(-295, -145), zoomBox.ViewToContent(new Point(0, 0)));
    }

    [StaFact]
    public void Zoomed_past_the_view_the_content_is_no_longer_centred()
    {
        using var host = ShowZoomBox(out var zoomBox, ruler: null);

        zoomBox.ViewportZoom = 4;
        zoomBox.ContentOffsetX = 100;
        zoomBox.ContentOffsetY = 50;
        host.Settle();

        Assert.Equal(new Point(-400, -200), zoomBox.ContentToView(new Point(0, 0)));
        Assert.Equal(new Point(100, 50), zoomBox.ViewToContent(new Point(0, 0)));
    }

    [StaFact]
    public void Without_a_template_the_mapping_follows_the_offset_and_the_zoom()
    {
        var zoomBox = new ZoomBox { ConstraintMode = ZoomConstraintMode.Free, ContentOffsetX = 10, ContentOffsetY = 20 };

        Assert.Equal(new Point(-10, -20), zoomBox.ContentToView(new Point(0, 0)));
        Assert.Equal(new Point(10, 20), zoomBox.ViewToContent(new Point(0, 0)));
    }

    [StaFact]
    public void A_horizontal_ruler_counts_from_where_centred_content_starts()
    {
        var ruler = new ZoomRuler { Height = 20 };
        using var host = ShowZoomBox(out _, ruler);

        // At zoom 1 a tick every 50 and a label every 250 content units, from the content's 0.
        var majorTicks = DrawnTicks(ruler, ZoomRulerOrientation.Horizontal, major: true);
        Assert.Equal(new double[] { 45, 295, 545, 795 }, majorTicks);
        Assert.All(DrawnTicks(ruler, ZoomRulerOrientation.Horizontal, major: false), x => Assert.Equal(45, x % 50, precision: 6));
    }

    [StaFact]
    public void A_vertical_ruler_counts_from_where_centred_content_starts()
    {
        var ruler = new ZoomRuler { Width = 20, Orientation = ZoomRulerOrientation.Vertical };
        using var host = ShowZoomBox(out _, ruler);

        Assert.Equal(new double[] { 145, 395 }, DrawnTicks(ruler, ZoomRulerOrientation.Vertical, major: true));
    }

    [StaFact]
    public void The_ruler_is_drawn_anew_when_the_view_changes_size_and_centres_the_content_anew()
    {
        var ruler = new ZoomRuler { Height = 20 };
        using var host = ShowZoomBox(out var zoomBox, ruler);
        var placementChanges = 0;
        zoomBox.ContentPlacementChanged += (_, _) => placementChanges++;

        host.Window.Width = 790;
        host.Settle();

        Assert.True(placementChanges > 0);
        Assert.Equal(new Point(190, 145), zoomBox.ContentToView(new Point(0, 0)));
        Assert.Equal(new double[] { 190, 440, 690 }, DrawnTicks(ruler, ZoomRulerOrientation.Horizontal, major: true));
    }

    [StaFact]
    public void The_grid_overlay_draws_its_lines_on_the_centred_content()
    {
        using var host = ShowZoomBox(out var zoomBox, ruler: null);
        var overlay = ZoomGridOverlay.Attach(zoomBox);
        host.Settle();

        // A line every 50 content units, so one on the content's left and top edges.
        var lines = DrawnLines(overlay);
        var across = lines.Where(x => System.Math.Abs(x.StartPoint.X - x.EndPoint.X) < 0.001).Select(x => x.StartPoint.X).ToList();
        var down = lines.Where(x => System.Math.Abs(x.StartPoint.Y - x.EndPoint.Y) < 0.001).Select(x => x.StartPoint.Y).ToList();
        Assert.Contains(295.0, across);
        Assert.Contains(145.0, down);
        Assert.All(across, x => Assert.Equal(45, x % 50, precision: 6));
        Assert.All(down, y => Assert.Equal(45, y % 50, precision: 6));

        overlay.Detach();
    }

    private static List<double> DrawnTicks(
        ZoomRuler ruler,
        ZoomRulerOrientation orientation,
        bool major)
    {
        var thickness = orientation == ZoomRulerOrientation.Horizontal ? ruler.ActualHeight : ruler.ActualWidth;
        return DrawnLines(ruler)
            .Select(x => orientation == ZoomRulerOrientation.Horizontal
                ? (Position: x.StartPoint.X, Length: System.Math.Abs(x.EndPoint.Y - x.StartPoint.Y))
                : (Position: x.StartPoint.Y, Length: System.Math.Abs(x.EndPoint.X - x.StartPoint.X)))
            .Where(x => x.Length > thickness / 2 == major)
            .Select(x => System.Math.Round(x.Position, 6))
            .Order()
            .ToList();
    }

    private static List<LineGeometry> DrawnLines(Visual visual)
    {
        var lines = new List<LineGeometry>();
        Collect(VisualTreeHelper.GetDrawing(visual));
        return lines;

        void Collect(Drawing? drawing)
        {
            switch (drawing)
            {
                case DrawingGroup group:
                    foreach (var child in group.Children)
                    {
                        Collect(child);
                    }

                    break;
                case GeometryDrawing { Geometry: LineGeometry line }:
                    lines.Add(line);
                    break;
            }
        }
    }

    private static OffScreenHost ShowZoomBox(
        out ZoomBox zoomBox,
        ZoomRuler? ruler)
    {
        zoomBox = new ZoomBox
        {
            MinimumZoom = 0.1,
            Content = new Canvas { Width = 410, Height = 310 },
        };

        var panel = new DockPanel();

        if (ruler is not null)
        {
            ruler.ZoomBox = zoomBox;
            DockPanel.SetDock(ruler, ruler.Orientation == ZoomRulerOrientation.Horizontal ? Dock.Top : Dock.Left);
            panel.Children.Add(ruler);
        }

        panel.Children.Add(zoomBox);

        var host = OffScreenHost.Show(
            panel,
            new OffScreenHostOptions
            {
                Width = ruler?.Orientation == ZoomRulerOrientation.Vertical ? 1020 : 1000,
                Height = ruler?.Orientation == ZoomRulerOrientation.Horizontal ? 620 : 600,
            });
        zoomBox.ViewportZoom = 1;
        host.Settle();
        return host;
    }
}