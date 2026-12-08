namespace Atc.Wpf.UiTests;

/// <summary>
/// E2E test: on the LayersPanel sample page, a layer dragged by its grip lands where the line shows, and Alt+Up and F2
/// move and rename the selected layer from the keyboard; the sample, as the owner, logs each change.
/// </summary>
[Collection("SampleApp")]
public sealed class LayersPanelTests : IDisposable
{
    private readonly Application application;
    private readonly UIA3Automation automation;
    private readonly Window mainWindow;

    public LayersPanelTests()
    {
        application = AutoScrollTestHelpers.LaunchSample(out automation, out mainWindow);
    }

    public void Dispose()
        => AutoScrollTestHelpers.CleanupApplication(application, automation);

    [Trait("Category", "UI")]
    [Fact]
    public void A_layer_dragged_by_its_grip_onto_the_top_of_another_lands_above_it()
    {
        NavigateToLayersPanel();

        var grip = FindByAutomationId(mainWindow, "Layer_ground_Grip").BoundingRectangle;
        var roof = FindByAutomationId(mainWindow, "Layer_roof").BoundingRectangle;

        Mouse.Drag(Center(grip), new System.Drawing.Point(roof.Left + (roof.Width / 2), roof.Top + 3));
        Wait.UntilInputIsProcessed();

        WaitForEvent("Order, bottom first: Walls, Furniture, Roof, Ground");
    }

    [Trait("Category", "UI")]
    [Fact]
    public void Alt_up_moves_the_selected_layer_and_F2_renames_it()
    {
        NavigateToLayersPanel();

        FindByAutomationId(mainWindow, "Layer_walls").Click();
        Wait.UntilInputIsProcessed();

        Keyboard.TypeSimultaneously(VirtualKeyShort.ALT, VirtualKeyShort.UP);
        Wait.UntilInputIsProcessed();
        WaitForEvent("Order, bottom first: Ground, Furniture, Walls, Roof");

        // The focus stays on the moved layer, so a second press moves it again.
        Keyboard.TypeSimultaneously(VirtualKeyShort.ALT, VirtualKeyShort.UP);
        Wait.UntilInputIsProcessed();
        WaitForEvent("Order, bottom first: Ground, Furniture, Roof, Walls");

        Keyboard.Type(VirtualKeyShort.F2);
        Wait.UntilInputIsProcessed();
        FindByAutomationId(mainWindow, "Layer_walls_Name");
        Keyboard.Type("Floors");
        Keyboard.Type(VirtualKeyShort.ENTER);
        Wait.UntilInputIsProcessed();
        WaitForEvent("Renamed Walls to Floors");
    }

    private static System.Drawing.Point Center(System.Drawing.Rectangle bounds)
        => new(bounds.Left + (bounds.Width / 2), bounds.Top + (bounds.Height / 2));

    private static AutomationElement FindByAutomationId(
        AutomationElement parent,
        string automationId)
    {
        var element = Retry.WhileNull(
            () => parent.FindFirstDescendant(cf => cf.ByAutomationId(automationId)),
            timeout: TimeSpan.FromSeconds(10),
            interval: TimeSpan.FromMilliseconds(200)).Result;
        Assert.NotNull(element);
        return element;
    }

    private void WaitForEvent(string text)
    {
        Retry.WhileFalse(
            () => Events().Contains(text, StringComparer.Ordinal),
            timeout: TimeSpan.FromSeconds(5),
            interval: TimeSpan.FromMilliseconds(200));
        Assert.Contains(text, Events(), StringComparer.Ordinal);
    }

    private string[] Events()
        => FindByAutomationId(mainWindow, "LayersEvents")
            .FindAllChildren()
            .Select(x => x.Name)
            .ToArray();

    private void NavigateToLayersPanel()
        => AutoScrollTestHelpers.NavigateToSample(
            mainWindow,
            "TabWpfComponents",
            parentTreeNodeName: string.Empty,
            leafTreeNodeName: "LayersPanel");
}