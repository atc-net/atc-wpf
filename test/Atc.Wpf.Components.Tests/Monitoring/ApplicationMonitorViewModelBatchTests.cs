namespace Atc.Wpf.Components.Tests.Monitoring;

public sealed class ApplicationMonitorViewModelBatchTests
{
    [StaFact]
    public void Paused_ManyEntries_KeepsAtMostMaxEntriesAndShowsThemOnResume()
    {
        using var sut = new ApplicationMonitorViewModel
        {
            ListenOnToastNotificationMessage = false,
            MaxEntries = 1_000,
            IsPaused = true,
        };

        for (var i = 0; i < 200_000; i++)
        {
            sut.AddEntry(Entry(i));
        }

        Assert.Equal(1_000, sut.BufferedCount);

        var stopwatch = Stopwatch.StartNew();
        sut.IsPaused = false;
        DispatcherPump.Until(() => sut.Entries.Count == 1_000);

        Assert.Equal(1_000, sut.Entries.Count);
        Assert.True(stopwatch.Elapsed < TimeSpan.FromSeconds(5), stopwatch.Elapsed.ToString());
        Assert.Equal("199999", sut.Entries[^1].Message);
    }

    [StaFact]
    public void Batch_RaisesCanExecuteChangedOncePerCommand()
    {
        using var sut = new ApplicationMonitorViewModel { ListenOnToastNotificationMessage = false, IsPaused = true };
        var copyAllRaised = 0;
        var exportRaised = 0;
        sut.CopyAllCommand.CanExecuteChanged += (_, _) => copyAllRaised++;
        sut.ExportCommand.CanExecuteChanged += (_, _) => exportRaised++;

        for (var i = 0; i < 50; i++)
        {
            sut.AddEntry(Entry(i));
        }

        sut.IsPaused = false;
        DispatcherPump.Until(() => sut.Entries.Count == 50);

        // The commands raise CanExecuteChanged through CommandManager, which queues the requery behind the batch
        // that added the entries: let it run before counting.
        DispatcherPump.Idle();

        Assert.Equal(50, sut.Entries.Count);
        Assert.Equal(1, copyAllRaised);
        Assert.Equal(1, exportRaised);
    }

    /// <summary>
    /// Pause, Clear and Resume: the entries that were waiting were cleared too, and don't come back.
    /// </summary>
    [StaFact]
    public void Clear_WhilePaused_DropsTheWaitingEntriesToo()
    {
        using var sut = new ApplicationMonitorViewModel { ListenOnToastNotificationMessage = false, IsPaused = true };

        for (var i = 0; i < 100; i++)
        {
            sut.AddEntry(Entry(i));
        }

        Assert.Equal(100, sut.BufferedCount);

        sut.ClearCommand.Execute(parameter: null);

        Assert.Equal(0, sut.BufferedCount);

        sut.IsPaused = false;
        sut.AddEntry(Entry(1_000));
        DispatcherPump.Until(() => sut.Entries.Count > 0);
        DispatcherPump.Idle();

        Assert.Equal("1000", Assert.Single(sut.Entries).Message);
    }

    /// <summary>
    /// One key press in the search box filters the list once, not twice.
    /// </summary>
    [StaFact]
    public void MatchOnText_RefreshesTheListOncePerChange()
    {
        using var sut = new ApplicationMonitorViewModel { ListenOnToastNotificationMessage = false };
        sut.AddEntry(Entry(1));
        sut.AddEntry(Entry(2));
        DispatcherPump.Until(() => sut.Entries.Count == 2);
        var view = CollectionViewSource.GetDefaultView(sut.Entries);
        var resets = 0;
        ((INotifyCollectionChanged)view).CollectionChanged += (_, e) =>
        {
            if (e.Action == NotifyCollectionChangedAction.Reset)
            {
                resets++;
            }
        };

        sut.MatchOnText = "1";
        sut.MatchOnText = "12";

        Assert.Equal(2, resets);
        Assert.Empty(view.Cast<ApplicationEventEntry>());
    }

    /// <summary>
    /// A resume after a pause into a full list: the batch and the trim of as many old entries reach the list as one
    /// change, not as thousands of adds and removes that each update the sorted, filtered view.
    /// </summary>
    [StaFact]
    public void ALargeBatch_IntoAFullList_ChangesTheViewOnce()
    {
        using var sut = new ApplicationMonitorViewModel { ListenOnToastNotificationMessage = false, MaxEntries = 1_000 };
        AddAndShow(sut, 0, 1_000);
        sut.IsPaused = true;

        for (var i = 1_000; i < 2_000; i++)
        {
            sut.AddEntry(Entry(i));
        }

        var viewChanges = CountViewChanges(sut);

        sut.IsPaused = false;
        DispatcherPump.Until(() => sut.Entries[^1].Message == "1999");
        DispatcherPump.Idle();

        Assert.Equal([NotifyCollectionChangedAction.Reset], viewChanges);
        Assert.Equal(1_000, sut.Entries.Count);
        Assert.Equal("1000", sut.Entries[0].Message);
        Assert.Equal(
            Enumerable.Range(1_000, 1_000).Select(i => i.ToString(CultureInfo.InvariantCulture)),
            sut.Entries.Select(e => e.Message),
            StringComparer.Ordinal);
    }

