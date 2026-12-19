namespace Atc.Wpf.Controls.Tests.DataGrids;

/// <summary>
/// A grid on a <see cref="DataTable"/> filters through a row filter expression: a values filter that keeps every other
/// value of a column with only distinct values lists half of them, as a tree of comparisons with short lists at its
/// leaves. The timings are written to the test output (not asserted, to keep the run stable on slow machines). With
/// one flat list the time grew with the square of the row count (8,000 rows: about 0.9 s, 32,000: 14 s); with the
/// tree, 32,000 rows take about 0.2 s and 100,000 under a second.
/// </summary>
public sealed class DataGridFilterDataTablePerformanceTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaTheory]
    [InlineData(2_000)]
    [InlineData(8_000)]
    [InlineData(100_000)]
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