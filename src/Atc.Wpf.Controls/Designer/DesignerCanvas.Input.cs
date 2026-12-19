namespace Atc.Wpf.Controls.Designer;

/// <content>
/// The canvas's input: one state machine for a press, a drag and a release, used by the mouse and by the tests.
/// </content>
public partial class DesignerCanvas
{
    /// <summary>
    /// How far above an item its rotate handle sits, on screen.
    /// </summary>
    private const double RotateHandleDistance = 24;

    private DesignerDrag? drag;
    private DesignerRubberBandAdorner? rubberBand;

    private enum DragKind
    {
        /// <summary>
        /// A press on an item: a drag past the threshold moves the selection, a release selects.
        /// </summary>
        PressOnItem,
        Move,
        Resize,
        Rotate,

        /// <summary>
        /// A press on the empty canvas: a drag past the threshold draws a rubber band, a release clears the selection.
        /// </summary>
        PressOnCanvas,
        RubberBand,
    }

    /// <summary>
    /// Gets a value indicating whether a press, drag or rubber band is going on.
    /// </summary>
    internal bool IsDragging => drag is not null;

    /// <summary>
    /// Gets the rubber band while one is drawn, for tests.
    /// </summary>
    internal Rect? RubberBandBounds
        => drag is { Kind: DragKind.RubberBand } band ? band.Band : null;

    /// <summary>
    /// Starts moving an item with the mouse, as if it was pressed where the pointer is: for an item put on the canvas
    /// under the pointer while the button is down, such as one taken from a toolbox. The item and the rest of its group
    /// are selected alone, the canvas takes the mouse, and the move ends when the button is let go, with
    /// <see cref="ItemsMoved"/>. Escape puts the item back where the move began; it stays on the canvas.
    /// </summary>
    /// <param name="item">An item on the canvas.</param>
    /// <returns>
    /// <see langword="true"/> when the move started: the canvas is in editing mode, and the item is on it, not locked
    /// and allowed to move.
    /// </returns>
    public bool BeginMove(DesignerItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        return BeginMoveAt(item, Mouse.GetPosition(this));
    }

    /// <summary>
    /// Starts moving an item as if it was pressed at a point of the canvas.
    /// </summary>
    /// <param name="item">An item on the canvas.</param>
    /// <param name="point">The pointer, in canvas units.</param>
    /// <returns><see langword="true"/> when the move started.</returns>
    internal bool BeginMoveAt(
        DesignerItem item,
        Point point)
    {
        if (!IsEditingMode ||
            item.IsLocked ||
            !item.AllowMove ||
            !Children.Contains(item))
        {
            return false;
        }

        _ = CancelDrag();
        Select(item);

        // The move is on at once: the drag distance was passed before the item came to the canvas.
        drag = new DesignerDrag(DragKind.Move, point, Keyboard.Modifiers)
        {
            Pressed = item,
            Group = GroupOf(item),
            IsActive = true,
        };
        drag.Remember(DesignerItems.Where(IsMovable));

        _ = Focus();
        _ = CaptureMouse();
        return true;
    }

    /// <summary>
    /// Starts a press at a point of the canvas: on a handle of the one selected item, on an item, or on the empty
    /// canvas.
    /// </summary>
    /// <param name="point">The point, in canvas units.</param>
    /// <param name="modifiers">The modifier keys held.</param>
    /// <returns><see langword="true"/> when the canvas takes the press.</returns>
    internal bool Press(
        Point point,
        ModifierKeys modifiers)
    {
        drag = null;

        if (!IsEditingMode)
        {
            return false;
        }

        if (HandleAt(point) is { } handle)
        {
            var kind = handle.Handle == DesignerHandle.Rotate ? DragKind.Rotate : DragKind.Resize;
            drag = new DesignerDrag(kind, point, modifiers) { Pressed = handle.Item, Handle = handle.Handle, IsActive = true };
            drag.Remember([handle.Item]);
            return true;
        }

        if (ItemAt(point) is not { } item)
        {
            // Ctrl on the empty canvas is left to a zoom box round the canvas, which pans with it.
            if (Has(modifiers, ModifierKeys.Control) || !AllowSelection)
            {
                return false;
            }

            // The selection at the press: kept under the band with Shift, and given back by Escape.
            drag = new DesignerDrag(DragKind.PressOnCanvas, point, modifiers);
            drag.SelectionAtPress.UnionWith(SelectedDesignerItems);
            return true;
        }

        return PressOnItem(item, point, modifiers);
    }

