// ReSharper disable once CheckNamespace
#pragma warning disable IDE0130
namespace Atc.Wpf.Components.Selectors;

/// <summary>
/// The list work of a <see cref="DualListSelector"/> that needs none of its state: moving items between the
/// collections with one change each, keeping the highlighted rows, and mapping shown rows to collection indexes.
/// </summary>
internal static class DualListItemOperations
{
    /// <summary>
    /// Unhighlights the rows about to leave <paramref name="listBox"/> in one selection change (rather than one per
    /// removed row) and returns the highlighted rows that stay.
    /// </summary>
    public static List<DualListSelectorItem> DropHighlight(
        ListBox? listBox,
        HashSet<DualListSelectorItem> moving)
    {
        if (listBox is null || listBox.SelectedItems.Count == 0)
        {
            return [];
        }

        var kept = listBox.SelectedItems
            .Cast<DualListSelectorItem>()
            .Where(i => !moving.Contains(i))
            .ToList();
        if (kept.Count == listBox.SelectedItems.Count)
        {
            // No highlighted row moves (e.g. the × of a row that is not highlighted): the selection stays as it is.
            return [];
        }

        listBox.UnselectAll();
        return kept;
    }

    /// <summary>
    /// Highlights again the rows <see cref="DropHighlight"/> returned.
    /// </summary>
    public static void RestoreHighlight(
        ListBox? listBox,
        List<DualListSelectorItem> kept)
    {
        if (listBox is null || kept.Count == 0)
        {
            return;
        }

        if (listBox.SelectionMode == SelectionMode.Single)
        {
            listBox.SelectedItem = kept[0];
            return;
        }

        foreach (var item in kept)
        {
            listBox.SelectedItems.Add(item);
        }
    }

    /// <summary>
    /// Removes the moving items, with one Reset for a collection that can replace its content at once.
    /// </summary>
    public static void RemoveItems(
        ObservableCollection<DualListSelectorItem> items,
        HashSet<DualListSelectorItem> moving)
    {
        var indexes = new List<int>(moving.Count);

        for (var i = 0; i < items.Count; i++)
        {
            if (moving.Contains(items[i]))
            {
                indexes.Add(i);
            }
        }

        if (indexes.Count == 0)
        {
            return;
        }

        if (items is ObservableCollectionEx<DualListSelectorItem> rangeItems)
        {
            ReplaceAll(rangeItems, rangeItems.Where(i => !moving.Contains(i)).ToList());
        }
        else if (indexes.Count == items.Count)
        {
            items.Clear();
        }
        else
        {
            // From the end, so the earlier indexes stay valid and each removal only shifts the tail.
            for (var i = indexes.Count - 1; i >= 0; i--)
            {
                items.RemoveAt(indexes[i]);
            }
        }
    }

    /// <summary>
    /// Inserts the items at an index (at the end for an index out of range), with one Reset for a collection that
    /// can replace its content at once.
    /// </summary>
    public static void InsertItems(
        ObservableCollection<DualListSelectorItem> items,
        List<DualListSelectorItem> itemsToInsert,
        int insertIndex)
    {
        var atIndex = insertIndex >= 0 && insertIndex <= items.Count;

        if (items is ObservableCollectionEx<DualListSelectorItem> rangeItems)
        {
            var content = new List<DualListSelectorItem>(rangeItems.Count + itemsToInsert.Count);
            content.AddRange(rangeItems);
            content.InsertRange(atIndex ? insertIndex : content.Count, itemsToInsert);
            ReplaceAll(rangeItems, content);
            return;
        }

        foreach (var item in itemsToInsert)
        {
            if (atIndex)
            {
                items.Insert(insertIndex++, item);
            }
            else
            {
                items.Add(item);
            }
        }
    }

    /// <summary>
    /// Replaces the content of <paramref name="items"/> with <paramref name="content"/> and raises one Reset
    /// (or none, when the owner of the collection already suppresses its notifications).
    /// </summary>
    public static void ReplaceAll(
        ObservableCollectionEx<DualListSelectorItem> items,
        List<DualListSelectorItem> content)
    {
        var wasSuppressed = items.SuppressOnChangedNotification;
        items.SuppressOnChangedNotification = true;

        try
        {
            items.Clear();

            foreach (var item in content)
            {
                items.Add(item);
            }
        }
        finally
        {
            items.SuppressOnChangedNotification = wasSuppressed;
        }
    }

    /// <summary>
    /// Whether an item may leave the selected list: enabled and not locked.
    /// </summary>
    public static bool CanLeaveSelected(DualListSelectorItem item)
        => item is { IsEnabled: true, IsLocked: false };

    /// <summary>
    /// The highlighted rows of a list box.
    /// </summary>
    public static List<DualListSelectorItem> GetHighlighted(ListBox? listBox)
        => listBox is null
            ? []
            : listBox.SelectedItems.Cast<DualListSelectorItem>().ToList();

    /// <summary>
    /// Maps a slot in the shown rows (filtered, grouped) to an insert index in the underlying collection.
    /// </summary>
    public static int ToCollectionInsertIndex(
        ListBox listBox,
        ObservableCollection<DualListSelectorItem> items,
        int viewInsertIndex)
    {
        var shown = listBox.Items;

        if (viewInsertIndex < 0)
        {
            return -1;
        }

        if (viewInsertIndex < shown.Count &&
            shown[viewInsertIndex] is DualListSelectorItem anchor)
        {
            var index = items.IndexOf(anchor);
            if (index >= 0)
            {
                return index;
            }
        }

        if (shown.Count > 0 &&
            shown[shown.Count - 1] is DualListSelectorItem last)
        {
            var index = items.IndexOf(last);
            if (index >= 0)
            {
                return index + 1;
            }
        }

        return items.Count;
    }

    /// <summary>
    /// Converts an insertion index (insert before that item) into the target index for
    /// <see cref="ObservableCollection{T}.Move"/>, which removes the dragged item before inserting it.
    /// </summary>
    public static int GetReorderTargetIndex(
        int oldIndex,
        int insertIndex,
        int count)
    {
        var target = insertIndex > oldIndex
            ? insertIndex - 1
            : insertIndex;

        return System.Math.Clamp(target, 0, System.Math.Max(0, count - 1));
    }
}