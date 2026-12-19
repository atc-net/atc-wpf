namespace Atc.Wpf.Controls.Tests.DataGrids;

using static DataGridFilterTestData;

/// <summary>
/// The text operators of a column filter, on a list and on a data table (where the filter becomes a row filter).
/// Customers: 1 Alice, 2 Bob (O'Brien in the table), 3 none, 4 empty, 5 Carol, 6 alice.
/// </summary>
public sealed class DataGridTextFilterOperatorTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaTheory]
    [InlineData(DataGridTextFilterOperator.DoesNotContain, "LIC", new[] { 2, 3, 4, 5 })]
    [InlineData(DataGridTextFilterOperator.IsNotEqualTo, "alice", new[] { 2, 3, 4, 5 })]
    [InlineData(DataGridTextFilterOperator.EndsWith, "OL", new[] { 5 })]
    [InlineData(DataGridTextFilterOperator.IsEmpty, "", new[] { 3, 4 })]
    [InlineData(DataGridTextFilterOperator.IsNotEmpty, "", new[] { 1, 2, 5, 6 })]
    [InlineData(DataGridTextFilterOperator.IsEmpty, "ignored", new[] { 3, 4 })]
    public void Text_operator_on_a_list(
        DataGridTextFilterOperator textOperator,
        string text,
        int[] expected)
    {
        var grid = CreateGrid();

        DataGridFilter.SetColumnFilter(grid, DataGridColumnFilter.ForText("Customer", textOperator, text));

        Assert.Equal(expected, VisibleIds(grid));
    }

    [StaTheory]
    [InlineData(DataGridTextFilterOperator.DoesNotContain, "LIC", new[] { 2, 3, 4, 5 })]
    [InlineData(DataGridTextFilterOperator.IsNotEqualTo, "alice", new[] { 2, 3, 4, 5 })]
    [InlineData(DataGridTextFilterOperator.EndsWith, "EN", new[] { 2 })]
    [InlineData(DataGridTextFilterOperator.IsEmpty, "", new[] { 3, 4 })]
    [InlineData(DataGridTextFilterOperator.IsNotEmpty, "", new[] { 1, 2, 5, 6 })]
    public void Text_operator_on_a_data_table(
        DataGridTextFilterOperator textOperator,
        string text,
        int[] expected)
    {
        using var table = CreateTable();
        var grid = CreateTableGrid(table.DefaultView);

        DataGridFilter.SetColumnFilter(grid, DataGridColumnFilter.ForText("Customer", textOperator, text));

        Assert.Equal(expected, grid.Items.OfType<DataRowView>().Select(x => (int)x["Id"]).ToList());
    }

    [StaFact]
    public void An_empty_text_restricts_nothing_except_for_the_empty_operators()
    {
        Assert.False(DataGridColumnFilterMatcher.IsActive(DataGridColumnFilter.ForText("Customer", DataGridTextFilterOperator.DoesNotContain, string.Empty)));
        Assert.True(DataGridColumnFilterMatcher.IsActive(DataGridColumnFilter.ForText("Customer", DataGridTextFilterOperator.IsEmpty, string.Empty)));
        Assert.True(DataGridColumnFilterMatcher.IsActive(DataGridColumnFilter.ForText("Customer", DataGridTextFilterOperator.IsNotEmpty, string.Empty)));
    }

    private static DataTable CreateTable()
    {
        var table = new DataTable("Orders");
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Customer", typeof(string));

        foreach (var order in Orders())
        {
            table.Rows.Add(order.Id, (object?)order.Customer ?? DBNull.Value);
        }

        table.Rows[1]["Customer"] = "O'Brien";
        table.AcceptChanges();
        return table;
    }

    private static DataGrid CreateTableGrid(IEnumerable itemsSource)
    {
        var grid = new DataGrid
        {
            AutoGenerateColumns = false,
            CanUserAddRows = false,
            ItemsSource = itemsSource,
        };

        grid.Columns.Add(new DataGridTextColumn { Header = "Id", Binding = new Binding("Id") });
        grid.Columns.Add(new DataGridTextColumn { Header = "Customer", Binding = new Binding("Customer") });

        DataGridFilter.SetSearchDelay(grid, TimeSpan.Zero);
        DataGridFilter.SetIsEnabled(grid, value: true);
        return grid;
    }
}