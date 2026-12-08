namespace Atc.Wpf.Sample.SamplesWpfControls.DataGrids;

public partial class DataGridFilterView
{
    private readonly System.Data.DataTable ordersTable = CreateOrdersTable();
    private string? savedLayout;

    public DataGridFilterView()
    {
        InitializeComponent();

        OrdersGrid.ItemsSource = SampleOrder.Create(5_000, seed: 42);
        BigGrid.ItemsSource = SampleOrder.Create(100_000, seed: 7);
        TableGrid.ItemsSource = ordersTable.DefaultView;
        UpdateCounts();

        DataGridFilter.AddFilterChangedHandler(OrdersGrid, OnOrdersFilterChanged);
        DataGridBehaviors.SetActivateCommand(OrdersGrid, new RelayCommand<SampleOrder>(OpenOrder));
        DataGridFilter.AddFilterChangedHandler(BigGrid, OnBigFilterChanged);
        DataGridFilter.AddFilterChangedHandler(TableGrid, OnBigFilterChanged);
    }

    private void OnOrdersFilterChanged(
        object sender,
        DataGridFilterChangedEventArgs e)
    {
        var filters = string.Join(", ", e.Filters.Select(Describe));
        AppendLog(
            string.Create(
                CultureInfo.InvariantCulture,
                $"FilterChanged: rows={e.ItemCount} filters=[{filters}] search='{e.SearchText}'"));
        UpdateCounts();
    }

    private void OnAllWordsChanged(
        object sender,
        RoutedEventArgs e)
    {
        var mode = ((CheckBox)sender).IsChecked == true
            ? DataGridSearchMode.AllWords
            : DataGridSearchMode.Phrase;
        DataGridFilter.SetSearchMode(OrdersGrid, mode);
    }

    private void OpenOrder(SampleOrder order)
        => MessageBox.Show(
            Window.GetWindow(this)!,
            string.Create(
                CultureInfo.InvariantCulture,
                $"Order {order.Id}: {order.Customer}, {order.Country}, {order.Status}, {order.Amount:N2}"),
            "Open order");

    private void OnBigFilterChanged(
        object sender,
        DataGridFilterChangedEventArgs e)
        => UpdateCounts();

    private void UpdateCounts()
    {
        OrdersRowCount.Text = string.Create(CultureInfo.InvariantCulture, $"{OrdersGrid.Items.Count} rows");
        BigRowCount.Text = string.Create(CultureInfo.InvariantCulture, $"{BigGrid.Items.Count:N0} rows");
        TableRowCount.Text = string.Create(CultureInfo.InvariantCulture, $"{TableGrid.Items.Count} rows");
    }

    private void OnColumnsClick(
        object sender,
        RoutedEventArgs e)
        => DataGridFilter.OpenColumnChooser(OrdersGrid);

    private void OnClearFiltersClick(
        object sender,
        RoutedEventArgs e)
        => DataGridFilter.ClearAllFilters(OrdersGrid);

    private void OnSaveLayoutClick(
        object sender,
        RoutedEventArgs e)
    {
        savedLayout = DataGridFilter.SaveLayout(OrdersGrid);
        AppendLog("Layout saved");
    }

    private void OnRestoreLayoutClick(
        object sender,
        RoutedEventArgs e)
    {
        if (savedLayout is null)
        {
            AppendLog("No layout saved yet");
            return;
        }

        DataGridFilter.LoadLayout(OrdersGrid, savedLayout);
    }

    private void AppendLog(string line)
    {
        // Keep the last 12 lines.
        var lines = FilterLog.Text
            .Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)
            .Append(line)
            .TakeLast(12);
        FilterLog.Text = string.Join(Environment.NewLine, lines);
    }

    private static System.Data.DataTable CreateOrdersTable()
    {
        var table = new System.Data.DataTable("Orders") { Locale = CultureInfo.InvariantCulture };
        table.Columns.Add(nameof(SampleOrder.Id), typeof(int));
        table.Columns.Add(nameof(SampleOrder.Customer), typeof(string));
        table.Columns.Add(nameof(SampleOrder.Country), typeof(string));
        table.Columns.Add(nameof(SampleOrder.Status), typeof(string));
        table.Columns.Add(nameof(SampleOrder.Amount), typeof(decimal));
        table.Columns.Add(nameof(SampleOrder.Date), typeof(DateTime));

        foreach (var order in SampleOrder.Create(500, seed: 3))
        {
            table.Rows.Add(order.Id, (object?)order.Customer ?? DBNull.Value, order.Country, order.Status, order.Amount, order.Date);
        }

        table.AcceptChanges();
        return table;
    }

    private static string Describe(DataGridColumnFilter filter)
        => filter.Kind switch
        {
            DataGridColumnFilterKind.Values => $"{filter.ColumnKey} in ({string.Join("|", filter.Values)})",
            DataGridColumnFilterKind.Text => $"{filter.ColumnKey} {filter.TextOperator} '{filter.Text}'",
            DataGridColumnFilterKind.NumberRange => string.Create(CultureInfo.InvariantCulture, $"{filter.ColumnKey} {filter.Minimum}..{filter.Maximum}"),
            _ => string.Create(CultureInfo.InvariantCulture, $"{filter.ColumnKey} {filter.From:d}..{filter.To:d}"),
        };
}