namespace Atc.Wpf.Forms.Tests.PropertyEditing;

/// <summary>
/// The PropertyGrid's search: rows whose name doesn't hold the text are hidden, and so are categories left empty.
/// </summary>
public sealed class PropertyGridSearchTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void FilterText_ShowsOnlyTheMatchingRows()
    {
        // Arrange
        var sut = new PropertyGrid { SelectedObject = new Machine() };

        // Act
        sut.FilterText = "PORT";

        // Assert
        Assert.True(IsShown(sut, "TCP port"));
        Assert.True(IsShown(sut, "Serial port"));
        Assert.False(IsShown(sut, "Host"));
        Assert.False(IsShown(sut, "Owner"));
    }

    [StaFact]
    public void FilterText_HidesCategoriesWithoutAMatch()
    {
        // Arrange
        var sut = new PropertyGrid { SelectedObject = new Machine() };

        // Act
        sut.FilterText = "owner";

        // Assert
        var shownCategories = ContentChildren(sut)
            .OfType<Expander>()
            .Where(x => x.Visibility == Visibility.Visible)
            .Select(x => x.Header as string)
            .ToList();
        Assert.Equal(["Identity"], shownCategories);
    }

    [StaFact]
    public void FilterText_Cleared_ShowsEveryRowAgain()
    {
        // Arrange
        var sut = new PropertyGrid { SelectedObject = new Machine(), FilterText = "port" };

        // Act
        sut.FilterText = string.Empty;

        // Assert
        Assert.True(IsShown(sut, "Host"));
        Assert.True(IsShown(sut, "Owner"));
    }

    [StaFact]
    public void FilterText_KeptWhenTheSelectedObjectChanges()
    {
        // Arrange
        var sut = new PropertyGrid { SelectedObject = new Machine(), FilterText = "owner" };

        // Act
        sut.SelectedObject = new Machine();

        // Assert
        Assert.True(IsShown(sut, "Owner"));
        Assert.False(IsShown(sut, "Host"));
    }

    private static IEnumerable<DependencyObject> ContentChildren(
        PropertyGrid grid)
    {
        var contentPanel = (Panel)grid.FindName("ContentPanel")!;
        return contentPanel.Children.OfType<DependencyObject>();
    }

    /// <summary>
    /// A row is shown when its label and every element above it up to the grid are visible.
    /// </summary>
    private static bool IsShown(
        PropertyGrid grid,
        string label)
    {
        var textBlock = FindLabel(grid, label);
        Assert.NotNull(textBlock);

        DependencyObject? element = textBlock;
        while (element is not null && !ReferenceEquals(element, grid))
        {
            if (element is UIElement { Visibility: not Visibility.Visible })
            {
                return false;
            }

            element = LogicalTreeHelper.GetParent(element);
        }

        return true;
    }

    private static TextBlock? FindLabel(
        DependencyObject element,
        string label)
    {
        if (element is TextBlock textBlock &&
            string.Equals(textBlock.Text, label, StringComparison.Ordinal))
        {
            return textBlock;
        }

        foreach (var child in LogicalTreeHelper.GetChildren(element).OfType<DependencyObject>())
        {
            var found = FindLabel(child, label);
            if (found is not null)
            {
                return found;
            }
        }

        return null;
    }

    private sealed class Machine
    {
        [Category("Connection")]
        public string Host { get; set; } = "localhost";

        [Category("Connection")]
        [DisplayName("TCP port")]
        public int Port { get; set; } = 80;

        [Category("Connection")]
        [DisplayName("Serial port")]
        public string PortName { get; set; } = "COM1";

        [Category("Identity")]
        public string Owner { get; set; } = "Ops";
    }
}