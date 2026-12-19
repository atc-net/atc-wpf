namespace Atc.Wpf.Network.Scanner;

/// <content>
/// Sorting the hosts by a column header.
/// </content>
public partial class NetworkScannerViewModel
{
    /// <summary>
    /// Sorts the hosts by the column whose key is the command parameter: the property path of a column header's
    /// <c>Tag</c>, such as <c>Hostname</c> or <c>PingStatus.Status</c>. The same key again turns the direction; another
    /// key sorts ascending by it. A parameter that is not a string, or an empty key, leaves the sort alone.
    /// </summary>
    /// <param name="parameter">The column's key.</param>
    [RelayCommand]
    private void Sort(object parameter)
    {
        // Keyed on the column's tag, not the header: a template or theme change makes the headers again.
        if (parameter is not string columnBinding ||
            string.IsNullOrWhiteSpace(columnBinding))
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