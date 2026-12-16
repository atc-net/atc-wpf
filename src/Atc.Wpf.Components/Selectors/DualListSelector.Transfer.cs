namespace Atc.Wpf.Components.Selectors;

/// <content>
/// Moving items between the lists and within the selected list: the limit, locked items, the sort order and
/// the ItemsTransferred event.
/// </content>
public sealed partial class DualListSelector
{
    internal void MoveToSelected()
        => TransferToSelected(DualListItemOperations.GetHighlighted(availableListBox), insertIndex: -1, clearFilters: false);

    internal void MoveToAvailable()
        => TransferToAvailable(DualListItemOperations.GetHighlighted(selectedListBox), clearFilters: false, focusAvailable: true);

    internal void MoveAllToSelected()
        => TransferToSelected(GetMoveAllCandidates(availableListBox, AvailableItems), insertIndex: -1, clearFilters: true);

    internal void MoveAllToAvailable()
        => TransferToAvailable(GetMoveAllCandidates(selectedListBox, SelectedItems), clearFilters: true, focusAvailable: true);

    /// <summary>
    /// Returns one item from the selected list to the available list (the × button in one-way mode). Locked items stay.
    /// </summary>
    internal void RemoveFromSelected(DualListSelectorItem item)
    {
        if (CanRemoveFromSelected(item))
        {
            TransferToAvailable([item], clearFilters: false, focusAvailable: false);
        }
    }

    internal bool CanRemoveFromSelected(object? parameter)
        => parameter is DualListSelectorItem item &&
           DualListItemOperations.CanLeaveSelected(item) &&
           SelectedItems.Contains(item);

    private bool TransferToSelected(
        IEnumerable<DualListSelectorItem> candidates,
        int insertIndex,
        bool clearFilters)
    {
        var itemsToMove = candidates
            .Where(i => i.IsEnabled)
            .ToList();

        if (itemsToMove.Count == 0 || !FitsLimit(itemsToMove.Count))
        {
            return false;
        }

        Transfer(itemsToMove, availableListBox, AvailableItems, SelectedItems, insertIndex, clearFilters);
        RaiseItemsTransferred(itemsToMove, DualListSelectorTransferDirection.ToSelected);
        selectedListBox?.Focus();
        return true;
    }

    private bool TransferToAvailable(
        IEnumerable<DualListSelectorItem> candidates,
        bool clearFilters,
        bool focusAvailable)
    {
        var itemsToMove = candidates
            .Where(DualListItemOperations.CanLeaveSelected)
            .ToList();

        if (itemsToMove.Count == 0)
        {
            return false;
        }

        Transfer(itemsToMove, selectedListBox, SelectedItems, AvailableItems, insertIndex: -1, clearFilters);
        RaiseItemsTransferred(itemsToMove, DualListSelectorTransferDirection.ToAvailable);

        if (focusAvailable)
        {
            availableListBox?.Focus();
        }
        else
        {
            selectedListBox?.Focus();
        }

        return true;
    }

    /// <summary>
    /// Moves <paramref name="itemsToMove"/> (in that order) from <paramref name="source"/> to <paramref name="target"/>,
    /// at <paramref name="insertIndex"/> or at the end. The counts are brought up to date once, after the move,
    /// and each list gets one Reset when its collection is an <see cref="ObservableCollectionEx{T}"/>.
    /// </summary>
    private void Transfer(
        List<DualListSelectorItem> itemsToMove,
        ListBox? sourceListBox,
        ObservableCollection<DualListSelectorItem> source,
        ObservableCollection<DualListSelectorItem> target,
        int insertIndex,
        bool clearFilters)
    {
        var moving = new HashSet<DualListSelectorItem>(itemsToMove, ReferenceEqualityComparer.Instance);

        transferDepth++;

        try
        {
            var keptHighlight = DualListItemOperations.DropHighlight(sourceListBox, moving);
            DualListItemOperations.RemoveItems(source, moving);
            DualListItemOperations.InsertItems(target, itemsToMove, insertIndex);
            DualListItemOperations.RestoreHighlight(sourceListBox, keptHighlight);

            if (clearFilters)
            {
                ClearFilters();
            }

            RecalculateSortOrder();
        }
        finally
        {
            transferDepth--;
        }

        UpdateItemCounts();
        OnSelectedListChanged();
    }

    private bool FitsLimit(int addCount)
        => MaxSelectedCount is not { } max || SelectedItems.Count + addCount <= max;

