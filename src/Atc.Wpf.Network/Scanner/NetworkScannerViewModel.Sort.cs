namespace Atc.Wpf.Network.Scanner;

/// <content>
/// Sorting the hosts by a column header.
/// </content>
public partial class NetworkScannerViewModel
{
    [RelayCommand]
    private void Sort(object parameter)
    {
        if (parameter is not RoutedEventArgs { OriginalSource: GridViewColumnHeader headerClicked })
        {
            return;
        }

        if (headerClicked.Role == GridViewColumnHeaderRole.Padding)
        {
            return;
        }

        // Keyed on the column's tag, not the header: a template or theme change makes the headers again.
        var columnBinding = headerClicked.Tag?.ToString();
        if (string.IsNullOrEmpty(columnBinding))
        {
            return;
        }

        var direction = !string.Equals(columnBinding, lastSortBy, StringComparison.Ordinal)
            ? ListSortDirection.Ascending
            : (lastDirection == ListSortDirection.Ascending
                ? ListSortDirection.Descending
                : ListSortDirection.Ascending);

        ApplySort(columnBinding, direction);

        lastSortBy = columnBinding;
        lastDirection = direction;
    }

    internal void ApplySort(
        string sortBy,
        ListSortDirection direction)
    {
        // Changing the sort descriptions re-sorts the view; live sorting then keeps a row in place
        // when the scanner updates its sort value, instead of resetting the whole view.
        view.SortDescriptions.Clear();
        view.SortDescriptions.Add(new SortDescription(sortBy, direction));

        if (view is ICollectionViewLiveShaping { CanChangeLiveSorting: true } liveShaping)
        {
            liveShaping.LiveSortingProperties.Clear();
            liveShaping.LiveSortingProperties.Add(sortBy.Split('.')[0]);
            liveShaping.IsLiveSorting = true;
        }
    }
}