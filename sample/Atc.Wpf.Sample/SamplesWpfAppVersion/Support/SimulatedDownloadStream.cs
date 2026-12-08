namespace Atc.Wpf.Sample.SamplesWpfAppVersion.Support;

/// <summary>
/// Reads a file from memory at about 1.6 MB a second, like a download over a slow line.
/// </summary>
public sealed class SimulatedDownloadStream : Stream
{
    private const int ChunkSize = 80_000;
    private readonly byte[] content;
    private int position;

    public SimulatedDownloadStream(byte[] content)
    {
        ArgumentNullException.ThrowIfNull(content);

        this.content = content;
    }

    public override bool CanRead => true;

    public override bool CanSeek => false;

    public override bool CanWrite => false;

    public override long Length => content.Length;

    public override long Position
    {
        get => position;
        set => throw new NotSupportedException();
    }

    public override async ValueTask<int> ReadAsync(
        Memory<byte> buffer,
        CancellationToken cancellationToken = default)
    {
        await Task.Delay(50, cancellationToken).ConfigureAwait(false);

        var count = System.Math.Min(System.Math.Min(buffer.Length, ChunkSize), content.Length - position);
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
}