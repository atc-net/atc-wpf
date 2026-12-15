namespace Atc.Wpf.Controls.Tests.Zoom;

/// <summary>
/// The labels follow the format culture, which is process-wide, so these tests don't run alongside others.
/// </summary>
[Collection(nameof(UiCultureTestGroup))]
public sealed class ZoomRulerUnitsTests : IDisposable
{
    private static readonly CultureInfo EnUs = CultureInfo.GetCultureInfo("en-US");
    private static readonly CultureInfo DaDk = CultureInfo.GetCultureInfo("da-DK");

    private readonly CultureInfo originalUiCulture = Atc.Wpf.Translation.CultureManager.UiCulture;
    private readonly CultureInfo originalCulture = Thread.CurrentThread.CurrentCulture;
    private readonly Atc.Wpf.Translation.FormatCulturePolicy originalPolicy = Atc.Wpf.Translation.CultureManager.FormatCulturePolicy;
    private readonly CultureInfo originalFormatCulture = Atc.Wpf.Translation.CultureManager.FormatCulture;
    private readonly List<Window> windows = [];

    public ZoomRulerUnitsTests()
        => Atc.Wpf.Translation.CultureManager.UiCulture = EnUs;

    public void Dispose()
    {
        foreach (var window in windows)
        {
            window.Close();
        }

        Atc.Wpf.Translation.CultureManager.FormatCulturePolicy = Atc.Wpf.Translation.FormatCulturePolicy.Fixed;
        Atc.Wpf.Translation.CultureManager.UiCulture = originalUiCulture;
        Atc.Wpf.Translation.CultureManager.SetBackendCulture(originalFormatCulture);
        Atc.Wpf.Translation.CultureManager.FormatCulturePolicy = originalPolicy;
        Thread.CurrentThread.CurrentCulture = originalCulture;
        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
    }

    [StaTheory]
    [InlineData(1, "0 mm", "100 mm", "1000 mm", 11)]
    [InlineData(0.2, "0 mm", "500 mm", "5000 mm", 11)]
    [InlineData(0.1, "0 m", "1 m", "10 m", 11)]
    [InlineData(0.004, "0 m", "20 m", "240 m", 13)]
    public void Metric_labels_land_on_round_values_in_a_unit_picked_for_the_zoom(
        double zoom,
        string first,
        string second,
        string last,
        int count)
    {
        var ruler = CreateRuler(contentUnitsPerMillimeter: 1);

        var labels = Labels(ruler, zoom);

        Assert.Equal(count, labels.Count);
        Assert.Equal(first, labels[0]);
        Assert.Equal(second, labels[1]);
        Assert.Equal(last, labels[^1]);
    }

    [StaFact]
    public void The_ticks_between_the_labels_divide_the_labelled_step()
    {
        var ruler = CreateRuler(contentUnitsPerMillimeter: 1);

        var ticks = ruler.GetTicks(zoom: 1, offset: 0, extent: 1000);

        // 100 mm between the labels and a tick every 10 mm.
        Assert.Equal(101, ticks.Count);
        Assert.Equal(11, ticks.Count(x => x.IsMajor));
        Assert.All(ticks.Where(x => x.IsMajor), x => Assert.Equal(0, x.Value % 100, 6));
        Assert.Equal(10, ticks[1].ScreenPosition - ticks[0].ScreenPosition, 6);
    }

    [StaFact]
    public void A_fixed_unit_is_kept_at_every_zoom()
    {
        var ruler = CreateRuler(contentUnitsPerMillimeter: 1);
        ruler.Unit = LengthUnitType.Centimeter;

        Assert.Equal(["0 cm", "10 cm", "20 cm"], Labels(ruler, zoom: 1).Take(3), StringComparer.Ordinal);
        Assert.Equal(["0 cm", "200 cm", "400 cm"], Labels(ruler, zoom: 0.05).Take(3), StringComparer.Ordinal);
        Assert.Equal(["0 cm", "500 cm", "1000 cm"], Labels(ruler, zoom: 0.03).Take(3), StringComparer.Ordinal);
    }

