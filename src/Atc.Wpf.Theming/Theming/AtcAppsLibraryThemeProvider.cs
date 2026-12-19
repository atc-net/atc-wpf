namespace Atc.Wpf.Theming.Theming;

/// <summary>
/// The library theme provider that supplies the Atc.Wpf.Theming themes and runtime color scheme values
/// (accent, highlight, ideal foreground and high-contrast colors) to the theme manager.
/// </summary>
public sealed class AtcAppsLibraryThemeProvider : LibraryThemeProvider
{
    /// <summary>
    /// Gets the shared instance of the provider, registered with the theme manager.
    /// </summary>
    /// <remarks>
    /// A registration that fails (the theme manager's themes shown in a list on another thread, for example) does not
    /// break the type: it is reported in the trace and tried again by <see cref="EnsureRegistered"/>, by the next
    /// provider made, and when Atc's theme resources are loaded again.
    /// </remarks>
    public static readonly AtcAppsLibraryThemeProvider Instance = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="AtcAppsLibraryThemeProvider"/> class
    /// and registers it with the theme manager, unless an Atc provider is registered already.
    /// </summary>
    public AtcAppsLibraryThemeProvider()
        : this(registerAtThemeManager: true)
    {
    }

    internal AtcAppsLibraryThemeProvider(bool registerAtThemeManager)
        : base(registerAtThemeManager: false)
    {
        if (registerAtThemeManager)
        {
            _ = Registration.Atc.TryRun(() => ThemeManager.Current.RegisterLibraryThemeProvider(this));
        }
    }

    /// <summary>
    /// Registers Atc's themes with the theme manager unless they are, and tries again after a registration that failed.
    /// </summary>
    /// <remarks>
    /// Touching <see cref="Instance"/> registers the provider too; call this where a failure must be tried again, such
    /// as at start-up on the app's UI thread when a splash screen's thread may have touched the theme manager first.
    /// </remarks>
    /// <returns><see langword="true"/> when Atc's themes are registered.</returns>
    public static bool EnsureRegistered()
    {
        var provider = Instance;
        return Registration.Atc.TryRun(() => ThemeManager.Current.RegisterLibraryThemeProvider(provider));
    }

    /// <inheritdoc />
    public override void FillColorSchemeValues(
        Dictionary<string, string> values,
        RuntimeThemeColorValues colorValues)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(colorValues);

        values.Add("AtcApps.Colors.AccentBase", colorValues.AccentBaseColor.ToString(GlobalizationConstants.EnglishCultureInfo));
        values.Add("AtcApps.Colors.Accent", colorValues.AccentColor80.ToString(GlobalizationConstants.EnglishCultureInfo));
        values.Add("AtcApps.Colors.Accent2", colorValues.AccentColor60.ToString(GlobalizationConstants.EnglishCultureInfo));
        values.Add("AtcApps.Colors.Accent3", colorValues.AccentColor40.ToString(GlobalizationConstants.EnglishCultureInfo));
        values.Add("AtcApps.Colors.Accent4", colorValues.AccentColor20.ToString(GlobalizationConstants.EnglishCultureInfo));

        values.Add("AtcApps.Colors.Highlight", colorValues.HighlightColor.ToString(GlobalizationConstants.EnglishCultureInfo));
        values.Add("AtcApps.Colors.IdealForeground", colorValues.IdealForegroundColor.ToString(GlobalizationConstants.EnglishCultureInfo));

        // These values are applied before the base color scheme's, so the high-contrast colors win.
        if (colorValues.Options.IsHighContrast &&
            colorValues.Options.BaseColorScheme is not null)
        {
            HighContrastColorScheme.Fill(
                values,
                colorValues.Options.BaseColorScheme.Values,
                HighContrastPalette.FromSystemColors());
        }
    }

    /// <inheritdoc />
    public override void PrepareRuntimeThemeResourceDictionary(
        RuntimeThemeGenerator runtimeThemeGenerator,
        ResourceDictionary resourceDictionary,
        RuntimeThemeColorValues runtimeThemeColorValues)
    {
        ArgumentNullException.ThrowIfNull(resourceDictionary);
        ArgumentNullException.ThrowIfNull(runtimeThemeColorValues);

        base.PrepareRuntimeThemeResourceDictionary(runtimeThemeGenerator, resourceDictionary, runtimeThemeColorValues);

        if (runtimeThemeColorValues.Options.IsHighContrast)
        {
            HighContrastColorScheme.MakeBordersVisible(resourceDictionary, HighContrastPalette.FromSystemColors());
        }
    }

    /// <summary>
    /// Apart from the provider's own type initializer, so the state is there before Instance is made.
    /// </summary>
    private static class Registration
    {
        public static readonly RetryingRegistration Atc = new("Registering Atc's themes with the theme manager");
    }
}