    /// <summary>
    /// A few entries at a time, as a running app logs: added one by one, so the list updates in place.
    /// </summary>
    [StaFact]
    public void ASmallBatch_IsAddedEntryByEntry()
    {
        using var sut = new ApplicationMonitorViewModel { ListenOnToastNotificationMessage = false };
        AddAndShow(sut, 0, 10);
        sut.IsPaused = true;

        for (var i = 10; i < 13; i++)
        {
            sut.AddEntry(Entry(i));
        }

        var viewChanges = CountViewChanges(sut);

        sut.IsPaused = false;
        DispatcherPump.Until(() => sut.Entries.Count == 13);
        DispatcherPump.Idle();

        Assert.Equal(
            [NotifyCollectionChangedAction.Add, NotifyCollectionChangedAction.Add, NotifyCollectionChangedAction.Add],
            viewChanges);
    }

    [StaFact]
    public void MaxEntries_Reduced_TrimsTheOldestEntriesInOneChange()
    {
        using var sut = new ApplicationMonitorViewModel { ListenOnToastNotificationMessage = false };
        AddAndShow(sut, 0, 1_000);
        var viewChanges = CountViewChanges(sut);

        sut.MaxEntries = 10;

        Assert.Equal([NotifyCollectionChangedAction.Reset], viewChanges);
        Assert.Equal(
            Enumerable.Range(990, 10).Select(i => i.ToString(CultureInfo.InvariantCulture)),
            sut.Entries.Select(e => e.Message),
            StringComparer.Ordinal);
    }

    /// <summary>
    /// Each monitor locks its own list. WPF keeps a list's lock per UI thread, so with one lock for every monitor, a
    /// monitor busy on one window's thread held up the monitors of windows on other threads.
    /// </summary>
    [StaFact]
    public void TwoMonitorsOnTwoUiThreads_DoNotHoldEachOtherUp()
    {
        using var holding = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var holder = StartUiThread(() =>
        {
            using var first = new ApplicationMonitorViewModel { ListenOnToastNotificationMessage = false };
            BindingOperations.AccessCollection(
                first.Entries,
                () =>
                {
                    holding.Set();
                    release.Wait(TimeSpan.FromSeconds(10));
                },
                writeAccess: true);
        });

        Assert.True(holding.Wait(TimeSpan.FromSeconds(5)));

        try
        {
            var accessed = false;
            var other = StartUiThread(() =>
            {
                using var second = new ApplicationMonitorViewModel { ListenOnToastNotificationMessage = false };
                BindingOperations.AccessCollection(second.Entries, () => accessed = true, writeAccess: true);
            });

            Assert.True(other.Join(TimeSpan.FromSeconds(2)), "The second monitor waited for the first monitor's lock.");
            Assert.True(accessed);
        }
        finally
        {
            release.Set();
            holder.Join(TimeSpan.FromSeconds(5));
        }
    }

    private static Thread StartUiThread(Action body)
    {
        var thread = new Thread(() =>
        {
            try
            {
                body();
            }
            finally
            {
                Dispatcher.CurrentDispatcher.InvokeShutdown();
            }
        })
        {
            IsBackground = true,
        };

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return thread;
    }

    private static void AddAndShow(
        ApplicationMonitorViewModel monitor,
        int first,
        int count)
    {
        for (var i = first; i < first + count; i++)
        {
            monitor.AddEntry(Entry(i));
        }

        DispatcherPump.Until(() => monitor.Entries.Count >= System.Math.Min(first + count, monitor.MaxEntries));
        DispatcherPump.Idle();
    }

    private static List<NotifyCollectionChangedAction> CountViewChanges(
        ApplicationMonitorViewModel monitor)
    {
        var changes = new List<NotifyCollectionChangedAction>();
        var view = CollectionViewSource.GetDefaultView(monitor.Entries);
        ((INotifyCollectionChanged)view).CollectionChanged += (_, e) => changes.Add(e.Action);
        return changes;
    }

    private static ApplicationEventEntry Entry(int i)
        => new(LogCategoryType.Information, "Test", i.ToString(CultureInfo.InvariantCulture));
}