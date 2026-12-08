namespace Atc.Wpf.UiTests;

/// <summary>
/// E2E test: on the TimeLaneView sample page, each camera's lane is a slider named after the camera whose value is
/// the playhead in seconds from the start of the day; setting it through the RangeValue pattern seeks, which the
/// page's playhead text shows. Ctrl+Right on the view seeks to the next motion event.
/// </summary>
[Collection("SampleApp")]
public sealed class TimeLaneViewTests : IDisposable
{
    private readonly Application application;
    private readonly UIA3Automation automation;
    private readonly Window mainWindow;

    public TimeLaneViewTests()
    {
        application = AutoScrollTestHelpers.LaunchSample(out automation, out mainWindow);
    }

    public void Dispose()
        => AutoScrollTestHelpers.CleanupApplication(application, automation);

    [Trait("Category", "UI")]
    [Fact]
    public void Setting_a_lane_slider_seeks_and_the_playhead_text_follows()
    {
        NavigateToTimeLaneView();

        var view = FindByAutomationId(mainWindow, "TimeLaneCameras");
        var position = FindByAutomationId(mainWindow, "TimeLanePosition");
        var lane = FindLane(view, "Front door 1");
        Assert.Equal(ControlType.Slider, lane.ControlType);

        var before = position.Name;
        lane.Patterns.RangeValue.Pattern.SetValue(TimeSpan.FromHours(12).TotalSeconds);
        Wait.UntilInputIsProcessed();

        Retry.WhileFalse(
            () => !string.Equals(position.Name, before, StringComparison.Ordinal),
            timeout: TimeSpan.FromSeconds(5),
            interval: TimeSpan.FromMilliseconds(200));
        Assert.NotEqual(before, position.Name, StringComparer.Ordinal);
        Assert.Equal(TimeSpan.FromHours(12).TotalSeconds, lane.Patterns.RangeValue.Pattern.Value.Value, precision: 0);
    }

    [Trait("Category", "UI")]
    [Fact]
    public void Ctrl_Right_on_the_view_seeks_to_the_next_motion_event()
    {
        NavigateToTimeLaneView();

        var view = FindByAutomationId(mainWindow, "TimeLaneCameras");
        var lane = FindLane(view, "Front door 1");
        lane.Patterns.RangeValue.Pattern.SetValue(TimeSpan.FromHours(6).TotalSeconds);
        Wait.UntilInputIsProcessed();
        var before = lane.Patterns.RangeValue.Pattern.Value.Value;

        view.Focus();
        Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.RIGHT);
        Wait.UntilInputIsProcessed();

        Retry.WhileFalse(
            () => lane.Patterns.RangeValue.Pattern.Value.Value > before,
            timeout: TimeSpan.FromSeconds(5),
            interval: TimeSpan.FromMilliseconds(200));
        Assert.True(lane.Patterns.RangeValue.Pattern.Value.Value > before);
    }

    private void NavigateToTimeLaneView()
        => AutoScrollTestHelpers.NavigateToSample(
            mainWindow,
            "TabWpfControls",
            parentTreeNodeName: string.Empty,
            leafTreeNodeName: "TimeLaneView");

    private static AutomationElement FindLane(
        AutomationElement view,
        string name)
    {
        var lane = Retry.WhileNull(
            () => view.FindFirstDescendant(cf => cf.ByName(name).And(cf.ByClassName("TimeLane"))),
            timeout: TimeSpan.FromSeconds(10),
            interval: TimeSpan.FromMilliseconds(200)).Result;
        Assert.NotNull(lane);
        return lane;
    }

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