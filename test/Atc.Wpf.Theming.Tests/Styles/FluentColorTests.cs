namespace Atc.Wpf.Theming.Tests.Styles;

/// <summary>
/// Every theme has the colors of the Fluent look, <c>AtcApps.Colors.Fluent.*</c> with a frozen
/// <c>AtcApps.Brushes.Fluent.*</c> brush each: Fluent's own values in Light and Dark, readable text, and opaque,
/// visible strokes and text in a high-contrast theme.
/// </summary>
public sealed class FluentColorTests
{
    /// <summary>
    /// The Fluent colors with their Light and Dark values; <see langword="null"/> is the theme's ideal foreground.
    /// </summary>
    private static readonly Dictionary<string, (string? Light, string? Dark)> Expected = new(StringComparer.Ordinal)
    {
        ["TextPrimary"] = ("#E4000000", "#FFFFFFFF"),
        ["TextSecondary"] = ("#9E000000", "#C5FFFFFF"),
        ["TextTertiary"] = ("#72000000", "#87FFFFFF"),
        ["TextDisabled"] = ("#5C000000", "#5DFFFFFF"),
        ["TextOnAccentPrimary"] = (null, null),
        ["TextOnAccentSecondary"] = ("#B3FFFFFF", "#B3FFFFFF"),
        ["TextOnAccentDisabled"] = ("#FFFFFFFF", "#87FFFFFF"),
        ["AccentDisabled"] = ("#37000000", "#28FFFFFF"),
        ["ControlFillDefault"] = ("#B3FFFFFF", "#0FFFFFFF"),
        ["ControlFillSecondary"] = ("#80F9F9F9", "#15FFFFFF"),
        ["ControlFillTertiary"] = ("#4DF9F9F9", "#08FFFFFF"),
        ["ControlFillDisabled"] = ("#4DF9F9F9", "#0BFFFFFF"),
        ["ControlFillInputActive"] = ("#FFFFFFFF", "#B31E1E1E"),
        ["ControlStrokeDefault"] = ("#0F000000", "#12FFFFFF"),
        ["ControlStrokeSecondary"] = ("#29000000", "#18FFFFFF"),
        ["ControlStrokeOnAccentDefault"] = ("#14FFFFFF", "#14FFFFFF"),
        ["ControlStrokeOnAccentSecondary"] = ("#66000000", "#23000000"),
        ["ControlStrongStrokeDefault"] = ("#72000000", "#8BFFFFFF"),
        ["ControlStrongStrokeDisabled"] = ("#37000000", "#28FFFFFF"),
        ["ControlStrongFillDefault"] = ("#72000000", "#8BFFFFFF"),
        ["ControlStrongFillDisabled"] = ("#51000000", "#3FFFFFFF"),
        ["ControlSolidFillDefault"] = ("#FFFFFFFF", "#FF454545"),
        ["ControlAltFillSecondary"] = ("#06000000", "#19000000"),
        ["ControlAltFillTertiary"] = ("#0F000000", "#0BFFFFFF"),
        ["ControlAltFillQuarternary"] = ("#18000000", "#12FFFFFF"),
        ["SubtleFillSecondary"] = ("#09000000", "#0FFFFFFF"),
        ["SubtleFillTertiary"] = ("#06000000", "#0AFFFFFF"),
        ["CardBackgroundDefault"] = ("#B3FFFFFF", "#0DFFFFFF"),
        ["CardBackgroundSecondary"] = ("#80F6F6F6", "#08FFFFFF"),
        ["CardStrokeDefault"] = ("#0F000000", "#19000000"),
        ["SurfaceStrokeFlyout"] = ("#0F000000", "#33000000"),
        ["DividerStrokeDefault"] = ("#0F000000", "#15FFFFFF"),
        ["FocusStrokeOuter"] = ("#E4000000", "#FFFFFFFF"),
        ["FocusStrokeInner"] = ("#B3FFFFFF", "#B3000000"),
        ["LayerFillDefault"] = ("#80FFFFFF", "#4C3A3A3A"),
        ["SolidBackgroundBase"] = ("#FFF3F3F3", "#FF202020"),
        ["SolidBackgroundSecondary"] = ("#FFEEEEEE", "#FF1C1C1C"),
        ["SolidBackgroundTertiary"] = ("#FFF9F9F9", "#FF282828"),
        ["SolidBackgroundQuarternary"] = ("#FFFFFFFF", "#FF2C2C2C"),
        ["FlyoutBackground"] = ("#FFF9F9F9", "#FF2C2C2C"),
        ["SmokeFill"] = ("#4D000000", "#4D000000"),
        ["FlyoutShadow"] = ("#2E000000", "#80000000"),
        ["SystemFillSuccess"] = ("#FF0F7B0F", "#FF6CCB5F"),
        ["SystemFillCaution"] = ("#FF9D5D00", "#FFFCE100"),
        ["SystemFillCritical"] = ("#FFC42B1C", "#FFFF99A4"),
        ["SystemFillAttentionBackground"] = ("#80F6F6F6", "#08FFFFFF"),
        ["SystemFillSuccessBackground"] = ("#FFDFF6DD", "#FF393D1B"),
        ["SystemFillCautionBackground"] = ("#FFFFF4CE", "#FF433519"),
        ["SystemFillCriticalBackground"] = ("#FFFDE7E9", "#FF442726"),
    };