    [StaFact]
    public void Labels_use_the_format_culture_that_follows_the_language()
    {
        var ruler = CreateRuler(contentUnitsPerMillimeter: 1);
        ruler.Unit = LengthUnitType.Meter;

        Assert.Equal(["0 m", "0.5 m", "1 m", "1.5 m"], Labels(ruler, zoom: 0.2).Take(4), StringComparer.Ordinal);

        Atc.Wpf.Translation.CultureManager.UiCulture = DaDk;

        Assert.Equal(["0 m", "0,5 m", "1 m", "1,5 m"], Labels(ruler, zoom: 0.2).Take(4), StringComparer.Ordinal);
    }

    /// <summary>
    /// An English UI with Danish numbers (Atc.Wpf.Translation.FormatCulturePolicy.Regional on a Danish PC, or a format set apart from the
    /// language): the labels are in the format culture, as the app's own numbers and a binding's StringFormat are.
    /// </summary>
    [StaFact]
    public void Labels_use_the_format_culture_when_it_is_not_the_language()
    {
        Atc.Wpf.Translation.CultureManager.FormatCulturePolicy = Atc.Wpf.Translation.FormatCulturePolicy.Fixed;
        Atc.Wpf.Translation.CultureManager.SetBackendCulture(DaDk);
        var ruler = CreateRuler(contentUnitsPerMillimeter: 1);
        ruler.Unit = LengthUnitType.Meter;

        Assert.Equal("en-US", CultureInfo.CurrentUICulture.Name);
        Assert.Equal(["0 m", "0,5 m", "1 m", "1,5 m", "2 m", "2,5 m"], Labels(ruler, zoom: 0.2).Take(6), StringComparer.Ordinal);
    }

    [StaFact]
    public void The_drawn_labels_follow_a_change_of_the_format_culture_alone()
    {
        Atc.Wpf.Translation.CultureManager.FormatCulturePolicy = Atc.Wpf.Translation.FormatCulturePolicy.Fixed;
        Atc.Wpf.Translation.CultureManager.SetBackendCulture(DaDk);
        var zoomBox = new ZoomBox { MinimumZoom = 0.1, Content = new Canvas { Width = 5000, Height = 5000 } };
        var ruler = new ZoomRuler
        {
            ZoomBox = zoomBox,
            Height = 20,
            ContentUnitsPerMillimeter = 1,
            Unit = LengthUnitType.Meter,
        };
        var panel = new DockPanel();
        DockPanel.SetDock(ruler, Dock.Top);
        panel.Children.Add(ruler);
        panel.Children.Add(zoomBox);
        ShowWindow(panel);
        zoomBox.ViewportZoom = 0.2;
        Pump();
        Assert.Contains("0,5 m", DrawnTexts(ruler), StringComparer.Ordinal);

        Atc.Wpf.Translation.CultureManager.SetBackendCulture(EnUs);
        Pump();

        Assert.Contains("0.5 m", DrawnTexts(ruler), StringComparer.Ordinal);
        Assert.DoesNotContain("0,5 m", DrawnTexts(ruler), StringComparer.Ordinal);
    }

    [StaFact]
    public void Labels_can_leave_the_unit_out()
    {
        var ruler = CreateRuler(contentUnitsPerMillimeter: 1);
        ruler.Unit = LengthUnitType.Meter;
        ruler.ShowUnitOnMajorTicks = false;

        Assert.Equal(["0", "0.5", "1"], Labels(ruler, zoom: 0.2).Take(3), StringComparer.Ordinal);
    }

