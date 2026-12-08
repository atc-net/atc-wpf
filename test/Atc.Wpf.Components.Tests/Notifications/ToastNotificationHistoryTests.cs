namespace Atc.Wpf.Components.Tests.Notifications;

/// <summary>
/// <see cref="ToastNotificationHistory"/> keeps the records newest first, as many as its capacity, and changes on
/// its UI thread only.
/// </summary>
public sealed class ToastNotificationHistoryTests
{
    private static readonly DateTimeOffset Start = new(2026, 12, 8, 14, 0, 0, TimeSpan.FromHours(1));

    [StaFact]
    public void Records_are_kept_newest_first_by_their_time()
    {
        var sut = new ToastNotificationHistory(Dispatcher.CurrentDispatcher);

        sut.Add(Record(0, "first"));
        sut.Add(Record(20, "third"));
        sut.Add(Record(10, "second"));

        Assert.Equal(["third", "second", "first"], sut.Items.Select(r => r.Title), StringComparer.Ordinal);
    }

    [StaFact]
    public void The_capacity_drops_the_oldest()
    {
        var sut = new ToastNotificationHistory(Dispatcher.CurrentDispatcher) { Capacity = 3 };

        for (var i = 0; i < 5; i++)
        {
            sut.Add(Record(i, $"t{i}"));
        }

        Assert.Equal(["t4", "t3", "t2"], sut.Items.Select(r => r.Title), StringComparer.Ordinal);

        // A record older than every kept one does not get in.
        sut.Add(Record(-1, "old"));
        Assert.Equal(["t4", "t3", "t2"], sut.Items.Select(r => r.Title), StringComparer.Ordinal);
    }

    [StaFact]
    public void A_lower_capacity_drops_the_oldest_at_once_and_zero_keeps_nothing()
    {
        var sut = new ToastNotificationHistory(Dispatcher.CurrentDispatcher);
        Assert.Equal(ToastNotificationHistory.DefaultCapacity, sut.Capacity);

        for (var i = 0; i < 4; i++)
        {
            sut.Add(Record(i, $"t{i}"));
        }

        sut.Capacity = 2;
        Assert.Equal(["t3", "t2"], sut.Items.Select(r => r.Title), StringComparer.Ordinal);

        sut.Capacity = 0;
        Assert.Empty(sut.Items);

        sut.Add(Record(10, "ignored"));
        Assert.Empty(sut.Items);

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => sut.Capacity = -1);
    }

    [StaFact]
    public void Clear_empties_it()
    {
        var sut = new ToastNotificationHistory(Dispatcher.CurrentDispatcher);
        sut.Add(Record(0, "a"));
        sut.Add(Record(1, "b"));

        sut.Clear();

        Assert.Empty(sut.Items);
    }

    [StaFact]
    public void A_record_added_on_another_thread_arrives_on_the_ui_thread()
    {
        var sut = new ToastNotificationHistory(Dispatcher.CurrentDispatcher);
        var uiThread = Environment.CurrentManagedThreadId;
        var changedOn = new List<int>();
        ((INotifyCollectionChanged)sut.Items).CollectionChanged += (_, _) => changedOn.Add(Environment.CurrentManagedThreadId);

        Task.Run(() => sut.Add(Record(0, "from a worker"))).Wait();
        Assert.Empty(sut.Items);

        DispatcherPump.Until(() => sut.Items.Count == 1);

        Assert.Equal("from a worker", Assert.Single(sut.Items).Title);
        Assert.Equal([uiThread], changedOn);
    }

    [Fact]
    public void A_change_from_another_thread_after_the_ui_thread_shut_down_is_dropped()
    {
        Dispatcher? uiDispatcher = null;
        var thread = new Thread(() =>
        {
            uiDispatcher = Dispatcher.CurrentDispatcher;
            uiDispatcher.InvokeShutdown();
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        var sut = new ToastNotificationHistory(uiDispatcher);

        sut.Add(Record(0, "too late"));
        Assert.Empty(sut.Items);

        sut.Capacity = 5;
        sut.Clear();
        Assert.Empty(sut.Items);
        Assert.Equal(5, sut.Capacity);
    }

    private static ToastNotificationRecord Record(
        int seconds,
        string title,
        ToastNotificationType type = ToastNotificationType.Information,
        bool wasShown = true)
        => new(Start.AddSeconds(seconds), type, title, $"{title} message", wasShown);
}