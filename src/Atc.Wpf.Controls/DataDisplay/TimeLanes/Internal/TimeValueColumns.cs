#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Spreads a time lane's values over its pixel columns: one column per pixel, the largest or the average of the values
/// that fall in it, so a short peak never disappears when zoomed out.
/// </summary>
internal static class TimeValueColumns
{
    /// <summary>
    /// Fills the columns of a window from the lane's values.
    /// </summary>
    /// <param name="values">The values, sorted with their latest ends.</param>
    /// <param name="start">The start of the window.</param>
    /// <param name="end">The end of the window.</param>
    /// <param name="columns">How many columns the window has.</param>
    /// <param name="aggregation">The largest or the average of the values in a column.</param>
    /// <param name="result">The columns; at least <paramref name="columns"/> long.</param>
    /// <returns>How many columns were filled: <paramref name="columns"/>, or 0 for an empty window.</returns>
    public static int Fill(
        SortedTimeValues values,
        DateTimeOffset start,
        DateTimeOffset end,
        int columns,
        TimeValueAggregation aggregation,
        Span<TimeColumn> result)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (columns <= 0 || end <= start)
        {
            return 0;
        }

        var filled = result[..columns];
        filled.Clear();

        var windowTicks = (double)(end - start).Ticks;
        var sortedValues = values.Items;

        for (var i = values.FirstEndingAtOrAfter(start); i < sortedValues.Count; i++)
        {
            var value = sortedValues[i];

            if (value.Start >= end)
            {
                break;
            }

            var valueEnd = SortedTimeValues.EndOf(value);

            if (valueEnd < start || (valueEnd == start && value.Start < start))
            {
                continue;
            }

            var first = ColumnOf(value.Start, start, windowTicks, columns);
            var last = valueEnd > value.Start
                ? ColumnOf(valueEnd, start, windowTicks, columns, isEnd: true)
                : first;

            for (var c = first; c <= last; c++)
            {
                Add(ref filled[c], value, aggregation);
            }
        }

        if (aggregation == TimeValueAggregation.Average)
        {
            foreach (ref var column in filled)
            {
                if (column.Count > 0)
                {
                    column.Value /= column.Count;
                }
            }
        }

        return columns;
    }

    private static void Add(
        ref TimeColumn column,
        TimeValue value,
        TimeValueAggregation aggregation)
    {
        if (!value.HasValue || double.IsNaN(value.Value))
        {
            column.HasMissing = true;
            return;
        }

        if (aggregation == TimeValueAggregation.Average)
        {
            column.Value += value.Value;
        }
        else if (!column.HasValue || value.Value > column.Value)
        {
            column.Value = value.Value;
        }

        column.HasValue = true;
        column.Count++;
    }

    /// <summary>
    /// The column a moment falls in; the end of a stretch belongs to the column before it when it is on a boundary.
    /// </summary>
    private static int ColumnOf(
        DateTimeOffset time,
        DateTimeOffset start,
        double windowTicks,
        int columns,
        bool isEnd = false)
    {
        var position = (time - start).Ticks / windowTicks * columns;
        var column = isEnd
            ? (int)System.Math.Ceiling(position) - 1
            : (int)System.Math.Floor(position);
        return System.Math.Clamp(column, 0, columns - 1);
    }
}