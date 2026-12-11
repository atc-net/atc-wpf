namespace Atc.Wpf.Controls.Tests.DataGrids;

/// <summary>
/// A grid on a <see cref="DataTable"/> filters through a row filter expression: a values filter that keeps every other
/// value of a column with only distinct values lists half of them in an <c>IN</c> list. The timings are written to
/// the test output (not asserted, to keep the run stable on slow machines). The time grows faster than the square of
/// the row count (2,000 rows: about 0.2 s, 4,000: 0.6 s, 8,000: 4.5 s), so a large table with many distinct values is slow.
/// </summary>
public sealed class DataGridFilterDataTablePerformanceTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaTheory]
    [InlineData(2_000)]
    [InlineData(4_000)]
    public void Values_filter_keeping_every_other_distinct_value(int rowCount)
    {
        using var table = new DataTable("Orders");
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Customer", typeof(string));

        for (var i = 0; i < rowCount; i++)
        {
            table.Rows.Add(i, "Customer " + i.ToString("D6", CultureInfo.InvariantCulture));
        }

        table.AcceptChanges();

        var grid = new DataGrid
        {
            AutoGenerateColumns = false,
            CanUserAddRows = false,
            ItemsSource = table.DefaultView,
        };
        grid.Columns.Add(new DataGridTextColumn { Header = "Id", Binding = new Binding("Id") });
        grid.Columns.Add(new DataGridTextColumn { Header = "Customer", Binding = new Binding("Customer") });
        DataGridFilter.SetSearchDelay(grid, TimeSpan.Zero);
        DataGridFilter.SetIsEnabled(grid, value: true);

        var kept = Enumerable.Range(0, rowCount)
            .Where(i => i % 2 == 0)
            .Select(i => "Customer " + i.ToString("D6", CultureInfo.InvariantCulture))
            .ToList();

        var stopwatch = Stopwatch.StartNew();
        DataGridFilter.SetColumnFilter(grid, DataGridColumnFilter.ForValues("Customer", kept));
        var applyMs = stopwatch.ElapsedMilliseconds;

        stopwatch.Restart();
        var count = grid.Items.Count;
        var countMs = stopwatch.ElapsedMilliseconds;

        Assert.Equal(kept.Count, count);

        TestContext.Current.TestOutputHelper?.WriteLine(
            $"DataTable {rowCount} rows, {kept.Count} values kept: apply {applyMs} ms, count {countMs} ms, " +
            $"row filter {table.DefaultView.RowFilter.Length} characters");
    }
}