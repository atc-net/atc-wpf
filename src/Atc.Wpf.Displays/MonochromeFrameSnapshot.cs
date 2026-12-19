namespace Atc.Wpf.Displays;

/// <summary>
/// A copy of the pixels of a <see cref="MonochromeFrameBuffer"/> with the size they were read at, so a control answers each dot from it
/// without locking the buffer per dot.
/// </summary>
/// <param name="Frame">The pages, as <see cref="MonochromeFrameBuffer.GetFrame"/> returns them.</param>
/// <param name="Width">The width the frame was read at.</param>
/// <param name="Height">The height the frame was read at.</param>
internal readonly record struct MonochromeFrameSnapshot(
    byte[] Frame,
    int Width,
    int Height)
{
    private const int PageHeight = 8;

    /// <summary>
    /// Gets a snapshot without pixels: every dot is dark.
    /// </summary>
    public static MonochromeFrameSnapshot Empty { get; } = new([], 0, 0);

    /// <summary>
    /// Gets a value indicating whether the frame has the length of the size: one byte per column for each page of 8 rows.
    /// </summary>
    public bool IsConsistent
        => Frame.Length == Width * ((Height + PageHeight - 1) / PageHeight);

    /// <summary>
    /// Reads the size and then the frame, again while they do not agree (an emulator may resize the buffer in between);
    /// <see cref="Empty"/> when they never do within <see cref="SnapshotRetry.MaxAttempts"/> reads.
    /// </summary>
    /// <param name="source">The buffer.</param>
    /// <returns>The snapshot.</returns>
    public static MonochromeFrameSnapshot Read(MonochromeFrameBuffer source)
        => SnapshotRetry.TryRead(source, ReadOnce, static snapshot => snapshot.IsConsistent, out var snapshot)
            ? snapshot
            : Empty;

    /// <summary>
    /// Gets a value indicating whether the pixel is on; a pixel outside the size that was read is off.
    /// </summary>
    /// <param name="x">The column, 0 or more.</param>
    /// <param name="y">The row, 0 or more.</param>
    /// <returns><see langword="true"/> when the pixel is on.</returns>
    public bool IsPixelOn(
        int x,
        int y)
        => x < Width &&
           y < Height &&
           (Frame[((y / PageHeight) * Width) + x] & (1 << (y % PageHeight))) != 0;

    private static MonochromeFrameSnapshot ReadOnce(
        MonochromeFrameBuffer source)
    {
        var width = source.Width;
        var height = source.Height;
        return new MonochromeFrameSnapshot(source.GetFrame(), width, height);
    }
}