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

    // Pause, Clear and Resume: the entries that were waiting were cleared too, and don't come back.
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

    // One key press in the search box filters the list once, not twice.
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

    private static ApplicationEventEntry Entry(int i)
        => new(LogCategoryType.Information, "Test", i.ToString(CultureInfo.InvariantCulture));
}