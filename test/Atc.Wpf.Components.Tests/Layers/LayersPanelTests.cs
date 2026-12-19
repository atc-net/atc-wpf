namespace Atc.Wpf.Components.Tests.Layers;

/// <summary>
/// <see cref="LayersPanel"/> shows its view model's rows named for a screen reader, with the parts its features allow,
/// moves a layer by its grip or with Alt+Up / Alt+Down and keeps the focus on it, edits a name or an elevation on the
/// row, and logs no binding errors when rows are filtered, moved or shown anew.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class LayersPanelTests
{
    [StaFact]
    public void The_rows_are_named_and_only_the_visible_ones_are_made()
    {
        var viewModel = LayersTestData.Panel(140);
        viewModel.Layers[1].IsShown = false;
        using var window = Show(viewModel, out var panel, height: 300);

        var rows = Rows(panel);
        Assert.InRange(rows.Count, 1, 40);
        Assert.Equal("Layer_140", AutomationProperties.GetAutomationId(rows[0]));
        Assert.Equal("Layer-140", AutomationProperties.GetName(rows[0]));
        Assert.Equal(string.Empty, AutomationProperties.GetItemStatus(rows[0]));
        Assert.Equal(Atc.Wpf.Components.Resources.Miscellaneous.LayerHidden, AutomationProperties.GetItemStatus(rows[1]));
        Assert.Equal("LayersPanelList", AutomationProperties.GetAutomationId(panel.LayerList));
        Assert.Equal(Atc.Wpf.Components.Resources.Miscellaneous.Layers, AutomationProperties.GetName(panel.LayerList));

        foreach (var id in new[] { "LayersPanelFilter", "LayersPanelShowAll", "LayersPanelHideAll", "LayersPanelSummary" })
        {
            Assert.True(IsShown(panel, id), id);
        }

        Assert.Equal(viewModel.ShownSummary, ById<TextBlock>(panel, "LayersPanelSummary").Single().Text);
    }

    [StaFact]
    public void The_show_settings_decide_which_parts_a_row_and_the_toolbar_show()
    {
        var viewModel = LayersTestData.Panel();
        using var window = Show(viewModel, out var panel);

        foreach (var id in new[] { "LayersPanelFilter", "LayersPanelShowAll", "LayersPanelHideAll", "LayersPanelSummary", "Layer_3_Shown", "Layer_3_Rename", "Layer_3_Locked", "Layer_3_Elevation", "Layer_3_Grip", "Layer_3_Numbers", "Layer_3_Content" })
        {
            Assert.True(IsShown(panel, id), id);
        }

        AssertHides(nameof(LayersPanelViewModel.ShowFilter), "LayersPanelFilter");
        AssertHides(nameof(LayersPanelViewModel.ShowVisibilityButtons), "LayersPanelShowAll", "LayersPanelHideAll");
        Assert.True(IsShown(panel, "LayersPanelSummary"), "the summary stays without the buttons");
        AssertHides(nameof(LayersPanelViewModel.ShowSummary), "LayersPanelSummary");
        AssertHides(nameof(LayersPanelViewModel.ShowVisibility), "Layer_3_Shown", "LayersPanelShowAll", "LayersPanelHideAll");
        AssertHides(nameof(LayersPanelViewModel.ShowLock), "Layer_3_Locked");
        AssertHides(nameof(LayersPanelViewModel.ShowElevation), "Layer_3_Elevation");
        AssertHides(nameof(LayersPanelViewModel.ShowReorder), "Layer_3_Grip");
        AssertHides(nameof(LayersPanelViewModel.ShowSwitches), "Layer_3_Numbers");
        AssertHides(nameof(LayersPanelViewModel.ShowContent), "Layer_3_Content");

        // The elevation shown as text when it can't be changed.
        viewModel.ReadOnlyElevation = true;
        FlyoutWindow.Pump();
        Assert.IsType<TextBlock>(Assert.Single(ById<FrameworkElement>(panel, "Layer_3_Elevation"), x => x.IsVisible));
        viewModel.ReadOnlyElevation = false;
        FlyoutWindow.Pump();
        Assert.IsType<Button>(Assert.Single(ById<FrameworkElement>(panel, "Layer_3_Elevation"), x => x.IsVisible));

        // No pencil and no F2 when the names can't be changed.
        viewModel.ReadOnlyName = true;
        viewModel.SelectedLayer = viewModel.Layers[0];
        FlyoutWindow.Pump();
        Assert.False(IsShown(panel, "Layer_3_Rename"));
        Press(Container(panel, viewModel.Layers[0]), Key.F2);
        Assert.False(viewModel.Layers[0].IsRenaming);

        Assert.Equal("40", Texts(Rows(panel)[0]).First(x => x.Length > 0 && char.IsDigit(x[0])));

        void AssertHides(
            string setting,
            params string[] ids)
        {
            var property = typeof(LayersPanelViewModel).GetProperty(setting)!;
            property.SetValue(viewModel, value: false);
            FlyoutWindow.Pump();

            foreach (var id in ids)
            {
                Assert.False(IsShown(panel, id), setting + ": " + id);
            }

            property.SetValue(viewModel, value: true);
            FlyoutWindow.Pump();

            foreach (var id in ids)
            {
                Assert.True(IsShown(panel, id), setting + " back: " + id);
            }
        }
    }

    [StaFact]
    public void A_read_only_toggle_keeps_its_look_and_tooltip_but_does_not_change()
    {
        var viewModel = LayersTestData.Panel();
        viewModel.ReadOnlyLock = true;
        using var window = Show(viewModel, out var panel);
        var changes = new List<LayersPanelEventArgs>();
        viewModel.LayersChanged += (_, e) => changes.Add(e);
        var row = viewModel.Layers[0];

        var toggle = Assert.Single(ById<IconToggleButton>(panel, "Layer_3_Locked"), x => x.IsVisible);
        Assert.True(toggle.IsEnabled);
        Assert.Equal(1, toggle.Opacity);
        Assert.False(toggle.Focusable);
        Assert.False(toggle.IsHitTestVisible);
        var wrapper = Assert.IsType<Border>(VisualTreeHelper.GetParent(toggle));
        Assert.NotNull(wrapper.ToolTip);
        Assert.Equal(toggle.ToolTip, wrapper.ToolTip);

        var toggler = (IToggleProvider)UIElementAutomationPeer.CreatePeerForElement(toggle).GetPattern(PatternInterface.Toggle);
        toggler.Toggle();
        FlyoutWindow.Pump();

        Assert.Empty(changes);
        Assert.False(row.IsLocked);
        Assert.Equal(row.IsLocked, toggle.IsOn);

        // The same for the eye and the owner's switches.
        viewModel.ReadOnlyVisibility = true;
        viewModel.ReadOnlySwitches = true;
        FlyoutWindow.Pump();

        foreach (var id in new[] { "Layer_3_Shown", "Layer_3_Numbers" })
        {
            var other = Assert.Single(ById<IconToggleButton>(panel, id), x => x.IsVisible);
            Assert.False(other.IsHitTestVisible, id);
            Assert.False(other.Focusable, id);
            Assert.NotNull(Assert.IsType<Border>(VisualTreeHelper.GetParent(other)).ToolTip);
        }

        // Editable again: the toggles take the mouse and the focus.
        viewModel.ReadOnlyLock = false;
        FlyoutWindow.Pump();
        Assert.True(toggle.IsHitTestVisible);
        Assert.True(toggle.Focusable);
    }

    [StaFact]
    public void IsReadOnly_shows_the_elevation_as_text_hides_the_grip_and_keeps_the_eye_working()
    {
        var viewModel = LayersTestData.Panel();
        viewModel.IsReadOnly = true;
        using var window = Show(viewModel, out var panel);
        var changes = new List<LayersPanelEventArgs>();
        viewModel.LayersChanged += (_, e) => changes.Add(e);
        viewModel.SelectedLayer = viewModel.Layers[1];
        FlyoutWindow.Pump();

        Assert.IsType<TextBlock>(Assert.Single(ById<FrameworkElement>(panel, "Layer_2_Elevation"), x => x.IsVisible));
        Assert.False(IsShown(panel, "Layer_2_Grip"));

        Assert.False(panel.HandleKey(Key.Up, ModifierKeys.Alt, Container(panel, viewModel.Layers[1])));
        Assert.Equal(["3", "2", "1"], LayersTestData.Ids(viewModel));

        var eye = Assert.Single(ById<IconToggleButton>(panel, "Layer_2_Shown"), x => x.IsVisible);
        Assert.True(eye.IsHitTestVisible);
        ((IToggleProvider)UIElementAutomationPeer.CreatePeerForElement(eye).GetPattern(PatternInterface.Toggle)).Toggle();
        FlyoutWindow.Pump();
        Assert.False(viewModel.Layers[1].IsShown);
        Assert.Single(changes);
    }

    [StaFact]
    public void Changing_the_settings_while_shown_logs_no_binding_errors()
    {
        var viewModel = LayersTestData.Panel();
        using var capture = BindingTraceCapture.Start();
        using var window = Show(viewModel, out _);
        viewModel.Layers[0].IsExpanded = true;

        foreach (var property in typeof(LayersPanelViewModel).GetProperties()
                     .Where(x => x.PropertyType == typeof(bool) && x.CanWrite && (x.Name.StartsWith("Show", StringComparison.Ordinal) || x.Name.StartsWith("ReadOnly", StringComparison.Ordinal) || x.Name == nameof(LayersPanelViewModel.IsReadOnly))))
        {
            var value = (bool)property.GetValue(viewModel)!;
            property.SetValue(viewModel, !value);
            FlyoutWindow.Pump();
            property.SetValue(viewModel, value);
            FlyoutWindow.Pump();
        }

        AssertNoBindingErrors(capture);
    }

    [StaFact]
    public void Folding_a_row_open_shows_its_content_switches_and_a_hint_when_some_are_hidden()
    {
        var viewModel = LayersTestData.Panel();
        using var window = Show(viewModel, out var panel);
        var foldOut = ById<IconToggleButton>(panel, "Layer_3_Content").Single();
        Assert.False(IsShown(panel, "Layer_3_Content_Tracks"));
        Assert.Null(foldOut.Badge);

        viewModel.Layers[0].IsExpanded = true;
        FlyoutWindow.Pump();
        Assert.True(IsShown(panel, "Layer_3_Content_Tracks"));
        Assert.True(IsShown(panel, "Layer_3_Content_Signals"));

        var signals = ById<IconToggleButton>(panel, "Layer_3_Content_Signals").Single();
        signals.IsOn = false;
        FlyoutWindow.Pump();
        Assert.False(viewModel.Layers[0].Layer.IsContentShown("Signals"));
        Assert.NotNull(foldOut.Badge);

        // Without content switches there is no line to fold open.
        viewModel.ContentSwitches = [];
        FlyoutWindow.Pump();
        Assert.False(IsShown(panel, "Layer_3_Content"));
        Assert.Empty(ById<FrameworkElement>(panel, "Layer_3_Content_Tracks"));
    }

    [StaFact]
    public void The_owners_extras_are_shown_on_each_rows_tag()
    {
        var viewModel = new LayersPanelViewModel();
        viewModel.Show(LayersTestData.Layers(2).Select(x => x with { Tag = "Extra_" + x.Id }));
        using var window = Show(viewModel, out var panel);
        Assert.Empty(ById<Button>(panel, "Extra_1"));

        panel.RowExtrasTemplate = (DataTemplate)XamlReader.Parse(
            "<DataTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">" +
            "<Button AutomationProperties.AutomationId=\"{Binding}\" Content=\"Colour\" />" +
            "</DataTemplate>");
        FlyoutWindow.Pump();

        Assert.True(IsShown(panel, "Extra_1"));
        Assert.True(IsShown(panel, "Extra_2"));

        panel.RowExtrasTemplate = null;
        FlyoutWindow.Pump();
        Assert.Empty(ById<Button>(panel, "Extra_1"));
    }

    /// <summary>
    /// The owner's text and the elevation are wider on one row than on the others; the pencil and the parts after the
    /// name line up from row to row all the same.
    /// </summary>
    [StaFact]
    public void The_parts_after_the_name_line_up_from_row_to_row()
    {
        var viewModel = LayersTestData.Panel();
        viewModel.FormatElevation = x => x.ToString("0.0", CultureInfo.InvariantCulture) + " mm";
        viewModel.Show(viewModel.GetBottomFirst().Select(x => x with
        {
            Elevation = x.Id == "2" ? 12000 : 400,
            Tag = x.Id == "2" ? "12 shapes" : "1 shape",
        }));
        using var window = Show(viewModel, out var panel, width: 640);
        panel.RowExtrasTemplate = (DataTemplate)XamlReader.Parse(
            "<DataTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">" +
            "<TextBlock Text=\"{Binding}\" />" +
            "</DataTemplate>");
        FlyoutWindow.Pump();

        foreach (var part in new[] { "Rename", "Locked", "Elevation" })
        {
            var lefts = viewModel.Layers
                .Select(x => System.Math.Round(Left(Swatch(panel, $"Layer_{x.Layer.Id}_{part}"), panel), 1))
                .Distinct()
                .ToList();
            Assert.True(lefts.Count == 1, $"{part} at {string.Join(", ", lefts)}");
        }
    }

    /// <summary>
    /// Show all / Hide all as text (the default), as the eye alone with the text as its name, or as both; in every look a
    /// tooltip tells what the button does, also while it can't be clicked (Show all when every layer is shown).
    /// </summary>
    [StaFact]
    public void Show_all_and_hide_all_show_their_text_their_eye_or_both()
    {
        var viewModel = LayersTestData.Panel();
        using var window = Show(viewModel, out var panel);
        var showAll = Swatch(panel, "LayersPanelShowAll");
        var hideAll = Swatch(panel, "LayersPanelHideAll");
        var showText = Atc.Wpf.Components.Resources.Miscellaneous.ShowAllLayers;
        var hideText = Atc.Wpf.Components.Resources.Miscellaneous.HideAllLayers;
        var showTip = Atc.Wpf.Components.Resources.Miscellaneous.ShowAllLayersTooltip;
        var hideTip = Atc.Wpf.Components.Resources.Miscellaneous.HideAllLayersTooltip;

        Assert.True(ShowsText(showAll, showText));
        Assert.Null(ShownIcon(showAll));
        Assert.False(showAll.IsEnabled);
        Assert.True(ToolTipService.GetShowOnDisabled(showAll));

        foreach (var display in Enum.GetValues<LayersPanelButtonDisplay>())
        {
            viewModel.VisibilityButtonsDisplay = display;
            FlyoutWindow.Pump();
            Assert.Equal(showTip, ShownToolTip(showAll));
            Assert.Equal(hideTip, ShownToolTip(hideAll));
            Assert.Equal(showText, AutomationProperties.GetName(showAll));
            Assert.Equal(hideText, AutomationProperties.GetName(hideAll));
            Assert.Equal(showTip, AutomationProperties.GetHelpText(showAll));
        }

        viewModel.VisibilityButtonsDisplay = LayersPanelButtonDisplay.Icon;
        FlyoutWindow.Pump();
        Assert.False(ShowsText(showAll, showText));
        Assert.Same(Atc.Wpf.Controls.Icons.ViewIcons.EyeOpen, ShownIcon(showAll));
        Assert.Same(Atc.Wpf.Controls.Icons.ViewIcons.EyeClosed, ShownIcon(hideAll));

        viewModel.VisibilityButtonsDisplay = LayersPanelButtonDisplay.IconAndText;
        FlyoutWindow.Pump();
        Assert.True(ShowsText(hideAll, hideText));
        Assert.Same(Atc.Wpf.Controls.Icons.ViewIcons.EyeClosed, ShownIcon(hideAll));
    }

    /// <summary>
    /// Left to right: the grip, the eye, the lock, the color and the name; then the pencil, the owner's buttons and
    /// switches, the elevation and the fold-out.
    /// </summary>
    [StaFact]
    public void A_row_shows_its_parts_in_order()
    {
        using var window = ShowFullRows(640, out _, out var row);
        var ids = new[]
        {
            "Layer_1_Grip", "Layer_1_Shown", "Layer_1_Locked", "Layer_1_Color", "Name",
            "Layer_1_Rename", "Extra_1_A", "Layer_1_Numbers", "Layer_1_Elevation", "Layer_1_Content",
        };
        var parts = ids
            .Select(x => (Name: x, Left: Left(x == "Name" ? NameText(row) : Shown(row, x), row)))
            .ToList();

        var order = string.Join(", ", parts.Select(x => $"{x.Name} {x.Left:0}"));
        Assert.True(parts.Zip(parts.Skip(1)).All(x => x.First.Left < x.Second.Left), order);
    }

    /// <summary>
    /// A pane of 340 px with every feature, two switches, three owner buttons and "400.0 mm": the name keeps room.
    /// </summary>
    [StaFact]
    public void A_narrow_row_puts_the_owners_parts_on_a_line_under_it_so_the_name_keeps_room()
    {
        using var window = ShowFullRows(340, out var panel, out var row);

        var name = NameText(row);
        var nameBottom = name.TranslatePoint(new Point(0, name.ActualHeight), row).Y;
        Assert.True(name.ActualWidth >= 80, $"The name has {name.ActualWidth} px");
        Assert.True(Top(ById<FrameworkElement>(row, "Layer_1_Numbers").Single(), row) >= nameBottom, "The owner's switches are not under the name");
        Assert.True(Top(ById<FrameworkElement>(row, "Extra_1_C").Single(), row) >= nameBottom, "The owner's extras are not under the name");
        Assert.True(Top(ById<FrameworkElement>(row, "Layer_1_Locked").Single(), row) < nameBottom, "The lock left the name's line");
        Assert.True(Top(ById<FrameworkElement>(row, "Layer_1_Rename").Single(), row) < nameBottom, "The pencil left the name's line");

        var scroller = Find<ScrollViewer>(panel.LayerList, _ => true).First();
        Assert.True(scroller.ExtentWidth <= scroller.ViewportWidth + 0.5, $"{scroller.ExtentWidth} > {scroller.ViewportWidth}");
    }

    [StaFact]
    public void A_wide_row_keeps_everything_on_the_names_line()
    {
        using var window = ShowFullRows(640, out _, out var row);

        var name = NameText(row);
        var nameBottom = name.TranslatePoint(new Point(0, name.ActualHeight), row).Y;
        Assert.True(Top(ById<FrameworkElement>(row, "Layer_1_Numbers").Single(), row) < nameBottom);
        Assert.True(Top(ById<FrameworkElement>(row, "Extra_1_C").Single(), row) < nameBottom);
        Assert.True(name.ActualWidth >= 80, $"The name has {name.ActualWidth} px");
    }

    [StaFact]
    public void A_narrow_panel_never_scrolls_sideways()
    {
        var viewModel = LayersTestData.Panel(5);
        viewModel.Show(viewModel.GetBottomFirst().Select(x => x with { Name = "A rather long layer name for layer " + x.Id }));
        using var window = Show(viewModel, out var panel, width: 220);

        var scroller = Find<ScrollViewer>(panel.LayerList, _ => true).First();
        Assert.Equal(Visibility.Collapsed, scroller.ComputedHorizontalScrollBarVisibility);
        Assert.True(scroller.ExtentWidth <= scroller.ViewportWidth + 0.5, $"{scroller.ExtentWidth} > {scroller.ViewportWidth}");
    }

    [StaFact]
    public void Alt_up_twice_moves_the_selected_layer_twice_and_keeps_the_focus_on_it()
    {
        var viewModel = LayersTestData.Panel(4);
        using var window = Show(viewModel, out var panel);
        var row = viewModel.Layers[3];
        viewModel.SelectedLayer = row;
        panel.FocusRow(row);

        Assert.True(panel.HandleKey(Key.Up, ModifierKeys.Alt, Container(panel, row)));
        Assert.True(panel.HandleKey(Key.Up, ModifierKeys.Alt, Keyboard.FocusedElement));

        Assert.Equal(["4", "1", "3", "2"], LayersTestData.Ids(viewModel), StringComparer.Ordinal);
        Assert.True(FlyoutWindow.WaitUntil(() => Container(panel, row).IsKeyboardFocused), "The moved row lost the focus.");

        Assert.True(panel.HandleKey(Key.Down, ModifierKeys.Alt, Keyboard.FocusedElement));
        Assert.Equal(["4", "3", "1", "2"], LayersTestData.Ids(viewModel), StringComparer.Ordinal);

        // A plain arrow is the list's; keys typed in a box stay there; the top row goes no higher.
        Assert.False(panel.HandleKey(Key.Up, ModifierKeys.None, Keyboard.FocusedElement));
        Assert.False(panel.HandleKey(Key.Up, ModifierKeys.Alt, new TextBox()));
        viewModel.SelectedLayer = viewModel.Layers[0];
        Assert.False(panel.HandleKey(Key.Up, ModifierKeys.Alt, Keyboard.FocusedElement));
    }

    [StaFact]
    public void Editing_the_name_or_the_elevation_on_the_row_keeps_its_height()
    {
        var viewModel = LayersTestData.Panel();
        using var window = Show(viewModel, out var panel);
        var row = viewModel.Layers[0];
        var container = Container(panel, row);
        var height = container.ActualHeight;

        row.BeginRename();
        FlyoutWindow.Pump();
        Assert.True(ById<TextBox>(panel, "Layer_3_Name").Single().IsVisible);
        Assert.Equal(height, container.ActualHeight);

        row.CancelRename();
        FlyoutWindow.Pump();
        Assert.Equal(height, container.ActualHeight);

        row.BeginEditElevation();
        FlyoutWindow.Pump();
        Assert.IsType<TextBox>(Assert.Single(ById<FrameworkElement>(panel, "Layer_3_Elevation"), x => x.IsVisible));
        Assert.Equal(height, container.ActualHeight);

        row.CancelElevation();
        FlyoutWindow.Pump();
        Assert.Equal(height, container.ActualHeight);
    }

    [StaFact]
    public void F2_renames_on_the_row_and_Enter_or_Escape_ends_it()
    {
        var viewModel = LayersTestData.Panel();
        using var window = Show(viewModel, out var panel);
        var row = viewModel.Layers[0];
        viewModel.SelectedLayer = row;

        Assert.True(panel.HandleKey(Key.F2, ModifierKeys.None, Container(panel, row)));
        Assert.True(row.IsRenaming);
        var box = ById<TextBox>(panel, "Layer_3_Name").Single();
        Assert.True(FlyoutWindow.WaitUntil(() => box.IsKeyboardFocused), "The name box did not get the focus.");
        Assert.Equal("Layer-3", box.Text);
        Assert.Equal(box.Text.Length, box.SelectionLength);

        box.Text = "Ground";
        Press(box, Key.Enter);
        Assert.False(row.IsRenaming);
        Assert.Equal("Ground", row.Name);
        Assert.False(box.IsVisible);
        Assert.True(FlyoutWindow.WaitUntil(() => Container(panel, row).IsKeyboardFocused), "The row did not get the focus back.");

        row.BeginRename();
        FlyoutWindow.Pump();
        box.Text = "Cellar";
        Press(box, Key.Escape);
        Assert.Equal("Ground", row.Name);

        // Moving on keeps the typed name.
        row.BeginRename();
        Assert.True(FlyoutWindow.WaitUntil(() => box.IsKeyboardFocused), "The name box did not get the focus.");
        box.Text = "Roof";
        panel.FocusRow(viewModel.Layers[2]);
        Assert.Equal("Roof", row.Name);
    }

    [StaFact]
    public void Clicking_the_elevation_edits_it_on_the_row()
    {
        var viewModel = LayersTestData.Panel();
        using var window = Show(viewModel, out var panel);
        var row = viewModel.Layers[0];
        var button = ById<Button>(panel, "Layer_3_Elevation").Single();

        button.Command.Execute(parameter: null);
        var box = ById<TextBox>(panel, "Layer_3_Elevation").Single();
        Assert.True(FlyoutWindow.WaitUntil(() => box.IsKeyboardFocused), "The elevation box did not get the focus.");
        Assert.Equal(row.ElevationText, box.Text);

        box.Text = "high";
        Press(box, Key.Enter);
        Assert.True(row.HasElevationError);
        Assert.True(box.IsVisible);
        Assert.Equal(Atc.Wpf.Components.Resources.Miscellaneous.EnterANumber, box.ToolTip);

        box.Text = "75";
        Press(box, Key.Enter);
        Assert.Equal(75, row.Elevation);
        Assert.False(box.IsVisible);
        Assert.True(button.IsVisible);
    }

    [StaFact]
    public void Dragging_a_row_by_its_grip_shows_where_it_lands_and_moves_it_there()
    {
        var viewModel = LayersTestData.Panel(4);
        var reorders = new List<LayersPanelEventArgs>();
        viewModel.LayersReordered += (_, e) => reorders.Add(e);
        using var window = Show(viewModel, out var panel);
        var rows = viewModel.Layers.ToList();
        var target = Container(panel, rows[2]);

        Assert.True(panel.BeginReorder(rows[0]));
        panel.ReorderTo(PointIn(panel, target, 0.8));

        Assert.Same(rows[2], panel.DropRow);
        Assert.True(panel.DropBelow);
        Assert.NotNull(panel.InsertionLine);
        Assert.Same(target, panel.InsertionLine!.AdornedElement);
        Assert.True(panel.InsertionLine.Below);

        panel.ReorderTo(PointIn(panel, target, 0.2));
        Assert.False(panel.DropBelow);
        Assert.False(panel.InsertionLine!.Below);

        panel.ReorderTo(PointIn(panel, target, 0.8));
        Assert.True(panel.FinishReorder());

        Assert.Equal(["3", "2", "4", "1"], LayersTestData.Ids(viewModel), StringComparer.Ordinal);
        Assert.Single(reorders);
        Assert.Same(rows[0], viewModel.SelectedLayer);
        Assert.False(panel.IsReordering);
        Assert.Null(panel.InsertionLine);
        Assert.True(FlyoutWindow.WaitUntil(() => Container(panel, rows[0]).IsKeyboardFocused), "The moved row lost the focus.");

        // Below the last row is the bottom.
        Assert.True(panel.BeginReorder(rows[0]));
        panel.ReorderTo(new Point(20, panel.LayerList.ActualHeight - 30));
        Assert.Same(rows[3], panel.DropRow);
        Assert.True(panel.DropBelow);
        Assert.True(panel.FinishReorder());
        Assert.Equal(["3", "2", "1", "4"], LayersTestData.Ids(viewModel), StringComparer.Ordinal);
    }

    [StaFact]
    public void Escape_puts_a_dragged_row_back_and_a_filter_turns_dragging_off()
    {
        var viewModel = LayersTestData.Panel(4);
        using var window = Show(viewModel, out var panel);
        var rows = viewModel.Layers.ToList();

        Assert.True(panel.BeginReorder(rows[3]));
        panel.ReorderTo(PointIn(panel, Container(panel, rows[0]), 0.2));
        Assert.NotNull(panel.InsertionLine);

        Assert.True(panel.HandleKey(Key.Escape, ModifierKeys.None, panel.LayerList));
        Assert.False(panel.IsReordering);
        Assert.Null(panel.InsertionLine);
        Assert.False(panel.FinishReorder());
        Assert.Equal(["4", "3", "2", "1"], LayersTestData.Ids(viewModel), StringComparer.Ordinal);

        // A drop where the row already is moves nothing.
        Assert.True(panel.BeginReorder(rows[1]));
        panel.ReorderTo(PointIn(panel, Container(panel, rows[2]), 0.2));
        Assert.False(panel.FinishReorder());

        viewModel.Filter = "Layer";
        FlyoutWindow.Pump();
        Assert.False(panel.BeginReorder(rows[1]));
        Assert.Equal(0.25, ById<FrameworkElement>(panel, "Layer_4_Grip").Single().Opacity);
    }

    [StaFact]
    public void Dragging_near_the_bottom_edge_scrolls_the_list()
    {
        var viewModel = LayersTestData.Panel(60);
        using var window = Show(viewModel, out var panel, height: 300);
        var scroller = Find<ScrollViewer>(panel.LayerList, _ => true).First();
        Assert.Equal(0, scroller.VerticalOffset);

        Assert.True(panel.BeginReorder(viewModel.Layers[0]));
        panel.ReorderTo(new Point(20, panel.LayerList.ActualHeight - 4));
        FlyoutWindow.Pump();

        Assert.True(scroller.VerticalOffset > 0);
        Assert.True(FlyoutWindow.WaitUntil(() => scroller.VerticalOffset > 40), "The list did not go on scrolling at the edge.");

        panel.CancelReorder();
        var offset = scroller.VerticalOffset;
        FlyoutWindow.Pump();
        Assert.Equal(offset, scroller.VerticalOffset);
    }

    [StaFact]
    public void A_press_on_the_grip_chooses_the_row()
    {
        var viewModel = LayersTestData.Panel();
        using var window = Show(viewModel, out var panel);
        var grip = ById<FrameworkElement>(panel, "Layer_2_Grip").Single();

        var press = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left)
        {
            // The tunnelling event: WPF raises the left-button one on each element from it.
            RoutedEvent = Mouse.PreviewMouseDownEvent,
        };
        grip.RaiseEvent(press);

        Assert.True(press.Handled);
        Assert.Same(viewModel.Layers[1], viewModel.SelectedLayer);
        panel.LayerList.ReleaseMouseCapture();
    }

    [StaFact]
    public void The_list_says_when_there_are_no_layers_and_when_nothing_matches()
    {
        var viewModel = new LayersPanelViewModel();
        using var window = Show(viewModel, out var panel);
        Assert.Equal(Atc.Wpf.Components.Resources.Miscellaneous.NoLayersYet, EmptyText(panel));

        viewModel.Show(LayersTestData.Layers(3));
        viewModel.Filter = "zzz";
        FlyoutWindow.Pump();
        Assert.Equal(Atc.Wpf.Resources.Miscellaneous.NoMatches, EmptyText(panel));
    }

    [StaFact]
    public void The_view_model_comes_from_the_property_or_a_layers_panel_data_context_and_nothing_else()
    {
        using var capture = BindingTraceCapture.Start();
        using var window = NewWindow();
        var panel = new LayersPanel { DataContext = "not a layers panel" };
        ((Grid)window.Window.Content).Children.Insert(0, panel);
        FlyoutWindow.Pump();
        Assert.Null(panel.ShownViewModel);

        var fromContext = LayersTestData.Panel();
        panel.DataContext = fromContext;
        Assert.Same(fromContext, panel.ShownViewModel);

        var own = LayersTestData.Panel();
        panel.ViewModel = own;
        Assert.Same(own, panel.ShownViewModel);

        panel.DataContext = "another";
        Assert.Same(own, panel.ShownViewModel);

        panel.ViewModel = null;
        Assert.Null(panel.ShownViewModel);
        FlyoutWindow.Pump();
        AssertNoBindingErrors(capture);
    }

    [StaFact]
    public void Filtering_moving_and_showing_anew_log_no_binding_errors()
    {
        var viewModel = LayersTestData.Panel(30);
        using var capture = BindingTraceCapture.Start();
        using var window = Show(viewModel, out var panel, height: 300);

        viewModel.Filter = "zzz";
        FlyoutWindow.Pump();
        viewModel.Filter = "Layer-1";
        FlyoutWindow.Pump();
        viewModel.Filter = string.Empty;
        FlyoutWindow.Pump();

        viewModel.Move(0, 5);
        viewModel.Move(20, 1);
        FlyoutWindow.Pump();

        var layers = viewModel.GetBottomFirst().ToList();
        viewModel.Show(layers.Take(10).Reverse());
        FlyoutWindow.Pump();
        viewModel.Show(layers);
        FlyoutWindow.Pump();

        viewModel.ShowLock = viewModel.ShowElevation = viewModel.ShowReorder = viewModel.ShowSwitches = viewModel.ShowContent = false;
        viewModel.ReadOnlyName = true;
        FlyoutWindow.Pump();
        LayersTestData.ShowAll(viewModel);
        viewModel.ShowSwitches = viewModel.ShowContent = true;
        viewModel.ReadOnlyName = false;
        viewModel.Layers[0].IsExpanded = true;
        viewModel.Switches = [LayersTestData.Names];
        FlyoutWindow.Pump();

        Assert.Equal(30, Rows(panel).Count + (viewModel.Layers.Count - Rows(panel).Count));
        AssertNoBindingErrors(capture);
    }

    [StaFact]
    public void The_swatch_shows_between_the_eye_and_the_name_with_its_tooltip()
    {
        var viewModel = LayersTestData.Panel();
        ShowColor(viewModel, Colors.Red);
        using var window = Show(viewModel, out var panel);
        var row = viewModel.Layers[0];

        var swatch = Assert.IsType<Button>(Swatch(panel, "Layer_3_Color"));
        Assert.Equal(row.ColorText, swatch.ToolTip);
        Assert.Equal(row.ColorText, AutomationProperties.GetName(swatch));

        var container = Container(panel, row);
        var eye = Assert.Single(ById<FrameworkElement>(container, "Layer_3_Shown"), x => x.IsVisible);
        var x = Left(swatch, container);
        Assert.True(Left(eye, container) < x, "The swatch is not after the eye");
        Assert.True(x < Left(NameText(container, row.Name), container), "The swatch is not before the name");

        viewModel.ReadOnlyColor = true;
        FlyoutWindow.Pump();
        var shown = Assert.IsAssignableFrom<Border>(Swatch(panel, "Layer_3_Color"));
        Assert.False(shown.Focusable);
        Assert.Equal(row.ColorText, shown.ToolTip);
        Assert.Equal(row.ColorText, AutomationProperties.GetName(shown));

        viewModel.ShowColor = false;
        FlyoutWindow.Pump();
        Assert.False(IsShown(panel, "Layer_3_Color"));
    }

    /// <summary>
    /// LockedParts: on a locked row the frozen parts look as when they are read-only, the other rows are as before.
    /// </summary>
    [StaFact]
    public void A_locked_row_shows_the_parts_its_lock_freezes_as_read_only()
    {
        var viewModel = LayersTestData.Panel(4);
        viewModel.LockedParts = LayerParts.Name | LayerParts.Color | LayerParts.Elevation | LayerParts.Order;
        viewModel.Show(viewModel.GetBottomFirst().Select(x => x with { Color = Colors.Red, IsLocked = x.Id == "3" }).ToList());
        using var window = Show(viewModel, out var panel);
        var locked = viewModel.Layers[1];

        Assert.IsAssignableFrom<Border>(Swatch(panel, "Layer_3_Color"));
        Assert.IsType<Button>(Swatch(panel, "Layer_4_Color"));
        Assert.IsType<TextBlock>(Swatch(panel, "Layer_3_Elevation"));
        Assert.IsType<Button>(Swatch(panel, "Layer_4_Elevation"));
        Assert.False(Swatch(panel, "Layer_3_Rename").IsEnabled);
        Assert.True(Swatch(panel, "Layer_4_Rename").IsEnabled);
        Assert.Equal(0.25, ById<FrameworkElement>(panel, "Layer_3_Grip").Single().Opacity);
        Assert.Equal(1, ById<FrameworkElement>(panel, "Layer_1_Grip").Single().Opacity);
        Assert.False(panel.BeginReorder(locked));

        // The row above it can't move past it, so nowhere.
        Assert.Equal(0.25, ById<FrameworkElement>(panel, "Layer_4_Grip").Single().Opacity);
        Assert.False(panel.BeginReorder(viewModel.Layers[0]));

        // No line where a dragged row can't land (past the locked row), and a line where it can.
        Assert.True(panel.BeginReorder(viewModel.Layers[3]));
        panel.ReorderTo(PointIn(panel, Container(panel, viewModel.Layers[0]), 0.2));
        Assert.Null(panel.InsertionLine);
        Assert.False(panel.FinishReorder());
        Assert.True(panel.BeginReorder(viewModel.Layers[3]));
        panel.ReorderTo(PointIn(panel, Container(panel, viewModel.Layers[2]), 0.2));
        Assert.NotNull(panel.InsertionLine);
        panel.CancelReorder();
        Assert.Equal(["4", "3", "2", "1"], LayersTestData.Ids(viewModel), StringComparer.Ordinal);

        // Unlocked, the row's parts can be changed again.
        locked.IsLocked = false;
        FlyoutWindow.Pump();
        Assert.IsType<Button>(Swatch(panel, "Layer_3_Color"));
        Assert.IsType<Button>(Swatch(panel, "Layer_3_Elevation"));
        Assert.True(Swatch(panel, "Layer_3_Rename").IsEnabled);
        Assert.Equal(1, ById<FrameworkElement>(panel, "Layer_3_Grip").Single().Opacity);
    }

    [StaFact]
    public void A_transparent_or_missing_color_is_still_visible()
    {
        var viewModel = LayersTestData.Panel();
        ShowColor(viewModel, Colors.Transparent);
        using var window = Show(viewModel, out var panel);

        var checker = SwatchPart(panel, "SwatchChecker");
        Assert.True(checker.IsVisible);
        var drawing = Assert.IsType<DrawingGroup>(Assert.IsType<DrawingBrush>(checker.Background).Drawing);
        Assert.All(drawing.Children.OfType<GeometryDrawing>(), x => Assert.NotNull(x.Brush));

        ShowColor(viewModel, Colors.Red);
        FlyoutWindow.Pump();
        Assert.False(SwatchPart(panel, "SwatchChecker").IsVisible, "An opaque color needs no checkerboard");

        ShowColor(viewModel, color: null);
        viewModel.DefaultColor = Colors.Red;
        FlyoutWindow.Pump();
        Assert.Null(SwatchPart(panel, "SwatchFill").Background);
        Assert.Equal(Colors.Red, Assert.IsType<SolidColorBrush>(SwatchPart(panel, "SwatchEdge").BorderBrush).Color);

        viewModel.DefaultColor = null;
        FlyoutWindow.Pump();
        Assert.Same(panel.FindResource("AtcApps.Brushes.Text"), SwatchPart(panel, "SwatchEdge").BorderBrush);
    }

    [StaFact]
    public void Delete_and_the_menu_take_the_color_away()
    {
        var viewModel = LayersTestData.Panel();
        ShowColor(viewModel, Colors.Red);
        using var window = Show(viewModel, out var panel);
        var changes = new List<LayersPanelEventArgs>();
        viewModel.LayersChanged += (_, e) => changes.Add(e);
        var row = viewModel.Layers[0];

        Press(Swatch(panel, "Layer_3_Color"), Key.Delete);
        Assert.Null(Assert.Single(Assert.Single(changes).Layers).Color);

        ShowColor(viewModel, Colors.Red);
        FlyoutWindow.Pump();
        var swatch = Swatch(panel, "Layer_3_Color");
        var menu = swatch.ContextMenu!;
        menu.PlacementTarget = swatch;
        menu.IsOpen = true;
        FlyoutWindow.Pump();

        var items = menu.Items.OfType<MenuItem>().ToList();
        Assert.Equal(2, items.Count);
        Assert.Same(row.ChooseColorCommand, items[0].Command);
        Assert.Same(row.RemoveColorCommand, items[1].Command);
        Assert.Equal(Visibility.Visible, items[1].Visibility);

        viewModel.AllowNoColor = false;
        FlyoutWindow.Pump();
        Assert.Equal(Visibility.Collapsed, items[1].Visibility);
        menu.IsOpen = false;

        changes.Clear();
        Press(Swatch(panel, "Layer_3_Color"), Key.Delete);
        Assert.Empty(changes);
        Assert.Equal(Colors.Red, row.Color);
    }

    [StaFact]
    public void The_narrow_row_keeps_the_name_80_px_with_the_swatch()
    {
        using var window = ShowFullRows(340, out var panel, out var row);

        Assert.True(IsShown(panel, "Layer_1_Color"));
        var name = NameText(row);
        Assert.True(name.ActualWidth >= 80, $"The name has {name.ActualWidth} px");
    }

    [StaFact]
    public void Dialog_mode_decides_where_the_picker_is_shown()
    {
        // The main window, with a host: a dialog box all the same.
        using var owner = NewWindow();
        var mainPanel = new LayersPanel { ViewModel = LayersTestData.Panel() };
        ((Grid)owner.Window.Content).Children.Insert(0, mainPanel);
        FlyoutWindow.Pump();
        Assert.IsType<DialogService>(mainPanel.ResolveColorDialogs());

        using var dialog = NewWindow();
        dialog.Window.Owner = owner.Window;
        var viewModel = LayersTestData.Panel();
        var panel = new LayersPanel { ViewModel = viewModel };
        ((Grid)dialog.Window.Content).Children.Insert(0, panel);
        FlyoutWindow.Pump();

        Assert.IsType<InWindowDialogService>(panel.ResolveColorDialogs());
        viewModel.DialogMode = LayersPanelDialogMode.Dialog;
        Assert.IsType<DialogService>(panel.ResolveColorDialogs());
        viewModel.DialogMode = LayersPanelDialogMode.InWindowDialog;
        Assert.IsType<InWindowDialogService>(panel.ResolveColorDialogs());

        // An owned window without a host.
        var plain = new Window
        {
            Owner = owner.Window,
            Left = -10000,
            Top = -10000,
            ShowInTaskbar = false,
            ShowActivated = false,
            WindowStyle = WindowStyle.None,
        };
        var other = new LayersPanel { ViewModel = LayersTestData.Panel() };
        plain.Content = other;
        plain.Show();
        FlyoutWindow.Pump();

        try
        {
            Assert.IsType<DialogService>(other.ResolveColorDialogs());
            other.ViewModel!.DialogMode = LayersPanelDialogMode.InWindowDialog;
            Assert.IsType<DialogService>(other.ResolveColorDialogs());
        }
        finally
        {
            plain.Close();
        }
    }

    [StaFact]
    public async Task In_window_the_picker_opens_in_the_dialog_box_and_its_answer_reaches_the_owner()
    {
        using var owner = NewWindow();
        using var dialog = NewWindow();
        dialog.Window.Owner = owner.Window;
        var viewModel = LayersTestData.Panel();
        viewModel.DialogMode = LayersPanelDialogMode.InWindowDialog;
        var panel = new LayersPanel { ViewModel = viewModel };
        ((Grid)dialog.Window.Content).Children.Insert(0, panel);
        FlyoutWindow.Pump();
        var changes = new List<LayersPanelEventArgs>();
        viewModel.LayersChanged += (_, e) => changes.Add(e);
        var windows = PresentationSource.CurrentSources.Cast<object>().Count();

        var choosing = viewModel.Layers[0].ChooseColorCommand.ExecuteAsync(parameter: null);
        FlyoutWindow.Pump();

        Assert.Equal(windows, PresentationSource.CurrentSources.Cast<object>().Count());

        // A click while the flyout still slides in is not taken: wait until it is open and still.
        var flyout = Assert.IsType<Flyout>(dialog.Host.Items[^1]);
        var isAnimating = typeof(Flyout).GetField("isAnimating", BindingFlags.Instance | BindingFlags.NonPublic)!;
        Assert.True(
            FlyoutWindow.WaitUntil(() => flyout.IsOpen && !(bool)isAnimating.GetValue(flyout)!),
            "The picker did not open in the window.");
        var content = Assert.IsType<InWindowDialogContent>(flyout.Content);
        content.ButtonBar.GetButton(DialogBoxButton.Affirmative)!.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        Assert.True(FlyoutWindow.WaitUntil(() => choosing.IsCompleted), "The picker did not close.");
        await choosing;

        Assert.NotNull(Assert.Single(Assert.Single(changes).Layers).Color);
    }

    [StaFact]
    public void The_swatch_logs_no_binding_errors()
    {
        var viewModel = LayersTestData.Panel();
        using var capture = BindingTraceCapture.Start();
        using var window = Show(viewModel, out var panel);

        // The right-click menu, opened and closed.
        var swatch = Swatch(panel, "Layer_3_Color");
        swatch.ContextMenu!.PlacementTarget = swatch;
        swatch.ContextMenu.IsOpen = true;
        FlyoutWindow.Pump();
        swatch.ContextMenu.IsOpen = false;
        FlyoutWindow.Pump();

        viewModel.ShowColor = false;
        FlyoutWindow.Pump();
        viewModel.ShowColor = true;
        viewModel.ReadOnlyColor = true;
        FlyoutWindow.Pump();
        viewModel.ReadOnlyColor = false;
        FlyoutWindow.Pump();

        foreach (var color in new Color?[] { Colors.Red, null, Colors.Transparent, Color.FromArgb(0x80, 1, 2, 3) })
        {
            ShowColor(viewModel, color);
            FlyoutWindow.Pump();
        }

        viewModel.DefaultColor = Colors.Gray;
        ShowColor(viewModel, color: null);
        FlyoutWindow.Pump();

        AssertNoBindingErrors(capture);
    }

    [StaFact]
    public void A_refused_toggle_through_UI_Automation_flips_back_and_the_next_one_works()
    {
        var viewModel = LayersTestData.Panel();
        viewModel.ReadOnlyLock = true;
        using var window = Show(viewModel, out var panel);
        var row = viewModel.Layers[0];
        var toggle = Assert.Single(ById<IconToggleButton>(panel, "Layer_3_Locked"), x => x.IsVisible);
        var toggler = (IToggleProvider)UIElementAutomationPeer.CreatePeerForElement(toggle).GetPattern(PatternInterface.Toggle);

        toggler.Toggle();
        FlyoutWindow.Pump();

        Assert.False(row.IsLocked);
        Assert.False(toggle.IsOn);
        Assert.False(toggle.IsChecked);
        Assert.Equal(ToggleState.Off, toggler.ToggleState);

        viewModel.ReadOnlyLock = false;
        FlyoutWindow.Pump();
        toggler.Toggle();
        FlyoutWindow.Pump();

        Assert.True(row.IsLocked);
        Assert.Equal(ToggleState.On, toggler.ToggleState);
    }

    [StaFact]
    public void The_read_only_swatch_is_an_image_to_UI_Automation_with_its_id_and_name()
    {
        var viewModel = LayersTestData.Panel();
        ShowColor(viewModel, Colors.Red);
        viewModel.ReadOnlyColor = true;
        using var window = Show(viewModel, out var panel);
        var row = viewModel.Layers[0];

        var peer = UIElementAutomationPeer.CreatePeerForElement(Swatch(panel, "Layer_3_Color"));

        Assert.NotNull(peer);
        Assert.Equal("Layer_3_Color", peer.GetAutomationId());
        Assert.Equal(row.ColorText, peer.GetName());
        Assert.Equal(AutomationControlType.Image, peer.GetAutomationControlType());
        Assert.False(peer.IsKeyboardFocusable());
    }

    [StaFact]
    public void The_editable_swatch_is_no_taller_than_the_read_only_one_and_shows_it_can_be_clicked()
    {
        var viewModel = LayersTestData.Panel();
        ShowColor(viewModel, Colors.Red);
        using var window = Show(viewModel, out var panel);
        var row = viewModel.Layers[0];

        var button = Assert.IsType<Button>(Swatch(panel, "Layer_3_Color"));
        Assert.Equal(Cursors.Hand, button.Cursor);
        var editableHeight = button.ActualHeight;
        var editableRow = Container(panel, row).ActualHeight;

        viewModel.ReadOnlyColor = true;
        FlyoutWindow.Pump();

        Assert.Equal(Swatch(panel, "Layer_3_Color").ActualHeight, editableHeight, precision: 1);
        Assert.Equal(Container(panel, row).ActualHeight, editableRow, precision: 1);
    }

    [StaFact]
    public void Closing_the_dialog_box_while_its_picker_is_open_ends_the_pick()
    {
        using var owner = NewWindow();
        using var dialog = NewWindow();
        dialog.Window.Owner = owner.Window;
        var viewModel = LayersTestData.Panel();
        viewModel.DialogMode = LayersPanelDialogMode.InWindowDialog;
        var panel = new LayersPanel { ViewModel = viewModel };
        ((Grid)dialog.Window.Content).Children.Insert(0, panel);
        FlyoutWindow.Pump();
        var changes = new List<LayersPanelEventArgs>();
        viewModel.LayersChanged += (_, e) => changes.Add(e);
        var row = viewModel.Layers[0];

        var choosing = row.ChooseColorCommand.ExecuteAsync(parameter: null);
        Assert.True(FlyoutWindow.WaitUntil(() => dialog.Host.Items.Count > 0), "The picker did not open in the window.");

        dialog.Window.Close();

        Assert.True(FlyoutWindow.WaitUntil(() => choosing.IsCompleted), "The pick never ended.");
        Assert.True(row.ChooseColorCommand.CanExecute(parameter: null));
        Assert.Empty(changes);
    }

    [StaFact]
    public void The_picker_opens_in_the_window_of_the_panel_the_user_acts_in()
    {
        using var first = NewWindow();
        using var second = NewWindow();
        var viewModel = LayersTestData.Panel();
        viewModel.DialogMode = LayersPanelDialogMode.InWindowDialog;
        var a = new LayersPanel { ViewModel = viewModel };
        var b = new LayersPanel { ViewModel = viewModel };
        ((Grid)first.Window.Content).Children.Insert(0, a);
        ((Grid)second.Window.Content).Children.Insert(0, b);
        FlyoutWindow.Pump();

        // The second panel came last; the user presses in the first.
        Swatch(a, "Layer_3_Color").RaiseEvent(
            new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = UIElement.PreviewMouseDownEvent });
        var choosing = viewModel.Layers[0].ChooseColorCommand.ExecuteAsync(parameter: null);

        Assert.True(FlyoutWindow.WaitUntil(() => first.Host.Items.Count > 0), "The picker did not open in the first panel's window.");
        Assert.Empty(second.Host.Items);

        first.Window.Close();
        Assert.True(FlyoutWindow.WaitUntil(() => choosing.IsCompleted), "The pick never ended.");
    }

    private static void AssertNoBindingErrors(BindingTraceCapture capture)
    {
        var errors = capture.Events.Select(x => x.Message).Distinct(StringComparer.Ordinal).ToList();
        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    /// <summary>
    /// Rows with every feature, two switches, an elevation of "400.0 mm" and three owner buttons.
    /// </summary>
    private static FlyoutWindow ShowFullRows(
        double width,
        out LayersPanel panel,
        out ListBoxItem firstRow)
    {
        var viewModel = LayersTestData.Panel(2);
        viewModel.FormatElevation = x => x.ToString("0.0", CultureInfo.InvariantCulture) + " mm";
        viewModel.Show(viewModel.GetBottomFirst().Select(x => x with { Elevation = 400, Tag = "Extra_" + x.Id }));
        var window = Show(viewModel, out panel, width: width);
        panel.RowExtrasTemplate = (DataTemplate)XamlReader.Parse(
            "<DataTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">" +
            "<StackPanel Orientation=\"Horizontal\">" +
            "<Button Width=\"22\" AutomationProperties.AutomationId=\"{Binding StringFormat={}{0}_A}\" />" +
            "<Button Width=\"22\" AutomationProperties.AutomationId=\"{Binding StringFormat={}{0}_B}\" />" +
            "<Button Width=\"22\" AutomationProperties.AutomationId=\"{Binding StringFormat={}{0}_C}\" />" +
            "</StackPanel>" +
            "</DataTemplate>");
        FlyoutWindow.Pump();
        firstRow = Container(panel, viewModel.Layers.Single(x => x.Id == "1"));
        return window;
    }

    private static TextBlock NameText(
        FrameworkElement row,
        string name = "Layer-1")
        => Find<TextBlock>(row, x => x.IsVisible && x.Text == name).Single();

    private static double Left(
        FrameworkElement element,
        FrameworkElement row)
        => element.TranslatePoint(default, row).X;

    /// <summary>
    /// The one element shown with an automation id.
    /// </summary>
    private static FrameworkElement Shown(
        FrameworkElement root,
        string automationId)
        => Assert.Single(ById<FrameworkElement>(root, automationId), x => x.IsVisible);

    private static bool ShowsText(
        FrameworkElement button,
        string text)
        => Find<TextBlock>(button, x => x.IsVisible && x.Text == text).Any();

    /// <summary>
    /// The tooltip a button shows, or null when it has none or it is switched off.
    /// </summary>
    private static object? ShownToolTip(FrameworkElement button)
        => ToolTipService.GetIsEnabled(button) ? button.ToolTip : null;

    /// <summary>
    /// The icon a button shows, or null.
    /// </summary>
    private static Geometry? ShownIcon(FrameworkElement button)
        => Find<System.Windows.Shapes.Path>(button, x => x.IsVisible).SingleOrDefault()?.Data;

    /// <summary>
    /// The color square of a row, as shown: a button when the color can be changed, else a border.
    /// </summary>
    private static FrameworkElement Swatch(
        LayersPanel panel,
        string automationId)
        => Assert.Single(ById<FrameworkElement>(panel, automationId), x => x.IsVisible);

    /// <summary>
    /// A named part of the first row's color square.
    /// </summary>
    private static Border SwatchPart(
        LayersPanel panel,
        string name)
        => Find<Border>(Swatch(panel, "Layer_3_Color"), x => x.Name == name).Single();

    /// <summary>
    /// Hands the panel its layers again with every layer in one color (or none).
    /// </summary>
    private static void ShowColor(
        LayersPanelViewModel panel,
        Color? color)
        => panel.Show(panel.GetBottomFirst().Select(x => x with { Color = color }).ToList());

    private static double Top(
        FrameworkElement element,
        FrameworkElement row)
        => element.TranslatePoint(default, row).Y;

    private static FlyoutWindow Show(
        LayersPanelViewModel viewModel,
        out LayersPanel panel,
        double width = 400,
        double height = 500)
    {
        var window = NewWindow();
        panel = new LayersPanel
        {
            ViewModel = viewModel,
            Width = width,
            Height = height,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
        };
        ((Grid)window.Window.Content).Children.Insert(0, panel);
        FlyoutWindow.Pump();
        return window;
    }

    /// <summary>
    /// A window with the styles an app merges: the theme's for the standard controls and those of Atc.Wpf.Controls.
    /// </summary>
    private static FlyoutWindow NewWindow()
    {
        var window = FlyoutWindow.Show(width: 500, height: 700);

        foreach (var source in new[]
                 {
                     "pack://application:,,,/Atc.Wpf.Theming;component/Styles/Controls.xaml",
                     "pack://application:,,,/Atc.Wpf.Controls;component/Styles/Controls.xaml",
                 })
        {
            window.Window.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(source, UriKind.Absolute) });
        }

        return window;
    }

    private static void Press(
        UIElement element,
        Key key)
    {
        var args = new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(element)!, 0, key)
        {
            RoutedEvent = Keyboard.PreviewKeyDownEvent,
        };
        element.RaiseEvent(args);
        FlyoutWindow.Pump();
    }

    private static ListBoxItem Container(
        LayersPanel panel,
        LayersPanelItem row)
        => Assert.IsType<ListBoxItem>(panel.LayerList.ItemContainerGenerator.ContainerFromItem(row));

    /// <summary>
    /// A point at a height in a row (0 its top, 1 its bottom), relative to the list.
    /// </summary>
    private static Point PointIn(
        LayersPanel panel,
        FrameworkElement row,
        double fraction)
        => row.TranslatePoint(new Point(20, row.ActualHeight * fraction), panel.LayerList);

    private static List<ListBoxItem> Rows(LayersPanel panel)
    {
        FlyoutWindow.Pump();
        return Find<ListBoxItem>(panel.LayerList, x => x.IsVisible)
            .OrderBy(x => x.TranslatePoint(default, panel.LayerList).Y)
            .ToList();
    }

    private static bool IsShown(
        LayersPanel panel,
        string automationId)
        => ById<FrameworkElement>(panel, automationId).Any(x => x.IsVisible);

    private static List<T> ById<T>(
        DependencyObject root,
        string automationId)
        where T : FrameworkElement
        => Find<T>(root, x => string.Equals(AutomationProperties.GetAutomationId(x), automationId, StringComparison.Ordinal));

    private static List<string> Texts(DependencyObject root)
        => Find<TextBlock>(root, x => x.IsVisible).Select(x => x.Text).ToList();

    private static string? EmptyText(LayersPanel panel)
    {
        var viewport = Find<ScrollContentPresenter>(panel.LayerList, _ => true).First();
        var adorners = AdornerLayer.GetAdornerLayer(viewport)?.GetAdorners(viewport) ?? [];

        return adorners
            .Where(a => a.Visibility == Visibility.Visible && VisualTreeHelper.GetChildrenCount(a) > 0)
            .Select(a => VisualTreeHelper.GetChild(a, 0))
            .OfType<ContentPresenter>()
            .Select(p => (p.Content as TextBlock)?.Text ?? p.Content as string)
            .FirstOrDefault(text => text is not null);
    }

    private static List<T> Find<T>(
        DependencyObject root,
        Func<T, bool> predicate)
        where T : DependencyObject
    {
        var found = new List<T>();
        var queue = new Queue<DependencyObject>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            if (current is T match && predicate(match))
            {
                found.Add(match);
            }

            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(current); i++)
            {
                queue.Enqueue(VisualTreeHelper.GetChild(current, i));
            }
        }

        return found;
    }
}