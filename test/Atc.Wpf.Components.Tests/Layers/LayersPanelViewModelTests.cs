namespace Atc.Wpf.Components.Tests.Layers;

/// <summary>
/// <see cref="LayersPanelViewModel"/> lists the owner's layers top first, changes them on the rows and tells the owner,
/// moves them with the elevations kept in place, keeps its rows when the layers are handed back, and edits names and
/// elevations with the owner's dialogs or on the row.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class LayersPanelViewModelTests
{
    [Fact]
    public void Show_lists_the_layers_top_first_with_the_counts()
    {
        var panel = new LayersPanelViewModel();
        var layers = LayersTestData.Layers(3);
        layers[0] = layers[0] with { IsShown = false };

        panel.Show(layers);

        Assert.Equal(["3", "2", "1"], LayersTestData.Ids(panel), StringComparer.Ordinal);
        Assert.Equal(3, panel.TotalCount);
        Assert.Equal(2, panel.ShownCount);
        Assert.True(panel.HasLayers);
        Assert.Equal(string.Format(CultureInfo.CurrentCulture, Atc.Wpf.Components.Resources.Miscellaneous.LayersShownCount2, 2, 3), panel.ShownSummary);
        Assert.Equal(layers, panel.GetBottomFirst());
    }

    [Fact]
    public void Hiding_a_layer_changes_it_and_tells_the_owner()
    {
        var panel = LayersTestData.Panel();
        var changes = Changes(panel);
        var raised = new List<string?>();
        panel.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        panel.Layers[0].IsShown = false;

        var changed = Assert.Single(Assert.Single(changes).Layers);
        Assert.Equal("3", changed.Id);
        Assert.False(changed.IsShown);
        Assert.False(panel.GetBottomFirst()[2].IsShown);
        Assert.Equal(2, panel.ShownCount);
        Assert.Contains(nameof(LayersPanelViewModel.ShownSummary), raised, StringComparer.Ordinal);

        // Setting it to what it is tells nobody.
        panel.Layers[0].IsShown = false;
        Assert.Single(changes);
    }

    [Fact]
    public void The_lock_and_the_owners_switches_change_the_layer()
    {
        var panel = LayersTestData.Panel();
        var changes = Changes(panel);
        var row = panel.Layers[1];

        row.IsLocked = true;
        row.Switches[0].IsOn = true;
        row.Switches[1].IsOn = true;
        row.Switches[0].IsOn = false;

        Assert.Equal(4, changes.Count);
        Assert.True(row.Layer.IsLocked);
        Assert.False(row.Layer.IsSwitchOn("Numbers"));
        Assert.True(row.Layer.IsSwitchOn("Names"));
        Assert.False(row.Switches[0].IsOn);
        Assert.True(row.Switches[1].IsOn);
        Assert.Equal(["Numbers", "Names"], row.Switches.Select(x => x.Key), StringComparer.Ordinal);
    }

    [Fact]
    public void Hiding_content_hides_that_kind_only_and_the_row_hints_at_it()
    {
        var panel = LayersTestData.Panel();
        var changes = Changes(panel);
        var row = panel.Layers[0];
        Assert.False(row.HasHiddenContent);

        row.ContentSwitches[1].IsOn = false;

        Assert.True(row.ContentSwitches[0].IsOn);
        Assert.False(row.ContentSwitches[1].IsOn);
        Assert.Equal(["Signals"], Assert.Single(Assert.Single(changes).Layers).HiddenContent!, StringComparer.Ordinal);
        Assert.True(row.HasHiddenContent);

        // Content the panel no longer offers is no hint.
        panel.ContentSwitches = [LayersTestData.Tracks];
        Assert.False(panel.Layers[0].HasHiddenContent);
    }

    [Fact]
    public void Hide_all_with_a_filter_hides_only_the_listed_layers_in_one_change()
    {
        var panel = LayersTestData.Panel(12);
        var changes = Changes(panel);

        panel.Filter = "layer-1";
        Assert.Equal(["12", "11", "10", "1"], panel.LayersView.Cast<LayersPanelItem>().Select(x => x.Id), StringComparer.Ordinal);
        panel.HideAllCommand.Execute(parameter: null);

        Assert.Equal(["12", "11", "10", "1"], Assert.Single(changes).Layers.Select(x => x.Id), StringComparer.Ordinal);
        Assert.Equal(8, panel.ShownCount);
        Assert.False(panel.HideAllCommand.CanExecute(parameter: null));
        Assert.True(panel.ShowAllCommand.CanExecute(parameter: null));
    }

    [Fact]
    public void Show_all_and_hide_all_can_only_run_when_they_change_something()
    {
        var panel = LayersTestData.Panel();

        Assert.False(panel.ShowAllCommand.CanExecute(parameter: null));
        Assert.True(panel.HideAllCommand.CanExecute(parameter: null));

        panel.HideAllCommand.Execute(parameter: null);
        Assert.True(panel.ShowAllCommand.CanExecute(parameter: null));
        Assert.False(panel.HideAllCommand.CanExecute(parameter: null));

        panel.Layers[1].IsShown = true;
        Assert.True(panel.ShowAllCommand.CanExecute(parameter: null));
        Assert.True(panel.HideAllCommand.CanExecute(parameter: null));
    }

    [Fact]
    public void Moving_the_top_layer_down_keeps_the_elevations_and_tells_the_owner()
    {
        var panel = LayersTestData.Panel();
        var reorders = new List<LayersPanelEventArgs>();
        panel.LayersReordered += (_, e) => reorders.Add(e);
        var top = panel.Layers[0];
        panel.SelectedLayer = top;

        panel.MoveDownCommand.Execute(parameter: null);

        Assert.Equal(["2", "3", "1"], LayersTestData.Ids(panel), StringComparer.Ordinal);
        Assert.Same(top, panel.Layers[1]);
        Assert.Same(top, panel.SelectedLayer);
        Assert.Equal([40d, 20d, 0d], panel.Layers.Select(x => x.Elevation));
        var reordered = Assert.Single(reorders).Layers;
        Assert.Equal(["1", "3", "2"], reordered.Select(x => x.Id), StringComparer.Ordinal);
        Assert.Equal([0d, 20d, 40d], reordered.Select(x => x.Elevation));
    }

    [Fact]
    public void Move_by_place_in_the_list_is_what_dragging_does_and_is_off_while_a_filter_is_on()
    {
        var panel = LayersTestData.Panel(4);
        var reorders = new List<LayersPanelEventArgs>();
        panel.LayersReordered += (_, e) => reorders.Add(e);

        panel.Move(3, 0);
        Assert.Equal(["1", "4", "3", "2"], LayersTestData.Ids(panel), StringComparer.Ordinal);

        panel.Filter = "Layer";
        Assert.False(panel.CanReorder);
        panel.Move(0, 3);
        Assert.Equal(["1", "4", "3", "2"], LayersTestData.Ids(panel), StringComparer.Ordinal);
        Assert.Single(reorders);

        Assert.Throws<ArgumentOutOfRangeException>(() => panel.Move(0, 4));
    }

    [Fact]
    public void Move_up_and_down_can_only_run_when_the_move_can_work()
    {
        var panel = LayersTestData.Panel();

        Assert.False(panel.MoveUpCommand.CanExecute(parameter: null));
        Assert.False(panel.MoveDownCommand.CanExecute(parameter: null));

        panel.SelectedLayer = panel.Layers[0];
        Assert.False(panel.MoveUpCommand.CanExecute(parameter: null));
        Assert.True(panel.MoveDownCommand.CanExecute(parameter: null));

        panel.SelectedLayer = panel.Layers[2];
        Assert.True(panel.MoveUpCommand.CanExecute(parameter: null));
        Assert.False(panel.MoveDownCommand.CanExecute(parameter: null));

        panel.Filter = "Layer";
        Assert.False(panel.MoveUpCommand.CanExecute(parameter: null));

        panel.Filter = string.Empty;
        panel.Features = LayersPanelFeatures.All & ~LayersPanelFeatures.Reorder;
        Assert.False(panel.MoveUpCommand.CanExecute(parameter: null));
    }

    [Fact]
    public void Rename_asks_the_owners_dialog_and_a_cancel_changes_nothing()
    {
        var panel = LayersTestData.Panel();
        var changes = Changes(panel);
        string? answer = null;
        var asked = new List<string>();
        panel.AskName = x =>
        {
            asked.Add(x);
            return answer;
        };
        var row = panel.Layers[0];

        row.RenameCommand.Execute(parameter: null);
        answer = "  ";
        row.RenameCommand.Execute(parameter: null);
        answer = "  Ground  ";
        row.RenameCommand.Execute(parameter: null);

        Assert.Equal(["Layer-3", "Layer-3", "Layer-3"], asked, StringComparer.Ordinal);
        Assert.Equal("Ground", Assert.Single(Assert.Single(changes).Layers).Name);
        Assert.Equal("Ground", row.Name);
        Assert.False(row.IsRenaming);
    }

    [Fact]
    public void Rename_without_a_dialog_edits_the_name_on_the_row()
    {
        var panel = LayersTestData.Panel();
        var changes = Changes(panel);
        var row = panel.Layers[0];

        row.RenameCommand.Execute(parameter: null);
        Assert.True(row.IsRenaming);
        Assert.Equal("Layer-3", row.EditedName);

        row.EditedName = " Roof ";
        Assert.True(row.CommitRename());
        Assert.False(row.IsRenaming);
        Assert.Equal("Roof", row.Name);
        Assert.Single(changes);

        // An empty name or Escape keeps the name.
        row.BeginRename();
        row.EditedName = "   ";
        Assert.False(row.CommitRename());
        row.BeginRename();
        row.EditedName = "Attic";
        row.CancelRename();
        Assert.False(row.IsRenaming);
        Assert.Equal("Roof", row.Name);
        Assert.Single(changes);
        Assert.False(row.CommitRename());
    }

    [Fact]
    public void Rename_and_the_elevation_can_only_run_with_their_features()
    {
        var panel = LayersTestData.Panel();
        panel.Features = LayersPanelFeatures.Elevation;
        var row = panel.Layers[0];

        Assert.False(row.RenameCommand.CanExecute(parameter: null));
        Assert.False(row.EditElevationCommand.CanExecute(parameter: null));
        Assert.True(panel.HasElevation);

        panel.Features = LayersPanelFeatures.Rename | LayersPanelFeatures.EditElevation;
        Assert.True(row.RenameCommand.CanExecute(parameter: null));
        Assert.True(row.EditElevationCommand.CanExecute(parameter: null));
        Assert.True(panel.HasElevation);
    }

    [Fact]
    public void The_elevation_is_asked_with_the_owners_dialog()
    {
        var panel = LayersTestData.Panel();
        var changes = Changes(panel);
        double? answer = null;
        var asked = new List<double>();
        panel.AskElevation = x =>
        {
            asked.Add(x);
            return answer;
        };
        var row = panel.Layers[0];

        row.EditElevationCommand.Execute(parameter: null);
        answer = double.NaN;
        row.EditElevationCommand.Execute(parameter: null);
        Assert.Empty(changes);

        answer = 55;
        row.EditElevationCommand.Execute(parameter: null);
        Assert.Equal([40d, 40d, 40d], asked);
        Assert.Equal(55, Assert.Single(Assert.Single(changes).Layers).Elevation);
        Assert.False(row.IsEditingElevation);
    }

    [Fact]
    public void The_elevation_is_typed_on_the_row_as_a_number_with_or_without_a_unit()
    {
        var culture = CultureInfo.CurrentCulture;

        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("en-US");
            var panel = LayersTestData.Panel();
            panel.FormatElevation = x => x.ToString("0.#", CultureInfo.CurrentCulture) + " mm";
            var changes = Changes(panel);
            var row = panel.Layers[0];

            row.EditElevationCommand.Execute(parameter: null);
            Assert.True(row.IsEditingElevation);
            Assert.Equal("40 mm", row.EditedElevation);

            row.EditedElevation = "high";
            Assert.False(row.CommitElevation());
            Assert.True(row.HasElevationError);
            Assert.True(row.IsEditingElevation);

            row.EditedElevation = "1,212.5 mm";
            Assert.False(row.HasElevationError);
            Assert.True(row.CommitElevation());
            Assert.Equal(1212.5, row.Elevation);
            Assert.Equal("1212.5 mm", row.ElevationText);
            Assert.Single(changes);

            CultureInfo.CurrentCulture = new CultureInfo("da-DK");
            row.BeginEditElevation();
            row.EditedElevation = "12,5";
            Assert.True(row.CommitElevation());
            Assert.Equal(12.5, row.Elevation);

            // The owner reads its own units.
            panel.ParseElevation = x => x == "one metre" ? 1000 : null;
            row.BeginEditElevation();
            row.EditedElevation = "one metre";
            Assert.True(row.CommitElevation());
            Assert.Equal(1000, row.Elevation);

            row.BeginEditElevation();
            row.EditedElevation = "wrong";
            Assert.False(row.CommitElevation());
            row.CancelElevation();
            Assert.False(row.IsEditingElevation);
            Assert.False(row.HasElevationError);
            Assert.Equal(1000, row.Elevation);
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }
    }

    [Fact]
    public void Showing_the_same_layers_again_keeps_the_rows_and_raises_nothing()
    {
        var panel = LayersTestData.Panel();
        var rows = panel.Layers.ToList();
        panel.SelectedLayer = rows[1];
        rows[0].IsExpanded = true;
        var raised = new List<string?>();
        rows[1].PropertyChanged += (_, e) => raised.Add(e.PropertyName);
        var layers = panel.GetBottomFirst()
            .Select(x => x with { SwitchesOn = LayersTestData.Keys(), HiddenContent = LayersTestData.Keys() })
            .ToList();

        panel.Show(layers);

        Assert.Equal(rows, panel.Layers);
        Assert.Same(rows[1], panel.SelectedLayer);
        Assert.True(rows[0].IsExpanded);
        Assert.Empty(raised);
    }

    [Fact]
    public void Showing_layers_in_a_new_order_moves_the_rows_and_drops_the_ones_that_went()
    {
        var panel = LayersTestData.Panel(4);
        var rows = panel.Layers.ToDictionary(x => x.Id, StringComparer.Ordinal);
        panel.SelectedLayer = rows["2"];
        rows["4"].IsExpanded = true;
        var layers = panel.GetBottomFirst();

        panel.Show([layers[3], layers[0], new LayersPanelLayer("5", "Five"), layers[2] with { Name = "Three" }]);

        Assert.Equal(["3", "5", "1", "4"], LayersTestData.Ids(panel), StringComparer.Ordinal);
        Assert.Same(rows["3"], panel.Layers[0]);
        Assert.Equal("Three", panel.Layers[0].Name);
        Assert.Same(rows["4"], panel.Layers[3]);
        Assert.True(rows["4"].IsExpanded);
        Assert.Null(panel.SelectedLayer);

        Assert.Throws<ArgumentException>(() => panel.Show([layers[0], layers[0]]));
    }

    [Fact]
    public void The_features_tell_the_view_what_to_show()
    {
        var panel = new LayersPanelViewModel { Features = LayersPanelFeatures.All };

        Assert.True(panel.HasRename);
        Assert.True(panel.HasLock);
        Assert.True(panel.HasElevation);
        Assert.True(panel.HasEditElevation);
        Assert.True(panel.HasReorder);
        Assert.True(panel.CanReorder);
        Assert.False(panel.HasSwitches, "there are no switches");
        Assert.False(panel.HasContent, "there are no content switches");

        panel.Switches = [LayersTestData.Numbers];
        panel.ContentSwitches = [LayersTestData.Tracks];
        Assert.True(panel.HasSwitches);
        Assert.True(panel.HasContent);

        var raised = new List<string?>();
        panel.PropertyChanged += (_, e) => raised.Add(e.PropertyName);
        panel.Features = LayersPanelFeatures.None;
        Assert.False(panel.HasRename || panel.HasLock || panel.HasElevation || panel.HasEditElevation || panel.HasReorder || panel.HasSwitches || panel.HasContent);
        Assert.Contains(nameof(LayersPanelViewModel.HasLock), raised, StringComparer.Ordinal);
        Assert.Contains(nameof(LayersPanelViewModel.HasContent), raised, StringComparer.Ordinal);

        Assert.Throws<ArgumentException>(() => panel.Switches = [LayersTestData.Numbers, new LayerSwitch("Numbers", IconTogglePresets.Pin)]);
    }

    [Fact]
    public void The_owners_tag_reaches_the_row_and_a_change_keeps_it()
    {
        var panel = new LayersPanelViewModel();
        var tag = new object();
        panel.Show([new LayersPanelLayer("1", "One", Tag: tag)]);
        var changes = Changes(panel);

        panel.Layers[0].IsShown = false;

        Assert.Same(tag, panel.Layers[0].Tag);
        Assert.Same(tag, Assert.Single(Assert.Single(changes).Layers).Tag);
    }

    [Fact]
    public void The_automation_ids_start_with_the_owners_prefix()
    {
        var panel = LayersTestData.Panel(1);
        var row = panel.Layers[0];

        Assert.Equal("Layer_1", row.AutomationId);

        panel.AutomationIdPrefix = "Plan_";

        Assert.Equal("Plan_1", row.AutomationId);
        Assert.Equal("Plan_1_Shown", row.ShownAutomationId);
        Assert.Equal("Plan_1_Locked", row.LockedAutomationId);
        Assert.Equal("Plan_1_Rename", row.RenameAutomationId);
        Assert.Equal("Plan_1_Name", row.NameAutomationId);
        Assert.Equal("Plan_1_Elevation", row.ElevationAutomationId);
        Assert.Equal("Plan_1_Content", row.ContentAutomationId);
        Assert.Equal("Plan_1_Grip", row.GripAutomationId);
        Assert.Equal("Plan_1_Numbers", row.Switches[0].AutomationId);
        Assert.Equal("Plan_1_Content_Signals", row.ContentSwitches[1].AutomationId);
    }

    [Fact]
    public void The_status_says_whether_a_layer_is_hidden_or_locked()
    {
        var panel = LayersTestData.Panel(1);
        var row = panel.Layers[0];
        var hidden = Atc.Wpf.Components.Resources.Miscellaneous.LayerHidden;
        var locked = Atc.Wpf.Components.Resources.Miscellaneous.LayerLocked;

        Assert.Equal(string.Empty, row.Status);
        row.IsShown = false;
        Assert.Equal(hidden, row.Status);
        row.IsLocked = true;
        Assert.Equal(hidden + ", " + locked, row.Status);
        row.IsShown = true;
        Assert.Equal(locked, row.Status);
    }

    [Fact]
    public void The_summary_follows_a_language_switch()
    {
        var uiCulture = Atc.Wpf.Translation.CultureManager.UiCulture;

        try
        {
            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("en-US");
            var panel = LayersTestData.Panel();
            var raised = new List<string?>();
            panel.PropertyChanged += (_, e) => raised.Add(e.PropertyName);
            Assert.Equal("3 of 3 shown", panel.ShownSummary);

            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK");

            Assert.Contains(nameof(LayersPanelViewModel.ShownSummary), raised, StringComparer.Ordinal);
            Assert.Equal("3 af 3 vist", panel.ShownSummary);
        }
        finally
        {
            Atc.Wpf.Translation.CultureManager.UiCulture = uiCulture;
        }
    }

    private static List<LayersPanelEventArgs> Changes(
        LayersPanelViewModel panel)
    {
        var changes = new List<LayersPanelEventArgs>();
        panel.LayersChanged += (_, e) => changes.Add(e);
        return changes;
    }
}