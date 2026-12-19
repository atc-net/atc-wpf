namespace Atc.Wpf.Components.Selectors;

/// <content>
/// The routed commands of the buttons and keys, and whether each can run.
/// </content>
public sealed partial class DualListSelector
{
    internal bool CanMoveToSelected()
    {
        if (availableListBox is null || availableListBox.SelectedItems.Count == 0)
        {
            return false;
        }

        return MaxSelectedCount is null ||
               FitsLimit(availableListBox.SelectedItems.Cast<DualListSelectorItem>().Count(i => i.IsEnabled));
    }

    internal bool CanMoveToAvailable()
        => selectedListBox is not null &&
           selectedListBox.SelectedItems.Cast<DualListSelectorItem>().Any(DualListItemOperations.CanLeaveSelected);

    internal bool CanMoveAllToSelected()
    {
        if (AvailableItems.Count == 0 || (availableListBox?.SelectedItems.Count ?? 0) == 1)
        {
            return false;
        }

        return MaxSelectedCount is null ||
               FitsLimit(GetMoveAllCandidates(availableListBox, AvailableItems).Count(i => i.IsEnabled));
    }

    internal bool CanMoveAllToAvailable()
        => (selectedListBox?.SelectedItems.Count ?? 0) != 1 &&
           SelectedItems.Any(DualListItemOperations.CanLeaveSelected);

    [SuppressMessage("Minor Code Smell", "S2692:Index checks should not be for positive numbers", Justification = "Intentional: index > 0 means item is not already at top.")]
    internal bool CanMoveToTop()
        => selectedListBox is { SelectedItem: DualListSelectorItem item, SelectedItems.Count: 1 } &&
           SelectedItems.IndexOf(item) > 0;

    internal bool CanMoveUp()
        => CanMoveToTop();

    internal bool CanMoveDown()
    {
        if (selectedListBox?.SelectedItem is not DualListSelectorItem item ||
            selectedListBox.SelectedItems.Count != 1)
        {
            return false;
        }

        var index = SelectedItems.IndexOf(item);
        return index >= 0 && index < SelectedItems.Count - 1;
    }

    internal bool CanMoveToBottom()
        => CanMoveDown();

    private static void OnMoveToSelectedExecuted(
        object sender,
        ExecutedRoutedEventArgs e)
        => ((DualListSelector)sender).MoveToSelected();

    private static void OnMoveToSelectedCanExecute(
        object sender,
        CanExecuteRoutedEventArgs e)
        => e.CanExecute = ((DualListSelector)sender).CanMoveToSelected();

    private static void OnMoveToAvailableExecuted(
        object sender,
        ExecutedRoutedEventArgs e)
        => ((DualListSelector)sender).MoveToAvailable();

    private static void OnMoveToAvailableCanExecute(
        object sender,
        CanExecuteRoutedEventArgs e)
        => e.CanExecute = ((DualListSelector)sender).CanMoveToAvailable();

    private static void OnMoveAllToSelectedExecuted(
        object sender,
        ExecutedRoutedEventArgs e)
        => ((DualListSelector)sender).MoveAllToSelected();

    private static void OnMoveAllToSelectedCanExecute(
        object sender,
        CanExecuteRoutedEventArgs e)
        => e.CanExecute = ((DualListSelector)sender).CanMoveAllToSelected();

    private static void OnMoveAllToAvailableExecuted(
        object sender,
        ExecutedRoutedEventArgs e)
        => ((DualListSelector)sender).MoveAllToAvailable();

    private static void OnMoveAllToAvailableCanExecute(
        object sender,
        CanExecuteRoutedEventArgs e)
        => e.CanExecute = ((DualListSelector)sender).CanMoveAllToAvailable();

    private static void OnMoveToTopExecuted(
        object sender,
        ExecutedRoutedEventArgs e)
        => ((DualListSelector)sender).MoveToTop();

    private static void OnMoveToTopCanExecute(
        object sender,
        CanExecuteRoutedEventArgs e)
        => e.CanExecute = ((DualListSelector)sender).CanMoveToTop();

    private static void OnMoveUpExecuted(
        object sender,
        ExecutedRoutedEventArgs e)
        => ((DualListSelector)sender).MoveUp();

    private static void OnMoveUpCanExecute(
        object sender,
        CanExecuteRoutedEventArgs e)
        => e.CanExecute = ((DualListSelector)sender).CanMoveUp();

    private static void OnMoveDownExecuted(
        object sender,
        ExecutedRoutedEventArgs e)
        => ((DualListSelector)sender).MoveDown();

    private static void OnMoveDownCanExecute(
        object sender,
        CanExecuteRoutedEventArgs e)
        => e.CanExecute = ((DualListSelector)sender).CanMoveDown();

    private static void OnMoveToBottomExecuted(
        object sender,
        ExecutedRoutedEventArgs e)
        => ((DualListSelector)sender).MoveToBottom();

    private static void OnMoveToBottomCanExecute(
        object sender,
        CanExecuteRoutedEventArgs e)
        => e.CanExecute = ((DualListSelector)sender).CanMoveToBottom();

    private static void OnRemoveFromSelectedExecuted(
        object sender,
        ExecutedRoutedEventArgs e)
    {
        if (e.Parameter is DualListSelectorItem item)
        {
            ((DualListSelector)sender).RemoveFromSelected(item);
            e.Handled = true;
        }
    }

    private static void OnRemoveFromSelectedCanExecute(
        object sender,
        CanExecuteRoutedEventArgs e)
        => e.CanExecute = ((DualListSelector)sender).CanRemoveFromSelected(e.Parameter);
}