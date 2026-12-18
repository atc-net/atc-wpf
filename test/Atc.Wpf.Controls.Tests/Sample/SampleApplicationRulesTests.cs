namespace Atc.Wpf.Controls.Tests.Sample;

public sealed class SampleApplicationRulesTests
{
    private const string TraceVariable = "MY_SAMPLE_TRACE_BINDING_ERRORS";
    private const string LookVariable = "MY_SAMPLE_LOOK";
    private const string ThemeVariable = "MY_SAMPLE_THEME";

    [Fact]
    public void ShouldTraceBindingErrors_WithADebugger_IsTrue()
        => Assert.True(SampleApplicationRules.ShouldTraceBindingErrors(
            isDebuggerAttached: true,
            variableName: null,
            _ => null));

    [Fact]
    public void ShouldTraceBindingErrors_VariableSetToOne_IsTrue()
        => Assert.True(SampleApplicationRules.ShouldTraceBindingErrors(
            isDebuggerAttached: false,
            TraceVariable,
            name => name == TraceVariable ? "1" : null));

    [Theory]
    [InlineData("0")]
    [InlineData("true")]
    [InlineData(null)]
    public void ShouldTraceBindingErrors_VariableNotOne_IsFalse(string? value)
        => Assert.False(SampleApplicationRules.ShouldTraceBindingErrors(
            isDebuggerAttached: false,
            TraceVariable,
            _ => value));

    [Fact]
    public void ShouldTraceBindingErrors_NoVariableName_IsFalse()
        => Assert.False(SampleApplicationRules.ShouldTraceBindingErrors(
            isDebuggerAttached: false,
            variableName: null,
            _ => "1"));

    [Fact]
    public void StyleDictionaries_AreThemingControlsAndComponents_InOrder()
        => Assert.Equal(
            [
                "pack://application:,,,/Atc.Wpf.Theming;component/Styles/Default.xaml",
                "pack://application:,,,/Atc.Wpf.Controls;component/Styles/Controls.xaml",
                "pack://application:,,,/Atc.Wpf.Components;component/Styles/Controls.xaml",
            ],
            SampleApplicationRules.StyleDictionaries.Select(x => x.OriginalString).ToArray());

    [Fact]
    public void MissingStyleDictionaries_NothingMerged_AreAllThree()
        => Assert.Equal(
            SampleApplicationRules.StyleDictionaries,
            SampleApplicationRules.MissingStyleDictionaries([]));

    [Fact]
    public void MissingStyleDictionaries_ThemingMergedWithAnotherSpelling_AreTheOtherTwo()
    {
        var missing = SampleApplicationRules.MissingStyleDictionaries(
        [
            new Uri("/atc.wpf.theming;component/Styles/Default.xaml", UriKind.Relative),
            new Uri("/Fluent;Component/Themes/Generic.xaml", UriKind.Relative),
            null,
        ]);

        Assert.Equal(SampleApplicationRules.StyleDictionaries.Skip(1), missing);
    }

    [Fact]
    public void MissingStyleDictionaries_AllMerged_IsEmpty()
        => Assert.Empty(SampleApplicationRules.MissingStyleDictionaries(SampleApplicationRules.StyleDictionaries));

    [StaFact]
    public void MergedSources_IncludesNestedDictionaries()
    {
        var nested = new ResourceDictionary();
        nested.MergedDictionaries.Add(new ResourceDictionary());
        var root = new ResourceDictionary();
        root.MergedDictionaries.Add(nested);

        Assert.Equal(2, SampleApplicationRules.MergedSources(root).Count());
    }

    [Fact]
    public void StyleDictionariesFor_Classic_IsStyleDictionaries()
        => Assert.Equal(
            SampleApplicationRules.StyleDictionaries,
            SampleApplicationRules.StyleDictionariesFor(AtcLook.Classic));

    [Fact]
    public void StyleDictionariesFor_Fluent_AreThemingControlsAndComponents_InOrder()
        => Assert.Equal(
            [
                "pack://application:,,,/Atc.Wpf.Theming;component/Styles/Fluent.xaml",
                "pack://application:,,,/Atc.Wpf.Controls;component/Styles/Fluent.xaml",
                "pack://application:,,,/Atc.Wpf.Components;component/Styles/Fluent.xaml",
            ],
            SampleApplicationRules.StyleDictionariesFor(AtcLook.Fluent).Select(x => x.OriginalString).ToArray());

