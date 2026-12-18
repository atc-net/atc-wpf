namespace Atc.Wpf.Displays;

/// <summary>
/// Reads a snapshot of a buffer whose parts are read under separate locks, such as its size and its pixels: an emulator may change the
/// buffer between the reads, so a read that does not agree with itself is made again, a few times at most.
/// </summary>
internal static class SnapshotRetry
{
    /// <summary>
    /// The number of reads before a control gives up for one frame.
    /// </summary>
    public const int MaxAttempts = 4;

    /// <summary>
    /// Reads until <paramref name="isConsistent"/> accepts a read, at most <paramref name="maxAttempts"/> times.
    /// </summary>
    /// <param name="source">The buffer to read.</param>
    /// <param name="read">One read of the buffer; a static lambda, so a read allocates no closure.</param>
    /// <param name="isConsistent">Whether a read agrees with itself.</param>
    /// <param name="snapshot">The first consistent read, or the default when every read was inconsistent.</param>
    /// <param name="maxAttempts">The number of reads before giving up.</param>
    /// <returns><see langword="true"/> when a read was consistent.</returns>
    public static bool TryRead<TSource, TSnapshot>(
        TSource source,
        Func<TSource, TSnapshot> read,
        Func<TSnapshot, bool> isConsistent,
        [MaybeNullWhen(false)] out TSnapshot snapshot,
        int maxAttempts = MaxAttempts)
    {
        for (var attempt = 0; attempt < maxAttempts; attempt++)
        {
            var candidate = read(source);
            if (isConsistent(candidate))
            {
                snapshot = candidate;
                return true;
            }
        }

        snapshot = default;
        return false;
    }
}