#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// A time lane's items sorted by their start, with the latest end so far at each index, so the items that touch a
/// window are found with two binary searches, even when a long item started long before the window and shorter ones
/// between them ended before it.
/// </summary>
/// <typeparam name="T">The item type.</typeparam>
internal abstract class SortedTimeSpans<T>
{
    private readonly long[] latestEnds;
    private readonly Func<T, DateTimeOffset> startOf;

    /// <summary>
    /// Initializes a new instance of the <see cref="SortedTimeSpans{T}"/> class.
    /// </summary>
    /// <param name="items">The items, in any order.</param>
    /// <param name="startOf">The start of an item.</param>
    /// <param name="endOf">The end of an item, never before its start.</param>
    protected SortedTimeSpans(
        IReadOnlyList<T> items,
        Func<T, DateTimeOffset> startOf,
        Func<T, DateTimeOffset> endOf)
    {
        ArgumentNullException.ThrowIfNull(endOf);

        this.startOf = startOf;
        Items = TimeSorted.EnsureSorted(items, startOf);
        latestEnds = new long[Items.Count];

        var latest = long.MinValue;

        for (var i = 0; i < Items.Count; i++)
        {
            latest = System.Math.Max(latest, endOf(Items[i]).UtcTicks);
            latestEnds[i] = latest;
        }
    }

    /// <summary>
    /// Gets the items, sorted by their start.
    /// </summary>
    public IReadOnlyList<T> Items { get; }

    /// <summary>
    /// Gets the index of the first item that may end at or after a moment: every item before it ends before it.
    /// </summary>
    /// <param name="moment">The moment.</param>
    /// <returns>The index; <see cref="Items"/>' count when every item ends before it.</returns>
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
    /// Gets the index of the first item that starts after a moment.
    /// </summary>
    /// <param name="moment">The moment.</param>
    /// <returns>The index; <see cref="Items"/>' count when no item starts after it.</returns>
    public int FirstStartingAfter(DateTimeOffset moment)
    {
        var low = 0;
        var high = Items.Count;

        while (low < high)
        {
            var middle = (low + high) / 2;

            if (startOf(Items[middle]) <= moment)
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
}