namespace Atc.Wpf.Testing.Internal;

/// <summary>
/// The turn WPF test bodies take, one at a time in the process: WPF reads a component's XAML through the application's
/// resource package, and that bookkeeping isn't safe for two threads at once.
/// </summary>
/// <remarks>
/// A body marks its own flow as inside the turn, so a run it starts, on its thread or on a thread it starts, shares the
/// turn instead of waiting for it.
/// </remarks>
internal static class WpfTestTurn
{
    private static readonly SemaphoreSlim Turn = new(1, 1);
    private static readonly AsyncLocal<bool> Inside = new();

    /// <summary>
    /// Gets or sets how long a body waits for its turn before it fails: far longer than bodies take, so only two bodies
    /// that wait for each other reach it.
    /// </summary>
    internal static TimeSpan WaitLimit { get; set; } = TimeSpan.FromMinutes(10);

    /// <summary>
    /// Takes the turn for a body, unless bodies don't take turns or the caller runs inside one already.
    /// </summary>
    /// <returns><see langword="true"/> when the turn was taken and is to be given back with <see cref="Release"/>.</returns>
    /// <exception cref="TimeoutException">The turn didn't come within <see cref="WaitLimit"/>.</exception>
    public static bool Take()
    {
        if (!StaRunner.RunsOneAtATime || Inside.Value)
        {
            return false;
        }

        if (!Turn.Wait(WaitLimit))
        {
            throw new TimeoutException(
                $"A WPF test body waited {WaitLimit} for its turn. StaRunner and OffScreenApplication run test bodies one at " +
                "a time (StaRunner.RunsOneAtATime), so two bodies that wait for each other never finish. Start the " +
                "threads that must run at the same time from inside one body, whose turn they share, or set " +
                "StaRunner.RunsOneAtATime to false.");
        }

        return true;
    }

    /// <summary>
    /// Gives back a turn <see cref="Take"/> took.
    /// </summary>
    public static void Release()
        => Turn.Release();

    /// <summary>
    /// Marks the current flow as inside a body's turn.
    /// </summary>
    /// <returns>Whether it was inside before, for <see cref="Leave"/>.</returns>
    public static bool Enter()
    {
        var wasInside = Inside.Value;
        Inside.Value = true;
        return wasInside;
    }

    /// <summary>
    /// Puts back what <see cref="Enter"/> found.
    /// </summary>
    /// <param name="wasInside">What <see cref="Enter"/> returned.</param>
    public static void Leave(bool wasInside)
        => Inside.Value = wasInside;
}