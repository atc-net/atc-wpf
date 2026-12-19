namespace Atc.Wpf.Displays;

/// <summary>
/// What every display controller shares: one lock, the disposed state, writes that let the buffer raise
/// <c>Changed</c> after the lock is released (<see cref="Enter"/>), and warnings written to <see cref="Trace"/> once
/// per byte value.
/// </summary>
internal sealed class ControllerCore
{
    private readonly string source;
    private readonly string byteNoun;
    private readonly bool[] tracedBytes = new bool[byte.MaxValue + 1];

    /// <param name="source">The start of every warning, such as <c>Ssd1306Controller (Sh1106)</c>.</param>
    /// <param name="byteNoun">What a reported byte is called in a warning: <c>command byte</c> or <c>instruction byte</c>.</param>
    public ControllerCore(
        string source,
        string byteNoun = "command byte")
    {
        this.source = source;
        this.byteNoun = byteNoun;
    }

    public Lock Sync { get; } = new();

    public bool IsDisposed { get; private set; }

    /// <summary>
    /// Takes the lock for one write. The caller begins the buffer's batch before (outside the lock); disposing the
    /// scope releases the lock first and ends the batch after, so the buffer raises <c>Changed</c> outside the lock
    /// and a handler may wait for another thread's write. Check <see cref="ControllerScope.IsClosed"/> first.
    /// </summary>
    /// <param name="batch">The buffer's batch, begun before the lock is taken.</param>
    public ControllerScope Enter(IDisposable batch)
        => new(batch, Sync.EnterScope(), IsDisposed);

    /// <summary>
    /// Marks the controller disposed. Returns <see langword="true"/> the first time, so the caller detaches from its
    /// buffer once.
    /// </summary>
    public bool TryClose()
    {
        lock (Sync)
        {
            if (IsDisposed)
            {
                return false;
            }

            IsDisposed = true;
            return true;
        }
    }

    /// <summary>
    /// Writes <c>{source}: {byte noun} 0x{value:X2} {reason}.</c> to <see cref="Trace"/> the first time this value is
    /// reported. The reason is a constant text, so a value reported before costs no formatting.
    /// </summary>
    public void TraceOnce(
        byte value,
        string reason)
    {
        if (tracedBytes[value])
        {
            return;
        }

        tracedBytes[value] = true;
        Trace.TraceWarning(
            string.Create(
                CultureInfo.InvariantCulture,
                $"{source}: {byteNoun} 0x{value:X2} {reason}."));
    }

    /// <summary>
    /// Writes <c>{source}: {message}</c> to <see cref="Trace"/>.
    /// </summary>
    public void Warn(string message)
        => Trace.TraceWarning($"{source}: {message}");
}