    [Theory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void MissingStyleDictionaries_OfALook_NothingMerged_AreAllThree(
        AtcLook look)
        => Assert.Equal(
            SampleApplicationRules.StyleDictionariesFor(look),
            SampleApplicationRules.MissingStyleDictionaries([], look));

    [Fact]
    public void MissingStyleDictionaries_Fluent_ThemingMergedWithAnotherSpelling_AreTheOtherTwo()
    {
        var missing = SampleApplicationRules.MissingStyleDictionaries(
            [
                new Uri("/atc.wpf.theming;component/Styles/fluent.xaml", UriKind.Relative),
                null,
            ],
            AtcLook.Fluent);

        Assert.Equal(SampleApplicationRules.StyleDictionariesFor(AtcLook.Fluent).Skip(1), missing);
    }

    [Theory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void MissingStyleDictionaries_OfALook_AllMerged_IsEmpty(AtcLook look)
        => Assert.Empty(SampleApplicationRules.MissingStyleDictionaries(SampleApplicationRules.StyleDictionariesFor(look), look));

    [Theory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void LookInUse_NoAtcDictionaryMerged_IsTheLookAskedFor(AtcLook look)
        => Assert.Equal(
            look,
            SampleApplicationRules.LookInUse([new Uri("/MyApp;component/Themes/AppStyles.xaml", UriKind.Relative), null], look));

    [Theory]
    [InlineData("pack://application:,,,/Atc.Wpf.Theming;component/Styles/Default.xaml", AtcLook.Fluent, AtcLook.Classic)]
    [InlineData("/Atc.Wpf.Theming;component/Styles/Fluent.xaml", AtcLook.Classic, AtcLook.Fluent)]
    [InlineData("pack://application:,,,/atc.wpf.theming;component/styles/fluent/controls.xaml", AtcLook.Classic, AtcLook.Fluent)]
    [InlineData("pack://application:,,,/Atc.Wpf.Controls;component/Styles/Fluent.xaml", AtcLook.Classic, AtcLook.Fluent)]
    [InlineData("pack://application:,,,/Atc.Wpf.Theming;component/Styles/Controls.xaml", AtcLook.Fluent, AtcLook.Classic)]
    [InlineData("pack://application:,,,/Atc.Wpf.Components;component/Styles/Controls.xaml", AtcLook.Fluent, AtcLook.Classic)]
    public void LookInUse_AnAtcDictionaryMerged_IsItsLook_WhateverTheLookAskedFor(
        string mergedSource,
        AtcLook lookAskedFor,
        AtcLook expected)
        => Assert.Equal(
            expected,
            SampleApplicationRules.LookInUse([new Uri(mergedSource, UriKind.RelativeOrAbsolute)], lookAskedFor));

    [Fact]
    public void LookInUse_TheThemingDictionaryDecides_BeforeThePackageDictionaries()
        => Assert.Equal(
            AtcLook.Classic,
            SampleApplicationRules.LookInUse(
                [
                    new Uri("pack://application:,,,/Atc.Wpf.Controls;component/Styles/Fluent.xaml", UriKind.Absolute),
                    new Uri("pack://application:,,,/Atc.Wpf.Theming;component/Styles/Default.xaml", UriKind.Absolute),
                ],
                AtcLook.Fluent));

    [StaFact]
    public void MergeStyleDictionaries_Fluent_MergesTheFluentDictionaries_BeforeTheAppsOwn()
    {
        var own = new ResourceDictionary();
        var resources = new ResourceDictionary();
        resources.MergedDictionaries.Add(own);

        var look = SampleApplicationRules.MergeStyleDictionaries(resources, AtcLook.Fluent);

        Assert.Equal(AtcLook.Fluent, look);
        Assert.Equal(
            SampleApplicationRules.StyleDictionariesFor(AtcLook.Fluent),
            resources.MergedDictionaries.Take(3).Select(x => x.Source));
        Assert.Same(own, resources.MergedDictionaries[3]);
        Assert.Equal(AtcLook.Fluent, AtcLooks.GetLook(resources));
    }

    [StaFact]
    public void MergeStyleDictionaries_FluentAskedFor_ButTheClassicThemingMerged_AddsTheMissingClassicOnes()
    {
        var resources = new ResourceDictionary();
        resources.MergedDictionaries.Add(new ResourceDictionary { Source = SampleApplicationRules.StyleDictionaries[0] });

        var look = SampleApplicationRules.MergeStyleDictionaries(resources, AtcLook.Fluent);

        Assert.Equal(AtcLook.Classic, look);
        Assert.Equal(
            SampleApplicationRules.StyleDictionaries,
            resources.MergedDictionaries.Select(x => x.Source));
        Assert.Equal(AtcLook.Classic, AtcLooks.GetLook(resources));
    }

    [Theory]
    [InlineData("Classic", AtcLook.Classic)]
    [InlineData("Fluent", AtcLook.Fluent)]
    [InlineData("fluent", AtcLook.Fluent)]
    [InlineData("CLASSIC", AtcLook.Classic)]
    [InlineData(" Fluent ", AtcLook.Fluent)]
    public void ForcedLook_ClassicOrFluentInAnyCase_IsThatLook_WithoutAWarning(
        string value,
        AtcLook expected)
    {
        var warnings = new List<string>();

        var look = SampleApplicationRules.ForcedLook(LookVariable, name => name == LookVariable ? value : null, warnings.Add);

        Assert.Equal(expected, look);
        Assert.Empty(warnings);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void ForcedLook_VariableNotSet_IsNone_WithoutAWarning(string? value)
    {
        var warnings = new List<string>();

        Assert.Null(SampleApplicationRules.ForcedLook(LookVariable, _ => value, warnings.Add));
        Assert.Empty(warnings);
    }

    [Fact]
    public void ForcedLook_NoVariableName_IsNone_AndTheEnvironmentIsNotRead()
    {
        var read = new List<string>();

        Assert.Null(SampleApplicationRules.ForcedLook(null, Read, _ => { }));
        Assert.Empty(read);

        string? Read(string name)
        {
            read.Add(name);
            return "Fluent";
        }
    }

    [Theory]
    [InlineData("Modern")]
    [InlineData("1")]
    [InlineData("0")]
    [InlineData("Fluent,Classic")]
    public void ForcedLook_AnotherValue_IsNone_WithAWarningNamingTheVariableAndTheValue(
        string value)
    {
        var warnings = new List<string>();

        Assert.Null(SampleApplicationRules.ForcedLook(LookVariable, _ => value, warnings.Add));

        var warning = Assert.Single(warnings);
        Assert.Contains(LookVariable, warning, StringComparison.Ordinal);
        Assert.Contains($"'{value}'", warning, StringComparison.Ordinal);
        Assert.Contains("Classic or Fluent", warning, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Light", "Light")]
    [InlineData("Dark", "Dark")]
    [InlineData("dark", "Dark")]
    [InlineData("LIGHT", "Light")]
    [InlineData(" Dark ", "Dark")]
    public void ForcedTheme_LightOrDarkInAnyCase_IsThatBaseTheme_WithoutAWarning(
        string value,
        string expected)
    {
        var warnings = new List<string>();

        var theme = SampleApplicationRules.ForcedTheme(ThemeVariable, name => name == ThemeVariable ? value : null, warnings.Add);

        Assert.Equal(expected, theme);
        Assert.Empty(warnings);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void ForcedTheme_VariableNotSet_IsNone_WithoutAWarning(string? value)
    {
        var warnings = new List<string>();

        Assert.Null(SampleApplicationRules.ForcedTheme(ThemeVariable, _ => value, warnings.Add));
        Assert.Empty(warnings);
    }

    [Fact]
    public void ForcedTheme_NoVariableName_IsNone_AndTheEnvironmentIsNotRead()
    {
        var read = new List<string>();

        Assert.Null(SampleApplicationRules.ForcedTheme(null, Read, _ => { }));
        Assert.Empty(read);

        string? Read(string name)
        {
            read.Add(name);
            return "Dark";
        }
    }

    [Theory]
    [InlineData("Dark.Blue")]
    [InlineData("Black")]
    [InlineData("HighContrast")]
    [InlineData("1")]
    public void ForcedTheme_AnotherValue_IsNone_WithAWarningNamingTheVariableAndTheValue(
        string value)
    {
        var warnings = new List<string>();

        Assert.Null(SampleApplicationRules.ForcedTheme(ThemeVariable, _ => value, warnings.Add));

        var warning = Assert.Single(warnings);
        Assert.Contains(ThemeVariable, warning, StringComparison.Ordinal);
        Assert.Contains($"'{value}'", warning, StringComparison.Ordinal);
        Assert.Contains("Light or Dark", warning, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Dark.Blue")]
    [InlineData("Light.Steel")]
    [InlineData(null)]
    [InlineData("")]
    public void StartupTheme_NothingForced_IsTheThemeAsItIs(string? theme)
        => Assert.Equal(theme, SampleApplicationRules.StartupTheme(theme, forcedTheme: null));

    [Theory]
    [InlineData("Light.Steel", "Dark", "Dark.Steel")]
    [InlineData("Dark.Blue", "Light", "Light.Blue")]
    [InlineData("Dark.Blue", "Dark", "Dark.Blue")]
    [InlineData("Light.Bootstrap.Primary", "Dark", "Dark.Bootstrap.Primary")]
    public void StartupTheme_Forced_IsTheForcedBaseThemeWithTheThemesAccent(
        string theme,
        string forcedTheme,
        string expected)
        => Assert.Equal(expected, SampleApplicationRules.StartupTheme(theme, forcedTheme));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Dark")]
    [InlineData("Dark.")]
    public void StartupTheme_Forced_WithoutAnAccent_IsTheForcedBaseThemeInBlue(
        string? theme)
        => Assert.Equal("Light.Blue", SampleApplicationRules.StartupTheme(theme, "Light"));
}