    /// <summary>
    /// A press on an item selects it (or its group) by the modifiers, and starts a move when it is selected.
    /// </summary>
    private bool PressOnItem(
        DesignerItem item,
        Point point,
        ModifierKeys modifiers)
    {
        // Alt and a click select the item alone, also when it is in a group.
        IReadOnlyList<DesignerItem> group = Has(modifiers, ModifierKeys.Alt) ? [item] : GroupOf(item);
        var selectOnRelease = false;

        if (AllowSelection)
        {
            if (Has(modifiers, ModifierKeys.Control))
            {
                if (item.IsSelected)
                {
                    SetSelected(group, isSelected: false, keepOthers: true);
                    return true;
                }

                SetSelected(group, isSelected: true, keepOthers: true);
            }
            else if (Has(modifiers, ModifierKeys.Shift))
            {
                SetSelected(group, isSelected: true, keepOthers: true);
            }
            else if (!item.IsSelected)
            {
                SetSelected(group, isSelected: true, keepOthers: false);
            }
            else
            {
                selectOnRelease = SelectedCount() > group.Count;
            }
        }

        if (!item.IsSelected)
        {
            return true;
        }

        drag = new DesignerDrag(DragKind.PressOnItem, point, modifiers)
        {
            Pressed = item,
            Group = group,
            SelectOnRelease = selectOnRelease,
        };
        return true;
    }

    /// <summary>
    /// Moves the pointer of a press: past the system's drag distance it moves the selection, resizes, turns or
    /// draws a rubber band.
    /// </summary>
    /// <param name="point">The point, in canvas units.</param>
    /// <param name="modifiers">The modifier keys held now: Shift keeps proportions or snaps the angle, Alt leaves
    /// snapping out.</param>
    internal void Drag(
        Point point,
        ModifierKeys modifiers)
    {
        if (drag is not { } current)
        {
            return;
        }

        if (!current.IsActive)
        {
            if (!IsPastDragDistance(current.Start, point))
            {
                return;
            }

            Activate(current);
        }

        switch (current.Kind)
        {
            case DragKind.Move:
                MoveTo(current, point, modifiers);
                break;
            case DragKind.Resize:
                ResizeTo(current, point, modifiers);
                break;
            case DragKind.Rotate:
                RotateTo(current, point, modifiers);
                break;
            case DragKind.RubberBand:
                BandTo(current, point);
                break;
        }
    }

    /// <summary>
    /// Ends a press: a drag reports what changed; a click without a drag selects or clears the selection.
    /// </summary>
    internal void Release()
    {
        if (drag is not { } current)
        {
            return;
        }

        drag = null;

        switch (current.Kind)
        {
            case DragKind.PressOnItem when current.SelectOnRelease && current.Group is { } group:
                SetSelected(group, isSelected: true, keepOthers: false);
                break;
            case DragKind.PressOnCanvas when !Has(current.Modifiers, ModifierKeys.Shift):
                DeselectAll();
                break;
            case DragKind.Move:
                Commit(ItemsMovedEvent, current.Before);
                break;
            case DragKind.Resize:
                Commit(ItemsResizedEvent, current.Before);
                break;
            case DragKind.Rotate:
                foreach (var (item, _, _) in current.Before)
                {
                    item.SetCurrentValue(DesignerItem.AngleProperty, DesignerGeometry.Normalize(item.Angle));
                }

                Commit(ItemsRotatedEvent, current.Before);
                break;
            case DragKind.RubberBand:
                RemoveRubberBand();
                break;
        }
    }

    /// <summary>
    /// Cancels a drag: the items go back to where they were, and a rubber band gives back the selection it had.
    /// </summary>
    /// <returns><see langword="true"/> when there was a press to cancel.</returns>
    internal bool CancelDrag()
    {
        if (drag is not { } current)
        {
            return false;
        }

        drag = null;

        foreach (var (item, bounds, angle) in current.Before)
        {
            Place(item, bounds, angle);
        }

        if (current.Kind == DragKind.RubberBand)
        {
            RemoveRubberBand();
            ChangeSelection(() =>
            {
                foreach (var item in DesignerItems)
                {
                    item.SetCurrentValue(DesignerItem.IsSelectedProperty, BooleanBoxes.Box(current.SelectionAtPress.Contains(item)));
                }
            });
        }

        if (IsMouseCaptured)
        {
            ReleaseMouseCapture();
        }

        return true;
    }

