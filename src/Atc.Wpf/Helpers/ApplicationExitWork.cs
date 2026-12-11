namespace Atc.Wpf.Helpers;

/// <summary>
/// Runs asynchronous work when a WPF app exits, such as stopping a Generic Host, and waits for it within a time limit.
/// WPF ends the process as soon as the <see cref="Application.Exit"/> handlers return, so whatever follows the first
/// <c>await</c> in an <c>async void</c> Exit handler may never run.
/// </summary>
/// <remarks>
/// <para>
/// The work runs on a thread-pool thread while the Exit handler waits for it, at most the time limit; then the token is
/// cancelled and the exit goes on. Work whose continuations need the UI thread can't finish while the handler waits
/// there, and ends only at the limit: keep it off the UI thread. A failure is written to the trace, or handed to
/// <c>onFailure</c>; the exit goes on either way.
/// </para>
/// <para>
/// Exit handlers run in the order they were added, so work registered at start-up runs before handlers added later.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// protected override async void OnStartup(StartupEventArgs e)
/// {
///     base.OnStartup(e);
///     await host.StartAsync();
///     ApplicationExitWork.Register(this, async cancellationToken =>
///     {
///         await host.StopAsync(cancellationToken);
///         host.Dispose();
///     }, TimeSpan.FromSeconds(5));
///     new MainWindow().Show();
/// }
/// </code>
/// </example>
public static class ApplicationExitWork
{
    /// <summary>
    /// Runs the work when the application exits, and waits for it at most <paramref name="timeLimit"/>.
    /// </summary>
    /// <param name="application">The application.</param>
    /// <param name="work">The work; its token is cancelled at the time limit.</param>
    /// <param name="timeLimit">How long the exit waits for the work.</param>
    /// <param name="onFailure">Called with the work's failure, on a thread-pool thread; <see langword="null"/> writes it to the trace.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="timeLimit"/> isn't positive.</exception>
    public static void Register(
        Application application,
        Func<CancellationToken, Task> work,
        TimeSpan timeLimit,
        Action<Exception>? onFailure = null)
    {
        ArgumentNullException.ThrowIfNull(application);
        ArgumentNullException.ThrowIfNull(work);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(timeLimit, TimeSpan.Zero);

        application.Exit += (_, _) => RunAndWait(work, timeLimit, onFailure);
    }

    /// <summary>
    /// Runs the work on a thread-pool thread and waits for it at most the time limit.
    /// </summary>
    /// <param name="work">The work.</param>
    /// <param name="timeLimit">How long to wait.</param>
    /// <param name="onFailure">Called with the work's failure, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the work ended within the limit, failed or not.</returns>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "The exit goes on whatever the work does.")]
    [SuppressMessage("Usage", "VSTHRD002:Avoid problematic synchronous waits", Justification = "The process ends when the Exit handler returns: it has to wait.")]
    internal static bool RunAndWait(
        Func<CancellationToken, Task> work,
        TimeSpan timeLimit,
        Action<Exception>? onFailure)
    {
        using var cancellation = new CancellationTokenSource(timeLimit);

        var running = Task.Run(
            async () =>
            {
                try
                {
                    await work(cancellation.Token).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    Report(ex, onFailure);
                }
            },
            CancellationToken.None);

        try
        {
            return running.Wait(timeLimit);
        }
        finally
        {
            cancellation.Cancel();
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A failing report must not stop the exit.")]
    private static void Report(
        Exception exception,
        Action<Exception>? onFailure)
    {
        if (onFailure is null)
        {
            Trace.TraceWarning($"{nameof(ApplicationExitWork)}: the work at exit failed. {exception}");
            return;
        }

        try
        {
            onFailure(exception);
        }
        catch (Exception ex)
        {
            Trace.TraceWarning($"{nameof(ApplicationExitWork)}: the failure handler failed. {ex.Message}");
        }
    }
}