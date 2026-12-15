namespace Atc.Wpf.Controls.Tests.DataDisplay.TimeLanes;

/// <summary>
/// <see cref="TimeRuler"/> labels its viewport's window without overlapping labels, lets a day's label win over the
/// hours next to it, follows the viewport weakly, draws ticks in the theme's brush, keeps its labels readable right to
/// left, and tells screen readers the visible window.
/// </summary>
public sealed class TimeRulerTests : WpfTestBase
{
    private static readonly DateTimeOffset Day = new(2026, 6, 1, 0, 0, 0, TimeSpan.Zero);

    [StaFact]
    public void The_ruler_is_as_tall_as_its_labels_need_and_takes_the_width_it_gets()
    {
        var ruler = new TimeRuler { FontSize = 12 };

        ruler.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));

        Assert.Equal(System.Math.Ceiling(12 * 1.6) + 4, ruler.DesiredSize.Height);
        Assert.Equal(0, ruler.DesiredSize.Width);
    }

    [StaFact]
    public void Labels_never_overlap_and_stay_inside_the_ruler()
    {
        var ruler = NewRuler(Day, Day.AddDays(1), width: 300);
        ruler.MinimumLabelSpacing = 10;
        var window = Host(ruler);

        try
        {
            var labels = ruler.Labels;

            // Hourly ticks 12.5 pixels apart: too close for every label.
            Assert.True(labels.Count >= 3, $"{labels.Count} labels");
            Assert.True(labels.Count < ruler.Ticks.Count(t => t.Label.Length > 0));

            for (var i = 1; i < labels.Count; i++)
            {
                Assert.True(
                    labels[i - 1].Left + labels[i - 1].Width + 6 <= labels[i].Left + 1e-9,
                    $"{labels[i - 1].Tick.Label} and {labels[i].Tick.Label} overlap");
            }

            Assert.All(labels, label =>
            {
                Assert.True(label.Left >= 0);
                Assert.True(label.Left + label.Width <= 300 + 1e-9);
            });
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_days_label_wins_over_the_hours_next_to_it_wherever_the_window_starts()
    {
        foreach (var hoursBefore in new[] { 6, 7, 8, 9 })
        {
            var ruler = NewRuler(Day.AddHours(-hoursBefore), Day.AddHours(12 - hoursBefore), width: 300);
            ruler.MinimumLabelSpacing = 10;
            var window = Host(ruler);

            try
            {
                Assert.Contains(ruler.Labels, label => label.Tick.IsMajor && label.Tick.At == Day);
                Assert.True(ruler.Labels.Count < ruler.Ticks.Count, $"No label was left out for {hoursBefore} h before midnight.");
            }
            finally
            {
                window.Close();
            }
        }
    }

    [StaFact]
    public void A_label_at_the_edge_is_moved_inside()
    {
        // 12:00 right at the left edge: its label cannot be centred on it.
        var ruler = NewRuler(Day.AddHours(12), Day.AddHours(13), width: 600);
        ruler.MinimumLabelSpacing = 500;
        var window = Host(ruler);

        try
        {
            var label = Assert.Single(ruler.Labels, l => l.Tick.At == Day.AddHours(12));
            Assert.Equal(0, label.Left);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Elapsed_labels_count_from_the_origin_or_else_from_the_minimum()
    {
        var ruler = NewRuler(Day, Day.AddHours(3), width: 600);
        ruler.LabelMode = TimeRulerLabelMode.Elapsed;
        var window = Host(ruler);

        try
        {
            Assert.Equal("0:00:00", ruler.Ticks.First(t => t.At == Day).Label);

            ruler.Origin = Day.AddHours(-1);
            ThemedHost.Pump();

            Assert.Equal("1:00:00", ruler.Ticks.First(t => t.At == Day).Label);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_change_to_the_viewport_redraws_and_a_replaced_viewport_is_no_longer_followed()
    {
        var first = Viewport(Day, Day.AddDays(1));
        var ruler = new TimeRuler { Viewport = first, Width = 300, HorizontalAlignment = HorizontalAlignment.Left };
        var window = Host(ruler);

        try
        {
            var renders = ruler.RenderCount;

            first.ZoomAbout(Day.AddHours(12), 0.5);
            ThemedHost.Pump();

            Assert.True(ruler.RenderCount > renders);
            Assert.All(ruler.Ticks, t => Assert.InRange(t.At, Day.AddHours(6), Day.AddHours(18)));

            var second = Viewport(Day, Day.AddDays(2));
            second.ZoomAbout(Day.AddHours(12), 0.5);
            ruler.Viewport = second;
            ThemedHost.Pump();
            renders = ruler.RenderCount;

            first.Pan(TimeSpan.FromHours(1));
            ThemedHost.Pump();
            Assert.Equal(renders, ruler.RenderCount);

            second.Pan(TimeSpan.FromHours(1));
            ThemedHost.Pump();
            Assert.True(ruler.RenderCount > renders);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_change_from_another_thread_redraws_on_the_rulers_thread()
    {
        var viewport = Viewport(Day, Day.AddDays(1));
        var ruler = new TimeRuler { Viewport = viewport, Width = 300, HorizontalAlignment = HorizontalAlignment.Left };
        var window = Host(ruler);

        try
        {
            var renders = ruler.RenderCount;

            Task.Run(() => viewport.ZoomAbout(Day.AddHours(12), 0.5)).Wait(TestContext.Current.CancellationToken);
            ThemedHost.Pump();

            Assert.True(ruler.RenderCount > renders);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Without_a_viewport_nothing_is_drawn()
    {
        var ruler = new TimeRuler { Width = 300, HorizontalAlignment = HorizontalAlignment.Left };
        var window = Host(ruler);

        try
        {
            Assert.Empty(ruler.Ticks);
            Assert.Empty(ruler.Labels);
            Assert.Equal(string.Empty, ruler.GetVisibleWindowText());
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_larger_font_lays_the_labels_out_again()
    {
        var ruler = NewRuler(Day, Day.AddDays(1), width: 600);
        ruler.FontSize = 10;
        var window = Host(ruler);

        try
        {
            var small = ruler.Labels[0].Width;

            ruler.FontSize = 20;
            ThemedHost.Pump();

            Assert.True(ruler.Labels[0].Width > small * 1.5, $"{small} then {ruler.Labels[0].Width}");
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_ticks_and_labels_are_drawn_with_the_theme_brushes_and_the_ticks_can_be_hidden()
    {
        var ruler = OneTickRuler();
        var frame = Frame(ruler);
        var window = Host(frame);

        try
        {
            var gray = ((SolidColorBrush)window.FindResource("AtcApps.Brushes.Gray6")).Color;
            Assert.Same(window.FindResource("AtcApps.Brushes.Gray6"), ruler.TickBrush);
            Assert.Same(window.FindResource("AtcApps.Brushes.Text"), ruler.Foreground);

            // The 12:00 tick at x 100, one device pixel wide: drawn at the window's DPI, it covers one whole pixel.
            var (pixels, scale) = RenderAtDeviceDpi(frame);
            var bottom = (int)System.Math.Round(ruler.ActualHeight * scale) - 1;
            var tick = (int)System.Math.Round(100 * scale);
            AssertColor(Premultiplied(gray), PixelAt(pixels, tick, bottom));
            Assert.Equal(0, PixelAt(pixels, tick + (int)System.Math.Round(2 * scale), bottom).A);

            ruler.ShowTicks = false;
            ThemedHost.Pump();

            Assert.Equal(0, PixelAt(RenderAtDeviceDpi(frame).Image, tick, bottom).A);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_minor_tick_is_half_as_long_as_a_major_tick()
    {
        // Two days: the midnights are major ticks, the hours between them minor.
        var ruler = NewRuler(Day, Day.AddDays(2), width: 600);
        var frame = Frame(ruler);
        var window = Host(frame);

        try
        {
            // Without labels, a column's ink from the bottom up is its tick.
            ruler.Foreground = Brushes.Transparent;
            ThemedHost.Pump();

            var major = ruler.Ticks.First(t => t.IsMajor && t.X > 5);
            var minor = ruler.Ticks.First(t => !t.IsMajor && t.X > 5);
            var pixels = Render(frame);
            var bottom = (int)ruler.ActualHeight - 1;

            var majorLength = TickLength(pixels, major.X, bottom);
            var minorLength = TickLength(pixels, minor.X, bottom);

            Assert.True(majorLength > 4, $"The major tick is {majorLength} pixels long.");
            Assert.InRange(minorLength, (majorLength / 2) - 1, (majorLength / 2) + 1);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Without_a_theme_the_ticks_are_still_drawn()
    {
        var ruler = OneTickRuler();
        var frame = Frame(ruler);
        var window = new Window
        {
            Content = frame,
            Width = 700,
            Height = 100,
            Left = -10000,
            Top = -10000,
            ShowInTaskbar = false,
            ShowActivated = false,
            WindowStyle = WindowStyle.None,
        };
        window.Show();
        ThemedHost.Pump();

        try
        {
            Assert.Null(ruler.TickBrush);
            Assert.NotEqual(0, PixelAt(Render(frame), 100, (int)ruler.ActualHeight - 1).A);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Right_to_left_runs_time_from_the_right_and_the_labels_still_read_left_to_right()
    {
        var leftToRight = OneTickRuler();
        var rightToLeft = OneTickRuler();
        rightToLeft.FlowDirection = FlowDirection.RightToLeft;

        // Both frames in one cell: a frame drawn alone keeps its offset in the panel.
        var panel = new Grid();
        var ltrFrame = Frame(leftToRight);
        var rtlFrame = Frame(rightToLeft);
        panel.Children.Add(ltrFrame);
        panel.Children.Add(rtlFrame);
        var window = Host(panel);

        try
        {
            var textRows = (int)(leftToRight.FontSize * 1.2);
            var ltr = Ink(Render(ltrFrame), textRows);
            var rtl = Ink(Render(rtlFrame), textRows);

            // The 12:00 label sits around x 100 left to right, around x 500 right to left.
            Assert.InRange(Centre(ltr), 60, 140);
            Assert.InRange(Centre(rtl), 460, 540);

            // Its ink reads the same way, not mirrored.
            var ltrInk = Trim(ltr);
            var rtlInk = Trim(rtl);
            Assert.True(
                Difference(ltrInk, rtlInk) < Difference(ltrInk, [.. rtlInk.AsEnumerable().Reverse()]),
                "The right-to-left label is mirrored.");
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Screen_readers_get_the_ruler_as_text_named_after_the_visible_window()
    {
        var ruler = NewRuler(Day.AddHours(6), Day.AddHours(18), width: 300);
        var peer = UIElementAutomationPeer.CreatePeerForElement(ruler);

        Assert.Equal(AutomationControlType.Text, peer.GetAutomationControlType());
        Assert.Equal(nameof(TimeRuler), peer.GetClassName());
        Assert.Equal(ruler.GetVisibleWindowText(), peer.GetName());
        Assert.Contains(" – ", peer.GetName(), StringComparison.Ordinal);

        AutomationProperties.SetName(ruler, "Time axis");
        Assert.Equal("Time axis", peer.GetName());
    }

    [StaFact]
    public void The_ruler_is_collected_while_its_viewport_lives_on()
    {
        var viewport = Viewport(Day, Day.AddDays(1));

        var reference = ShowAndClose(viewport);

        Assert.True(ControlLeakProbe.IsCollected(reference));
        GC.KeepAlive(viewport);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference ShowAndClose(TimeViewport viewport)
    {
        var ruler = new TimeRuler { Viewport = viewport };
        var window = Host(ruler);
        window.Close();
        ThemedHost.Pump();
        return new WeakReference(ruler);
    }

    private static TimeViewport Viewport(
        DateTimeOffset start,
        DateTimeOffset end)
        => new(start, end) { TimeZone = TimeZoneInfo.Utc };

    private static TimeRuler NewRuler(
        DateTimeOffset start,
        DateTimeOffset end,
        double width)
        => new()
        {
            Viewport = Viewport(start, end),
            Width = width,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
        };

    /// <summary>
    /// 11:50 to 12:50 over 600 pixels with labels at least 500 apart: one tick, 12:00 at x 100.
    /// </summary>
    private static TimeRuler OneTickRuler()
    {
        var ruler = NewRuler(Day.AddHours(11).AddMinutes(50), Day.AddHours(12).AddMinutes(50), width: 600);
        ruler.MinimumLabelSpacing = 500;
        ruler.FontSize = 14;
        return ruler;
    }

    private static Window Host(FrameworkElement content)
        => ThemedHost.Show(content, "DataDisplay/TimeLanes/TimeRuler.xaml", (typeof(TimeRuler), "AtcApps.Styles.TimeRuler"));

    /// <summary>
    /// A frame at the window's top left, so the ruler's own transform (right to left) is drawn with it.
    /// </summary>
    private static Border Frame(TimeRuler ruler)
        => new()
        {
            Child = ruler,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
        };

    /// <summary>
    /// The frame drawn at 96 DPI, as premultiplied BGRA rows.
    /// </summary>
    private static (byte[] Pixels, int Width) Render(FrameworkElement frame)
    {
        var width = (int)frame.ActualWidth;
        var height = (int)frame.ActualHeight;
        var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(frame);
        var pixels = new byte[width * height * 4];
        bitmap.CopyPixels(pixels, width * 4, 0);
        return (pixels, width);
    }

    /// <summary>
    /// The frame drawn at the DPI of the screen it is on, so a line one device pixel wide fills one pixel at 125 % or 200 % too.
    /// </summary>
    private static ((byte[] Pixels, int Width) Image, double Scale) RenderAtDeviceDpi(
        FrameworkElement frame)
    {
        var dpi = VisualTreeHelper.GetDpi(frame);
        var width = (int)System.Math.Round(frame.ActualWidth * dpi.DpiScaleX);
        var height = (int)System.Math.Round(frame.ActualHeight * dpi.DpiScaleY);
        var bitmap = new RenderTargetBitmap(width, height, dpi.PixelsPerInchX, dpi.PixelsPerInchY, PixelFormats.Pbgra32);
        bitmap.Render(frame);
        var pixels = new byte[width * height * 4];
        bitmap.CopyPixels(pixels, width * 4, 0);
        return ((pixels, width), dpi.DpiScaleX);
    }

    private static Color PixelAt(
        (byte[] Pixels, int Width) image,
        int x,
        int y)
    {
        var i = ((y * image.Width) + x) * 4;
        return Color.FromArgb(image.Pixels[i + 3], image.Pixels[i + 2], image.Pixels[i + 1], image.Pixels[i]);
    }

    /// <summary>
    /// How many rows, from the bottom up, have ink at a tick's x (or a column next to it).
    /// </summary>
    private static int TickLength(
        (byte[] Pixels, int Width) image,
        double x,
        int bottom)
    {
        var column = (int)System.Math.Floor(x);
        var length = 0;

        for (var y = bottom; y >= 0; y--)
        {
            var inked = false;

            for (var c = System.Math.Max(0, column - 1); c <= System.Math.Min(image.Width - 1, column + 1); c++)
            {
                inked |= PixelAt(image, c, y).A > 0;
            }

            if (!inked)
            {
                break;
            }

            length++;
        }

        return length;
    }

    /// <summary>
    /// The ink of each column in the top rows: the sum of the alpha.
    /// </summary>
    private static int[] Ink(
        (byte[] Pixels, int Width) image,
        int rows)
    {
        var ink = new int[image.Width];

        for (var x = 0; x < image.Width; x++)
        {
            for (var y = 0; y < rows; y++)
            {
                ink[x] += PixelAt(image, x, y).A;
            }
        }

        return ink;
    }

    private static double Centre(int[] ink)
    {
        var total = ink.Sum(x => (double)x);
        Assert.True(total > 0, "No label was drawn.");
        return ink.Select((value, x) => (double)value * x).Sum() / total;
    }

    private static int[] Trim(int[] ink)
    {
        var first = Array.FindIndex(ink, x => x > 0);
        var last = Array.FindLastIndex(ink, x => x > 0);
        return ink[first..(last + 1)];
    }

    private static long Difference(
        int[] a,
        int[] b)
    {
        var length = System.Math.Max(a.Length, b.Length);
        long sum = 0;

        for (var i = 0; i < length; i++)
        {
            sum += System.Math.Abs((i < a.Length ? a[i] : 0) - (i < b.Length ? b[i] : 0));
        }

        return sum;
    }

    /// <summary>
    /// A colour over nothing, as Pbgra32 stores it: premultiplied by its alpha.
    /// </summary>
    private static Color Premultiplied(Color color)
    {
        var a = color.A / 255d;
        return Color.FromArgb(
            color.A,
            (byte)System.Math.Round(color.R * a),
            (byte)System.Math.Round(color.G * a),
            (byte)System.Math.Round(color.B * a));
    }

    private static void AssertColor(
        Color expected,
        Color actual)
        => Assert.True(
            System.Math.Abs(expected.A - actual.A) <= 2 &&
            System.Math.Abs(expected.R - actual.R) <= 2 &&
            System.Math.Abs(expected.G - actual.G) <= 2 &&
            System.Math.Abs(expected.B - actual.B) <= 2,
            $"expected {expected}, got {actual}");
}