    /// <summary>
    /// Runs a key: the arrows move the selection, Ctrl+A selects all, Escape cancels a drag or clears the selection.
    /// </summary>
    /// <param name="key">The key.</param>
    /// <param name="modifiers">The modifier keys held.</param>
    /// <returns><see langword="true"/> when the key did something.</returns>
    internal bool HandleKey(
        Key key,
        ModifierKeys modifiers)
    {
        if (!IsEditingMode)
        {
            return false;
        }

        switch (key)
        {
            case Key.Escape when CancelDrag():
                return true;
            case Key.Escape when AllowSelection && HasSelectedDesignerItems:
                DeselectAll();
                return true;
            case Key.A when modifiers == ModifierKeys.Control && AllowSelection:
                SelectAll();
                return true;
            case Key.Left or Key.Right or Key.Up or Key.Down when drag is null:
                return Nudge(key, modifiers);
            default:
                return false;
        }
    }

    /// <summary>
    /// Moves items by a distance as one change, as the arrow keys and UI Automation do: kept inside the canvas, and
    /// reported with <see cref="ItemsMoved"/>.
    /// </summary>
    /// <param name="items">The items.</param>
    /// <param name="delta">The distance, in canvas units.</param>
    /// <returns><see langword="true"/> when an item moved.</returns>
    internal bool MoveItems(
        IReadOnlyList<DesignerItem> items,
        Vector delta)
    {
        var before = Snapshot(items.Where(IsMovable));
        if (before.Count == 0)
        {
            return false;
        }

        if (ClampToBounds)
        {
            delta = DesignerGeometry.Clamp(delta, Covered(before), CanvasSize());
        }

        foreach (var (item, bounds, angle) in before)
        {
            Place(item, new Rect(bounds.Left + delta.X, bounds.Top + delta.Y, bounds.Width, bounds.Height), angle);
        }

        return Commit(ItemsMovedEvent, before);
    }

    /// <summary>
    /// Gives an item new bounds and an angle as one change, as UI Automation does, and reports it.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="bounds">The new bounds.</param>
    /// <param name="angle">The new angle.</param>
    /// <param name="routedEvent">The event that reports the change.</param>
    internal void ChangeItem(
        DesignerItem item,
        Rect bounds,
        double angle,
        RoutedEvent routedEvent)
    {
        var before = Snapshot([item]);
        Place(item, bounds, angle);
        Commit(routedEvent, before);
    }

    /// <summary>
    /// Gets how many device-independent pixels on screen one canvas unit is at the current zoom.
    /// </summary>
    /// <returns>The scale; 1 while the canvas is not shown.</returns>
    internal double ScreenScale()
    {
        if (PresentationSource.FromVisual(this)?.RootVisual is not { } root ||
            !root.IsAncestorOf(this))
        {
            return 1;
        }

        var transform = TransformToAncestor(root);
        var length = (transform.Transform(new Point(1, 0)) - transform.Transform(new Point(0, 0))).Length;
        return length > 0 && double.IsFinite(length) ? length : 1;
    }

    /// <summary>
    /// Gets the handle of the one selected item under a point, if any.
    /// </summary>
    /// <param name="point">The point, in canvas units.</param>
    /// <returns>The item and its handle, or <see langword="null"/>.</returns>
    internal (DesignerItem Item, DesignerHandle Handle)? HandleAt(Point point)
    {
        if (OnlySelectedItem() is not { } item)
        {
            return null;
        }

        var (resize, rotate) = HandlesOf(item);
        if (!resize && !rotate)
        {
            return null;
        }

        var local = TranslatePoint(point, item);
        var scale = ScreenScale();
        var reach = ((HandleSize / 2) + 2) / scale;
        var size = item.RenderSize;

        if (resize)
        {
            foreach (var handle in DesignerGeometry.ResizeHandles)
            {
                var at = DesignerGeometry.HandlePoint(handle, size);
                if (System.Math.Abs(local.X - at.X) <= reach && System.Math.Abs(local.Y - at.Y) <= reach)
                {
                    return (item, handle);
                }
            }
        }

        if (rotate)
        {
            var at = new Point(size.Width / 2, -RotateHandleDistance / scale);
            if ((local - at).Length <= reach)
            {
                return (item, DesignerHandle.Rotate);
            }
        }

        return null;
    }

