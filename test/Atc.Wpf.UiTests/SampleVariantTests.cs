namespace Atc.Wpf.UiTests;

/// <summary>
/// Pure-logic tests for <see cref="SampleVariant"/>; they do not launch the sample app.
/// </summary>
public sealed class SampleVariantTests
{
    [Fact]
    public void FromEnvironment_reads_the_theme_and_the_look_trimmed()
    {
        var variant = SampleVariant.FromEnvironment(name => name switch
        {
            SampleVariant.ThemeVariable => " dark ",
            SampleVariant.LookVariable => "Fluent",
            _ => null,
        });

        Assert.True(variant.IsAsked);
        Assert.Equal("dark", variant.Theme);
        Assert.Equal("Fluent", variant.Look);
        Assert.Equal("dark, Fluent", variant.ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void FromEnvironment_without_the_variables_asks_for_nothing(
        string? value)
    {
        var variant = SampleVariant.FromEnvironment(_ => value);

        Assert.False(variant.IsAsked);
        Assert.Null(variant.Theme);
        Assert.Null(variant.Look);
        Assert.Equal("the app's own theme and look", variant.ToString());
    }

    [Fact]
    public void ToString_names_what_is_not_asked_for_as_the_apps_own()
    {
        Assert.Equal("Light, the app's own look", SampleVariant.FromEnvironment(name => name == SampleVariant.ThemeVariable ? "Light" : null).ToString());
        Assert.Equal("the app's own theme, Classic", SampleVariant.FromEnvironment(name => name == SampleVariant.LookVariable ? "Classic" : null).ToString());
    }

    [Fact]
    public void PassTo_sets_the_asked_variables_and_removes_the_others()
    {
        var variant = SampleVariant.FromEnvironment(name => name == SampleVariant.LookVariable ? "Classic" : null);
        var startInfo = new ProcessStartInfo("app.exe");
        startInfo.Environment[SampleVariant.ThemeVariable] = " ";

        variant.PassTo(startInfo);

        Assert.Equal("Classic", startInfo.Environment[SampleVariant.LookVariable]);
        Assert.False(startInfo.Environment.ContainsKey(SampleVariant.ThemeVariable));
    }

    [Theory]
    [InlineData("Dark", new[] { "#Dark", "Dark", "Mørk", "Dunkel" })]
    [InlineData("light", new[] { "#Light", "Light", "Lys", "Licht" })]
    public void ThemeNames_are_the_theme_selectors_names_in_each_language_of_the_app(
        string theme,
        string[] expected)
        => Assert.Equal(expected, SampleVariant.ThemeNames(theme));

    /// <summary>
    /// The sample app reads the variables the tests set: its App.xaml names them.
    /// </summary>
    [Fact]
    public void The_sample_app_reads_the_same_variables()
    {
        var app = System.Xml.Linq.XDocument
            .Load(Path.Combine(SampleCatalog.FindRepositoryRoot(), "sample", "Atc.Wpf.Sample", "App.xaml"))
            .Root!;

        Assert.Equal(SampleVariant.ThemeVariable, (string?)app.Attribute("ThemeVariable"));
        Assert.Equal(SampleVariant.LookVariable, (string?)app.Attribute("LookVariable"));
    }
}