namespace Atc.Wpf.UiTests;

/// <summary>
/// E2E test: on the Toolbox sample page, an item dragged out of the toolbox lands on the drawing under the pointer, and
/// the filter searches every tab while a double-click adds an item without a drag.
/// </summary>
[Collection("SampleApp")]
public sealed class ToolboxTests : IDisposable
{
    private readonly Application application;
    private readonly UIA3Automation automation;
    private readonly Window mainWindow;

    public ToolboxTests()
    {
        application = AutoScrollTestHelpers.LaunchSample(out automation, out mainWindow);
    }

    public void Dispose()
        => AutoScrollTestHelpers.CleanupApplication(application, automation);

    [Trait("Category", "UI")]
    [Fact]
    public void An_item_dragged_out_of_the_toolbox_lands_on_the_drawing()
    {
        NavigateToToolbox();

        var circle = FindByAutomationId(mainWindow, "ToolboxItem_Circle").BoundingRectangle;
        var drawing = FindByAutomationId(mainWindow, "ToolboxDrawing").BoundingRectangle;
        var target = new System.Drawing.Point(drawing.Left + 300, drawing.Top + 200);

        Mouse.Drag(Center(circle), target);
        Wait.UntilInputIsProcessed();

        var placed = FindByAutomationId(mainWindow, "Placed_Circle_1");
        Assert.True(placed.BoundingRectangle.Contains(target));
        Assert.Contains(Events(), text => string.Equals(text, "Dragging Circle", StringComparison.Ordinal));
        Assert.Equal("-", FindByAutomationId(mainWindow, "ToolboxSession").Name);
    }

    [Trait("Category", "UI")]
    [Fact]
    public void The_filter_searches_every_tab_and_a_double_click_adds_an_item()
    {
        NavigateToToolbox();

        FindByAutomationId(mainWindow, "ToolboxFilter").Click();
        Keyboard.Type("gate");
        Wait.UntilInputIsProcessed();

        FindByAutomationId(mainWindow, "ToolboxTab_Electronics").Click();
        Wait.UntilInputIsProcessed();

        var items = FindByAutomationId(mainWindow, "ToolboxItems");
        Retry.WhileFalse(
            () => items.FindAllDescendants(cf => cf.ByControlType(ControlType.ListItem)).Length == 3,
            timeout: TimeSpan.FromSeconds(5),
            interval: TimeSpan.FromMilliseconds(200));
        Assert.Equal(3, items.FindAllDescendants(cf => cf.ByControlType(ControlType.ListItem)).Length);

        Mouse.DoubleClick(Center(FindByAutomationId(mainWindow, "ToolboxItem_OrGate").BoundingRectangle));
        Wait.UntilInputIsProcessed();

        Retry.WhileFalse(
            () => Events().Any(text => text.StartsWith("Added OR gate", StringComparison.Ordinal)),
            timeout: TimeSpan.FromSeconds(5),
            interval: TimeSpan.FromMilliseconds(200));
        Assert.Contains(Events(), text => text.StartsWith("Added OR gate", StringComparison.Ordinal));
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

    private string[] Events()
        => FindByAutomationId(mainWindow, "ToolboxEvents")
            .FindAllChildren()
            .Select(x => x.Name)
            .ToArray();

    private void NavigateToToolbox()
        => AutoScrollTestHelpers.NavigateToSample(
            mainWindow,
            "TabWpfComponents",
            parentTreeNodeName: string.Empty,
            leafTreeNodeName: "Toolbox");
}