    /// <summary>
    /// Gets the topmost item under a point that is not locked.
    /// </summary>
    /// <param name="point">The point, in canvas units.</param>
    /// <returns>The item, or <see langword="null"/> for the empty canvas.</returns>
    internal DesignerItem? ItemAt(Point point)
    {
        DesignerItem? found = null;
        VisualTreeHelper.HitTest(
            this,
            filterCallback: null,
            result =>
            {
                if (OwnItemOf(result.VisualHit) is { IsLocked: false } item)
                {
                    found = item;
                    return HitTestResultBehavior.Stop;
                }

                return HitTestResultBehavior.Continue;
            },
            new PointHitTestParameters(point));
        return found;
    }

    /// <inheritdoc />
    protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        base.OnPreviewMouseLeftButtonDown(e);

        // Space and a drag, and Ctrl+Shift and a click, belong to a zoom box round the canvas.
        var modifiers = Keyboard.Modifiers;
        if (e.Handled ||
            Keyboard.IsKeyDown(Key.Space) ||
            (Has(modifiers, ModifierKeys.Control) && Has(modifiers, ModifierKeys.Shift)))
        {
            return;
        }

        if (Press(e.GetPosition(this), modifiers))
        {
            _ = Focus();

            if (drag is not null)
            {
                _ = CaptureMouse();
            }

            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        base.OnMouseMove(e);

        var point = e.GetPosition(this);
        SetPointerPosition(point);

        if (drag is not null && e.LeftButton == MouseButtonState.Pressed)
        {
            Drag(point, Keyboard.Modifiers);
        }
    }

    /// <inheritdoc />
    protected override void OnQueryCursor(QueryCursorEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        base.OnQueryCursor(e);

        if (!e.Handled && CursorAt(e.GetPosition(this)) is { } cursor)
        {
            e.Cursor = cursor;
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnPreviewMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        base.OnPreviewMouseLeftButtonUp(e);

        if (drag is null)
        {
            return;
        }

        Release();

        if (IsMouseCaptured)
        {
            ReleaseMouseCapture();
        }

        e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnLostMouseCapture(MouseEventArgs e)
    {
        base.OnLostMouseCapture(e);

        // Capture taken away (another window, a dialog): the drag ends where it is.
        Release();
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);

        if (!IsMouseCaptured)
        {
            SetPointerPosition(null);
        }
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);
        base.OnKeyDown(e);

        if (!e.Handled)
        {
            e.Handled = HandleKey(e.Key == Key.System ? e.SystemKey : e.Key, Keyboard.Modifiers);
        }
    }

    private static bool Has(
        ModifierKeys modifiers,
        ModifierKeys key)
        => (modifiers & key) != ModifierKeys.None;

    private static bool IsMovable(DesignerItem item)
        => item is { IsSelected: true, IsLocked: false, AllowMove: true };

    private static List<(DesignerItem Item, Rect Bounds, double Angle)> Snapshot(
        IEnumerable<DesignerItem> items)
        => items.Select(x => (x, x.Bounds, x.Angle)).ToList();

    private static Rect Covered(
        List<(DesignerItem Item, Rect Bounds, double Angle)> items)
    {
        var covered = Rect.Empty;

        foreach (var (_, bounds, angle) in items)
        {
            covered.Union(DesignerGeometry.TurnedBounds(bounds, angle));
        }

        return covered;
    }

    private static void Place(
        DesignerItem item,
        Rect bounds,
        double angle)
    {
        item.SetCurrentValue(DesignerItem.LeftProperty, bounds.Left);
        item.SetCurrentValue(DesignerItem.TopProperty, bounds.Top);

        if (!DesignerGeometry.AreClose(bounds.Width, item.Bounds.Width))
        {
            item.SetCurrentValue(WidthProperty, bounds.Width);
        }

        if (!DesignerGeometry.AreClose(bounds.Height, item.Bounds.Height))
        {
            item.SetCurrentValue(HeightProperty, bounds.Height);
        }

        item.SetCurrentValue(DesignerItem.AngleProperty, angle);
    }

    private DesignerItem? OwnItemOf(DependencyObject? visual)
    {
        while (visual is not null && !ReferenceEquals(visual, this))
        {
            if (visual is DesignerItem item && ReferenceEquals(VisualTreeHelper.GetParent(item), this))
            {
                return item;
            }

            visual = VisualTreeHelper.GetParent(visual);
        }

        return null;
    }

    private Size CanvasSize()
        => new(Width, Height);

