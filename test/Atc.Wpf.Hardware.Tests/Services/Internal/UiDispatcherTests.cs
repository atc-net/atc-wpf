namespace Atc.Wpf.Hardware.Tests.Services.Internal;

/// <summary>
/// A device service hands its changes to the UI thread it was made on: a picker in a window with a UI thread of
/// its own must not get its list changed on the application's main thread.
/// </summary>
public sealed class UiDispatcherTests
{
    private static readonly TimeSpan JoinTimeout = TimeSpan.FromSeconds(10);

    [Fact]
    public void ForCurrentThread_OnAUiThreadOfItsOwn_IsThatThreadsDispatcher_NotTheApplications()
    {
        var application = Dispatcher.CurrentDispatcher;
        Dispatcher? own = null;
        Dispatcher? resolved = null;

        RunOnStaThread(() =>
        {
            own = Dispatcher.CurrentDispatcher;
            resolved = UiDispatcher.ForCurrentThread(application);
            own.InvokeShutdown();
        });

        Assert.NotNull(own);
        Assert.Same(own, resolved);
    }

    [Fact]
    public void ForCurrentThread_OnAThreadWithoutADispatcher_IsTheApplications()
    {
        var application = Dispatcher.CurrentDispatcher;
        Dispatcher? resolved = null;

        RunOnStaThread(() => resolved = UiDispatcher.ForCurrentThread(application));

        Assert.Same(application, resolved);
    }

    [Fact]
    public void ForCurrentThread_WithoutAnApplication_IsANewDispatcherForThisThread()
    {
        Dispatcher? resolved = null;
        Thread? thread = null;

        RunOnStaThread(() =>
        {
            thread = Thread.CurrentThread;
            resolved = UiDispatcher.ForCurrentThread(applicationDispatcher: null);
            resolved.InvokeShutdown();
        });

        Assert.Same(thread, resolved!.Thread);
    }

    /// <summary>
    /// A pool thread that once made a dispatcher object has a dispatcher that never runs: changes posted to it would
    /// never arrive, so a service made there uses the application's.
    /// </summary>
    [Fact]
    public void ForCurrentThread_OnAnMtaThreadWithADispatcher_IsTheApplications()
    {
        var application = Dispatcher.CurrentDispatcher;
        Dispatcher? resolved = null;

        RunOnThread(
            ApartmentState.MTA,
            () =>
            {
                var notRunning = Dispatcher.CurrentDispatcher;
                resolved = UiDispatcher.ForCurrentThread(application);
                notRunning.InvokeShutdown();
            });

        Assert.Same(application, resolved);
    }

    private static void RunOnStaThread(Action action)
        => RunOnThread(ApartmentState.STA, action);

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Any failure on the thread is reported to the test.")]
    private static void RunOnThread(
        ApartmentState apartmentState,
        Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                failure = ex;
            }
        })
        {
            IsBackground = true,
        };
        thread.SetApartmentState(apartmentState);
        thread.Start();

        Assert.True(thread.Join(JoinTimeout));
        Assert.Null(failure);
    }
}