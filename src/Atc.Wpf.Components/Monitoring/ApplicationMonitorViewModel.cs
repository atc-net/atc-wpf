using ComponentsMisc = Atc.Wpf.Components.Resources.Miscellaneous;

namespace Atc.Wpf.Components.Monitoring;

/// <summary>
/// View model for the <see cref="ApplicationMonitorView"/>, collecting <see cref="ApplicationEventEntry"/>
/// messages and exposing filtering, sorting, pausing, copy and export.
/// </summary>
public sealed partial class ApplicationMonitorViewModel : ViewModelBase, IDisposable
{
    private const string ClipboardFieldSeparator = " | ";
    private const int DefaultMaxEntries = 10000;

    /// <summary>
    /// A batch with more changes than this (entries added plus old entries trimmed) reaches the list as one change: the
    /// sorted, filtered view is built again once instead of being updated once per entry. Fewer changes, as a running
    /// app logs, are made one by one, so the list is updated in place.
    /// </summary>
    private const int BulkChangeThreshold = 100;

    /// <summary>
    /// The lock of this monitor's list (WPF takes it on every UI thread the list is shown on): its own, so a monitor
    /// busy on one window's thread does not hold up the monitors of other windows.
    /// </summary>
    private readonly object syncLock = new();

    private readonly ICollectionView view;

    /// <summary>
    /// Entries received but not yet shown. Any thread writes; only the drain loop takes. It holds at most
    /// MaxEntries entries (older ones would be trimmed on display anyway), so a paused monitor cannot grow
    /// without limit.
    /// </summary>
    private readonly BoundedBatchQueue<ApplicationEventEntry> pendingEntries = new(DefaultMaxEntries);

    private readonly CancellationTokenSource cts = new();
    private readonly Task? queueProcessingTask;

    /// <summary>
    /// The dispatcher of the thread that created the view model, used when there is no Application (hosted in
    /// another UI framework, or tests).
    /// </summary>
    private readonly Dispatcher? creatorDispatcher;
    private bool isDisposed;
    private bool isCommittingBatch;

    private ListSortDirection sortDirection;
    private int maxEntries = DefaultMaxEntries;

    [ObservableProperty]
    private ApplicationFilterViewModel filter = new();

    [ObservableProperty(DependentPropertyNames = [nameof(IsScrollingUp), nameof(IsScrollingDown)])]
    private bool autoScroll = true;

    [ObservableProperty]
    private ApplicationEventEntry? selectedEntry;

    [ObservableProperty]
    private bool showColumnArea = true;

    /// <summary>
    /// When <c>true</c>, the drain loop stops dispatching incoming entries to
    /// <see cref="Entries"/> while continuing to buffer them in the channel.
    /// <see cref="BufferedCount"/> reflects the held-but-not-shown count.
    /// </summary>
    [ObservableProperty(DependentPropertyNames = [nameof(BufferedCount)])]
    private bool isPaused;

    [ObservableProperty(AfterChangedCallback = nameof(OnListenOnToastNotificationMessageChanged))]
    private bool listenOnToastNotificationMessage;

    /// <summary>
    /// Initializes a new instance of the <see cref="ApplicationMonitorViewModel"/> class and starts
    /// listening for <see cref="ApplicationEventEntry"/> messages.
    /// </summary>
    public ApplicationMonitorViewModel()
    {
        Entries = [];
        SelectedEntries = [];
        BindingOperations.EnableCollectionSynchronization(
            Entries,
            syncLock);
        view = CollectionViewSource.GetDefaultView(Entries);
        view.SortDescriptions.Clear();
        SortDirection = ListSortDirection.Ascending;

        // Field default is false; this assignment transitions to true and so
        // fires the AfterChangedCallback that registers the messenger handler.
        ListenOnToastNotificationMessage = true;

        Entries.CollectionChanged += (_, _) =>
        {
            // A batch raises these once when it is done, not once per added or trimmed entry.
            if (!isCommittingBatch)
            {
                RaiseEntriesCommandsCanExecuteChanged();
            }
        };

        FilterChange();

        MessengerInstance.Register<ApplicationEventEntry>(
            this,
            OnApplicationEventEntryHandler);

        if (XamlToolkit.Helpers.DesignModeHelper.IsInDesignMode)
        {
            Entries.AddRange(DesignModeHelper.CreateApplicationEventEntryList());
            return;
        }

        creatorDispatcher = Dispatcher.FromThread(Thread.CurrentThread);

        queueProcessingTask = Task.Run(
            () => ProcessQueueContinuouslyAsync(cts.Token),
            cts.Token);
    }

