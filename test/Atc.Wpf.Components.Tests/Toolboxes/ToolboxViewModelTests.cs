namespace Atc.Wpf.Components.Tests.Toolboxes;

/// <summary>
/// <see cref="ToolboxViewModel"/> opens a tab, applies one filter to every tab and keeps the open tab when the tabs
/// are shown anew.
/// </summary>
public sealed class ToolboxViewModelTests
{
    [StaFact]
    public void The_first_tab_added_opens_and_a_removed_open_tab_gives_way_to_the_first()
    {
        var shapes = ToolboxTestItems.ShapesTab();
        var text = ToolboxTestItems.TextTab();
        var viewModel = new ToolboxViewModel();

        viewModel.Tabs.Add(shapes);
        viewModel.Tabs.Add(text);
        Assert.Same(shapes, viewModel.SelectedTab);

        Assert.True(viewModel.Open("Text"));
        Assert.False(viewModel.Open("Nothing"));
        Assert.Same(text, viewModel.SelectedTab);

        viewModel.Tabs.Remove(text);
        Assert.Same(shapes, viewModel.SelectedTab);

        viewModel.Tabs.Clear();
        Assert.Null(viewModel.SelectedTab);
    }

    [StaFact]
    public void The_filter_applies_to_every_tab_also_one_added_later()
    {
        var shapes = ToolboxTestItems.ShapesTab();
        var viewModel = new ToolboxViewModel();
        viewModel.Tabs.Add(shapes);

        viewModel.Filter = "head";
        Assert.Equal(0, shapes.ShownCount);

        var text = ToolboxTestItems.TextTab();
        viewModel.Tabs.Add(text);
        Assert.Equal(1, text.ShownCount);

        viewModel.Filter = null!;
        Assert.Equal(string.Empty, viewModel.Filter);
        Assert.Equal(4, shapes.ShownCount);
        Assert.Equal(2, text.ShownCount);
    }

    [StaFact]
    public void Show_keeps_the_open_tab_by_its_key_else_opens_the_first()
    {
        var viewModel = new ToolboxViewModel();
        viewModel.Show([ToolboxTestItems.ShapesTab(), ToolboxTestItems.TextTab()]);
        viewModel.Open("Text");
        var selections = 0;
        viewModel.PropertyChanged += (_, e) => selections += e.PropertyName == nameof(ToolboxViewModel.SelectedTab) ? 1 : 0;

        var newText = ToolboxTestItems.TextTab();
        viewModel.Show([ToolboxTestItems.ShapesTab(), newText]);

        // Straight from the old Text tab to the new one, not by way of the first tab.
        Assert.Same(newText, viewModel.SelectedTab);
        Assert.Equal(1, selections);

        viewModel.Show([ToolboxTestItems.ShapesTab()]);
        Assert.Equal("Shapes", viewModel.SelectedTab!.Key);

        viewModel.Show([]);
        Assert.Null(viewModel.SelectedTab);
    }
}