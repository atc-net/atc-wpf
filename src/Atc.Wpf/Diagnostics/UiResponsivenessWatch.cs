namespace Atc.Wpf.Diagnostics;

/// <summary>
/// Tells, from outside the UI thread, when the UI thread hangs: a deadlock, a long synchronous call or a flood of
/// dispatcher work, which nothing on the hung thread itself can log. For apps that run unattended (a dashboard on a
/// screen, a kiosk, a camera wall).
/// </summary>
/// <remarks>
/// <para>A background thread posts an empty item to the dispatcher at <see cref="DispatcherPriority.Normal"/> every
/// <see cref="UiResponsivenessOptions.PingInterval"/> and waits for it to run. Input and rendering come before it, so
/// they count as busy; background work does not.</para>
/// <para>The callbacks in the options run on the watch's thread, never on the UI thread. The watch stops when the
/// dispatcher shuts down or the watch is disposed. It costs one thread and one dispatcher item per interval.</para>
/// </remarks>
/// <example>
/// <code>
/// var watch = new UiResponsivenessWatch(
///     Application.Current.Dispatcher,
///     new UiResponsivenessOptions
///     {
///         OnFrozen = elapsed => logger.LogWarning("UI thread not answering for {Elapsed}", elapsed),
///         OnStillFrozen = elapsed => logger.LogError("UI thread still not answering after {Elapsed}", elapsed),
///         OnRecovered = elapsed => logger.LogInformation("UI thread answered after {Elapsed}", elapsed),
///     });
/// watch.Start();
/// </code>
/// </example>
public sealed class UiResponsivenessWatch : IDisposable
{
    private static readonly TimeSpan JoinTimeout = TimeSpan.FromSeconds(2);

    private readonly Dispatcher dispatcher;
    private readonly TimeSpan pingInterval;
    private readonly TimeSpan frozenAfter;
    private readonly TimeSpan[] stillFrozenAfter;
    private readonly Action<TimeSpan>? onFrozen;
    private readonly Action<TimeSpan>? onStillFrozen;
    private readonly Action<TimeSpan>? onRecovered;
    private readonly TaskCompletionSource stopped = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly Lock syncLock = new();

    private Thread? thread;
    private long maxDelayTicks;
    private long pendingPingStarted;
    private bool isDisposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="UiResponsivenessWatch"/> class. Call <see cref="Start"/> to begin.
    /// </summary>
    /// <param name="dispatcher">The dispatcher of the UI thread to watch.</param>
    /// <param name="options">When to report a hang, and what to call; the values are read once, here.</param>
    public UiResponsivenessWatch(
        Dispatcher dispatcher,
        UiResponsivenessOptions options)
    {
        ArgumentNullException.ThrowIfNull(dispatcher);
        ArgumentNullException.ThrowIfNull(options);

        if (options.PingInterval <= TimeSpan.Zero ||
            options.FrozenAfter <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(options), "PingInterval and FrozenAfter must be longer than zero.");
        }

