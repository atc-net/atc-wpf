#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// A time lane's ranges sorted by their start, with the latest end so far at each index, so the ranges that touch a
/// window are found with two binary searches, even when a long range started long before the window.
/// </summary>
internal sealed class SortedTimeRanges : SortedTimeSpans<TimeRange>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SortedTimeRanges"/> class.
    /// </summary>
    /// <param name="ranges">The ranges, in any order.</param>
    public SortedTimeRanges(IReadOnlyList<TimeRange> ranges)
        : base(ranges, static r => r.Start, EndOf)
    {
    }

    /// <summary>
    /// Gets no ranges.
    /// </summary>
    public static SortedTimeRanges Empty { get; } = new([]);

    /// <summary>
    /// Gets the end of a range; a range that ends before it starts ends at its start.
    /// </summary>
    /// <param name="range">The range.</param>
    /// <returns>The end of the range.</returns>
    public static DateTimeOffset EndOf(TimeRange range)
        => range.End < range.Start ? range.Start : range.End;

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