namespace Atc.Wpf.Hardware.Services.Internal;

/// <summary>
/// Chooses the dispatcher a device service hands its changes to.
/// </summary>
internal static class UiDispatcher
{
    /// <summary>
    /// Gets the dispatcher of the calling thread when it is a UI (STA) thread with one (a picker made on a UI thread
    /// of its own), else the application's, else a new one for the calling thread. A thread-pool thread can have a
    /// dispatcher that never runs (made by any dispatcher object made there), so its dispatcher is not used.
    /// </summary>
    /// <param name="applicationDispatcher">The application's dispatcher, or <see langword="null"/> without an application.</param>
    /// <returns>The dispatcher to hand the changes to.</returns>
    public static Dispatcher ForCurrentThread(Dispatcher? applicationDispatcher)
    {
        var thread = Thread.CurrentThread;
        var threadDispatcher = thread.GetApartmentState() == ApartmentState.STA
            ? Dispatcher.FromThread(thread)
            : null;

        return threadDispatcher
               ?? applicationDispatcher
               ?? Dispatcher.CurrentDispatcher;
    }

    /// <summary>
    /// Gets the dispatcher of the calling UI (STA) thread when it has one, else the current application's.
    /// </summary>
    /// <returns>The dispatcher to hand the changes to.</returns>
    public static Dispatcher ForCurrentThread()
        => ForCurrentThread(Application.Current?.Dispatcher);
}