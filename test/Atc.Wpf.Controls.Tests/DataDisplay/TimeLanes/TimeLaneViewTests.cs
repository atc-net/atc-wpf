namespace Atc.Wpf.Controls.Tests.DataDisplay.TimeLanes;

/// <summary>
/// <see cref="TimeLaneView"/> makes a lane per item, gives every lane its viewport, playhead, header column, size and
/// brushes unless the lane has its own, lines the ruler and its one playhead up with the lanes' time column, scrolls
/// with the plain wheel, answers keys, shows its zoom buttons, ruler and lanes to screen readers, and virtualizes.
/// </summary>
public sealed class TimeLaneViewTests : WpfTestBase
{
    private static readonly DateTimeOffset Day = new(2026, 6, 1, 0, 0, 0, TimeSpan.Zero);

    private static readonly string[] Dictionaries =
    [
        "pack://application:,,,/Atc.Wpf.Theming;component/Styles/Default.xaml",
        "pack://application:,,,/Atc.Wpf.Theming;component/Styles/Themes/Light.Blue.xaml",
        "pack://application:,,,/Atc.Wpf.Controls;component/Styles/Controls.xaml",
    ];

    [StaFact]
    public void Each_item_gets_a_lane_with_the_item_or_its_member_as_header_and_the_container_style_data()
    {
        var cameras = new[] { new Camera("Front door", [Range(6, 9)]), new Camera("Garage", []) };
        var view = NewView();
        var window = Show(view);

        try
        {
            view.ItemContainerStyle = LaneStyle(window, new Setter(TimeLane.RangesProperty, new Binding(nameof(Camera.Gaps))));
            view.ItemsSource = cameras;
            ThemedHost.Pump();

            var lanes = view.RealizedLanes();
            Assert.Equal(2, lanes.Count);
            Assert.Same(cameras[0], lanes[0].Header);
            Assert.Same(cameras[0].Gaps, lanes[0].Ranges);
            Assert.Same(cameras[1], lanes[1].Header);

            view.HeaderMemberPath = nameof(Camera.Name);
            ThemedHost.Pump();

            Assert.Equal("Front door", lanes[0].Header);
            Assert.Equal("Garage", lanes[1].Header);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_view_gives_every_lane_its_values_and_a_lane_or_container_style_value_wins()
    {
        var viewport = Viewport();
        var view = NewView(viewport);
        view.HeaderWidth = 120;
        view.LaneHeight = 30;
        view.LaneSpacing = 6;
        view.RangeBrush = Brushes.Red;
        var own = new TimeLane { RangeBrush = Brushes.Lime };
        var items = new ObservableCollection<object> { own, new Camera("Garage", []) };
        var window = Show(view);

        try
        {
            view.ItemContainerStyle = LaneStyle(window, new Setter(TimeLane.BandBrushProperty, Brushes.Orange));
            view.ItemsSource = items;
            ThemedHost.Pump();

            var made = view.RealizedLanes()[1];
            Assert.Same(viewport, made.Viewport);
            Assert.Equal(120, made.HeaderWidth);
            Assert.Equal(30, made.ActualHeight);
            Assert.Equal(new Thickness(0, 0, 0, 6), made.Margin);
            Assert.Same(Brushes.Red, made.RangeBrush);
            Assert.Same(Brushes.Orange, made.BandBrush);
            Assert.Same(view.ValueBrush, made.ValueBrush);
            Assert.Same(window.FindResource("AtcApps.Brushes.Gray6"), made.ValueBrush);
            Assert.False(made.Focusable);
            Assert.Null(made.NowRefreshInterval);
            Assert.False(made.DrawsOverlay);
            Assert.Equal(ModifierKeys.Control, made.WheelZoomModifiers);

            Assert.Same(viewport, own.Viewport);
            Assert.Same(Brushes.Lime, own.RangeBrush);

            view.RangeBrush = Brushes.Blue;
            view.LaneSpacing = 0;
            ThemedHost.Pump();
            Assert.Same(Brushes.Blue, made.RangeBrush);
            Assert.Equal(default, made.Margin);
            Assert.Same(Brushes.Lime, own.RangeBrush);

            // A lane given as an item leaves the view as it came.
            items.Remove(own);
            ThemedHost.Pump();
            Assert.Null(own.Viewport);
            Assert.True(own.DrawsOverlay);
            Assert.True(own.Focusable);
            Assert.Same(Brushes.Lime, own.RangeBrush);
            Assert.Equal(0, own.HeaderWidth);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Lanes_with_the_implicit_lane_style_take_the_views_brushes()
    {
        var view = NewView();
        view.ItemsSource = new[] { new Camera("Garage", []) };
        var window = Show(view);

        try
        {
            var lane = Assert.Single(view.RealizedLanes());
            Assert.Same(window.FindResource("AtcApps.Brushes.Gray8"), lane.RangeBrush);

            view.RangeBrush = Brushes.Red;
            view.CategoryBrushes = new Dictionary<string, Brush>(StringComparer.Ordinal) { ["door"] = Brushes.Lime };
            ThemedHost.Pump();

            Assert.Same(Brushes.Red, lane.RangeBrush);
            Assert.Same(view.CategoryBrushes, lane.CategoryBrushes);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Each_view_has_a_viewport_of_its_own_until_one_is_bound()
    {
        var first = new TimeLaneView();
        var second = new TimeLaneView();

        Assert.NotNull(first.Viewport);
        Assert.NotNull(second.Viewport);
        Assert.NotSame(first.Viewport, second.Viewport);

        var shared = Viewport();
        BindingOperations.SetBinding(second, TimeLaneView.ViewportProperty, new Binding { Source = shared });
        Assert.Same(shared, second.Viewport);
    }

    [StaFact]
    public void A_click_on_a_lane_moves_the_playhead_of_the_view_and_every_lane_or_runs_the_views_command()
    {
        var view = NewView();
        view.HeaderWidth = 100;
        view.ItemsSource = new[] { new Camera("Front door", []), new Camera("Garage", []) };
        var clicks = new List<DateTimeOffset>();
        view.TimeClicked += (_, e) => clicks.Add(e.Hit.Time);
        var window = Show(view);

        try
        {
            var lanes = view.RealizedLanes();
            var middle = 100 + ((lanes[0].ActualWidth - 100) / 2);

            Assert.True(lanes[0].Press(new Point(middle, 10)));
            Assert.True(lanes[0].Release(new Point(middle, 10)));

            AssertClose(Day.AddHours(12), view.Position);
            AssertClose(Day.AddHours(12), lanes[1].Position);
            Assert.Single(clicks);

            var command = new RecordingCommand();
            view.SeekCommand = command;
            ThemedHost.Pump();
            Assert.True(lanes[1].Press(new Point(100, 10)));
            Assert.True(lanes[1].Release(new Point(100, 10)));

            AssertClose(Day, Assert.Single(command.Executed));
            AssertClose(Day.AddHours(12), view.Position);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_plain_wheel_is_left_to_the_list_and_Ctrl_and_the_wheel_zoom_every_lane()
    {
        var viewport = Viewport();
        var view = NewView(viewport);
        view.ItemsSource = new[] { new Camera("Front door", []), new Camera("Garage", []) };
        var window = Show(view);

        try
        {
            var lane = view.RealizedLanes()[0];
            var x = view.HeaderWidth + 50;

            Assert.False(lane.Wheel(new Point(x, 10), 120, ModifierKeys.None));
            Assert.False(viewport.IsZoomed);

            Assert.True(lane.Wheel(new Point(x, 10), 120, ModifierKeys.Control));
            Assert.Equal(TimeSpan.FromHours(12), viewport.VisibleSpan);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_ruler_and_the_playhead_line_up_with_the_lanes_time_column_beside_a_scroll_bar_both_ways()
    {
        foreach (var flowDirection in new[] { FlowDirection.LeftToRight, FlowDirection.RightToLeft })
        {
            var view = NewView();
            view.FlowDirection = flowDirection;
            view.HeaderWidth = 100;
            view.ItemsSource = Enumerable.Range(0, 30).Select(i => new Camera($"Camera {i}", [])).ToList();
            var window = Show(view);

            try
            {
                var scrollViewer = Assert.IsType<ScrollViewer>(view.LaneScrollViewer);
                Assert.Equal(Visibility.Visible, scrollViewer.ComputedVerticalScrollBarVisibility);

                var lane = view.RealizedLanes()[0];
                var ruler = Assert.IsType<TimeRuler>(view.Ruler);
                var overlay = view.Overlay;
                var timeWidth = lane.ActualWidth - 100;

                Assert.Equal(timeWidth, ruler.ActualWidth, 3);
                Assert.Equal(timeWidth, overlay.ActualWidth, 3);
                AssertSameX(view, (lane, 100), (ruler, 0), (overlay, 0));
                AssertSameX(view, (lane, lane.ActualWidth), (ruler, ruler.ActualWidth), (overlay, overlay.ActualWidth));
            }
            finally
            {
                window.Close();
            }
        }
    }

    [StaFact]
    public void One_playhead_is_drawn_over_the_lanes_and_moving_it_draws_no_lane_again()
    {
        var view = NewView();
        view.ItemsSource = new[] { new Camera("Front door", [Range(6, 9)]), new Camera("Garage", [Range(1, 2)]) };
        var window = Show(view);

        try
        {
            var lanes = view.RealizedLanes();
            var laneRenders = lanes.Select(l => l.RenderCount).ToList();
            var overlayRenders = view.Overlay.RenderCount;

            view.Position = Day.AddHours(3);
            ThemedHost.Pump();
            view.Now = Day.AddHours(4);
            ThemedHost.Pump();

            Assert.Equal(laneRenders, lanes.Select(l => l.RenderCount));
            Assert.True(view.Overlay.RenderCount >= overlayRenders + 2);
            Assert.All(lanes, l => Assert.False(l.DrawsOverlay));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Keys_pan_zoom_go_to_the_ends_and_seek_and_the_arrows_swap_right_to_left()
    {
        var viewport = Viewport();
        var view = NewView(viewport);
        view.ItemsSource = new[] { new Camera("Front door", []) };
        var window = Show(view);

        try
        {
            view.Position = Day.AddHours(6);

            Assert.True(view.HandleKey(viewport, Key.OemPlus, ModifierKeys.None));
            Assert.Equal(TimeSpan.FromHours(12), viewport.VisibleSpan);
            Assert.Equal(Day.AddHours(3), viewport.VisibleStart);

            Assert.True(view.HandleKey(viewport, Key.Right, ModifierKeys.None));
            Assert.Equal(Day.AddHours(4.2), viewport.VisibleStart);

            view.FlowDirection = FlowDirection.RightToLeft;
            Assert.True(view.HandleKey(viewport, Key.Right, ModifierKeys.None));
            Assert.Equal(Day.AddHours(3), viewport.VisibleStart);
            view.FlowDirection = FlowDirection.LeftToRight;

            Assert.True(view.HandleKey(viewport, Key.End, ModifierKeys.None));
            Assert.Equal(Day.AddDays(1), viewport.VisibleEnd);
            Assert.True(view.HandleKey(viewport, Key.Home, ModifierKeys.None));
            Assert.Equal(Day, viewport.VisibleStart);

            Assert.True(view.HandleKey(viewport, Key.Subtract, ModifierKeys.None));
            Assert.False(viewport.IsZoomed);
            Assert.True(view.HandleKey(viewport, Key.Add, ModifierKeys.None));
            Assert.True(view.HandleKey(viewport, Key.D0, ModifierKeys.None));
            Assert.False(viewport.IsZoomed);

            var command = new RecordingCommand();
            view.SeekCommand = command;
            Assert.True(view.HandleKey(viewport, Key.Enter, ModifierKeys.None));
            Assert.Equal(Day.AddHours(6), Assert.Single(command.Executed));

            Assert.False(view.HandleKey(viewport, Key.A, ModifierKeys.None));
            Assert.False(view.HandleKey(viewport, Key.Apps, ModifierKeys.None));

            // A key pressed with the focus on the view reaches it.
            KeyPress.Send(view, Key.OemPlus);
            Assert.True(viewport.IsZoomed);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Ctrl_and_the_arrows_and_the_range_commands_go_to_the_bands_of_every_lane()
    {
        var viewport = Viewport();
        var view = NewView(viewport);
        view.ItemsSource = new[] { new Camera("Front door", []), new Camera("Garage", []) };
        var window = Show(view);

        try
        {
            view.ItemContainerStyle = LaneStyle(window, new Setter(TimeLane.BandsProperty, new Binding(nameof(Camera.Gaps))));
            view.ItemsSource = new[] { new Camera("Front door", [Range(14, 15)]), new Camera("Garage", [Range(10, 11)]) };
            ThemedHost.Pump();
            view.Position = Day.AddHours(9);

            Assert.True(view.HandleKey(viewport, Key.Right, ModifierKeys.Control));
            Assert.Equal(Day.AddHours(10).AddSeconds(-1), view.Position);

            view.NextRangeCommand.Execute(parameter: null);
            Assert.Equal(Day.AddHours(14).AddSeconds(-1), view.Position);

            view.PreviousRangeCommand.Execute(parameter: null);
            Assert.Equal(Day.AddHours(10).AddSeconds(-1), view.Position);

            Assert.True(view.HandleKey(viewport, Key.Left, ModifierKeys.Control));
            Assert.Equal(Day.AddHours(10).AddSeconds(-1), view.Position);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_zoom_commands_zoom_about_the_playhead_and_reset_shows_the_extent()
    {
        var viewport = Viewport();
        var view = NewView(viewport);
        view.Position = Day.AddHours(18);

        // The playhead keeps its place in the window: three quarters across, so 9 to 21.
        view.ZoomInCommand.Execute(parameter: null);
        Assert.Equal(TimeSpan.FromHours(12), viewport.VisibleSpan);
        Assert.Equal(Day.AddHours(9), viewport.VisibleStart);

        view.ZoomOutCommand.Execute(parameter: null);
        Assert.False(viewport.IsZoomed);

        view.ZoomInCommand.Execute(parameter: null);
        view.ResetZoomCommand.Execute(parameter: null);
        Assert.False(viewport.IsZoomed);

        view.Viewport = null;
        Assert.False(view.ZoomInCommand.CanExecute(parameter: null));
    }

    [StaFact]
    public void Up_down_and_the_page_keys_scroll_the_lanes()
    {
        var viewport = Viewport();
        var view = NewView(viewport);
        view.ItemsSource = Enumerable.Range(0, 30).Select(i => new Camera($"Camera {i}", [])).ToList();
        var window = Show(view);

        try
        {
            var scrollViewer = Assert.IsType<ScrollViewer>(view.LaneScrollViewer);

            Assert.True(view.HandleKey(viewport, Key.Down, ModifierKeys.None));
            ThemedHost.Pump();
            Assert.True(scrollViewer.VerticalOffset > 0);

            Assert.True(view.HandleKey(viewport, Key.PageDown, ModifierKeys.None));
            ThemedHost.Pump();
            var afterPage = scrollViewer.VerticalOffset;

            Assert.True(view.HandleKey(viewport, Key.PageUp, ModifierKeys.None));
            Assert.True(view.HandleKey(viewport, Key.Up, ModifierKeys.None));
            ThemedHost.Pump();
            Assert.True(scrollViewer.VerticalOffset < afterPage);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_now_line_moves_only_while_the_view_is_loaded_and_no_lane_runs_a_timer()
    {
        var view = NewView();
        view.NowRefreshInterval = TimeSpan.FromMilliseconds(50);
        view.ItemsSource = new[] { new Camera("Front door", []) };
        Assert.False(view.IsNowTimerRunning);

        var window = Show(view);
        Assert.True(view.IsNowTimerRunning);
        Assert.NotNull(view.Now);
        Assert.All(view.RealizedLanes(), lane => Assert.False(lane.IsNowTimerRunning));

        window.Close();
        ThemedHost.Pump();
        Assert.False(view.IsNowTimerRunning);
    }

    [StaFact]
    public void The_view_turns_the_page_for_a_playhead_that_leaves_the_window()
    {
        var viewport = Viewport();
        viewport.ZoomAbout(Day.AddHours(12), 0.5);
        var view = NewView(viewport);
        view.PlayheadFollow = TimePlayheadFollow.Page;

        view.Position = Day.AddHours(20);

        Assert.True(viewport.VisibleStart <= Day.AddHours(20) && viewport.VisibleEnd >= Day.AddHours(20));
    }

    [StaFact]
    public void The_ruler_is_above_below_or_not_shown_and_the_zoom_buttons_run_the_commands()
    {
        var view = NewView();
        var window = Show(view);

        try
        {
            var ruler = Assert.IsType<TimeRuler>(view.Ruler);
            var buttons = Assert.IsType<StackPanel>(view.ZoomButtons);
            Assert.Equal(0, Grid.GetRow(ruler));
            Assert.Same(view.Viewport, ruler.Viewport);
            Assert.False(buttons.IsVisible);

            view.RulerPlacement = TimeRulerPlacement.Bottom;
            Assert.Equal(2, Grid.GetRow(ruler));

            view.RulerPlacement = TimeRulerPlacement.None;
            ThemedHost.Pump();
            Assert.False(ruler.IsVisible);

            view.ShowZoomButtons = true;
            ThemedHost.Pump();
            Assert.True(buttons.IsVisible);
            var commands = buttons.Children.OfType<IconButton>().Select(b => b.Command).ToList();
            Assert.Equal([view.ZoomInCommand, view.ZoomOutCommand, view.ResetZoomCommand], commands);
            Assert.Equal(
                [IconButtonKind.ZoomIn, IconButtonKind.ZoomOut, IconButtonKind.ZoomToFit],
                buttons.Children.OfType<IconButton>().Select(b => b.Kind));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Screen_readers_get_a_group_of_the_zoom_buttons_the_ruler_and_each_lanes_own_slider()
    {
        var view = NewView();
        view.HeaderMemberPath = nameof(Camera.Name);
        view.ItemsSource = new[] { new Camera("Front door", []), new Camera("Garage", []) };
        var window = Show(view);

        try
        {
            var peer = Assert.IsType<TimeLaneViewAutomationPeer>(UIElementAutomationPeer.CreatePeerForElement(view));
            Assert.Equal(AutomationControlType.Group, peer.GetAutomationControlType());
            Assert.Equal(nameof(TimeLaneView), peer.GetClassName());

            var children = peer.GetChildren();
            Assert.Equal(3, children.Count);
            Assert.IsType<TimeRulerAutomationPeer>(children[0]);
            Assert.All(children.Skip(1), c => Assert.Equal(AutomationControlType.Slider, c.GetAutomationControlType()));
            Assert.Equal(["Front door", "Garage"], children.Skip(1).Select(c => c.GetName()), StringComparer.Ordinal);

            view.ShowZoomButtons = true;
            view.RulerPlacement = TimeRulerPlacement.None;
            ThemedHost.Pump();
            peer.ResetChildrenCache();
            children = peer.GetChildren();

            Assert.Equal(5, children.Count);
            Assert.All(children.Take(3), c => Assert.Equal(AutomationControlType.Button, c.GetAutomationControlType()));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_long_list_makes_lanes_only_for_what_is_on_screen_and_navigates_the_bands_there()
    {
        var viewport = Viewport();
        var view = NewView(viewport);
        var cameras = Enumerable.Range(0, 500).Select(i => new Camera($"Camera {i}", [Range(i % 24, (i % 24) + 0.5)])).ToList();
        var window = Show(view);

        try
        {
            view.ItemContainerStyle = LaneStyle(window, new Setter(TimeLane.BandsProperty, new Binding(nameof(Camera.Gaps))));
            view.ItemsSource = cameras;
            ThemedHost.Pump();

            var realized = view.RealizedLanes();
            Assert.InRange(realized.Count, 1, 60);
            Assert.Same(cameras[0], realized[0].DataContext);

            Assert.IsType<ScrollViewer>(view.LaneScrollViewer).ScrollToEnd();
            ThemedHost.Pump();

            realized = view.RealizedLanes();
            Assert.InRange(realized.Count, 1, 60);
            Assert.Same(cameras[^1], realized[^1].DataContext);
            Assert.Equal(cameras.Count - 1, view.ItemContainerGenerator.IndexFromContainer(realized[^1]));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_view_is_collected_while_its_viewport_lives_on()
    {
        var viewport = Viewport();

        var reference = ShowAndClose(viewport);

        Assert.True(ControlLeakProbe.IsCollected(reference));
        GC.KeepAlive(viewport);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference ShowAndClose(TimeViewport viewport)
    {
        var view = NewView(viewport);
        view.NowRefreshInterval = TimeSpan.FromMilliseconds(50);
        view.ItemsSource = new[] { new Camera("Front door", [Range(6, 9)]) };
        var window = Show(view);
        window.Close();
        ThemedHost.Pump();
        return new WeakReference(view);
    }

    private static TimeRange Range(
        double fromHour,
        double toHour)
        => new(Day.AddHours(fromHour), Day.AddHours(toHour));

    private static TimeViewport Viewport()
        => new(Day, Day.AddDays(1)) { TimeZone = TimeZoneInfo.Utc };

    private static TimeLaneView NewView(TimeViewport? viewport = null)
        => new()
        {
            Viewport = viewport ?? Viewport(),
            Width = 600,
            Height = 240,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
        };

    /// <summary>
    /// The view in a window with the theme and every control style, as an application merges them.
    /// </summary>
    private static Window Show(FrameworkElement content)
    {
        _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);

        var resources = new ResourceDictionary();

        foreach (var uri in Dictionaries)
        {
            resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(uri, UriKind.Absolute) });
        }

        var window = new Window
        {
            Resources = resources,
            Content = content,
            Width = 700,
            Height = 400,
            Left = -10000,
            Top = -10000,
            ShowInTaskbar = false,
            ShowActivated = false,
            WindowStyle = WindowStyle.None,
        };

        window.Show();
        ThemedHost.Pump();
        return window;
    }

    /// <summary>
    /// An item container style based on the lane style the application has, as one is written in XAML.
    /// </summary>
    private static Style LaneStyle(
        Window window,
        params Setter[] setters)
    {
        var style = new Style(typeof(TimeLane), (Style)window.FindResource(typeof(TimeLane)));

        foreach (var setter in setters)
        {
            style.Setters.Add(setter);
        }

        return style;
    }

    private static void AssertSameX(
        TimeLaneView view,
        params (FrameworkElement Element, double X)[] points)
    {
        var xs = points.Select(p => p.Element.TranslatePoint(new Point(p.X, 0), view).X).ToList();
        Assert.All(xs, x => Assert.Equal(xs[0], x, 3));
    }

    /// <summary>
    /// A pixel becomes whole ticks, so a time can be a tick off.
    /// </summary>
    private static void AssertClose(
        DateTimeOffset expected,
        DateTimeOffset? actual)
        => Assert.True(
            actual is { } value && (value - expected).Duration() < TimeSpan.FromMinutes(3),
            $"expected {expected:O}, got {actual:O}");

    private sealed record Camera(
        string Name,
        IReadOnlyList<TimeRange> Gaps);

    private sealed class RecordingCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add => _ = value;
            remove => _ = value;
        }

        public List<DateTimeOffset> Executed { get; } = [];

        public bool CanExecute(object? parameter)
            => parameter is DateTimeOffset;

        public void Execute(object? parameter)
            => Executed.Add((DateTimeOffset)parameter!);
    }
}