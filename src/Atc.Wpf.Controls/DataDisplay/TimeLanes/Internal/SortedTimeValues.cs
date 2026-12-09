#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// A time lane's values sorted by their start, with the latest end so far, so the values in a window and the value at
/// a moment are found even when a long value began before a shorter one that already ended.
/// </summary>
internal sealed class SortedTimeValues : SortedTimeSpans<TimeValue>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SortedTimeValues"/> class.
    /// </summary>
    /// <param name="values">The values, in any order.</param>
    public SortedTimeValues(IReadOnlyList<TimeValue> values)
        : base(values, static v => v.Start, EndOf)
    {
    }

    /// <summary>
    /// Gets no values.
    /// </summary>
    public static SortedTimeValues Empty { get; } = new([]);

    /// <summary>
    /// Gets the end of a value; a value that ends before it starts ends at its start.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The end of the value.</returns>
    public static DateTimeOffset EndOf(TimeValue value)
        => value.End > value.Start ? value.End : value.Start;

    /// <summary>
    /// Gets the value at a moment: of the values that start at or before it and end at or after it, the one that
    /// starts last.
    /// </summary>
    /// <param name="moment">The moment.</param>
    /// <returns>The value, or <see langword="null"/> when none covers the moment.</returns>
    public TimeValue? At(DateTimeOffset moment)
    {
        var first = FirstEndingAtOrAfter(moment);

        for (var i = FirstStartingAfter(moment) - 1; i >= first; i--)
        {
            if (EndOf(Items[i]) >= moment)
            {
                return Items[i];
            }
        }

        return null;
    }
}