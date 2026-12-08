namespace Atc.Wpf.Components.Dialogs;

/// <summary>
/// Where an unhandled exception came from.
/// </summary>
public enum UnhandledExceptionSource
{
    /// <summary>
    /// The UI thread (<see cref="System.Windows.Threading.Dispatcher.UnhandledException"/>): the app can go on.
    /// </summary>
    UiThread,

    /// <summary>
    /// Another thread (<see cref="AppDomain.UnhandledException"/>): the process ends whatever is done.
    /// </summary>
    OtherThread,

    /// <summary>
    /// A task that failed and was never awaited (<see cref="TaskScheduler.UnobservedTaskException"/>): it does not end
    /// the app.
    /// </summary>
    UnobservedTask,
}