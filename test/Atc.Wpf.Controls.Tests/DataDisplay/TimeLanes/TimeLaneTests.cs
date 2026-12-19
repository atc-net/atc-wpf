namespace Atc.Wpf.Controls.Tests.DataDisplay.TimeLanes;

/// <summary>
/// <see cref="TimeLane"/> finds what lies under a point, seeks on a click, pans on a drag, zooms on the wheel, shows a
/// hover tool tip and a context menu given per point, has a key for each of them, draws its data with the theme's
/// brushes and its playhead on a layer of its own, and is a slider to screen readers.
/// </summary>
public sealed class TimeLaneTests : WpfTestBase
{
    private static readonly DateTimeOffset Day = new(2026, 6, 1, 0, 0, 0, TimeSpan.Zero);

    [StaFact]
    public void The_lane_has_a_height_of_its_own_and_takes_the_width_it_gets()
    {
        var lane = new TimeLane();

        lane.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));

        Assert.Equal(new Size(0, 36), lane.DesiredSize);
    }

    /// <summary>
    /// The value under a point is the one that covers it, also a long one that began before a shorter one ended.
    /// </summary>
    [StaFact]
    public void HitTest_finds_a_long_value_past_a_shorter_one_that_ended()
    {
        var day = new TimeValue(Day, Day.AddHours(20), 0.7);
        var shortOne = new TimeValue(Day.AddHours(2), Day.AddHours(3), 0.3);
        var lane = NewLane();
        lane.Values = [day, shortOne];
        var window = Host(lane);

        try
        {
            // 144 seconds a pixel: x 200 is 08:00.
            Assert.Same(day, lane.HitTest(new Point(200, 10)).Value);
            Assert.Same(shortOne, lane.HitTest(new Point(62.5, 10)).Value);
            Assert.Null(lane.HitTest(new Point(900, 10)).Value);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void HitTest_finds_the_ranges_bands_value_and_marker_under_a_point()
    {
        var motion = new TimeRange(Day.AddHours(6), Day.AddHours(9), "motion", "Motion");
        var alarm = new TimeRange(Day.AddHours(12), Day.AddHours(12).AddSeconds(1), "alarm", "Alarm");
        var value = new TimeValue(Day.AddHours(11), Day.AddHours(13), 0.5);
        var marker = new TimeMarker(Day.AddHours(12).AddMinutes(5), ToolTip: "Bookmark");
        var lane = NewLane();
        lane.Ranges = [motion];
        lane.Bands = [alarm];
        lane.Values = [value];
        lane.Markers = [marker];
        var window = Host(lane);

        try
        {
            // 144 seconds a pixel.
            var atMotion = lane.HitTest(new Point(200, 10));
            Assert.Equal(Day.AddHours(8), atMotion.Time);
            Assert.Equal([motion], atMotion.Ranges);
            Assert.Empty(atMotion.Bands);
            Assert.Null(atMotion.Value);
            Assert.Null(atMotion.Marker);

            // A one-second band is found within the minimum width, the marker within 4 pixels.
            var atAlarm = lane.HitTest(new Point(301, 10));
            Assert.Equal([alarm], atAlarm.Bands);
            Assert.Same(value, atAlarm.Value);
            Assert.Same(marker, atAlarm.Marker);

            var away = lane.HitTest(new Point(310, 10));
            Assert.Empty(away.Bands);
            Assert.Null(away.Marker);
            Assert.Same(value, away.Value);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_click_raises_TimeClicked_and_runs_SeekCommand_with_the_time()
    {
        var lane = NewLane();
        var command = new RecordingCommand();
        lane.SeekCommand = command;
        var clicked = new List<TimeLaneHit>();
        lane.TimeClicked += (_, e) => clicked.Add(e.Hit);
        var window = Host(lane);

        try
        {
            Assert.True(lane.Press(new Point(150, 10)));
            Assert.True(lane.Release(new Point(150, 10)));

            Assert.Equal(Day.AddHours(6), Assert.Single(clicked).Time);
            Assert.Equal([Day.AddHours(6)], command.Executed);

            // The command decides where the playhead goes.
            Assert.Null(lane.Position);

            command.CanRun = false;
            Assert.True(lane.Press(new Point(300, 10)));
            Assert.True(lane.Release(new Point(300, 10)));
            Assert.Single(command.Executed);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Without_a_command_a_click_moves_the_playhead_and_a_handled_click_does_not()
    {
        var lane = NewLane();
        var window = Host(lane);

        try
        {
            Click(lane, 300);
            Assert.Equal(Day.AddHours(12), lane.Position);

            lane.TimeClicked += (_, e) => e.Handled = true;
            Click(lane, 150);
            Assert.Equal(Day.AddHours(12), lane.Position);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_drag_pans_the_window_and_does_not_seek()
    {
        var viewport = Viewport(Day, Day.AddDays(1));
        viewport.ZoomAbout(Day.AddHours(12), 0.5);
        var lane = NewLane(viewport);
        var window = Host(lane);

        try
        {
            Assert.True(lane.Press(new Point(300, 10)));
            lane.Drag(new Point(302, 10));
            Assert.Equal(Day.AddHours(6), viewport.VisibleStart);

            // 12 hours over 600 pixels: 72 seconds a pixel; dragging right goes back in time.
            lane.Drag(new Point(320, 10));
            AssertClose(Day.AddHours(6).AddSeconds(-20 * 72), viewport.VisibleStart);
            Assert.Equal(Cursors.SizeWE, lane.Cursor);

            Assert.True(lane.Release(new Point(320, 10)));
            Assert.Null(lane.Position);
            Assert.Null(lane.Cursor);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_press_that_moves_a_few_pixels_is_still_a_click_and_without_panning_a_drag_seeks()
    {
        var viewport = Viewport(Day, Day.AddDays(1));
        viewport.ZoomAbout(Day.AddHours(12), 0.5);
        var lane = NewLane(viewport);
        var window = Host(lane);

        try
        {
            Assert.True(lane.Press(new Point(300, 10)));
            lane.Drag(new Point(303, 10));
            Assert.True(lane.Release(new Point(303, 10)));
            Assert.Equal(Day.AddHours(12).AddSeconds(3 * 72), lane.Position);

            lane.IsPanEnabled = false;
            Assert.True(lane.Press(new Point(100, 10)));
            lane.Drag(new Point(200, 10));
            Assert.True(lane.Release(new Point(200, 10)));
            Assert.Equal(Day.AddHours(6), viewport.VisibleStart);
            Assert.Equal(Day.AddHours(10), lane.Position);

            lane.IsSeekEnabled = false;
            Assert.False(lane.Press(new Point(100, 10)));
            Assert.False(lane.Release(new Point(100, 10)));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_wheel_zooms_about_the_mouse_and_with_Shift_pans()
    {
        var viewport = Viewport(Day, Day.AddDays(1));
        var lane = NewLane(viewport);
        var window = Host(lane);

        try
        {
            Assert.True(lane.Wheel(new Point(150, 10), 120, ModifierKeys.None));
            Assert.Equal(TimeSpan.FromHours(12), viewport.VisibleSpan);
            Assert.Equal(150, viewport.ToX(Day.AddHours(6), 600), 6);

            var start = viewport.VisibleStart;
            Assert.True(lane.Wheel(new Point(150, 10), -120, ModifierKeys.Shift));
            Assert.Equal(start + TimeSpan.FromHours(1.2), viewport.VisibleStart);

            Assert.True(lane.Wheel(new Point(150, 10), 120, ModifierKeys.Shift));
            Assert.Equal(start, viewport.VisibleStart);

            Assert.True(lane.Wheel(new Point(150, 10), -120, ModifierKeys.None));
            Assert.Equal(TimeSpan.FromDays(1), viewport.VisibleSpan);

            // Switched off, the wheel is left to the scroll viewer around the lane.
            lane.IsZoomEnabled = false;
            lane.IsPanEnabled = false;
            Assert.False(lane.Wheel(new Point(150, 10), 120, ModifierKeys.None));
            Assert.False(lane.Wheel(new Point(150, 10), 120, ModifierKeys.Shift));
            Assert.False(lane.Wheel(new Point(150, 10), 0, ModifierKeys.None));
            Assert.Equal(TimeSpan.FromDays(1), viewport.VisibleSpan);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void With_a_zoom_modifier_only_that_wheel_zooms_and_the_plain_wheel_is_left_to_the_list()
    {
        var viewport = Viewport(Day, Day.AddDays(1));
        var lane = NewLane(viewport);
        lane.WheelZoomModifiers = ModifierKeys.Control;
        var window = Host(lane);

        try
        {
            Assert.False(lane.Wheel(new Point(150, 10), 120, ModifierKeys.None));
            Assert.False(lane.Wheel(new Point(150, 10), 120, ModifierKeys.Alt));
            Assert.Equal(TimeSpan.FromDays(1), viewport.VisibleSpan);

            Assert.True(lane.Wheel(new Point(150, 10), 120, ModifierKeys.Control));
            Assert.Equal(TimeSpan.FromHours(12), viewport.VisibleSpan);

            Assert.True(lane.Wheel(new Point(150, 10), -120, ModifierKeys.Shift));
            Assert.Equal(Day.AddHours(4.2), viewport.VisibleStart);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_hover_tool_tip_shows_the_time_and_the_tool_tips_under_the_mouse()
    {
        var lane = NewLane();
        lane.Ranges = [new TimeRange(Day.AddHours(6), Day.AddHours(9), ToolTip: "Motion")];
        lane.Bands = [new TimeRange(Day.AddHours(7), Day.AddHours(9), ToolTip: "Alarm")];
        lane.Markers = [new TimeMarker(Day.AddHours(8), ToolTip: "Bookmark")];
        var window = Host(lane);

        try
        {
            lane.ShowHover(new Point(200, 10));

            var tip = lane.HoverToolTip;
            Assert.True(tip.IsOpen);
            Assert.Equal(212, tip.HorizontalOffset);
            Assert.Equal(26, tip.VerticalOffset);

            var lines = Assert.IsType<string>(tip.Content).Split(Environment.NewLine);
            Assert.Equal(4, lines.Length);
            Assert.Equal(["Motion", "Alarm", "Bookmark"], lines[1..]);
            Assert.Contains(Day.AddHours(8).ToString("T", Atc.Wpf.Translation.CultureManager.FormatCulture), lines[0], StringComparison.Ordinal);
        }
        finally
        {
            CloseTips(lane);
            window.Close();
        }
    }

    [StaFact]
    public void A_handler_or_a_template_gives_the_hover_content_and_a_handled_event_hides_it()
    {
        var lane = NewLane();
        var window = Host(lane);
        object? content = null;
        var handled = false;
        lane.HoverToolTipOpening += (_, e) =>
        {
            e.Content = content;
            e.Handled = handled;
        };

        try
        {
            content = new TextBlock { Text = "Custom" };
            lane.ShowHover(new Point(300, 10));
            Assert.Same(content, lane.HoverToolTip.Content);
            Assert.Null(lane.HoverToolTip.ContentTemplate);

            content = null;
            var template = new DataTemplate();
            lane.HoverToolTipTemplate = template;
            lane.ShowHover(new Point(300, 10));
            Assert.Equal(Day.AddHours(12), Assert.IsType<TimeLaneHit>(lane.HoverToolTip.Content).Time);
            Assert.Same(template, lane.HoverToolTip.ContentTemplate);

            handled = true;
            lane.ShowHover(new Point(300, 10));
            Assert.False(lane.HoverToolTip.IsOpen);

            handled = false;
            lane.ShowHover(new Point(300, 10));
            Assert.True(lane.HoverToolTip.IsOpen);

            // Switched off, the open tool tip closes and no other opens.
            lane.IsHoverToolTipEnabled = false;
            Assert.False(lane.HoverToolTip.IsOpen);
            lane.ShowHover(new Point(300, 10));
            Assert.False(lane.HoverToolTip.IsOpen);
        }
        finally
        {
            CloseTips(lane);
            window.Close();
        }
    }

    [StaFact]
    public void A_context_menu_opens_only_when_a_handler_gives_one_for_the_point()
    {
        var lane = NewLane();
        var window = Host(lane);
        var menu = new ContextMenu();
        menu.Items.Add(new MenuItem { Header = "Export from here" });

        try
        {
            Assert.False(lane.OpenContextMenu(new Point(150, 10), PlacementMode.MousePoint));

            var hits = new List<TimeLaneHit>();
            lane.TimeContextMenuOpening += (_, e) =>
            {
                hits.Add(e.Hit);
                e.Menu = menu;
            };

            Assert.True(lane.OpenContextMenu(new Point(150, 10), PlacementMode.MousePoint));
            Assert.Equal(Day.AddHours(6), Assert.Single(hits).Time);
            Assert.True(menu.IsOpen);
            Assert.Same(lane, menu.PlacementTarget);
            Assert.Equal(0, menu.HorizontalOffset);
            Assert.Equal(0, menu.VerticalOffset);

            // From the keyboard the menu opens at the playhead's point, relative to the lane.
            menu.IsOpen = false;
            Assert.True(lane.OpenContextMenu(new Point(150, 10), PlacementMode.Relative));
            Assert.Equal(PlacementMode.Relative, menu.Placement);
            Assert.Equal(150, menu.HorizontalOffset);
            Assert.Equal(10, menu.VerticalOffset);
        }
        finally
        {
            // An open menu holds the mouse capture; it is given back before the dispatcher shuts down.
            menu.IsOpen = false;
            Mouse.Capture(null);
            ThemedHost.Pump();
            window.Close();
        }
    }

    [StaFact]
    public void A_moving_playhead_draws_only_its_own_layer()
    {
        var lane = NewLane();
        lane.Values = [.. Enumerable.Range(0, 2000).Select(i => new TimeValue(Day.AddSeconds(i * 40), Day.AddSeconds((i * 40) + 40), (i % 7) / 7d))];
        var window = Host(lane);

        try
        {
            var renders = lane.RenderCount;
            var layouts = lane.LayoutCount;
            var overlays = lane.OverlayRenderCount;

            lane.Position = Day.AddHours(3);
            ThemedHost.Pump();
            lane.Position = Day.AddHours(4);
            ThemedHost.Pump();
            lane.Now = Day.AddHours(5);
            ThemedHost.Pump();

            Assert.Equal(renders, lane.RenderCount);
            Assert.Equal(layouts, lane.LayoutCount);
            Assert.True(lane.OverlayRenderCount >= overlays + 3);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// A list filled item by item (a live feed, a loader that adds as it reads) is sorted once when it is drawn,
    /// not once per item.
    /// </summary>
    [StaFact]
    public void Filling_a_followed_list_item_by_item_sorts_it_once_when_it_is_drawn()
    {
        var ranges = new ObservableCollection<TimeRange>();
        var lane = NewLane();
        lane.Ranges = ranges;
        var window = Host(lane);

        try
        {
            var sorts = lane.SortCount;

            for (var i = 0; i < 200; i++)
            {
                ranges.Add(new TimeRange(Day.AddMinutes(i * 5), Day.AddMinutes((i * 5) + 5)));
            }

            Assert.Equal(sorts, lane.SortCount);

            ThemedHost.Pump();

            Assert.Equal(sorts + 1, lane.SortCount);
            Assert.NotEmpty(lane.HitTest(new Point(1, 10)).Ranges);
            Assert.Equal(sorts + 1, lane.SortCount);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_change_to_the_data_or_the_window_works_the_shapes_out_again_and_a_plain_redraw_does_not()
    {
        var ranges = new ObservableCollection<TimeRange> { new(Day.AddHours(6), Day.AddHours(9)) };
        var viewport = Viewport(Day, Day.AddDays(1));
        var lane = NewLane(viewport);
        lane.Ranges = ranges;
        var window = Host(lane);

        try
        {
            var layouts = lane.LayoutCount;
            lane.InvalidateVisual();
            ThemedHost.Pump();
            Assert.Equal(layouts, lane.LayoutCount);

            ranges.Add(new TimeRange(Day.AddHours(12), Day.AddHours(13)));
            ThemedHost.Pump();
            Assert.Equal(layouts + 1, lane.LayoutCount);
            Assert.Equal(2, Assert.Single(lane.Drawing!.Ranges).Value.Count);

            viewport.ZoomAbout(Day.AddHours(12), 0.5);
            ThemedHost.Pump();
            Assert.Equal(layouts + 2, lane.LayoutCount);

            lane.ValueMaximum = 10;
            ThemedHost.Pump();
            Assert.Equal(layouts + 3, lane.LayoutCount);

            // A replaced list is no longer followed.
            lane.Ranges = [];
            ThemedHost.Pump();
            var afterReplace = lane.LayoutCount;
            ranges.Add(new TimeRange(Day.AddHours(14), Day.AddHours(15)));
            ThemedHost.Pump();
            Assert.Equal(afterReplace, lane.LayoutCount);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_key_the_lane_runs_is_marked_handled_and_another_is_left_alone()
    {
        var viewport = Viewport(Day, Day.AddDays(1));
        viewport.ZoomAbout(Day.AddHours(12), 0.5);
        var lane = NewLane(viewport);
        var window = Host(lane);

        try
        {
            var source = PresentationSource.FromVisual(lane)!;
            var right = new KeyEventArgs(Keyboard.PrimaryDevice, source, 0, Key.Right) { RoutedEvent = Keyboard.KeyDownEvent };
            lane.RaiseEvent(right);

            Assert.True(right.Handled);
            Assert.Equal(Day.AddHours(7.2), viewport.VisibleStart);

            var letter = new KeyEventArgs(Keyboard.PrimaryDevice, source, 0, Key.A) { RoutedEvent = Keyboard.KeyDownEvent };
            lane.RaiseEvent(letter);

            Assert.False(letter.Handled);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_arrow_keys_pan_and_swap_right_to_left()
    {
        var viewport = Viewport(Day, Day.AddDays(1));
        viewport.ZoomAbout(Day.AddHours(12), 0.5);
        var lane = NewLane(viewport);
        var window = Host(lane);

        try
        {
            Assert.True(lane.HandleKey(viewport, Key.Right, ModifierKeys.None));
            Assert.Equal(Day.AddHours(7.2), viewport.VisibleStart);

            Assert.True(lane.HandleKey(viewport, Key.Left, ModifierKeys.None));
            Assert.Equal(Day.AddHours(6), viewport.VisibleStart);

            lane.FlowDirection = FlowDirection.RightToLeft;
            Assert.True(lane.HandleKey(viewport, Key.Left, ModifierKeys.None));
            Assert.Equal(Day.AddHours(7.2), viewport.VisibleStart);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Plus_minus_and_zero_zoom_about_the_playhead_and_Home_and_End_go_to_the_ends()
    {
        var viewport = Viewport(Day, Day.AddDays(1));
        var lane = NewLane(viewport);
        lane.Position = Day.AddHours(6);
        var window = Host(lane);

        try
        {
            Assert.True(lane.HandleKey(viewport, Key.Add, ModifierKeys.None));
            Assert.Equal(TimeSpan.FromHours(12), viewport.VisibleSpan);
            Assert.Equal(150, viewport.ToX(Day.AddHours(6), 600), 6);

            Assert.True(lane.HandleKey(viewport, Key.OemMinus, ModifierKeys.None));
            Assert.Equal(TimeSpan.FromDays(1), viewport.VisibleSpan);

            Assert.True(lane.HandleKey(viewport, Key.OemPlus, ModifierKeys.None));
            Assert.True(lane.HandleKey(viewport, Key.End, ModifierKeys.None));
            Assert.Equal(Day.AddDays(1), viewport.VisibleEnd);

            Assert.True(lane.HandleKey(viewport, Key.Home, ModifierKeys.None));
            Assert.Equal(Day, viewport.VisibleStart);
            Assert.Equal(TimeSpan.FromHours(12), viewport.VisibleSpan);

            Assert.True(lane.HandleKey(viewport, Key.D0, ModifierKeys.None));
            Assert.False(viewport.IsZoomed);

            // Without a playhead in the window, the middle.
            lane.Position = null;
            Assert.True(lane.HandleKey(viewport, Key.Subtract, ModifierKeys.None));
            Assert.True(lane.HandleKey(viewport, Key.Add, ModifierKeys.None));
            Assert.Equal(Day.AddHours(6), viewport.VisibleStart);

            Assert.False(lane.HandleKey(viewport, Key.A, ModifierKeys.None));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Ctrl_and_the_arrows_seek_to_the_next_and_previous_band_and_Enter_seeks_at_the_playhead()
    {
        var viewport = Viewport(Day, Day.AddDays(1));
        var lane = NewLane(viewport);
        lane.Bands = [new TimeRange(Day.AddHours(14), Day.AddHours(15)), new TimeRange(Day.AddHours(10), Day.AddHours(11))];
        lane.Position = Day.AddHours(9);
        var clicks = new List<DateTimeOffset>();
        lane.TimeClicked += (_, e) => clicks.Add(e.Hit.Time);
        var window = Host(lane);

        try
        {
            Assert.True(lane.HandleKey(viewport, Key.Right, ModifierKeys.Control));
            Assert.Equal(Day.AddHours(10).AddSeconds(-1), lane.Position);

            Assert.True(lane.HandleKey(viewport, Key.Right, ModifierKeys.Control));
            Assert.Equal(Day.AddHours(14).AddSeconds(-1), lane.Position);

            Assert.True(lane.HandleKey(viewport, Key.Left, ModifierKeys.Control));
            Assert.Equal(Day.AddHours(10).AddSeconds(-1), lane.Position);

            Assert.True(lane.HandleKey(viewport, Key.Enter, ModifierKeys.None));
            Assert.Equal(Day.AddHours(10).AddSeconds(-1), clicks[^1]);
            Assert.Equal(4, clicks.Count);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Keys_reach_the_lane_only_while_the_keyboard_is_on_and_then_it_takes_the_focus()
    {
        var viewport = Viewport(Day, Day.AddDays(1));
        viewport.ZoomAbout(Day.AddHours(12), 0.5);
        var lane = NewLane(viewport);
        var window = Host(lane);

        try
        {
            Assert.True(lane.Focusable);
            PressKey(lane, Key.Right);
            Assert.Equal(Day.AddHours(7.2), viewport.VisibleStart);

            lane.IsKeyboardEnabled = false;
            Assert.False(lane.Focusable);
            PressKey(lane, Key.Right);
            Assert.Equal(Day.AddHours(7.2), viewport.VisibleStart);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_playhead_that_leaves_the_window_turns_the_page_when_asked_to()
    {
        var viewport = Viewport(Day, Day.AddDays(1));
        viewport.ZoomAbout(Day.AddHours(12), 0.5);
        var lane = NewLane(viewport);
        var window = Host(lane);

        try
        {
            lane.Position = Day.AddHours(20);
            Assert.Equal(Day.AddHours(6), viewport.VisibleStart);

            lane.PlayheadFollow = TimePlayheadFollow.Page;
            Assert.True(viewport.VisibleStart <= Day.AddHours(20) && viewport.VisibleEnd >= Day.AddHours(20));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_now_line_moves_only_while_the_lane_is_loaded()
    {
        var lane = NewLane();
        lane.NowRefreshInterval = TimeSpan.FromMilliseconds(50);
        Assert.False(lane.IsNowTimerRunning);

        var window = Host(lane);
        Assert.True(lane.IsNowTimerRunning);
        Assert.NotNull(lane.Now);
        Assert.True(DateTimeOffset.Now - lane.Now < TimeSpan.FromSeconds(10));

        window.Close();
        ThemedHost.Pump();
        Assert.False(lane.IsNowTimerRunning);

        lane.NowRefreshInterval = null;
        Assert.False(lane.IsNowTimerRunning);
    }

    [StaFact]
    public void The_data_is_drawn_with_the_theme_brushes_and_a_category_brush_wins()
    {
        var lane = NewLane();
        lane.Ranges = [new TimeRange(Day.AddHours(6), Day.AddHours(9)), new TimeRange(Day.AddHours(18), Day.AddHours(20), "door")];
        lane.Bands = [new TimeRange(Day.AddHours(12), Day.AddHours(12).AddSeconds(1))];
        lane.Values = [new TimeValue(Day.AddHours(15), Day.AddHours(16), 1), new TimeValue(Day.AddHours(22), Day.AddHours(23), 0, HasValue: false)];
        lane.CategoryBrushes = new Dictionary<string, Brush>(StringComparer.Ordinal) { ["door"] = Brushes.Lime };
        var frame = Frame(lane);
        var window = Host(frame);

        try
        {
            Assert.Same(window.FindResource("AtcApps.Brushes.Gray8"), lane.RangeBrush);
            Assert.Same(window.FindResource("AtcApps.Brushes.Accent"), lane.BandBrush);
            Assert.Same(window.FindResource("AtcApps.Brushes.Gray6"), lane.ValueBrush);
            Assert.Same(window.FindResource("AtcApps.Brushes.Gray.SemiTransparent"), lane.MissingValueBrush);
            Assert.Same(window.FindResource("AtcApps.Brushes.ThemeForeground"), lane.PlayheadBrush);
            Assert.Same(window.FindResource("AtcApps.Brushes.Danger"), lane.NowBrush);

            var pixels = Render(frame);

            AssertColor(Premultiplied(ColorOf(lane.RangeBrush)), PixelAt(pixels, 200, 10));
            AssertColor(Colors.Lime, PixelAt(pixels, 475, 10));

            // The band strip is the bottom 4 pixels; the one-second band is drawn 3 or more wide.
            AssertColor(Premultiplied(ColorOf(lane.BandBrush)), PixelAt(pixels, 300, 38));
            Assert.Equal(0, PixelAt(pixels, 300, 30).A);

            // A full value bar, then an unmeasured block.
            AssertColor(Premultiplied(ColorOf(lane.ValueBrush)), PixelAt(pixels, 387, 2));
            AssertColor(Premultiplied(ColorOf(lane.MissingValueBrush)), PixelAt(pixels, 562, 10));
            Assert.Equal(0, PixelAt(pixels, 100, 10).A);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_playhead_and_the_now_line_are_drawn_unless_a_view_draws_them()
    {
        var lane = NewLane();
        lane.Position = Day.AddHours(6);
        lane.Now = Day.AddHours(12);
        var frame = Frame(lane);
        var window = Host(frame);

        try
        {
            // The lines lie on device pixels, so the picture is drawn at the screen's DPI (125 % or 150 % too).
            var (device, scale) = RenderAtDeviceDpi(frame);
            AssertColor(Premultiplied(ColorOf(lane.PlayheadBrush)), PixelAt(device, Device(150, scale), Device(20, scale)));
            AssertColor(Premultiplied(ColorOf(lane.NowBrush)), PixelAt(device, Device(300, scale), Device(20, scale)));
            Assert.Equal(0, PixelAt(device, Device(154, scale), Device(20, scale)).A);

            lane.DrawsOverlay = false;
            var pixels = Render(frame);
            Assert.Equal(0, PixelAt(pixels, 150, 20).A);
            Assert.Equal(0, PixelAt(pixels, 300, 20).A);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Right_to_left_runs_time_from_the_right()
    {
        var lane = NewLane();
        lane.Ranges = [new TimeRange(Day.AddHours(6), Day.AddHours(9))];
        lane.FlowDirection = FlowDirection.RightToLeft;
        var frame = Frame(lane);
        var window = Host(frame);

        try
        {
            var pixels = Render(frame);
            Assert.Equal(0, PixelAt(pixels, 200, 10).A);
            Assert.NotEqual(0, PixelAt(pixels, 400, 10).A);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_header_column_moves_time_aside_and_takes_no_clicks()
    {
        var lane = NewLane();
        lane.Width = 760;
        lane.Header = "Camera 1";
        lane.HeaderWidth = 160;
        lane.Ranges = [new TimeRange(Day.AddHours(6), Day.AddHours(9))];
        lane.Position = Day;
        var frame = Frame(lane);
        var window = Host(frame);

        try
        {
            var text = FindVisualChild<TextBlock>(lane);
            Assert.Equal("Camera 1", text?.Text);
            Assert.True(text!.TranslatePoint(default, lane).X < 160);

            Assert.Equal(Day.AddHours(8), lane.HitTest(new Point(360, 10)).Time);
            Assert.Empty(lane.HitTest(new Point(100, 10)).Ranges);
            Assert.False(lane.Press(new Point(100, 10)));
            Assert.False(lane.Wheel(new Point(100, 10), 120, ModifierKeys.None));
            Assert.False(lane.OpenContextMenu(new Point(100, 10), PlacementMode.MousePoint));

            // The range from x 310 to 385, the playhead at the start of time, nothing drawn into the header.
            var pixels = Render(frame);
            Assert.NotEqual(0, PixelAt(pixels, 350, 10).A);
            Assert.Equal(0, PixelAt(pixels, 300, 10).A);
            AssertColor(Premultiplied(ColorOf(lane.PlayheadBrush)), PixelAt(pixels, 160, 20));
            Assert.Equal(0, PixelAt(pixels, 158, 20).A);

            lane.HeaderWidth = 0;
            ThemedHost.Pump();
            Assert.False(FindVisualChild<TextBlock>(lane) is { IsVisible: true });
            Assert.Equal(Day.AddHours(12), lane.HitTest(new Point(380, 10)).Time);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Screen_readers_get_a_slider_whose_value_is_the_playhead_in_seconds_and_setting_it_seeks()
    {
        var lane = NewLane();
        lane.Header = "Camera 1";
        lane.Position = Day.AddHours(6);
        var peer = Assert.IsType<TimeLaneAutomationPeer>(UIElementAutomationPeer.CreatePeerForElement(lane));
        var range = Assert.IsType<IRangeValueProvider>(peer.GetPattern(PatternInterface.RangeValue), exactMatch: false);

        Assert.Equal(AutomationControlType.Slider, peer.GetAutomationControlType());
        Assert.Equal(nameof(TimeLane), peer.GetClassName());
        Assert.Equal("Camera 1", peer.GetName());
        Assert.Equal(lane.GetVisibleWindowText(), peer.GetHelpText());
        Assert.Equal(0, range.Minimum);
        Assert.Equal(86400, range.Maximum);
        Assert.Equal(21600, range.Value);
        Assert.Equal(86400, range.LargeChange);
        Assert.Equal(8640, range.SmallChange);
        Assert.False(range.IsReadOnly);

        range.SetValue(43200);
        Assert.Equal(Day.AddHours(12), lane.Position);
        Assert.Throws<ArgumentOutOfRangeException>(() => range.SetValue(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => range.SetValue(86401));

        AutomationProperties.SetName(lane, "Front door");
        Assert.Equal("Front door", peer.GetName());

        lane.IsSeekEnabled = false;
        Assert.True(range.IsReadOnly);
        Assert.Throws<InvalidOperationException>(() => range.SetValue(10));

        lane.IsEnabled = false;
        Assert.Throws<ElementNotEnabledException>(() => range.SetValue(10));
    }

    [StaFact]
    public void The_automation_name_falls_back_on_the_header_as_text()
    {
        var lane = NewLane();
        var peer = UIElementAutomationPeer.CreatePeerForElement(lane);

        Assert.Equal(string.Empty, peer.GetName());

        lane.Header = new TextBlock { Text = "Garage" };
        Assert.Equal("Garage", peer.GetName());

        lane.Header = new Border();
        Assert.Equal(string.Empty, peer.GetName());

        lane.Header = 42;
        Assert.Equal("42", peer.GetName());
    }

    [StaFact]
    public void The_lane_is_collected_while_its_viewport_and_data_live_on()
    {
        var viewport = Viewport(Day, Day.AddDays(1));
        var ranges = new ObservableCollection<TimeRange> { new(Day.AddHours(1), Day.AddHours(2)) };

        var reference = ShowAndClose(viewport, ranges);

        Assert.True(ControlLeakProbe.IsCollected(reference));
        GC.KeepAlive(viewport);
        GC.KeepAlive(ranges);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference ShowAndClose(
        TimeViewport viewport,
        ObservableCollection<TimeRange> ranges)
    {
        var lane = NewLane(viewport);
        lane.Ranges = ranges;
        lane.NowRefreshInterval = TimeSpan.FromMilliseconds(50);
        var window = Host(lane);
        window.Close();
        ThemedHost.Pump();
        return new WeakReference(lane);
    }

    private static TimeViewport Viewport(
        DateTimeOffset start,
        DateTimeOffset end)
        => new(start, end) { TimeZone = TimeZoneInfo.Utc };

    private static TimeLane NewLane(TimeViewport? viewport = null)
        => new()
        {
            Viewport = viewport ?? Viewport(Day, Day.AddDays(1)),
            Width = 600,
            Height = 40,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
        };

    private static Window Host(FrameworkElement content)
        => ThemedHost.Show(content, "DataDisplay/TimeLanes/TimeLane.xaml", (typeof(TimeLane), "AtcApps.Styles.TimeLane"));

    private static void Click(
        TimeLane lane,
        double x)
    {
        Assert.True(lane.Press(new Point(x, 10)));
        Assert.True(lane.Release(new Point(x, 10)));
    }

    private static void PressKey(
        TimeLane lane,
        Key key)
        => lane.RaiseEvent(
            new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(lane)!, timestamp: 0, key)
            {
                RoutedEvent = Keyboard.KeyDownEvent,
            });

    private static void CloseTips(TimeLane lane)
    {
        lane.HoverToolTip.IsOpen = false;
        ThemedHost.Pump();
    }

    /// <summary>
    /// A frame at the window's top left, so the lane's own transform (right to left) is drawn with it.
    /// </summary>
    private static Border Frame(TimeLane lane)
        => new()
        {
            Child = lane,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
        };

    /// <summary>
    /// A pixel span becomes whole ticks, so a pan can be a tick off.
    /// </summary>
    private static void AssertClose(
        DateTimeOffset expected,
        DateTimeOffset actual)
        => Assert.True((actual - expected).Duration() < TimeSpan.FromMilliseconds(1), $"expected {expected:O}, got {actual:O}");

    private static T? FindVisualChild<T>(DependencyObject parent)
        where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T found)
            {
                return found;
            }

            if (FindVisualChild<T>(child) is { } nested)
            {
                return nested;
            }
        }

        return null;
    }

    private static Color ColorOf(Brush? brush)
        => Assert.IsType<SolidColorBrush>(brush).Color;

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
    /// The frame drawn at the DPI of the screen it is on, so a line one device pixel wide fills one pixel at 125 % too.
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

    /// <summary>
    /// The device pixel a point (in device-independent units) falls in.
    /// </summary>
    private static int Device(
        double x,
        double scale)
        => (int)System.Math.Floor(x * scale);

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

    private sealed class RecordingCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add => _ = value;
            remove => _ = value;
        }

        public bool CanRun { get; set; } = true;

        public List<DateTimeOffset> Executed { get; } = [];

        public bool CanExecute(object? parameter)
            => CanRun && parameter is DateTimeOffset;

        public void Execute(object? parameter)
            => Executed.Add((DateTimeOffset)parameter!);
    }
}