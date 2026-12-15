namespace Atc.Wpf.Controls.Tests.Navigation;

[Collection(nameof(PackResourceTestGroup))]
public sealed class NavigationViewLookTests : IDisposable
{
    /// <summary>
    /// How much a background must stand out from the pane (a contrast ratio). The light gray used for the mouse before
    /// stood out by 1.16 in the light theme and was too faint to see.
    /// </summary>
    private const double MinimumStandOut = 1.18;

    /// <summary>
    /// WCAG: 4.5 for text, 3 for an icon.
    /// </summary>
    private const double MinimumTextContrast = 4.5;
    private const double MinimumIconContrast = 3;

    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaTheory]
    [InlineData("Light.Blue")]
    [InlineData("Dark.Blue")]
    public void AnItemUnderTheMouse_StandsOutFromThePane_AndKeepsItsTextReadable(
        string theme)
    {
        var (view, item, window) = Show(theme);

        try
        {
            var pane = SolidColor(view.PaneBackground);
            var hover = Over(pane, TriggerBackground(item, UIElement.IsMouseOverProperty));

            Assert.True(
                ContrastRatio(hover, pane) >= MinimumStandOut,
                $"{theme}: {hover} stands out from the pane {pane} by {ContrastRatio(hover, pane):F2}");
            Assert.True(
                ContrastRatio(SolidColor(item.Foreground), hover) >= MinimumTextContrast,
                $"{theme}: the text on {hover} has a contrast of {ContrastRatio(SolidColor(item.Foreground), hover):F2}");
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData("Light.Blue")]
    [InlineData("Dark.Blue")]
    public void TheSelectedItem_StandsOutMoreThanAnItemUnderTheMouse_AndKeepsItsTextReadable(
        string theme)
    {
        var (view, item, window) = Show(theme);

        try
        {
            var pane = SolidColor(view.PaneBackground);
            var hover = Over(pane, TriggerBackground(item, UIElement.IsMouseOverProperty));
            var selected = Over(pane, TriggerBackground(item, NavigationViewItem.IsSelectedProperty));

            Assert.True(
                ContrastRatio(selected, pane) > ContrastRatio(hover, pane),
                $"{theme}: the selected {selected} stands out less than the hovered {hover}");
            Assert.True(
                ContrastRatio(SolidColor(item.Foreground), selected) >= MinimumTextContrast,
                $"{theme}: the text on {selected} has a contrast of {ContrastRatio(SolidColor(item.Foreground), selected):F2}");
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData("Light.Blue")]
    [InlineData("Dark.Blue")]
    public void APaneButtonUnderTheMouse_StandsOutFromThePane_AndKeepsItsIconReadable(
        string theme)
    {
        var (view, _, window) = Show(theme);

        try
        {
            var button = ThemedHost.Part<ButtonBase>(view, "PART_PaneToggleButton");
            var pane = SolidColor(view.PaneBackground);
            var hover = Over(pane, TriggerBackground(button, UIElement.IsMouseOverProperty));

            Assert.True(
                ContrastRatio(hover, pane) >= MinimumStandOut,
                $"{theme}: {hover} stands out from the pane {pane} by {ContrastRatio(hover, pane):F2}");
            Assert.True(
                ContrastRatio(SolidColor(button.Foreground), hover) >= MinimumIconContrast,
                $"{theme}: the icon on {hover} has a contrast of {ContrastRatio(SolidColor(button.Foreground), hover):F2}");
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// The background a state trigger of the control's template gives its PART_Border, from the theme.
    /// </summary>
    private static Color TriggerBackground(
        Control control,
        DependencyProperty property)
    {
        var trigger = control.Template.Triggers
            .OfType<Trigger>()
            .Single(x => x.Property == property && x.Value is true or "True");
        var setter = trigger.Setters
            .OfType<Setter>()
            .Single(x => x.TargetName == "PART_Border" && x.Property == Border.BackgroundProperty);
        var brush = setter.Value is DynamicResourceExtension resource
            ? control.FindResource(resource.ResourceKey)
            : setter.Value;

        return SolidColor((Brush)brush);
    }

    private static Color SolidColor(Brush brush)
        => Assert.IsType<SolidColorBrush>(brush, exactMatch: false).Color;

    /// <summary>
    /// A see-through color laid over an opaque background.
    /// </summary>
    private static Color Over(
        Color background,
        Color color)
    {
        var alpha = color.A / 255d;
        return Color.FromRgb(
            (byte)System.Math.Round((color.R * alpha) + (background.R * (1 - alpha))),
            (byte)System.Math.Round((color.G * alpha) + (background.G * (1 - alpha))),
            (byte)System.Math.Round((color.B * alpha) + (background.B * (1 - alpha))));
    }

    private static double ContrastRatio(
        Color a,
        Color b)
    {
        var lighter = System.Math.Max(RelativeLuminance(a), RelativeLuminance(b));
        var darker = System.Math.Min(RelativeLuminance(a), RelativeLuminance(b));
        return (lighter + 0.05) / (darker + 0.05);
    }

    private static double RelativeLuminance(Color color)
        => (0.2126 * Linear(color.R)) +
           (0.7152 * Linear(color.G)) +
           (0.0722 * Linear(color.B));

    private static double Linear(byte channel)
    {
        var value = channel / 255d;
        return value <= 0.03928
            ? value / 12.92
            : System.Math.Pow((value + 0.055) / 1.055, 2.4);
    }

    private static (NavigationView View, NavigationViewItem Item, Window Window) Show(
        string theme)
    {
        var item = new NavigationViewItem { Content = "Home" };
        var view = new NavigationView();
        view.MenuItems.Add(item);
        var window = ThemedHost.ShowInTheme(
            theme,
            view,
            "Navigation/NavigationView.xaml",
            (typeof(NavigationView), "AtcApps.Styles.NavigationView"),
            (typeof(NavigationViewItem), "AtcApps.Styles.NavigationViewItem"));
        return (view, item, window);
    }
}