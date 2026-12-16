namespace Atc.Wpf.Components.Selectors;

/// <content>
/// Dragging items between the lists and within the selected list: the drag, the drop target's line and the drop.
/// </content>
public sealed partial class DualListSelector
{
    /// <summary>
    /// Whether dropping <paramref name="items"/> on the selected list is allowed: a transfer from the available list
    /// must fit <see cref="MaxSelectedCount"/>; a reorder inside the selected list is always allowed.
    /// </summary>
    internal bool CanDropOnSelected(
        IReadOnlyCollection<DualListSelectorItem> items,
        bool fromAvailable)
        => !fromAvailable || FitsLimit(items.Count(i => i.IsEnabled));

    /// <summary>
    /// Handles a drop on the selected list: a transfer from the available list (inserted at the drop slot),
    /// or the reorder of one item inside the selected list.
    /// </summary>
    /// <param name="items">The dragged items.</param>
    /// <param name="fromAvailable">Whether the drag started in the available list.</param>
    /// <param name="viewInsertIndex">The drop slot ("insert before the shown row at this index") in the shown, filtered and grouped, rows.</param>
    internal void DropOnSelected(
        IReadOnlyList<DualListSelectorItem> items,
        bool fromAvailable,
        int viewInsertIndex)
    {
        if (items.Count == 0 || selectedListBox is null)
        {
            return;
        }

        var insertIndex = DualListItemOperations.ToCollectionInsertIndex(selectedListBox, SelectedItems, viewInsertIndex);

        if (fromAvailable)
        {
            if (CanDropOnSelected(items, fromAvailable: true))
            {
                TransferToSelected(items, insertIndex, clearFilters: false);
            }

            return;
        }

        if (items.Count != 1)
        {
            return;
        }

        var item = items[0];
        var oldIndex = SelectedItems.IndexOf(item);
        var dropIndex = DualListItemOperations.GetReorderTargetIndex(oldIndex, insertIndex, SelectedItems.Count);

        if (oldIndex != dropIndex && oldIndex >= 0)
        {
            SelectedItems.Move(oldIndex, dropIndex);
            selectedListBox.SelectedItem = item;
            RecalculateSortOrder();
            ItemsReordered?.Invoke(
                this,
                new DualListSelectorItemsReorderedEventArgs(item, oldIndex, dropIndex));
        }

        selectedListBox.Focus();
    }

    /// <summary>
    /// Handles a drop on the available list: items dragged from the selected list go back, except locked ones.
    /// </summary>
    internal void DropOnAvailable(
        IReadOnlyList<DualListSelectorItem> items,
        bool fromSelected)
    {
        if (fromSelected)
        {
            TransferToAvailable(items, clearFilters: false, focusAvailable: true);
        }
    }

    private void SetupDragDrop()
    {
        if (availableListBox is not null)
        {
            availableListBox.PreviewMouseLeftButtonDown += OnListBoxPreviewMouseLeftButtonDown;
            availableListBox.PreviewMouseMove += OnListBoxPreviewMouseMove;
            availableListBox.Drop += OnAvailableListBoxDrop;
            availableListBox.DragOver += OnListBoxDragOver;
            availableListBox.DragEnter += OnListBoxDragEnter;
            availableListBox.DragLeave += OnListBoxDragLeave;
        }

        if (selectedListBox is not null)
        {
            selectedListBox.PreviewMouseLeftButtonDown += OnListBoxPreviewMouseLeftButtonDown;
            selectedListBox.PreviewMouseMove += OnListBoxPreviewMouseMove;
            selectedListBox.Drop += OnSelectedListBoxDrop;
            selectedListBox.DragOver += OnListBoxDragOver;
            selectedListBox.DragEnter += OnListBoxDragEnter;
            selectedListBox.DragLeave += OnListBoxDragLeave;
        }
    }

