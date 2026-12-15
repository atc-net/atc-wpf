namespace Atc.Wpf.Hardware.Services;

/// <summary>
/// Enumerates the running processes and polls for changes; the collection is only changed on the UI thread.
/// </summary>
public sealed class ProcessService : IProcessService
{
    private readonly Func<IReadOnlyList<ProcessSnapshot>> enumerate;
    private readonly Func<int, string?> resolveModulePath;
    private readonly PollingServiceHost host;

    /// <summary>
    /// UI thread only: the running processes that have been seen with a main window. With OnlyWithMainWindow, such a
    /// process stays listed (as the same entry) while it hides its window, as a tray application does.
    /// </summary>
    private readonly HashSet<int> seenWithMainWindow = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="ProcessService"/> class.
    /// </summary>
    public ProcessService()
        : this(EnumerateProcesses, ResolveModulePath)
    {
    }

    internal ProcessService(
        Func<IReadOnlyList<ProcessSnapshot>> enumerate,
        Func<int, string?> resolveModulePath,
        Dispatcher? uiDispatcher = null)
    {
        this.enumerate = enumerate;
        this.resolveModulePath = resolveModulePath;
        Processes = new ObservableCollection<RunningProcessInfo>();
        host = new PollingServiceHost(nameof(ProcessService), PollAsync, uiDispatcher);
    }

    /// <inheritdoc />
    public ObservableCollection<RunningProcessInfo> Processes { get; }

    /// <inheritdoc />
    public TimeSpan PollingInterval
    {
        get => host.Interval;
        set => host.Interval = value;
    }

    /// <inheritdoc />
    public bool OnlyWithMainWindow { get; set; } = true;

    /// <inheritdoc />
    public void StartWatching()
        => host.Start();

    /// <inheritdoc />
    public void StopWatching()
        => host.Stop();

    /// <summary>
    /// Enumerates on a background thread and applies the result on the UI thread.
    /// A refresh requested while a poll is in flight shares that poll.
    /// </summary>
    /// <remarks>Safe to call from any thread: the collection is only changed on the UI thread.</remarks>
    /// <returns>A task that completes when the enumeration has been applied.</returns>
    public Task RefreshAsync()
        => host.RefreshAsync();

