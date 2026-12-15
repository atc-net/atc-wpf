namespace Atc.Wpf.Testing;

/// <summary>
/// The process's one <see cref="Application"/>, on a thread of its own that lives as long as the test run, for tests of
/// an app's own windows: a window whose XAML takes <c>StaticResource</c>s from <c>App.xaml</c> while it is built needs
/// them (and the theme) in <see cref="Application.Resources"/> first. Run such a test in <see cref="Run(Action)"/> and
/// show the window with <see cref="OffScreenHost.ShowWindow"/>.
/// </summary>
/// <remarks>
/// A process has one <see cref="Application"/>, for good, and what it holds belongs to the thread that made it, so the
/// tests that use it run on that thread, one at a time; tests on other threads wait for their turn. Views shown the
/// usual way (<see cref="OffScreenHost.Show"/>) can still run on other threads at the same time: their window's own
/// theme comes first, and what it lacks is looked up in <see cref="Application.Resources"/>. Use it only in a test
/// project that needs it, and make no other <see cref="Application"/>.
/// <para>
/// <see cref="Application.MainWindow"/> is a window of the kit's own that is never shown, so the app's windows the
/// tests show and close are never the main window: a main window view model that shuts the app down when its main
/// window closes leaves the application to the next test.
/// </para>
/// </remarks>
public static class OffScreenApplication
{
    private static readonly Lock Gate = new();

    /// <summary>
    /// How long the end of a test's run waits for the work it left queued: a view that animates for ever never lets
    /// the queue empty, so the wait has a limit.
    /// </summary>
    private static readonly TimeSpan LeftWorkLimit = TimeSpan.FromSeconds(2);

    /// <summary>
    /// How long the shutdown of a stuck application's dispatcher gets to end a body that waits in a dispatcher frame
    /// before the turn is given back.
    /// </summary>
    private static readonly TimeSpan StuckShutdownWait = TimeSpan.FromSeconds(2);
    private static readonly SemaphoreSlim Turn = new(1, 1);
    private static Func<Application>? factory;
    private static Dispatcher? dispatcher;
    private static ExceptionDispatchInfo? unhandled;
    private static ResourceDictionary? theme;
    private static volatile bool isShutDown;

    /// <summary>
    /// What holds the application's thread for good (a body that ran past the time limit), or null.
    /// </summary>
    private static volatile string? stuck;

    /// <summary>
    /// The test whose body ran last, for the message when work it left holds the thread.
    /// </summary>
    private static string? lastBody;

    /// <summary>
    /// Gets a value indicating whether the application has been made.
    /// </summary>
    public static bool IsStarted
    {
        get
        {
            lock (Gate)
            {
                return dispatcher is not null;
            }
        }
    }

    /// <summary>
    /// Sets how the application is made, such as the app's own <c>App</c> with its <c>App.xaml</c>
    /// (<c>() =&gt; { var app = new App(); app.InitializeComponent(); return app; }</c>); a plain
    /// <see cref="Application"/> when it is not set. It is made once, on its thread, by the first
    /// <see cref="Run(Action)"/>, with <see cref="ShutdownMode.OnExplicitShutdown"/>.
    /// </summary>
    /// <param name="create">Makes the application.</param>
    /// <exception cref="InvalidOperationException">Another way to make it was set, or it has been made another way.</exception>
    public static void Configure(Func<Application> create)
    {
        ArgumentNullException.ThrowIfNull(create);

        lock (Gate)
        {
            if (factory is not null && !factory.Equals(create))
            {
                throw new InvalidOperationException("The application is made one way for the whole test run: OffScreenApplication.Configure was called with another way to make it.");
            }

            if (factory is null && dispatcher is not null)
            {
                throw new InvalidOperationException("The application has been made already: call OffScreenApplication.Configure before the first OffScreenApplication.Run.");
            }

            factory = create;
        }
    }

    /// <summary>
    /// Runs a test's code on the application's thread, after the tests that came first; a failure comes back as
    /// itself, with its own stack trace, and so does a failure in work the code left to the dispatcher.
    /// </summary>
    /// <param name="action">The test's code.</param>
    public static void Run(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);

