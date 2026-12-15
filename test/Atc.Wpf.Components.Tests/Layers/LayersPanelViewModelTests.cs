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
        panel.ShowReorder = false;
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
    public void Rename_and_the_elevation_can_only_run_when_they_can_be_changed()
    {
        var panel = LayersTestData.Panel();
        panel.ReadOnlyName = true;
        panel.ReadOnlyElevation = true;
        var row = panel.Layers[0];

        Assert.False(row.RenameCommand.CanExecute(parameter: null));
        Assert.False(row.EditElevationCommand.CanExecute(parameter: null));
        Assert.True(panel.HasElevation);

        panel.ReadOnlyName = false;
        panel.ReadOnlyElevation = false;
        Assert.True(row.RenameCommand.CanExecute(parameter: null));
        Assert.True(row.EditElevationCommand.CanExecute(parameter: null));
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
    public void The_defaults_show_the_eye_the_name_the_toolbar_and_given_switches_and_let_them_change()
    {
        var panel = new LayersPanelViewModel();

        Assert.True(panel.HasVisibility);
        Assert.True(panel.CanChangeVisibility);
        Assert.True(panel.HasVisibilityButtons);
        Assert.True(panel.CanRename);
        Assert.True(panel.HasFilter);
        Assert.True(panel.HasSummary);
        Assert.False(panel.HasLock);
        Assert.False(panel.HasElevation);
        Assert.False(panel.HasReorder);
        Assert.False(panel.HasSwitches, "there are no switches");
        Assert.False(panel.HasContent, "there are no content switches");

        panel.Switches = [LayersTestData.Numbers];
        panel.ContentSwitches = [LayersTestData.Tracks];
        Assert.True(panel.HasSwitches);
        Assert.True(panel.CanChangeSwitches);
        Assert.True(panel.HasContent);
        Assert.True(panel.CanChangeContent);

        Assert.Throws<ArgumentException>(() => panel.Switches = [LayersTestData.Numbers, new LayerSwitch("Numbers", IconTogglePresets.Pin)]);
    }

    [Theory]
    [InlineData(nameof(LayersPanelViewModel.ReadOnlyVisibility))]
    [InlineData(nameof(LayersPanelViewModel.ReadOnlyLock))]
    [InlineData(nameof(LayersPanelViewModel.ReadOnlyElevation))]
    [InlineData(nameof(LayersPanelViewModel.ReadOnlySwitches))]
    [InlineData(nameof(LayersPanelViewModel.ReadOnlyContent))]
    public void A_read_only_part_stays_shown_and_refuses_changes(
        string property)
    {
        var panel = LayersTestData.Panel();
        typeof(LayersPanelViewModel).GetProperty(property)!.SetValue(panel, value: true);
        var row = panel.Layers[0];
        var before = row.Layer;
        var changes = Changes(panel);
        var raised = new List<string?>();
        row.PropertyChanged += (_, e) => raised.Add(e.PropertyName);
        row.Switches[0].PropertyChanged += (_, e) => raised.Add("Switch." + e.PropertyName);
        row.ContentSwitches[0].PropertyChanged += (_, e) => raised.Add("Content." + e.PropertyName);

        switch (property)
        {
            case nameof(LayersPanelViewModel.ReadOnlyVisibility):
                Assert.True(panel.HasVisibility);
                Assert.False(panel.CanChangeVisibility);
                row.IsShown = false;
                Assert.Contains(nameof(LayersPanelItem.IsShown), raised, StringComparer.Ordinal);
                break;
            case nameof(LayersPanelViewModel.ReadOnlyLock):
                Assert.True(panel.HasLock);
                Assert.False(panel.CanChangeLock);
                row.IsLocked = true;
                Assert.Contains(nameof(LayersPanelItem.IsLocked), raised, StringComparer.Ordinal);
                break;
            case nameof(LayersPanelViewModel.ReadOnlyElevation):
                Assert.True(panel.HasElevation);
                Assert.False(panel.CanChangeElevation);
                Assert.False(row.EditElevationCommand.CanExecute(parameter: null));
                break;
            case nameof(LayersPanelViewModel.ReadOnlySwitches):
                Assert.True(panel.HasSwitches);
                Assert.False(panel.CanChangeSwitches);
                row.Switches[0].IsOn = !row.Switches[0].IsOn;
                Assert.Contains("Switch." + nameof(LayersPanelSwitchItem.IsOn), raised, StringComparer.Ordinal);
                break;
            default:
                Assert.True(panel.HasContent);
                Assert.False(panel.CanChangeContent);
                row.ContentSwitches[0].IsOn = !row.ContentSwitches[0].IsOn;
                Assert.Contains("Content." + nameof(LayersPanelSwitchItem.IsOn), raised, StringComparer.Ordinal);
                break;
        }

        Assert.Empty(changes);
        Assert.Equal(before, row.Layer);
    }

    [Fact]
    public void IsReadOnly_fixes_name_lock_elevation_and_order_but_not_the_eye_or_the_switches()
    {
        var panel = LayersTestData.Panel();
        panel.Layers[1].IsShown = false;
        panel.SelectedLayer = panel.Layers[1];
        var row = panel.Layers[0];

        panel.IsReadOnly = true;

        Assert.False(panel.CanRename);
        Assert.False(panel.CanChangeLock);
        Assert.False(panel.CanChangeElevation);
        Assert.False(panel.HasReorder);
        Assert.False(panel.CanReorder);
        Assert.True(panel.HasLock);
        Assert.True(panel.HasElevation);
        Assert.True(panel.CanChangeVisibility);
        Assert.True(panel.HasVisibilityButtons);
        Assert.True(panel.CanChangeSwitches);
        Assert.True(panel.CanChangeContent);
        Assert.False(row.RenameCommand.CanExecute(parameter: null));
        Assert.False(row.EditElevationCommand.CanExecute(parameter: null));
        Assert.False(panel.MoveUpCommand.CanExecute(parameter: null));
        Assert.False(panel.MoveDownCommand.CanExecute(parameter: null));
        Assert.True(panel.ShowAllCommand.CanExecute(parameter: null));

        var changes = Changes(panel);
        row.IsLocked = true;
        Assert.Empty(changes);
        row.IsShown = false;
        row.Switches[0].IsOn = !row.Switches[0].IsOn;
        Assert.Equal(2, changes.Count);
    }

    [Fact]
    public void Show_all_and_hide_all_are_off_when_the_eye_is_read_only_or_hidden()
    {
        var panel = LayersTestData.Panel();
        panel.Layers[0].IsShown = false;

        panel.ReadOnlyVisibility = true;
        Assert.False(panel.HasVisibilityButtons);
        Assert.False(panel.ShowAllCommand.CanExecute(parameter: null));
        Assert.False(panel.HideAllCommand.CanExecute(parameter: null));

        panel.ReadOnlyVisibility = false;
        panel.ShowVisibility = false;
        Assert.False(panel.HasVisibility);
        Assert.False(panel.CanChangeVisibility);
        Assert.False(panel.HasVisibilityButtons);
        Assert.False(panel.ShowAllCommand.CanExecute(parameter: null));

        panel.ShowVisibility = true;
        panel.ShowVisibilityButtons = false;
        Assert.False(panel.HasVisibilityButtons);
        Assert.True(panel.CanChangeVisibility);
    }

    [Fact]
    public void Show_all_and_hide_all_are_text_until_told_otherwise()
    {
        var panel = LayersTestData.Panel();
        var raised = new List<string?>();
        panel.PropertyChanged += (_, e) => raised.Add(e.PropertyName);
        Assert.Equal(LayersPanelButtonDisplay.Text, panel.VisibilityButtonsDisplay);

        panel.VisibilityButtonsDisplay = LayersPanelButtonDisplay.Icon;
        panel.VisibilityButtonsDisplay = LayersPanelButtonDisplay.Icon;

        Assert.Equal(LayersPanelButtonDisplay.Icon, panel.VisibilityButtonsDisplay);
        Assert.Equal([nameof(LayersPanelViewModel.VisibilityButtonsDisplay)], raised);
    }

    [Fact]
    public void Making_a_part_read_only_while_it_is_edited_cancels_the_edit()
    {
        var panel = LayersTestData.Panel();
        var row = panel.Layers[0];
        var changes = Changes(panel);

        row.BeginRename();
        row.EditedName = "Renamed";
        panel.ReadOnlyName = true;
        Assert.False(row.IsRenaming);
        Assert.False(row.CommitRename());
        Assert.Equal("Layer-3", row.Name);

        row.BeginEditElevation();
        row.EditedElevation = "99";
        panel.ReadOnlyElevation = true;
        Assert.False(row.IsEditingElevation);
        Assert.False(row.CommitElevation());

        panel.ReadOnlyName = false;
        panel.ReadOnlyElevation = false;
        row.BeginRename();
        panel.IsReadOnly = true;
        Assert.False(row.IsRenaming);

        panel.IsReadOnly = false;
        row.BeginEditElevation();
        panel.ShowElevation = false;
        Assert.False(row.IsEditingElevation);

        Assert.Empty(changes);
    }

    [Fact]
    public void Each_setting_raises_what_it_changes()
    {
        var panel = LayersTestData.Panel();
        var raised = new List<string?>();
        panel.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        panel.ReadOnlyLock = true;
        Assert.Contains(nameof(LayersPanelViewModel.ReadOnlyLock), raised, StringComparer.Ordinal);
        Assert.Contains(nameof(LayersPanelViewModel.CanChangeLock), raised, StringComparer.Ordinal);

        raised.Clear();
        panel.IsReadOnly = true;

        foreach (var name in new[]
                 {
                     nameof(LayersPanelViewModel.CanRename),
                     nameof(LayersPanelViewModel.CanChangeLock),
                     nameof(LayersPanelViewModel.CanChangeElevation),
                     nameof(LayersPanelViewModel.HasReorder),
                     nameof(LayersPanelViewModel.CanReorder),
                 })
        {
            Assert.Contains(name, raised, StringComparer.Ordinal);
        }

        raised.Clear();
        panel.ShowSwitches = false;
        Assert.Contains(nameof(LayersPanelViewModel.HasSwitches), raised, StringComparer.Ordinal);
        Assert.Contains(nameof(LayersPanelViewModel.CanChangeSwitches), raised, StringComparer.Ordinal);

        // Setting a value to what it is raises nothing.
        raised.Clear();
        panel.ShowSwitches = false;
        panel.IsReadOnly = true;
        Assert.Empty(raised);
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

    [Fact]
    public void The_color_text_names_the_color_with_its_hex_value()
    {
        var panel = LayersTestData.Panel();
        panel.ReadOnlyColor = true;
        var row = panel.Layers[0];
        var culture = CultureInfo.CurrentUICulture;

        ShowColor(panel, Colors.Red);
        Assert.Equal(Format(Atc.Wpf.Components.Resources.Miscellaneous.LayerColor1, $"{Colors.Red.GetColorName(culture)} (#FF0000)"), row.ColorText);

        ShowColor(panel, Color.FromRgb(0x12, 0x34, 0x57));
        Assert.Equal(Format(Atc.Wpf.Components.Resources.Miscellaneous.LayerColor1, "#123457"), row.ColorText);

        ShowColor(panel, Color.FromArgb(0x80, 0x12, 0x34, 0x57));
        Assert.Equal(Format(Atc.Wpf.Components.Resources.Miscellaneous.LayerColor1, "#80123457"), row.ColorText);

        ShowColor(panel, Colors.Transparent);
        Assert.Equal(Format(Atc.Wpf.Components.Resources.Miscellaneous.LayerColor1, $"{Colors.Transparent.GetColorName(culture)} (#00FFFFFF)"), row.ColorText);

        ShowColor(panel, color: null);
        Assert.Equal(Atc.Wpf.Components.Resources.Miscellaneous.LayerNoColor, row.ColorText);

        panel.DefaultColor = Colors.Red;
        Assert.Equal(Format(Atc.Wpf.Components.Resources.Miscellaneous.LayerNoOwnColor1, $"{Colors.Red.GetColorName(culture)} (#FF0000)"), row.ColorText);
    }

    [Fact]
    public void An_editable_color_says_how_to_change_it_and_how_to_take_it_away()
    {
        var panel = LayersTestData.Panel();
        var row = panel.Layers[0];
        var choose = Environment.NewLine + Atc.Wpf.Components.Resources.Miscellaneous.ClickToChooseLayerColor;
        var remove = Environment.NewLine + Atc.Wpf.Components.Resources.Miscellaneous.DeleteForNoLayerColor;

        ShowColor(panel, Colors.Red);
        Assert.EndsWith(choose + remove, row.ColorText, StringComparison.Ordinal);

        ShowColor(panel, color: null);
        Assert.EndsWith(choose, row.ColorText, StringComparison.Ordinal);

        ShowColor(panel, Colors.Red);
        panel.AllowNoColor = false;
        Assert.EndsWith(choose, row.ColorText, StringComparison.Ordinal);
        Assert.DoesNotContain(Atc.Wpf.Components.Resources.Miscellaneous.DeleteForNoLayerColor, row.ColorText, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Choosing_a_color_asks_the_owner_with_the_layer_and_reports_the_answer()
    {
        var panel = LayersTestData.Panel();
        var row = panel.Layers[0];
        var before = row.Layer;
        LayersPanelLayer? asked = null;
        Color? answer = Colors.Blue;
        panel.AskColor = layer =>
        {
            asked = layer;
            return Task.FromResult(answer);
        };
        var changes = Changes(panel);

        await row.ChooseColorCommand.ExecuteAsync(parameter: null);

        Assert.Equal(before, asked);
        Assert.Equal(Colors.Blue, Assert.Single(Assert.Single(changes).Layers).Color);
        Assert.Equal(Colors.Blue, row.Color);

        answer = null;
        await row.ChooseColorCommand.ExecuteAsync(parameter: null);
        Assert.Single(changes);
    }

    [Fact]
    public async Task The_owners_dialog_service_is_used_when_there_is_no_AskColor()
    {
        var panel = LayersTestData.Panel();
        var row = panel.Layers[0];
        ShowColor(panel, Colors.Green);
        var dialogs = Substitute.For<IDialogService>();
        dialogs.ShowColorPicker(Arg.Any<string>(), Arg.Any<Color?>(), Arg.Any<CancellationToken>()).Returns(Task.FromResult<Color?>(Colors.Red));
        panel.DialogService = dialogs;
        var changes = Changes(panel);

        await row.ChooseColorCommand.ExecuteAsync(parameter: null);

        await dialogs.Received(1).ShowColorPicker(Format(Atc.Wpf.Components.Resources.Miscellaneous.LayerColorOf1, row.Name), Colors.Green, Arg.Any<CancellationToken>());
        Assert.Equal(Colors.Red, Assert.Single(Assert.Single(changes).Layers).Color);
    }

    [Fact]
    public async Task A_second_click_while_the_picker_is_open_asks_nothing()
    {
        var panel = LayersTestData.Panel();
        var row = panel.Layers[0];
        var pending = new TaskCompletionSource<Color?>();
        var asked = 0;
        panel.AskColor = _ =>
        {
            asked++;
            return pending.Task;
        };
        var changes = Changes(panel);

        var first = row.ChooseColorCommand.ExecuteAsync(parameter: null);
        Assert.False(row.ChooseColorCommand.CanExecute(parameter: null));
        await row.ChooseColorCommand.ExecuteAsync(parameter: null);
        Assert.Equal(1, asked);

        pending.SetResult(Colors.Blue);
        await first;

        Assert.Single(changes);
        Assert.True(row.ChooseColorCommand.CanExecute(parameter: null));
    }

    [Fact]
    public void Read_only_or_hidden_colors_cannot_be_chosen_or_taken_away()
    {
        var panel = LayersTestData.Panel();
        var row = panel.Layers[0];
        ShowColor(panel, Colors.Red);
        Assert.True(row.ChooseColorCommand.CanExecute(parameter: null));
        Assert.True(row.RemoveColorCommand.CanExecute(parameter: null));

        foreach (var setting in new[] { nameof(LayersPanelViewModel.ReadOnlyColor), nameof(LayersPanelViewModel.IsReadOnly) })
        {
            var property = typeof(LayersPanelViewModel).GetProperty(setting)!;
            property.SetValue(panel, value: true);
            Assert.False(row.ChooseColorCommand.CanExecute(parameter: null), setting);
            Assert.False(row.RemoveColorCommand.CanExecute(parameter: null), setting);
            Assert.True(panel.HasColor, setting);
            property.SetValue(panel, value: false);
        }

        panel.ShowColor = false;
        Assert.False(panel.HasColor);
        Assert.False(row.ChooseColorCommand.CanExecute(parameter: null));
        Assert.False(row.RemoveColorCommand.CanExecute(parameter: null));
    }

    [Fact]
    public void No_color_takes_the_color_away_unless_the_owner_forbids_it()
    {
        var panel = LayersTestData.Panel();
        var row = panel.Layers[0];
        ShowColor(panel, Colors.Red);
        var changes = Changes(panel);

        row.RemoveColorCommand.Execute(parameter: null);

        Assert.Null(Assert.Single(Assert.Single(changes).Layers).Color);
        Assert.False(row.RemoveColorCommand.CanExecute(parameter: null), "there is no color to take away");

        ShowColor(panel, Colors.Red);
        panel.AllowNoColor = false;
        Assert.False(row.RemoveColorCommand.CanExecute(parameter: null));
    }

    [Fact]
    public void Showing_an_equal_color_again_raises_nothing()
    {
        var panel = LayersTestData.Panel();
        ShowColor(panel, Color.FromRgb(1, 2, 3));
        var row = panel.Layers[0];
        var raised = new List<string?>();
        row.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        ShowColor(panel, Color.FromRgb(1, 2, 3));

        Assert.Empty(raised);
    }

    [Fact]
    public void The_color_text_follows_a_language_switch()
    {
        var uiCulture = Atc.Wpf.Translation.CultureManager.UiCulture;

        try
        {
            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("en-US");
            var panel = LayersTestData.Panel();
            panel.ReadOnlyColor = true;
            ShowColor(panel, Color.FromRgb(0x12, 0x34, 0x57));
            var row = panel.Layers[0];
            var raised = new List<string?>();
            row.PropertyChanged += (_, e) => raised.Add(e.PropertyName);
            Assert.Equal("Color: #123457", row.ColorText);

            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK");

            Assert.Contains(nameof(LayersPanelItem.ColorText), raised, StringComparer.Ordinal);
            Assert.Equal("Farve: #123457", row.ColorText);
        }
        finally
        {
            Atc.Wpf.Translation.CultureManager.UiCulture = uiCulture;
        }
    }

    [Fact]
    public void The_color_name_is_in_the_apps_language_also_when_this_flow_has_another()
    {
        var uiCulture = Atc.Wpf.Translation.CultureManager.UiCulture;
        var flowCulture = CultureInfo.CurrentUICulture;

        try
        {
            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK");
            CultureInfo.CurrentUICulture = new CultureInfo("en-US");
            var panel = LayersTestData.Panel();
            panel.ReadOnlyColor = true;
            ShowColor(panel, Colors.Red);
            var danish = Colors.Red.GetColorName(new CultureInfo("da-DK"));
            Assert.NotEqual(Colors.Red.GetColorName(new CultureInfo("en-US")), danish, StringComparer.Ordinal);

            Assert.Equal($"Farve: {danish} (#FF0000)", panel.Layers[0].ColorText);
        }
        finally
        {
            Atc.Wpf.Translation.CultureManager.UiCulture = uiCulture;
            CultureInfo.CurrentUICulture = flowCulture;
        }
    }

    [Fact]
    public async Task A_color_chosen_for_a_layer_the_owner_took_away_is_not_reported()
    {
        var panel = LayersTestData.Panel();
        var row = panel.Layers[0];
        var pending = new TaskCompletionSource<Color?>();
        panel.AskColor = _ => pending.Task;
        var changes = Changes(panel);

        var choosing = row.ChooseColorCommand.ExecuteAsync(parameter: null);
        panel.Show(panel.GetBottomFirst().Where(x => x.Id != row.Id).ToList());
        pending.SetResult(Colors.Blue);
        await choosing;

        Assert.Empty(changes);
    }

    private static string Format(
        string format,
        string value)
        => string.Format(CultureInfo.CurrentCulture, format, value);

    /// <summary>
    /// Hands the panel its layers again with every layer in one color (or none).
    /// </summary>
    private static void ShowColor(
        LayersPanelViewModel panel,
        Color? color)
        => panel.Show(panel.GetBottomFirst().Select(x => x with { Color = color }).ToList());

    private static List<LayersPanelEventArgs> Changes(
        LayersPanelViewModel panel)
    {
        var changes = new List<LayersPanelEventArgs>();
        panel.LayersChanged += (_, e) => changes.Add(e);
        return changes;
    }
}