    private void OnListBoxPreviewMouseLeftButtonDown(
        object sender,
        MouseButtonEventArgs e)
    {
        if (AllowDragDrop)
        {
            dragStartPoint = e.GetPosition(null);
        }
    }

    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK - Drag initiation with adorner setup.")]
    private void OnListBoxPreviewMouseMove(
        object sender,
        MouseEventArgs e)
    {
        if (!AllowDragDrop ||
            e.LeftButton != MouseButtonState.Pressed ||
            dragStartPoint is null ||
            sender is not ListBox listBox)
        {
            return;
        }

        var currentPoint = e.GetPosition(null);
        var diff = currentPoint - dragStartPoint.Value;

        if (System.Math.Abs(diff.X) <= SystemParameters.MinimumHorizontalDragDistance &&
            System.Math.Abs(diff.Y) <= SystemParameters.MinimumVerticalDragDistance)
        {
            return;
        }

        if (listBox.SelectedItem is not DualListSelectorItem item)
        {
            return;
        }

        var dragItems = listBox.SelectedItems
            .Cast<DualListSelectorItem>()
            .ToList();

        dragStartPoint = null;
        dragSourceListBox = listBox;

        if (listBox.ItemContainerGenerator.ContainerFromItem(item) is ListBoxItem container)
        {
            var adornerLayer = AdornerLayer.GetAdornerLayer(listBox);
            if (adornerLayer is not null)
            {
                dragAdorner = new DragDropAdorner(listBox, container);
                adornerLayer.Add(dragAdorner);
            }
        }

        System.Windows.DragDrop.DoDragDrop(listBox, dragItems, DragDropEffects.Move);
        RemoveDragAdorners();
    }

    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK - Drag over with adorner updates.")]
    private void OnListBoxDragOver(
        object sender,
        DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(typeof(List<DualListSelectorItem>)))
        {
            e.Effects = DragDropEffects.None;
            e.Handled = true;
            return;
        }

        e.Handled = true;

        if (sender is not ListBox targetListBox)
        {
            e.Effects = DragDropEffects.Move;
            return;
        }

        if (IsDropRefused(targetListBox, e.Data.GetData(typeof(List<DualListSelectorItem>)) as List<DualListSelectorItem>))
        {
            e.Effects = DragDropEffects.None;
            return;
        }

        e.Effects = DragDropEffects.Move;

        if (dragAdorner is not null)
        {
            var position = e.GetPosition(dragAdorner.AdornedElement);
            dragAdorner.UpdatePosition(position);
        }

