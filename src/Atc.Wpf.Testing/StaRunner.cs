namespace Atc.Wpf.Testing;

/// <summary>
/// Runs test code on a new STA thread, as WPF needs, and hands back its result or its exception with its own stack
/// trace. The thread's dispatcher is shut down afterwards, so nothing static (a theme, a culture) is left pointing at a
/// dispatcher whose thread has ended, which would hold the test host up when it exits.
/// </summary>
/// <remarks>
/// Bodies run one at a time in the process, with those of <see cref="OffScreenApplication"/>, unless
/// <see cref="RunsOneAtATime"/> is switched off: WPF reads a component's XAML through the application's resource
/// package, which isn't safe for two threads at once. A run started from inside a body, on its thread or on a thread it
/// starts, shares the body's turn.
/// </remarks>
public static class StaRunner
{
    private static volatile bool runsOneAtATime = true;

    /// <summary>
    /// Gets or sets a value indicating whether test bodies run one at a time in the process, those of
    /// <see cref="OffScreenApplication"/> included. On by default: two threads that build views at once can fail in
    /// <see cref="Application.LoadComponent(object, Uri)"/>, now and then. A run started from inside a body shares its
    /// turn; threads that must run at the same time are started from inside one body. Set it once, before the tests run.
    /// </summary>
    public static bool RunsOneAtATime
    {
        get => runsOneAtATime;
        set => runsOneAtATime = value;
    }

    /// <summary>
    /// Runs an action on a new STA thread and waits for it.
    /// </summary>
    /// <param name="action">What to run.</param>
    public static void Run(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);

        _ = Run(() =>
        {
            action();
            return true;
        });
    }

    /// <summary>
    /// Runs a function on a new STA thread, waits for it and returns its result.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="function">What to run.</param>
    /// <returns>The function's result.</returns>
    /// <exception cref="TimeoutException">
    /// The body's turn didn't come within ten minutes: two bodies wait for each other (see <see cref="RunsOneAtATime"/>).
    /// </exception>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Every exception is handed back to the caller's thread and thrown there.")]
    public static T Run<T>(Func<T> function)
    {
        ArgumentNullException.ThrowIfNull(function);

        WpfStaticInitialization.EnsureInitialized();

        var result = default(T)!;
        ExceptionDispatchInfo? failure = null;
        var thread = new Thread(() =>
        {
            // Runs started from here, or from threads started here, share this body's turn.
            WpfTestTurn.Enter();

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
                Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
            }
        })
        {
            IsBackground = true,
            Name = "Atc.Wpf.Testing STA",
        };

        thread.SetApartmentState(ApartmentState.STA);

        var tookTurn = WpfTestTurn.Take();

        try
        {
            thread.Start();
            thread.Join();
        }
        finally
        {
            if (tookTurn)
            {
                WpfTestTurn.Release();
            }
        }

        failure?.Throw();
        return result;
    }

    /// <summary>
    /// Runs asynchronous test code on a new STA thread and waits for it: its awaits come back to that thread, whose
    /// dispatcher runs meanwhile (bindings, layout, timers), as in an app.
    /// </summary>
    /// <param name="function">What to run.</param>
    public static void Run(Func<Task> function)
    {
        ArgumentNullException.ThrowIfNull(function);

        Run(() =>
        {
            var dispatcher = Dispatcher.CurrentDispatcher;
            SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(dispatcher));

            var task = function();
            var frame = new DispatcherFrame();
            _ = task.ContinueWith(
                _ => frame.Continue = false,
                CancellationToken.None,
                TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default);
            Dispatcher.PushFrame(frame);
            task.GetAwaiter().GetResult();
        });
    }
}