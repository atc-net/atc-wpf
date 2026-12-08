namespace Atc.Wpf.Components.Dialogs;

/// <summary>
/// Handles the unhandled exceptions of an app with one call: those on the UI thread, on other threads and in tasks
/// nobody awaited, logged first, then shown, told about or ended as the options say.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item><description>The UI thread: the known harmless binding error and <see cref="UnhandledExceptionOptions.Ignore"/> are left alone. Otherwise the exception is logged, counted against the <see cref="UnhandledExceptionOptions.StormLimit"/>, and handled by the <see cref="UnhandledExceptionOptions.UiThreadPolicy"/> (fatal while <see cref="UnhandledExceptionOptions.IsStarted"/> says no). One <see cref="ExceptionDialog"/> at a time: an error while it is open is logged and counted, not shown.</description></item>
/// <item><description>Another thread: the process ends whatever is done. The exception is logged, the report written to the <see cref="UnhandledExceptionOptions.CrashFolder"/>, and shown in the native message box when <see cref="UnhandledExceptionOptions.ShowReportOnCrash"/>.</description></item>
/// <item><description>An unobserved task: logged, and marked as observed (<see cref="UnhandledExceptionOptions.ObserveTaskExceptions"/>).</description></item>
/// </list>
/// An exception on the UI thread that a handler of <see cref="Application.DispatcherUnhandledException"/> already
/// handled is left alone.
/// </remarks>
public static class UnhandledExceptions
{
    /// <summary>
    /// Starts handling the unhandled exceptions of the app. Call it at the start of <c>OnStartup</c>.
    /// </summary>
    /// <param name="application">The app.</param>
    /// <param name="options">The options; the defaults when <see langword="null"/>.</param>
    /// <returns>An object whose <see cref="IDisposable.Dispose"/> stops handling them.</returns>
    /// <exception cref="ArgumentException">The <see cref="UnhandledExceptionOptions.StormLimit"/> has a negative count, a time that is not positive or no action.</exception>
    public static IDisposable Install(
        Application application,
        UnhandledExceptionOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(application);

        var handler = new UnhandledExceptionHandler(
            options ?? new UnhandledExceptionOptions(),
            application.Dispatcher,
            application.Shutdown);

        handler.Hook();
        return handler;
    }
}