namespace Atc.Wpf.Theming.Tests.Styles;

/// <summary>
/// Every built-in theme has the danger brushes (<c>AtcApps.Brushes.Danger</c> and
/// <c>AtcApps.Brushes.DangerForeground</c>), used for the button of an action that cannot be undone.
/// </summary>
public sealed class DangerBrushTests
{
    public static TheoryData<string> ThemeFiles()
    {
        var assembly = typeof(Atc.Wpf.Theming.Helpers.ThemeManagerHelper).Assembly;
        using var stream = assembly.GetManifestResourceStream(assembly.GetName().Name + ".g.resources")!;
        using var reader = new System.Resources.ResourceReader(stream);

        var data = new TheoryData<string>();

        foreach (System.Collections.DictionaryEntry entry in reader)
        {
            var key = (string)entry.Key;
            if (key.StartsWith("styles/themes/", StringComparison.Ordinal) &&
                key.EndsWith(".baml", StringComparison.Ordinal))
            {
                data.Add(key["styles/themes/".Length..^".baml".Length]);
            }
        }

        return data;
    }

    [Fact]
    public void There_are_light_and_dark_themes_to_check()
        => Assert.Equal(46, ThemeFiles().Count);

    [StaTheory]
    [MemberData(nameof(ThemeFiles))]
    public void Every_theme_has_a_red_danger_brush_with_white_text(string theme)
    {
        ArgumentNullException.ThrowIfNull(theme);

        _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);

        var resources = new ResourceDictionary
        {
            Source = new Uri($"pack://application:,,,/Atc.Wpf.Theming;component/Styles/Themes/{theme}.xaml", UriKind.Absolute),
        };

        var danger = Assert.IsType<SolidColorBrush>(resources["AtcApps.Brushes.Danger"]);
        var foreground = Assert.IsType<SolidColorBrush>(resources["AtcApps.Brushes.DangerForeground"]);
        var expected = theme.StartsWith("dark.", StringComparison.OrdinalIgnoreCase)
            ? Color.FromRgb(0xDC, 0x35, 0x45)
            : Color.FromRgb(0xC8, 0x23, 0x33);

        Assert.Equal(expected, danger.Color);
        Assert.Equal(Colors.White, foreground.Color);
        Assert.True(danger.IsFrozen);
    }
}