    /// <summary>
    /// Occurs on the UI thread after a batch of entries was added while <see cref="AutoScroll"/> is on, asking the
    /// view bound to this view model to scroll to the newest entry.
    /// </summary>
    internal event EventHandler<ApplicationMonitorScrollRequestedEventArgs>? ScrollRequested;

    /// <summary>
    /// Gets the collected event entries.
    /// </summary>
    public ObservableCollectionEx<ApplicationEventEntry> Entries { get; }

    /// <summary>
    /// Gets the entries currently selected in the view.
    /// </summary>
    public ObservableCollectionEx<ApplicationEventEntry> SelectedEntries { get; }

    /// <summary>
    /// Number of entries currently waiting to be dispatched to <see cref="Entries"/>
    /// (at most <see cref="MaxEntries"/>). Non-zero only while
    /// <see cref="IsPaused"/> is <c>true</c> or under sustained burst load.
    /// </summary>
    public int BufferedCount
        => pendingEntries.Count;

    /// <summary>
    /// Caps the number of entries kept in <see cref="Entries"/>. When new
    /// entries push the count past this value, the oldest entries (by
    /// insertion order) are dropped, and while paused at most this many
    /// received entries are kept. <c>0</c> disables the cap. Negative
    /// values are clamped to <c>0</c>, which is why this stays a hand-rolled
    /// setter rather than an <c>[ObservableProperty]</c>.
    /// </summary>
    public int MaxEntries
    {
        get => maxEntries;
        set
        {
            if (value < 0)
            {
                value = 0;
            }

            if (value == maxEntries)
            {
                return;
            }

            maxEntries = value;
            pendingEntries.Capacity = value;
            RaisePropertyChanged();

            lock (syncLock)
            {
                TrimToCap();
            }
        }
    }