    [StaTheory]
    [InlineData(3.5, "0 in", "1 in", "11 in", 8)]
    [InlineData(0.14, "0 ft", "2 ft", "22 ft", 8)]
    [InlineData(0.001, "0 ft", "500 ft", "3000 ft", 10)]
    public void Imperial_labels_are_whole_inches_or_feet(
        double zoom,
        string first,
        string second,
        string last,
        int ticksPerLabel)
    {
        var ruler = CreateRuler(contentUnitsPerMillimeter: 1);
        ruler.MeasurementSystem = MeasurementSystemType.Imperial;

        var ticks = ruler.GetTicks(zoom, offset: 0, extent: 1000);
        var labels = ticks.Where(x => x.Label is not null).Select(x => x.Label).ToList();

        Assert.Equal(first, labels[0]);
        Assert.Equal(second, labels[1]);
        Assert.Equal(last, labels[^1]);
        Assert.Equal(ticksPerLabel, ticks.FindIndex(1, x => x.IsMajor));
    }

    [StaFact]
    public void Inches_are_split_into_halves_and_quarters_when_zoomed_in()
    {
        var ruler = CreateRuler(contentUnitsPerMillimeter: 1);
        ruler.Unit = LengthUnitType.Inch;

        Assert.Equal(["0 in", "0.25 in", "0.5 in", "0.75 in", "1 in"], Labels(ruler, zoom: 20).Take(5), StringComparer.Ordinal);
    }

    [StaFact]
    public void The_origin_puts_0_anywhere_and_values_before_it_are_negative()
    {
        var ruler = CreateRuler(contentUnitsPerMillimeter: 1);
        ruler.Origin = 437.5;

        var majors = ruler.GetTicks(zoom: 1, offset: 0, extent: 1000).Where(x => x.IsMajor).ToList();

        Assert.Equal(37.5, majors[0].ScreenPosition, 6);
        Assert.Equal("-400 mm", majors[0].Label);
        Assert.Equal("0 mm", majors.Single(x => System.Math.Abs(x.ScreenPosition - 437.5) < 1e-6).Label);
        Assert.Equal("500 mm", majors[^1].Label);
        Assert.DoesNotContain(majors, x => x.Label!.StartsWith("-0", StringComparison.Ordinal));
    }

    [StaFact]
    public void A_reversed_ruler_counts_the_other_way()
    {
        var ruler = CreateRuler(contentUnitsPerMillimeter: 1);
        ruler.Origin = 500;
        ruler.IsReversed = true;

        var majors = ruler.GetTicks(zoom: 1, offset: 0, extent: 1000).Where(x => x.IsMajor).ToList();

        Assert.Equal("500 mm", majors[0].Label);
        Assert.Equal(0, majors[0].ScreenPosition, 6);
        Assert.Equal("100 mm", majors.Single(x => System.Math.Abs(x.ScreenPosition - 400) < 1e-6).Label);
        Assert.Equal("-100 mm", majors.Single(x => System.Math.Abs(x.ScreenPosition - 600) < 1e-6).Label);
        Assert.Equal("-500 mm", majors[^1].Label);
        Assert.True(majors.Select(x => x.ScreenPosition).SequenceEqual(majors.Select(x => x.ScreenPosition).Order()));
    }

    [StaFact]
    public void A_reversed_ruler_in_content_units_counts_the_other_way_too()
    {
        var ruler = new ZoomRuler { ZoomBox = new ZoomBox(), Origin = 500, IsReversed = true };

        // Zoom 1 keeps a tick every 50 content units and a label every 250, as before.
        var labels = Labels(ruler, zoom: 1, extent: 1000);

        Assert.Equal(["500", "250", "0", "-250", "-500"], labels, StringComparer.Ordinal);
    }

    [StaFact]
    public void The_label_formatter_gets_millimetres_or_content_units()
    {
        var ruler = CreateRuler(contentUnitsPerMillimeter: 0.5);
        var values = new List<double>();
        ruler.LabelFormatter = x =>
        {
            values.Add(x);
            return "x";
        };

        Labels(ruler, zoom: 1, extent: 300);
        Assert.Equal([0, 200, 400, 600], values);

        values.Clear();
        ruler.ContentUnitsPerMillimeter = 0;
        Labels(ruler, zoom: 1, extent: 600);
        Assert.Equal([0, 250, 500], values);
    }

