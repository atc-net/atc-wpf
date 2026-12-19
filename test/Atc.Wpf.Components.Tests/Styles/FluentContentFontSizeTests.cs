namespace Atc.Wpf.Components.Tests.Styles;

/// <summary>
/// The size of the text in Atc's own Fluent surfaces that set no size of their own (a flyout's content, a flyout
/// presenter's content and the dual list selector's rows): Fluent's content size (14) in a window whose size nobody
/// set, such as a plain <see cref="Window"/>; the size an app gives the window wins. The Classic look keeps the
/// window's size.
/// </summary>
public sealed class FluentContentFontSizeTests
{
    private const double OwnSize = 18;

    public static TheoryData<string> Surfaces
        => new()
        {
            "FlyoutContent",
            "FlyoutPresenterContent",
            "DualListSelectorRow",
        };

    [StaTheory]
    [MemberData(nameof(Surfaces))]
    public void In_a_plain_window_the_text_of_a_fluent_surface_has_the_content_size(
        string kind)
    {
        using var capture = BindingTraceCapture.Start();
        using var host = Show(kind, AtcLook.Fluent, out var text);

        Assert.Equal(SystemFonts.MessageFontSize, host.Window.FontSize);
        Assert.Equal(14d, Text(host.Window, text).FontSize);
        capture.ThrowIfAny();
    }

    [StaTheory]
    [MemberData(nameof(Surfaces))]
    public void A_size_the_app_gives_the_window_reaches_the_text_of_a_fluent_surface(
        string kind)
    {
        using var host = Show(kind, AtcLook.Fluent, out var text);

        host.Window.FontSize = OwnSize;
        host.Settle();
        Assert.Equal(OwnSize, Text(host.Window, text).FontSize);

        host.Window.ClearValue(Control.FontSizeProperty);
        host.Settle();
        Assert.Equal(14d, Text(host.Window, text).FontSize);
    }

    [StaTheory]
    [InlineData("FlyoutContent")]
    [InlineData("FlyoutPresenterContent")]
    public void In_a_plain_window_the_text_of_a_classic_surface_keeps_the_window_size(
        string kind)
    {
        using var host = Show(kind, AtcLook.Classic, out var text);

        Assert.Equal(SystemFonts.MessageFontSize, Text(host.Window, text).FontSize);
    }

    private static OffScreenHost Show(
        string kind,
        AtcLook look,
        out string text)
    {
        switch (kind)
        {
            case "FlyoutContent":
            {
                var flyouts = new FlyoutHost();
                var host = FluentHost.Show(new Grid { Width = 800, Height = 500, Children = { flyouts } }, look, width: 900, height: 600);
                _ = new FlyoutService(flyouts).ShowAsync("Settings", new TextBlock { Text = "Flyout content", Margin = new Thickness(16) }, new FlyoutOptions { AnimationDuration = 0 });
                host.Settle();
                text = "Flyout content";
                return host;
            }

            case "FlyoutPresenterContent":
                text = "Presenter content";
                return FluentHost.Show(new FlyoutPresenter { Header = "Settings", Content = text, Width = 300, Height = 200 }, look);

            case "DualListSelectorRow":
                text = "A 0";
                return FluentHost.Show(
                    new DualListSelector
                    {
                        Width = 600,
                        ListMaxHeight = 250,
                        AvailableItems = Selectors.DualListSelectorTestHost.CreateItems("A", 3),
                    },
                    look,
                    width: 700,
                    height: 400);

            default:
                throw new ArgumentOutOfRangeException(nameof(kind), kind, message: null);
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