namespace Atc.Wpf.Theming.Tests.Styles;

/// <summary>
/// Every theme has <c>AtcApps.Brushes.SecondaryText</c>, readable on the theme background and dimmer than the text,
/// and the heading, subheading and caption <see cref="TextBlock"/> styles size and dim their text the same in every app.
/// </summary>
public sealed class TextStyleTests
{
    public TextStyleTests()
    {
        _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
    }

    [StaTheory]
    [MemberData(nameof(DangerBrushTests.ThemeFiles), MemberType = typeof(DangerBrushTests))]
    public void Every_theme_has_a_secondary_text_brush_readable_on_its_background(
        string theme)
    {
        ArgumentNullException.ThrowIfNull(theme);

        // Arrange
        var resources = new ResourceDictionary
        {
            Source = new Uri($"pack://application:,,,/Atc.Wpf.Theming;component/Styles/Themes/{theme}.xaml", UriKind.Absolute),
        };

        // Act
        var secondary = Assert.IsType<SolidColorBrush>(resources["AtcApps.Brushes.SecondaryText"]);
        var background = Assert.IsType<SolidColorBrush>(resources["AtcApps.Brushes.ThemeBackground"]).Color;
        var text = Assert.IsType<SolidColorBrush>(resources["AtcApps.Brushes.ThemeForeground"]).Color;

        // Assert
        Assert.True(secondary.IsFrozen, theme);
        Assert.True(Contrast(secondary.Color, background) >= 4.5, $"{theme}: SecondaryText on the theme background");
        Assert.True(Contrast(secondary.Color, background) < Contrast(text, background), $"{theme}: SecondaryText dimmer than the text");
        Assert.Equal(secondary.Color, (Color)resources["AtcApps.Colors.SecondaryText"]);
    }

    [StaTheory]
    [InlineData("Light", false)]
    [InlineData("Dark", false)]
    [InlineData("Light", true)]
    [InlineData("Dark", true)]
    public void A_generated_theme_has_a_readable_secondary_text_brush(
        string baseColorScheme,
        bool isHighContrast)
    {
        // Act
        var libraryTheme = RuntimeThemeGenerator.Current.GenerateRuntimeLibraryTheme(
            baseColorScheme,
            Colors.Orange,
            isHighContrast,
            new AtcAppsLibraryThemeProvider(registerAtThemeManager: false));

        // Assert
        Assert.NotNull(libraryTheme);
        var secondary = Assert.IsType<SolidColorBrush>(libraryTheme.Resources["AtcApps.Brushes.SecondaryText"]).Color;
        var background = Assert.IsType<SolidColorBrush>(libraryTheme.Resources["AtcApps.Brushes.ThemeBackground"]).Color;
        Assert.True(Contrast(secondary, background) >= 4.5, $"{baseColorScheme} {isHighContrast}: SecondaryText on the theme background");
    }

    [StaTheory]
    [InlineData("Light.Blue")]
    [InlineData("Dark.Blue")]
    public void Headings_are_larger_and_captions_small_and_secondary(
        string theme)
    {
        // Arrange
        var resources = ThemedWindow.CreateResources(theme);
        resources.MergedDictionaries.Add(new ResourceDictionary
        {
            Source = new Uri("pack://application:,,,/Atc.Wpf.Theming;component/Styles/Fonts.xaml", UriKind.Absolute),
        });
        var heading = new TextBlock { Text = "Findings", Style = (Style)resources["AtcApps.Styles.TextBlock.Heading"] };
        var subheading = new TextBlock { Text = "Duplicates", Style = (Style)resources["AtcApps.Styles.TextBlock.Subheading"] };
        var caption = new TextBlock { Text = "3 files", Style = (Style)resources["AtcApps.Styles.TextBlock.Caption"] };
        var body = new TextBlock { Text = "Body" };

        // Act
        var window = ThemedWindow.Show(resources, new StackPanel { Children = { heading, subheading, body, caption } });

        try
        {
            // Assert
            Assert.Equal(20d, heading.FontSize);
            Assert.Equal(16d, subheading.FontSize);
            Assert.Equal(11d, caption.FontSize);
            Assert.Equal(FontWeights.SemiBold, heading.FontWeight);
            Assert.Equal(FontWeights.SemiBold, subheading.FontWeight);
            Assert.Equal(FontWeights.Normal, caption.FontWeight);
            Assert.Equal(
                ((SolidColorBrush)resources["AtcApps.Brushes.SecondaryText"]).Color,
                Assert.IsType<SolidColorBrush>(caption.Foreground).Color);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void Headings_are_larger_and_captions_small_and_secondary_in_the_fluent_look(
        string baseColor)
    {
        // Arrange
        var heading = Styled("Findings", "AtcApps.Styles.TextBlock.Heading");
        var subheading = Styled("Duplicates", "AtcApps.Styles.TextBlock.Subheading");
        var caption = Styled("3 files", "AtcApps.Styles.TextBlock.Caption");
        var body = new TextBlock { Text = "Body" };

        // Act
        using var host = OffScreenHost.Show(
            new StackPanel { Children = { heading, subheading, body, caption } },
            new OffScreenHostOptions { Look = AtcLook.Fluent, ThemeBaseColor = baseColor });

        // Assert: WinUI's type ramp (Subtitle, Body Large strong, Caption) and its secondary text for the caption.
        Assert.Equal(20d, heading.FontSize);
        Assert.Equal(16d, subheading.FontSize);
        Assert.Equal(12d, caption.FontSize);
        Assert.Equal(FontWeights.SemiBold, heading.FontWeight);
        Assert.Equal(FontWeights.SemiBold, subheading.FontWeight);
        Assert.Equal(FontWeights.Normal, caption.FontWeight);

        var secondary = (Color)host.Window.FindResource("AtcApps.Colors.Fluent.TextSecondary");
        var primary = (Color)host.Window.FindResource("AtcApps.Colors.Fluent.TextPrimary");
        var background = Assert.IsType<SolidColorBrush>(host.Window.Background, exactMatch: false).Color;
        Assert.Equal(secondary, Assert.IsType<SolidColorBrush>(caption.Foreground, exactMatch: false).Color);
        Assert.True(Contrast(Over(secondary, background), background) >= 4.5, $"{baseColor}: the caption on the window background");
        Assert.True(Contrast(Over(secondary, background), background) < Contrast(Over(primary, background), background), $"{baseColor}: the caption dimmer than the text");
    }

    private static TextBlock Styled(
        string text,
        string styleKey)
    {
        var textBlock = new TextBlock { Text = text };
        textBlock.SetResourceReference(FrameworkElement.StyleProperty, styleKey);
        return textBlock;
    }

    /// <summary>
    /// The color a see-through Fluent text color shows on <paramref name="background"/>.
    /// </summary>
    private static Color Over(
        Color color,
        Color background)
    {
        var alpha = color.A / 255d;
        return Color.FromRgb(
            (byte)System.Math.Round((color.R * alpha) + (background.R * (1 - alpha))),
            (byte)System.Math.Round((color.G * alpha) + (background.G * (1 - alpha))),
            (byte)System.Math.Round((color.B * alpha) + (background.B * (1 - alpha))));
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