    [StaTheory]
    [InlineData(0, 400, 1)]
    [InlineData(123.4, 800, 0.37)]
    [InlineData(-50, 300, 6.5)]
    [InlineData(0, 100_000, 1000)]
    public void Without_a_unit_the_ticks_and_labels_are_as_before(
        double offset,
        double extent,
        double zoom)
    {
        var ruler = new ZoomRuler { ZoomBox = new ZoomBox() };

        var ticks = ruler.GetTicks(zoom, offset, extent);
        var expected = TicksAsBefore(offset, extent, zoom).ToList();

        Assert.Equal(expected.Count, ticks.Count);

        for (var i = 0; i < ticks.Count; i++)
        {
            Assert.Equal(expected[i].ScreenPosition, ticks[i].ScreenPosition);
            Assert.Equal(expected[i].IsMajor, ticks[i].IsMajor);
            Assert.Equal(expected[i].Label, ticks[i].Label);
        }
    }

    [StaFact]
    public void The_pointer_marker_follows_the_pointer_along_the_ruler()
    {
        var ruler = CreateArrangedRuler(ZoomRulerOrientation.Horizontal);
        ruler.ShowPointerMarker = true;

        ruler.UpdatePointerPosition(new Point(120, 7));

        Assert.Equal(120, ruler.PointerMarkerPosition);
        var marker = (DrawingVisual)VisualTreeHelper.GetChild(ruler, 0);
        Assert.False(marker.ContentBounds.IsEmpty);
        Assert.Equal(120, marker.Transform.Value.OffsetX);

        ruler.UpdatePointerPosition(new Point(250, 7));
        Assert.Equal(250, marker.Transform.Value.OffsetX);

        ruler.UpdatePointerPosition(positionInZoomBox: null);
        Assert.Null(ruler.PointerMarkerPosition);
        Assert.True(marker.ContentBounds.IsEmpty);
    }

    [StaFact]
    public void A_vertical_ruler_marks_the_pointer_height()
    {
        var ruler = CreateArrangedRuler(ZoomRulerOrientation.Vertical);
        ruler.ShowPointerMarker = true;

        ruler.UpdatePointerPosition(new Point(120, 70));

        Assert.Equal(70, ruler.PointerMarkerPosition);
        Assert.Equal(70, ((DrawingVisual)VisualTreeHelper.GetChild(ruler, 0)).Transform.Value.OffsetY);
    }

