namespace Atc.Wpf.Components.Tests.Notifications;

/// <summary>
/// <see cref="ToastNotificationService"/> puts every toast into its <see cref="ToastNotificationService.History"/>,
/// holds back the rest of a burst when it has a <see cref="ToastBurstLimit"/>, and can be called from any thread.
/// </summary>
public sealed class ToastNotificationServiceTests
{
    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(10);
    private static readonly DateTimeOffset Start = new(2026, 12, 8, 13, 0, 0, TimeSpan.Zero);

    [StaFact]
    public void Every_toast_goes_into_the_history_newest_first()
    {
        var time = new ManualTime(Start);
        var sut = new ToastNotificationService(Dispatcher.CurrentDispatcher) { TimeProvider = time };

        sut.ShowInformation("Info", "i", NewAreaName());
        time.Advance(TimeSpan.FromSeconds(1));
        sut.ShowSuccess("Done", "s", NewAreaName());
        time.Advance(TimeSpan.FromSeconds(1));
        sut.ShowWarning("Careful", "w", NewAreaName());
        time.Advance(TimeSpan.FromSeconds(1));
        sut.ShowError("Failed", "e", NewAreaName());

        Assert.Equal(
            [
                (ToastNotificationType.Error, "Failed", "e"),
                (ToastNotificationType.Warning, "Careful", "w"),
                (ToastNotificationType.Success, "Done", "s"),
                (ToastNotificationType.Information, "Info", "i"),
            ],
            sut.History.Items.Select(r => (r.Type, r.Title, r.Message)));
        Assert.All(sut.History.Items, r => Assert.True(r.WasShown));
    }

    [StaFact]
    public void A_record_is_stamped_with_the_clock_in_its_local_time()
    {
        var time = new ManualTime(Start, TimeSpan.FromHours(2));
        var sut = new ToastNotificationService(Dispatcher.CurrentDispatcher) { TimeProvider = time };

        sut.ShowInformation("Info", "i", NewAreaName());

        var record = Assert.Single(sut.History.Items);
        Assert.Equal(Start, record.Time);
        Assert.Equal(TimeSpan.FromHours(2), record.Time.Offset);
    }

    [WpfFact]
    public async Task With_three_per_ten_seconds_the_fourth_toast_is_held_back_and_one_shows_again_when_the_window_has_passed()
    {
        var areaName = NewAreaName();
        var (window, area) = await ShowAreaAsync(areaName);
        var time = new ManualTime(Start);
        var sut = new ToastNotificationService(Dispatcher.CurrentDispatcher)
        {
            TimeProvider = time,
            BurstLimit = new ToastBurstLimit(maxToasts: 3, window: TimeSpan.FromSeconds(10)),
        };

        try
        {
            for (var i = 0; i < 4; i++)
            {
                sut.ShowWarning($"Camera {i}", "Connection lost", areaName, TimeSpan.MaxValue);
                time.Advance(TimeSpan.FromSeconds(1));
            }

            Assert.Equal([false, true, true, true], sut.History.Items.Select(r => r.WasShown));
            Assert.Equal(3, ToastsIn(area));

            // 9.999 s after the first toast it still counts; at 10 s it no longer does.
            time.SetUtcNow(Start + TimeSpan.FromSeconds(9.999));
            sut.ShowWarning("Camera 4", "Connection lost", areaName, TimeSpan.MaxValue);
            Assert.False(sut.History.Items[0].WasShown);

            time.SetUtcNow(Start + TimeSpan.FromSeconds(10));
            sut.ShowWarning("Camera 5", "Connection lost", areaName, TimeSpan.MaxValue);
            Assert.True(sut.History.Items[0].WasShown);
            Assert.Equal(4, ToastsIn(area));
            Assert.Equal(6, sut.History.Items.Count);
        }
        finally
        {
            window.Close();
        }
    }

