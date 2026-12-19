namespace Atc.Wpf.Testing;

/// <summary>
/// Records what WPF data binding writes to its trace while it lives: the "System.Windows.Data Error: NN" lines that
/// are otherwise only seen in a debugger. By default only the messages of the thread that started it, so tests that
/// run at the same time on other threads do not show up.
/// </summary>
/// <example>
/// <code>
/// using var capture = BindingTraceCapture.Start();
/// using var host = OffScreenHost.Show(new MyView { DataContext = viewModel });
/// capture.ThrowIfAny();
/// </code>
/// </example>
public sealed class BindingTraceCapture : TraceListener
{
    private readonly int? threadId;
    private readonly List<BindingTraceEvent> events = [];
    private bool isDisposed;

    private BindingTraceCapture(bool allThreads)
    {
        threadId = allThreads ? null : Environment.CurrentManagedThreadId;
        TraceSwitchUse.Add(this);
    }

    /// <summary>
    /// Gets what was recorded so far.
    /// </summary>
    public IReadOnlyList<BindingTraceEvent> Events
    {
        get
        {
            lock (events)
            {
                return events.ToArray();
            }
        }
    }

    /// <summary>
    /// Starts recording.
    /// </summary>
    /// <param name="allThreads">Whether to record the messages of every thread, not only of this one.</param>
    /// <returns>The capture; dispose it to stop.</returns>
    public static BindingTraceCapture Start(bool allThreads = false)
        => new(allThreads);

    /// <summary>
    /// Throws when anything was recorded, with every message.
    /// </summary>
    /// <exception cref="InvalidOperationException">Something was recorded.</exception>
    public void ThrowIfAny()
    {
        var recorded = Events;

        if (recorded.Count > 0)
        {
            throw new InvalidOperationException(
                $"{recorded.Count} binding message(s):{Environment.NewLine}" +
                string.Join(Environment.NewLine, recorded.Select(x => $"{x.Id}: {x.Message}")));
        }
    }

    /// <inheritdoc />
    public override void TraceEvent(
        TraceEventCache? eventCache,
        string source,
        TraceEventType eventType,
        int id,
        string? message)
        => Record(id, message ?? string.Empty);

    /// <inheritdoc />
    public override void TraceEvent(
        TraceEventCache? eventCache,
        string source,
        TraceEventType eventType,
        int id,
        [StringSyntax(StringSyntaxAttribute.CompositeFormat)] string? format,
        params object?[]? args)
    {
        var message = format is null
            ? string.Empty
            : args is null || args.Length == 0
                ? format
                : string.Format(CultureInfo.InvariantCulture, format, args);
        Record(id, message);
    }

    /// <inheritdoc />
    public override void Write(string? message)
    {
        // Only TraceEvent carries the message number; the header lines written around it are not needed.
    }

    /// <inheritdoc />
    public override void WriteLine(string? message)
    {
        // See Write.
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing && !isDisposed)
        {
            isDisposed = true;
            TraceSwitchUse.Remove(this);
        }

        base.Dispose(disposing);
    }

    private void Record(
        int id,
        string message)
    {
        if (threadId is { } only && only != Environment.CurrentManagedThreadId)
        {
            return;
        }

        lock (events)
        {
            events.Add(new BindingTraceEvent(id, message));
        }
    }

    /// <summary>
    /// The data binding trace is the same for the whole process, and captures in tests that run at the same time come
    /// and go in any order: the first one turns the warnings on, the last one puts the level back.
    /// </summary>
    private static class TraceSwitchUse
    {
        private static readonly Lock SyncLock = new();
        private static int activeCount;
        private static bool isRefreshed;
        private static SourceLevels originalLevel;

        public static void Add(TraceListener listener)
        {
            lock (SyncLock)
            {
                // WPF only traces data binding when a debugger is attached, the registry asks for it, or the trace
                // sources have been refreshed; once per process is enough.
                if (!isRefreshed)
                {
                    PresentationTraceSources.Refresh();
                    isRefreshed = true;
                }

                var source = PresentationTraceSources.DataBindingSource;

                if (activeCount == 0)
                {
                    originalLevel = source.Switch.Level;
                    source.Switch.Level = originalLevel | SourceLevels.Warning;
                }

                activeCount++;
                source.Listeners.Add(listener);
            }
        }

        public static void Remove(TraceListener listener)
        {
            lock (SyncLock)
            {
                var source = PresentationTraceSources.DataBindingSource;
                source.Listeners.Remove(listener);
                activeCount--;

                if (activeCount == 0)
                {
                    source.Switch.Level = originalLevel;
                }
            }
        }
    }
}