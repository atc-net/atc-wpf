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
    public void The_features_decide_which_parts_a_row_shows()
    {
        var viewModel = LayersTestData.Panel();
        viewModel.Features = LayersPanelFeatures.Rename;
        using var window = Show(viewModel, out var panel);

        Assert.True(IsShown(panel, "Layer_3_Shown"));
        Assert.True(IsShown(panel, "Layer_3_Rename"));
        Assert.False(IsShown(panel, "Layer_3_Locked"));
        Assert.False(IsShown(panel, "Layer_3_Elevation"));
        Assert.False(IsShown(panel, "Layer_3_Numbers"));
        Assert.False(IsShown(panel, "Layer_3_Content"));
        Assert.False(IsShown(panel, "Layer_3_Grip"));

        // The elevation shown as text, then as something to click.
        viewModel.Features = LayersPanelFeatures.Elevation;
        FlyoutWindow.Pump();
        Assert.IsType<TextBlock>(Assert.Single(ById<FrameworkElement>(panel, "Layer_3_Elevation"), x => x.IsVisible));

        viewModel.Features = LayersPanelFeatures.All;
        FlyoutWindow.Pump();
        Assert.IsType<Button>(Assert.Single(ById<FrameworkElement>(panel, "Layer_3_Elevation"), x => x.IsVisible));

        foreach (var id in new[] { "Layer_3_Rename", "Layer_3_Locked", "Layer_3_Numbers", "Layer_3_Names", "Layer_3_Content", "Layer_3_Grip" })
        {
            Assert.True(IsShown(panel, id), id);
        }

        Assert.Equal("40", Texts(Rows(panel)[0]).First(x => x.Length > 0 && char.IsDigit(x[0])));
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

        viewModel.Features = LayersPanelFeatures.None;
        FlyoutWindow.Pump();
        viewModel.Features = LayersPanelFeatures.All;
        viewModel.Layers[0].IsExpanded = true;
        viewModel.Switches = [LayersTestData.Names];
        FlyoutWindow.Pump();

        Assert.Equal(30, Rows(panel).Count + (viewModel.Layers.Count - Rows(panel).Count));
        AssertNoBindingErrors(capture);
    }

    private static void AssertNoBindingErrors(BindingTraceCapture capture)
    {
        var errors = capture.Events.Select(x => x.Message).Distinct(StringComparer.Ordinal).ToList();
        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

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

    // A window with the styles an app merges: the theme's for the standard controls and those of Atc.Wpf.Controls.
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

    // A point at a height in a row (0 its top, 1 its bottom), relative to the list.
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