namespace Atc.Wpf.Network.Scanner;

/// <summary>
/// Displays the network scanner results as a sortable list of discovered network hosts,
/// with a busy overlay showing scan progress.
/// </summary>
public partial class NetworkScannerView
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NetworkScannerView"/> class.
    /// </summary>
    public NetworkScannerView()
        => InitializeComponent();

    /// <summary>
    /// One handler for every column header: a binding per header would be resolved before the
    /// headers join the view's tree, and log a data binding error for each of them. The view reads
    /// the header and hands the view model the column's key, its <c>Tag</c>; the padding header after
    /// the last column is no column.
    /// </summary>
    private void OnColumnHeaderClick(
        object sender,
        RoutedEventArgs e)
    {
        if (e.OriginalSource is not GridViewColumnHeader header ||
            header.Role == GridViewColumnHeaderRole.Padding ||
            DataContext is not NetworkScannerViewModel viewModel)
        {
            return;
        }

        var columnKey = header.Tag?.ToString();
        if (string.IsNullOrEmpty(columnKey) ||
            !viewModel.SortCommand.CanExecute(columnKey))
        {
            return;
        }

        viewModel.SortCommand.Execute(columnKey);
    }
}