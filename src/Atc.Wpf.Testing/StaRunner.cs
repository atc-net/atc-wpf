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
    private static long bodyTimeLimitTicks = TimeSpan.FromMinutes(5).Ticks;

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
    /// Gets or sets how long a body that took the turn may run before it fails with a <see cref="TimeoutException"/>
    /// that names it; its dispatcher is shut down and its turn is then given back, so the other tests go on, and its
    /// thread is left to itself. Five
    /// minutes by default, less than the ten minutes a body waits for its turn, so a hung body is reported by its own
    /// name instead of by every body that waits behind it. <see cref="Timeout.InfiniteTimeSpan"/> waits for good.
    /// </summary>
    /// <remarks>
    /// An <see cref="OffScreenApplication"/> body has the same limit, also when it shares a turn, and so has work it
    /// left to the application's thread: that thread is one for the whole run and can't be left behind, so past the
    /// limit the application is stuck. Its dispatcher is shut down, the turn is given back, and every later
    /// <see cref="OffScreenApplication.Run{T}(Func{T})"/> fails at once with an <see cref="InvalidOperationException"/>
    /// that names the body.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The limit is not positive and not infinite.</exception>
    public static TimeSpan BodyTimeLimit
    {
        get => TimeSpan.FromTicks(Interlocked.Read(ref bodyTimeLimitTicks));
        set
        {
            if (value <= TimeSpan.Zero && value != Timeout.InfiniteTimeSpan)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "The body time limit must be positive, or Timeout.InfiniteTimeSpan.");
            }

            Interlocked.Exchange(ref bodyTimeLimitTicks, value.Ticks);
        }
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
    /// The body's turn didn't come within ten minutes: two bodies wait for each other, or another body hangs (see
    /// <see cref="RunsOneAtATime"/>); or the body ran longer than <see cref="BodyTimeLimit"/>.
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

        var caller = WpfTestTurn.DescribeCaller();
        var tookTurn = WpfTestTurn.Take(caller);

        try
        {
            thread.Start();
            WaitForBody(thread, tookTurn, caller);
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

    private static readonly TimeSpan HungBodyShutdownWait = TimeSpan.FromSeconds(2);

    /// <summary>
    /// A body that holds the turn has a time limit, so a body that hangs fails by its own name and the bodies behind it
    /// go on; a body that shares another's turn (or runs without turns) is waited for as long as it takes.
    /// </summary>
    private static void WaitForBody(
        Thread thread,
        bool tookTurn,
        string caller)
    {
        if (!tookTurn)
        {
            thread.Join();
            return;
        }

        var limit = BodyTimeLimit;
        if (!thread.Join(limit))
        {
            // Shut the hung body's dispatcher down before its turn is given back, so the work it still has queued
            // never runs beside the next body; a body that waits in a dispatcher frame ends that way.
            Dispatcher.FromThread(thread)?.BeginInvokeShutdown(DispatcherPriority.Send);
            thread.Join(HungBodyShutdownWait);

            throw new TimeoutException(
                $"The WPF test body of {caller} did not end within {limit} (StaRunner.{nameof(BodyTimeLimit)}). Its turn " +
                "is given back so the other tests can run, and its thread is left running. Look for a wait that never " +
                "ends in it, or raise the limit for a body that takes longer.");
        }
    }
}