    /// <summary>
    /// "Move all" moves the highlighted items when two or more are highlighted, otherwise every shown (filtered) item.
    /// </summary>
    private List<DualListSelectorItem> GetMoveAllCandidates(
        ListBox? listBox,
        ObservableCollection<DualListSelectorItem> items)
    {
        if ((listBox?.SelectedItems.Count ?? 0) >= 2)
        {
            return DualListItemOperations.GetHighlighted(listBox);
        }

        var view = GetView(items);
        return view is not null && view.Filter is not null
            ? view.Cast<DualListSelectorItem>().ToList()
            : items.ToList();
    }

    internal void MoveToTop()
    {
        if (selectedListBox is null ||
            selectedListBox.SelectedItems.Count != 1)
        {
            return;
        }

        var item = (DualListSelectorItem)selectedListBox.SelectedItem!;
        var oldIndex = SelectedItems.IndexOf(item);
        if (oldIndex <= 0)
        {
            return;
        }

        SelectedItems.Move(oldIndex, 0);
        selectedListBox.SelectedItem = item;
        RecalculateSortOrder();
        ItemsReordered?.Invoke(
            this,
            new DualListSelectorItemsReorderedEventArgs(item, oldIndex, 0));
        selectedListBox.Focus();
    }

    internal void MoveUp()
    {
        if (selectedListBox is null ||
            selectedListBox.SelectedItems.Count != 1)
        {
            return;
        }

        var item = (DualListSelectorItem)selectedListBox.SelectedItem!;
        var oldIndex = SelectedItems.IndexOf(item);
        if (oldIndex <= 0)
        {
            return;
        }

        var newIndex = oldIndex - 1;
        SelectedItems.Move(oldIndex, newIndex);
        selectedListBox.SelectedItem = item;
        RecalculateSortOrder();
        ItemsReordered?.Invoke(
            this,
            new DualListSelectorItemsReorderedEventArgs(item, oldIndex, newIndex));
        selectedListBox.Focus();
    }

    internal void MoveDown()
    {
        if (selectedListBox is null ||
            selectedListBox.SelectedItems.Count != 1)
        {
            return;
        }

        var item = (DualListSelectorItem)selectedListBox.SelectedItem!;
        var oldIndex = SelectedItems.IndexOf(item);
        if (oldIndex < 0 || oldIndex >= SelectedItems.Count - 1)
        {
            return;
        }

        var newIndex = oldIndex + 1;
        SelectedItems.Move(oldIndex, newIndex);
        selectedListBox.SelectedItem = item;
        RecalculateSortOrder();
        ItemsReordered?.Invoke(
            this,
            new DualListSelectorItemsReorderedEventArgs(item, oldIndex, newIndex));
        selectedListBox.Focus();
    }

    internal void MoveToBottom()
    {
        if (selectedListBox is null ||
            selectedListBox.SelectedItems.Count != 1)
        {
            return;
        }

        var item = (DualListSelectorItem)selectedListBox.SelectedItem!;
        var oldIndex = SelectedItems.IndexOf(item);
        var lastIndex = SelectedItems.Count - 1;
        if (oldIndex < 0 || oldIndex >= lastIndex)
        {
            return;
        }

        SelectedItems.Move(oldIndex, lastIndex);
        selectedListBox.SelectedItem = item;
        RecalculateSortOrder();
        ItemsReordered?.Invoke(
            this,
            new DualListSelectorItemsReorderedEventArgs(item, oldIndex, lastIndex));
        selectedListBox.Focus();
    }

    private void RecalculateSortOrder()
    {
        if (!AutoRecalculateSortOrder)
        {
            return;
        }

        for (var i = 0; i < SelectedItems.Count; i++)
        {
            SelectedItems[i].SortOrderNumber = i;
        }
    }

    private void RaiseItemsTransferred(
        List<DualListSelectorItem> items,
        DualListSelectorTransferDirection direction)
    {
        ItemsTransferred?.Invoke(
            this,
            new DualListSelectorItemsTransferredEventArgs(items, direction));
    }

    private void OnAvailableListBoxDoubleClick(
        object sender,
        MouseButtonEventArgs e)
    {
        if (availableListBox?.SelectedItem is DualListSelectorItem { IsEnabled: true } item &&
            IsMouseOverListBoxItem(availableListBox, e) &&
            TransferToSelected([item], insertIndex: -1, clearFilters: false))
        {
            e.Handled = true;
        }
    }

    private void OnSelectedListBoxDoubleClick(
        object sender,
        MouseButtonEventArgs e)
    {
        if (selectedListBox?.SelectedItem is DualListSelectorItem { IsEnabled: true } item &&
            IsMouseOverListBoxItem(selectedListBox, e) &&
            TransferToAvailable([item], clearFilters: false, focusAvailable: true))
        {
            e.Handled = true;
        }
    }
}