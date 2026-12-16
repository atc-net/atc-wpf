namespace Atc.Wpf.Controls.DataGrids.Internal;

/// <content>
/// The keys and the context menu of the grid's column headers.
/// </content>
internal sealed partial class DataGridFilterState
{
    /// <summary>
    /// Handles Alt+Down: on a filter button it opens that column's filter, elsewhere in the grid the filter of the
    /// current column. Returns whether the key was handled.
    /// </summary>
    public bool HandleKey(
        Key key,
        Key systemKey,
        object? originalSource)
    {
        if (key != Key.System || systemKey != Key.Down || !DataGridFilter.GetIsEnabled(grid))
        {
            return false;
        }

        if (originalSource is DataGridFilterButton { Column: { } buttonColumn } button)
        {
            if (!DataGridFilter.CanFilterColumn(grid, buttonColumn))
            {
                return false;
            }

            OpenPopup(buttonColumn, button);
            return true;
        }

        // Only from a cell (or the grid itself): an editing combo box or date picker keeps its own Alt+Down.
        if (originalSource is (DataGridCell or DataGrid) &&
            grid.CurrentColumn is { } column &&
            DataGridFilter.CanFilterColumn(grid, column))
        {
            DataGridFilter.OpenColumnFilter(grid, column);
            return true;
        }

        return false;
    }

    private void OnGridPreviewKeyDown(
        object sender,
        KeyEventArgs e)
    {
        if (HandleKey(e.Key, e.SystemKey, e.OriginalSource))
        {
            e.Handled = true;
        }
    }

    private void OnGridContextMenuOpening(
        object sender,
        ContextMenuEventArgs e)
    {
        if (!DataGridFilter.GetShowColumnChooser(grid) ||
            e.OriginalSource is not DependencyObject source ||
            FindHeader(source) is not { } header)
        {
            return;
        }

        e.Handled = true;
        var menu = DataGridFilter.CreateColumnChooserMenu(grid);
        menu.PlacementTarget = header;
        menu.Placement = PlacementMode.MousePoint;
        menu.IsOpen = true;
    }

    private static DataGridColumnHeader? FindHeader(DependencyObject? element)
    {
        while (element is not null and not DataGrid)
        {
            if (element is DataGridColumnHeader header)
            {
                return header.Column is null ? null : header;
            }

            element = element is Visual or System.Windows.Media.Media3D.Visual3D
                ? VisualTreeHelper.GetParent(element)
                : LogicalTreeHelper.GetParent(element);
        }

        return null;
    }
}