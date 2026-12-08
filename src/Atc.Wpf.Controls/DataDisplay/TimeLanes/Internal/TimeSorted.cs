#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Makes sure a time lane's data is sorted by time, once per change.
/// </summary>
internal static class TimeSorted
{
    /// <summary>
    /// Gets the items sorted by their start: the same list when it already is (one pass), else a sorted copy.
    /// </summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">The items.</param>
    /// <param name="start">The start of an item.</param>
    /// <returns>The items, sorted by their start; items with the same start keep their order.</returns>
    public static IReadOnlyList<T> EnsureSorted<T>(
        IReadOnlyList<T> items,
        Func<T, DateTimeOffset> start)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(start);

        for (var i = 1; i < items.Count; i++)
        {
            if (start(items[i]) < start(items[i - 1]))
            {
                return items.OrderBy(start).ToArray();
            }
        }

        return items;
    }
}