    [StaFact]
    public void The_pointer_marker_is_hidden_unless_asked_for_and_when_the_pointer_leaves()
    {
        var ruler = CreateArrangedRuler(ZoomRulerOrientation.Horizontal);

        ruler.UpdatePointerPosition(new Point(120, 7));
        Assert.Null(ruler.PointerMarkerPosition);

        ruler.ShowPointerMarker = true;
        Assert.Equal(120, ruler.PointerMarkerPosition);

        ruler.ZoomBox!.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, 0) { RoutedEvent = Mouse.MouseLeaveEvent });
        Assert.Null(ruler.PointerMarkerPosition);
    }

    [StaFact]
    public void The_pointer_line_runs_over_the_zoom_box_while_shown()
    {
        var zoomBox = new ZoomBox();
        var ruler = new ZoomRuler { ZoomBox = zoomBox, Height = 20, ShowPointerLine = true };
        var panel = new DockPanel();
        DockPanel.SetDock(ruler, Dock.Top);
        panel.Children.Add(ruler);
        panel.Children.Add(zoomBox);
        ShowWindow(panel);

        var line = ruler.PointerLine;
        Assert.NotNull(line);
        Assert.Contains(line, AdornerLayer.GetAdornerLayer(zoomBox)!.GetAdorners(zoomBox) ?? []);
        Assert.False(line.IsHitTestVisible);

        ruler.UpdatePointerPosition(new Point(50, 60));
        Assert.Equal(50, line.Position);

        ruler.UpdatePointerPosition(positionInZoomBox: null);
        Assert.Null(line.Position);

        ruler.ShowPointerLine = false;
        Assert.Null(ruler.PointerLine);
        Assert.DoesNotContain(line, AdornerLayer.GetAdornerLayer(zoomBox)!.GetAdorners(zoomBox) ?? []);
    }

    [StaFact]
    public void The_pointer_line_is_removed_when_the_ruler_is_unloaded()
    {
        var zoomBox = new ZoomBox();
        var ruler = new ZoomRuler { ZoomBox = zoomBox, Height = 20, ShowPointerLine = true };
        var panel = new DockPanel();
        DockPanel.SetDock(ruler, Dock.Top);
        panel.Children.Add(ruler);
        panel.Children.Add(zoomBox);
        ShowWindow(panel);
        var line = ruler.PointerLine;
        Assert.NotNull(line);

        panel.Children.Remove(ruler);
        Pump();

        Assert.Null(ruler.PointerLine);
        Assert.DoesNotContain(line, AdornerLayer.GetAdornerLayer(zoomBox)!.GetAdorners(zoomBox) ?? []);
    }

    /// <summary>
    /// The ruler's tick loop and labels as they were before it could count in units of length, kept here unchanged.
    /// </summary>
    private static IEnumerable<(double ScreenPosition, bool IsMajor, string? Label)> TicksAsBefore(
        double offset,
        double extent,
        double zoom)
    {
        var spacing = 10.0;
        while (spacing * zoom > 150)
        {
            spacing /= 5;
        }

        while (spacing * zoom < 15)
        {
            spacing *= 5;
        }

        var index = (long)System.Math.Floor(offset / spacing);
        var position = index * spacing;
        var screenPosition = (position - offset) * zoom;

        while (screenPosition <= extent)
        {
            if (screenPosition >= 0)
            {
                var isMajor = index % 5 == 0;
                var label = !isMajor
                    ? null
                    : System.Math.Abs(position) < 0.01
                        ? "0"
                        : position.ToString("F0", CultureInfo.InvariantCulture);

                yield return (screenPosition, isMajor, label);
            }

            index++;
            position = index * spacing;
            screenPosition = (position - offset) * zoom;
        }
    }

    private static ZoomRuler CreateRuler(double contentUnitsPerMillimeter)
        => new()
        {
            ZoomBox = new ZoomBox(),
            ContentUnitsPerMillimeter = contentUnitsPerMillimeter,
        };

    private static ZoomRuler CreateArrangedRuler(
        ZoomRulerOrientation orientation)
    {
        var ruler = new ZoomRuler { ZoomBox = new ZoomBox(), Orientation = orientation };
        var size = orientation == ZoomRulerOrientation.Horizontal ? new Size(400, 20) : new Size(20, 400);
        ruler.Measure(size);
        ruler.Arrange(new Rect(size));
        return ruler;
    }

    private static List<string?> Labels(
        ZoomRuler ruler,
        double zoom,
        double extent = 1000)
        => ruler
            .GetTicks(zoom, offset: 0, extent)
            .Where(x => x.Label is not null)
            .Select(x => x.Label)
            .ToList();

    private static List<string> DrawnTexts(Visual visual)
    {
        var texts = new List<string>();
        Collect(VisualTreeHelper.GetDrawing(visual));
        return texts;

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
                case GlyphRunDrawing { GlyphRun.Characters: { } characters }:
                    texts.Add(new string([.. characters]));
                    break;
            }
        }
    }

    private static void Pump()
    {
        var frame = new DispatcherFrame();
        _ = Dispatcher.CurrentDispatcher.BeginInvoke(
            DispatcherPriority.Background,
            () => frame.Continue = false);
        Dispatcher.PushFrame(frame);
    }

    private void ShowWindow(object content)
    {
        var window = new Window
        {
            Content = content,
            Width = 400,
            Height = 300,
            ShowActivated = false,
            ShowInTaskbar = false,
            WindowStartupLocation = WindowStartupLocation.Manual,
            Left = 0,
            Top = 0,
        };

        windows.Add(window);
        window.Show();
        Pump();
    }
}