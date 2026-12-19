namespace Atc.Wpf.Controls.DataDisplay;

/// <content>
/// Input: a click seeks, a drag pans, the wheel zooms about the mouse, a hover tool tip, a context menu built per
/// point, and the keys.
/// </content>
public sealed partial class TimeLane
{
    /// <summary>
    /// How far the mouse moves with the button held before a click becomes a drag.
    /// </summary>
    private const double DragThreshold = 4;

    private Point? pressPoint;
    private double lastDragX;
    private bool isDragging;
    private Point? hoverPoint;
    private bool isHoverQueued;

    /// <summary>
    /// Seeks to a time as a click there does: raises <see cref="TimeClicked"/> and, unless a handler handled it,
    /// runs <see cref="SeekCommand"/> with the time, or sets <see cref="Position"/> without a command.
    /// </summary>
    /// <param name="time">The time.</param>
    public void SeekTo(DateTimeOffset time)
        => Seek(HitAt(Scale(), time));

    /// <inheritdoc />
    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        base.OnMouseLeftButtonDown(e);

        if (IsKeyboardEnabled)
        {
            _ = Focus();
        }

        if (Press(e.GetPosition(this)))
        {
            // The release may come outside the lane.
            _ = CaptureMouse();
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        base.OnMouseMove(e);

        var point = e.GetPosition(this);

        if (pressPoint is not null)
        {
            // A release that never reached the lane ends the press.
            if (e.LeftButton != MouseButtonState.Pressed)
            {
                EndPress();
            }
            else
            {
                Drag(point);
                return;
            }
        }

        QueueHover(point);
    }

    /// <inheritdoc />
    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        base.OnMouseLeftButtonUp(e);

