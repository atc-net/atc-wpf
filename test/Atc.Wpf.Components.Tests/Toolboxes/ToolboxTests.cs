namespace Atc.Wpf.Components.Tests.Toolboxes;

/// <summary>
/// <see cref="Toolbox"/> shows its view model's tabs, categories, filter and items named for a screen reader, uses the
/// app's item templates, starts a drag session past the drag distance, and activates an item by a double-click or
/// Enter.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class ToolboxTests
{
    [StaFact]
    public void The_tabs_are_the_view_models_named_by_their_titles()
    {
        var viewModel = NewViewModel();
        using var window = Show(viewModel, out var toolbox);

        var tabs = Tabs(toolbox);
        Assert.Equal(["ToolboxTab_Shapes", "ToolboxTab_Text"], tabs.Select(AutomationProperties.GetAutomationId), StringComparer.Ordinal);
        Assert.Equal(["Shapes", "Text"], tabs.Select(AutomationProperties.GetName), StringComparer.Ordinal);
        Assert.Equal("Shapes", tabs[0].ToolTip);
        Assert.True(tabs[0].IsSelected);
        Assert.Equal("ToolboxTabs", AutomationProperties.GetAutomationId(toolbox.TabStrip));

        tabs[1].IsSelected = true;
        Assert.Equal("Text", viewModel.SelectedTab!.Key);
    }

    [StaFact]
    public void The_rows_are_named_after_their_items_and_look_as_the_app_says()
    {
        var viewModel = NewViewModel();
        using var window = Show(
            viewModel,
            out var toolbox,
            x => x.Resources.Add(new DataTemplateKey(typeof(ToolboxTestItems.ShapeItem)), Template("Shape: {0}")));

        var rows = Rows(toolbox);
        Assert.Equal(["Shape_Square", "Shape_Triangle", "Shape_Circle", "Shape_Arrow"], rows.Select(AutomationProperties.GetAutomationId), StringComparer.Ordinal);
        Assert.Equal("Square", AutomationProperties.GetName(rows[0]));
        Assert.Equal("Square shape", rows[0].ToolTip);
        Assert.Equal("ToolboxItems", AutomationProperties.GetAutomationId(ItemList(toolbox)));
        Assert.Equal("Shapes", AutomationProperties.GetName(ItemList(toolbox)));

        // The round shape has the template of its base type.
        Assert.Contains("Shape: Square", Texts(rows[0]), StringComparer.Ordinal);
        Assert.Contains("Shape: Circle", Texts(rows[2]), StringComparer.Ordinal);

        // An item without a template of its own shows its title.
        viewModel.Open("Text");
        FlyoutWindow.Pump();
        Assert.Contains("Label", Texts(Rows(toolbox)[0]), StringComparer.Ordinal);
    }

    /// <summary>
    /// A view test that lays a toolbox out without a window: the rows are named all the same.
    /// </summary>
    [StaFact]
    public void The_rows_are_named_in_a_toolbox_laid_out_without_a_window()
    {
        var toolbox = new Toolbox { ViewModel = NewViewModel() };

        toolbox.Measure(new Size(300, 600));
        toolbox.Arrange(new Rect(0, 0, 300, 600));
        toolbox.UpdateLayout();

        var list = ItemList(toolbox);
        var ids = Enumerable.Range(0, list.Items.Count)
            .Select(i => list.ItemContainerGenerator.ContainerFromIndex(i))
            .OfType<ListBoxItem>()
            .Select(AutomationProperties.GetAutomationId)
            .ToList();
        Assert.Equal(["Shape_Square", "Shape_Triangle", "Shape_Circle", "Shape_Arrow"], ids, StringComparer.Ordinal);
    }

    [StaFact]
    public void The_category_row_chooses_a_category_and_hides_without_categories()
    {
        var viewModel = NewViewModel();
        var shapes = viewModel.Tabs[0];
        using var window = Show(viewModel, out var toolbox);

        var categories = CategoryRow(toolbox);
        Assert.Equal(Visibility.Visible, categories.Visibility);
        Assert.Equal(ToolboxTab.AllCategoryKey, categories.SelectedKey);

        categories.SelectedKey = "Round";
        FlyoutWindow.Pump();
        Assert.Equal("Round", shapes.SelectedCategoryKey);
        Assert.Equal(["Shape_Circle"], Rows(toolbox).Select(AutomationProperties.GetAutomationId), StringComparer.Ordinal);

        shapes.SelectedCategoryKey = "Straight";
        FlyoutWindow.Pump();
        Assert.Equal("Straight", CategoryRow(toolbox).SelectedKey);

        viewModel.Open("Text");
        FlyoutWindow.Pump();
        Assert.Equal(Visibility.Collapsed, CategoryRow(toolbox).Visibility);
    }

    [StaFact]
    public void A_category_with_a_picture_shows_it_in_the_category_row()
    {
        var flag = CountryFlags.Get("DK")!;
        var viewModel = new ToolboxViewModel();
        viewModel.Show(
        [
            new ToolboxTab(
                "Signals",
                "Signals",
                ShapeIcons.Circle,
                [ToolboxTestItems.Square, ToolboxTestItems.Circle],
                categories: [new ToolboxCategory("Straight", "Danske Statsbaner", image: flag), ToolboxTestItems.Round],
                categoryOf: x => (x as ToolboxTestItems.ShapeItem)?.Kind),
        ]);
        using var window = Show(viewModel, out var toolbox);

        var segment = Find<FrameworkElement>(CategoryRow(toolbox), x => AutomationProperties.GetAutomationId(x) == "ToolboxCategory_Straight").First();
        Assert.Contains(Find<Image>(segment, _ => true), x => ReferenceEquals(x.Source, flag));
    }

    [StaFact]
    public void The_filter_box_filters_every_tab_and_says_when_nothing_matches()
    {
        var viewModel = NewViewModel();
        using var capture = BindingTraceCapture.Start();
        using var window = Show(viewModel, out var toolbox, x => x.FilterToolTip = "Name or id");

        var box = FilterBox(toolbox, "ToolboxFilter");
        Assert.Equal(Atc.Wpf.Resources.Word.Filter, AutomationProperties.GetName(box));
        Assert.Equal("Name or id", box.ToolTip);

        box.Text = "zzz";
        FlyoutWindow.Pump();
        Assert.Equal("zzz", viewModel.Filter);
        Assert.All(viewModel.Tabs, x => Assert.Equal(0, x.ShownCount));
        Assert.Equal(Atc.Wpf.Resources.Miscellaneous.NoMatches, EmptyText(toolbox));

        toolbox.FilterAutomationId = "ShapesFilter";
        FlyoutWindow.Pump();
        Assert.Same(box, FilterBox(toolbox, "ShapesFilter"));

        // The rows come back, and none of the rows thrown away or made anew has a binding error.
        box.Text = string.Empty;
        FlyoutWindow.Pump();
        Assert.Equal(4, Rows(toolbox).Count);
        AssertNoBindingErrors(capture);
    }

    [StaFact]
    public void The_view_model_comes_from_the_property_or_a_toolbox_data_context_and_nothing_else()
    {
        using var capture = BindingTraceCapture.Start();
        using var window = NewWindow();
        var toolbox = new Toolbox { DataContext = "not a toolbox" };
        ((Grid)window.Window.Content).Children.Insert(0, toolbox);
        FlyoutWindow.Pump();

        Assert.Null(toolbox.ShownViewModel);

        var fromContext = NewViewModel();
        toolbox.DataContext = fromContext;
        Assert.Same(fromContext, toolbox.ShownViewModel);

        var own = NewViewModel();
        toolbox.ViewModel = own;
        Assert.Same(own, toolbox.ShownViewModel);

        toolbox.DataContext = "another";
        Assert.Same(own, toolbox.ShownViewModel);

        toolbox.ViewModel = null;
        Assert.Null(toolbox.ShownViewModel);
        FlyoutWindow.Pump();

        AssertNoBindingErrors(capture);
    }

    [StaFact]
    public void A_press_and_a_move_past_the_drag_distance_start_a_session_that_ends_when_nobody_takes_it()
    {
        ToolboxDragSession.Cancel();
        using var window = Show(NewViewModel(), out var toolbox);
        var started = new List<ToolboxItemEventArgs>();
        toolbox.ItemDragStarted += (_, e) => started.Add(e);

        toolbox.Press(ToolboxTestItems.Square, new Point(10, 10));
        Assert.False(toolbox.DragTo(new Point(11, 11)));
        Assert.Null(ToolboxDragSession.Current);

        Assert.True(toolbox.DragTo(new Point(30, 10)));
        Assert.Same(ToolboxTestItems.Square, ToolboxDragSession.Current);
        Assert.Same(ToolboxTestItems.Square, Assert.Single(started).Item);
        Assert.Same(toolbox, started[0].Source);
        Assert.True(toolbox.IsListeningForEnd);

        // One session per press.
        Assert.False(toolbox.DragTo(new Point(60, 10)));

        // The session ends after the place under the pointer has had the release.
        toolbox.EndSession();
        Assert.False(toolbox.IsListeningForEnd);
        Assert.Same(ToolboxTestItems.Square, ToolboxDragSession.Current);
        FlyoutWindow.Pump();
        Assert.Null(ToolboxDragSession.Current);

        // A press on nothing drags nothing.
        toolbox.Press(null, new Point(10, 10));
        Assert.False(toolbox.DragTo(new Point(80, 80)));
    }

    [StaFact]
    public void A_press_on_a_row_presses_its_item()
    {
        ToolboxDragSession.Cancel();
        using var window = Show(NewViewModel(), out var toolbox);
        var row = Rows(toolbox)[1];
        var text = Find<TextBlock>(row, _ => true).First();

        text.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left)
        {
            // The tunnelling event: WPF raises the left-button one on each element from it.
            RoutedEvent = Mouse.PreviewMouseDownEvent,
        });

        Assert.True(toolbox.DragTo(new Point(100_000, 100_000)));
        Assert.Same(ToolboxTestItems.Triangle, ToolboxDragSession.Current);
        ToolboxDragSession.Cancel();
        toolbox.EndSession();
    }

    [StaFact]
    public void Unloading_stops_waiting_for_the_end_of_a_session()
    {
        ToolboxDragSession.Cancel();
        using var window = Show(NewViewModel(), out var toolbox);
        toolbox.Press(ToolboxTestItems.Square, new Point(10, 10));
        Assert.True(toolbox.DragTo(new Point(40, 10)));

        ((Grid)window.Window.Content).Children.Remove(toolbox);
        FlyoutWindow.Pump();

        Assert.False(toolbox.IsListeningForEnd);
        ToolboxDragSession.Cancel();
    }

    [StaFact]
    public void A_double_click_or_Enter_on_a_row_activates_its_item()
    {
        using var window = Show(NewViewModel(), out var toolbox);
        var activated = new List<IToolboxItem>();
        toolbox.ItemActivated += (_, e) => activated.Add(e.Item);
        var rows = Rows(toolbox);

        var click = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left)
        {
            RoutedEvent = Control.MouseDoubleClickEvent,
            Source = Find<TextBlock>(rows[2], _ => true).First(),
        };
        ItemList(toolbox).RaiseEvent(click);
        Assert.True(click.Handled);

        var enter = new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(rows[3])!, 0, Key.Enter)
        {
            RoutedEvent = Keyboard.PreviewKeyDownEvent,
        };
        rows[3].RaiseEvent(enter);
        Assert.True(enter.Handled);

        // Other keys are left to the list.
        var down = new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(rows[3])!, 0, Key.Down)
        {
            RoutedEvent = Keyboard.PreviewKeyDownEvent,
        };
        rows[3].RaiseEvent(down);

        Assert.Equal([ToolboxTestItems.Circle, ToolboxTestItems.Arrow], activated);
    }

    private static void AssertNoBindingErrors(BindingTraceCapture capture)
    {
        var errors = capture.Events.Select(x => x.Message).Distinct(StringComparer.Ordinal).ToList();
        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    private static ToolboxViewModel NewViewModel()
    {
        var viewModel = new ToolboxViewModel();
        viewModel.Show([ToolboxTestItems.ShapesTab(), ToolboxTestItems.TextTab()]);
        return viewModel;
    }

    private static FlyoutWindow Show(
        ToolboxViewModel viewModel,
        out Toolbox toolbox,
        Action<Toolbox>? configure = null)
    {
        var window = NewWindow();
        toolbox = new Toolbox { ViewModel = viewModel };
        configure?.Invoke(toolbox);
        ((Grid)window.Window.Content).Children.Insert(0, toolbox);
        FlyoutWindow.Pump();
        return window;
    }

    /// <summary>
    /// A window with the styles an app merges: the theme's for the standard controls and those of Atc.Wpf.Controls.
    /// </summary>
    private static FlyoutWindow NewWindow()
    {
        var window = FlyoutWindow.Show(width: 400, height: 600);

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

    private static DataTemplate Template(string format)
        => (DataTemplate)XamlReader.Parse(
            "<DataTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">" +
            "<TextBlock Text=\"{Binding Path=Title, StringFormat='" + format + "'}\" />" +
            "</DataTemplate>");

    private static List<TabItem> Tabs(Toolbox toolbox)
        => Enumerable.Range(0, toolbox.TabStrip.Items.Count)
            .Select(i => Assert.IsType<TabItem>(toolbox.TabStrip.ItemContainerGenerator.ContainerFromIndex(i)))
            .ToList();

    private static ListBox ItemList(Toolbox toolbox)
        => Find<ListBox>(toolbox, x => AutomationProperties.GetAutomationId(x) == "ToolboxItems").Single();

    private static List<ListBoxItem> Rows(Toolbox toolbox)
    {
        FlyoutWindow.Pump();
        var list = ItemList(toolbox);
        return Enumerable.Range(0, list.Items.Count)
            .Select(i => Assert.IsType<ListBoxItem>(list.ItemContainerGenerator.ContainerFromItem(list.Items[i])))
            .ToList();
    }

    private static Atc.Wpf.Controls.DataDisplay.Segmented CategoryRow(
        Toolbox toolbox)
        => Find<Atc.Wpf.Controls.DataDisplay.Segmented>(toolbox, x => AutomationProperties.GetAutomationId(x) == "ToolboxCategories").Single();

    private static TextBox FilterBox(
        Toolbox toolbox,
        string automationId)
        => Find<TextBox>(toolbox, x => AutomationProperties.GetAutomationId(x) == automationId).Single();

    private static List<string> Texts(DependencyObject root)
        => Find<TextBlock>(root, _ => true).Select(x => x.Text).ToList();

    private static string? EmptyText(Toolbox toolbox)
    {
        var viewport = Find<ScrollContentPresenter>(ItemList(toolbox), _ => true).First();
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