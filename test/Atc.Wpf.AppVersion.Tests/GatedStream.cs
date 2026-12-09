namespace Atc.Wpf.AppVersion.Tests;

/// <summary>
/// A read-only stream that sends its first bytes at once and the rest only after <see cref="Release"/>, so a test
/// can cancel a download, or let it stall, in the middle. One that ignores cancellation at the gate stands for a read
/// that takes a moment to notice a cancel.
/// </summary>
internal sealed class GatedStream : Stream
{
    private readonly byte[] content;
    private readonly int bytesBeforeGate;
    private readonly bool ignoresCancellation;
    private readonly TaskCompletionSource gate = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource reachedGate = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int position;

    public GatedStream(
        byte[] content,
        int bytesBeforeGate,
        bool ignoresCancellation = false)
    {
        this.content = content;
        this.bytesBeforeGate = bytesBeforeGate;
        this.ignoresCancellation = ignoresCancellation;
    }

    /// <summary>
    /// Gets a task that completes when a read waits at the gate.
    /// </summary>
    public Task ReachedGate => reachedGate.Task;

    public bool IsDisposed { get; private set; }

    public override bool CanRead => true;

    public override bool CanSeek => false;

    public override bool CanWrite => false;

    public override long Length => throw new NotSupportedException();

    public override long Position
    {
        get => position;
        set => throw new NotSupportedException();
    }

    public void Release()
        => gate.TrySetResult();

    public override async ValueTask<int> ReadAsync(
        Memory<byte> buffer,
        CancellationToken cancellationToken = default)
    {
        if (position >= bytesBeforeGate &&
            !gate.Task.IsCompleted)
        {
            reachedGate.TrySetResult();
            await (ignoresCancellation ? gate.Task : gate.Task.WaitAsync(cancellationToken)).ConfigureAwait(false);
        }

        var limit = gate.Task.IsCompleted ? content.Length : bytesBeforeGate;
        var count = System.Math.Min(buffer.Length, limit - position);
        content.AsMemory(position, count).CopyTo(buffer);
        position += count;
        return count;
    }

    public override int Read(
        byte[] buffer,
        int offset,
        int count)
        => throw new NotSupportedException();

    public override void Flush()
    {
    }

    public override long Seek(
        long offset,
        SeekOrigin origin)
        => throw new NotSupportedException();

    public override void SetLength(long value)
        => throw new NotSupportedException();

    public override void Write(
        byte[] buffer,
        int offset,
        int count)
        => throw new NotSupportedException();

    protected override void Dispose(bool disposing)
    {
        IsDisposed = true;
        base.Dispose(disposing);
    }
}