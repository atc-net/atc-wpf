namespace Atc.Wpf.Forms.Tests.PropertyEditing;

/// <summary>
/// The PropertyGrid's own texts are in the app's language, and each row tells a screen reader what its editor is.
/// </summary>
[Collection(nameof(FormatCultureTestGroup))]
public sealed class PropertyGridTextTests : IDisposable
{
    private readonly CultureInfo originalUiCulture = CultureManager.UiCulture;

    public void Dispose()
    {
        CultureManager.UiCulture = originalUiCulture;
        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
    }

    [StaFact]
    public void PropertyWithoutACategory_IsUnderMiscInTheAppsLanguage()
    {
        // Arrange
        CultureManager.UiCulture = CultureInfo.GetCultureInfo("da-DK");

        // Act
        var sut = new PropertyGrid { SelectedObject = new Plain() };

        // Assert
        var category = Assert.Single(sut.Categories);
        Assert.Equal("Diverse", category.DisplayName);
    }

    [StaFact]
    public void EveryRow_LabelsItsEditor()
    {
        // Arrange
        CultureManager.UiCulture = CultureInfo.GetCultureInfo("en-US");

        // Act
        var sut = new PropertyGrid { SelectedObject = new Plain { Count = 3, Title = "Text" } };

        // Assert
        var labels = new List<string>();
        CollectLabels(sut, labels);
        Assert.Contains("Count", labels, StringComparer.Ordinal);
        Assert.Contains("Title", labels, StringComparer.Ordinal);
    }

    private static void CollectLabels(
        DependencyObject element,
        List<string> labels)
    {
        if (System.Windows.Automation.AutomationProperties.GetLabeledBy(element) is TextBlock label)
        {
            labels.Add(label.Text);
        }

        foreach (var child in LogicalTreeHelper.GetChildren(element).OfType<DependencyObject>())
        {
            CollectLabels(child, labels);
        }
    }

    private sealed class Plain
    {
        public int Count { get; set; }

        public string Title { get; set; } = string.Empty;
    }
}