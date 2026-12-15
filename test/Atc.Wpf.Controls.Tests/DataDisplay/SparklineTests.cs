namespace Atc.Wpf.Controls.Tests.DataDisplay;

/// <summary>
/// <see cref="Sparkline"/> draws one bar per value, scaled linearly or by the square root, with gaps, a highlight
/// and pixel-snapped edges, follows its values and the theme, and tells screen readers what it shows.
/// </summary>
public sealed class SparklineTests
{
    [Fact]
    public void Linear_heights_follow_the_values_up_to_the_largest()
    {
        var bars = Layout([0, 25, 50, 100], width: 40, height: 20);

        // 0 is the minimum: no bar.
        Assert.Equal([10d, 20, 30], bars.Select(b => b.Bounds.X));
        Assert.Equal([5d, 10, 20], bars.Select(b => b.Bounds.Height));
        Assert.All(bars, b => Assert.Equal(20, b.Bounds.Bottom));
        Assert.All(bars, b => Assert.Equal(10, b.Bounds.Width));
    }

    [Fact]
    public void Square_root_heights_lift_the_small_values()
    {
        var bars = Layout([25, 100], width: 20, height: 20, scale: ValueScale.SquareRoot);

        Assert.Equal([10d, 20], bars.Select(b => b.Bounds.Height));
    }

    [Fact]
    public void A_maximum_sets_the_full_height_and_a_larger_value_stays_full()
    {
        var bars = Layout([50, 200], width: 20, height: 20, maximum: 100);

        Assert.Equal([10d, 20], bars.Select(b => b.Bounds.Height));
    }

    [Fact]
    public void A_minimum_lowers_the_bottom_of_the_scale()
    {
        var bars = Layout([10, 20, 30], width: 30, height: 20, minimum: 10);

        Assert.Equal([10d, 20], bars.Select(b => b.Bounds.Height));
    }

    [Fact]
    public void Null_and_NaN_are_gaps_not_zero_bars()
    {
        var numbers = SparklineLayout.ReadNumbers(new object?[] { 10, null, double.NaN, 10 });
        var bars = Layout(numbers, width: 40, height: 20);

        Assert.Equal([0d, 30], bars.Select(b => b.Bounds.X));
    }

    [Fact]
    public void Every_number_type_is_read_and_anything_else_is_a_gap()
    {
        var numbers = SparklineLayout.ReadNumbers(new object?[] { 1, 2L, 3.5, 4f, 5m, (short)6, (byte)7, 8u, "9", null });

        Assert.Equal(new[] { 1, 2, 3.5, 4, 5, 6, 7, 8, double.NaN, double.NaN }, numbers);
    }

    [Fact]
    public void A_value_at_or_above_the_threshold_is_highlighted()
    {
        var bars = Layout([19, 20, 21], width: 30, height: 20, threshold: 20);

        Assert.Equal([false, true, true], bars.Select(b => b.IsHighlighted));
    }

    [Fact]
    public void A_value_just_above_the_minimum_still_shows_and_one_at_the_minimum_does_not()
    {
        var bars = Layout([0, 0.01, 100], width: 30, height: 20, minimumBarHeight: 2);

        Assert.Equal([10d, 20], bars.Select(b => b.Bounds.X));
        Assert.Equal(2, bars[0].Bounds.Height);
    }

    [Fact]
    public void The_spacing_is_taken_from_each_bar_but_a_bar_stays_at_least_a_pixel_wide()
    {
        var spaced = Layout([1, 1], width: 20, height: 10, spacing: 2);
        Assert.All(spaced, b => Assert.Equal(8, b.Bounds.Width));

        var narrow = Layout([1, 1, 1, 1], width: 4, height: 10, spacing: 3);
        Assert.All(narrow, b => Assert.Equal(1, b.Bounds.Width));
    }

    [Theory]
    [InlineData(1.25)]
    [InlineData(1.5)]
    [InlineData(1.75)]
    public void The_edges_are_on_device_pixels(double pixelsPerDip)
    {
        var bars = SparklineLayout.Compute([3, 7, 1, 9, 4, 6, 2], 30, 17, pixelsPerDip, 0, null, ValueScale.Linear, 5, 1, 1);

        Assert.Equal(7, bars.Count);
        Assert.All(bars, b =>
        {
            Assert.True(IsWholePixel(b.Bounds.Left * pixelsPerDip), $"left {b.Bounds.Left}");
            Assert.True(IsWholePixel(b.Bounds.Right * pixelsPerDip), $"right {b.Bounds.Right}");
            Assert.True(IsWholePixel(b.Bounds.Top * pixelsPerDip), $"top {b.Bounds.Top}");
            Assert.True(b.Bounds.Width * pixelsPerDip >= 0.999, "narrower than a pixel");
        });
    }

