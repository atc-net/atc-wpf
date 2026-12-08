namespace Atc.Wpf.Components.Dialogs;

/// <summary>
/// How <see cref="UnhandledExceptions.Install"/> handles unhandled exceptions. The handlers read the options each time,
/// so a change after the call takes effect at the next exception.
/// </summary>
public sealed class UnhandledExceptionOptions
{
    /// <summary>
    /// Gets or sets the title of the <see cref="ExceptionDialog"/> and of the reports; the entry assembly's name when
    /// <see langword="null"/>.
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Gets or sets the title of the message box and the report when the process ends (an exception on another
    /// thread); <see cref="Title"/> when <see langword="null"/>.
    /// </summary>
    public string? CrashTitle { get; set; }

    /// <summary>
    /// Gets or sets the folder the reports are written to; <see cref="ExceptionReport.GetDefaultFolder"/>
    /// (<c>%LOCALAPPDATA%\&lt;app&gt;\Crashes</c>) when <see langword="null"/>.
    /// </summary>
    public string? CrashFolder { get; set; }

    /// <summary>
    /// Gets or sets the action that logs an exception. It is called first, before anything is shown, and must be
    /// synchronous: after an exception on another thread the process ends when the handlers return, so flush the log
    /// in it. An exception it throws is ignored.
    /// </summary>
    public Action<Exception, UnhandledExceptionSource>? Log { get; set; }

    /// <summary>
    /// Gets or sets a test for exceptions to leave alone (neither logged, shown nor counted), besides the known
    /// harmless WPF binding error (<see cref="ExceptionReport.IsKnownHarmlessWpfBindingError"/>). It applies to the UI
    /// thread and to unobserved tasks (whose <see cref="AggregateException"/> is left alone when each of its exceptions
    /// is); an exception on another thread ends the process and is always logged.
    /// </summary>
    public Func<Exception, bool>? Ignore { get; set; }

    /// <summary>
    /// Gets or sets what happens after an exception on the UI thread has been logged. The default is
    /// <see cref="UiExceptionPolicy.ShowAndShutdown"/>.
    /// </summary>
    public UiExceptionPolicy UiThreadPolicy { get; set; } = UiExceptionPolicy.ShowAndShutdown;

    /// <summary>
    /// Gets or sets the action that tells about an exception on the UI thread with
    /// <see cref="UiExceptionPolicy.NotifyAndContinue"/>, such as a toast or a status bar text. Called on the UI thread;
    /// an exception it throws is ignored.
    /// </summary>
    public Action<Exception>? Notify { get; set; }

    /// <summary>
    /// Gets or sets a test for whether the app has started (such as <c>() =&gt; MainWindow is MainWindow</c>). While it
    /// returns <see langword="false"/>, an exception on the UI thread is fatal whatever the policy: it is shown, then the
    /// app shuts down, as the start-up failed. <see langword="null"/>: the app is taken to have started.
    /// </summary>
    public Func<bool>? IsStarted { get; set; }

    /// <summary>
    /// Gets or sets the most UI-thread errors the app takes within a time; <see langword="null"/> (the default) for no
    /// limit. Only the errors that are not ignored count.
    /// </summary>
    public UiErrorStormLimit? StormLimit { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether an exception on another thread, which ends the process, is shown in the
    /// native message box (<see cref="ExceptionReport.ShowMessageBox(Exception, string, string?)"/>). The default is
    /// <see langword="true"/>. Set it to <see langword="false"/> for an app that Windows starts again
    /// (<c>ApplicationRestart.Register</c>) without waiting for someone to click OK. The report is written either way.
    /// </summary>
    public bool ShowReportOnCrash { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether a logged unobserved task exception is marked as observed. The default is
    /// <see langword="true"/>.
    /// </summary>
    public bool ObserveTaskExceptions { get; set; } = true;
}