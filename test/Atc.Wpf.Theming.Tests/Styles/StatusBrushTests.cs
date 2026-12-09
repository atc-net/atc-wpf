namespace Atc.Wpf.Theming.Tests.Styles;

/// <summary>
/// Every theme has the status brushes <c>AtcApps.Brushes.Success</c>, <c>Warning</c> and <c>Info</c>, each with its
/// <c>...Foreground</c>: readable as a fill with its foreground on it, and as text on the theme background.
/// </summary>
public sealed class StatusBrushTests
{
    private static readonly string[] Statuses = ["Success", "Warning", "Info"];

    public StatusBrushTests()
    {
        _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
    }

    [StaTheory]
    [MemberData(nameof(DangerBrushTests.ThemeFiles), MemberType = typeof(DangerBrushTests))]
    public void Every_theme_has_readable_status_brushes(string theme)
    {
        ArgumentNullException.ThrowIfNull(theme);

        var resources = new ResourceDictionary
        {
            Source = new Uri($"pack://application:,,,/Atc.Wpf.Theming;component/Styles/Themes/{theme}.xaml", UriKind.Absolute),
        };
        var background = Assert.IsType<SolidColorBrush>(resources["AtcApps.Brushes.ThemeBackground"]).Color;

        foreach (var status in Statuses)
        {
            var fill = Assert.IsType<SolidColorBrush>(resources[$"AtcApps.Brushes.{status}"]);
            var foreground = Assert.IsType<SolidColorBrush>(resources[$"AtcApps.Brushes.{status}Foreground"]);

            Assert.True(fill.IsFrozen, status);
            Assert.True(Contrast(fill.Color, foreground.Color) >= 4.5, $"{theme}: {status}Foreground on {status}");
            Assert.True(Contrast(fill.Color, background) >= 4.5, $"{theme}: {status} on the theme background");
        }
    }

    [StaTheory]
    [InlineData("Light", false)]
    [InlineData("Dark", false)]
    [InlineData("Light", true)]
    [InlineData("Dark", true)]
    public void A_generated_theme_has_readable_status_brushes(
        string baseColorScheme,
        bool isHighContrast)
    {
        var libraryTheme = RuntimeThemeGenerator.Current.GenerateRuntimeLibraryTheme(
            baseColorScheme,
            Colors.Orange,
            isHighContrast,
            new AtcAppsLibraryThemeProvider(registerAtThemeManager: false));

        Assert.NotNull(libraryTheme);

        foreach (var status in Statuses)
        {
            var fill = Assert.IsType<SolidColorBrush>(libraryTheme.Resources[$"AtcApps.Brushes.{status}"]).Color;
            var foreground = Assert.IsType<SolidColorBrush>(libraryTheme.Resources[$"AtcApps.Brushes.{status}Foreground"]).Color;

            Assert.True(Contrast(fill, foreground) >= 4.5, $"{baseColorScheme} {isHighContrast}: {status}Foreground on {status}");
        }
    }

    private static double Contrast(
        Color first,
        Color second)
    {
        var a = Luminance(first);
        var b = Luminance(second);
        return (System.Math.Max(a, b) + 0.05) / (System.Math.Min(a, b) + 0.05);
    }

    private static double Luminance(Color color)
        => (0.2126 * Channel(color.R)) + (0.7152 * Channel(color.G)) + (0.0722 * Channel(color.B));

    private static double Channel(byte value)
    {
        var channel = value / 255d;
        return channel <= 0.03928
            ? channel / 12.92
            : System.Math.Pow((channel + 0.055) / 1.055, 2.4);
    }
}