    public FluentColorTests()
    {
        _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
    }

    [StaTheory]
    [MemberData(nameof(DangerBrushTests.ThemeFiles), MemberType = typeof(DangerBrushTests))]
    public void Every_theme_has_every_fluent_color_and_frozen_brush(
        string theme)
    {
        var resources = LoadTheme(theme);

        foreach (var name in Expected.Keys)
        {
            var color = Assert.IsType<Color>(resources[$"AtcApps.Colors.Fluent.{name}"], exactMatch: false);
            var brush = Assert.IsType<SolidColorBrush>(resources[$"AtcApps.Brushes.Fluent.{name}"]);
            Assert.True(brush.IsFrozen, $"{theme}: {name}");
            Assert.Equal(color, brush.Color);
        }
    }

    [StaTheory]
    [MemberData(nameof(DangerBrushTests.ThemeFiles), MemberType = typeof(DangerBrushTests))]
    public void Every_theme_has_the_fluent_accent_fills_of_hover_and_pressed(
        string theme)
    {
        var resources = LoadTheme(theme);
        AssertAccentFills(resources, theme, requireFrozen: true);
    }

    [StaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_generated_theme_has_the_fluent_accent_fills_of_hover_and_pressed(
        bool isHighContrast)
    {
        var libraryTheme = RuntimeThemeGenerator.Current.GenerateRuntimeLibraryTheme(
            "Light",
            Colors.Orange,
            isHighContrast,
            new AtcAppsLibraryThemeProvider(registerAtThemeManager: false));

        Assert.NotNull(libraryTheme);

        // A theme made while the app runs keeps its brushes unfrozen, as it does every other brush.
        AssertAccentFills(libraryTheme.Resources, $"Light.Orange, high contrast {isHighContrast}", requireFrozen: false);
    }

    [StaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void The_light_and_dark_values_are_fluents(string baseColorScheme)
    {
        var resources = LoadTheme($"{baseColorScheme}.Blue");
        var idealForeground = (Color)resources["AtcApps.Colors.IdealForeground"];

        foreach (var (name, (light, dark)) in Expected)
        {
            var expected = (baseColorScheme == "Light" ? light : dark) is { } text
                ? (Color)ColorConverter.ConvertFromString(text)
                : idealForeground;

            Assert.True(
                expected == (Color)resources[$"AtcApps.Colors.Fluent.{name}"],
                $"{baseColorScheme}: {name} is {resources[$"AtcApps.Colors.Fluent.{name}"]}, not {expected}");
        }
    }

    [StaTheory]
    [MemberData(nameof(DangerBrushTests.ThemeFiles), MemberType = typeof(DangerBrushTests))]
    public void Fluent_text_is_readable_on_the_fluent_backgrounds(string theme)
    {
        var resources = LoadTheme(theme);
        Color Get(string key) => (Color)resources[key];

        var primary = Get("AtcApps.Colors.Fluent.TextPrimary");
        var secondary = Get("AtcApps.Colors.Fluent.TextSecondary");

        foreach (var background in new[] { "AtcApps.Colors.Fluent.SolidBackgroundBase", "AtcApps.Colors.Fluent.FlyoutBackground", "AtcApps.Colors.ThemeBackground" })
        {
            var under = Get(background);
            Assert.True(Contrast(Over(primary, under), under) >= 4.5, $"{theme}: TextPrimary on {background}");
        }

        var baseBackground = Get("AtcApps.Colors.Fluent.SolidBackgroundBase");
        Assert.True(Contrast(Over(secondary, baseBackground), baseBackground) >= 4.5, $"{theme}: TextSecondary on SolidBackgroundBase");
    }

    [StaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void A_generated_high_contrast_theme_has_opaque_visible_fluent_strokes_and_text(
        string baseColorScheme)
    {
        var libraryTheme = RuntimeThemeGenerator.Current.GenerateRuntimeLibraryTheme(
            baseColorScheme,
            Colors.Orange,
            isHighContrast: true,
            new AtcAppsLibraryThemeProvider(registerAtThemeManager: false));

        Assert.NotNull(libraryTheme);
        var resources = libraryTheme.Resources;
        var background = Assert.IsType<SolidColorBrush>(resources["AtcApps.Brushes.ThemeBackground"]).Color;
        var idealForeground = (Color)resources["AtcApps.Colors.IdealForeground"];

        foreach (var name in Expected.Keys.Where(IsHighContrastForeground))
        {
            var color = Assert.IsType<SolidColorBrush>(resources[$"AtcApps.Brushes.Fluent.{name}"]).Color;
            Assert.True(color.A == 255, $"{baseColorScheme}: {name} is {color}, not opaque");

            if (name.Contains("Disabled", StringComparison.Ordinal) || name == "FocusStrokeInner")
            {
                continue;
            }

            if (name.StartsWith("TextOnAccent", StringComparison.Ordinal))
            {
                // Windows picks the highlight and highlight text colors of a high-contrast theme as a readable pair.
                Assert.True(color == idealForeground, $"{baseColorScheme}: {name} is {color}, not the highlight text color");
            }
            else
            {
                var minimum = name.Contains("Text", StringComparison.Ordinal) ? 4.5 : 3;
                Assert.True(Contrast(color, background) >= minimum, $"{baseColorScheme}: {name} on the theme background");
            }
        }
    }

    [StaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void A_generated_high_contrast_theme_has_no_flyout_shadow(
        string baseColorScheme)
    {
        var libraryTheme = RuntimeThemeGenerator.Current.GenerateRuntimeLibraryTheme(
            baseColorScheme,
            Colors.Orange,
            isHighContrast: true,
            new AtcAppsLibraryThemeProvider(registerAtThemeManager: false));

        Assert.NotNull(libraryTheme);
        Assert.Equal(0, ((Color)libraryTheme.Resources["AtcApps.Colors.Fluent.FlyoutShadow"]).A);
        Assert.Equal(0, Assert.IsType<SolidColorBrush>(libraryTheme.Resources["AtcApps.Brushes.Fluent.FlyoutShadow"]).Color.A);
    }

    /// <summary>
    /// Whether the Fluent color is drawn as a line, text or a glyph, which a high-contrast theme keeps opaque and
    /// readable: the strokes, the text and the status glyphs (<c>SystemFill*</c> without <c>Background</c>).
    /// </summary>
    private static bool IsHighContrastForeground(string name)
        => name.Contains("Stroke", StringComparison.Ordinal) ||
           name.Contains("Text", StringComparison.Ordinal) ||
           (name.StartsWith("SystemFill", StringComparison.Ordinal) && !name.EndsWith("Background", StringComparison.Ordinal));

    /// <summary>
    /// Fluent's secondary and tertiary accent fills, of the hover and pressed accent button: the accent at 90 % and
    /// 80 % opacity.
    /// </summary>
    private static void AssertAccentFills(
        ResourceDictionary resources,
        string theme,
        bool requireFrozen)
    {
        var accent = (Color)resources["AtcApps.Colors.AccentBase"];

        foreach (var (name, opacity) in new[] { ("AccentSecondary", 0.9), ("AccentTertiary", 0.8) })
        {
            var brush = Assert.IsType<SolidColorBrush>(resources[$"AtcApps.Brushes.Fluent.{name}"]);
            Assert.True(brush.IsFrozen || !requireFrozen, $"{theme}: {name} is not frozen");
            Assert.True(brush.Color == accent, $"{theme}: {name} is {brush.Color}, not the accent {accent}");
            Assert.Equal(opacity, brush.Opacity, 3);
        }
    }

    private static ResourceDictionary LoadTheme(string theme)
    {
        ArgumentNullException.ThrowIfNull(theme);
        return new ResourceDictionary
        {
            Source = new Uri($"pack://application:,,,/Atc.Wpf.Theming;component/Styles/Themes/{theme}.xaml", UriKind.Absolute),
        };
    }

    /// <summary>
    /// The color seen when <paramref name="color"/> is drawn over the opaque <paramref name="background"/>.
    /// </summary>
    private static Color Over(
        Color color,
        Color background)
    {
        var alpha = color.A / 255d;
        byte Mix(
            byte top,
            byte bottom)
            => (byte)System.Math.Round((top * alpha) + (bottom * (1 - alpha)));
        return Color.FromRgb(Mix(color.R, background.R), Mix(color.G, background.G), Mix(color.B, background.B));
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