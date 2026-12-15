namespace Atc.Wpf.Components.Dialogs;

/// <summary>
/// The handlers <see cref="UnhandledExceptions.Install"/> hooks up; the Handle methods are called directly in tests.
/// </summary>
internal sealed class UnhandledExceptionHandler : IDisposable
{
    internal const int ShutdownExitCode = -1;

    private readonly UnhandledExceptionOptions options;
    private readonly Dispatcher dispatcher;
    private readonly Action<int> shutdown;
    private readonly Queue<DateTime> recentUiErrors = new();
    private bool isShowingDialog;
    private bool isStormReported;
    private int isDisposed;

    internal UnhandledExceptionHandler(
        UnhandledExceptionOptions options,
        Dispatcher dispatcher,
        Action<int> shutdown)
    {
        if (options.StormLimit is { } limit &&
            (limit.OnExceeded is null || limit.MaxErrors < 0 || limit.Window <= TimeSpan.Zero))
        {
            throw new ArgumentException("A storm limit needs a count of 0 or more, a positive time and an action.", nameof(options));
        }

        this.options = options;
        this.dispatcher = dispatcher;
        this.shutdown = shutdown;
    }

    /// <summary>
    /// Gets or sets the action that shows the themed dialog (exception, title, folder); replaced in tests.
    /// </summary>
    internal Action<Exception, string, string?> ShowDialog { get; set; } = ExceptionDialog.Show;

    /// <summary>
    /// Gets or sets the action that shows the native message box (exception, title, folder); replaced in tests.
    /// </summary>
    internal Action<Exception, string, string?> ShowMessageBox { get; set; }
        = (exception, title, folder) => ExceptionReport.ShowMessageBox(exception, title, folder);

    /// <summary>
    /// Gets or sets the clock of the storm limit; replaced in tests.
    /// </summary>
    internal Func<DateTime> UtcNow { get; set; } = static () => DateTime.UtcNow;

    private string Title
        => options.Title
           ?? System.Reflection.Assembly.GetEntryAssembly()?.GetName().Name
           ?? AppDomain.CurrentDomain.FriendlyName;

    internal void Hook()
    {
        dispatcher.UnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += OnCurrentDomainUnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref isDisposed, 1) != 0)
        {
            return;
        }

        dispatcher.UnhandledException -= OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException -= OnCurrentDomainUnhandledException;
        TaskScheduler.UnobservedTaskException -= OnUnobservedTaskException;
    }

    /// <summary>
    /// Handles an exception on the UI thread.
    /// </summary>
    /// <returns><see langword="true"/>: the exception is handled, and the app goes on unless the policy shut it down.</returns>
    internal bool HandleUiException(Exception exception)
    {
        if (IsIgnored(exception))
        {
            return true;
        }

        Log(exception, UnhandledExceptionSource.UiThread);

        if (IsStormLimitExceeded())
        {
            return true;
        }

        var policy = IsStarted()
            ? options.UiThreadPolicy
            : UiExceptionPolicy.ShowAndShutdown;

        switch (policy)
        {
            case UiExceptionPolicy.NotifyAndContinue:
                Run(() => options.Notify?.Invoke(exception));
                break;
            case UiExceptionPolicy.ShowAndContinue:
                _ = TryShowDialog(exception);
                break;
            default:
                // While a dialog is open the error is only logged: the open one shuts the app down when it is closed.
                if (TryShowDialog(exception))
                {
                    shutdown(ShutdownExitCode);
                }

                break;
        }

        return true;
    }

    /// <summary>
    /// Handles an exception on another thread: the process ends when this returns.
    /// </summary>
    internal void HandleCrash(Exception exception)
    {
        Log(exception, UnhandledExceptionSource.OtherThread);

        var title = options.CrashTitle ?? Title;

        if (options.ShowReportOnCrash)
        {
            Run(() => ShowMessageBox(exception, title, options.CrashFolder));
        }
        else
        {
            _ = ExceptionReport.TryWriteToFile(ExceptionReport.CreateText(exception, title), options.CrashFolder);
        }
    }

    /// <summary>
    /// Handles a task exception nobody observed.
    /// </summary>
    /// <returns><see langword="true"/> when the exception is to be marked as observed.</returns>
    internal bool HandleUnobservedTaskException(AggregateException exception)
    {
        if (IsIgnored(exception))
        {
            return true;
        }

        Log(exception, UnhandledExceptionSource.UnobservedTask);
        return options.ObserveTaskExceptions;
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A failing callback must not hide the exception being handled.")]
    private static void Run(Action action)
    {
        try
        {
            action();
        }
        catch (Exception)
        {
            // The exception being handled is logged already.
        }
    }

    private void OnDispatcherUnhandledException(
        object sender,
        DispatcherUnhandledExceptionEventArgs e)
    {
        if (e.Handled)
        {
            return;
        }

        e.Handled = HandleUiException(e.Exception);
    }

    private void OnCurrentDomainUnhandledException(
        object sender,
        UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception exception)
        {
            HandleCrash(exception);
        }
    }

    private void OnUnobservedTaskException(
        object? sender,
        UnobservedTaskExceptionEventArgs e)
    {
        if (HandleUnobservedTaskException(e.Exception))
        {
            e.SetObserved();
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A failing test is taken as started, so a broken callback does not end the app.")]
    private bool IsStarted()
    {
        try
        {
            return options.IsStarted?.Invoke() ?? true;
        }
        catch (Exception)
        {
            return true;
        }
    }

    /// <summary>
    /// A task's exceptions come in an AggregateException: it is ignored when each of them is.
    /// </summary>
    private bool IsIgnored(Exception exception)
        => IsIgnoredItself(exception) ||
           (exception is AggregateException aggregate &&
            aggregate.Flatten().InnerExceptions is { Count: > 0 } inner &&
            inner.All(IsIgnoredItself));

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A failing test does not ignore the exception.")]
    private bool IsIgnoredItself(Exception exception)
    {
        if (ExceptionReport.IsKnownHarmlessWpfBindingError(exception))
        {
            return true;
        }

        try
        {
            return options.Ignore?.Invoke(exception) ?? false;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private void Log(
        Exception exception,
        UnhandledExceptionSource source)
        => Run(() => options.Log?.Invoke(exception, source));

    private bool IsStormLimitExceeded()
    {
        if (options.StormLimit is not { } limit)
        {
            return false;
        }

        var now = UtcNow();
        recentUiErrors.Enqueue(now);

        while (recentUiErrors.Count > 0 && now - recentUiErrors.Peek() > limit.Window)
        {
            _ = recentUiErrors.Dequeue();
        }

        if (isStormReported || recentUiErrors.Count <= limit.MaxErrors)
        {
            return false;
        }

        isStormReported = true;
        Run(limit.OnExceeded);
        return true;
    }

    private bool TryShowDialog(Exception exception)
    {
        if (isShowingDialog)
        {
            return false;
        }

        isShowingDialog = true;

        try
        {
            Run(() => ShowDialog(exception, Title, options.CrashFolder));
        }
        finally
        {
            isShowingDialog = false;
        }

        return true;
    }
}