        if (Release(e.GetPosition(this)))
        {
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnLostMouseCapture(MouseEventArgs e)
    {
        base.OnLostMouseCapture(e);

        if (pressPoint is not null)
        {
            EndPress();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseWheel(MouseWheelEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        base.OnMouseWheel(e);

        if (!e.Handled &&
            Wheel(e.GetPosition(this), e.Delta, Keyboard.Modifiers))
        {
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnMouseRightButtonUp(MouseButtonEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        base.OnMouseRightButtonUp(e);

        if (!e.Handled &&
            OpenContextMenu(e.GetPosition(this), PlacementMode.MousePoint))
        {
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        CloseHover();
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        base.OnKeyDown(e);

        if (e.Handled ||
            !IsKeyboardEnabled ||
            Viewport is not { } current)
        {
            return;
        }

        e.Handled = HandleKey(current, e.Key == Key.System ? e.SystemKey : e.Key, Keyboard.Modifiers);
    }

    /// <summary>
    /// Starts a click or a drag at a point, as the left button pressed there does.
    /// </summary>
    /// <param name="point">The point, in the lane's coordinates.</param>
    /// <returns><see langword="true"/> when the lane takes the press.</returns>
    internal bool Press(Point point)
    {
        if (Viewport is null ||
            point.X < HeaderColumnWidth ||
            (!IsSeekEnabled && !IsPanEnabled))
        {
            return false;
        }

        pressPoint = point;
        lastDragX = point.X;
        isDragging = false;
        return true;
    }

    /// <summary>
    /// Moves a press to a point: more than a few pixels sideways makes it a drag that pans.
    /// </summary>
    /// <param name="point">The point, in the lane's coordinates.</param>
    internal void Drag(Point point)
    {
        if (pressPoint is not { } press)
        {
            return;
        }

        if (!isDragging &&
            IsPanEnabled &&
            System.Math.Abs(point.X - press.X) > DragThreshold)
        {
            isDragging = true;
            Cursor = Cursors.SizeWE;
            CloseHover();
        }

        if (isDragging)
        {
            PanByPixels(point.X - lastDragX);
            lastDragX = point.X;
        }
    }

    /// <summary>
    /// Ends a press at a point: a click there seeks, a drag ends.
    /// </summary>
    /// <param name="point">The point, in the lane's coordinates.</param>
    /// <returns><see langword="true"/> when there was a press.</returns>
    internal bool Release(Point point)
    {
        if (pressPoint is null)
        {
            return false;
        }

        var wasDragging = isDragging;
        EndPress();

        if (!wasDragging && IsSeekEnabled)
        {
            Seek(HitTest(point));
        }

        return true;
    }

    /// <summary>
    /// Runs what the wheel does at a point: zoom about it with <see cref="WheelZoomModifiers"/> held, or pan with
    /// Shift; any other wheel is left to the scroll viewer around the lane.
    /// </summary>
    /// <param name="point">The point, in the lane's coordinates.</param>
    /// <param name="delta">The wheel delta; above 0 is up.</param>
    /// <param name="modifiers">The modifier keys held.</param>
    /// <returns><see langword="true"/> when the wheel did something.</returns>
    internal bool Wheel(
        Point point,
        int delta,
        ModifierKeys modifiers)
    {
        var scale = Scale();

        if (delta == 0 ||
            Viewport is not { } current ||
            scale.IsEmpty ||
            point.X < HeaderColumnWidth)
        {
            return false;
        }

        if ((modifiers & ModifierKeys.Shift) != ModifierKeys.None)
        {
            if (!IsPanEnabled)
            {
                return false;
            }

            // Wheel up goes back in time, as scrolling up goes back in a list.
            TimeLaneKeys.Pan(current, forward: delta < 0);
            return true;
        }

        if (!IsZoomEnabled ||
            modifiers != WheelZoomModifiers)
        {
            // Left to the scroll viewer around the lane.
            return false;
        }

        current.ZoomAbout(scale.ToTime(point.X - HeaderColumnWidth), delta > 0 ? 0.5 : 2);
        return true;
    }

    /// <summary>
    /// Runs what a key does on the lane.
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
        switch (TimeLaneKeys.For(key, modifiers, FlowDirection))
        {
            case (TimeLaneKeyAction.PanForward or TimeLaneKeyAction.PanBackward) and var pan:
                if (IsPanEnabled)
                {
                    TimeLaneKeys.Pan(current, pan == TimeLaneKeyAction.PanForward);
                }

                return true;
            case TimeLaneKeyAction.NextRange:
                GoToRange(next: true);
                return true;
            case TimeLaneKeyAction.PreviousRange:
                GoToRange(next: false);
                return true;
            case TimeLaneKeyAction.ZoomIn when IsZoomEnabled:
                ZoomAboutPlayhead(0.5);
                return true;
            case TimeLaneKeyAction.ZoomOut when IsZoomEnabled:
                ZoomAboutPlayhead(2);
                return true;
            case TimeLaneKeyAction.ResetZoom when IsZoomEnabled:
                current.Reset();
                return true;
            case TimeLaneKeyAction.Start when IsPanEnabled:
                TimeLaneKeys.GoToStart(current);
                return true;
            case TimeLaneKeyAction.End when IsPanEnabled:
                TimeLaneKeys.GoToEnd(current);
                return true;
            case TimeLaneKeyAction.Seek when IsSeekEnabled:
                Seek(HitAt(Scale(), PlayheadOrMiddle(current)));
                return true;
            case TimeLaneKeyAction.ContextMenu:
                {
                    var x = HeaderColumnWidth + Scale().ToX(PlayheadOrMiddle(current));
                    return OpenContextMenu(new Point(x, ActualHeight), PlacementMode.Relative);
                }

            default:
                return false;
        }
    }

    /// <summary>
    /// Shows the hover tool tip for a point now, as a mouse move there does once the frame is drawn; for tests.
    /// </summary>
    /// <param name="point">The point.</param>
    internal void ShowHover(Point point)
    {
        hoverPoint = point;
        UpdateHover();
    }

    private DateTimeOffset PlayheadOrMiddle(TimeViewport current)
        => TimeLaneKeys.PlayheadOrMiddle(current, Position);

    private TimeLaneHit HitAt(
        TimeLaneScale scale,
        DateTimeOffset time)
    {
        if (scale.IsEmpty)
        {
            return new TimeLaneHit(time, [], [], ValueAt(time), Marker: null);
        }

        EnsureSorted();
        var x = scale.ToX(time);

        return new TimeLaneHit(
            time,
            sortedRanges.At(scale, x, MinimumRangeWidth),
            sortedBands.At(scale, x, MinimumRangeWidth),
            ValueAt(time),
            MarkerNear(scale, x));
    }

    private void Seek(TimeLaneHit hit)
    {
        var args = new TimeLaneHitEventArgs(TimeClickedEvent, this, hit);
        RaiseEvent(args);

        if (args.Handled)
        {
            return;
        }

        if (SeekCommand is { } command)
        {
            if (command.CanExecute(hit.Time))
            {
                command.Execute(hit.Time);
            }

            return;
        }

        SetCurrentValue(PositionProperty, hit.Time);
    }

    private void EndPress()
    {
        pressPoint = null;
        isDragging = false;
        ClearValue(CursorProperty);

        if (IsMouseCaptured)
        {
            ReleaseMouseCapture();
        }
    }

    /// <summary>
    /// Dragging right moves the content right, so the window goes back in time.
    /// </summary>
    private void PanByPixels(double pixels)
    {
        var scale = Scale();

        if (Viewport is { } current && !scale.IsEmpty && pixels != 0)
        {
            current.Pan(-scale.ToSpan(pixels));
        }
    }

    private void ZoomAboutPlayhead(double factor)
    {
        if (Viewport is { } current)
        {
            current.ZoomAbout(PlayheadOrMiddle(current), factor);
        }
    }

    private void GoToRange(bool next)
    {
        if (Viewport is not { } current)
        {
            return;
        }

        EnsureSorted();
        var lanes = new[] { sortedBands.Items };
        var from = Position ?? current.VisibleStart + (current.VisibleSpan / 2);
        var target = next
            ? TimeRangeNavigator.NextStart(lanes, from, NavigationLeadIn)
            : TimeRangeNavigator.PreviousStart(lanes, from, NavigationLeadIn, TimeLaneKeys.PreviousSlack);

        if (target is { } time)
        {
            Seek(HitAt(Scale(), time));
        }
    }

    /// <summary>
    /// Raises <see cref="TimeContextMenuOpening"/> for a point and opens the menu a handler gives.
    /// </summary>
    /// <param name="point">The point, in the lane's coordinates.</param>
    /// <param name="placement">Where the menu opens: at the mouse, or relative to the lane at the point.</param>
    /// <returns><see langword="true"/> when a menu was opened.</returns>
    internal bool OpenContextMenu(
        Point point,
        PlacementMode placement)
    {
        if (point.X < HeaderColumnWidth)
        {
            return false;
        }

        var args = new TimeLaneContextMenuEventArgs(TimeContextMenuOpeningEvent, this, HitTest(point));
        RaiseEvent(args);

        if (args.Menu is not { } menu)
        {
            return false;
        }

        CloseHover();
        menu.PlacementTarget = this;
        menu.Placement = placement;
        menu.HorizontalOffset = placement == PlacementMode.Relative ? point.X : 0;
        menu.VerticalOffset = placement == PlacementMode.Relative ? point.Y : 0;
        menu.IsOpen = true;
        return true;
    }

    /// <summary>
    /// One tool tip update per frame, however often the mouse moves.
    /// </summary>
    private void QueueHover(Point point)
    {
        if (!IsHoverToolTipEnabled)
        {
            return;
        }

        hoverPoint = point;

        if (isHoverQueued)
        {
            return;
        }

        isHoverQueued = true;
        _ = Dispatcher.BeginInvoke(
            DispatcherPriority.Render,
            new Action(() =>
            {
                isHoverQueued = false;

                if (IsMouseOver && pressPoint is null)
                {
                    UpdateHover();
                }
            }));
    }

    private void UpdateHover()
    {
        if (hoverPoint is not { } point ||
            !IsHoverToolTipEnabled ||
            Viewport is null)
        {
            return;
        }

        if (point.X < HeaderColumnWidth)
        {
            CloseHover();
            return;
        }

        var hit = HitTest(point);
        var args = new TimeLaneHoverEventArgs(HoverToolTipOpeningEvent, this, hit);
        RaiseEvent(args);

        var tip = HoverToolTip;

        if (args.Content is { } content)
        {
            tip.ContentTemplate = null;
            tip.Content = content;
        }
        else if (args.Handled)
        {
            tip.IsOpen = false;
            return;
        }
        else if (HoverToolTipTemplate is { } template)
        {
            tip.ContentTemplate = template;
            tip.Content = hit;
        }
        else
        {
            tip.ContentTemplate = null;
            tip.Content = HoverText(hit);
        }

        tip.HorizontalOffset = point.X + 12;
        tip.VerticalOffset = point.Y + 16;
        tip.IsOpen = true;
    }

    private void CloseHover()
    {
        hoverPoint = null;

        if (hoverToolTip is { IsOpen: true })
        {
            hoverToolTip.IsOpen = false;
        }
    }

    /// <summary>
    /// The time with its seconds, then the tool tip of each range, band and marker under the mouse, one per line.
    /// </summary>
    private string HoverText(TimeLaneHit hit)
    {
        var current = Viewport;
        var lines = new List<string>
        {
            TimeText.Moment(
                hit.Time,
                current?.TimeZone ?? TimeZoneInfo.Local,
                LabelMode,
                current?.Minimum ?? hit.Time,
                CultureManager.FormatCulture),
        };

        lines.AddRange(hit.Ranges.Select(x => x.ToolTip).Concat(hit.Bands.Select(x => x.ToolTip)).OfType<string>().Where(x => x.Length > 0));

        if (hit.Marker?.ToolTip is { Length: > 0 } markerText)
        {
            lines.Add(markerText);
        }

        return string.Join(Environment.NewLine, lines);
    }
}