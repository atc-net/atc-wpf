#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// What a key does on a time lane or a time lane view: one map, so both answer the same keys.
/// </summary>
internal static class TimeLaneKeys
{
    /// <summary>
    /// The part of the visible window an arrow key pans.
    /// </summary>
    public const double PanFraction = 0.1;

    /// <summary>
    /// How long after a band's start still counts as at it, so "previous" goes one further back right after a jump.
    /// </summary>
    public static readonly TimeSpan PreviousSlack = TimeSpan.FromSeconds(1);

    /// <summary>
    /// Gets what a key does.
    /// </summary>
    /// <param name="key">The key (the system key for Alt combinations).</param>
    /// <param name="modifiers">The modifier keys held.</param>
    /// <param name="flowDirection">The flow direction; time runs from right to left in a right-to-left lane, so the
    /// arrows swap.</param>
    /// <returns>The action, or <see cref="TimeLaneKeyAction.None"/>.</returns>
    public static TimeLaneKeyAction For(
        Key key,
        ModifierKeys modifiers,
        FlowDirection flowDirection)
    {
        var forward = flowDirection == FlowDirection.RightToLeft ? Key.Left : Key.Right;
        var backward = flowDirection == FlowDirection.RightToLeft ? Key.Right : Key.Left;
        var control = (modifiers & ModifierKeys.Control) != ModifierKeys.None;

        if (key == forward)
        {
            return control ? TimeLaneKeyAction.NextRange : TimeLaneKeyAction.PanForward;
        }

        if (key == backward)
        {
            return control ? TimeLaneKeyAction.PreviousRange : TimeLaneKeyAction.PanBackward;
        }

        return key switch
        {
            Key.Add or Key.OemPlus => TimeLaneKeyAction.ZoomIn,
            Key.Subtract or Key.OemMinus => TimeLaneKeyAction.ZoomOut,
            Key.D0 or Key.NumPad0 => TimeLaneKeyAction.ResetZoom,
            Key.Home => TimeLaneKeyAction.Start,
            Key.End => TimeLaneKeyAction.End,
            Key.Enter => TimeLaneKeyAction.Seek,
            Key.Apps => TimeLaneKeyAction.ContextMenu,
            Key.F10 when (modifiers & ModifierKeys.Shift) != ModifierKeys.None => TimeLaneKeyAction.ContextMenu,
            _ => TimeLaneKeyAction.None,
        };
    }

    /// <summary>
    /// Pans a viewport by the part of its window an arrow key pans.
    /// </summary>
    /// <param name="viewport">The viewport.</param>
    /// <param name="forward">Forward in time.</param>
    public static void Pan(
        TimeViewport viewport,
        bool forward)
        => viewport.Pan(viewport.VisibleSpan * (forward ? PanFraction : -PanFraction));

    /// <summary>
    /// Shows the start of the extent, keeping the span.
    /// </summary>
    /// <param name="viewport">The viewport.</param>
    public static void GoToStart(TimeViewport viewport)
        => viewport.Show(viewport.Minimum, viewport.Minimum + viewport.VisibleSpan);

    /// <summary>
    /// Shows the end of the extent, keeping the span.
    /// </summary>
    /// <param name="viewport">The viewport.</param>
    public static void GoToEnd(TimeViewport viewport)
        => viewport.Show(viewport.Maximum - viewport.VisibleSpan, viewport.Maximum);

    /// <summary>
    /// Gets the playhead when it is in the visible window, else the middle of the window: what the zoom keys zoom
    /// about and where Enter seeks.
    /// </summary>
    /// <param name="viewport">The viewport.</param>
    /// <param name="position">The playhead.</param>
    /// <returns>The moment.</returns>
    public static DateTimeOffset PlayheadOrMiddle(
        TimeViewport viewport,
        DateTimeOffset? position)
        => position is { } at && at >= viewport.VisibleStart && at <= viewport.VisibleEnd
            ? at
            : viewport.VisibleStart + (viewport.VisibleSpan / 2);
}

/// <summary>
/// What a key does on a time lane.
/// </summary>
internal enum TimeLaneKeyAction
{
    /// <summary>Nothing.</summary>
    None,

    /// <summary>Pan forward in time.</summary>
    PanForward,

    /// <summary>Pan back in time.</summary>
    PanBackward,

    /// <summary>Seek to the next band.</summary>
    NextRange,

    /// <summary>Seek to the previous band.</summary>
    PreviousRange,

    /// <summary>Zoom in about the playhead.</summary>
    ZoomIn,

    /// <summary>Zoom out about the playhead.</summary>
    ZoomOut,

    /// <summary>Show the whole extent.</summary>
    ResetZoom,

    /// <summary>Go to the start of the extent.</summary>
    Start,

    /// <summary>Go to the end of the extent.</summary>
    End,

    /// <summary>Seek at the playhead.</summary>
    Seek,

    /// <summary>Open the context menu at the playhead.</summary>
    ContextMenu,
}