    private bool IsPastDragDistance(
        Point from,
        Point to)
    {
        var scale = ScreenScale();
        return System.Math.Abs(to.X - from.X) * scale >= SystemParameters.MinimumHorizontalDragDistance ||
               System.Math.Abs(to.Y - from.Y) * scale >= SystemParameters.MinimumVerticalDragDistance;
    }

    private void Activate(DesignerDrag current)
    {
        current.IsActive = true;

        switch (current.Kind)
        {
            case DragKind.PressOnItem:
                current.Kind = DragKind.Move;
                current.Remember(DesignerItems.Where(IsMovable));
                break;
            case DragKind.PressOnCanvas:
                current.Kind = DragKind.RubberBand;

                if (AdornerLayer.GetAdornerLayer(this) is { } layer)
                {
                    rubberBand = new DesignerRubberBandAdorner(this);
                    layer.Add(rubberBand);
                }

                break;
        }
    }

    private void MoveTo(
        DesignerDrag current,
        Point point,
        ModifierKeys modifiers)
    {
        if (current.Before.Count == 0)
        {
            return;
        }

        var delta = point - current.Start;

        // The pressed item snaps; the others keep their places relative to it.
        if (!Has(modifiers, ModifierKeys.Alt) &&
            current.Pressed is { } pressed &&
            current.Before.FirstOrDefault(x => ReferenceEquals(x.Item, pressed)) is { Item: not null } start)
        {
            var proposed = start.Bounds.TopLeft + delta;
            proposed = new Point(DesignerGeometry.Snap(proposed.X, GridSnapSize), DesignerGeometry.Snap(proposed.Y, GridSnapSize));

            if (SnapPosition is { } snap)
            {
                proposed = snap(pressed, proposed);
            }

            delta = proposed - start.Bounds.TopLeft;
        }

        if (ClampToBounds)
        {
            delta = DesignerGeometry.Clamp(delta, Covered(current.Before), CanvasSize());
        }

        foreach (var (item, bounds, _) in current.Before)
        {
            item.SetCurrentValue(DesignerItem.LeftProperty, bounds.Left + delta.X);
            item.SetCurrentValue(DesignerItem.TopProperty, bounds.Top + delta.Y);
        }
    }

    private void ResizeTo(
        DesignerDrag current,
        Point point,
        ModifierKeys modifiers)
    {
        var (item, start, angle) = current.Before[0];
        var bounds = DesignerGeometry.Resize(
            start,
            angle,
            current.Handle,
            point - current.Start,
            new Size(item.MinWidth, item.MinHeight),
            Has(modifiers, ModifierKeys.Shift),
            Has(modifiers, ModifierKeys.Alt) ? 0 : GridSnapSize);
        Place(item, bounds, angle);
    }

    private void RotateTo(
        DesignerDrag current,
        Point point,
        ModifierKeys modifiers)
    {
        var (item, start, angle) = current.Before[0];
        var center = new Point(start.Left + (start.Width / 2), start.Top + (start.Height / 2));
        var snap = Has(modifiers, ModifierKeys.Shift) ? RotationSnapAngle : 0;
        item.SetCurrentValue(DesignerItem.AngleProperty, DesignerGeometry.Turn(center, angle, current.Start, point, snap));
    }

    private void BandTo(
        DesignerDrag current,
        Point point)
    {
        var band = new Rect(current.Start, point);
        current.Band = band;
        rubberBand?.Show(band);

        // An item inside the band selects its group with it; with Shift the selection at the press stays.
        var inside = Has(current.Modifiers, ModifierKeys.Shift)
            ? new HashSet<DesignerItem>(current.SelectionAtPress)
            : [];

        foreach (var item in DesignerItems.Where(x => !x.IsLocked))
        {
            if (band.Contains(DesignerGeometry.TurnedBounds(item.Bounds, item.Angle)))
            {
                inside.UnionWith(GroupOf(item));
            }
        }

        ChangeSelection(() =>
        {
            foreach (var item in DesignerItems)
            {
                var selected = inside.Contains(item);
                if (item.IsSelected != selected)
                {
                    item.SetCurrentValue(DesignerItem.IsSelectedProperty, BooleanBoxes.Box(selected));
                }
            }
        });
    }

