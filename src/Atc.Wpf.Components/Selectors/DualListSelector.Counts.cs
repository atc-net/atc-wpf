using DualListSelectorStrings = Atc.Wpf.Components.Resources.DualListSelector;

namespace Atc.Wpf.Components.Selectors;

/// <content>
/// The counts in the headers and under the lists, the empty texts, and the select-all check boxes.
/// </content>
public sealed partial class DualListSelector
{
    /// <summary>
    /// Gets how many times the item counts, empty texts and header counts were brought up to date (a test hook for bulk transfers).
    /// </summary>
    internal int ItemCountUpdateCount { get; private set; }

    /// <summary>
    /// The "Select all" check box of a list: checks every shown, enabled row, or unchecks all when they all are checked.
    /// </summary>
    internal void ToggleSelectAll(ListBox? listBox)
    {
        if (listBox is null || listBox.SelectionMode == SelectionMode.Single)
        {
            return;
        }

        var shownEnabled = listBox.Items.OfType<DualListSelectorItem>().Count(i => i.IsEnabled);
        var checkedEnabled = listBox.SelectedItems.OfType<DualListSelectorItem>().Count(i => i.IsEnabled);

        if (shownEnabled > 0 && checkedEnabled >= shownEnabled)
        {
            listBox.UnselectAll();
        }
        else
        {
            listBox.SelectAll();

            foreach (var disabled in listBox.SelectedItems.OfType<DualListSelectorItem>().Where(i => !i.IsEnabled).ToList())
            {
                listBox.SelectedItems.Remove(disabled);
            }
        }

        UpdateHeaderCounts();
    }

    private void OnSelectAllToggled(
        object sender,
        RoutedEventArgs e)
    {
        // A click (or the UI Automation Toggle) changes IsChecked; the control then sets the state from the list.
        if (!isSyncingSelectAll)
        {
            ToggleSelectAll(ReferenceEquals(sender, availableSelectAll) ? availableListBox : selectedListBox);
        }
    }

    private void UpdateHeaderCounts()
    {
        if (transferDepth > 0)
        {
            return;
        }

        UpdateHeaderCount(AvailableItems, availableListBox, availableSelectAll, availableHeaderCount);
        UpdateHeaderCount(SelectedItems, selectedListBox, selectedSelectAll, selectedHeaderCount);
    }

    private void UpdateHeaderCount(
        ObservableCollection<DualListSelectorItem>? items,
        ListBox? listBox,
        CheckBox? selectAll,
        TextBlock? headerCount)
    {
        if (items is null || listBox is null || ItemSelectionStyle != DualListItemSelectionStyle.CheckBox)
        {
            return;
        }

        // Counted from the collection and the filter rather than from the list box, which may not have
        // processed a collection change yet when this runs.
        var (shown, shownEnabled) = CountShown(items);

        var checkedCount = listBox.SelectedItems.Count;
        var checkedEnabled = listBox.SelectedItems.OfType<DualListSelectorItem>().Count(i => i.IsEnabled);

        if (selectAll is not null)
        {
            bool? state = checkedEnabled == 0
                ? false
                : checkedEnabled >= shownEnabled
                    ? true
                    : null;
            isSyncingSelectAll = true;

            try
            {
                selectAll.SetCurrentValue(ToggleButton.IsCheckedProperty, state);
                selectAll.SetCurrentValue(
                    IsEnabledProperty,
                    shownEnabled > 0 && listBox.SelectionMode != SelectionMode.Single);
            }
            finally
            {
                isSyncingSelectAll = false;
            }
        }

        var countText = string.Format(
            CultureInfo.CurrentCulture,
            HeaderCountFormat ?? DualListSelectorStrings.HeaderCountFormat2,
            checkedCount,
            shown);

        if (headerCount is not null)
        {
            headerCount.Text = countText;
        }

        // Text inside a template is hidden from UI Automation, so the count is also the help text of the check box.
        if (selectAll is not null)
        {
            System.Windows.Automation.AutomationProperties.SetHelpText(selectAll, countText);
        }
    }

    private (int Shown, int ShownEnabled) CountShown(
        ObservableCollection<DualListSelectorItem> items)
    {
        var filter = GetView(items)?.Filter;
        var shown = 0;
        var shownEnabled = 0;

        foreach (var item in items)
        {
            if (filter is not null && !filter(item))
            {
                continue;
            }

            shown++;

            if (item.IsEnabled)
            {
                shownEnabled++;
            }
        }

        return (shown, shownEnabled);
    }

    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK - Item count and empty text update.")]
    private void UpdateItemCounts()
    {
        // A transfer brings the counts up to date once, when it is done.
        if (transferDepth > 0)
        {
            return;
        }

        ItemCountUpdateCount++;

        if (availableItemCount is not null)
        {
            var view = GetView(AvailableItems);
            availableItemCount.Visibility = ShowItemCount
                ? Visibility.Visible
                : Visibility.Collapsed;

            if (view is not null && view.Filter is not null)
            {
                var filteredCount = view.Cast<object>().Count();
                availableItemCount.Text = string.Format(
                    CultureInfo.CurrentCulture,
                    DualListSelectorStrings.ItemCountFilteredFormat2,
                    filteredCount,
                    AvailableItems.Count);
            }
            else
            {
                availableItemCount.Text = string.Format(
                    CultureInfo.CurrentCulture,
                    DualListSelectorStrings.ItemCountFormat1,
                    AvailableItems.Count);
            }
        }

        if (selectedItemCount is not null)
        {
            var view = GetView(SelectedItems);
            selectedItemCount.Visibility = ShowItemCount || MaxSelectedCount is not null
                ? Visibility.Visible
                : Visibility.Collapsed;

            if (MaxSelectedCount is { } max)
            {
                selectedItemCount.Text = string.Format(
                    CultureInfo.CurrentCulture,
                    Atc.Wpf.Resources.Miscellaneous.CountOfMax2,
                    SelectedItems.Count,
                    max);
            }
            else if (view?.Filter is not null)
            {
                var filteredCount = view.Cast<object>().Count();
                selectedItemCount.Text = string.Format(
                    CultureInfo.CurrentCulture,
                    DualListSelectorStrings.ItemCountFilteredFormat2,
                    filteredCount,
                    SelectedItems.Count);
            }
            else
            {
                selectedItemCount.Text = string.Format(
                    CultureInfo.CurrentCulture,
                    DualListSelectorStrings.ItemCountFormat1,
                    SelectedItems.Count);
            }
        }

        UpdateEmptyText(AvailableItems, availableEmptyText);
        UpdateEmptyText(SelectedItems, selectedEmptyText);
        UpdateHeaderCounts();
    }

    private void UpdateEmptyText(
        ObservableCollection<DualListSelectorItem> items,
        TextBlock? emptyText)
    {
        if (emptyText is null)
        {
            return;
        }

        var view = GetView(items);
        if (view?.Filter is not null && items.Count > 0)
        {
            var filteredCount = view.Cast<object>().Count();
            emptyText.Visibility = filteredCount == 0
                ? Visibility.Visible
                : Visibility.Collapsed;
        }
        else
        {
            emptyText.Visibility = Visibility.Collapsed;
        }
    }
}