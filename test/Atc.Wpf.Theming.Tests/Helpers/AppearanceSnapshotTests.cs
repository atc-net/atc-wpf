namespace Atc.Wpf.Theming.Tests.Helpers;

/// <summary>
/// AppearanceSnapshot captures the theme, the Windows settings it follows, the language and the format, and applies
/// them again: Cancel in a settings dialog after a preview, or saved settings at start-up. The application and the
/// language are the process's, so the app tests run in processes of their own.
/// </summary>
public sealed class AppearanceSnapshotTests
{
    [Fact]
    public void Without_an_application_the_snapshot_has_no_theme()
    {
        Assert.SkipWhen(Application.Current is not null, "An Application exists in this test host.");

        // Act
        var snapshot = AppearanceSnapshot.Capture();

        // Assert
        Assert.Null(snapshot.ThemeName);
        Assert.Equal(Atc.Wpf.Translation.CultureManager.UiCulture.Name, snapshot.UiCulture?.Name);
        Assert.Equal(Atc.Wpf.Translation.CultureManager.FormatCulturePolicy, snapshot.FormatCulturePolicy);
    }

    [Fact]
    public Task In_an_app_Cancel_after_a_preview_brings_the_look_back()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_in_an_app_Cancel_after_a_preview_brings_the_look_back));

    [Fact]
    public void Inside_in_an_app_Cancel_after_a_preview_brings_the_look_back()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        var (captured, previewed, theme, themeSync, language, format) = StaRunner.Run(() =>
        {
            // Arrange
            var application = CreateApplication("Light.Blue");
            Atc.Wpf.Translation.CultureManager.FormatCulturePolicy = Atc.Wpf.Translation.FormatCulturePolicy.FollowLanguage;
            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("en-US");
            var before = AppearanceSnapshot.Capture();

            // The settings dialog previews: another theme, following Windows' app mode, and Danish.
            WindowsThemeSync.Mode = WindowsThemeSyncMode.AppMode;
            ThemeManagerHelper.SetThemeAndAccent(application, "Dark.Green");
            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK");
            var preview = ThemeManager.Current.DetectTheme(application)?.Name;

            // Act
            before.Apply();

            return (
                before.ThemeName,
                preview,
                ThemeManager.Current.DetectTheme(application)?.Name,
                WindowsThemeSync.Mode,
                Atc.Wpf.Translation.CultureManager.UiCulture.Name,
                Atc.Wpf.Translation.CultureManager.FormatCulture.Name);
        });

        // Assert
        Assert.Equal("Light.Blue", captured);
        Assert.Equal("Dark.Green", previewed);
        Assert.Equal("Light.Blue", theme);
        Assert.Equal(WindowsThemeSyncMode.None, themeSync);
        Assert.Equal("en-US", language);
        Assert.Equal("en-US", format);
    }

    /// <summary>
    /// A fixed format apart from the language (German numbers in an English app) comes back too, also when the preview
    /// made the format follow the language.
    /// </summary>
    [Fact]
    public Task In_an_app_a_fixed_format_comes_back_with_its_policy()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_in_an_app_a_fixed_format_comes_back_with_its_policy));

    [Fact]
    public void Inside_in_an_app_a_fixed_format_comes_back_with_its_policy()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        var (policy, language, format) = StaRunner.Run(() =>
        {
            // Arrange
            CreateApplication("Light.Blue");
            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("en-US");
            Atc.Wpf.Translation.CultureManager.FormatCulturePolicy = Atc.Wpf.Translation.FormatCulturePolicy.Fixed;
            Atc.Wpf.Translation.CultureManager.SetBackendCulture(new CultureInfo("de-DE"));
            var before = AppearanceSnapshot.Capture();

            Atc.Wpf.Translation.CultureManager.FormatCulturePolicy = Atc.Wpf.Translation.FormatCulturePolicy.FollowLanguage;
            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK");

            // Act
            before.Apply();

            return (
                Atc.Wpf.Translation.CultureManager.FormatCulturePolicy,
                Atc.Wpf.Translation.CultureManager.UiCulture.Name,
                Atc.Wpf.Translation.CultureManager.FormatCulture.Name);
        });

        // Assert
        Assert.Equal(Atc.Wpf.Translation.FormatCulturePolicy.Fixed, policy);
        Assert.Equal("en-US", language);
        Assert.Equal("de-DE", format);
    }

    /// <summary>
    /// Saved settings at start-up: only what is given is applied.
    /// </summary>
    [Fact]
    public Task In_an_app_saved_settings_apply_only_what_they_hold()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_in_an_app_saved_settings_apply_only_what_they_hold));

    [Fact]
    public void Inside_in_an_app_saved_settings_apply_only_what_they_hold()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        var (theme, language, policy, unknownLeft) = StaRunner.Run(() =>
        {
            // Arrange
            var application = CreateApplication("Light.Blue");
            Atc.Wpf.Translation.CultureManager.FormatCulturePolicy = Atc.Wpf.Translation.FormatCulturePolicy.Regional;
            var saved = new AppearanceSnapshot
            {
                BaseColorScheme = "Dark",
                ColorScheme = "Teal",
                UiCulture = new CultureInfo("da-DK"),
            };

            // Act
            saved.Apply();
            var applied = ThemeManager.Current.DetectTheme(application)?.Name;
            new AppearanceSnapshot { BaseColorScheme = "Dark", ColorScheme = "NoSuchAccent" }.Apply();

            return (
                applied,
                Atc.Wpf.Translation.CultureManager.UiCulture.Name,
                Atc.Wpf.Translation.CultureManager.FormatCulturePolicy,
                ThemeManager.Current.DetectTheme(application)?.Name);
        });

        // Assert
        Assert.Equal("Dark.Teal", theme);
        Assert.Equal("da-DK", language);
        Assert.Equal(Atc.Wpf.Translation.FormatCulturePolicy.Regional, policy);
        Assert.Equal("Dark.Teal", unknownLeft);
    }

    private static Application CreateApplication(string theme)
    {
        var application = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        application.Resources.MergedDictionaries.Add(new ResourceDictionary
        {
            Source = new Uri("pack://application:,,,/Atc.Wpf.Theming;component/Styles/Default.xaml", UriKind.Absolute),
        });
        ThemeManagerHelper.SetThemeAndAccent(application, theme);
        return application;
    }
}