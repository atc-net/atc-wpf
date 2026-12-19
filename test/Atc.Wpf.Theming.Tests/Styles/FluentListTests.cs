namespace Atc.Wpf.Theming.Tests.Styles;

/// <summary>
/// The lists of the Fluent look: a selected list, list view or tree item has the subtle fill with the 3 px accent
/// pill at its start (on the right, right to left) and corners of 4, a tree item's chevron points to the end and down
/// when open, a data grid has Fluent's column header with a drawn sort arrow and an accent row when selected, a
/// selected tab is a card with rounded top corners, and all of them follow a theme switch and show in high contrast.
/// </summary>
public sealed class FluentListTests
{
    [StaTheory]
    [InlineData("ListBox")]
    [InlineData("ListView")]
    [InlineData("GridView")]
    [InlineData("TreeView")]
    public void A_selected_fluent_list_item_has_the_subtle_fill_and_the_accent_pill_at_its_start(
        string kind)
    {
        var list = List(kind);
        using var host = Show(list);
        var selected = Item(list, 0);
        var other = Item(list, 1);

        var pill = Part<Rectangle>(selected, "Pill");
        Assert.Equal(Visibility.Visible, pill.Visibility);
        Assert.Equal(3, pill.ActualWidth, 1);
        Assert.Equal(16, pill.ActualHeight, 1);
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(pill.Fill));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SubtleFillSecondary"), BrushColor(Part<ClipBorder>(selected, "Background").Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(TextElement.GetForeground(Text(selected))));

