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

    /// <summary>
    /// WinUI's accessible selection cue: the Fluent look tints an item with the subtle fills, as WinUI does (they stand
    /// out by 1.05 to 1.18, under the Classic bar), so the selected item is told apart by its accent pill, not by its
    /// fill. The pill is a mark that is not text, so it must stand out by 3:1 (WCAG) from the selected fill and from
    /// the pane.
    /// </summary>
    private const double MinimumPillContrast = 3;

    /// <summary>
    /// A theme generated for Windows' high contrast from Light.Blue, with the system colors.
    /// </summary>
    private const string HighContrast = "HighContrast";

    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaTheory]
    [InlineData("Light.Blue")]
    [InlineData("Dark.Blue")]
    public void AnItemUnderTheMouse_StandsOutFromThePane_AndKeepsItsTextReadable(
        string theme)
    {
        var (view, item, window) = Show(theme, AtcLook.Classic);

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
        var (view, item, window) = Show(theme, AtcLook.Classic);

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
        var (view, _, window) = Show(theme, AtcLook.Classic);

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

    [StaTheory]
    [InlineData("Light.Blue")]
    [InlineData("Dark.Blue")]
    public void AFluentItemUnderTheMouse_IsTintedOnTheOpaquePane_AndKeepsItsTextReadable(
        string theme)
    {
        var (view, item, window) = Show(theme, AtcLook.Fluent);

        try
        {
            var paneBrush = SolidColor(view.PaneBackground);
            var pane = Over(Colors.White, paneBrush);
            var hover = Over(pane, TriggerBackground(item, UIElement.IsMouseOverProperty));

            Assert.Equal(255, paneBrush.A);
            Assert.NotEqual(pane, hover);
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
    [InlineData(HighContrast)]
    public void TheSelectedFluentItem_IsToldApartByItsAccentPill_NotByItsFill(
        string theme)
    {
        var (view, item, window) = Show(theme, AtcLook.Fluent);

        try
        {
            var pane = Over(Colors.White, SolidColor(view.PaneBackground));
            var selected = Over(pane, TriggerBackground(item, NavigationViewItem.IsSelectedProperty));
            var pill = SolidColor(Pill(item).Background);

            Assert.Contains(
                NavigationViewItem.IsSelectedProperty,
                item.Template.Triggers.OfType<Trigger>()
                    .Where(x => x.Setters.OfType<Setter>().Any(s => s.TargetName == "PART_SelectionIndicator" && s.Property == UIElement.VisibilityProperty && Equals(s.Value, Visibility.Visible)))
                    .Select(x => x.Property));
            Assert.True(
                ContrastRatio(Over(selected, pill), selected) >= MinimumPillContrast,
                $"{theme}: the selection pill {pill} stands out from the selected fill {selected} by {ContrastRatio(Over(selected, pill), selected):F2}");
            Assert.True(
                ContrastRatio(Over(pane, pill), pane) >= MinimumPillContrast,
                $"{theme}: the selection pill {pill} stands out from the pane {pane} by {ContrastRatio(Over(pane, pill), pane):F2}");
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData("Light.Blue")]
    [InlineData("Dark.Blue")]
    public void TheSelectedFluentItem_IsTintedOnThePane_AndKeepsItsTextReadable(
        string theme)
    {
        var (view, item, window) = Show(theme, AtcLook.Fluent);

        try
        {
            var pane = Over(Colors.White, SolidColor(view.PaneBackground));
            var selected = Over(pane, TriggerBackground(item, NavigationViewItem.IsSelectedProperty));

            Assert.NotEqual(pane, selected);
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
    public void AFluentPaneButtonUnderTheMouse_IsTintedOnThePane_AndKeepsItsIconReadable(
        string theme)
    {
        var (view, _, window) = Show(theme, AtcLook.Fluent);

        try
        {
            var button = ThemedHost.Part<ButtonBase>(view, "PART_PaneToggleButton");
            var pane = Over(Colors.White, SolidColor(view.PaneBackground));
            var hover = Over(pane, TriggerBackground(button, UIElement.IsMouseOverProperty));

            Assert.NotEqual(pane, hover);
            Assert.True(
                ContrastRatio(SolidColor(button.Foreground), hover) >= MinimumIconContrast,
                $"{theme}: the icon on {hover} has a contrast of {ContrastRatio(SolidColor(button.Foreground), hover):F2}");
        }
        finally
        {
            window.Close();
        }
    }

    private static Border Pill(NavigationViewItem item)
        => (Border)item.Template.FindName("PART_SelectionIndicator", item);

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
        string theme,
        AtcLook look)
    {
        var item = new NavigationViewItem { Content = "Home" };
        var view = new NavigationView();
        view.MenuItems.Add(item);
        var window = ThemedHost.ShowInTheme(
            theme == HighContrast ? "Light.Blue" : theme,
            view,
            ThemedHost.InLook("Navigation/NavigationView.xaml", look),
            (typeof(NavigationView), "AtcApps.Styles.NavigationView"),
            (typeof(NavigationViewItem), "AtcApps.Styles.NavigationViewItem"));

        if (theme == HighContrast)
        {
            var highContrast = ControlzEx.Theming.RuntimeThemeGenerator.Current.GenerateRuntimeLibraryTheme(
                "Light",
                Colors.Blue,
                isHighContrast: true,
                AtcAppsLibraryThemeProvider.Instance);
            window.Resources.MergedDictionaries.Add(highContrast!.Resources);
            window.UpdateLayout();
        }

        return (view, item, window);
    }
}