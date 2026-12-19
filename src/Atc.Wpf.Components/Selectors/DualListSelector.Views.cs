namespace Atc.Wpf.Components.Selectors;

/// <content>
/// The collection views of the two lists: the filter boxes, grouping and virtualization, and a view made again
/// for a new collection.
/// </content>
public sealed partial class DualListSelector
{
    private static void OnIsVirtualizingChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => (d as DualListSelector)?.ApplyVirtualization();

    private static void OnGroupMemberPathChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => (d as DualListSelector)?.ApplyGrouping();

    private void ApplyVirtualization()
    {
        foreach (var listBox in new[] { availableListBox, selectedListBox })
        {
            if (listBox is null)
            {
                continue;
            }

            VirtualizingPanel.SetIsVirtualizing(listBox, IsVirtualizing);
            VirtualizingPanel.SetIsVirtualizingWhenGrouping(listBox, IsVirtualizing);
            VirtualizingPanel.SetVirtualizationMode(
                listBox,
                IsVirtualizing ? VirtualizationMode.Recycling : VirtualizationMode.Standard);

            if (IsVirtualizing)
            {
                ScrollViewer.SetCanContentScroll(listBox, true);
            }
            else
            {
                listBox.ClearValue(ScrollViewer.CanContentScrollProperty);
            }
        }
    }

    private void ApplyGrouping()
    {
        ApplyGrouping(AvailableItems);
        ApplyGrouping(SelectedItems);
    }

    private void ApplyGrouping(
        ObservableCollection<DualListSelectorItem>? items)
    {
        if (items is null)
        {
            return;
        }

        var view = GetView(items);
        if (view is null || !view.CanGroup)
        {
            return;
        }

        var path = !string.IsNullOrWhiteSpace(GroupMemberPath)
            ? GroupMemberPath
            : items.Any(i => i.Group is not null)
                ? nameof(DualListSelectorItem.Group)
                : null;

        var current = view.GroupDescriptions.OfType<OwnGroupDescription>().ToList();
        if (current.Count == 1 && string.Equals(current[0].PropertyName, path, StringComparison.Ordinal))
        {
            return;
        }

        if (current.Count == 0 && path is null)
        {
            return;
        }

        foreach (var description in current)
        {
            view.GroupDescriptions.Remove(description);
        }

        if (path is not null)
        {
            view.GroupDescriptions.Add(new OwnGroupDescription(path));
        }
    }

    private void ScheduleGroupingCheck()
    {
        if (isGroupingPending || !string.IsNullOrWhiteSpace(GroupMemberPath))
        {
            return;
        }

        // Changing the group descriptions while the collection is raising CollectionChanged would race the
        // view's own handler, so the check runs right after the change.
        isGroupingPending = true;
        _ = Dispatcher.BeginInvoke(
            DispatcherPriority.DataBind,
            () =>
            {
                isGroupingPending = false;
                ApplyGrouping();
            });
    }

    private void OnAvailableFilterTextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        ApplyFilter(AvailableItems, availableFilterTextBox?.Text);
        UpdateItemCounts();
    }

    private void OnSelectedFilterTextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        ApplyFilter(SelectedItems, selectedFilterTextBox?.Text);
        UpdateItemCounts();
    }

    private void ApplyFilter(
        ObservableCollection<DualListSelectorItem> items,
        string? filterText)
    {
        var view = GetView(items);
        if (view is null)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(filterText))
        {
            view.Filter = null;
        }
        else
        {
            view.Filter = obj =>
                obj is DualListSelectorItem item &&
                item.Name.Contains(filterText, StringComparison.OrdinalIgnoreCase);
        }
    }

    private void ClearFilters()
    {
        if (availableFilterTextBox is not null)
        {
            availableFilterTextBox.Text = string.Empty;
        }

        if (selectedFilterTextBox is not null)
        {
            selectedFilterTextBox.Text = string.Empty;
        }
    }

    /// <summary>
    /// Gives a list its own collection view, so the filter and the grouping never touch the collection's
    /// default view (shared with every other control bound to the same collection).
    /// </summary>
    private void ReplaceView(
        bool isAvailable,
        ObservableCollection<DualListSelectorItem>? items)
    {
        var oldView = isAvailable ? availableView : selectedView;
        var newView = items is null ? null : new ListCollectionView(items);

        if (isAvailable)
        {
            availableView = newView;
        }
        else
        {
            selectedView = newView;
        }

        if (items is not null)
        {
            ApplyGrouping(items);
            ApplyFilter(items, isAvailable ? availableFilterTextBox?.Text : selectedFilterTextBox?.Text);
        }

        var listBox = isAvailable ? availableListBox : selectedListBox;
        if (listBox is not null)
        {
            listBox.ItemsSource = newView;
        }

        oldView?.DetachFromSourceCollection();
    }

    private void RestoreView(
        bool isAvailable,
        ObservableCollection<DualListSelectorItem>? items,
        ListBox? listBox,
        List<DualListSelectorItem>? highlight)
    {
        ReplaceView(isAvailable, items);

        if (listBox is null || highlight is null || items is null)
        {
            return;
        }

        foreach (var item in highlight.Where(listBox.Items.Contains))
        {
            listBox.SelectedItems.Add(item);
        }
    }

    private ListCollectionView? GetView(
        ObservableCollection<DualListSelectorItem>? items)
    {
        if (items is null)
        {
            return null;
        }

        if (availableView is not null && ReferenceEquals(availableView.SourceCollection, items))
        {
            return availableView;
        }

        return selectedView is not null && ReferenceEquals(selectedView.SourceCollection, items)
            ? selectedView
            : null;
    }

    /// <summary>
    /// A group description added by this control, so it can tell its own grouping from one a consumer added to the view.
    /// </summary>
    private sealed class OwnGroupDescription : PropertyGroupDescription
    {
        public OwnGroupDescription(string propertyName)
            : base(propertyName)
        {
        }
    }
}