        if (ReferenceEquals(sender, selectedListBox) &&
            ReferenceEquals(dragSourceListBox, selectedListBox))
        {
            var adornerLayer = AdornerLayer.GetAdornerLayer(targetListBox);
            if (adornerLayer is not null)
            {
                var dropIndex = DragDropHelper.GetInsertIndex(targetListBox, e);

                if (dropIndicatorAdorner is null)
                {
                    dropIndicatorAdorner = new DropTargetInsertionAdorner(targetListBox);
                    adornerLayer.Add(dropIndicatorAdorner);
                }

                var yPosition = DragDropHelper.GetDropIndicatorY(targetListBox, dropIndex);
                dropIndicatorAdorner.UpdatePosition(yPosition);
            }
        }
        else if (dropIndicatorAdorner is not null)
        {
            var adornerLayer = AdornerLayer.GetAdornerLayer(dropIndicatorAdorner.AdornedElement);
            adornerLayer?.Remove(dropIndicatorAdorner);
            dropIndicatorAdorner = null;
        }
    }

    private bool IsDropRefused(
        ListBox targetListBox,
        List<DualListSelectorItem>? items)
    {
        if (items is null || items.Count == 0)
        {
            return false;
        }

        if (ReferenceEquals(targetListBox, selectedListBox) &&
            ReferenceEquals(dragSourceListBox, availableListBox))
        {
            return !CanDropOnSelected(items, fromAvailable: true);
        }

        return ReferenceEquals(targetListBox, availableListBox) &&
               ReferenceEquals(dragSourceListBox, selectedListBox) &&
               !items.Exists(DualListItemOperations.CanLeaveSelected);
    }

    private static void OnListBoxDragEnter(
        object sender,
        DragEventArgs e)
    {
        if (sender is ListBox listBox &&
            e.Data.GetDataPresent(typeof(List<DualListSelectorItem>)))
        {
            listBox.BorderBrush = listBox.TryFindResource("AtcApps.Brushes.Accent") as Brush
                ?? SystemColors.HighlightBrush;
        }
    }

    private static void OnListBoxDragLeave(
        object sender,
        DragEventArgs e)
    {
        if (sender is ListBox listBox)
        {
            listBox.BorderBrush = listBox.TryFindResource("AtcApps.Brushes.Gray6") as Brush
                ?? SystemColors.ActiveBorderBrush;
        }
    }

    private void OnAvailableListBoxDrop(
        object sender,
        DragEventArgs e)
    {
        RemoveDragAdorners();
        ResetListBoxBorder(sender as ListBox);

        if (e.Data.GetData(typeof(List<DualListSelectorItem>)) is not List<DualListSelectorItem> items ||
            items.Count == 0)
        {
            return;
        }

        DropOnAvailable(items, ReferenceEquals(dragSourceListBox, selectedListBox));

        dragSourceListBox = null;
        e.Handled = true;
    }

    private void OnSelectedListBoxDrop(
        object sender,
        DragEventArgs e)
    {
        RemoveDragAdorners();
        ResetListBoxBorder(sender as ListBox);

        if (e.Data.GetData(typeof(List<DualListSelectorItem>)) is not List<DualListSelectorItem> items ||
            items.Count == 0 ||
            selectedListBox is null)
        {
            return;
        }

        var fromAvailable = ReferenceEquals(dragSourceListBox, availableListBox);
        if (fromAvailable || ReferenceEquals(dragSourceListBox, selectedListBox))
        {
            DropOnSelected(items, fromAvailable, DragDropHelper.GetInsertIndex(selectedListBox, e));
        }

        dragSourceListBox = null;
        e.Handled = true;
    }

    private static void ResetListBoxBorder(ListBox? listBox)
    {
        if (listBox is null)
        {
            return;
        }

        listBox.BorderBrush = listBox.TryFindResource("AtcApps.Brushes.Gray6") as Brush
            ?? SystemColors.ActiveBorderBrush;
    }

    private static bool IsSourcedFrom(
        RoutedEventArgs e,
        ListBox? listBox)
    {
        if (listBox is null || e.OriginalSource is not DependencyObject source)
        {
            return false;
        }

        var parent = source;
        while (parent is not null)
        {
            if (ReferenceEquals(parent, listBox))
            {
                return true;
            }

            parent = VisualTreeHelper.GetParent(parent);
        }

        return false;
    }

    private static bool IsMouseOverListBoxItem(
        ListBox listBox,
        MouseButtonEventArgs e)
    {
        if (e.OriginalSource is not DependencyObject source)
        {
            return false;
        }

        var parent = source;
        while (parent is not null)
        {
            if (parent is ListBoxItem)
            {
                return true;
            }

            if (ReferenceEquals(parent, listBox))
            {
                return false;
            }

            parent = VisualTreeHelper.GetParent(parent);
        }

        return false;
    }

    /// <summary>
    /// Converts an insertion index into the target index for <see cref="ObservableCollection{T}.Move"/> (see
    /// <see cref="DualListItemOperations.GetReorderTargetIndex"/>).
    /// </summary>
    internal static int GetReorderTargetIndex(
        int oldIndex,
        int insertIndex,
        int count)
        => DualListItemOperations.GetReorderTargetIndex(oldIndex, insertIndex, count);

    private void RemoveDragAdorners()
    {
        if (dragAdorner is not null)
        {
            var adornerLayer = AdornerLayer.GetAdornerLayer(dragAdorner.AdornedElement);
            adornerLayer?.Remove(dragAdorner);
            dragAdorner = null;
        }

        if (dropIndicatorAdorner is not null)
        {
            var adornerLayer = AdornerLayer.GetAdornerLayer(dropIndicatorAdorner.AdornedElement);
            adornerLayer?.Remove(dropIndicatorAdorner);
            dropIndicatorAdorner = null;
        }
    }
}