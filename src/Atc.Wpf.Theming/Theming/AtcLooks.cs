namespace Atc.Wpf.Theming.Theming;

/// <summary>
/// The resource dictionaries of each <see cref="AtcLook"/>, and the look of a resource dictionary.
/// </summary>
/// <remarks>
/// An app chooses its look by the Atc.Wpf.Theming dictionary it merges: <c>Styles/Default.xaml</c> for the
/// <see cref="AtcLook.Classic"/> look, <c>Styles/Fluent.xaml</c> for the <see cref="AtcLook.Fluent"/> look. The
/// Atc.Wpf.Controls and Atc.Wpf.Components dictionaries of the same look follow it (<see cref="GetStyleDictionaries"/>).
/// A view that merges a Classic dictionary into its own resources follows the look with
/// <see cref="FollowLookProperty"/>.
/// </remarks>
public static partial class AtcLooks
{
    private const string ThemingStyles = "pack://application:,,,/Atc.Wpf.Theming;component/Styles/";
    private const string ControlsStyles = "pack://application:,,,/Atc.Wpf.Controls;component/Styles/";
    private const string ComponentsStyles = "pack://application:,,,/Atc.Wpf.Components;component/Styles/";
    private const string FluentStyles = "Atc.Wpf.Theming;component/Styles/Fluent";
    internal const string LookKey = "AtcApps.Look";

    private static readonly IReadOnlyList<Uri> ClassicStyleDictionaries = new ReadOnlyCollection<Uri>(
    [
        GetThemingDictionary(AtcLook.Classic),
        new Uri(ControlsStyles + "Controls.xaml", UriKind.Absolute),
        new Uri(ComponentsStyles + "Controls.xaml", UriKind.Absolute),
    ]);

    private static readonly IReadOnlyList<Uri> FluentStyleDictionaries = new ReadOnlyCollection<Uri>(
    [
        GetThemingDictionary(AtcLook.Fluent),
        new Uri(ControlsStyles + "Fluent.xaml", UriKind.Absolute),
        new Uri(ComponentsStyles + "Fluent.xaml", UriKind.Absolute),
    ]);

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
    /// Gets the Atc style dictionaries an app merges for <paramref name="look"/>, in the order they are merged: the
    /// Atc.Wpf.Theming dictionary (<see cref="GetThemingDictionary"/>), then the Atc.Wpf.Controls and the
    /// Atc.Wpf.Components dictionary of the look.
    /// </summary>
    /// <remarks>
    /// The Classic look is <c>Styles/Default.xaml</c> of Atc.Wpf.Theming and <c>Styles/Controls.xaml</c> of
    /// Atc.Wpf.Controls and Atc.Wpf.Components; the Fluent look is <c>Styles/Fluent.xaml</c> of each. An app that does
    /// not reference Atc.Wpf.Controls or Atc.Wpf.Components leaves out their dictionaries.
    /// </remarks>
    /// <param name="look">The look.</param>
    /// <returns>The pack URIs of the dictionaries.</returns>
    public static IReadOnlyList<Uri> GetStyleDictionaries(AtcLook look)
        => look switch
        {
            AtcLook.Classic => ClassicStyleDictionaries,
            AtcLook.Fluent => FluentStyleDictionaries,
            _ => throw new ArgumentOutOfRangeException(nameof(look), look, message: null),
        };

    /// <summary>
    /// Gets the look of <paramref name="resources"/>: <see cref="AtcLook.Fluent"/> when a Fluent dictionary of
    /// Atc.Wpf.Theming is merged into it at any depth, otherwise <see cref="AtcLook.Classic"/>.
    /// </summary>
    /// <remarks>
    /// The look is the one of the Atc.Wpf.Theming dictionary, which holds the base styles of the standard WPF controls
    /// and the look's sizes and fonts: the <c>Styles/Fluent.xaml</c> of Atc.Wpf.Controls or Atc.Wpf.Components merged
    /// without it does not make the resources Fluent.
    /// </remarks>
    /// <param name="resources">The resources, such as the application's.</param>
    /// <returns>The look.</returns>
    public static AtcLook GetLook(ResourceDictionary resources)
    {
        ArgumentNullException.ThrowIfNull(resources);

        return HasFluentDictionary(resources)
            ? AtcLook.Fluent
            : AtcLook.Classic;
    }

    /// <summary>
    /// Finds the look in force where <paramref name="element"/> is: <see cref="AtcLook.Fluent"/> when the Fluent look's
    /// marker is found from it, otherwise <see cref="AtcLook.Classic"/>.
    /// </summary>
    /// <remarks>
    /// The marker is the resource <c>AtcApps.Look</c> in the Fluent sizes (<c>Styles/Fluent/Sizes.xaml</c>), which every
    /// Fluent dictionary merges; the Classic look has none. It is looked up as a resource is: in the element's own
    /// resources, its ancestors', its window's and the application's. A view that merges a dictionary of its own look
    /// (a button dictionary, say) asks with it which one to merge.
    /// </remarks>
    /// <param name="element">The element.</param>
    /// <returns>The look.</returns>
    public static AtcLook FindLook(FrameworkElement element)
    {
        ArgumentNullException.ThrowIfNull(element);

        return element.TryFindResource(LookKey) is AtcLook.Fluent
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