    private bool Nudge(
        Key key,
        ModifierKeys modifiers)
    {
        var step = GridSnapSize > 0 ? GridSnapSize : 1;

        if (Has(modifiers, ModifierKeys.Shift))
        {
            step *= 10;
        }

        // Right to left the canvas is mirrored: Left moves to the left on screen, which is to larger x.
        var mirrored = FlowDirection == FlowDirection.RightToLeft;
        var delta = key switch
        {
            Key.Left => new Vector(mirrored ? step : -step, 0),
            Key.Right => new Vector(mirrored ? -step : step, 0),
            Key.Up => new Vector(0, -step),
            _ => new Vector(0, step),
        };

        return MoveItems(SelectedDesignerItems.ToList(), delta);
    }

    private void SetSelected(
        IReadOnlyList<DesignerItem> group,
        bool isSelected,
        bool keepOthers)
        => ChangeSelection(() =>
        {
            foreach (var item in DesignerItems)
            {
                var selected = group.Contains(item)
                    ? isSelected
                    : keepOthers && item.IsSelected;
                if (item.IsSelected != selected)
                {
                    item.SetCurrentValue(DesignerItem.IsSelectedProperty, BooleanBoxes.Box(selected));
                }
            }
        });

    /// <summary>
    /// Reports the items whose bounds or angle changed; nothing when none did.
    /// </summary>
    private bool Commit(
        RoutedEvent routedEvent,
        List<(DesignerItem Item, Rect Bounds, double Angle)> before)
    {
        var changes = before
            .Select(x => new DesignerItemChange(x.Item, x.Bounds, x.Item.Bounds, x.Angle, x.Item.Angle))
            .Where(x => x.OldBounds != x.NewBounds || !DesignerGeometry.AreClose(x.OldAngle, x.NewAngle))
            .ToList();

        if (changes.Count == 0)
        {
            return false;
        }

        RaiseEvent(new DesignerItemsChangedEventArgs(routedEvent, this, changes));
        return true;
    }

    private void UpdateRubberBandPlacement()
    {
        if (rubberBand is not null)
        {
            AdornerLayer.GetAdornerLayer(this)?.Update(this);
        }
    }

    private void RemoveRubberBand()
    {
        if (rubberBand is null)
        {
            return;
        }

        AdornerLayer.GetAdornerLayer(this)?.Remove(rubberBand);
        rubberBand = null;
    }

    private void SetPointerPosition(Point? position)
    {
        var old = PointerPosition;
        if (old == position)
        {
            return;
        }

        PointerPosition = position;
        RaiseEvent(new RoutedPropertyChangedEventArgs<Point?>(old, position, PointerPositionChangedEvent));
    }

    /// <summary>
    /// The cursor says what a press does here: resize or turn on a handle, move on a movable item.
    /// </summary>
    private Cursor? CursorAt(Point point)
    {
        if (!IsEditingMode)
        {
            return null;
        }

        if (drag is { IsActive: true } current)
        {
            return current.Kind switch
            {
                DragKind.Move => Cursors.SizeAll,
                DragKind.Rotate => Cursors.Hand,
                DragKind.Resize when current.Pressed is { } pressed => DesignerGeometry.ResizeCursor(current.Handle, pressed.Angle),
                _ => null,
            };
        }

        if (HandleAt(point) is { } handle)
        {
            return handle.Handle == DesignerHandle.Rotate
                ? Cursors.Hand
                : DesignerGeometry.ResizeCursor(handle.Handle, handle.Item.Angle);
        }

        return ItemAt(point) is { AllowMove: true }
            ? Cursors.SizeAll
            : null;
    }

    /// <summary>
    /// One press, from the button going down to it coming up.
    /// </summary>
    private sealed class DesignerDrag(
        DragKind kind,
        Point start,
        ModifierKeys modifiers)
    {
        public DragKind Kind { get; set; } = kind;

        public Point Start { get; } = start;

        public ModifierKeys Modifiers { get; } = modifiers;

        public bool IsActive { get; set; }

        public DesignerItem? Pressed { get; init; }

        public IReadOnlyList<DesignerItem>? Group { get; init; }

        public DesignerHandle Handle { get; init; }

        public bool SelectOnRelease { get; init; }

        public Rect? Band { get; set; }

        public HashSet<DesignerItem> SelectionAtPress { get; } = [];

        public List<(DesignerItem Item, Rect Bounds, double Angle)> Before { get; } = [];

        public void Remember(IEnumerable<DesignerItem> items)
        {
            Before.Clear();
            Before.AddRange(Snapshot(items));
        }
    }
}