namespace Atc.Wpf.Testing;

/// <summary>
/// Runs the current thread's dispatcher, so the work a test started there gets done: layout, data binding, Loaded
/// events, timers, animations and continuations posted to it.
/// </summary>
public static class DispatcherPump
{
    private static readonly TimeSpan Round = TimeSpan.FromMilliseconds(10);

    /// <summary>
    /// Runs the dispatcher until it is idle, a number of times with a short pause between, for work that queues more
    /// work (a list that fills when it is laid out, a template that loads a template).
    /// </summary>
    /// <param name="rounds">How many times; 3 by default.</param>
    public static void Idle(int rounds = 3)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(rounds);

        var dispatcher = Dispatcher.CurrentDispatcher;

        for (var i = 0; i < rounds; i++)
        {
            dispatcher.Invoke(static () => { }, DispatcherPriority.ApplicationIdle);
            For(Round);
        }
    }

    /// <summary>
    /// Runs the dispatcher until a condition holds or the time is up.
    /// </summary>
    /// <param name="condition">The condition to wait for.</param>
    /// <param name="timeout">The longest time to wait; 10 seconds by default.</param>
    /// <returns><see langword="true"/> when the condition held in time.</returns>
    public static bool Until(
        Func<bool> condition,
        TimeSpan? timeout = null)
    {
        ArgumentNullException.ThrowIfNull(condition);

        var deadline = DateTime.UtcNow + (timeout ?? TimeSpan.FromSeconds(10));

        while (!condition())
        {
            if (DateTime.UtcNow >= deadline)
            {
                return false;
            }

            For(Round);
        }

        return true;
    }

    /// <summary>
    /// Runs the dispatcher for a time, so its timers tick and its animations move.
    /// </summary>
    /// <param name="duration">How long.</param>
    public static void For(TimeSpan duration)
    {
        var frame = new DispatcherFrame();
        var stopTimer = new DispatcherTimer(DispatcherPriority.Background)
        {
            Interval = duration,
        };

        stopTimer.Tick += (_, _) =>
        {
            stopTimer.Stop();
            frame.Continue = false;
        };

        stopTimer.Start();
        Dispatcher.PushFrame(frame);
    }
}