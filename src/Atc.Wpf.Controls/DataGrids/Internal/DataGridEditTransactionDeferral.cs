namespace Atc.Wpf.Controls.DataGrids.Internal;

/// <summary>
/// Holds back work that filters, sorts or refreshes a grid's view while the view is in an edit or add transaction (a
/// refresh would throw), and runs it once the transaction has ended: after the grid's row edit ends, or by polling for
/// a transaction started in code.
/// </summary>
internal sealed class DataGridEditTransactionDeferral
{
    private readonly DataGrid grid;
    private readonly List<PendingViewWork> pendingWork = [];
    private DispatcherTimer? retryTimer;

    public DataGridEditTransactionDeferral(DataGrid grid)
    {
        this.grid = grid;
        grid.RowEditEnding += OnGridRowEditEnding;
    }

    /// <summary>
    /// Gets a value indicating whether work waits for a transaction to end.
    /// </summary>
    public bool IsPending => pendingWork.Count > 0;

    /// <summary>
    /// Runs the work now, or once the view's transaction has ended; a later call with the same
    /// <paramref name="key"/> replaces work that still waits.
    /// </summary>
    /// <param name="key">What the work is for.</param>
    /// <param name="targetView">The view the work changes.</param>
    /// <param name="commitEdit">Whether to commit the grid's own row edit first.</param>
    /// <param name="work">The work.</param>
    public void RunWhenIdle(
        object key,
        ICollectionView? targetView,
        bool commitEdit,
        Action work)
    {
        pendingWork.RemoveAll(x => ReferenceEquals(x.Key, key));

        if (commitEdit && IsInTransaction(targetView))
        {
            // The grid's own row edit: commit it (a failed validation keeps the row editing, and the work waits).
            grid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);
        }

        if (IsInTransaction(targetView))
        {
            pendingWork.Add(new PendingViewWork(key, targetView, work));
            StartRetryTimer();
            return;
        }

        FlushPendingWork();
        work();
    }

    private static bool IsInTransaction(ICollectionView? targetView)
        => targetView is IEditableCollectionView editable &&
           (editable.IsEditingItem || editable.IsAddingNew);

    private void FlushPendingWork()
    {
        var runnable = pendingWork.FindAll(x => !IsInTransaction(x.View));
        pendingWork.RemoveAll(runnable.Contains);

        if (pendingWork.Count == 0)
        {
            retryTimer?.Stop();
        }

        foreach (var item in runnable)
        {
            item.Work();
        }
    }

    private void StartRetryTimer()
    {
        if (retryTimer is null)
        {
            // A transaction started in code ends without any event, so poll; the timer holds this weakly.
            var weakDeferral = new WeakReference<DataGridEditTransactionDeferral>(this);
            retryTimer = new DispatcherTimer(DispatcherPriority.Background, grid.Dispatcher)
            {
                Interval = TimeSpan.FromMilliseconds(200),
            };
            retryTimer.Tick += (sender, _) =>
            {
                if (weakDeferral.TryGetTarget(out var deferral))
                {
                    deferral.FlushPendingWork();
                }
                else
                {
                    ((DispatcherTimer)sender!).Stop();
                }
            };
        }

        retryTimer.Start();
    }

    private void OnGridRowEditEnding(
        object? sender,
        DataGridRowEditEndingEventArgs e)
    {
        if (pendingWork.Count > 0)
        {
            // The transaction is still open while the event is raised: retry once it has ended.
            _ = grid.Dispatcher.BeginInvoke(DispatcherPriority.Background, FlushPendingWork);
        }
    }

    private sealed record PendingViewWork(
        object Key,
        ICollectionView? View,
        Action Work);
}