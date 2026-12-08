namespace Atc.Wpf.Controls.Tests.DataGrids;

using static DataGridFilterTestData;

public sealed class DataGridSearchModeTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [Theory]
    [InlineData("garden offline", DataGridSearchMode.AllWords, new[] { "garden", "offline" })]
    [InlineData("  garden \t offline  ", DataGridSearchMode.AllWords, new[] { "garden", "offline" })]
    [InlineData("\"front door\" offline", DataGridSearchMode.AllWords, new[] { "front door", "offline" })]
    [InlineData("offline \"front door", DataGridSearchMode.AllWords, new[] { "offline", "front door" })]
    [InlineData("Garden garden GARDEN", DataGridSearchMode.AllWords, new[] { "Garden" })]
    [InlineData("\"\" \" \"", DataGridSearchMode.AllWords, new string[0])]
    [InlineData("garden offline", DataGridSearchMode.Phrase, new[] { "garden offline" })]
    [InlineData("", DataGridSearchMode.AllWords, new string[0])]
    public void The_search_text_is_split_into_terms(
        string text,
        DataGridSearchMode mode,
        string[] expected)
        => Assert.Equal(expected, DataGridSearchTerms.Split(text, mode));

    [StaFact]
    public void Phrase_is_the_default_and_needs_the_whole_text_in_one_column()
    {
        var grid = CreateGrid();

        DataGridFilter.SetSearchText(grid, "denmark open");

        Assert.Equal(DataGridSearchMode.Phrase, DataGridFilter.GetSearchMode(grid));
        Assert.Empty(VisibleIds(grid));
    }

    [StaFact]
    public void AllWords_keeps_a_row_when_every_word_is_in_some_column()
    {
        var grid = CreateGrid();
        DataGridFilter.SetSearchMode(grid, DataGridSearchMode.AllWords);

        DataGridFilter.SetSearchText(grid, "denmark open");
        Assert.Equal([1, 3], VisibleIds(grid));

        DataGridFilter.SetSearchText(grid, "OPEN alice aarhus");
        Assert.Equal([1], VisibleIds(grid));

        DataGridFilter.SetSearchText(grid, "denmark closed");
        Assert.Empty(VisibleIds(grid));
    }

    [StaFact]
    public void AllWords_treats_a_quoted_phrase_as_one_word()
    {
        var grid = CreateGrid();
        DataGridFilter.SetSearchMode(grid, DataGridSearchMode.AllWords);

        DataGridFilter.SetSearchText(grid, "\"denmark open\"");

        Assert.Empty(VisibleIds(grid));
    }

    [StaFact]
    public void Changing_the_mode_applies_the_search_again()
    {
        var grid = CreateGrid();
        DataGridFilter.SetSearchText(grid, "germany open");
        Assert.Empty(VisibleIds(grid));

        DataGridFilter.SetSearchMode(grid, DataGridSearchMode.AllWords);
        Assert.Equal([5], VisibleIds(grid));

        DataGridFilter.SetSearchMode(grid, DataGridSearchMode.Phrase);
        Assert.Empty(VisibleIds(grid));
    }

    [StaFact]
    public void AllWords_ands_with_the_column_filters()
    {
        var grid = CreateGrid();
        DataGridFilter.SetSearchMode(grid, DataGridSearchMode.AllWords);

        DataGridFilter.SetSearchText(grid, "e open");
        DataGridFilter.SetColumnFilter(grid, DataGridColumnFilter.ForValues("Country", ["Germany"]));

        Assert.Equal([5], VisibleIds(grid));
    }

    [StaFact]
    public void AllWords_works_on_a_data_table()
    {
        using var table = new DataTable("Orders");
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Customer", typeof(string));
        table.Columns.Add("Country", typeof(string));
        table.Columns.Add("Status", typeof(string));

        foreach (var order in Orders())
        {
            table.Rows.Add(order.Id, (object?)order.Customer ?? DBNull.Value, order.Country, order.Status);
        }

        var grid = new DataGrid
        {
            AutoGenerateColumns = false,
            CanUserAddRows = false,
            ItemsSource = table.DefaultView,
        };
        grid.Columns.Add(new DataGridTextColumn { Header = "Customer", Binding = new Binding("Customer") });
        grid.Columns.Add(new DataGridTextColumn { Header = "Country", Binding = new Binding("Country") });
        grid.Columns.Add(new DataGridTextColumn { Header = "Status", Binding = new Binding("Status") });
        DataGridFilter.SetSearchDelay(grid, TimeSpan.Zero);
        DataGridFilter.SetSearchMode(grid, DataGridSearchMode.AllWords);

        DataGridFilter.SetSearchText(grid, "denm open");
        Assert.Equal([1, 3], grid.Items.OfType<DataRowView>().Select(x => (int)x["Id"]));

        DataGridFilter.SetSearchText(grid, "denm closed");
        Assert.Empty(grid.Items.OfType<DataRowView>());
    }
}