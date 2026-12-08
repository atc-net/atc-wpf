namespace Atc.Wpf.Testing;

/// <summary>
/// Runs test code on a new STA thread, as WPF needs, and hands back its result or its exception with its own stack
/// trace. The thread's dispatcher is shut down afterwards, so nothing static (a theme, a culture) is left pointing at a
/// dispatcher whose thread has ended, which would hold the test host up when it exits.
/// </summary>
public static class StaRunner
{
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
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Every exception is handed back to the caller's thread and thrown there.")]
    public static T Run<T>(Func<T> function)
    {
        ArgumentNullException.ThrowIfNull(function);

        WpfStaticInitialization.EnsureInitialized();

        var result = default(T)!;
        ExceptionDispatchInfo? failure = null;
        var thread = new Thread(() =>
        {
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
        thread.Start();
        thread.Join();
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