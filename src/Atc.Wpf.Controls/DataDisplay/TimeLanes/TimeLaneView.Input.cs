namespace Atc.Wpf.Controls.DataDisplay;

/// <content>
/// The keys of a <see cref="TimeLaneView"/>, its band navigation and seeking.
/// </content>
public sealed partial class TimeLaneView
{
    /// <summary>
    /// Seeks to a time as Enter does: runs <see cref="SeekCommand"/> with the time, or sets <see cref="Position"/>
    /// without a command.
    /// </summary>
    /// <param name="time">The time.</param>
    public void SeekTo(DateTimeOffset time)
    {
        if (SeekCommand is { } command)
        {
            if (command.CanExecute(time))
            {
                command.Execute(time);
            }

            return;
        }

        SetCurrentValue(PositionProperty, time);
    }

    /// <summary>
    /// Runs what a key does on the view.
    /// </summary>
    /// <param name="current">The viewport.</param>
    /// <param name="key">The key.</param>
    /// <param name="modifiers">The modifier keys held.</param>
    /// <returns><see langword="true"/> when the key did something.</returns>
    internal bool HandleKey(
        TimeViewport current,
        Key key,
        ModifierKeys modifiers)
    {
        if (ScrollLanes(key))
        {
            return true;
        }

        switch (TimeLaneKeys.For(key, modifiers, FlowDirection))
        {
            case TimeLaneKeyAction.PanForward:
                TimeLaneKeys.Pan(current, forward: true);
                return true;
            case TimeLaneKeyAction.PanBackward:
                TimeLaneKeys.Pan(current, forward: false);
                return true;
            case TimeLaneKeyAction.NextRange:
                GoToRange(next: true);
                return true;
            case TimeLaneKeyAction.PreviousRange:
                GoToRange(next: false);
                return true;
            case TimeLaneKeyAction.ZoomIn:
                ZoomAboutPlayhead(0.5);
                return true;
            case TimeLaneKeyAction.ZoomOut:
                ZoomAboutPlayhead(2);
                return true;
            case TimeLaneKeyAction.ResetZoom:
                current.Reset();
                return true;
            case TimeLaneKeyAction.Start:
                TimeLaneKeys.GoToStart(current);
                return true;
            case TimeLaneKeyAction.End:
                TimeLaneKeys.GoToEnd(current);
                return true;
            case TimeLaneKeyAction.Seek:
                SeekTo(TimeLaneKeys.PlayheadOrMiddle(current, Position));
                return true;
            default:
                return false;
        }
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        base.OnKeyDown(e);

        if (e.Handled ||
            Viewport is not { } current)
        {
            return;
        }

        e.Handled = HandleKey(current, e.Key == Key.System ? e.SystemKey : e.Key, Keyboard.Modifiers);
    }

    /// <inheritdoc />
    protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnPreviewMouseLeftButtonDown(e);

        // The lanes take no focus inside a view; a click on one gives the keys to the view.
        if (!IsKeyboardFocusWithin)
        {
            Focus();
        }
    }

    private bool ScrollLanes(Key key)
    {
        if (scrollViewer is null)
        {
            return false;
        }

        switch (key)
        {
            case Key.Up:
                scrollViewer.LineUp();
                return true;
            case Key.Down:
                scrollViewer.LineDown();
                return true;
            case Key.PageUp:
                scrollViewer.PageUp();
                return true;
            case Key.PageDown:
                scrollViewer.PageDown();
                return true;
            default:
                return false;
        }
    }

    private void ZoomAboutPlayhead(double factor)
    {
        if (Viewport is { } current)
        {
            current.ZoomAbout(TimeLaneKeys.PlayheadOrMiddle(current, Position), factor);
        }
    }

    /// <summary>
    /// The bands of the lanes there are; with virtualization, those on screen and just around it.
    /// </summary>
    private void GoToRange(bool next)
    {
        if (Viewport is not { } current)
        {
            return;
        }

        var bands = RealizedLanes()
            .Select(lane => lane.Bands)
            .OfType<IReadOnlyList<TimeRange>>()
            .ToList();
        var from = Position ?? current.VisibleStart + (current.VisibleSpan / 2);
        var target = next
            ? TimeRangeNavigator.NextStart(bands, from, NavigationLeadIn)
            : TimeRangeNavigator.PreviousStart(bands, from, NavigationLeadIn, TimeLaneKeys.PreviousSlack);

        if (target is { } time)
        {
            SeekTo(time);
        }
    }
}