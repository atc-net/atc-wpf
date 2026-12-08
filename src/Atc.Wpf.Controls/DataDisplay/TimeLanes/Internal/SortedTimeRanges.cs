#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// A time lane's ranges sorted by their start, with the latest end so far at each index, so the ranges that touch a
/// window are found with two binary searches, even when a long range started long before the window.
/// </summary>
internal sealed class SortedTimeRanges
{
    private readonly long[] latestEnds;

    /// <summary>
    /// Initializes a new instance of the <see cref="SortedTimeRanges"/> class.
    /// </summary>
    /// <param name="ranges">The ranges, in any order.</param>
    public SortedTimeRanges(IReadOnlyList<TimeRange> ranges)
    {
        Items = TimeSorted.EnsureSorted(ranges, r => r.Start);
        latestEnds = new long[Items.Count];

        var latest = long.MinValue;

        for (var i = 0; i < Items.Count; i++)
        {
            latest = System.Math.Max(latest, EndOf(Items[i]).UtcTicks);
            latestEnds[i] = latest;
        }
    }

    /// <summary>
    /// Gets no ranges.
    /// </summary>
    public static SortedTimeRanges Empty { get; } = new([]);

    /// <summary>
    /// Gets the ranges, sorted by their start.
    /// </summary>
    public IReadOnlyList<TimeRange> Items { get; }

    /// <summary>
    /// Gets the end of a range; a range that ends before it starts ends at its start.
    /// </summary>
    /// <param name="range">The range.</param>
    /// <returns>The end of the range.</returns>
    public static DateTimeOffset EndOf(TimeRange range)
        => range.End < range.Start ? range.Start : range.End;

    /// <summary>
    /// Gets the index of the first range that may end at or after a moment: every range before it ends before it.
    /// </summary>
    /// <param name="moment">The moment.</param>
    /// <returns>The index; <see cref="Items"/>' count when every range ends before it.</returns>
    public int FirstEndingAtOrAfter(DateTimeOffset moment)
    {
        var ticks = moment.UtcTicks;
        var low = 0;
        var high = latestEnds.Length;

        while (low < high)
        {
            var middle = (low + high) / 2;

            if (latestEnds[middle] < ticks)
            {
                low = middle + 1;
            }
            else
            {
                high = middle;
            }
        }

        return low;
    }

    /// <summary>
    /// Gets the index of the first range that starts after a moment.
    /// </summary>
    /// <param name="moment">The moment.</param>
    /// <returns>The index; <see cref="Items"/>' count when no range starts after it.</returns>
    public int FirstStartingAfter(DateTimeOffset moment)
    {
        var low = 0;
        var high = Items.Count;

        while (low < high)
        {
            var middle = (low + high) / 2;

            if (Items[middle].Start <= moment)
            {
                low = middle + 1;
            }
            else
            {
                high = middle;
            }
        }

        return low;
    }

    /// <summary>
    /// Gets the ranges whose drawn extent, at least <paramref name="minimumWidth"/> pixels wide, lies under an x.
    /// </summary>
    /// <param name="scale">The window and its width.</param>
    /// <param name="x">The x in the lane.</param>
    /// <param name="minimumWidth">The narrowest a range is drawn, in pixels.</param>
    /// <returns>The ranges under the x, in start order.</returns>
    public IReadOnlyList<TimeRange> At(
        TimeLaneScale scale,
        double x,
        double minimumWidth)
    {
        var slack = scale.ToSpan(System.Math.Max(minimumWidth, 0) / 2);
        var time = scale.ToTime(x);
        var found = new List<TimeRange>();

        for (var i = FirstEndingAtOrAfter(time - slack); i < Items.Count; i++)
        {
            var range = Items[i];

            if (range.Start > time + slack)
            {
                break;
            }

            var (left, right) = scale.Extent(range.Start, EndOf(range), minimumWidth);

            if (x >= left && x <= right)
            {
                found.Add(range);
            }
        }

        return found;
    }
}