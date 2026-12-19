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
    private static string? holder;

    /// <summary>
    /// Gets or sets how long a body waits for its turn before it fails: far longer than bodies take, so only two bodies
    /// that wait for each other reach it.
    /// </summary>
    internal static TimeSpan WaitLimit { get; set; } = TimeSpan.FromMinutes(10);

    /// <summary>
    /// Takes the turn for a body, unless bodies don't take turns or the caller runs inside one already.
    /// </summary>
    /// <param name="caller">Who the body is, for the message a body that waits too long gets.</param>
    /// <returns><see langword="true"/> when the turn was taken and is to be given back with <see cref="Release"/>.</returns>
    /// <exception cref="TimeoutException">The turn didn't come within <see cref="WaitLimit"/>.</exception>
    public static bool Take(string caller)
    {
        if (!StaRunner.RunsOneAtATime || Inside.Value)
        {
            return false;
        }

        if (!Turn.Wait(WaitLimit))
        {
            var held = Volatile.Read(ref holder) ?? "a body that has not said who it is";
            throw new TimeoutException(
                $"A WPF test body ({caller}) waited {WaitLimit} for its turn, which is held by {held}. StaRunner and " +
                "OffScreenApplication run test bodies one at a time (StaRunner.RunsOneAtATime): either that body hangs " +
                "(StaRunner.BodyTimeLimit ends a StaRunner or OffScreenApplication body that runs too long), or two " +
                "bodies wait for each other, which never finish. Start the threads that must run at the same time from " +
                "inside one body, whose turn they share, or set StaRunner.RunsOneAtATime to false.");
        }

        var thread = Thread.CurrentThread;
        Volatile.Write(
            ref holder,
            string.Format(
                CultureInfo.InvariantCulture,
                "{0}, started from '{1}' (managed thread {2}) at {3:HH:mm:ss}",
                caller,
                thread.Name ?? "a thread without a name",
                thread.ManagedThreadId,
                DateTime.Now));
        return true;
    }

    /// <summary>
    /// Gives back a turn <see cref="Take"/> took.
    /// </summary>
    public static void Release()
    {
        Volatile.Write(ref holder, null);
        Turn.Release();
    }

    /// <summary>
    /// Names the code that runs a body: the first method on the stack outside the test kit, such as the test method
    /// or the lambda in it.
    /// </summary>
    /// <returns>The type and method, e.g. <c>MyTests+&lt;&gt;c.&lt;Shows_the_view&gt;b__0_0</c>.</returns>
    public static string DescribeCaller()
    {
        var kit = typeof(WpfTestTurn).Assembly;

        foreach (var frame in new StackTrace(1, fNeedFileInfo: false).GetFrames())
        {
            if (frame.GetMethod() is { DeclaringType: { } type } method &&
                type.Assembly != kit)
            {
                return $"{type.FullName}.{method.Name}";
            }
        }

        return "an unknown caller";
    }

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