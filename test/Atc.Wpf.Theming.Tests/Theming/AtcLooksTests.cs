namespace Atc.Wpf.Theming.Tests.Theming;

public sealed class AtcLooksTests
{
    private const string ThemingStyles = "pack://application:,,,/Atc.Wpf.Theming;component/Styles/";
    private const string ControlsStyles = "pack://application:,,,/Atc.Wpf.Controls;component/Styles/";
    private const string ComponentsStyles = "pack://application:,,,/Atc.Wpf.Components;component/Styles/";

    public AtcLooksTests()
    {
        _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
    }

    [Theory]
    [InlineData(AtcLook.Classic, ThemingStyles + "Default.xaml")]
    [InlineData(AtcLook.Fluent, ThemingStyles + "Fluent.xaml")]
    public void The_theming_dictionary_of_each_look(
        AtcLook look,
        string expected)
        => Assert.Equal(new Uri(expected, UriKind.Absolute), AtcLooks.GetThemingDictionary(look));

    [Theory]
    [InlineData(AtcLook.Classic, ThemingStyles + "Default.xaml", ControlsStyles + "Controls.xaml", ComponentsStyles + "Controls.xaml")]
    [InlineData(AtcLook.Fluent, ThemingStyles + "Fluent.xaml", ControlsStyles + "Fluent.xaml", ComponentsStyles + "Fluent.xaml")]
    public void The_style_dictionaries_of_each_look_in_merge_order(
        AtcLook look,
        string theming,
        string controls,
        string components)
        => Assert.Equal(
            [
                new Uri(theming, UriKind.Absolute),
                new Uri(controls, UriKind.Absolute),
                new Uri(components, UriKind.Absolute),
            ],
            AtcLooks.GetStyleDictionaries(look));

    [Theory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void The_style_dictionaries_begin_with_the_theming_dictionary(
        AtcLook look)
        => Assert.Equal(AtcLooks.GetThemingDictionary(look), AtcLooks.GetStyleDictionaries(look)[0]);

    [Fact]
    public void An_unknown_look_has_no_style_dictionaries()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => AtcLooks.GetStyleDictionaries((AtcLook)2));

