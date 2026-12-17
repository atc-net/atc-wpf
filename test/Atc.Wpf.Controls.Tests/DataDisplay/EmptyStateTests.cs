namespace Atc.Wpf.Controls.Tests.DataDisplay;

public sealed class EmptyStateTests
{
    private const string Nothing = "No items";
    private const string NothingMatches = "Nothing matches";

    [StaFact]
    public void An_empty_list_shows_the_content_and_hides_it_while_it_has_items()
    {
        var items = new ObservableCollection<string>();
        var list = CreateList(items);
        var window = Host(list);

        try
        {
            Assert.Equal(Nothing, ShownText(list));
            Assert.True(EmptyState.GetIsEmpty(list));

            items.Add("A");
            ThemedHost.Pump();
            Assert.Null(Shown(list));
            Assert.False(EmptyState.GetIsEmpty(list));

            items.Clear();
            ThemedHost.Pump();
            Assert.Equal(Nothing, ShownText(list));
            Assert.True(EmptyState.GetIsEmpty(list));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_default_data_grid_counts_its_new_item_row_as_empty_and_keeps_its_column_headers_visible()
    {
        var grid = new DataGrid
        {
            AutoGenerateColumns = false,
            ItemsSource = new ObservableCollection<Camera>(),
        };
        grid.Columns.Add(new DataGridTextColumn { Header = "Name", Binding = new Binding(nameof(Camera.Name)) });
        EmptyState.SetContent(grid, Nothing);
        var window = Host(grid);

        try
        {
            // The new-item row is in Items.
            Assert.True(grid.CanUserAddRows);
            Assert.Same(CollectionView.NewItemPlaceholder, Assert.Single(grid.Items.Cast<object>()));

            Assert.Equal(Nothing, ShownText(grid));
            var viewport = Assert.IsType<ScrollContentPresenter>(Tracker(grid).Adorner!.AdornedElement);
            var headers = Find<DataGridColumnHeadersPresenter>(grid);
            var headersBottom = headers.TranslatePoint(new Point(0, headers.ActualHeight), grid).Y;
            var viewportTop = viewport.TranslatePoint(default, grid).Y;
            Assert.True(headers.ActualHeight > 0);
            Assert.True(viewportTop >= headersBottom - 0.5, $"viewport {viewportTop}, headers end {headersBottom}");
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_filter_that_hides_every_item_shows_the_filtered_content_and_clearing_it_shows_the_items()
    {
        var items = new ObservableCollection<string> { "A", "B" };
        var list = CreateList(items);
        EmptyState.SetFilteredContent(list, NothingMatches);
        var view = CollectionViewSource.GetDefaultView(items);
        var window = Host(list);

        try
        {
            Assert.Null(Shown(list));

            view.Filter = _ => false;
            ThemedHost.Pump();
            Assert.Equal(NothingMatches, ShownText(list));
            Assert.True(EmptyState.GetIsEmpty(list));

            view.Filter = null;
            ThemedHost.Pump();
            Assert.Null(Shown(list));
            Assert.False(EmptyState.GetIsEmpty(list));
        }
        finally
        {
            view.Filter = null;
            window.Close();
        }
    }

    [StaFact]
    public void Items_added_and_removed_behind_a_filter_switch_between_the_two_contents()
    {
        var items = new ObservableCollection<string>();
        var list = CreateList(items);
        EmptyState.SetFilteredContent(list, NothingMatches);
        var view = CollectionViewSource.GetDefaultView(items);
        view.Filter = x => string.Equals((string)x, "match", StringComparison.Ordinal);
        var window = Host(list);

        try
        {
            Assert.Equal(Nothing, ShownText(list));

            // The view raises nothing for an item it hides: the source is followed too.
            items.Add("other");
            ThemedHost.Pump();
            Assert.Equal(NothingMatches, ShownText(list));

            items.RemoveAt(0);
            ThemedHost.Pump();
            Assert.Equal(Nothing, ShownText(list));

            items.Add("match");
            ThemedHost.Pump();
            Assert.Null(Shown(list));
        }
        finally
        {
            view.Filter = null;
            window.Close();
        }
    }

    [StaFact]
    public void Without_filtered_content_the_content_is_shown_for_a_filter_too()
    {
        var items = new ObservableCollection<string> { "A" };
        var list = CreateList(items);
        var view = CollectionViewSource.GetDefaultView(items);
        view.Filter = _ => false;
        var window = Host(list);

        try
        {
            Assert.Equal(Nothing, ShownText(list));
            Assert.Equal(EmptyStateKind.Filtered, Tracker(list).Kind);
        }
        finally
        {
            view.Filter = null;
            window.Close();
        }
    }

    [StaFact]
    public void A_new_items_source_is_followed_and_the_old_one_is_let_go()
    {
        var first = new ObservableCollection<string>();
        var full = new ObservableCollection<string> { "A" };
        var second = new ObservableCollection<string>();
        var list = CreateList(first);
        var window = Host(list);

        try
        {
            Assert.Equal(Nothing, ShownText(list));

            list.ItemsSource = full;
            ThemedHost.Pump();
            Assert.Null(Shown(list));

            list.ItemsSource = second;
            ThemedHost.Pump();
            Assert.Equal(Nothing, ShownText(list));

            first.Add("Not shown");
            ThemedHost.Pump();
            Assert.Equal(Nothing, ShownText(list));

            second.Add("B");
            ThemedHost.Pump();
            Assert.Null(Shown(list));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_new_template_moves_an_element_content_to_the_new_viewport()
    {
        var message = new EmptyStateMessage { Title = "No cameras yet" };
        var list = CreateList(new ObservableCollection<string>());
        EmptyState.SetContent(list, message);
        var window = Host(list);

        try
        {
            var before = Tracker(list).Adorner!.AdornedElement;
            Assert.Same(message, Shown(list));

            list.Template = (ControlTemplate)XamlReader.Parse(
                """
                <ControlTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" TargetType="ListBox">
                    <Border Background="White"><ScrollViewer><ItemsPresenter /></ScrollViewer></Border>
                </ControlTemplate>
                """);
            ThemedHost.Pump();

            var after = Tracker(list).Adorner!.AdornedElement;
            Assert.NotSame(before, after);
            Assert.True(after.IsDescendantOf(list));
            Assert.Same(message, Shown(list));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Collapsing_the_list_or_its_parent_hides_the_content()
    {
        var list = CreateList(new ObservableCollection<string>());
        var parent = new Grid { Children = { list } };
        var window = Host(parent);

        try
        {
            var adorner = Tracker(list).Adorner!;
            Assert.Equal(Visibility.Visible, adorner.Visibility);

            list.Visibility = Visibility.Collapsed;
            Assert.Equal(Visibility.Collapsed, adorner.Visibility);
            list.Visibility = Visibility.Visible;
            Assert.Equal(Visibility.Visible, adorner.Visibility);

            parent.Visibility = Visibility.Hidden;
            Assert.Equal(Visibility.Collapsed, adorner.Visibility);
            parent.Visibility = Visibility.Visible;
            Assert.Equal(Visibility.Visible, adorner.Visibility);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_content_follows_the_lists_flow_direction_language_and_data_context()
    {
        var context = new MessageContext();
        var message = new EmptyStateMessage { CommandText = "Add" };
        _ = message.SetBinding(EmptyStateMessage.CommandProperty, new Binding(nameof(MessageContext.AddCommand)));
        var list = CreateList(new ObservableCollection<string>());
        list.FlowDirection = FlowDirection.RightToLeft;
        list.Language = XmlLanguage.GetLanguage("da-DK");
        list.DataContext = context;
        EmptyState.SetContent(list, message);
        var window = Host(list);

        try
        {
            var adorner = Tracker(list).Adorner!;
            Assert.Equal(FlowDirection.RightToLeft, adorner.FlowDirection);
            Assert.Equal(FlowDirection.RightToLeft, message.FlowDirection);
            Assert.Equal(XmlLanguage.GetLanguage("da-DK"), message.Language);
            Assert.Same(context, message.DataContext);
            Assert.Same(context.AddCommand, message.Command);

            var other = new MessageContext();
            list.DataContext = other;
            Assert.Same(other.AddCommand, message.Command);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void A_click_on_the_text_goes_to_the_list_and_the_button_of_a_message_takes_its_click(
        AtcLook look)
    {
        var list = CreateList(new ObservableCollection<string>());
        var window = Host(list, look);

        try
        {
            var viewport = (FrameworkElement)Tracker(list).Adorner!.AdornedElement;
            var centre = viewport.TranslatePoint(new Point(viewport.ActualWidth / 2, viewport.ActualHeight / 2), window);
            var text = (TextBlock)Shown(list)!;
            Assert.True(text.ActualWidth > 0);

            // What the mouse hits: input hit testing leaves out what is not hit-test visible.
            var hit = window.InputHitTest(centre) as DependencyObject;
            Assert.NotNull(hit);
            Assert.True(hit.IsDescendantOf(list), $"hit {hit.GetType().Name}");

            var message = new EmptyStateMessage { Title = "No cameras yet", CommandText = "Add", Command = new MessageContext().AddCommand };
            EmptyState.SetContent(list, message);
            ThemedHost.Pump();

            var button = ThemedHost.Part<Button>(message, "PART_Button");
            Assert.Equal(Visibility.Visible, button.Visibility);
            var title = ThemedHost.Part<TextBlock>(message, "PART_Title");

            var onButton = button.TranslatePoint(new Point(button.ActualWidth / 2, button.ActualHeight / 2), window);
            var buttonHit = window.InputHitTest(onButton) as DependencyObject;
            Assert.NotNull(buttonHit);
            Assert.True(buttonHit.IsDescendantOf(button));

            var onTitle = title.TranslatePoint(new Point(title.ActualWidth / 2, title.ActualHeight / 2), window);
            var titleHit = window.InputHitTest(onTitle) as DependencyObject;
            Assert.NotNull(titleHit);
            Assert.True(titleHit.IsDescendantOf(list), $"hit {titleHit.GetType().Name}");
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_list_taken_out_and_put_back_shows_the_content_again()
    {
        var list = CreateList(new ObservableCollection<string>());
        var panel = new Grid { Children = { list } };
        var window = Host(panel);

        try
        {
            Assert.NotNull(Tracker(list).Adorner);

            panel.Children.Remove(list);
            ThemedHost.Pump();
            Assert.Null(Tracker(list).Adorner);

            panel.Children.Add(list);
            ThemedHost.Pump();
            Assert.Equal(Nothing, ShownText(list));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void An_element_given_to_two_lists_is_shown_in_the_first_only()
    {
        var message = new EmptyStateMessage { Title = "Shared" };
        var first = CreateList(new ObservableCollection<string>());
        var second = CreateList(new ObservableCollection<string>());
        EmptyState.SetContent(first, message);
        EmptyState.SetContent(second, message);
        var panel = new UniformGrid { Rows = 2, Children = { first, second } };
        var window = Host(panel);

        try
        {
            Assert.Same(message, Shown(first));
            Assert.Null(Shown(second));
            Assert.True(EmptyState.GetIsEmpty(second));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void New_text_is_shown_at_once_and_no_content_stops_following_the_list()
    {
        var list = CreateList(new ObservableCollection<string>());
        var window = Host(list);

        try
        {
            EmptyState.SetContent(list, "Ingen elementer");
            Assert.Equal("Ingen elementer", ShownText(list));
            var adorner = Tracker(list).Adorner!;

            EmptyState.SetContent(list, value: null);
            Assert.Null(EmptyState.GetTracker(list));
            Assert.False(EmptyState.GetIsEmpty(list));
            Assert.Null(VisualTreeHelper.GetParent(adorner));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_data_table_filtered_by_the_data_grid_filter_shows_the_filtered_content()
    {
        using var table = new DataTable("Cameras");
        table.Columns.Add("Name", typeof(string));
        table.Rows.Add("Front door");
        table.Rows.Add("Garage");
        var grid = CreateGrid(table.DefaultView);
        DataGridFilter.SetSearchDelay(grid, TimeSpan.Zero);
        DataGridFilter.SetIsEnabled(grid, value: true);
        var window = Host(grid);

        try
        {
            Assert.Null(Shown(grid));

            DataGridFilter.SetSearchText(grid, "zzz");
            ThemedHost.Pump();
            Assert.Equal(NothingMatches, ShownText(grid));

            DataGridFilter.SetSearchText(grid, string.Empty);
            ThemedHost.Pump();
            Assert.Null(Shown(grid));

            table.Rows.Clear();
            ThemedHost.Pump();
            Assert.Equal(Nothing, ShownText(grid));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_row_added_to_a_table_its_row_filter_hides_switches_to_the_filtered_content()
    {
        using var table = new DataTable("Cameras");
        table.Columns.Add("Name", typeof(string));
        using var view = new DataView(table) { RowFilter = "Name = 'match'" };
        var grid = CreateGrid(view);
        var window = Host(grid);

        try
        {
            Assert.Equal(Nothing, ShownText(grid));

            table.Rows.Add("other");
            ThemedHost.Pump();
            Assert.Equal(NothingMatches, ShownText(grid));

            table.Rows[0].Delete();
            ThemedHost.Pump();
            Assert.Equal(Nothing, ShownText(grid));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_combo_box_gets_no_content_over_its_box_but_keeps_is_empty()
    {
        var items = new ObservableCollection<string>();
        var comboBox = new ComboBox { ItemsSource = items, VerticalAlignment = VerticalAlignment.Top };
        EmptyState.SetContent(comboBox, Nothing);
        var window = Host(comboBox);

        try
        {
            Assert.Null(Tracker(comboBox).Adorner);
            Assert.True(EmptyState.GetIsEmpty(comboBox));

            items.Add("A");
            Assert.False(EmptyState.GetIsEmpty(comboBox));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void The_list_is_collected_while_its_source_lives_on()
    {
        var source = new ObservableCollection<string>();
        var reference = ShowAndCloseList(source);

        Assert.True(ControlLeakProbe.IsCollected(reference));
        source.Add("After");
        GC.KeepAlive(source);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void The_message_hides_the_parts_it_has_nothing_for(AtcLook look)
    {
        var message = new EmptyStateMessage { Title = "No cameras yet" };
        var window = Host(message, look);

        try
        {
            Assert.Equal(Visibility.Collapsed, ThemedHost.Part<Viewbox>(message, "PART_IconBox").Visibility);
            Assert.Equal(Visibility.Visible, ThemedHost.Part<TextBlock>(message, "PART_Title").Visibility);
            Assert.Equal(Visibility.Collapsed, ThemedHost.Part<TextBlock>(message, "PART_Description").Visibility);
            Assert.Equal(Visibility.Collapsed, ThemedHost.Part<Button>(message, "PART_Button").Visibility);

            message.CommandText = "Add";
            Assert.Equal(Visibility.Collapsed, ThemedHost.Part<Button>(message, "PART_Button").Visibility);

            message.Command = new MessageContext().AddCommand;
            message.Icon = Geometry.Parse("M0,0 L10,10");
            message.Description = "Add a camera to see it here.";
            Assert.Equal(Visibility.Visible, ThemedHost.Part<Button>(message, "PART_Button").Visibility);
            Assert.Equal(Visibility.Visible, ThemedHost.Part<Viewbox>(message, "PART_IconBox").Visibility);
            Assert.Equal(Visibility.Visible, ThemedHost.Part<TextBlock>(message, "PART_Description").Visibility);
        }
        finally
        {
            window.Close();
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference ShowAndCloseList(
        ObservableCollection<string> source)
    {
        var list = CreateList(source);
        var window = Host(list);
        Assert.Equal(Nothing, ShownText(list));
        window.Close();
        window.Content = null;
        ThemedHost.Pump();
        return new WeakReference(list);
    }

    private static ListBox CreateList(ObservableCollection<string> items)
    {
        var list = new ListBox { ItemsSource = items };
        EmptyState.SetContent(list, Nothing);
        return list;
    }

    private static DataGrid CreateGrid(DataView view)
    {
        var grid = new DataGrid
        {
            AutoGenerateColumns = false,
            CanUserAddRows = false,
            ItemsSource = view,
        };
        grid.Columns.Add(new DataGridTextColumn { Header = "Name", Binding = new Binding("Name") });
        EmptyState.SetContent(grid, Nothing);
        EmptyState.SetFilteredContent(grid, NothingMatches);
        return grid;
    }

    private static Window Host(FrameworkElement content)
        => Host(content, AtcLook.Classic);

    private static Window Host(
        FrameworkElement content,
        AtcLook look)
        => ThemedHost.Show(
            content,
            ThemedHost.InLook("DataDisplay/EmptyStateMessage.xaml", look),
            (typeof(EmptyStateMessage), "AtcApps.Styles.EmptyStateMessage"));

    private static EmptyStateTracker Tracker(ItemsControl control)
        => Assert.IsType<EmptyStateTracker>(EmptyState.GetTracker(control));

    private static object? Shown(ItemsControl control)
        => Tracker(control).Adorner?.Presenter.Content;

    private static string? ShownText(ItemsControl control)
        => (Shown(control) as TextBlock)?.Text;

    private static T Find<T>(DependencyObject root)
        where T : DependencyObject
    {
        var queue = new Queue<DependencyObject>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (current is T found)
            {
                return found;
            }

            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(current); i++)
            {
                queue.Enqueue(VisualTreeHelper.GetChild(current, i));
            }
        }

        throw new InvalidOperationException($"No {typeof(T).Name}.");
    }

    private sealed class Camera
    {
        public string Name { get; set; } = string.Empty;
    }

    private sealed class MessageContext
    {
        public MessageContext()
            => AddCommand = new Atc.XamlToolkit.Command.RelayCommand(() => { Runs += 1; });

        public ICommand AddCommand { get; }

        public int Runs { get; private set; }
    }
}