        this.dispatcher = dispatcher;
        pingInterval = options.PingInterval;
        frozenAfter = options.FrozenAfter;
        stillFrozenAfter = (options.StillFrozenAfter ?? [])
            .Where(x => x > options.FrozenAfter)
            .Order()
            .ToArray();
        onFrozen = options.OnFrozen;
        onStillFrozen = options.OnStillFrozen;
        onRecovered = options.OnRecovered;
    }

    /// <summary>
    /// Gets a value indicating whether the watch is running.
    /// </summary>
    public bool IsRunning
        => thread is { IsAlive: true };

    /// <summary>
    /// Starts the watch. Calling it again while it runs does nothing.
    /// </summary>
    /// <exception cref="ObjectDisposedException">The watch has been disposed.</exception>
    public void Start()
    {
        lock (syncLock)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            if (thread is not null ||
                dispatcher.HasShutdownStarted)
            {
                return;
            }

            dispatcher.ShutdownStarted += OnDispatcherShutdownStarted;

            thread = new Thread(Run)
            {
                IsBackground = true,
                Name = "UI responsiveness watch",
                Priority = ThreadPriority.AboveNormal,
            };
            thread.Start();
        }
    }

    /// <summary>
    /// Gets the longest time the UI thread took to answer since the last call (a hang that is still going on counts
    /// with its time so far), and starts over. For a status page or a periodic health log line.
    /// </summary>
    /// <returns>The longest wait, or <see cref="TimeSpan.Zero"/> when nothing was measured.</returns>
    public TimeSpan TakeMaxDelay()
    {
        var max = Interlocked.Exchange(ref maxDelayTicks, 0);

        var pending = Interlocked.Read(ref pendingPingStarted);
        if (pending != 0)
        {
            max = System.Math.Max(max, Stopwatch.GetElapsedTime(pending).Ticks);
        }

        return TimeSpan.FromTicks(max);
    }

    /// <summary>
    /// Stops the watch and waits (at most 2 seconds) for its thread to end.
    /// </summary>
    public void Dispose()
    {
        Thread? running;

        lock (syncLock)
        {
            if (isDisposed)
            {
                return;
            }

            isDisposed = true;
            running = thread;
        }

        dispatcher.ShutdownStarted -= OnDispatcherShutdownStarted;
        stopped.TrySetResult();

        if (running is not null &&
            running != Thread.CurrentThread)
        {
            running.Join(JoinTimeout);
        }
    }

    private void OnDispatcherShutdownStarted(
        object? sender,
        EventArgs e)
        => stopped.TrySetResult();

    private bool IsStopping
        => stopped.Task.IsCompleted ||
           dispatcher.HasShutdownStarted;

    private void Run()
    {
        while (!IsStopping)
        {
            if (!Ping())
            {
                return;
            }

            if (stopped.Task.Wait(pingInterval))
            {
                return;
            }
        }
    }

    /// <summary>
    /// Returns false when the watch must stop.
    /// </summary>
    private bool Ping()
    {
        var answered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var started = Stopwatch.GetTimestamp();
        Interlocked.Exchange(ref pendingPingStarted, started);

        try
        {
            _ = dispatcher.BeginInvoke(DispatcherPriority.Normal, () => answered.TrySetResult());
        }
        catch (InvalidOperationException)
        {
            // The dispatcher has shut down.
            return false;
        }

        var waitFor = new Task[] { answered.Task, stopped.Task };
        var isFrozen = false;
        var nextStillFrozen = 0;

        while (true)
        {
            Task.WaitAny(waitFor, NextWait(Stopwatch.GetElapsedTime(started), isFrozen, nextStillFrozen));
            var elapsed = Stopwatch.GetElapsedTime(started);

            if (answered.Task.IsCompleted)
            {
                Interlocked.Exchange(ref pendingPingStarted, 0);
                UpdateMaxDelay(elapsed);

                if (isFrozen)
                {
                    Report(onRecovered, elapsed, nameof(UiResponsivenessOptions.OnRecovered));
                }

                return true;
            }

            if (IsStopping)
            {
                Interlocked.Exchange(ref pendingPingStarted, 0);
                return false;
            }

            ReportHang(elapsed, ref isFrozen, ref nextStillFrozen);
        }
    }

    /// <summary>
    /// Wakes at the next report time, and at least every interval to notice a dispatcher shutdown.
    /// </summary>
    private TimeSpan NextWait(
        TimeSpan elapsed,
        bool isFrozen,
        int nextStillFrozen)
    {
        TimeSpan nextReport;

        if (!isFrozen)
        {
            nextReport = frozenAfter;
        }
        else if (nextStillFrozen < stillFrozenAfter.Length)
        {
            nextReport = stillFrozenAfter[nextStillFrozen];
        }
        else
        {
            return pingInterval;
        }

        var untilReport = nextReport - elapsed;
        if (untilReport <= TimeSpan.Zero)
        {
            return TimeSpan.Zero;
        }

        return untilReport < pingInterval
            ? untilReport
            : pingInterval;
    }

    private void ReportHang(
        TimeSpan elapsed,
        ref bool isFrozen,
        ref int nextStillFrozen)
    {
        if (!isFrozen)
        {
            if (elapsed >= frozenAfter)
            {
                isFrozen = true;
                Report(onFrozen, elapsed, nameof(UiResponsivenessOptions.OnFrozen));
            }

            return;
        }

        if (nextStillFrozen < stillFrozenAfter.Length &&
            elapsed >= stillFrozenAfter[nextStillFrozen])
        {
            nextStillFrozen++;
            Report(onStillFrozen, elapsed, nameof(UiResponsivenessOptions.OnStillFrozen));
        }
    }

    private void UpdateMaxDelay(TimeSpan delay)
    {
        var ticks = delay.Ticks;
        var current = Interlocked.Read(ref maxDelayTicks);

        while (ticks > current)
        {
            var seen = Interlocked.CompareExchange(ref maxDelayTicks, ticks, current);
            if (seen == current)
            {
                return;
            }

            current = seen;
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A failing callback must not stop the watch; it is traced.")]
    private static void Report(
        Action<TimeSpan>? callback,
        TimeSpan elapsed,
        string name)
    {
        if (callback is null)
        {
            return;
        }

        try
        {
            callback(elapsed);
        }
        catch (Exception ex)
        {
            Trace.TraceError($"{nameof(UiResponsivenessWatch)}: {name} threw an exception; the watch goes on. {ex}");
        }
    }
}