        Assert.Equal(Visibility.Collapsed, Part<Rectangle>(other, "Pill").Visibility);
    }

    [StaTheory]
    [InlineData("ListBox")]
    [InlineData("ListView")]
    [InlineData("TreeView")]
    public void A_fluent_list_item_has_corners_of_4(string kind)
    {
        var list = List(kind);
        using var host = Show(list);
        var item = Item(list, 0);

        var corners = (CornerRadius)host.Window.FindResource("AtcApps.Fluent.CornerRadius.Control");
        Assert.Equal(corners, ControlsHelper.GetCornerRadius(item));
        Assert.Equal(corners, Part<ClipBorder>(item, "Background").CornerRadius);
    }

    [StaTheory]
    [InlineData(FlowDirection.LeftToRight)]
    [InlineData(FlowDirection.RightToLeft)]
    public void The_pill_of_a_selected_fluent_list_or_tree_item_is_at_the_items_start(
        FlowDirection flowDirection)
    {
        var listBox = List("ListBox");
        var tree = List("TreeView");
        var panel = new StackPanel { FlowDirection = flowDirection, Children = { listBox, tree } };
        using var host = Show(panel);
        var listItem = Item(listBox, 0);
        var treeItem = Item(tree, 0);

        // Against the left-to-right window: a right-to-left panel mirrors what it draws.
        foreach (var (item, row) in new (Control Item, FrameworkElement Row)[] { (listItem, listItem), (treeItem, Part<Grid>(treeItem, "RootGrid")) })
        {
            var pill = Bounds(Part<Rectangle>(item, "Pill"), host.Window);
            var rowBounds = Bounds(row, host.Window);

            if (flowDirection == FlowDirection.LeftToRight)
            {
                Assert.Equal(rowBounds.Left, pill.Left, 1);
            }
            else
            {
                Assert.Equal(rowBounds.Right, pill.Right, 1);
            }
        }
    }

    [StaTheory]
    [InlineData(FlowDirection.LeftToRight)]
    [InlineData(FlowDirection.RightToLeft)]
    public void A_fluent_tree_chevron_points_to_the_end_when_closed_and_down_when_open(
        FlowDirection flowDirection)
    {
        var closed = new TreeViewItem { Header = "Closed", Items = { new TreeViewItem { Header = "Hidden" } } };
        var open = new TreeViewItem { Header = "Open", IsExpanded = true, Items = { new TreeViewItem { Header = "Shown" } } };
        var tree = new TreeView { Width = 200, FlowDirection = flowDirection, Items = { closed, open } };
        using var host = Show(tree);

        var (closedBack, closedTip) = Chevron(closed, host);

        if (flowDirection == FlowDirection.LeftToRight)
        {
            Assert.True(closedTip.X > closedBack.X + 2, $"The chevron of a closed item points to the right: {closedBack} to {closedTip}");
        }
        else
        {
            Assert.True(closedTip.X < closedBack.X - 2, $"The chevron of a closed item points to the left: {closedBack} to {closedTip}");
        }

        var (openBack, openTip) = Chevron(open, host);
        Assert.True(openTip.Y > openBack.Y + 2, $"The chevron of an open item points down: {openBack} to {openTip}");
    }

    [StaFact]
    public void A_fluent_tree_indents_a_child_item()
    {
        var child = new TreeViewItem { Header = "Child" };
        var parent = new TreeViewItem { Header = "Parent", IsExpanded = true, Items = { child } };
        var tree = new TreeView { Width = 200, Items = { parent } };
        using var host = Show(tree);

        var parentHeader = Bounds(Part<ContentPresenter>(parent, "PART_Header"), host.Window);
        var childHeader = Bounds(Part<ContentPresenter>(child, "PART_Header"), host.Window);
        Assert.True(childHeader.Left > parentHeader.Left + 8, $"The child's header starts at {childHeader.Left}, the parent's at {parentHeader.Left}");

        // The row itself is not indented, so the selection and its pill start at the tree's edge on every level.
        Assert.Equal(Bounds(Part<Grid>(parent, "RootGrid"), host.Window).Left, Bounds(Part<Grid>(child, "RootGrid"), host.Window).Left, 1);
    }

    [StaFact]
    public void A_fluent_data_grid_has_fluents_column_header_and_a_drawn_sort_arrow()
    {
        var grid = Grid();
        grid.Columns[0].SortDirection = System.ComponentModel.ListSortDirection.Ascending;
        using var host = Show(grid);
        var sorted = Header(grid, 0);
        var unsorted = Header(grid, 1);

        Assert.True(sorted.ActualHeight >= 32, $"The column header is {sorted.ActualHeight} high");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrokeSecondary"), BrushColor(sorted.BorderBrush));

        var arrow = Part<System.Windows.Shapes.Path>(sorted, "SortArrow");
        Assert.Equal(Visibility.Visible, arrow.Visibility);
        Assert.Equal(Visibility.Collapsed, Part<System.Windows.Shapes.Path>(unsorted, "SortArrow").Visibility);
    }

    [StaFact]
    public void A_selected_fluent_data_grid_row_has_the_accent_fill_and_the_text_on_accent()
    {
        var grid = Grid();
        using var host = Show(grid);
        var row = Assert.IsType<DataGridRow>(grid.ItemContainerGenerator.ContainerFromIndex(0));
        var cell = Descendants<DataGridCell>(row).First();

        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(Part<Border>(row, "DGR_Border").Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextOnAccentPrimary"), BrushColor(cell.Foreground));
    }

    [StaTheory]
    [InlineData(DataGridSelectionUnit.FullRow)]
    [InlineData(DataGridSelectionUnit.Cell)]
    public void A_fluent_data_grid_filtered_sorted_and_scrolled_logs_no_binding_errors(
        DataGridSelectionUnit selectionUnit)
    {
        using var capture = BindingTraceCapture.Start();
        var items = Enumerable.Range(1, 500)
            .Select(i => new FluentGallery.Holder { Value = $"Item {i}", IsOn = i % 2 == 0 })
            .ToList();
        var grid = Grid();
        grid.Height = 200;
        grid.SelectionUnit = selectionUnit;
        grid.ItemsSource = items;
        using var host = Show(grid);

        // Every cell selected, so the selection triggers run on each row the grid makes or recycles.
        grid.SelectAllCells();
        host.Settle();

        if (selectionUnit == DataGridSelectionUnit.Cell)
        {
            // A grid that selects cells has no selected row, so the selected cell takes the accent itself.
            var cell = Descendants<DataGridCell>(grid).First();
            Assert.True(cell.IsSelected);
            Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(cell.Background));
        }

        var view = CollectionViewSource.GetDefaultView(grid.ItemsSource);
        view.Filter = x => ((FluentGallery.Holder)x).Value?.Contains('1', StringComparison.Ordinal) == true;
        host.Settle();
        grid.ScrollIntoView(grid.Items[^1]);
        host.Settle();
        view.Filter = null;
        view.SortDescriptions.Add(new System.ComponentModel.SortDescription(nameof(FluentGallery.Holder.Value), System.ComponentModel.ListSortDirection.Descending));
        host.Settle();
        grid.Items.Refresh();
        host.Settle();
        grid.ScrollIntoView(grid.Items[0]);
        host.Settle();

        Assert.True(capture.Events.Count == 0, string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));
    }

    [StaFact]
    public void The_header_text_of_a_fluent_grid_view_starts_where_its_cells_text_starts()
    {
        var list = List("GridView");
        using var host = Show(list);
        var header = Descendants<GridViewColumnHeader>(list).First(x => x.Column is not null);
        var cell = Descendants<TextBlock>(Part<GridViewRowPresenter>(Item(list, 1), "PART_RowPresenter")).First();

        var headerText = Descendants<TextBlock>(header).First();
        Assert.Equal(Bounds(cell, host.Window).Left, Bounds(headerText, host.Window).Left, 1);
    }

    [StaFact]
    public void A_selected_fluent_tab_is_a_card_with_rounded_top_corners()
    {
        var tabControl = Tabs();
        using var host = Show(tabControl);
        var selected = (TabItem)tabControl.Items[0]!;
        var other = (TabItem)tabControl.Items[1]!;
        var disabled = (TabItem)tabControl.Items[2]!;

        var border = Part<Border>(selected, "Border");
        Assert.Equal(new CornerRadius(8, 8, 0, 0), border.CornerRadius);
        var content = Part<Border>(tabControl, "ContentPanel");
        Assert.Equal(BrushColor(content.Background), BrushColor(border.Background));
        Assert.Equal(BrushColor(content.BorderBrush), BrushColor(border.BorderBrush));

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(Part<Control>(selected, "ContentSite").Foreground));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), BrushColor(Part<Control>(other, "ContentSite").Foreground));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextDisabled"), BrushColor(Part<Control>(disabled, "ContentSite").Foreground));
        Assert.Equal(Colors.Transparent.A, BrushColor(Part<Border>(other, "Border").Background).A);
    }

    [StaFact]
    public void In_high_contrast_the_fluent_lists_show_their_selection_frames_and_disabled_tabs()
    {
        var listBox = List("ListBox");
        var tree = List("TreeView");
        var grid = Grid();
        grid.Columns[0].SortDirection = System.ComponentModel.ListSortDirection.Ascending;
        var tabControl = Tabs();
        var panel = new StackPanel { Children = { listBox, tree, grid, tabControl } };
        using var host = Show(panel);
        UseHighContrast(host);

        var window = Color(host, "AtcApps.Colors.ThemeBackground");
        var listItem = Item(listBox, 0);
        var treeItem = Item(tree, 0);
        var row = Assert.IsType<DataGridRow>(grid.ItemContainerGenerator.ContainerFromIndex(0));
        var rowFill = Part<Border>(row, "DGR_Border").Background;
        var header = Header(grid, 0);
        var drawn = new (string What, Brush Brush, Brush? Behind)[]
        {
            ("list frame", listBox.BorderBrush, null),
            ("selected list item pill", Part<Rectangle>(listItem, "Pill").Fill, null),
            ("selected list item outline", Part<ClipBorder>(listItem, "Border").BorderBrush, null),
            ("selected tree item pill", Part<Rectangle>(treeItem, "Pill").Fill, null),
            ("selected tree item outline", Part<ClipBorder>(treeItem, "Border").BorderBrush, null),
            ("tree chevron", Part<System.Windows.Shapes.Path>(Part<ToggleButton>(Item(tree, 1), "Expander"), "ExpandPath").Stroke, null),
            ("data grid header line", header.BorderBrush, null),
            ("data grid sort arrow", Part<System.Windows.Shapes.Path>(header, "SortArrow").Stroke, null),
            ("selected data grid row", rowFill, null),
            ("selected data grid cell text", Descendants<DataGridCell>(row).First().Foreground, rowFill),
            ("disabled tab", Part<Control>((TabItem)tabControl.Items[2]!, "ContentSite").Foreground, null),
            ("selected tab frame", Part<Border>((TabItem)tabControl.Items[0]!, "Border").BorderBrush, null),
        };

        var invisible = drawn
            .Where(x => x.Brush is not SolidColorBrush { Color: var color } ||
                        color.A == 0 ||
                        SameColor(color, x.Behind is null ? window : BrushColor(x.Behind)))
            .Select(x => x.What)
            .ToList();
        Assert.True(invisible.Count == 0, "Drawn in the color behind it: " + string.Join(", ", invisible));
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_list_box()
    {
        var list = List("ListBox");
        using var host = Show(list);
        var light = BrushColor(Part<ClipBorder>(Item(list, 0), "Background").Background);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(Part<ClipBorder>(Item(list, 0), "Background").Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SubtleFillSecondary"), dark);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_list_view()
    {
        var list = List("GridView");
        using var host = Show(list);
        var light = BrushColor(Part<ClipBorder>(Item(list, 0), "Background").Background);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(Part<ClipBorder>(Item(list, 0), "Background").Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SubtleFillSecondary"), dark);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_tree_view()
    {
        var list = List("TreeView");
        using var host = Show(list);
        var light = BrushColor(Part<ClipBorder>(Item(list, 0), "Background").Background);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(Part<ClipBorder>(Item(list, 0), "Background").Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SubtleFillSecondary"), dark);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_data_grid()
    {
        var grid = Grid();
        using var host = Show(grid);
        var light = BrushColor(Header(grid, 0).BorderBrush);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(Header(grid, 0).BorderBrush);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrokeSecondary"), dark);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_tab_control()
    {
        var tabControl = Tabs();
        using var host = Show(tabControl);
        var other = (TabItem)tabControl.Items[1]!;
        var light = BrushColor(Part<Control>(other, "ContentSite").Foreground);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(Part<Control>(other, "ContentSite").Foreground);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), dark);
    }

    private static ItemsControl List(string kind)
    {
        switch (kind)
        {
            case "ListBox":
                return new ListBox { Width = 200, Items = { "One", "Two" }, SelectedIndex = 0 };
            case "ListView":
                return new ListView { Width = 200, Items = { "One", "Two" }, SelectedIndex = 0 };
            case "GridView":
                var view = new GridView();
                view.Columns.Add(new GridViewColumn { Header = "Name", DisplayMemberBinding = new Binding(nameof(FluentGallery.Holder.Value)), Width = 120 });
                return new ListView
                {
                    Width = 200,
                    View = view,
                    ItemsSource = new[] { new FluentGallery.Holder { Value = "One" }, new FluentGallery.Holder { Value = "Two" } },
                    SelectedIndex = 0,
                };
            default:
                return new TreeView
                {
                    Width = 200,
                    Items =
                    {
                        new TreeViewItem { Header = "One", IsSelected = true },
                        new TreeViewItem { Header = "Two", Items = { new TreeViewItem { Header = "Hidden" } } },
                    },
                };
        }
    }

    private static DataGrid Grid()
        => new()
        {
            Width = 300,
            AutoGenerateColumns = false,
            Columns =
            {
                new DataGridTextColumn { Header = "Name", Binding = new Binding(nameof(FluentGallery.Holder.Value)) },
                new DataGridCheckBoxColumn { Header = "On", Binding = new Binding(nameof(FluentGallery.Holder.IsOn)) },
            },
            ItemsSource = new[] { new FluentGallery.Holder { Value = "One", IsOn = true }, new FluentGallery.Holder { Value = "Two" } },
            SelectedIndex = 0,
        };

    private static TabControl Tabs()
        => new()
        {
            Width = 300,
            Height = 90,
            Items =
            {
                new TabItem { Header = "First", Content = new TextBlock { Text = "Content" } },
                new TabItem { Header = "Second" },
                new TabItem { Header = "Disabled", IsEnabled = false },
            },
        };

    private static Control Item(
        ItemsControl list,
        int index)
        => Assert.IsType<Control>(list.ItemContainerGenerator.ContainerFromIndex(index), exactMatch: false);

    private static FrameworkElement Text(Control item)
        => item is TreeViewItem
            ? Part<ContentPresenter>(item, "PART_Header")
            : item is ListViewItem && GridView.GetColumnCollection(item) is not null
                ? Part<GridViewRowPresenter>(item, "PART_RowPresenter")
                : Part<ContentPresenter>(item, "PART_ContentPresenter");

    private static DataGridColumnHeader Header(
        DataGrid grid,
        int index)
        => Descendants<DataGridColumnHeader>(grid).First(x => x.Column == grid.Columns[index]);

    private static (Point Back, Point Tip) Chevron(
        TreeViewItem item,
        OffScreenHost host)
    {
        var path = Part<System.Windows.Shapes.Path>(Part<ToggleButton>(item, "Expander"), "ExpandPath");
        var bounds = path.Data.Bounds;
        var toWindow = path.TransformToAncestor(host.Window);
        return (
            toWindow.Transform(new Point(bounds.Left, bounds.Top + (bounds.Height / 2))),
            toWindow.Transform(new Point(bounds.Right, bounds.Top + (bounds.Height / 2))));
    }

    private static Rect Bounds(
        FrameworkElement element,
        Visual ancestor)
        => element.TransformToAncestor(ancestor).TransformBounds(new Rect(element.RenderSize));

    private static IEnumerable<T> Descendants<T>(DependencyObject root)
        where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T match)
            {
                yield return match;
            }

            foreach (var descendant in Descendants<T>(child))
            {
                yield return descendant;
            }
        }
    }

    private static OffScreenHost Show(FrameworkElement view)
    {
        // At the top left, so each control has its own size instead of the window's.
        view.HorizontalAlignment = HorizontalAlignment.Left;
        view.VerticalAlignment = VerticalAlignment.Top;

        return OffScreenHost.Show(
            view,
            new OffScreenHostOptions
            {
                Look = AtcLook.Fluent,
                Width = 400,
                Height = 600,
            });
    }

    private static void UseHighContrast(OffScreenHost host)
    {
        var theme = RuntimeThemeGenerator.Current.GenerateRuntimeLibraryTheme(
            "Light",
            Colors.Orange,
            isHighContrast: true,
            new AtcAppsLibraryThemeProvider(registerAtThemeManager: false));
        host.Window.Resources.MergedDictionaries.Add(theme!.Resources);
        host.Settle();
    }

    private static T Part<T>(
        Control control,
        string name)
        where T : class
    {
        control.ApplyTemplate();
        return Assert.IsType<T>(control.Template.FindName(name, control), exactMatch: false);
    }

    private static Color Color(
        OffScreenHost host,
        string key)
        => (Color)host.Window.FindResource(key);

    private static Color BrushColor(Brush brush)
        => Assert.IsType<SolidColorBrush>(brush, exactMatch: false).Color;

    private static bool SameColor(
        Color color,
        Color other)
        => color.R == other.R && color.G == other.G && color.B == other.B;
}