        Assert.Equal("look", exception.ParamName);
    }

    [StaFact]
    public void The_fluent_dictionaries_of_controls_and_components_without_the_theming_one_are_the_classic_look()
    {
        // The look is the one of the base styles and the theme's sizes and fonts, which come from Atc.Wpf.Theming.
        var resources = new ResourceDictionary();
        resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(ControlsStyles + "Fluent.xaml", UriKind.Absolute) });
        resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(ComponentsStyles + "Fluent.xaml", UriKind.Absolute) });

        Assert.Equal(AtcLook.Classic, AtcLooks.GetLook(resources));
    }

    [StaFact]
    public void A_merged_fluent_dictionary_is_found_at_any_depth()
    {
        var inner = new ResourceDictionary();
        inner.MergedDictionaries.Add(new ResourceDictionary { Source = AtcLooks.GetThemingDictionary(AtcLook.Fluent) });
        var resources = new ResourceDictionary();
        resources.MergedDictionaries.Add(new ResourceDictionary());
        resources.MergedDictionaries.Add(inner);

        Assert.Equal(AtcLook.Fluent, AtcLooks.GetLook(resources));
    }

    [StaFact]
    public void The_fluent_style_dictionaries_merged_one_by_one_are_the_fluent_look()
    {
        var resources = new ResourceDictionary();
        resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(ThemingStyles + "Fluent/Controls.xaml", UriKind.Absolute) });

        Assert.Equal(AtcLook.Fluent, AtcLooks.GetLook(resources));
    }

    [StaFact]
    public void The_classic_dictionary_and_no_atc_dictionary_are_the_classic_look()
    {
        var classic = new ResourceDictionary();
        classic.MergedDictionaries.Add(new ResourceDictionary { Source = AtcLooks.GetThemingDictionary(AtcLook.Classic) });

        Assert.Equal(AtcLook.Classic, AtcLooks.GetLook(classic));
        Assert.Equal(AtcLook.Classic, AtcLooks.GetLook(new ResourceDictionary()));
    }

    [StaFact]
    public void The_fluent_dictionary_loads_with_the_fluent_sizes_and_fonts()
    {
        var resources = new ResourceDictionary { Source = AtcLooks.GetThemingDictionary(AtcLook.Fluent) };

        Assert.Equal(new CornerRadius(4), resources["AtcApps.Fluent.CornerRadius.Control"]);
        Assert.Equal(new CornerRadius(8), resources["AtcApps.Fluent.CornerRadius.Overlay"]);
        Assert.Equal(32d, resources["AtcApps.Fluent.Height.Control"]);
        Assert.Equal(new Thickness(11, 5, 11, 6), resources["AtcApps.Fluent.Padding.Button"]);
        Assert.Equal(new Thickness(10, 5, 6, 6), resources["AtcApps.Fluent.Padding.TextControl"]);
        Assert.Equal(new Thickness(0, 0, 0, 2), resources["AtcApps.Fluent.Thickness.FocusUnderline"]);
        Assert.Equal(14d, resources["AtcApps.Font.Size.Content"]);
        Assert.Equal(14d, resources["AtcApps.Font.Size.Button"]);
        Assert.Equal(12d, resources["AtcApps.Font.Size.Caption"]);
        Assert.Equal("Segoe UI Variable Text, Segoe UI", ((FontFamily)resources["AtcApps.Fonts.Family.Control"]).Source);
        Assert.Equal(new CornerRadius(4), resources["AtcApps.CornerRadius.Button"]);
        Assert.Equal(new CornerRadius(4), resources["AtcApps.CornerRadius.TextBox"]);
        Assert.Equal(new CornerRadius(8), resources["AtcApps.CornerRadius.ToastNotification"]);
    }

    [StaFact]
    public void An_element_in_a_window_that_merges_the_fluent_dictionary_finds_the_fluent_look()
    {
        var element = new TextBlock();
        _ = new Window { Resources = Merging(AtcLooks.GetThemingDictionary(AtcLook.Fluent)), Content = element };

        Assert.Equal(AtcLook.Fluent, AtcLooks.FindLook(element));
    }

    [StaFact]
    public void An_element_in_a_window_that_merges_the_classic_dictionary_finds_the_classic_look()
    {
        var element = new TextBlock();
        _ = new Window { Resources = Merging(AtcLooks.GetThemingDictionary(AtcLook.Classic)), Content = element };

        Assert.Equal(AtcLook.Classic, AtcLooks.FindLook(element));
    }

    [StaFact]
    public void An_element_with_no_resources_and_no_parent_finds_the_classic_look()
    {
        // No application in the test process, or one whose resources have no Fluent dictionary.
        Assert.Equal(AtcLook.Classic, AtcLooks.FindLook(new Border()));
    }

    [StaFact]
    public void A_nested_element_finds_the_fluent_look_in_the_resources_of_an_ancestor()
    {
        // The Fluent sizes alone mark the look: test hosts and views that merge only them are Fluent too.
        var element = new TextBlock();
        _ = new StackPanel
        {
            Resources = Merging(new Uri(ThemingStyles + "Fluent/Sizes.xaml", UriKind.Absolute)),
            Children = { new Border { Child = new Border { Child = element } } },
        };

        Assert.Equal(AtcLook.Fluent, AtcLooks.FindLook(element));
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void A_view_in_an_off_screen_host_finds_the_hosts_look(AtcLook look)
    {
        var element = new TextBlock();
        using var host = OffScreenHost.Show(new Border { Child = element }, new OffScreenHostOptions { Look = look });

        Assert.Equal(look, AtcLooks.FindLook(element));
    }

    [Fact]
    public void Finding_the_look_of_no_element_throws()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => AtcLooks.FindLook(null!));

        Assert.Equal("element", exception.ParamName);
    }

    [StaFact]
    public void The_classic_dictionary_keeps_the_classic_fonts()
    {
        var resources = new ResourceDictionary { Source = AtcLooks.GetThemingDictionary(AtcLook.Classic) };

        Assert.Equal(12d, resources["AtcApps.Font.Size.Content"]);
        Assert.Equal(new CornerRadius(3), resources["AtcApps.CornerRadius.Button"]);
        Assert.False(resources.Contains("AtcApps.Fluent.CornerRadius.Control"));
    }

    private static ResourceDictionary Merging(Uri source)
        => new() { MergedDictionaries = { new ResourceDictionary { Source = source } } };
}