    [Fact]
    public void More_values_than_pixels_give_one_bar_per_pixel_with_the_largest_value()
    {
        var numbers = Enumerable.Range(0, 200).Select(i => (double)(i % 4 == 3 ? 100 : 1)).ToArray();

        var bars = Layout(numbers, width: 50, height: 10, maximum: 100, spacing: 0);

        Assert.Equal(50, bars.Count);
        Assert.All(bars, b => Assert.Equal(10, b.Bounds.Height));
    }

    [Fact]
    public void No_numbers_all_gaps_or_no_room_give_no_bars()
    {
        Assert.Empty(Layout([], width: 40, height: 20));
        Assert.Empty(Layout([double.NaN, double.NaN], width: 40, height: 20));
        Assert.Empty(Layout([0, 0], width: 40, height: 20));
        Assert.Empty(Layout([5], width: 0, height: 20));
        Assert.Empty(Layout([5], width: 40, height: 0));
    }

    [StaFact]
    public void The_bars_are_drawn_with_the_theme_brushes()
    {
        var sparkline = NewSparkline([5, 25]);
        sparkline.HighlightThreshold = 20;
        var frame = Frame(sparkline);
        var window = Host(frame);

        try
        {
            var gray = ((SolidColorBrush)window.FindResource("AtcApps.Brushes.Gray2")).Color;
            var accent = ((SolidColorBrush)window.FindResource("AtcApps.Brushes.Accent")).Color;

            Assert.Equal(gray, ((SolidColorBrush)sparkline.Brush!).Color);
            Assert.Equal(accent, ((SolidColorBrush)sparkline.HighlightBrush!).Color);

            var pixels = Render(frame);
            AssertColor(Premultiplied(gray), PixelAt(pixels, 25, 19));
            AssertColor(Premultiplied(accent), PixelAt(pixels, 75, 2));

            // Above the low bar: nothing.
            Assert.Equal(0, PixelAt(pixels, 25, 5).A);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_brushes_follow_a_theme_change()
    {
        var sparkline = NewSparkline([5, 25]);
        var window = Host(sparkline);

        try
        {
            window.Resources.MergedDictionaries[1] = new ResourceDictionary
            {
                Source = new Uri("pack://application:,,,/Atc.Wpf.Theming;component/Styles/Themes/Dark.Blue.xaml", UriKind.Absolute),
            };
            ThemedHost.Pump();

            Assert.Same(window.FindResource("AtcApps.Brushes.Gray2"), sparkline.Brush);
            Assert.Same(window.FindResource("AtcApps.Brushes.Accent"), sparkline.HighlightBrush);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Without_a_theme_the_bars_are_still_drawn()
    {
        var sparkline = NewSparkline([5, 25]);
        var frame = Frame(sparkline);
        var window = new Window
        {
            Content = frame,
            Width = 200,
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
            Assert.Null(sparkline.Brush);
            var pixels = Render(frame);
            Assert.NotEqual(0, PixelAt(pixels, 75, 19).A);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Right_to_left_mirrors_the_bars()
    {
        var sparkline = NewSparkline([10, 0]);
        sparkline.FlowDirection = FlowDirection.RightToLeft;
        var frame = Frame(sparkline);
        var window = Host(frame);

        try
        {
            var pixels = Render(frame);
            Assert.Equal(0, PixelAt(pixels, 25, 10).A);
            Assert.NotEqual(0, PixelAt(pixels, 75, 10).A);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_change_to_the_values_redraws_and_moving_the_sparkline_does_not_work_out_the_bars_again()
    {
        var values = new ObservableCollection<int> { 5, 10 };
        var sparkline = new Sparkline { Values = values, Width = 100, Height = 20 };
        var panel = new StackPanel();
        panel.Children.Add(sparkline);
        var window = Host(panel);

        try
        {
            Assert.Equal(2, sparkline.Bars.Count);
            var layouts = sparkline.LayoutCount;

            sparkline.Margin = new Thickness(10, 5, 0, 0);
            ThemedHost.Pump();
            Assert.Equal(layouts, sparkline.LayoutCount);

            // A new brush draws the same bars again.
            sparkline.Brush = Brushes.Red;
            ThemedHost.Pump();
            Assert.Equal(layouts, sparkline.LayoutCount);

            values.Add(20);
            ThemedHost.Pump();
            Assert.Equal(3, sparkline.Bars.Count);
            Assert.Equal(layouts + 1, sparkline.LayoutCount);

            sparkline.Values = new List<double> { 1 };
            ThemedHost.Pump();
            Assert.Single(sparkline.Bars);

            // The old list is no longer followed.
            layouts = sparkline.LayoutCount;
            values.Add(30);
            ThemedHost.Pump();
            Assert.Single(sparkline.Bars);
            Assert.Equal(layouts, sparkline.LayoutCount);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Screen_readers_get_an_image_with_a_summary()
    {
        var sparkline = NewSparkline([5, 20, 87.5]);
        sparkline.HighlightThreshold = 20;
        var window = Host(sparkline);

        try
        {
            var culture = Atc.Wpf.Translation.CultureManager.FormatCulture;
            var summary = string.Format(
                culture,
                Atc.Wpf.Controls.Resources.Miscellaneous.SparklineSummaryHighlighted4,
                3,
                87.5.ToString("G", culture),
                2,
                20d.ToString("G", culture));
            var peer = UIElementAutomationPeer.CreatePeerForElement(sparkline);

            Assert.Equal(AutomationControlType.Image, peer.GetAutomationControlType());
            Assert.Equal(nameof(Sparkline), peer.GetClassName());
            Assert.Equal(summary, peer.GetName());
            Assert.Equal(summary, peer.GetHelpText());

            AutomationProperties.SetName(sparkline, "Porch activity");
            Assert.Equal("Porch activity", peer.GetName());

            sparkline.HighlightThreshold = null;
            Assert.Equal(
                string.Format(culture, Atc.Wpf.Controls.Resources.Miscellaneous.SparklineSummary2, 3, 87.5.ToString("G", culture)),
                sparkline.GetSummary());

            sparkline.Values = new object?[] { null };
            Assert.Equal(Atc.Wpf.Controls.Resources.Miscellaneous.SparklineNoValues, sparkline.GetSummary());
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Without_a_size_of_its_own_it_is_16_high_and_4_per_value_wide()
    {
        var sparkline = new Sparkline { Values = new[] { 1, 2, 3, 4, 5, 6 } };
        var canvas = new Canvas();
        canvas.Children.Add(sparkline);
        var window = Host(canvas);

        try
        {
            Assert.Equal(new Size(24, 16), sparkline.DesiredSize);

            sparkline.Values = new[] { 1, 2 };
            ThemedHost.Pump();
            Assert.Equal(new Size(8, 16), sparkline.DesiredSize);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_sparkline_is_collected_while_its_values_live_on()
    {
        var values = new ObservableCollection<int> { 1, 2, 3 };

        var reference = ShowAndClose(values);

        Assert.True(ControlLeakProbe.IsCollected(reference));
        GC.KeepAlive(values);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference ShowAndClose(ObservableCollection<int> values)
    {
        var sparkline = new Sparkline { Values = values };
        var window = Host(sparkline);
        window.Close();
        ThemedHost.Pump();
        return new WeakReference(sparkline);
    }

    private static List<SparklineBar> Layout(
        double[] numbers,
        double width,
        double height,
        double minimum = 0,
        double? maximum = null,
        ValueScale scale = ValueScale.Linear,
        double? threshold = null,
        double spacing = 0,
        double minimumBarHeight = 1)
        => SparklineLayout.Compute(numbers, width, height, 1, minimum, maximum, scale, threshold, spacing, minimumBarHeight);

    private static bool IsWholePixel(double value)
        => System.Math.Abs(value - System.Math.Round(value)) < 0.0001;

    private static Sparkline NewSparkline(double[] values)
        => new()
        {
            Values = values,
            Width = 100,
            Height = 20,
            BarSpacing = 0,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
        };

    private static Window Host(FrameworkElement content)
        => ThemedHost.Show(content, "DataDisplay/Sparkline.xaml", (typeof(Sparkline), "AtcApps.Styles.Sparkline"));

    /// <summary>
    /// A frame at the window's top left, so the sparkline's own transform (right to left) is drawn with it.
    /// </summary>
    private static Border Frame(Sparkline sparkline)
        => new()
        {
            Child = sparkline,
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

    private static Color PixelAt(
        (byte[] Pixels, int Width) image,
        int x,
        int y)
    {
        var i = ((y * image.Width) + x) * 4;
        return Color.FromArgb(image.Pixels[i + 3], image.Pixels[i + 2], image.Pixels[i + 1], image.Pixels[i]);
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