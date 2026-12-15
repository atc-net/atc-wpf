namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// The country flags embedded in Atc.Wpf.Controls (the ones <see cref="CountrySelector"/> and
/// <see cref="LanguageSelector"/> show), for an app's own controls: a segment, a list item, a menu.
/// </summary>
/// <remarks>
/// The images are loaded once, shared with the selectors, and frozen, so they can be used on any thread.
/// </remarks>
public static class CountryFlags
{
    private static readonly ConcurrentDictionary<RenderFlagIndicatorType, Dictionary<string, BitmapImage>> FlagsByCode = new();

    /// <summary>
    /// Gets the flag of a country.
    /// </summary>
    /// <param name="countryCode">The ISO 3166 two-letter country code, such as "DE" or "dk" (case is ignored).</param>
    /// <param name="flagType">The look of the flag.</param>
    /// <returns>
    /// The frozen flag image, or <see langword="null"/> when there is no flag for the code or the type is
    /// <see cref="RenderFlagIndicatorType.None"/>.
    /// </returns>
    public static ImageSource? Get(
        string? countryCode,
        RenderFlagIndicatorType flagType = RenderFlagIndicatorType.Flat16)
    {
        if (flagType == RenderFlagIndicatorType.None ||
            string.IsNullOrWhiteSpace(countryCode))
        {
            return null;
        }

        return GetFlagsByCode(flagType).TryGetValue(countryCode.Trim(), out var flag)
            ? flag
            : null;
    }

    /// <summary>
    /// Gets the country codes there is a flag for.
    /// </summary>
    /// <param name="flagType">The look of the flags.</param>
    /// <returns>The upper-case ISO 3166 two-letter codes, sorted; empty for <see cref="RenderFlagIndicatorType.None"/>.</returns>
    public static IReadOnlyCollection<string> CountryCodes(
        RenderFlagIndicatorType flagType = RenderFlagIndicatorType.Flat16)
        => flagType == RenderFlagIndicatorType.None
            ? []
            : GetFlagsByCode(flagType).Keys
                .Order(StringComparer.Ordinal)
                .ToList();

    private static Dictionary<string, BitmapImage> GetFlagsByCode(
        RenderFlagIndicatorType flagType)
        => FlagsByCode.GetOrAdd(
            flagType,
            static type => ResourceHelper
                .GetFlags(type)
                .ToDictionary(
                    x => CountryCodeOf(x.Key),
                    x => x.Value,
                    StringComparer.OrdinalIgnoreCase));

    /// <summary>
    /// "Atc.Wpf.Controls.Resources.Flags.Flat._16.DE.png" -> "DE"
    /// </summary>
    private static string CountryCodeOf(string resourceName)
    {
        var withoutExtension = resourceName[..resourceName.LastIndexOf('.')];
        return withoutExtension[(withoutExtension.LastIndexOf('.') + 1)..];
    }
}