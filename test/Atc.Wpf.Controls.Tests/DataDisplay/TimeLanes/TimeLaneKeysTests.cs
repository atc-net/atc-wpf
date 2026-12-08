namespace Atc.Wpf.Controls.Tests.DataDisplay.TimeLanes;

/// <summary>
/// <see cref="TimeLaneKeys"/> is the one key map of a time lane and a time lane view: the arrows swap right to left,
/// Shift+F10 and the menu key open the context menu (F10 alone does not), and the keys that zoom about the playhead
/// use the middle of the window when the playhead is outside it.
/// </summary>
public sealed class TimeLaneKeysTests
{
    private static readonly DateTimeOffset Day = new(2026, 6, 1, 0, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(Key.Right, ModifierKeys.None, FlowDirection.LeftToRight, nameof(TimeLaneKeyAction.PanForward))]
    [InlineData(Key.Right, ModifierKeys.None, FlowDirection.RightToLeft, nameof(TimeLaneKeyAction.PanBackward))]
    [InlineData(Key.Left, ModifierKeys.Control, FlowDirection.LeftToRight, nameof(TimeLaneKeyAction.PreviousRange))]
    [InlineData(Key.Left, ModifierKeys.Control, FlowDirection.RightToLeft, nameof(TimeLaneKeyAction.NextRange))]
    [InlineData(Key.F10, ModifierKeys.Shift, FlowDirection.LeftToRight, nameof(TimeLaneKeyAction.ContextMenu))]
    [InlineData(Key.F10, ModifierKeys.None, FlowDirection.LeftToRight, nameof(TimeLaneKeyAction.None))]
    [InlineData(Key.Apps, ModifierKeys.None, FlowDirection.LeftToRight, nameof(TimeLaneKeyAction.ContextMenu))]
    [InlineData(Key.NumPad0, ModifierKeys.None, FlowDirection.LeftToRight, nameof(TimeLaneKeyAction.ResetZoom))]
    public void A_key_has_one_action(
        Key key,
        ModifierKeys modifiers,
        FlowDirection flowDirection,
        string expected)
        => Assert.Equal(expected, TimeLaneKeys.For(key, modifiers, flowDirection).ToString());

    [Fact]
    public void The_playhead_is_used_while_it_is_in_the_window_and_the_middle_when_it_is_not()
    {
        var viewport = new TimeViewport(Day, Day.AddDays(1));
        viewport.Show(Day.AddHours(6), Day.AddHours(8));

        Assert.Equal(Day.AddHours(6.5), TimeLaneKeys.PlayheadOrMiddle(viewport, Day.AddHours(6.5)));
        Assert.Equal(Day.AddHours(7), TimeLaneKeys.PlayheadOrMiddle(viewport, Day.AddHours(12)));
        Assert.Equal(Day.AddHours(7), TimeLaneKeys.PlayheadOrMiddle(viewport, Day.AddHours(5)));
        Assert.Equal(Day.AddHours(7), TimeLaneKeys.PlayheadOrMiddle(viewport, position: null));
    }
}