namespace Atc.Wpf.Theming.Tests.Theming;

public sealed class AtcLooksTests
{
    private const string ThemingStyles = "pack://application:,,,/Atc.Wpf.Theming;component/Styles/";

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
    public void The_classic_dictionary_keeps_the_classic_fonts()
    {
        var resources = new ResourceDictionary { Source = AtcLooks.GetThemingDictionary(AtcLook.Classic) };

        Assert.Equal(12d, resources["AtcApps.Font.Size.Content"]);
        Assert.Equal(new CornerRadius(3), resources["AtcApps.CornerRadius.Button"]);
        Assert.False(resources.Contains("AtcApps.Fluent.CornerRadius.Control"));
    }
}