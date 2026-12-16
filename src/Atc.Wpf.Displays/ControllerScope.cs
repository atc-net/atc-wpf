namespace Atc.Wpf.Displays;

/// <summary>
/// One write of a display controller under its lock, from <see cref="ControllerCore.Enter"/>: disposing it releases
/// the lock, then ends the buffer's batch, so the buffer raises <c>Changed</c> outside the lock.
/// </summary>
internal ref struct ControllerScope
{
    private readonly IDisposable batch;
    private Lock.Scope lockScope;

    internal ControllerScope(
        IDisposable batch,
        Lock.Scope lockScope,
        bool isClosed)
    {
        this.batch = batch;
        this.lockScope = lockScope;
        IsClosed = isClosed;
    }

    /// <summary>
    /// Gets a value indicating whether the controller is disposed: the write is ignored.
    /// </summary>
    public readonly bool IsClosed { get; }

    public void Dispose()
    {
        lockScope.Dispose();
        batch.Dispose();
    }
}