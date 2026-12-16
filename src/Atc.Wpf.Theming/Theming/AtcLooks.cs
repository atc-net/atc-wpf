namespace Atc.Wpf.Theming.Theming;

/// <summary>
/// The resource dictionaries of each <see cref="AtcLook"/>, and the look of a resource dictionary.
/// </summary>
/// <remarks>
/// An app chooses its look by the Atc.Wpf.Theming dictionary it merges: <c>Styles/Default.xaml</c> for the
/// <see cref="AtcLook.Classic"/> look, <c>Styles/Fluent.xaml</c> for the <see cref="AtcLook.Fluent"/> look.
/// </remarks>
public static class AtcLooks
{
    private const string ThemingStyles = "pack://application:,,,/Atc.Wpf.Theming;component/Styles/";
    private const string FluentStyles = "Atc.Wpf.Theming;component/Styles/Fluent";

    /// <summary>
    /// Gets the Atc.Wpf.Theming dictionary an app merges for <paramref name="look"/>: the theme, the fonts and the
    /// styles of the standard WPF controls.
    /// </summary>
    /// <param name="look">The look.</param>
    /// <returns>The pack URI of the dictionary.</returns>
    public static Uri GetThemingDictionary(AtcLook look)
        => look switch
        {
            AtcLook.Classic => new Uri(ThemingStyles + "Default.xaml", UriKind.Absolute),
            AtcLook.Fluent => new Uri(ThemingStyles + "Fluent.xaml", UriKind.Absolute),
            _ => throw new ArgumentOutOfRangeException(nameof(look), look, message: null),
        };

    /// <summary>
    /// Gets the look of <paramref name="resources"/>: <see cref="AtcLook.Fluent"/> when a Fluent dictionary of
    /// Atc.Wpf.Theming is merged into it at any depth, otherwise <see cref="AtcLook.Classic"/>.
    /// </summary>
    /// <param name="resources">The resources, such as the application's.</param>
    /// <returns>The look.</returns>
    public static AtcLook GetLook(ResourceDictionary resources)
    {
        ArgumentNullException.ThrowIfNull(resources);

        return HasFluentDictionary(resources)
            ? AtcLook.Fluent
            : AtcLook.Classic;
    }

    private static bool HasFluentDictionary(ResourceDictionary resources)
    {
        foreach (var merged in resources.MergedDictionaries)
        {
            if (merged.Source is { } source &&
                source.OriginalString.Contains(FluentStyles, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (HasFluentDictionary(merged))
            {
                return true;
            }
        }

        return false;
    }
}