        Run<object?>(() =>
        {
            action();
            return null;
        });
    }

    /// <summary>
    /// Runs a test's code on the application's thread, after the tests that came first, and gives back its result; a
    /// failure comes back as itself, with its own stack trace, and so does a failure in work the code left to the
    /// dispatcher: the run waits a moment (up to two seconds) for that work before it ends. The thread's culture and UI
    /// culture are put back afterwards, so a culture the code set (<see cref="OffScreenHost.ShowWindow"/> does) stays
    /// with this test.
    /// </summary>
    /// <typeparam name="T">The result's type.</typeparam>
    /// <param name="function">The test's code.</param>
    /// <returns>The result.</returns>
    /// <exception cref="InvalidOperationException">
    /// The process already has an <see cref="Application"/> made elsewhere, a test before this one shut the
    /// application down, or the application is stuck: a body before this one, or work it left to the application's
    /// thread, ran longer than <see cref="StaRunner.BodyTimeLimit"/>. The message names that body.
    /// </exception>
    /// <exception cref="TimeoutException">
    /// The test's turn didn't come within ten minutes: it takes turns with every other test body, those of
    /// <see cref="StaRunner"/> too (see <see cref="StaRunner.RunsOneAtATime"/>), and two bodies wait for each other.
    /// Or the body, or work it left to the application's thread, ran longer than <see cref="StaRunner.BodyTimeLimit"/>:
    /// the application's thread can't be left behind, so its dispatcher is shut down, the turn is given back and every
    /// later run fails at once with an <see cref="InvalidOperationException"/> that names the body.
    /// </exception>
    public static T Run<T>(Func<T> function)
    {
        ArgumentNullException.ThrowIfNull(function);

        ThrowIfStuck();
        var applicationDispatcher = EnsureStarted();

        if (applicationDispatcher.CheckAccess())
        {
            return function();
        }

        // The turn every WPF test body takes first, then the application's own: in this order everywhere.
        var caller = WpfTestTurn.DescribeCaller();
        var tookTestTurn = WpfTestTurn.Take(caller);
        Turn.Wait();

        try
        {
            // A body that hung while this test waited for its turn holds the thread for good: fail at once.
            ThrowIfStuck();
            var limit = StaRunner.BodyTimeLimit;

            // Work the tests before left runs first, such as an application shutdown one of them asked for.
            WaitWithin(
                applicationDispatcher,
                applicationDispatcher.InvokeAsync(static () => { }, DispatcherPriority.Normal),
                limit,
                $"work the test body of {lastBody ?? "an earlier test"} left to the application's thread");
            ThrowIfShutDown(applicationDispatcher);
            ForgetEarlierFailure();
            lastBody = caller;

            var (result, failure, cultures) = RunBody(applicationDispatcher, function, limit, caller);
            failure ??= EndRun(applicationDispatcher, cultures, limit, caller);
            failure?.Throw();
            return result;
        }
        finally
        {
            Turn.Release();

            if (tookTestTurn)
            {
                WpfTestTurn.Release();
            }
        }
    }

    /// <summary>
    /// Puts a theme in the application's resources, first, where it takes the place of the theme put there before.
    /// </summary>
    /// <param name="application">The application, on its thread.</param>
    /// <param name="resources">The theme.</param>
    internal static void UseTheme(
        Application application,
        ResourceDictionary resources)
    {
        if (theme is not null)
        {
            application.Resources.MergedDictionaries.Remove(theme);
        }

        application.Resources.MergedDictionaries.Insert(0, resources);
        theme = resources;
    }

    private static Dispatcher EnsureStarted()
    {
        lock (Gate)
        {
            if (dispatcher is not null)
            {
                return dispatcher;
            }

            WpfStaticInitialization.EnsureInitialized();

            if (Application.Current is { } other)
            {
                throw new InvalidOperationException(
                    $"The process already has an Application, made on '{other.Dispatcher.Thread.Name}' " +
                    $"(managed thread {other.Dispatcher.Thread.ManagedThreadId.ToString(CultureInfo.InvariantCulture)}); " +
                    "there is one per process, for good. Let OffScreenApplication make it (OffScreenApplication.Configure " +
                    "with the app's own), and make no other.");
            }

            dispatcher = Start(factory ?? (() => new Application()));
            return dispatcher;
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Any failure to make the application is given back to the test that asked for it.")]
    private static Dispatcher Start(Func<Application> create)
    {
        var ready = new TaskCompletionSource<Dispatcher>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                var application = create();
                application.ShutdownMode = ShutdownMode.OnExplicitShutdown;

                // WPF makes the first window made on this thread the main window, and an app's main window view model
                // shuts the app down when its main window closes: a window of the kit's own, never shown, is the main
                // window instead, so the app's windows the tests show and close are never it.
                application.MainWindow = new Window
                {
                    Title = "Atc.Wpf.Testing main window",
                    ShowInTaskbar = false,
                    ShowActivated = false,
                    WindowStyle = WindowStyle.None,
                };
                application.Exit += (_, _) => isShutDown = true;
                Dispatcher.CurrentDispatcher.UnhandledException += OnUnhandledException;
                ready.SetResult(Dispatcher.CurrentDispatcher);
            }
            catch (Exception ex)
            {
                ready.SetException(ex);
                return;
            }

            Dispatcher.Run();
        })
        {
            IsBackground = true,
            Name = "Atc.Wpf.Testing OffScreenApplication",
        };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();

        var started = ready.Task.GetAwaiter().GetResult();
        AppDomain.CurrentDomain.ProcessExit += (_, _) => started.BeginInvokeShutdown(DispatcherPriority.Send);
        return started;
    }

    private static void ThrowIfShutDown(Dispatcher applicationDispatcher)
    {
        if (!isShutDown && !applicationDispatcher.HasShutdownStarted)
        {
            return;
        }

        throw new InvalidOperationException(
            "A test before this one shut the off-screen application down, and a process has one Application, for good: " +
            "something called Application.Shutdown, such as a main window's view model that shuts the app down in its " +
            "OnClosing (MainWindowViewModelBase does) when OffScreenHost closed the window. Run the tests of such a " +
            "window in a process each, or keep its closing from shutting the app down in tests.");
    }

    /// <summary>
    /// Runs the test's code on the application's thread, within the body time limit, and gives back its result, its
    /// failure and the cultures the thread had before it.
    /// </summary>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Any failure of the test's code is the test's, given back to it.")]
    private static (T Result, ExceptionDispatchInfo? Failure, (CultureInfo Culture, CultureInfo UiCulture) Found) RunBody<T>(
        Dispatcher applicationDispatcher,
        Func<T> function,
        TimeSpan limit,
        string caller)
    {
        T result = default!;
        ExceptionDispatchInfo? failure = null;
        var body = applicationDispatcher.InvokeAsync(
            () =>
            {
                var found = (Thread.CurrentThread.CurrentCulture, Thread.CurrentThread.CurrentUICulture);
                var wasInside = WpfTestTurn.Enter();

                try
                {
                    result = function();
                }
                catch (Exception ex)
                {
                    failure = ExceptionDispatchInfo.Capture(ex);
                }
                finally
                {
                    WpfTestTurn.Leave(wasInside);
                }

                return found;
            },
            DispatcherPriority.Send);

        WaitWithin(applicationDispatcher, body, limit, $"the test body of {caller}");

        if (body.Status != DispatcherOperationStatus.Completed)
        {
            // Dropped before it ran: the application was shut down meanwhile.
            ThrowIfShutDown(applicationDispatcher);
            throw new InvalidOperationException("The off-screen application's thread dropped the test body before it ran.");
        }

        return (result, failure, body.Result);
    }

    private static void ThrowIfStuck()
    {
        if (stuck is not { } holder)
        {
            return;
        }

        throw new InvalidOperationException(
            $"The off-screen application is stuck: {holder} did not end within the body time limit " +
            $"(StaRunner.{nameof(StaRunner.BodyTimeLimit)}). A process has one Application, for good, and its thread " +
            "can't be left behind, so every OffScreenApplication test after it fails at once instead of waiting. Look " +
            "for a wait that never ends there, or raise the limit for a body that takes longer.");
    }

    /// <summary>
    /// Waits for work on the application's thread for the body time limit. Past it, the thread is held for good: the
    /// application is marked stuck by what holds it, its dispatcher is shut down so the work queued behind never runs
    /// beside the tests that go on (a body that waits in a dispatcher frame ends that way), and the test fails; the caller
    /// gives the turn back.
    /// </summary>
    private static void WaitWithin(
        Dispatcher applicationDispatcher,
        DispatcherOperation operation,
        TimeSpan limit,
        string holder)
    {
        if (operation.Wait(limit) is DispatcherOperationStatus.Completed or DispatcherOperationStatus.Aborted)
        {
            return;
        }

        stuck = holder;
        applicationDispatcher.BeginInvokeShutdown(DispatcherPriority.Send);
        applicationDispatcher.Thread.Join(StuckShutdownWait);

        throw new TimeoutException(
            $"The off-screen application's thread is held: {holder} did not end within {limit} " +
            $"(StaRunner.{nameof(StaRunner.BodyTimeLimit)}). A process has one Application, whose thread can't be left " +
            "behind: its dispatcher is shut down, the turn is given back so the other tests can run, and every later " +
            "OffScreenApplication test fails at once. Look for a wait that never ends in it, or raise the limit for a " +
            "body that takes longer.");
    }

    // The work the test left queued runs now, in its turn, so a failure in it is the test's own and not the next test's;
    // then the thread gets back the culture the test found (OffScreenHost.ShowWindow sets it).
    private static ExceptionDispatchInfo? EndRun(
        Dispatcher applicationDispatcher,
        (CultureInfo Culture, CultureInfo UiCulture) found,
        TimeSpan limit,
        string caller)
    {
        try
        {
            applicationDispatcher.Invoke(static () => { }, DispatcherPriority.Background, CancellationToken.None, LeftWorkLimit);
        }
        catch (TimeoutException)
        {
            // Work that queues itself again (an endless animation) never lets the queue empty: the run ends anyway.
            Trace.TraceWarning(
                "Atc.Wpf.Testing: the work a test left to the off-screen application was still running after {0}; the run ends without waiting for it.",
                LeftWorkLimit);
        }

        // Work the test left that hangs would hold this wait for good: it has the body's time limit too.
        var restore = applicationDispatcher.InvokeAsync(
            () =>
            {
                Thread.CurrentThread.CurrentCulture = found.Culture;
                Thread.CurrentThread.CurrentUICulture = found.UiCulture;
                return Interlocked.Exchange(ref unhandled, value: null);
            },
            DispatcherPriority.Send);
        WaitWithin(applicationDispatcher, restore, limit, $"work the test body of {caller} left to the application's thread");

        return restore.Status == DispatcherOperationStatus.Completed
            ? restore.Result
            : null;
    }

    /// <summary>
    /// A failure in work that ran between two tests (a timer, work queued at a low priority) belongs to an earlier test,
    /// which has ended: it is written to the trace instead of failing the test that comes next.
    /// </summary>
    private static void ForgetEarlierFailure()
    {
        if (Interlocked.Exchange(ref unhandled, value: null) is { } earlier)
        {
            Trace.TraceWarning(
                "Atc.Wpf.Testing: work an earlier test left to the off-screen application failed after that test had ended: {0}",
                earlier.SourceException);
        }
    }

    /// <summary>
    /// Work a test left to the dispatcher that fails would end the thread, and with it the test run: it fails the test
    /// that is running, or the test whose run is ending, instead.
    /// </summary>
    private static void OnUnhandledException(
        object sender,
        DispatcherUnhandledExceptionEventArgs e)
    {
        e.Handled = true;
        _ = Interlocked.CompareExchange(ref unhandled, ExceptionDispatchInfo.Capture(e.Exception), comparand: null);
    }
}