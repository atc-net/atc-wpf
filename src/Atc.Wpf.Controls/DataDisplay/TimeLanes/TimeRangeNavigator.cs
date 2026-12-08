namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Finds where to go next on time lanes: the next or previous range, and where a player that plays the ranges only
/// should be.
/// </summary>
public static class TimeRangeNavigator
{
    /// <summary>
    /// Gets where the first range that starts after a moment begins, minus a lead-in, over every lane.
    /// </summary>
    /// <param name="lanes">The ranges of each lane; in any order.</param>
    /// <param name="after">The moment, such as the playhead.</param>
    /// <param name="leadIn">How much before a range to go, so its start is seen.</param>
    /// <returns>Where to go, or <see langword="null"/> when no range starts after <paramref name="after"/>.</returns>
    public static DateTimeOffset? NextStart(
        IEnumerable<IReadOnlyList<TimeRange>> lanes,
        DateTimeOffset after,
        TimeSpan leadIn)
    {
        ArgumentNullException.ThrowIfNull(lanes);

        DateTimeOffset? next = null;

        foreach (var lane in lanes)
        {
            if (lane is null)
            {
                continue;
            }

            foreach (var range in lane)
            {
                var target = range.Start - leadIn;

                if (target > after && (next is null || target < next))
                {
                    next = target;
                }
            }
        }

        return next;
    }

    /// <summary>
    /// Gets where the last range that starts before a moment begins, minus a lead-in, over every lane. A range that
    /// starts within <paramref name="slack"/> before the moment counts as the current one, so "previous" goes one
    /// further back, as a player's previous button does right after a jump.
    /// </summary>
    /// <param name="lanes">The ranges of each lane; in any order.</param>
    /// <param name="before">The moment, such as the playhead.</param>
    /// <param name="leadIn">How much before a range to go, so its start is seen.</param>
    /// <param name="slack">How long after a range's (lead-in) start still counts as at it.</param>
    /// <returns>Where to go, or <see langword="null"/> when no range starts before <paramref name="before"/>.</returns>
    public static DateTimeOffset? PreviousStart(
        IEnumerable<IReadOnlyList<TimeRange>> lanes,
        DateTimeOffset before,
        TimeSpan leadIn,
        TimeSpan slack)
    {
        ArgumentNullException.ThrowIfNull(lanes);

        DateTimeOffset? previous = null;
        var limit = before - slack;

        foreach (var lane in lanes)
        {
            if (lane is null)
            {
                continue;
            }

            foreach (var range in lane)
            {
                var target = range.Start - leadIn;

                if (target < limit && (previous is null || target > previous))
                {
                    previous = target;
                }
            }
        }

        return previous;
    }

    /// <summary>
    /// Gets where a player that plays the ranges only should be: inside a range, with a lead-in before and a lead-out
    /// after it, it plays on; between ranges it jumps to the next one's lead-in; after the last it goes to the end.
    /// </summary>
    /// <param name="ranges">The ranges; in any order.</param>
    /// <param name="position">Where the player is.</param>
    /// <param name="leadIn">How much before a range is played.</param>
    /// <param name="leadOut">How much after a range is played.</param>
    /// <returns>
    /// Where to go; <see langword="null"/> to play on (inside a range, or without ranges); <see cref="DateTimeOffset.MaxValue"/>
    /// after the last range.
    /// </returns>
    public static DateTimeOffset? RangesOnlyTarget(
        IReadOnlyList<TimeRange> ranges,
        DateTimeOffset position,
        TimeSpan leadIn,
        TimeSpan leadOut)
    {
        ArgumentNullException.ThrowIfNull(ranges);

        if (ranges.Count == 0)
        {
            return null;
        }

        foreach (var range in TimeSorted.EnsureSorted(ranges, r => r.Start))
        {
            var from = range.Start - leadIn;
            var to = (range.End > range.Start ? range.End : range.Start) + leadOut;

            if (position >= from && position <= to)
            {
                return null;
            }

            if (from > position)
            {
                return from;
            }
        }

        return DateTimeOffset.MaxValue;
    }
}