    [WpfFact]
    public async Task Show_tells_whether_the_toast_was_shown_and_the_history_keeps_its_category()
    {
        var areaName = NewAreaName();
        var (window, area) = await ShowAreaAsync(areaName);
        var sut = new ToastNotificationService(Dispatcher.CurrentDispatcher)
        {
            TimeProvider = new ManualTime(Start),
            BurstLimit = new ToastBurstLimit(maxToasts: 1, window: TimeSpan.FromSeconds(10)),
        };

        try
        {
            var isMotionShown = sut.Show(
                ToastNotificationType.Information,
                "Porch",
                "Motion",
                category: "MotionDetected",
                areaName: areaName,
                expirationTime: TimeSpan.MaxValue);
            var isRecordingShown = sut.Show(
                ToastNotificationType.Information,
                "Garage",
                "Recording started",
                category: "RecordingStarted",
                areaName: areaName,
                expirationTime: TimeSpan.MaxValue);
            sut.ShowWarning("Hall", "Connection lost", areaName, TimeSpan.MaxValue);

            Assert.True(isMotionShown);
            Assert.False(isRecordingShown);
            Assert.Equal([null, "RecordingStarted", "MotionDetected"], sut.History.Items.Select(r => r.Category), StringComparer.Ordinal);
            Assert.Equal(1, ToastsIn(area));
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// A view model that takes the interface, not the class, so its tests can give it a fake.
    /// </summary>
    [StaFact]
    public void Through_its_interface_it_shows_a_toast_of_the_apps_kind_tells_whether_it_showed_and_keeps_the_history()
    {
        IToastNotificationServiceWithHistory sut = new ToastNotificationService(Dispatcher.CurrentDispatcher)
        {
            TimeProvider = new ManualTime(Start),
            BurstLimit = new ToastBurstLimit(maxToasts: 1, window: TimeSpan.FromSeconds(10)),
        };

        var isMotionShown = sut.Show(
            ToastNotificationType.Information,
            "Porch",
            "Motion",
            category: "MotionDetected",
            areaName: NewAreaName());
        var isRecordingShown = sut.Show(
            ToastNotificationType.Information,
            "Garage",
            "Recording started",
            category: "RecordingStarted",
            areaName: NewAreaName());
        sut.ShowWarning("Hall", "Connection lost", NewAreaName());

        Assert.True(isMotionShown);
        Assert.False(isRecordingShown);
        Assert.Equal([null, "RecordingStarted", "MotionDetected"], sut.History.Items.Select(r => r.Category), StringComparer.Ordinal);
        Assert.Equal([false, false, true], sut.History.Items.Select(r => r.WasShown));
    }

    [WpfFact]
    public async Task Without_a_burst_limit_every_toast_shows()
    {
        var areaName = NewAreaName();
        var (window, area) = await ShowAreaAsync(areaName);
        var sut = new ToastNotificationService(Dispatcher.CurrentDispatcher);

        try
        {
            for (var i = 0; i < 6; i++)
            {
                sut.ShowInformation($"Toast {i}", "m", areaName, TimeSpan.MaxValue);
            }

            Assert.Equal(6, ToastsIn(area));
            Assert.All(sut.History.Items, r => Assert.True(r.WasShown));
        }
        finally
        {
            window.Close();
        }
    }

    [WpfFact]
    public async Task A_toast_asked_for_on_another_thread_is_made_and_shown_on_the_ui_thread()
    {
        var areaName = NewAreaName();
        var (window, area) = await ShowAreaAsync(areaName);
        var sut = new ToastNotificationService(Dispatcher.CurrentDispatcher);

        try
        {
            await Task.Run(() => sut.ShowError("From a worker", "m", areaName, TimeSpan.MaxValue)).WaitAsync(TestTimeout);

            DispatcherPump.Until(() => ToastsIn(area) == 1 && sut.History.Items.Count == 1);

            Assert.Equal(1, ToastsIn(area));
            var content = Assert.IsType<ToastNotificationContent>(Toasts(area).Single().Content);
            Assert.Same(Dispatcher.CurrentDispatcher, content.Dispatcher);
            Assert.Equal("From a worker", Assert.Single(sut.History.Items).Title);
        }
        finally
        {
            window.Close();
        }
    }

    [Fact]
    public void A_burst_limit_needs_at_least_one_toast_and_a_window_longer_than_zero()
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ToastBurstLimit(0, TimeSpan.FromSeconds(1)));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ToastBurstLimit(1, TimeSpan.Zero));

        var limit = new ToastBurstLimit(3, TimeSpan.FromSeconds(10));
        Assert.Equal(3, limit.MaxToasts);
        Assert.Equal(TimeSpan.FromSeconds(10), limit.Window);
        Assert.Equal(new ToastBurstLimit(3, TimeSpan.FromSeconds(10)), limit);
    }

    [StaFact]
    public void A_null_clock_is_refused()
    {
        var sut = new ToastNotificationService(Dispatcher.CurrentDispatcher);

        _ = Assert.Throws<ArgumentNullException>(() => sut.TimeProvider = null!);
    }

    private static int ToastsIn(ToastNotificationArea area)
        => Toasts(area).Count;

    /// <summary>
    /// The toasts an area shows; without a template (no theme here) it keeps them in a list of its own.
    /// </summary>
    private static List<ToastNotification> Toasts(ToastNotificationArea area)
    {
        var items = typeof(ToastNotificationArea)
            .GetField("items", BindingFlags.Instance | BindingFlags.NonPublic)!
            .GetValue(area) as System.Collections.IList;

        return items?.OfType<ToastNotification>().ToList() ?? [];
    }

    private static string NewAreaName()
        => $"Area{Guid.NewGuid():N}";

    private static async Task<(Window Window, ToastNotificationArea Area)> ShowAreaAsync(
        string areaName)
    {
        var area = new ToastNotificationArea { Name = areaName };
        var loaded = new TaskCompletionSource();
        area.Loaded += (_, _) => loaded.TrySetResult();

        var window = new Window
        {
            Width = 400,
            Height = 600,
            Left = -10000,
            Top = -10000,
            WindowStartupLocation = WindowStartupLocation.Manual,
            WindowStyle = WindowStyle.None,
            ShowInTaskbar = false,
            ShowActivated = false,
            Content = area,
        };
        window.Show();
        await loaded.Task.WaitAsync(TestTimeout);

        return (window, area);
    }

    private sealed class ManualTime(
        DateTimeOffset utcNow,
        TimeSpan? localOffset = null)
        : TimeProvider
    {
        private readonly TimeZoneInfo localZone = TimeZoneInfo.CreateCustomTimeZone(
            "Test",
            localOffset ?? TimeSpan.Zero,
            "Test",
            "Test");

        private DateTimeOffset now = utcNow;

        public override TimeZoneInfo LocalTimeZone => localZone;

        public override DateTimeOffset GetUtcNow() => now;

        public void Advance(TimeSpan delta) => now += delta;

        public void SetUtcNow(DateTimeOffset value) => now = value;
    }
}