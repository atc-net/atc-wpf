namespace Atc.Wpf.Components.Tests.Layers;

/// <summary>
/// <see cref="LayersPanelViewModel.LockedParts"/>: what a row's lock freezes on the row, chosen by the owner. By default
/// nothing; a frozen part's commands can't run on a locked row, and a move that would give a locked layer another place
/// or elevation is refused.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class LayersPanelLockedPartsTests
{
    [Fact]
    public async Task By_default_a_lock_freezes_nothing_on_the_row()
    {
        var panel = Locked(LayerParts.None);
        var row = panel.Layers[1];
        panel.AskColor = _ => Task.FromResult<Color?>(Colors.Red);
        panel.AskName = _ => "Renamed";
        panel.AskElevation = _ => 5;
        var changes = Changes(panel);

        Assert.Equal(LayerParts.None, new LayersPanelViewModel().LockedParts);
        Assert.True(row.CanRename);
        Assert.True(row.CanChangeColor);
        Assert.True(row.CanChangeElevation);
        Assert.True(row.CanMove);

        await row.ChooseColorCommand.ExecuteAsync(parameter: null);
        row.RenameCommand.Execute(parameter: null);
        row.EditElevationCommand.Execute(parameter: null);
        panel.SelectedLayer = row;
        panel.MoveUpCommand.Execute(parameter: null);

        Assert.Equal(3, changes.Count);
        Assert.Equal(["2", "3", "1"], LayersTestData.Ids(panel), StringComparer.Ordinal);
        Assert.Equal(new LayersPanelLayer("2", "Renamed", IsLocked: true, Elevation: 40, Color: Colors.Red), row.Layer);
    }

    [Fact]
    public async Task A_lock_with_Color_keeps_the_color_and_the_square_says_nothing_about_changing_it()
    {
        var panel = Locked(LayerParts.Color, color: Colors.Blue);
        var row = panel.Layers[1];
        var asked = 0;
        panel.AskColor = _ =>
        {
            asked++;
            return Task.FromResult<Color?>(Colors.Red);
        };
        var changes = Changes(panel);

        Assert.False(row.CanChangeColor);
        Assert.False(row.ChooseColorCommand.CanExecute(parameter: null));
        Assert.False(row.RemoveColorCommand.CanExecute(parameter: null));

        await row.ChooseColorCommand.ExecuteAsync(parameter: null);
        row.RemoveColorCommand.Execute(parameter: null);

        Assert.Equal(0, asked);
        Assert.Empty(changes);
        Assert.Equal(Colors.Blue, row.Color);
        Assert.DoesNotContain(Atc.Wpf.Components.Resources.Miscellaneous.ClickToChooseLayerColor, row.ColorText, StringComparison.Ordinal);
        Assert.DoesNotContain(Atc.Wpf.Components.Resources.Miscellaneous.DeleteForNoLayerColor, row.ColorText, StringComparison.Ordinal);

        // The other rows, and the other parts of this one, can still be changed.
        Assert.True(panel.Layers[0].ChooseColorCommand.CanExecute(parameter: null));
        Assert.Contains(Atc.Wpf.Components.Resources.Miscellaneous.ClickToChooseLayerColor, panel.Layers[0].ColorText, StringComparison.Ordinal);
        Assert.True(row.RenameCommand.CanExecute(parameter: null));
        Assert.True(row.EditElevationCommand.CanExecute(parameter: null));
        Assert.True(row.CanMove);
    }

    /// <summary>
    /// The picker may be open when the owner locks the layer: its answer is dropped.
    /// </summary>
    [Fact]
    public async Task A_color_picked_while_the_layer_was_locked_is_dropped()
    {
        var panel = LayersTestData.Panel();
        panel.LockedParts = LayerParts.Color;
        var row = panel.Layers[1];
        var pending = new TaskCompletionSource<Color?>();
        panel.AskColor = _ => pending.Task;
        var changes = Changes(panel);

        var choosing = row.ChooseColorCommand.ExecuteAsync(parameter: null);
        row.IsLocked = true;
        pending.SetResult(Colors.Red);
        await choosing;

        Assert.Null(row.Color);
        Assert.True(Assert.Single(Assert.Single(changes).Layers).IsLocked);
    }

    [Fact]
    public void A_lock_with_Name_keeps_the_name()
    {
        var panel = Locked(LayerParts.Name);
        var row = panel.Layers[1];
        var asked = 0;
        panel.AskName = _ =>
        {
            asked++;
            return "Renamed";
        };
        var changes = Changes(panel);

        Assert.False(row.CanRename);
        Assert.False(row.RenameCommand.CanExecute(parameter: null));
        row.RenameCommand.Execute(parameter: null);

        // Without the owner's dialog, the name is not edited on the row either.
        panel.AskName = null;
        row.RenameCommand.Execute(parameter: null);

        Assert.Equal(0, asked);
        Assert.False(row.IsRenaming);
        Assert.Empty(changes);
        Assert.True(panel.Layers[0].RenameCommand.CanExecute(parameter: null));
        Assert.True(row.ChooseColorCommand.CanExecute(parameter: null));
    }

    [Fact]
    public void A_lock_with_Elevation_keeps_the_elevation()
    {
        var panel = Locked(LayerParts.Elevation);
        var row = panel.Layers[1];
        var asked = 0;
        panel.AskElevation = _ =>
        {
            asked++;
            return 5;
        };
        var changes = Changes(panel);

        Assert.False(row.CanChangeElevation);
        Assert.False(row.EditElevationCommand.CanExecute(parameter: null));
        row.EditElevationCommand.Execute(parameter: null);

        panel.AskElevation = null;
        row.EditElevationCommand.Execute(parameter: null);

        Assert.Equal(0, asked);
        Assert.False(row.IsEditingElevation);
        Assert.Empty(changes);
        Assert.True(panel.Layers[0].EditElevationCommand.CanExecute(parameter: null));
        Assert.True(row.RenameCommand.CanExecute(parameter: null));
    }

    /// <summary>
    /// Moving a layer past another changes that one's place too: nothing moves past a layer locked with Order.
    /// </summary>
    [Fact]
    public void A_lock_with_Order_keeps_the_layer_in_its_place_and_nothing_moves_past_it()
    {
        var panel = Locked(LayerParts.Order, count: 4);
        var reordered = new List<LayersPanelEventArgs>();
        panel.LayersReordered += (_, e) => reordered.Add(e);
        var locked = panel.Layers[2];
        var below = panel.Layers[3];
        var top = panel.Layers[0];

        Assert.Equal("2", locked.Id);
        Assert.False(locked.CanMove);
        panel.SelectedLayer = locked;
        Assert.False(panel.MoveUpCommand.CanExecute(parameter: null));
        Assert.False(panel.MoveDownCommand.CanExecute(parameter: null));

        // The bottom layer can only move up past the locked one.
        Assert.False(below.CanMove);
        panel.SelectedLayer = below;
        Assert.False(panel.MoveUpCommand.CanExecute(parameter: null));

        panel.Move(2, 0);
        panel.Move(3, 1);
        Assert.Empty(reordered);
        Assert.Equal(["4", "3", "2", "1"], LayersTestData.Ids(panel), StringComparer.Ordinal);

        // Above it, the layers move as usual, and it keeps its place and elevation.
        Assert.True(top.CanMove);
        panel.Move(0, 1);
        Assert.Single(reordered);
        Assert.Equal(["3", "4", "2", "1"], LayersTestData.Ids(panel), StringComparer.Ordinal);
        Assert.Equal(20, locked.Elevation);
    }

    /// <summary>
    /// A move hands the elevations out again by place: one that would give a layer locked with Elevation another is
    /// refused, and one that leaves it as it is goes.
    /// </summary>
    [Fact]
    public void A_lock_with_Elevation_refuses_a_move_that_would_give_the_layer_another_elevation()
    {
        var panel = Locked(LayerParts.Elevation, count: 4);
        var locked = panel.Layers[2];

        Assert.False(locked.CanMove);
        panel.Move(2, 1);
        panel.Move(3, 1);
        Assert.Equal(["4", "3", "2", "1"], LayersTestData.Ids(panel), StringComparer.Ordinal);

        panel.Move(0, 1);
        Assert.Equal(["3", "4", "2", "1"], LayersTestData.Ids(panel), StringComparer.Ordinal);

        panel.Show(panel.GetBottomFirst().Select(x => x with { Elevation = 0 }).ToList());
        Assert.True(locked.CanMove);
        panel.Move(3, 1);
        Assert.Equal(["3", "1", "4", "2"], LayersTestData.Ids(panel), StringComparer.Ordinal);
        Assert.Equal(0, locked.Elevation);
    }

    [Fact]
    public void Locking_a_row_turns_its_frozen_parts_off_at_once_and_ends_their_edits()
    {
        var panel = LayersTestData.Panel();
        panel.LockedParts = LayerParts.Name | LayerParts.Color | LayerParts.Elevation | LayerParts.Order;
        ShowColor(panel, Colors.Blue);
        var row = panel.Layers[1];
        panel.SelectedLayer = row;
        var properties = new List<string?>();
        row.PropertyChanged += (_, e) => properties.Add(e.PropertyName);
        row.BeginRename();

        row.IsLocked = true;

        Assert.False(row.IsRenaming);
        Assert.Contains(nameof(LayersPanelItem.CanRename), properties, StringComparer.Ordinal);
        Assert.Contains(nameof(LayersPanelItem.CanChangeColor), properties, StringComparer.Ordinal);
        Assert.Contains(nameof(LayersPanelItem.CanChangeElevation), properties, StringComparer.Ordinal);
        Assert.Contains(nameof(LayersPanelItem.CanMove), properties, StringComparer.Ordinal);
        Assert.False(row.RenameCommand.CanExecute(parameter: null));
        Assert.False(row.ChooseColorCommand.CanExecute(parameter: null));
        Assert.False(row.RemoveColorCommand.CanExecute(parameter: null));
        Assert.False(row.EditElevationCommand.CanExecute(parameter: null));
        Assert.False(panel.MoveUpCommand.CanExecute(parameter: null));

        // The owner unlocks it, handing the layers back: the parts can be changed again.
        row.BeginEditElevation();
        Assert.False(row.IsEditingElevation);
        panel.Show(panel.GetBottomFirst().Select(x => x with { IsLocked = false }).ToList());
        Assert.True(row.RenameCommand.CanExecute(parameter: null));
        Assert.True(row.ChooseColorCommand.CanExecute(parameter: null));
        Assert.True(row.EditElevationCommand.CanExecute(parameter: null));
        Assert.True(row.CanMove);
        Assert.True(panel.MoveUpCommand.CanExecute(parameter: null));
    }

    [Fact]
    public void Setting_LockedParts_raises_it_and_ends_an_edit_it_freezes()
    {
        var panel = Locked(LayerParts.None);
        var row = panel.Layers[1];
        row.BeginEditElevation();
        var raised = new List<string?>();
        panel.PropertyChanged += (_, e) => raised.Add(e.PropertyName);
        var rowRaised = new List<string?>();
        row.PropertyChanged += (_, e) => rowRaised.Add(e.PropertyName);

        panel.LockedParts = LayerParts.Elevation;

        Assert.Contains(nameof(LayersPanelViewModel.LockedParts), raised, StringComparer.Ordinal);
        Assert.Contains(nameof(LayersPanelItem.CanChangeElevation), rowRaised, StringComparer.Ordinal);
        Assert.False(row.IsEditingElevation);
        Assert.False(row.CanChangeElevation);

        raised.Clear();
        panel.LockedParts = LayerParts.Elevation;
        Assert.Empty(raised);
    }

    /// <summary>
    /// The middle one of the layers (id 2, at elevation 20) locked, every part shown, with the given parts frozen.
    /// </summary>
    private static LayersPanelViewModel Locked(
        LayerParts parts,
        int count = 3,
        Color? color = null)
    {
        var panel = LayersTestData.Panel(count);
        panel.LockedParts = parts;
        panel.Show(LayersTestData.Layers(count)
            .Select(x => x with { IsLocked = x.Id == "2", Color = color })
            .ToList());
        return panel;
    }

    /// <summary>
    /// Hands the panel its layers again with every layer in one color.
    /// </summary>
    private static void ShowColor(
        LayersPanelViewModel panel,
        Color color)
        => panel.Show(panel.GetBottomFirst().Select(x => x with { Color = color }).ToList());

    private static List<LayersPanelEventArgs> Changes(
        LayersPanelViewModel panel)
    {
        var changes = new List<LayersPanelEventArgs>();
        panel.LayersChanged += (_, e) => changes.Add(e);
        return changes;
    }
}