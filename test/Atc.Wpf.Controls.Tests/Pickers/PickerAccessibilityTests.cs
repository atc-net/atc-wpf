namespace Atc.Wpf.Controls.Tests.Pickers;

/// <summary>
/// The browse buttons of <see cref="FilePicker"/> and <see cref="DirectoryPicker"/> carry a name and a tooltip, and
/// the pickers describe themselves to UI Automation in the app's language. Changing the UI culture is process-wide,
/// so these tests don't run alongside others.
/// </summary>
[Collection(nameof(UiCultureTestGroup))]
public sealed class PickerAccessibilityTests : WpfTestBase
{
    private static readonly CultureInfo DaDk = CultureInfo.GetCultureInfo("da-DK");

    private readonly CultureInfo originalUiCulture = Atc.Wpf.Translation.CultureManager.UiCulture;

    public PickerAccessibilityTests()
        => Atc.Wpf.Translation.CultureManager.UiCulture = DaDk;

    [StaFact]
    public void FilePicker_BrowseButton_IsNamedAndHasATooltip()
    {
        var sut = new FilePicker();

        var button = BrowseButton(sut.LayoutRoot);

        Assert.Equal("Vælg en fil", AutomationProperties.GetName(button));
        Assert.Equal("Vælg en fil", button.ToolTip);
    }

    [StaFact]
    public void DirectoryPicker_BrowseButton_IsNamedAndHasATooltip()
    {
        var sut = new DirectoryPicker();

        var button = BrowseButton(sut.LayoutRoot);

        Assert.Equal("Vælg en mappe", AutomationProperties.GetName(button));
        Assert.Equal("Vælg en mappe", button.ToolTip);
    }

    [StaFact]
    public void Pickers_DescribeTheirControlType_InTheAppsLanguage()
    {
        Assert.Equal("filvælger", new FilePickerAutomationPeer(new FilePicker()).GetLocalizedControlType());
        Assert.Equal("mappevælger", new DirectoryPickerAutomationPeer(new DirectoryPicker()).GetLocalizedControlType());
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Atc.Wpf.Translation.CultureManager.UiCulture = originalUiCulture;
        }

        base.Dispose(disposing);
    }

    /// <summary>
    /// The browse button is the first button of the picker's layout; the recent-items button comes after it.
    /// </summary>
    private static Button BrowseButton(Panel layoutRoot)
        => layoutRoot.Children.OfType<Button>().First();
}