    /// <inheritdoc />
    public void Dispose()
        => host.Dispose();

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Process metadata access can throw for protected processes.")]
    private static IReadOnlyList<ProcessSnapshot> EnumerateProcesses()
    {
        var snapshots = new List<ProcessSnapshot>();
        var processes = System.Diagnostics.Process.GetProcesses();

        // One pass over the top-level windows; Process.MainWindowHandle would enumerate them once per process.
        var mainWindows = ProcessMainWindowMap.Capture();

        foreach (var p in processes)
        {
            try
            {
                var hasWindow = mainWindows.TryGetValue(p.Id, out var mainWindowHandle);
                snapshots.Add(new ProcessSnapshot(
                    p.Id,
                    p.ProcessName,
                    hasWindow ? NativeWindowMethods.ReadWindowTitle(mainWindowHandle) : string.Empty,
                    hasWindow));
            }
            catch (Exception)
            {
                // Some processes (system / protected) deny metadata access.
            }
            finally
            {
                p.Dispose();
            }
        }

        return snapshots;
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Module access can throw for protected processes.")]
    private static string? ResolveModulePath(int processId)
    {
        try
        {
            using var process = System.Diagnostics.Process.GetProcessById(processId);
            return process.MainModule?.FileName;
        }
        catch (Exception)
        {
            // Access denied or already exited — leave path null.
            return null;
        }
    }

    private async Task PollAsync()
    {
        var snapshots = enumerate();
        var onlyWithMainWindow = OnlyWithMainWindow;

        if (host.IsDisposed)
        {
            return;
        }

        var foundIds = new HashSet<int>();

        // The collection is bound to the picker, so it is only read and changed on the UI thread.
        var newcomers = await host
            .InvokeOnUiAsync(() => host.IsDisposed ? [] : UpdateKnown(snapshots, onlyWithMainWindow, foundIds))
            .ConfigureAwait(false);

        if (host.IsDisposed)
        {
            return;
        }

        // MainModule access is slow (and can throw for protected processes): resolve off the UI thread.
        var modulePaths = newcomers.Count == 0
            ? []
            : await Task
                .Run(() => newcomers.Select(n => resolveModulePath(n.Snapshot.ProcessId)).ToList())
                .ConfigureAwait(false);

        if (host.IsDisposed)
        {
            return;
        }

        await host
            .InvokeOnUiAsync(() =>
            {
                if (host.IsDisposed)
                {
                    return;
                }

                for (var i = 0; i < newcomers.Count; i++)
                {
                    AddNewcomer(newcomers[i].Snapshot, modulePaths[i], newcomers[i].Stale);
                }

                MarkMissingAsDisconnected(foundIds);
            })
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Updates the entries that are still the same process and returns the snapshots that need a new entry.
    /// <paramref name="found"/> gets the ids of the processes that stay or come in the list.
    /// </summary>
    /// <remarks>
    /// With <paramref name="onlyWithMainWindow"/>, a process without a main window gets no new entry, but a listed
    /// process that has been seen with a main window keeps its entry while it hides that window.
    /// </remarks>
    private List<(ProcessSnapshot Snapshot, RunningProcessInfo? Stale)> UpdateKnown(
        IReadOnlyList<ProcessSnapshot> snapshots,
        bool onlyWithMainWindow,
        HashSet<int> found)
    {
        var newcomers = new List<(ProcessSnapshot Snapshot, RunningProcessInfo? Stale)>();
        TrackMainWindows(snapshots);

        // One index per poll keeps the diff linear; the collection itself stays the only state.
        var known = new Dictionary<int, RunningProcessInfo>(Processes.Count);

        foreach (var process in Processes)
        {
            known.TryAdd(process.ProcessId, process);
        }

        foreach (var snapshot in snapshots)
        {
            var listed = !onlyWithMainWindow || snapshot.HasMainWindow;
            var existing = known.GetValueOrDefault(snapshot.ProcessId);

            if (existing is not null &&
                string.Equals(existing.ProcessName, snapshot.ProcessName, StringComparison.OrdinalIgnoreCase))
            {
                if (!listed &&
                    !seenWithMainWindow.Contains(snapshot.ProcessId))
                {
                    // Listed while windowless processes were shown; not found now, so it leaves the list.
                    continue;
                }

                found.Add(snapshot.ProcessId);

                if (existing.State is DeviceState.Disconnected)
                {
                    existing.State = DeviceState.Available;
                }

                if (listed)
                {
                    // A hidden window keeps the title it had.
                    existing.MainWindowTitle = snapshot.MainWindowTitle;
                }
            }
            else if (listed)
            {
                // New process, or the PID was reused by another process (the old one is gone).
                found.Add(snapshot.ProcessId);
                newcomers.Add((snapshot, existing));
            }

            // else: not listed; an entry of another process with this id is not found, so it disconnects.
        }

        return newcomers;
    }

    private void TrackMainWindows(IReadOnlyList<ProcessSnapshot> snapshots)
    {
        var running = new HashSet<int>(snapshots.Count);

        foreach (var snapshot in snapshots)
        {
            running.Add(snapshot.ProcessId);

            if (snapshot.HasMainWindow)
            {
                seenWithMainWindow.Add(snapshot.ProcessId);
            }
        }

        // A process id that is no longer running may come back as another process.
        seenWithMainWindow.IntersectWith(running);
    }

    /// <summary>
    /// Marks the processes that have exited as <see cref="DeviceState.Disconnected"/>, and removes the ones
    /// already shown as disconnected by the previous poll. A process id never comes back, so keeping them
    /// would only grow the list (and the poll) for as long as the application runs.
    /// </summary>
    private void MarkMissingAsDisconnected(HashSet<int> found)
    {
        for (var i = Processes.Count - 1; i >= 0; i--)
        {
            var process = Processes[i];
            if (found.Contains(process.ProcessId))
            {
                continue;
            }

            if (process.State is DeviceState.Disconnected)
            {
                Processes.RemoveAt(i);
            }
            else
            {
                process.State = DeviceState.Disconnected;
            }
        }
    }

    private void AddNewcomer(
        ProcessSnapshot snapshot,
        string? modulePath,
        RunningProcessInfo? stale)
    {
        var info = new RunningProcessInfo(
            processId: snapshot.ProcessId,
            processName: snapshot.ProcessName,
            mainWindowTitle: snapshot.MainWindowTitle,
            mainModulePath: modulePath)
        {
            State = DeviceState.Available,
        };

        Processes.Add(info);

        if (stale is not null)
        {
            RemoveStale(stale);
        }
    }

    /// <summary>
    /// Retires an entry whose id now belongs to something else. Called after the fresh entry has been added,
    /// so a picker that still has the stale entry selected sees it disconnect and leave - and does not
    /// auto-rebind to the newcomer just because it reuses the same id.
    /// </summary>
    private void RemoveStale(RunningProcessInfo stale)
    {
        stale.State = DeviceState.Disconnected;
        Processes.Remove(stale);
    }
}