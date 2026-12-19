namespace Atc.Wpf.Theming.Tests.Styles;

/// <summary>
/// The size of the text in the Fluent look's lists, trees, grids, group boxes, expanders, tabs and labels: Fluent's
/// content size (14) in a window whose size nobody set, such as a plain <see cref="Window"/>; the size an app gives the
/// window, a panel above or the control itself wins as it did before. The Classic look keeps the window's size.
/// </summary>
public sealed class FluentContentFontSizeTests
{
    private const double OwnSize = 18;

    public static TheoryData<string> Containers
        => new()
        {
            "ListBox",
            "ListView",
            "TreeView",
            "DataGrid",
            "DataGridHeader",
            "GroupBox",
            "Expander",
            "ExpanderHeader",
            "TabControl",
            "Label",
        };

    [StaTheory]
    [MemberData(nameof(Containers))]
    public void In_a_plain_window_the_text_of_a_fluent_container_has_the_content_size(
        string kind)
    {
        var (view, text) = Create(kind);
        using var capture = BindingTraceCapture.Start();
        using var host = OffScreenHost.Show(view, new OffScreenHostOptions { Look = AtcLook.Fluent });

        Assert.Equal(SystemFonts.MessageFontSize, host.Window.FontSize);
        Assert.Equal(14d, (double)host.Window.FindResource("AtcApps.Font.Size.Content"));
        Assert.Equal(14d, Text(host.Window, text).FontSize);
        capture.ThrowIfAny();
    }

    [StaTheory]
    [MemberData(nameof(Containers))]
    public void A_size_the_app_gives_the_window_reaches_the_text_of_a_fluent_container(
        string kind)
    {
        var (view, text) = Create(kind);
        using var capture = BindingTraceCapture.Start();
        using var host = OffScreenHost.Show(view, new OffScreenHostOptions { Look = AtcLook.Fluent });

        host.Window.FontSize = OwnSize;
        host.Settle();
        Assert.Equal(OwnSize, Text(host.Window, text).FontSize);

        host.Window.ClearValue(Control.FontSizeProperty);
        host.Settle();
        Assert.Equal(14d, Text(host.Window, text).FontSize);
        capture.ThrowIfAny();
    }

    [StaTheory]
    [MemberData(nameof(Containers))]
    public void A_size_the_app_gives_a_panel_above_reaches_the_text_of_a_fluent_container(
        string kind)
    {
        var (view, text) = Create(kind);
        var panel = new StackPanel { Children = { view } };
        TextElement.SetFontSize(panel, OwnSize);
        using var host = OffScreenHost.Show(panel, new OffScreenHostOptions { Look = AtcLook.Fluent });

        Assert.Equal(OwnSize, Text(host.Window, text).FontSize);
    }

    [StaTheory]
    [MemberData(nameof(Containers))]
    public void A_size_the_app_gives_a_fluent_container_wins(string kind)
    {
        var (view, text) = Create(kind);
        view.SetValue(TextElement.FontSizeProperty, OwnSize);
        using var host = OffScreenHost.Show(view, new OffScreenHostOptions { Look = AtcLook.Fluent });

        Assert.Equal(OwnSize, Text(host.Window, text).FontSize);
    }

    [StaTheory]
    [MemberData(nameof(Containers))]
    public void In_a_plain_window_the_text_of_a_classic_container_keeps_the_window_size(
        string kind)
    {
        var (view, text) = Create(kind);
        using var host = OffScreenHost.Show(view, new OffScreenHostOptions { Look = AtcLook.Classic });

        Assert.Equal(SystemFonts.MessageFontSize, Text(host.Window, text).FontSize);

        host.Window.FontSize = OwnSize;
        host.Settle();
        Assert.Equal(OwnSize, Text(host.Window, text).FontSize);
    }

    [StaFact]
    public void A_fluent_status_bar_and_tooltip_keep_their_own_size_in_a_plain_window()
    {
        var statusBar = new StatusBar { Items = { new StatusBarItem { Content = "Ready" } } };
        using var host = OffScreenHost.Show(statusBar, new OffScreenHostOptions { Look = AtcLook.Fluent });

        Assert.Equal(12d, (double)host.Window.FindResource("AtcApps.Font.Size.StatusBar"));
        Assert.Equal(12d, Text(host.Window, "Ready").FontSize);

        // A tooltip is a window of its own, which takes its size from its style.
        var toolTipStyle = (Style)host.Window.FindResource(typeof(ToolTip));
        var fontSize = Setters(toolTipStyle).First(setter => setter.Property == Control.FontSizeProperty);
        Assert.Equal("AtcApps.Font.Size.ToolTip", Assert.IsType<DynamicResourceExtension>(fontSize.Value).ResourceKey);
        Assert.Equal(12d, (double)host.Window.FindResource("AtcApps.Font.Size.ToolTip"));
    }

    private static (FrameworkElement View, string Text) Create(string kind)
        => kind switch
        {
            "ListBox" => (new ListBox { Items = { "One", "Two" } }, "One"),
            "ListView" => (ListView(), "One"),
            "TreeView" => (new TreeView { Items = { new TreeViewItem { Header = "Parent", IsExpanded = true, Items = { new TreeViewItem { Header = "Child" } } } } }, "Child"),
            "DataGrid" => (Grid(), "One"),
            "DataGridHeader" => (Grid(), "Name"),
            "GroupBox" => (new GroupBox { Header = "Group", Content = new TextBlock { Text = "Content" } }, "Content"),
            "Expander" => (new Expander { Header = "Header", IsExpanded = true, Content = new TextBlock { Text = "Content" } }, "Content"),
            "ExpanderHeader" => (new Expander { Header = "Header", IsExpanded = true, Content = new TextBlock { Text = "Content" } }, "Header"),
            "TabControl" => (new TabControl { Items = { new TabItem { Header = "First", Content = new TextBlock { Text = "Content" } } } }, "Content"),
            "Label" => (new Label { Content = "Label" }, "Label"),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, message: null),
        };

    private static ListView ListView()
    {
        var view = new GridView();
        view.Columns.Add(new GridViewColumn { Header = "Name", DisplayMemberBinding = new Binding(nameof(FluentGallery.Holder.Value)), Width = 120 });
        return new ListView
        {
            View = view,
            ItemsSource = new[] { new FluentGallery.Holder { Value = "One" }, new FluentGallery.Holder { Value = "Two" } },
        };
    }

    private static DataGrid Grid()
        => new()
        {
            AutoGenerateColumns = false,
            Columns = { new DataGridTextColumn { Header = "Name", Binding = new Binding(nameof(FluentGallery.Holder.Value)) } },
            ItemsSource = new[] { new FluentGallery.Holder { Value = "One" }, new FluentGallery.Holder { Value = "Two" } },
        };

    private static IEnumerable<Setter> Setters(Style style)
    {
        for (var current = style; current is not null; current = current.BasedOn)
        {
            foreach (var setter in current.Setters.OfType<Setter>())
            {
                yield return setter;
            }
        }
    }

    private static TextBlock Text(
        DependencyObject root,
        string text)
        => FindText(root, text) ?? throw new InvalidOperationException($"No text '{text}' is shown.");

    private static TextBlock? FindText(
        DependencyObject parent,
        string text)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is TextBlock block && string.Equals(block.Text, text, StringComparison.Ordinal))
            {
                return block;
            }

            if (FindText(child, text) is { } found)
            {
                return found;
            }
        }

        return null;
    }
}