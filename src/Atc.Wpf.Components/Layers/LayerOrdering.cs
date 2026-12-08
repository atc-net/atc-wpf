namespace Atc.Wpf.Components.Layers;

/// <summary>
/// Moves a layer in a stack of layers.
/// </summary>
public static class LayerOrdering
{
    /// <summary>
    /// Moves the layer at <paramref name="from"/> to <paramref name="to"/>. The elevations stay where they are: sorted
    /// from low to high they are handed out again, bottom first, so the moved layer takes the elevation of its new place
    /// (in a model railway or a building the bottom layer stays at ground level when the layers are reordered).
    /// </summary>
    /// <param name="bottomFirst">The layers, bottom first.</param>
    /// <param name="from">Where the layer is now, counted from the bottom.</param>
    /// <param name="to">Where it goes, counted from the bottom.</param>
    /// <returns>The layers in their new order, bottom first, with their new elevations.</returns>
    public static IReadOnlyList<LayersPanelLayer> Move(
        IReadOnlyList<LayersPanelLayer> bottomFirst,
        int from,
        int to)
    {
        ArgumentNullException.ThrowIfNull(bottomFirst);
        ArgumentOutOfRangeException.ThrowIfNegative(from);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(from, bottomFirst.Count);
        ArgumentOutOfRangeException.ThrowIfNegative(to);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(to, bottomFirst.Count);

        if (from == to)
        {
            return bottomFirst;
        }

        var elevations = bottomFirst
            .Select(x => x.Elevation)
            .Order()
            .ToList();
        var moved = bottomFirst.ToList();
        var layer = moved[from];
        moved.RemoveAt(from);
        moved.Insert(to, layer);

        return moved
            .Select((x, i) => x with { Elevation = elevations[i] })
            .ToList();
    }

    /// <summary>
    /// Gets where a dragged row lands, counted from the top, when it is dropped on the top or bottom half of a row.
    /// </summary>
    /// <param name="from">Where the dragged row is now.</param>
    /// <param name="target">The row it is dropped on.</param>
    /// <param name="below">Whether it is dropped on the row's bottom half (it lands below the row).</param>
    /// <returns>The dragged row's new place; <paramref name="from"/> when it stays where it is.</returns>
    internal static int DropIndex(
        int from,
        int target,
        bool below)
    {
        // The place to insert, counted before the dragged row is taken out.
        var insertAt = target + (below ? 1 : 0);
        return insertAt > from
            ? insertAt - 1
            : insertAt;
    }
}