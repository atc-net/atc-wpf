namespace Atc.Wpf.UiTests;

/// <summary>
/// E2E test: on the DesignerCanvas sample page, the canvas is a list of items. A click selects an item, a drag moves
/// it, a corner handle resizes it and the round handle turns it, a drag on the empty canvas round two items selects
/// both, and UI Automation moves an item; the page's list of changes shows each change the canvas reports.
/// </summary>
[Collection("SampleApp")]
public sealed class DesignerCanvasTests : IDisposable
{
    private readonly Application application;
    private readonly UIA3Automation automation;
    private readonly Window mainWindow;

    public DesignerCanvasTests()
    {
        application = AutoScrollTestHelpers.LaunchSample(out automation, out mainWindow);
    }

    public void Dispose()
        => AutoScrollTestHelpers.CleanupApplication(application, automation);

    [Trait("Category", "UI")]
    [Fact]
    public void A_click_selects_an_item_and_a_drag_moves_it()
    {
        NavigateToDesignerCanvas();

        var pump = FindByAutomationId(mainWindow, "ItemPump");
        var before = pump.BoundingRectangle;

        Mouse.Click(Center(before));
        Wait.UntilInputIsProcessed();
        Assert.True(pump.Patterns.SelectionItem.Pattern.IsSelected.Value);

        var center = Center(before);
        Mouse.Drag(center, new System.Drawing.Point(center.X + 80, center.Y + 60));
        Wait.UntilInputIsProcessed();

        Retry.WhileFalse(
            () => pump.BoundingRectangle.Left > before.Left + 20,
            timeout: TimeSpan.FromSeconds(5),
            interval: TimeSpan.FromMilliseconds(200));
        Assert.True(pump.BoundingRectangle.Left > before.Left + 20);
        Assert.True(pump.BoundingRectangle.Top > before.Top + 20);
        Assert.Contains(Changes(), text => text.StartsWith("Moved Pump", StringComparison.Ordinal));
    }

    [Trait("Category", "UI")]
    [Fact]
    public void A_corner_handle_resizes_and_the_round_handle_turns()
    {
        NavigateToDesignerCanvas();

        // The corner handle of the selected pump sits on its bottom-right corner.
        var pump = FindByAutomationId(mainWindow, "ItemPump");
        var bounds = pump.BoundingRectangle;
        Mouse.Click(Center(bounds));
        Wait.UntilInputIsProcessed();

        var corner = new System.Drawing.Point(bounds.Right - 1, bounds.Bottom - 1);
        Mouse.Drag(corner, new System.Drawing.Point(corner.X + 60, corner.Y + 40));
        Wait.UntilInputIsProcessed();
        Retry.WhileFalse(
            () => Changes().Any(text => text.StartsWith("Resized Pump", StringComparison.Ordinal)),
            timeout: TimeSpan.FromSeconds(5),
            interval: TimeSpan.FromMilliseconds(200));
        Assert.True(pump.BoundingRectangle.Width > bounds.Width + 20);

        // The tank is 160 units wide; its round handle is 24 units above the middle of its top edge. Shift snaps the
        // angle (the sample snaps to 15°), so a pixel off the line still makes a quarter turn.
        var tank = FindByAutomationId(mainWindow, "ItemTank");
        var tankBounds = tank.BoundingRectangle;
        var scale = tankBounds.Width / 160d;
        var center = Center(tankBounds);
        Mouse.Click(center);
        Wait.UntilInputIsProcessed();

        var handle = new System.Drawing.Point(center.X, tankBounds.Top - (int)System.Math.Round(24 * scale));

        using (Keyboard.Pressing(VirtualKeyShort.SHIFT))
        {
            Mouse.Drag(handle, new System.Drawing.Point(center.X + (int)System.Math.Round(150 * scale), center.Y));
            Wait.UntilInputIsProcessed();
        }

        Retry.WhileFalse(
            () => Changes().Any(text => text.StartsWith("Turned Tank", StringComparison.Ordinal)),
            timeout: TimeSpan.FromSeconds(5),
            interval: TimeSpan.FromMilliseconds(200));
        Assert.Contains(Changes(), text => text.StartsWith("Turned Tank to 90", StringComparison.Ordinal));
    }

    [Trait("Category", "UI")]
    [Fact]
    public void A_rubber_band_round_two_items_selects_both()
    {
        NavigateToDesignerCanvas();

        var pump = FindByAutomationId(mainWindow, "ItemPump").BoundingRectangle;
        var tank = FindByAutomationId(mainWindow, "ItemTank").BoundingRectangle;

        // From above and left of both (below the wall) to below and right of both.
        var from = new System.Drawing.Point(System.Math.Min(pump.Left, tank.Left) - 20, System.Math.Min(pump.Top, tank.Top) - 20);
        var to = new System.Drawing.Point(System.Math.Max(pump.Right, tank.Right) + 20, System.Math.Max(pump.Bottom, tank.Bottom) + 20);
        Mouse.Drag(from, to);
        Wait.UntilInputIsProcessed();

        var selection = FindByAutomationId(mainWindow, "DesignerSelection");
        Retry.WhileFalse(
            () => string.Equals(selection.Name, "Pump, Tank", StringComparison.Ordinal),
            timeout: TimeSpan.FromSeconds(5),
            interval: TimeSpan.FromMilliseconds(200));
        Assert.Equal("Pump, Tank", selection.Name);
    }

    [Trait("Category", "UI")]
    [Fact]
    public void UI_Automation_moves_an_item_and_the_change_can_be_undone()
    {
        NavigateToDesignerCanvas();

        var label = FindByAutomationId(mainWindow, "ItemLabel");
        var before = label.BoundingRectangle;
        Assert.True(label.Patterns.Transform.Pattern.CanMove.Value);
        Assert.False(label.Patterns.Transform.Pattern.CanResize.Value);

        label.Patterns.Transform.Pattern.Move(before.Left + 50, before.Top + 30);
        Wait.UntilInputIsProcessed();
        Retry.WhileFalse(
            () => label.BoundingRectangle.Left > before.Left + 20,
            timeout: TimeSpan.FromSeconds(5),
            interval: TimeSpan.FromMilliseconds(200));
        Assert.Contains(Changes(), text => text.StartsWith("Moved Label", StringComparison.Ordinal));

        FindByAutomationId(mainWindow, "DesignerUndo").AsButton().Invoke();
        Retry.WhileFalse(
            () => System.Math.Abs(label.BoundingRectangle.Left - before.Left) < 2,
            timeout: TimeSpan.FromSeconds(5),
            interval: TimeSpan.FromMilliseconds(200));
        Assert.True(System.Math.Abs(label.BoundingRectangle.Left - before.Left) < 2);
    }

    private static System.Drawing.Point Center(System.Drawing.Rectangle bounds)
        => new(bounds.Left + (bounds.Width / 2), bounds.Top + (bounds.Height / 2));

    private string[] Changes()
        => FindByAutomationId(mainWindow, "DesignerChanges")
            .FindAllChildren()
            .Select(x => x.Name)
            .ToArray();

    private void NavigateToDesignerCanvas()
        => AutoScrollTestHelpers.NavigateToSample(
            mainWindow,
            "TabWpfControls",
            parentTreeNodeName: string.Empty,
            leafTreeNodeName: "DesignerCanvas");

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
}