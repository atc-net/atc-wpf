namespace Atc.Wpf.Theming.Helpers;

/// <summary>
/// The look of the app at one moment: its theme, which Windows settings it follows, its language and the format of
/// numbers and dates. Capture it before a settings dialog previews another look, and apply it again on Cancel; or make
/// one from saved settings and apply it at start-up.
/// </summary>
/// <remarks>
/// <para>
/// Atc's theme, accent and language selectors change the app as soon as the user picks. A settings dialog with Cancel
/// captures the look when it opens, lets the selectors preview, and on Cancel applies the snapshot:
/// </para>
/// <code>
/// var before = AppearanceSnapshot.Capture();   // when the dialog opens
/// ...
/// before.Apply();                               // on Cancel
/// var chosen = AppearanceSnapshot.Capture();   // on Save: what to save
/// </code>
/// <para>
/// A value that is <see langword="null"/> is left as it is by <see cref="Apply"/>, so a snapshot made from saved
/// settings can hold only the theme and the language.
/// </para>
/// </remarks>
public sealed class AppearanceSnapshot
{
    private Theme? capturedTheme;

    /// <summary>
    /// Gets the base color scheme of the theme, <c>Light</c> or <c>Dark</c>; <see langword="null"/> leaves the theme alone.
    /// </summary>
    public string? BaseColorScheme { get; init; }

    /// <summary>
    /// Gets the accent of the theme, such as <c>Blue</c>; <see langword="null"/> leaves the theme alone.
    /// </summary>
    public string? ColorScheme { get; init; }

    /// <summary>
    /// Gets the name of the theme, such as <c>Dark.Blue</c>, or <see langword="null"/> without both parts.
    /// </summary>
    public string? ThemeName
        => string.IsNullOrEmpty(BaseColorScheme) || string.IsNullOrEmpty(ColorScheme)
            ? null
            : $"{BaseColorScheme}.{ColorScheme}";

    /// <summary>
    /// Gets which Windows settings the theme follows (<see cref="WindowsThemeSync.Mode"/>); <see langword="null"/>
    /// leaves it as it is.
    /// </summary>
    public WindowsThemeSyncMode? ThemeSync { get; init; }

    /// <summary>
    /// Gets the language of the app (<see cref="CultureManager.UiCulture"/>); <see langword="null"/> leaves it as it is.
    /// </summary>
    public CultureInfo? UiCulture { get; init; }

    /// <summary>
    /// Gets what numbers and dates are formatted in when the language changes
    /// (<see cref="CultureManager.FormatCulturePolicy"/>); <see langword="null"/> leaves it as it is.
    /// </summary>
    public FormatCulturePolicy? FormatCulturePolicy { get; init; }

    /// <summary>
    /// Gets the culture numbers and dates are formatted in (<see cref="CultureManager.FormatCulture"/>). Applied only
    /// with <see cref="Translation.FormatCulturePolicy.Fixed"/>: the other policies make it from the language or
    /// Windows' regional format.
    /// </summary>
    public CultureInfo? FormatCulture { get; init; }

    /// <summary>
    /// Captures the app's look now: the theme of <see cref="Application.Current"/> (none without an application), the
    /// Windows settings the theme follows, the language and the format.
    /// </summary>
    /// <returns>The snapshot.</returns>
    public static AppearanceSnapshot Capture()
    {
        var application = Application.Current;
        var theme = application is null
            ? null
            : application.Dispatcher.CheckAccess()
                ? ThemeManager.Current.DetectTheme(application)
                : application.Dispatcher.Invoke(() => ThemeManager.Current.DetectTheme(application));

        return new AppearanceSnapshot
        {
            BaseColorScheme = theme?.BaseColorScheme,
            ColorScheme = theme?.ColorScheme,
            ThemeSync = WindowsThemeSync.Mode,
            UiCulture = CultureManager.UiCulture,
            FormatCulturePolicy = CultureManager.FormatCulturePolicy,
            FormatCulture = CultureManager.FormatCulture,
            capturedTheme = theme,
        };
    }

    /// <summary>
    /// Applies the look: the theme, then the Windows settings it follows, then the format policy, the language and the
    /// format. What is already so, and what is <see langword="null"/>, is left alone, so nothing is raised for it.
    /// </summary>
    /// <remarks>
    /// The theme needs <see cref="Application.Current"/>; without one, only the language and the format are applied.
    /// A theme that isn't known (such as a theme made from a Windows accent before it is made again) is written to the
    /// trace and left. From another thread, the work is handed to the application's thread.
    /// </remarks>
    public void Apply()
    {
        var application = Application.Current;
        if (application is not null &&
            !application.Dispatcher.CheckAccess())
        {
            application.Dispatcher.Invoke(Apply);
            return;
        }

        if (application is not null)
        {
            ApplyTheme(application);
        }

        if (ThemeSync is { } themeSync &&
            WindowsThemeSync.Mode != themeSync)
        {
            WindowsThemeSync.Mode = themeSync;
        }

        ApplyCultures();
    }

    private void ApplyTheme(Application application)
    {
        if (ThemeName is not { } themeName ||
            string.Equals(ThemeManager.Current.DetectTheme(application)?.Name, themeName, StringComparison.Ordinal))
        {
            return;
        }

        // The captured theme itself, so a theme made from a Windows accent comes back as it was.
        var theme = capturedTheme is not null && string.Equals(capturedTheme.Name, themeName, StringComparison.Ordinal)
            ? capturedTheme
            : ThemeManager.Current.GetTheme(themeName);

        if (theme is null)
        {
            Trace.TraceWarning($"{nameof(AppearanceSnapshot)}: the theme '{themeName}' is not known, so the theme was left as it is.");
            return;
        }

        ThemeManager.Current.ChangeTheme(application, theme);
    }

    private void ApplyCultures()
    {
        if (FormatCulturePolicy is { } policy &&
            CultureManager.FormatCulturePolicy != policy)
        {
            CultureManager.FormatCulturePolicy = policy;
        }

        if (UiCulture is not null &&
            !string.Equals(CultureManager.UiCulture.Name, UiCulture.Name, StringComparison.Ordinal))
        {
            CultureManager.UiCulture = UiCulture;
        }

        if (FormatCulture is not null &&
            CultureManager.FormatCulturePolicy == Translation.FormatCulturePolicy.Fixed &&
            !string.Equals(CultureManager.FormatCulture.Name, FormatCulture.Name, StringComparison.Ordinal))
        {
            CultureManager.SetBackendCulture(FormatCulture);
        }
    }
}