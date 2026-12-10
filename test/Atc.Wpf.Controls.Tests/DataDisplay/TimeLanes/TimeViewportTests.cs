namespace Atc.Wpf.Controls.Tests.DataDisplay.TimeLanes;

/// <summary>
/// <see cref="TimeViewport"/> keeps the visible window inside the extent and the span limits, zooms about a moment,
/// pans, follows a playhead, maps times to x and back, and raises one <see cref="TimeViewport.Changed"/> per change.
/// </summary>
public sealed class TimeViewportTests
{
    private static readonly DateTimeOffset Day = new(2026, 6, 1, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void A_new_viewport_shows_its_whole_extent()
    {
        var sut = new TimeViewport(Day, Day.AddDays(1));

        Assert.Equal(Day, sut.VisibleStart);
        Assert.Equal(Day.AddDays(1), sut.VisibleEnd);
        Assert.False(sut.IsZoomed);
        Assert.Equal(86400, sut.ExtentSeconds);
    }

    [Fact]
    public void Zooming_about_a_moment_keeps_it_at_the_same_x()
    {
        var sut = new TimeViewport(Day, Day.AddDays(1));
        var focus = Day.AddHours(6);
        var xBefore = sut.ToX(focus, 1000);

        sut.ZoomAbout(focus, 0.5);

        Assert.Equal(TimeSpan.FromHours(12), sut.VisibleSpan);
        Assert.Equal(xBefore, sut.ToX(focus, 1000), 6);
        Assert.True(sut.IsZoomed);

        sut.ZoomAbout(focus, 2);
        Assert.False(sut.IsZoomed);
    }

    [Fact]
    public void Zooming_stops_at_the_minimum_span_and_at_the_extent()
    {
        var sut = new TimeViewport(Day, Day.AddDays(1)) { MinimumVisibleSpan = TimeSpan.FromMinutes(1) };

        for (var i = 0; i < 40; i++)
        {
            sut.ZoomAbout(Day.AddHours(12), 0.5);
        }

        Assert.Equal(TimeSpan.FromMinutes(1), sut.VisibleSpan);

        for (var i = 0; i < 40; i++)
        {
            sut.ZoomAbout(Day.AddHours(12), 2);
        }

        Assert.Equal(TimeSpan.FromDays(1), sut.VisibleSpan);
        Assert.Equal(Day, sut.VisibleStart);
    }

    [Fact]
    public void A_maximum_span_limits_the_window_and_reset_shows_the_middle()
    {
        var sut = new TimeViewport(Day, Day.AddDays(1)) { MaximumVisibleSpan = TimeSpan.FromHours(6) };

        Assert.Equal(TimeSpan.FromHours(6), sut.VisibleSpan);

        sut.Show(Day, Day.AddHours(2));
        sut.Reset();

        Assert.Equal(Day.AddHours(9), sut.VisibleStart);
        Assert.Equal(Day.AddHours(15), sut.VisibleEnd);
    }

    [Fact]
    public void Zooming_out_stops_at_the_maximum_span()
    {
        var sut = new TimeViewport(Day, Day.AddDays(1)) { MaximumVisibleSpan = TimeSpan.FromHours(6) };
        sut.Show(Day.AddHours(10), Day.AddHours(11));

        sut.ZoomAbout(Day.AddHours(10).AddMinutes(30), 100);

        Assert.Equal(TimeSpan.FromHours(6), sut.VisibleSpan);
        Assert.Equal(Day.AddHours(7.5), sut.VisibleStart);
    }

    [Fact]
    public void Panning_never_leaves_the_extent_and_keeps_the_span()
    {
        var sut = new TimeViewport(Day, Day.AddDays(1));
        sut.Show(Day.AddHours(10), Day.AddHours(12));

        sut.Pan(TimeSpan.FromHours(30));
        Assert.Equal(Day.AddHours(22), sut.VisibleStart);
        Assert.Equal(Day.AddDays(1), sut.VisibleEnd);

        sut.Pan(TimeSpan.FromHours(-50));
        Assert.Equal(Day, sut.VisibleStart);
        Assert.Equal(Day.AddHours(2), sut.VisibleEnd);
    }

    [Fact]
    public void Showing_a_too_small_window_grows_it_about_its_middle()
    {
        var sut = new TimeViewport(Day, Day.AddDays(1)) { MinimumVisibleSpan = TimeSpan.FromMinutes(10) };

        sut.Show(Day.AddHours(12), Day.AddHours(12).AddMinutes(2));

        Assert.Equal(Day.AddHours(12).AddMinutes(-4), sut.VisibleStart);
        Assert.Equal(Day.AddHours(12).AddMinutes(6), sut.VisibleEnd);

        sut.Show(Day.AddHours(-3), Day.AddHours(-2));
        Assert.Equal(Day, sut.VisibleStart);
        Assert.Equal(Day.AddHours(1), sut.VisibleEnd);
    }

    [Fact]
    public void Ensure_visible_pages_when_the_moment_leaves_the_window_and_centres_when_asked()
    {
        var sut = new TimeViewport(Day, Day.AddDays(1));
        sut.Show(Day, Day.AddHours(2));

        sut.EnsureVisible(Day.AddHours(1), TimePlayheadFollow.Page);
        Assert.Equal(Day, sut.VisibleStart);

        sut.EnsureVisible(Day.AddHours(3), TimePlayheadFollow.Page);
        Assert.Equal(Day.AddHours(3), sut.VisibleStart);
        Assert.Equal(Day.AddHours(5), sut.VisibleEnd);

        sut.EnsureVisible(Day.AddHours(10), TimePlayheadFollow.Center);
        Assert.Equal(Day.AddHours(9), sut.VisibleStart);

        sut.EnsureVisible(Day.AddHours(20), TimePlayheadFollow.None);
        Assert.Equal(Day.AddHours(9), sut.VisibleStart);
    }

    [Fact]
    public void To_x_and_to_time_are_each_others_inverse()
    {
        var sut = new TimeViewport(Day, Day.AddDays(1));
        sut.Show(Day.AddHours(6), Day.AddHours(18));

        Assert.Equal(0, sut.ToX(Day.AddHours(6), 1200));
        Assert.Equal(600, sut.ToX(Day.AddHours(12), 1200));
        Assert.Equal(-100, sut.ToX(Day.AddHours(5), 1200));

        foreach (var x in new[] { 0d, 1, 333.5, 1199, 1200 })
        {
            Assert.Equal(x, sut.ToX(sut.ToTime(x, 1200), 1200), 6);
        }

        Assert.Equal(sut.VisibleStart, sut.ToTime(500, 0));
    }

    [Fact]
    public void Each_call_raises_changed_once_after_every_property_is_set()
    {
        var sut = new TimeViewport(Day, Day.AddDays(1));
        var changed = 0;
        var startWhenChanged = default(DateTimeOffset);
        var endWhenChanged = default(DateTimeOffset);
        sut.Changed += (_, _) =>
        {
            changed++;
            startWhenChanged = sut.VisibleStart;
            endWhenChanged = sut.VisibleEnd;
        };

        sut.ZoomAbout(Day.AddHours(12), 0.5);
        Assert.Equal(1, changed);
        Assert.Equal(sut.VisibleStart, startWhenChanged);
        Assert.Equal(sut.VisibleEnd, endWhenChanged);

        sut.Pan(TimeSpan.Zero);
        Assert.Equal(1, changed);

        sut.Pan(TimeSpan.FromHours(1));
        sut.Reset();
        sut.TimeZone = TimeZoneInfo.CreateCustomTimeZone("Test", TimeSpan.FromHours(3), "Test", "Test");
        Assert.Equal(4, changed);
    }

    [Fact]
    public void A_window_that_showed_everything_follows_a_growing_extent_and_a_zoomed_one_stays()
    {
        var sut = new TimeViewport(Day, Day.AddDays(1));

        sut.Maximum = Day.AddDays(2);
        Assert.Equal(Day, sut.VisibleStart);
        Assert.Equal(Day.AddDays(2), sut.VisibleEnd);

        sut.Show(Day.AddHours(1), Day.AddHours(2));
        sut.Maximum = Day.AddDays(3);
        Assert.Equal(Day.AddHours(1), sut.VisibleStart);
        Assert.Equal(Day.AddHours(2), sut.VisibleEnd);

        // A shorter extent keeps the window inside it.
        sut.Show(Day.AddDays(2), Day.AddDays(2).AddHours(3));
        sut.Maximum = Day.AddDays(1);
        Assert.Equal(Day.AddDays(1), sut.VisibleEnd);
        Assert.Equal(TimeSpan.FromHours(3), sut.VisibleSpan);
    }

    [Fact]
    public void A_minimum_past_the_maximum_moves_the_maximum_with_it()
    {
        var sut = new TimeViewport(Day, Day.AddDays(1));

        sut.Minimum = Day.AddDays(5);

        Assert.Equal(Day.AddDays(5), sut.Maximum);
        Assert.Equal(TimeSpan.Zero, sut.VisibleSpan);
        Assert.Throws<ArgumentException>(() => sut.SetExtent(Day.AddDays(1), Day));
        Assert.Throws<ArgumentException>(() => new TimeViewport(Day.AddDays(1), Day));
    }

    [Fact]
    public void Setting_one_end_moves_only_that_end_unless_the_window_gets_too_small()
    {
        var sut = new TimeViewport(Day, Day.AddDays(1)) { MinimumVisibleSpan = TimeSpan.FromHours(1) };
        sut.Show(Day.AddHours(6), Day.AddHours(18));

        // As a range slider sets them: one end at a time.
        sut.VisibleStart = Day.AddHours(8);
        Assert.Equal(Day.AddHours(8), sut.VisibleStart);
        Assert.Equal(Day.AddHours(18), sut.VisibleEnd);

        sut.VisibleEnd = Day.AddHours(8).AddMinutes(10);
        Assert.Equal(Day.AddHours(8), sut.VisibleStart);
        Assert.Equal(Day.AddHours(9), sut.VisibleEnd);

        sut.VisibleStart = Day.AddHours(23);
        Assert.Equal(Day.AddHours(8), sut.VisibleStart);

        sut.VisibleStart = Day.AddHours(-5);
        Assert.Equal(Day, sut.VisibleStart);
        Assert.Equal(Day.AddHours(9), sut.VisibleEnd);

        // At the end of the extent the other end gives way.
        sut.Show(Day.AddHours(22), Day.AddDays(1));
        sut.VisibleStart = Day.AddDays(1);
        Assert.Equal(Day.AddHours(23), sut.VisibleStart);
        Assert.Equal(Day.AddDays(1), sut.VisibleEnd);
    }

    [Fact]
    public void The_seconds_from_the_minimum_bind_a_range_slider()
    {
        var sut = new TimeViewport(Day, Day.AddDays(1));
        var names = new List<string?>();
        sut.PropertyChanged += (_, e) => names.Add(e.PropertyName);

        sut.VisibleStartSeconds = 3600;
        sut.VisibleEndSeconds = 7200;

        Assert.Equal(Day.AddHours(1), sut.VisibleStart);
        Assert.Equal(Day.AddHours(2), sut.VisibleEnd);
        Assert.Equal(3600, sut.VisibleStartSeconds);
        Assert.Equal(7200, sut.VisibleEndSeconds);
        Assert.Contains(nameof(TimeViewport.VisibleStartSeconds), names, StringComparer.Ordinal);
        Assert.Contains(nameof(TimeViewport.VisibleEndSeconds), names, StringComparer.Ordinal);

        sut.VisibleStartSeconds = double.NaN;
        Assert.Equal(3600, sut.VisibleStartSeconds);

        // A new minimum moves what the seconds mean.
        names.Clear();
        sut.Minimum = Day.AddHours(-1);
        Assert.Contains(nameof(TimeViewport.VisibleStartSeconds), names, StringComparer.Ordinal);
        Assert.Contains(nameof(TimeViewport.ExtentSeconds), names, StringComparer.Ordinal);
    }

    [Fact]
    public void Wrong_settings_are_refused()
    {
        var sut = new TimeViewport(Day, Day.AddDays(1));

        Assert.Throws<ArgumentOutOfRangeException>(() => sut.ZoomAbout(Day, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => sut.ZoomAbout(Day, double.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => sut.MinimumVisibleSpan = TimeSpan.FromSeconds(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => sut.MaximumVisibleSpan = TimeSpan.Zero);
        Assert.Throws<ArgumentNullException>(() => sut.TimeZone = null!);
    }

    [StaFact]
    public void Settled_comes_once_after_a_run_of_changes_stops()
    {
        // The UI thread of an app has a dispatcher; a test thread gets one here.
        _ = Dispatcher.CurrentDispatcher;
        var sut = new TimeViewport(Day, Day.AddDays(1)) { SettleDelay = TimeSpan.FromMilliseconds(100) };
        var changed = 0;
        var settled = 0;
        sut.Changed += (_, _) => changed++;
        sut.Settled += (_, _) => settled++;

        sut.ZoomAbout(Day.AddHours(6), 0.5);
        sut.Pan(TimeSpan.FromHours(1));
        sut.ZoomAbout(Day.AddHours(6), 0.5);

        Assert.Equal(3, changed);
        Assert.Equal(0, settled);
        Assert.True(DispatcherPump.Until(() => settled > 0, TimeSpan.FromSeconds(5)));

        DispatcherPump.For(TimeSpan.FromMilliseconds(250));
        Assert.Equal(1, settled);
    }

    [StaFact]
    public void A_change_before_the_delay_is_over_starts_the_wait_again()
    {
        _ = Dispatcher.CurrentDispatcher;
        var sut = new TimeViewport(Day, Day.AddDays(1)) { SettleDelay = TimeSpan.FromMilliseconds(600) };
        var settled = 0;
        sut.Settled += (_, _) => settled++;

        sut.ZoomAbout(Day.AddHours(6), 0.5);
        sut.Pan(TimeSpan.FromHours(1));
        DispatcherPump.For(TimeSpan.FromMilliseconds(350));
        sut.Pan(TimeSpan.FromHours(1));
        DispatcherPump.For(TimeSpan.FromMilliseconds(350));

        Assert.Equal(0, settled);
        Assert.True(DispatcherPump.Until(() => settled > 0, TimeSpan.FromSeconds(5)));
        Assert.Equal(1, settled);
    }

    [StaFact]
    public void A_time_zone_change_settles_too_but_no_change_does_not()
    {
        _ = Dispatcher.CurrentDispatcher;
        var sut = new TimeViewport(Day, Day.AddDays(1)) { SettleDelay = TimeSpan.FromMilliseconds(50) };
        var settled = 0;
        sut.Settled += (_, _) => settled++;

        sut.Show(Day, Day.AddDays(1));
        DispatcherPump.For(TimeSpan.FromMilliseconds(200));
        Assert.Equal(0, settled);

        sut.TimeZone = TimeZoneInfo.Utc;
        Assert.True(DispatcherPump.Until(() => settled > 0, TimeSpan.FromSeconds(5)));
    }

    [Fact]
    public void Without_a_delay_or_a_dispatcher_Settled_comes_with_each_change()
    {
        var withoutDelay = new TimeViewport(Day, Day.AddDays(1)) { SettleDelay = TimeSpan.Zero };
        var withoutDelaySettled = 0;
        withoutDelay.Settled += (_, _) => withoutDelaySettled++;
        withoutDelay.ZoomAbout(Day.AddHours(6), 0.5);
        withoutDelay.Pan(TimeSpan.FromHours(1));

        // A thread without a dispatcher has nothing to wait on. A new thread has none; a thread-pool thread may keep
        // one that code which ran on it before made.
        var settledOnAWorker = StaRunner.Run(() =>
        {
            var onAWorker = new TimeViewport(Day, Day.AddDays(1));
            var count = 0;
            onAWorker.Settled += (_, _) => count++;
            onAWorker.ZoomAbout(Day.AddHours(6), 0.5);
            return count;
        });

        Assert.Equal(2, withoutDelaySettled);
        Assert.Equal(1, settledOnAWorker);
    }

    [Fact]
    public void The_settle_delay_is_300_ms_and_never_negative()
    {
        var sut = new TimeViewport(Day, Day.AddDays(1));

        Assert.Equal(TimeSpan.FromMilliseconds(300), sut.SettleDelay);
        Assert.Throws<ArgumentOutOfRangeException>(() => sut.SettleDelay = TimeSpan.FromMilliseconds(-1));
    }
}