    /// <summary>
    /// Sort direction applied to the underlying <see cref="ICollectionView"/>.
    /// Hand-rolled because the setter has to rebuild
    /// <see cref="ICollectionView.SortDescriptions"/> and refresh the view —
    /// not a pure value-store.
    /// </summary>
    public ListSortDirection SortDirection
    {
        get => sortDirection;
        set
        {
            sortDirection = value;
            view.SortDescriptions.Clear();
            view.SortDescriptions.Add(
                new SortDescription(
                    nameof(ApplicationEventEntry.Timestamp),
                    sortDirection));
            view.Refresh();
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(IsScrollingUp));
            RaisePropertyChanged(nameof(IsScrollingDown));
        }
    }

    /// <summary>
    /// Gets a value indicating whether auto-scroll is on and entries are sorted ascending.
    /// </summary>
    public bool IsScrollingUp
        => AutoScroll && SortDirection == ListSortDirection.Ascending;

    /// <summary>
    /// Gets a value indicating whether auto-scroll is on and entries are sorted descending.
    /// </summary>
    public bool IsScrollingDown
        => AutoScroll && SortDirection == ListSortDirection.Descending;

    /// <summary>
    /// Free-text filter applied to the visible entries. The getter / setter
    /// delegate to <see cref="ApplicationFilterViewModel.MatchOnTextInData"/>
    /// (no backing field of our own), so this can't be an
    /// <c>[ObservableProperty]</c>.
    /// </summary>
    public string MatchOnText
    {
        get => filter.MatchOnTextInData;
        set
        {
            filter.MatchOnTextInData = value;
            RaisePropertyChanged();

            FilterChange();
        }
    }

    private void OnListenOnToastNotificationMessageChanged()
    {
        if (listenOnToastNotificationMessage)
        {
            MessengerInstance.Register<ToastNotificationMessage>(
                this,
                OnToastNotificationMessageHandler);
        }
        else
        {
            MessengerInstance.UnRegister<ToastNotificationMessage>(
                this,
                OnToastNotificationMessageHandler);
        }
    }

    /// <summary>
    /// Enqueues <paramref name="entry"/> for batched UI dispatch. Thread-safe;
    /// callers can produce from any thread without taking the list's lock.
    /// In design mode the entry is added directly to <see cref="Entries"/>
    /// since the drain loop is not started.
    /// </summary>
    public void AddEntry(ApplicationEventEntry entry)
    {
        if (XamlToolkit.Helpers.DesignModeHelper.IsInDesignMode)
        {
            lock (syncLock)
            {
                Entries.Add(entry);
                TrimToCap();
            }

            return;
        }

        pendingEntries.Enqueue(entry);
    }

    /// <summary>
    /// Drains queued entries in batches, dispatches each batch to the UI thread
    /// in a single <see cref="Application.Current"/>.<see cref="Dispatcher.InvokeAsync(Action)"/> call,
    /// and emits one <see cref="ApplicationMonitorScrollEvent"/> per batch when
    /// <see cref="AutoScroll"/> is on. Loops until the channel completes or
    /// <paramref name="token"/> is cancelled.
    /// </summary>
    private async Task ProcessQueueContinuouslyAsync(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                if (isPaused)
                {
                    await Task.Delay(100, token).ConfigureAwait(false);
                    NotifyBufferedCountChanged();
                    continue;
                }

                if (!await pendingEntries.WaitToReadAsync(token).ConfigureAwait(false))
                {
                    return;
                }

                if (!await DrainAndDispatchBatchAsync(token).ConfigureAwait(false))
                {
                    return;
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Expected on shutdown.
        }
    }

    /// <summary>
    /// Takes everything currently waiting, dispatches it as a single batch on
    /// the UI thread, and emits one scroll event for the batch when auto-scroll
    /// is on. Returns <c>false</c> when the loop should exit (the dispatcher is
    /// shutting down or the token was cancelled mid-dispatch).
    /// </summary>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Drain loop must survive a failing batch and stop cleanly on shutdown.")]
    private async Task<bool> DrainAndDispatchBatchAsync(CancellationToken token)
    {
        if (isPaused)
        {
            return true;
        }

        var dispatcher = GetDispatcher();
        if (dispatcher is null || dispatcher.HasShutdownStarted)
        {
            return false;
        }

        if (!pendingEntries.TryTakeAll(out var batch))
        {
            return true;
        }

        try
        {
            await dispatcher.InvokeAsync(
                () => CommitBatchOnUiThread(batch.Items, batch.Generation),
                DispatcherPriority.Background,
                token);

            NotifyBufferedCountChanged();
            return true;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
        catch (Exception ex)
        {
            if (isDisposed || token.IsCancellationRequested || dispatcher.HasShutdownStarted)
            {
                // Tearing down; give up cleanly rather than spinning the loop.
                return false;
            }

            // One failing batch must not stop the monitor for good: drop it and keep draining.
            Trace.TraceWarning($"ApplicationMonitorViewModel dropped a batch of {batch.Items.Count} entries: {ex.Message}");
            return true;
        }
    }

    private Dispatcher? GetDispatcher()
        => Application.Current?.Dispatcher ?? creatorDispatcher;

    private void CommitBatchOnUiThread(
        IReadOnlyList<ApplicationEventEntry> batch,
        long generation)
    {
        // Cleared while the batch was on its way: its entries were cleared too.
        if (generation != pendingEntries.Generation)
        {
            return;
        }

        isCommittingBatch = true;

        try
        {
            lock (syncLock)
            {
                AddBatch(batch);
            }
        }
        finally
        {
            isCommittingBatch = false;
        }

        RaiseEntriesCommandsCanExecuteChanged();

        if (AutoScroll)
        {
            var scrollEvent = new ApplicationMonitorScrollEvent(SortDirection) { AddedCount = batch.Count };
            ScrollRequested?.Invoke(this, new ApplicationMonitorScrollRequestedEventArgs(scrollEvent));

            // Still broadcast for listeners outside the view; the view itself listens to ScrollRequested so that
            // one monitor does not scroll another.
            MessengerInstance.Send(scrollEvent);
        }
    }

    private void RaiseEntriesCommandsCanExecuteChanged()
    {
        CopyAllCommand.RaiseCanExecuteChanged();
        ExportCommand.RaiseCanExecuteChanged();
    }

    private void NotifyBufferedCountChanged()
    {
        var dispatcher = GetDispatcher();
        if (dispatcher is null || dispatcher.HasShutdownStarted)
        {
            return;
        }

        if (dispatcher.CheckAccess())
        {
            RaisePropertyChanged(nameof(BufferedCount));
        }
        else
        {
            _ = dispatcher.BeginInvoke(
                () => RaisePropertyChanged(nameof(BufferedCount)),
                DispatcherPriority.Background);
        }
    }

    /// <summary>
    /// Drops the oldest entries (by insertion order) until <see cref="Entries"/>
    /// is at or below <see cref="MaxEntries"/>; more than <see cref="BulkChangeThreshold"/> in one change. No-op when the cap is <c>0</c>
    /// or the count is already within the cap. Caller must hold the list's lock.
    /// </summary>
    private void TrimToCap()
    {
        if (maxEntries <= 0)
        {
            return;
        }

        var overflow = Entries.Count - maxEntries;
        if (overflow <= 0)
        {
            return;
        }

        if (overflow > BulkChangeThreshold)
        {
            Entries.RemoveRange(0, overflow);
            return;
        }

        // A few, as when a full list gets a few new entries: one by one, so the list is updated in place.
        for (var i = 0; i < overflow; i++)
        {
            Entries.RemoveAt(0);
        }
    }

    /// <summary>
    /// Adds <paramref name="batch"/> to <see cref="Entries"/> and trims the oldest entries to <see cref="MaxEntries"/>.
    /// A batch with more changes than <see cref="BulkChangeThreshold"/> is made as one change; a small one entry by
    /// entry. Caller must hold the list's lock.
    /// </summary>
    private void AddBatch(IReadOnlyList<ApplicationEventEntry> batch)
    {
        var overflow = maxEntries > 0
            ? System.Math.Max(0, Entries.Count + batch.Count - maxEntries)
            : 0;

        if (batch.Count + overflow <= BulkChangeThreshold)
        {
            foreach (var entry in batch)
            {
                Entries.Add(entry);
            }

            TrimToCap();
            return;
        }

        // Entries that would be trimmed right after they are added are left out; the rest of the trim is the oldest
        // entries already in the list.
        var skipped = maxEntries > 0
            ? System.Math.Max(0, batch.Count - maxEntries)
            : 0;

        // One Reset when the suppression ends (none if the app has suppressed the list's notifications itself).
        var wasSuppressed = Entries.SuppressOnChangedNotification;
        Entries.SuppressOnChangedNotification = true;

        try
        {
            Entries.RemoveRange(0, overflow - skipped);
            Entries.AddRange(skipped == 0 ? batch : batch.Skip(skipped));
        }
        finally
        {
            Entries.SuppressOnChangedNotification = wasSuppressed;
        }
    }

    /// <summary>
    /// Replaces <see cref="SelectedEntries"/> with the supplied entries and
    /// re-evaluates the per-selection copy commands' CanExecute. Call this from
    /// the host control whenever its multi-selection state changes (WPF's
    /// ListView.SelectedItems is not directly bindable to a collection property).
    /// </summary>
    public void SetSelectedEntries(IEnumerable<ApplicationEventEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);

        SelectedEntries.SuppressOnChangedNotification = true;
        SelectedEntries.Clear();

        foreach (var entry in entries)
        {
            SelectedEntries.Add(entry);
        }

        SelectedEntries.SuppressOnChangedNotification = false;

        CopySelectedCommand.RaiseCanExecuteChanged();
        CopyAllCommand.RaiseCanExecuteChanged();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (isDisposed)
        {
            return;
        }

        isDisposed = true;

        MessengerInstance.UnRegister<ApplicationEventEntry>(
            this,
            OnApplicationEventEntryHandler);
        MessengerInstance.UnRegister<ToastNotificationMessage>(
            this,
            OnToastNotificationMessageHandler);

        pendingEntries.Complete();
        cts.Cancel();

        // Dispose the CTS only after the drain loop has actually exited, to avoid
        // racing the loop's mid-dispatch InvokeAsync against CTS disposal.
        if (queueProcessingTask is null)
        {
            cts.Dispose();
            return;
        }

        _ = queueProcessingTask.ContinueWith(
            static (_, state) => ((CancellationTokenSource)state!).Dispose(),
            cts,
            CancellationToken.None,
            TaskContinuationOptions.ExecuteSynchronously,
            TaskScheduler.Default);
    }

    private void OnApplicationEventEntryHandler(ApplicationEventEntry entry)
        => AddEntry(entry);

    private void OnToastNotificationMessageHandler(
        ToastNotificationMessage message)
    {
        if (!ListenOnToastNotificationMessage)
        {
            return;
        }

        AddEntry(message.ToApplicationEventEntry());
    }

    private bool CanExport()
        => Entries.Count > 0;

    /// <summary>
    /// Opens a Save File dialog and writes the currently visible (filtered)
    /// entries to the chosen file in the format inferred from its extension
    /// (CSV / JSON / TXT). Disabled (button greyed out) while there are no
    /// entries to export.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanExport))]
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Export failures must surface to the user, not crash the picker.")]
    private void Export()
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "CSV (*.csv)|*.csv|JSON (*.json)|*.json|Text (*.txt)|*.txt",
            FilterIndex = 1,
            FileName = "log-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", GlobalizationConstants.EnglishCultureInfo) + ".csv",
            AddExtension = true,
            Title = ComponentsMisc.ExportLog,
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        try
        {
            var format = Internal.ApplicationMonitorExportService.InferFormat(dialog.FileName);
            Internal.ApplicationMonitorExportService.Export(
                view.OfType<ApplicationEventEntry>(),
                dialog.FileName,
                format);
        }
        catch (Exception ex)
        {
            Atc.Wpf.Components.Internal.ExportFailureDialog.Show(ComponentsMisc.CouldNotExportLogFormat1, ex);
        }
    }

    [RelayCommand]
    private void Clear()
    {
        // The waiting entries go too, or a resume after a pause would bring them back.
        pendingEntries.Clear();

        lock (syncLock)
        {
            SelectedEntry = null;
            SelectedEntries.Clear();
            Entries.Clear();
        }

        NotifyBufferedCountChanged();

        CopySelectedCommand.RaiseCanExecuteChanged();
        CopyAllCommand.RaiseCanExecuteChanged();
    }

    private bool CanCopySelected()
        => SelectedEntries.Count > 0;

    [RelayCommand(CanExecute = nameof(CanCopySelected))]
    private void CopySelected()
        => CopyEntriesToClipboard(SelectedEntries);

    private bool CanCopyAll()
        => Entries.Count > 0 &&
           Entries.Count > SelectedEntries.Count;

    [RelayCommand(CanExecute = nameof(CanCopyAll))]
    private void CopyAll()
        => CopyEntriesToClipboard(view.OfType<ApplicationEventEntry>());

    private static void CopyEntriesToClipboard(
        IEnumerable<ApplicationEventEntry> entries)
    {
        var sb = new StringBuilder();

        foreach (var entry in entries)
        {
            sb.Append(entry.Timestamp.ToString("yyyy-MM-dd HH:mm:ss", GlobalizationConstants.EnglishCultureInfo));
            sb.Append(ClipboardFieldSeparator);
            sb.Append(entry.LogCategoryType.ToShortNameBracketed());
            sb.Append(ClipboardFieldSeparator);
            sb.Append(entry.Area);
            sb.Append(ClipboardFieldSeparator);
            sb.AppendLine(entry.Message);
        }

        if (sb.Length > 0)
        {
            ClipboardHelper.TrySetText(sb.ToString());
        }
    }

    [RelayCommand]
    private void FilterChange()
    {
        // One refresh per change: setting the filter refreshes the view, and once it is set the predicate reads the
        // current filter, so a refresh is enough. (Delegates to the same method of the same object are equal.)
        Predicate<object> predicate = IsShownByFilter;
        if (Equals(view.Filter, predicate))
        {
            view.Refresh();
        }
        else
        {
            view.Filter = predicate;
        }
    }

    private bool IsShownByFilter(object o)
    {
        if (o is not ApplicationEventEntry entry)
        {
            return true;
        }

        if (!filter.SeverityInformation && entry.LogCategoryType is
                LogCategoryType.Information or
                LogCategoryType.Security or
                LogCategoryType.Audit or
                LogCategoryType.Service or
                LogCategoryType.UI or
                LogCategoryType.Debug or
                LogCategoryType.Trace)
        {
            return false;
        }

        if (!filter.SeverityWarning && entry.LogCategoryType == LogCategoryType.Warning)
        {
            return false;
        }

        if (!filter.SeverityError && entry.LogCategoryType is
                LogCategoryType.Error or
                LogCategoryType.Critical)
        {
            return false;
        }

        if (ShowColumnArea)
        {
            return string.IsNullOrEmpty(filter.MatchOnTextInData) ||
                   entry.Area
                       .Contains(
                           filter.MatchOnTextInData,
                           StringComparison.OrdinalIgnoreCase) ||
                   entry.Message
                       .Contains(
                           filter.MatchOnTextInData,
                           StringComparison.OrdinalIgnoreCase);
        }

        return string.IsNullOrEmpty(filter.MatchOnTextInData) ||
               entry.Message
                   .Contains(
                       filter.MatchOnTextInData,
                       StringComparison.OrdinalIgnoreCase);
    }
}