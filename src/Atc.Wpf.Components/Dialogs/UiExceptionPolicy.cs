namespace Atc.Wpf.Components.Dialogs;

/// <summary>
/// What happens after an unhandled exception on the UI thread has been logged.
/// </summary>
public enum UiExceptionPolicy
{
    /// <summary>
    /// Show the exception in the <see cref="ExceptionDialog"/>, then shut the app down. The default: right for a tool
    /// that someone is sitting at.
    /// </summary>
    ShowAndShutdown,

    /// <summary>
    /// Show the exception in the <see cref="ExceptionDialog"/>, and go on when it is closed.
    /// </summary>
    ShowAndContinue,

    /// <summary>
    /// Tell about it with <see cref="UnhandledExceptionOptions.Notify"/> (a toast, a status bar text) and go on, without
    /// waiting for anyone: right for an app that runs unattended.
    /// </summary>
    NotifyAndContinue,
}