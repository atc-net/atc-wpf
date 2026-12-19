namespace Atc.Wpf.Controls.Tests.Designer;

public sealed class DesignerCanvasTests : WpfTestBase
{
    [StaFact]
    public void A_click_selects_an_item_and_a_click_on_the_empty_canvas_clears_the_selection()
    {
        var (canvas, a, _, _) = NewCanvas();
        var window = Host(canvas);
        var events = new List<DesignerSelectionChangedEventArgs>();
        canvas.SelectionChanged += (_, e) => events.Add(e);

        try
        {
            Click(canvas, 35, 30);

            Assert.Equal([a], canvas.SelectedDesignerItems);
            Assert.True(canvas.HasSelectedDesignerItems);
            var first = Assert.Single(events);
            Assert.Equal([a], first.AddedItems);
            Assert.Empty(first.RemovedItems);

            // The same click again changes nothing.
            Click(canvas, 35, 30);
            Assert.Single(events);

            Click(canvas, 400, 200);

            Assert.Empty(canvas.SelectedDesignerItems);
            Assert.False(canvas.HasSelectedDesignerItems);
            Assert.Equal(2, events.Count);
            Assert.Equal([a], events[1].RemovedItems);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Shift_adds_Ctrl_toggles_and_Alt_picks_one_item_out_of_its_group()
    {
        var (canvas, a, b, c) = NewCanvas();
        var group = Guid.NewGuid();
        a.GroupId = group;
        b.GroupId = group;
        var window = Host(canvas);

        try
        {
            Click(canvas, 225, 120);
            Assert.Equal([c], canvas.SelectedDesignerItems);

            Click(canvas, 35, 30, ModifierKeys.Shift);
            Assert.Equal([a, b, c], canvas.SelectedDesignerItems);

            Click(canvas, 125, 30, ModifierKeys.Control);
            Assert.Equal([c], canvas.SelectedDesignerItems);

            Click(canvas, 35, 30, ModifierKeys.Control);
            Assert.Equal([a, b, c], canvas.SelectedDesignerItems);

            Click(canvas, 35, 30, ModifierKeys.Alt);
            Assert.Equal([a], canvas.SelectedDesignerItems);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_click_on_one_of_several_selected_items_selects_it_alone_and_a_drag_moves_them_all()
    {
        var (canvas, a, b, c) = NewCanvas();
        var window = Host(canvas);
        var moves = new List<DesignerItemsChangedEventArgs>();
        canvas.ItemsMoved += (_, e) => moves.Add(e);

        try
        {
            canvas.Select(a);
            canvas.Select(b, addToSelection: true);
            Click(canvas, 35, 30);
            Assert.Equal([a], canvas.SelectedDesignerItems);

            canvas.Select(b, addToSelection: true);
            Assert.True(canvas.Press(new Point(35, 30), ModifierKeys.None));
            canvas.Drag(new Point(45, 50), ModifierKeys.None);
            canvas.Release();

            Assert.Equal([a, b], canvas.SelectedDesignerItems);
            Assert.Equal(new Point(20, 30), new Point(a.Left, a.Top));
            Assert.Equal(new Point(110, 30), new Point(b.Left, b.Top));
            Assert.Equal(new Point(200, 100), new Point(c.Left, c.Top));
            Assert.Equal(20d, Canvas.GetLeft(a));

            var move = Assert.Single(moves);
            Assert.Equal(2, move.Changes.Count);
            var change = move.Changes.Single(x => ReferenceEquals(x.Item, a));
            Assert.Equal(new Rect(10, 10, 50, 40), change.OldBounds);
            Assert.Equal(new Rect(20, 30, 50, 40), change.NewBounds);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_group_is_selected_and_moved_as_one_and_another_canvas_hears_nothing()
    {
        var (canvas, a, b, c) = NewCanvas();
        var group = Guid.NewGuid();
        a.GroupId = group;
        b.GroupId = group;
        var (other, _, _, _) = NewCanvas();
        var otherEvents = 0;
        other.SelectionChanged += (_, _) => otherEvents++;
        other.ItemsMoved += (_, _) => otherEvents++;
        var window = Host(new StackPanel { Children = { canvas, other } });

        try
        {
            Assert.True(canvas.Press(new Point(35, 30), ModifierKeys.None));
            canvas.Drag(new Point(45, 40), ModifierKeys.None);
            canvas.Release();

            Assert.Equal([a, b], canvas.SelectedDesignerItems);
            Assert.Equal(new Point(20, 20), new Point(a.Left, a.Top));
            Assert.Equal(new Point(110, 20), new Point(b.Left, b.Top));
            Assert.Equal(new Point(200, 100), new Point(c.Left, c.Top));

            Assert.Empty(other.SelectedDesignerItems);
            Assert.Equal(0, otherEvents);

            // Groups in a group: a click selects the outermost.
            var parent = Guid.NewGuid();
            a.ParentGroupId = parent;
            b.ParentGroupId = parent;
            c.GroupId = Guid.NewGuid();
            c.ParentGroupId = parent;
            canvas.DeselectAll();
            Click(canvas, 225, 120);
            Assert.Equal([a, b, c], canvas.SelectedDesignerItems);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void An_item_belongs_to_its_group_its_parent_group_and_as_a_group_item_to_its_own_id()
    {
        var item = new DesignerItem();
        var group = Guid.NewGuid();
        var parent = Guid.NewGuid();

        Assert.NotEqual(Guid.Empty, item.Id);
        Assert.NotEqual(item.Id, new DesignerItem().Id);
        Assert.Equal(Guid.Empty, item.OutermostGroupId);
        Assert.False(item.IsInGroup(Guid.Empty));

        item.IsGroup = true;
        Assert.Equal(item.Id, item.OutermostGroupId);
        Assert.True(item.IsInGroup(item.Id));

        item.GroupId = group;
        Assert.Equal(group, item.OutermostGroupId);

        item.ParentGroupId = parent;
        Assert.Equal(parent, item.OutermostGroupId);
        Assert.True(item.IsInGroup(group));
        Assert.True(item.IsInGroup(parent));
        Assert.False(item.IsInGroup(Guid.NewGuid()));
    }

    [StaFact]
    public void BeginMove_moves_an_item_put_under_the_pointer_until_the_button_is_let_go()
    {
        var (canvas, a, b, _) = NewCanvas();
        var window = Host(canvas);
        var moves = new List<DesignerItemsChangedEventArgs>();
        canvas.ItemsMoved += (_, e) => moves.Add(e);

        try
        {
            var item = new DesignerItem { Left = 300, Top = 100, Width = 40, Height = 30 };
            canvas.Children.Add(item);
            canvas.Select(a);
            ThemedHost.Pump();

            Assert.True(canvas.BeginMoveAt(item, new Point(320, 115)));
            Assert.Equal([item], canvas.SelectedDesignerItems);
            Assert.True(canvas.IsDragging);

            // The move is on at once, also for a step under the drag distance.
            canvas.Drag(new Point(321, 116), ModifierKeys.None);
            Assert.Equal(301, item.Left, 6);

            canvas.Drag(new Point(350, 135), ModifierKeys.None);
            canvas.Release();

            Assert.False(canvas.IsDragging);
            Assert.Equal(new Rect(330, 120, 40, 30), item.Bounds);
            var change = Assert.Single(Assert.Single(moves).Changes);
            Assert.Same(item, change.Item);
            Assert.Equal(new Rect(300, 100, 40, 30), change.OldBounds);

            // Escape puts it back where the move began, and it stays on the canvas.
            Assert.True(canvas.BeginMoveAt(item, new Point(340, 130)));
            canvas.Drag(new Point(400, 200), ModifierKeys.None);
            Assert.True(canvas.CancelDrag());
            Assert.Equal(new Rect(330, 120, 40, 30), item.Bounds);
            Assert.Contains(item, canvas.DesignerItems);
            Assert.Single(moves);

            // Not a locked item, one that may not move, one on no canvas, nor without editing mode.
            b.IsLocked = true;
            Assert.False(canvas.BeginMoveAt(b, new Point(120, 30)));
            Assert.False(canvas.BeginMoveAt(new DesignerItem(), new Point(10, 10)));

            item.AllowMove = false;
            Assert.False(canvas.BeginMoveAt(item, new Point(340, 130)));

            item.AllowMove = true;
            canvas.IsEditingMode = false;
            Assert.False(canvas.BeginMoveAt(item, new Point(340, 130)));
            Assert.False(canvas.IsDragging);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Ctrl_and_a_press_on_the_empty_canvas_are_left_to_a_zoom_box()
    {
        var (canvas, a, _, _) = NewCanvas();
        var window = Host(canvas);

        try
        {
            canvas.Select(a);

            Assert.False(canvas.Press(new Point(400, 200), ModifierKeys.Control));
            Assert.False(canvas.IsDragging);
            Assert.Equal([a], canvas.SelectedDesignerItems);

            Assert.True(canvas.Press(new Point(400, 200), ModifierKeys.None));
            Assert.True(canvas.IsDragging);
            canvas.Release();
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_press_that_moves_less_than_the_drag_distance_is_a_click()
    {
        var (canvas, a, _, _) = NewCanvas();
        var window = Host(canvas);
        var moves = 0;
        canvas.ItemsMoved += (_, _) => moves++;

        try
        {
            Assert.True(canvas.Press(new Point(35, 30), ModifierKeys.None));
            canvas.Drag(new Point(36, 31), ModifierKeys.None);
            canvas.Release();

            Assert.Equal(new Point(10, 10), new Point(a.Left, a.Top));
            Assert.True(a.IsSelected);
            Assert.Equal(0, moves);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_move_snaps_the_pressed_item_to_the_grid_and_Alt_leaves_the_grid_out()
    {
        var (canvas, a, b, _) = NewCanvas();
        a.Left = 12;
        a.Top = 13;
        canvas.GridSnapSize = 10;
        var window = Host(canvas);

        try
        {
            canvas.Select(a);
            canvas.Select(b, addToSelection: true);

            Assert.True(canvas.Press(new Point(35, 30), ModifierKeys.None));
            canvas.Drag(new Point(49, 33), ModifierKeys.None);

            Assert.Equal(new Point(30, 20), new Point(a.Left, a.Top));
            Assert.Equal(new Point(118, 17), new Point(b.Left, b.Top));

            canvas.Drag(new Point(49, 33), ModifierKeys.Alt);
            canvas.Release();

            Assert.Equal(new Point(26, 16), new Point(a.Left, a.Top));
            Assert.Equal(new Point(114, 13), new Point(b.Left, b.Top));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_owners_snap_moves_the_dragged_item_and_the_others_by_as_much()
    {
        var (canvas, a, b, _) = NewCanvas();
        var asked = new List<DesignerItem>();
        canvas.SnapPosition = (item, proposed) =>
        {
            asked.Add(item);
            return new Point(System.Math.Round(proposed.X / 25) * 25, proposed.Y);
        };
        var window = Host(canvas);

        try
        {
            canvas.Select(a);
            canvas.Select(b, addToSelection: true);

            Assert.True(canvas.Press(new Point(35, 30), ModifierKeys.None));
            canvas.Drag(new Point(49, 30), ModifierKeys.None);
            canvas.Release();

            Assert.Equal(25, a.Left);
            Assert.Equal(115, b.Left);
            Assert.All(asked, x => Assert.Same(a, x));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_move_keeps_the_items_on_the_canvas_by_their_turned_bounds()
    {
        var (canvas, a, _, _) = NewCanvas();
        var window = Host(canvas);

        try
        {
            Assert.True(canvas.Press(new Point(35, 30), ModifierKeys.None));
            canvas.Drag(new Point(-100, -100), ModifierKeys.None);
            Assert.Equal(new Point(0, 0), new Point(a.Left, a.Top));

            canvas.Drag(new Point(1000, 1000), ModifierKeys.None);
            canvas.Release();
            Assert.Equal(new Point(450, 210), new Point(a.Left, a.Top));

            // Turned a quarter, the 50 x 40 item covers 40 x 50 about the same centre.
            a.Left = 10;
            a.Top = 10;
            a.Angle = 90;
            ThemedHost.Pump();
            Assert.True(canvas.Press(new Point(35, 30), ModifierKeys.None));
            canvas.Drag(new Point(-100, -100), ModifierKeys.None);
            canvas.Release();
            Assert.Equal(new Point(-5, 5), new Point(a.Left, a.Top));

            canvas.ClampToBounds = false;
            Assert.True(canvas.Press(new Point(30, 30), ModifierKeys.None));
            canvas.Drag(new Point(0, 0), ModifierKeys.None);
            canvas.Release();
            Assert.Equal(new Point(-35, -25), new Point(a.Left, a.Top));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Escape_during_a_drag_puts_the_items_back_and_then_clears_the_selection()
    {
        var (canvas, a, _, _) = NewCanvas();
        var window = Host(canvas);
        var moves = 0;
        canvas.ItemsMoved += (_, _) => moves++;

        try
        {
            Assert.True(canvas.Press(new Point(35, 30), ModifierKeys.None));
            canvas.Drag(new Point(135, 130), ModifierKeys.None);
            Assert.Equal(110, a.Left);

            Assert.True(canvas.HandleKey(Key.Escape, ModifierKeys.None));
            Assert.Equal(new Point(10, 10), new Point(a.Left, a.Top));
            Assert.False(canvas.IsDragging);

            canvas.Release();
            Assert.Equal(0, moves);
            Assert.True(a.IsSelected);

            Assert.True(canvas.HandleKey(Key.Escape, ModifierKeys.None));
            Assert.False(a.IsSelected);
            Assert.False(canvas.HandleKey(Key.Escape, ModifierKeys.None));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_handles_of_the_only_selected_item_resize_it()
    {
        var (canvas, a, b, _) = NewCanvas();
        var window = Host(canvas);
        var resizes = new List<DesignerItemsChangedEventArgs>();
        canvas.ItemsResized += (_, e) => resizes.Add(e);

        try
        {
            canvas.Select(a);
            ThemedHost.Pump();

            Assert.Equal((a, nameof(DesignerHandle.BottomRight)), Handle(canvas, 60, 50));
            Assert.Equal((a, nameof(DesignerHandle.Top)), Handle(canvas, 35, 10));

            Assert.True(canvas.Press(new Point(60, 50), ModifierKeys.None));
            canvas.Drag(new Point(80, 60), ModifierKeys.None);
            canvas.Release();

            Assert.Equal(new Rect(10, 10, 70, 50), a.Bounds);
            var change = Assert.Single(Assert.Single(resizes).Changes);
            Assert.Equal(new Rect(10, 10, 50, 40), change.OldBounds);
            Assert.Equal(new Rect(10, 10, 70, 50), change.NewBounds);
            Assert.True(a.IsSelected);

            // Two selected items show no handles.
            canvas.Select(b, addToSelection: true);
            Assert.Null(canvas.HandleAt(new Point(80, 60)));

            // An item that may not be resized shows only its rotate handle.
            canvas.Select(a);
            a.AllowResize = false;
            Assert.Null(canvas.HandleAt(new Point(80, 60)));
            Assert.Equal((false, true), canvas.HandlesOf(a));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_rotate_handle_turns_the_item_about_its_centre_and_Shift_snaps_the_angle()
    {
        var (canvas, a, _, _) = NewCanvas();
        var window = Host(canvas);
        var turns = new List<DesignerItemsChangedEventArgs>();
        canvas.ItemsRotated += (_, e) => turns.Add(e);

        try
        {
            canvas.Select(a);
            ThemedHost.Pump();

            // 24 above the top middle of the item, whose centre is at (35, 30).
            Assert.Equal((a, nameof(DesignerHandle.Rotate)), Handle(canvas, 35, -14));
            Assert.True(canvas.Press(new Point(35, -14), ModifierKeys.None));
            canvas.Drag(new Point(85, 30), ModifierKeys.None);
            canvas.Release();

            Assert.Equal(90, a.Angle, 6);
            var change = Assert.Single(Assert.Single(turns).Changes);
            Assert.Equal(0, change.OldAngle);
            Assert.Equal(90, change.NewAngle, 6);
            Assert.Equal(new Rect(10, 10, 50, 40), a.Bounds);

            // Turned a quarter (after a layout pass, as between two mouse presses), the handle is to the right of
            // the centre.
            ThemedHost.Pump();
            Assert.True(canvas.Press(new Point(79, 30), ModifierKeys.None));
            canvas.Drag(new Point(85, 75), ModifierKeys.Shift);
            canvas.Release();

            Assert.Equal(135, a.Angle, 6);

            // A turn past a whole turn is brought back into one.
            ThemedHost.Pump();
            Assert.True(canvas.Press(HandleOnCanvas(canvas, a, DesignerHandle.Rotate), ModifierKeys.None));
            canvas.Drag(new Point(35, -20), ModifierKeys.Shift);
            canvas.Release();

            Assert.Equal(0, a.Angle, 6);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_rubber_band_selects_the_items_inside_it_with_their_groups()
    {
        var (canvas, a, b, c) = NewCanvas();
        var window = Host(canvas);

        try
        {
            Assert.True(canvas.Press(new Point(5, 5), ModifierKeys.None));
            canvas.Drag(new Point(160, 60), ModifierKeys.None);

            Assert.Equal(new Rect(5, 5, 155, 55), canvas.RubberBandBounds);
            Assert.Equal([a, b], canvas.SelectedDesignerItems);

            canvas.Drag(new Point(100, 60), ModifierKeys.None);
            Assert.Equal([a], canvas.SelectedDesignerItems);

            canvas.Release();
            Assert.Null(canvas.RubberBandBounds);
            Assert.Equal([a], canvas.SelectedDesignerItems);

            // An item in the band brings its group, also the part outside the band.
            c.GroupId = a.GroupId = Guid.NewGuid();
            canvas.DeselectAll();
            Assert.True(canvas.Press(new Point(5, 5), ModifierKeys.None));
            canvas.Drag(new Point(100, 60), ModifierKeys.None);
            canvas.Release();
            Assert.Equal([a, c], canvas.SelectedDesignerItems);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Shift_keeps_the_selection_under_a_rubber_band_and_Escape_gives_it_back()
    {
        var (canvas, a, b, c) = NewCanvas();
        var window = Host(canvas);

        try
        {
            canvas.Select(c);

            Assert.True(canvas.Press(new Point(5, 5), ModifierKeys.Shift));
            canvas.Drag(new Point(160, 60), ModifierKeys.None);
            canvas.Release();
            Assert.Equal([a, b, c], canvas.SelectedDesignerItems);

            // A click with Shift on the empty canvas keeps the selection.
            Click(canvas, 400, 200, ModifierKeys.Shift);
            Assert.Equal([a, b, c], canvas.SelectedDesignerItems);

            canvas.Select(c);
            Assert.True(canvas.Press(new Point(5, 5), ModifierKeys.None));
            canvas.Drag(new Point(160, 60), ModifierKeys.None);
            Assert.Equal([a, b], canvas.SelectedDesignerItems);

            Assert.True(canvas.HandleKey(Key.Escape, ModifierKeys.None));
            Assert.Equal([c], canvas.SelectedDesignerItems);
            Assert.Null(canvas.RubberBandBounds);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_locked_item_is_never_selected_and_a_press_on_it_starts_a_rubber_band()
    {
        var (canvas, a, b, c) = NewCanvas();
        a.IsLocked = true;
        var window = Host(canvas);

        try
        {
            // From the bottom right of a, round c.
            Assert.True(canvas.Press(new Point(55, 45), ModifierKeys.None));
            canvas.Drag(new Point(260, 150), ModifierKeys.None);
            canvas.Release();

            Assert.Equal([c], canvas.SelectedDesignerItems);
            Assert.Equal(new Point(10, 10), new Point(a.Left, a.Top));

            canvas.SelectAll();
            Assert.Equal([b, c], canvas.SelectedDesignerItems);

            canvas.Select(a);
            Assert.Empty(canvas.SelectedDesignerItems);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Without_editing_mode_nothing_is_selected_moved_or_drawn()
    {
        var (canvas, a, _, _) = NewCanvas();
        canvas.IsEditingMode = false;
        var window = Host(canvas);

        try
        {
            Assert.False(canvas.Press(new Point(35, 30), ModifierKeys.None));
            Assert.False(canvas.HandleKey(Key.A, ModifierKeys.Control));
            Assert.Empty(canvas.SelectedDesignerItems);

            // Selected in code, it shows no handles.
            a.IsSelected = true;
            ThemedHost.Pump();
            Assert.Null(canvas.AdornerOf(a));
            Assert.Equal((false, false), canvas.HandlesOf(a));
            Assert.False(canvas.HandleKey(Key.Right, ModifierKeys.None));

            canvas.IsEditingMode = true;
            Assert.NotNull(canvas.AdornerOf(a));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_arrow_keys_move_the_selection_by_a_unit_or_a_grid_step_and_Shift_ten_times_as_far()
    {
        var (canvas, a, _, _) = NewCanvas();
        var window = Host(canvas);
        var moves = 0;
        canvas.ItemsMoved += (_, _) => moves++;

        try
        {
            Assert.False(canvas.HandleKey(Key.Right, ModifierKeys.None));

            canvas.Select(a);
            Assert.True(canvas.HandleKey(Key.Right, ModifierKeys.None));
            Assert.Equal(11, a.Left);

            Assert.True(canvas.HandleKey(Key.Right, ModifierKeys.Shift));
            Assert.Equal(21, a.Left);

            canvas.GridSnapSize = 10;
            Assert.True(canvas.HandleKey(Key.Down, ModifierKeys.Shift));
            Assert.Equal(110, a.Top);

            Assert.True(canvas.HandleKey(Key.Up, ModifierKeys.None));
            Assert.Equal(100, a.Top);

            // Mirrored right to left, the left arrow moves to the left on screen: to a larger x.
            canvas.FlowDirection = FlowDirection.RightToLeft;
            Assert.True(canvas.HandleKey(Key.Left, ModifierKeys.None));
            Assert.Equal(31, a.Left);

            Assert.Equal(5, moves);

            // From the keyboard, through the canvas's own key handling.
            var source = PresentationSource.FromVisual(canvas)!;
            var key = new KeyEventArgs(Keyboard.PrimaryDevice, source, 0, Key.Right) { RoutedEvent = Keyboard.KeyDownEvent };
            canvas.RaiseEvent(key);
            Assert.True(key.Handled);
            Assert.Equal(21, a.Left);

            var letter = new KeyEventArgs(Keyboard.PrimaryDevice, source, 0, Key.B) { RoutedEvent = Keyboard.KeyDownEvent };
            canvas.RaiseEvent(letter);
            Assert.False(letter.Handled);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Ctrl_A_selects_every_item_that_is_not_locked()
    {
        var (canvas, a, b, c) = NewCanvas();
        c.IsLocked = true;
        var window = Host(canvas);
        var events = 0;
        canvas.SelectionChanged += (_, _) => events++;

        try
        {
            Assert.True(canvas.HandleKey(Key.A, ModifierKeys.Control));
            Assert.Equal([a, b], canvas.SelectedDesignerItems);
            Assert.Equal(1, events);

            canvas.AllowSelection = false;
            Assert.False(canvas.HandleKey(Key.A, ModifierKeys.Control));
            Assert.False(canvas.HandleKey(Key.Escape, ModifierKeys.None));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_selected_item_shows_its_outline_and_the_only_one_its_handles()
    {
        var (canvas, a, b, _) = NewCanvas();
        var window = Host(canvas);
        var events = new List<DesignerSelectionChangedEventArgs>();

        try
        {
            canvas.Select(a);
            ThemedHost.Pump();
            Assert.NotNull(canvas.AdornerOf(a));
            Assert.Equal((true, true), canvas.HandlesOf(a));

            canvas.Select(b, addToSelection: true);
            Assert.NotNull(canvas.AdornerOf(b));
            Assert.Equal((false, false), canvas.HandlesOf(a));

            canvas.DeselectAll();
            Assert.Null(canvas.AdornerOf(a));
            Assert.Null(canvas.AdornerOf(b));

            // An item that leaves the canvas selected is reported as deselected, and its outline goes with it.
            canvas.Select(a);
            var adorner = canvas.AdornerOf(a)!;
            canvas.SelectionChanged += (_, e) => events.Add(e);
            canvas.Children.Remove(a);

            Assert.Null(canvas.AdornerOf(a));
            Assert.Null(VisualTreeHelper.GetParent(adorner));
            Assert.Equal([a], Assert.Single(events).RemovedItems);
            Assert.False(canvas.HasSelectedDesignerItems);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// During a zoom every selected item's outline is drawn again each frame: drawing one must not walk every item.
    /// </summary>
    [StaFact]
    public void Drawing_the_selection_again_does_not_count_it_again_for_every_outline()
    {
        var canvas = new DesignerCanvas
        {
            Width = 1000,
            Height = 1000,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
        };

        for (var i = 0; i < 40; i++)
        {
            canvas.Children.Add(Item((i % 10) * 60, (i / 10) * 60));
        }

        var window = Host(canvas);

        try
        {
            foreach (var item in canvas.Children.OfType<DesignerItem>().Take(20))
            {
                canvas.Select(item, addToSelection: true);
            }

            ThemedHost.Pump();
            var walks = canvas.SelectionCountWalks;
            var first = canvas.AdornerOf(canvas.Children.OfType<DesignerItem>().First())!;
            var pens = first.PensMade;

            foreach (var item in canvas.Children.OfType<DesignerItem>().Take(20))
            {
                canvas.AdornerOf(item)!.InvalidateVisual();
            }

            ThemedHost.Pump();

            Assert.InRange(canvas.SelectionCountWalks - walks, 0, 1);
            Assert.Equal(pens, first.PensMade);
            Assert.Equal((false, false), canvas.HandlesOf(canvas.Children.OfType<DesignerItem>().First()));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_handles_keep_their_size_on_screen_when_the_canvas_is_scaled()
    {
        var (canvas, a, _, _) = NewCanvas();
        var frame = new Border
        {
            Child = canvas,
            LayoutTransform = new ScaleTransform(2, 2),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
        };
        var window = Host(frame);

        try
        {
            canvas.Select(a);
            ThemedHost.Pump();

            Assert.Equal(2, canvas.ScreenScale(), 6);
            Assert.Equal(2, canvas.AdornerOf(a)!.DrawnScale, 6);

            // A handle is 8 on screen: half of it and 2 more, 3 canvas units at twice the size.
            Assert.NotNull(canvas.HandleAt(new Point(62.9, 50)));
            Assert.Null(canvas.HandleAt(new Point(63.5, 50)));

            // The drag distance is on screen: three quarters of it in canvas units is one and a half at twice the size.
            var step = SystemParameters.MinimumHorizontalDragDistance * 0.75;
            Assert.True(canvas.Press(new Point(35, 30), ModifierKeys.None));
            canvas.Drag(new Point(35 + step, 30), ModifierKeys.None);
            canvas.Release();
            Assert.Equal(10 + step, a.Left, 6);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void In_a_zoom_box_the_handles_follow_the_zoom()
    {
        var (canvas, a, _, _) = NewCanvas();
        var zoomBox = new ZoomBox { Content = canvas, UseAnimations = false };
        var window = ThemedHost.Show(zoomBox, "Styles/Controls.xaml");

        try
        {
            canvas.Select(a);
            ThemedHost.Pump();
            var before = canvas.ScreenScale();

            zoomBox.ViewportZoom = before * 2;
            ThemedHost.Pump();

            Assert.Equal(before * 2, canvas.ScreenScale(), 6);
            Assert.Equal(canvas.ScreenScale(), canvas.AdornerOf(a)!.DrawnScale, 6);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void In_a_zoom_scroll_viewer_the_handles_follow_the_zoom()
    {
        var (canvas, a, _, _) = NewCanvas();
        var viewer = new ZoomScrollViewer { Content = canvas, Width = 400, Height = 300 };
        var window = ThemedHost.Show(viewer, "Styles/Controls.xaml");

        try
        {
            canvas.Select(a);
            ThemedHost.Pump();
            var zoomBox = viewer.ZoomContent!;
            zoomBox.UseAnimations = false;
            var before = canvas.ScreenScale();

            zoomBox.ViewportZoom = before * 2;
            ThemedHost.Pump();

            Assert.Equal(before * 2, canvas.ScreenScale(), 6);
            Assert.Equal(canvas.ScreenScale(), canvas.AdornerOf(a)!.DrawnScale, 6);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_given_zoom_box_outside_the_tree_moves_the_handles_when_it_zooms()
    {
        // A mirror: the canvas is not inside the box, but its scale follows the box's zoom.
        var (canvas, a, _, _) = NewCanvas();
        var mirror = new ScaleTransform(1, 1);
        var holder = new Border { Child = canvas, RenderTransform = mirror };
        var zoomBox = new ZoomBox { Content = new Border { Width = 100, Height = 100 }, UseAnimations = false };
        canvas.ZoomBox = zoomBox;
        var window = ThemedHost.Show(holder, "Styles/Controls.xaml");

        try
        {
            canvas.Select(a);
            ThemedHost.Pump();
            var before = canvas.ScreenScale();

            mirror.ScaleX = mirror.ScaleY = 2;
            zoomBox.ViewportZoom = 2;
            ThemedHost.Pump();

            Assert.Equal(before * 2, canvas.ScreenScale(), 6);
            Assert.Equal(canvas.ScreenScale(), canvas.AdornerOf(a)!.DrawnScale, 6);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_binding_on_the_place_is_two_way_by_default_and_follows_a_drag()
    {
        var (canvas, a, _, _) = NewCanvas();
        var place = new DesignerTestPlace { X = 10, Y = 10 };
        a.SetBinding(DesignerItem.LeftProperty, new Binding(nameof(DesignerTestPlace.X)) { Source = place });
        a.SetBinding(DesignerItem.TopProperty, new Binding(nameof(DesignerTestPlace.Y)) { Source = place });
        var window = Host(canvas);

        try
        {
            Assert.True(canvas.Press(new Point(35, 30), ModifierKeys.None));
            canvas.Drag(new Point(45, 50), ModifierKeys.None);
            canvas.Release();

            Assert.Equal(20, place.X);
            Assert.Equal(30, place.Y);
            Assert.True(BindingOperations.IsDataBound(a, DesignerItem.LeftProperty));
            Assert.True(BindingOperations.IsDataBound(a, DesignerItem.TopProperty));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void An_item_without_a_size_of_its_own_gets_one_when_it_is_resized()
    {
        var canvas = new DesignerCanvas { Width = 500, Height = 250 };
        var item = new DesignerItem { Left = 10, Top = 10, Content = new Border { Width = 30, Height = 20 } };
        canvas.Children.Add(item);
        var window = Host(canvas);

        try
        {
            Assert.Equal(new Rect(10, 10, 30, 20), item.Bounds);

            canvas.Select(item);
            ThemedHost.Pump();
            Assert.True(canvas.Press(new Point(40, 30), ModifierKeys.None));
            canvas.Drag(new Point(50, 40), ModifierKeys.None);
            canvas.Release();

            Assert.Equal(40, item.Width);
            Assert.Equal(30, item.Height);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void UI_Automation_selects_moves_resizes_and_turns_an_item()
    {
        var (canvas, a, b, _) = NewCanvas();
        a.Content = "Pump";
        var window = Host(canvas);
        var reported = new List<string>();
        canvas.ItemsMoved += (_, _) => reported.Add("moved");
        canvas.ItemsResized += (_, _) => reported.Add("resized");
        canvas.ItemsRotated += (_, _) => reported.Add("rotated");

        try
        {
            var canvasPeer = UIElementAutomationPeer.CreatePeerForElement(canvas);
            Assert.Equal(AutomationControlType.List, canvasPeer.GetAutomationControlType());
            var selection = Assert.IsAssignableFrom<ISelectionProvider>(canvasPeer.GetPattern(PatternInterface.Selection));
            Assert.True(selection.CanSelectMultiple);

            var peer = UIElementAutomationPeer.CreatePeerForElement(a);
            Assert.Equal(AutomationControlType.ListItem, peer.GetAutomationControlType());
            Assert.Equal("Pump", peer.GetName());

            var item = Assert.IsAssignableFrom<ISelectionItemProvider>(peer.GetPattern(PatternInterface.SelectionItem));
            item.Select();
            Assert.Equal([a], canvas.SelectedDesignerItems);
            Assert.True(item.IsSelected);

            var other = Assert.IsAssignableFrom<ISelectionItemProvider>(UIElementAutomationPeer.CreatePeerForElement(b).GetPattern(PatternInterface.SelectionItem));
            other.AddToSelection();
            Assert.Equal(2, selection.GetSelection().Length);
            other.RemoveFromSelection();
            Assert.Equal([a], canvas.SelectedDesignerItems);

            var transform = Assert.IsAssignableFrom<ITransformProvider>(peer.GetPattern(PatternInterface.Transform));
            Assert.True(transform.CanMove);

            var target = canvas.PointToScreen(new Point(100, 120));
            transform.Move(target.X, target.Y);
            Assert.Equal(100, a.Left, 3);
            Assert.Equal(120, a.Top, 3);

            var scale = (canvas.PointToScreen(new Point(1, 0)) - canvas.PointToScreen(new Point(0, 0))).Length;
            transform.Resize(80 * scale, 60 * scale);
            Assert.Equal(80, a.Width, 3);
            Assert.Equal(60, a.Height, 3);
            Assert.Equal(100, a.Left, 3);

            transform.Rotate(30);
            transform.Rotate(-60);
            Assert.Equal(330, a.Angle, 6);

            Assert.Equal(["moved", "resized", "rotated", "rotated"], reported);

            a.AllowMove = false;
            Assert.False(transform.CanMove);
            Assert.True(transform.CanResize);
            a.AllowMove = true;

            a.IsLocked = true;
            Assert.False(transform.CanMove);
            Assert.False(transform.CanResize);
            Assert.False(transform.CanRotate);
            Assert.Throws<InvalidOperationException>(() => transform.Rotate(10));
            Assert.Throws<InvalidOperationException>(() => item.Select());
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// Three 50 x 40 items: a at (10, 10), b at (100, 10) and c at (200, 100), on a 500 x 250 canvas.
    /// </summary>
    private static (DesignerCanvas Canvas, DesignerItem A, DesignerItem B, DesignerItem C) NewCanvas()
    {
        var canvas = new DesignerCanvas
        {
            Width = 500,
            Height = 250,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
        };

        var a = Item(10, 10);
        var b = Item(100, 10);
        var c = Item(200, 100);
        canvas.Children.Add(a);
        canvas.Children.Add(b);
        canvas.Children.Add(c);
        return (canvas, a, b, c);
    }

    private static DesignerItem Item(
        double left,
        double top)
        => new()
        {
            Left = left,
            Top = top,
            Width = 50,
            Height = 40,
        };

    private static Window Host(FrameworkElement content)
        => ThemedHost.Show(
            content,
            "Designer/DesignerCanvas.xaml",
            (typeof(DesignerCanvas), "AtcApps.Styles.DesignerCanvas"),
            (typeof(DesignerItem), "AtcApps.Styles.DesignerItem"));

    private static void Click(
        DesignerCanvas canvas,
        double x,
        double y,
        ModifierKeys modifiers = ModifierKeys.None)
    {
        _ = canvas.Press(new Point(x, y), modifiers);
        canvas.Release();
    }

    private static (DesignerItem? Item, string Handle) Handle(
        DesignerCanvas canvas,
        double x,
        double y)
        => canvas.HandleAt(new Point(x, y)) is { } found
            ? (found.Item, found.Handle.ToString())
            : (null, string.Empty);

    /// <summary>
    /// Where a handle of a selected item is now, on the canvas.
    /// </summary>
    private static Point HandleOnCanvas(
        DesignerCanvas canvas,
        DesignerItem item,
        DesignerHandle handle)
    {
        var local = handle == DesignerHandle.Rotate
            ? new Point(item.ActualWidth / 2, -24)
            : DesignerGeometry.HandlePoint(handle, item.RenderSize);
        return item.TranslatePoint(local, canvas);
    }
}