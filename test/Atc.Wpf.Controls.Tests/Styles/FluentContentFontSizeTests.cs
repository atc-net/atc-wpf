namespace Atc.Wpf.Controls.Tests.Styles;

/// <summary>
/// The size of the text in Atc's own Fluent containers whose Classic look sets no size of its own (group box expander,
/// divider, dock panel, the busy overlay's message, card, card selector, timeline and carousel): Fluent's content size
/// (14) in a window whose size
/// nobody set, such as a plain <see cref="Window"/>; the size an app gives the window or the control wins. The Classic
/// look keeps the window's size.
/// </summary>
public sealed class FluentContentFontSizeTests
{
    private const double OwnSize = 18;

    public static TheoryData<string> Containers
        => new()
        {
            "GroupBoxExpanderHeader",
            "GroupBoxExpanderContent",
            "Divider",
            "DockPaneHeader",
            "DockPaneContent",
            "DockRegionContent",
            "BusyOverlayMessage",
            "Card",
            "CardSelector",
            "Timeline",
            "Carousel",
        };

    [StaTheory]
    [MemberData(nameof(Containers))]
    public void In_a_plain_window_the_text_of_a_fluent_container_has_the_content_size(
        string kind)
    {
        var (view, text) = Create(kind);
        using var capture = BindingTraceCapture.Start();
        using var host = FluentHost.Show(view);

        Assert.Equal(SystemFonts.MessageFontSize, host.Window.FontSize);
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
        using var host = FluentHost.Show(view);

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
    public void A_size_the_app_gives_a_fluent_container_wins(string kind)
    {
        var (view, text) = Create(kind);
        view.SetValue(TextElement.FontSizeProperty, OwnSize);
        using var host = FluentHost.Show(view);

        Assert.Equal(OwnSize, Text(host.Window, text).FontSize);
    }

    [StaTheory]
    [MemberData(nameof(Containers))]
    public void In_a_plain_window_the_text_of_a_classic_container_keeps_the_window_size(
        string kind)
    {
        var (view, text) = Create(kind);
        using var host = FluentHost.Show(view, AtcLook.Classic);

        Assert.Equal(SystemFonts.MessageFontSize, Text(host.Window, text).FontSize);
    }

    [StaFact]
    public void The_content_a_fluent_busy_overlay_wraps_keeps_the_size_from_above()
    {
        var (view, _) = Create("BusyOverlayMessage");
        using var host = FluentHost.Show(view);

        Assert.Equal(SystemFonts.MessageFontSize, Text(host.Window, "Content").FontSize);
    }

    private static (FrameworkElement View, string Text) Create(string kind)
        => kind switch
        {
            "GroupBoxExpanderHeader" => (new GroupBoxExpander { Header = "Group", Content = "Body", Width = 240 }, "Group"),
            "GroupBoxExpanderContent" => (new GroupBoxExpander { Header = "Group", Content = "Body", Width = 240 }, "Body"),
            "Divider" => (new Divider { Content = "Section", Width = 300 }, "Section"),
            "DockPaneHeader" => (Docked(), "Output"),
            "DockPaneContent" => (Docked(), "output text"),
            "DockRegionContent" => (Docked(), "editor"),
            "BusyOverlayMessage" => (BusyOverlay(), "Working"),
            "Card" => (new Card { Header = "Card header", Content = "Card content", Width = 240 }, "Card content"),
            "CardSelector" => (new CardSelector { ItemsSource = new[] { "Basic", "Pro" }, CardWidth = 120, CardHeight = 80, Width = 300 }, "Basic"),
            "Timeline" => (new Timeline { Width = 300, Items = { new TimelineItem { Content = "Created" }, new TimelineItem { Content = "Shipped" } } }, "Created"),
            "Carousel" => (new Carousel { Width = 320, Height = 140, Items = { new TextBlock { Text = "First slide" }, new TextBlock { Text = "Second slide" } } }, "First slide"),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, message: null),
        };

    private static DockPanelPro Docked()
    {
        var (panel, _, _) = Atc.Wpf.Controls.Tests.Layouts.DockPanelProPaneTests.CreatePanel();
        panel.Width = 480;
        panel.Height = 360;
        return panel;
    }

    private static BusyOverlay BusyOverlay()
        => new()
        {
            IsBusy = true,
            DisplayAfter = TimeSpan.Zero,
            BusyContent = "Working",
            Content = new TextBlock { Text = "Content" },
            Width = 320,
            Height = 200,
        };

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