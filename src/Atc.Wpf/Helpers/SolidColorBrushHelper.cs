// ReSharper disable InvertIf
// ReSharper disable LoopCanBeConvertedToQuery
namespace Atc.Wpf.Helpers;

/// <summary>
/// A Helper class for the SolidColorBrush.
/// </summary>
/// <remarks>
/// The known brushes are made once, frozen and shared. The localized names come from the same cache as
/// <see cref="ColorHelper"/>'s, per culture name, and are looked up by color, so a brush equal to a known one is found
/// by its name and a localized name gives the shared known brush.
/// </remarks>
[SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "OK.")]
public static class SolidColorBrushHelper
{
    private static readonly Lazy<ConcurrentDictionary<string, SolidColorBrush>> LazyBaseBrushes = new(CreateBaseBrushes);
    private static readonly Lock BaseBrushKeysLock = new();
    private static Dictionary<Color, string>? baseBrushKeys;

    /// <summary>Preloads the known brushes and the localized brush names for the supported languages (en-US, en-GB, da-DK and de-DE).</summary>
    public static void InitializeWithSupportedLanguages()
    {
        EnsureBaseBrushes();
        ColorHelper.InitializeWithSupportedLanguages();
    }

    /// <summary>Gets all known brushes.</summary>
    public static SolidColorBrush[] GetBrushes()
    {
        EnsureBaseBrushes();

        return BaseBrushes
            .Select(x => x.Value)
            .ToArray();
    }

    /// <summary>Gets the basic brushes.</summary>
    public static SolidColorBrush[] GetBasicBrushes()
    {
        EnsureBaseBrushes();

        var brushes = new List<SolidColorBrush>();

        foreach (var key in GetBasicBrushKeys())
        {
            var brushFromKey = GetBrushFromName(
                key,
                GlobalizationConstants.EnglishCultureInfo);
            if (brushFromKey is not null)
            {
                brushes.Add(brushFromKey);
            }
        }

        return [.. brushes];
    }

    /// <summary>Gets a brush from a hex value or a color name in the current UI culture.</summary>
    public static SolidColorBrush? GetBrushFromString(string value)
        => GetBrushFromString(value, CultureInfo.CurrentUICulture);

    /// <summary>Gets a brush from a hex value or a color name in the specified culture.</summary>
    public static SolidColorBrush? GetBrushFromString(
        string value,
        CultureInfo culture)
    {
        ArgumentException.ThrowIfNullOrEmpty(value);
        ArgumentNullException.ThrowIfNull(culture);

        if (value.StartsWith('#'))
        {
            try
            {
                if (ColorConverter.ConvertFromString(value) is Color color)
                {
                    return new SolidColorBrush(color);
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        if (!value.Contains(
                ' ',
                StringComparison.Ordinal))
        {
            EnsureBaseBrushes();

            if (BaseBrushes.TryGetValue(
                    value,
                    out var baseBrush))
            {
                return baseBrush;
            }
        }

        return ColorHelper.GetColorNameTable(culture).BrushColorsByName.TryGetValue(value, out var namedColor)
            ? GetKnownBrush(namedColor)
            : null;
    }

    /// <summary>Gets a brush from a color name in the current UI culture.</summary>
    public static SolidColorBrush? GetBrushFromName(string brushName)
        => GetBrushFromString(brushName, CultureInfo.CurrentUICulture);

    /// <summary>Gets a brush from a color name in the specified culture.</summary>
    public static SolidColorBrush? GetBrushFromName(
        string brushName,
        CultureInfo culture)
    {
        ArgumentException.ThrowIfNullOrEmpty(brushName);
        ArgumentNullException.ThrowIfNull(culture);

        if (brushName.StartsWith('#'))
        {
            throw new ArgumentException(
                "It is a hex value",
                nameof(brushName));
        }

        return GetBrushFromString(
            brushName,
            culture);
    }

    /// <summary>Gets a brush from a hex value in the format #RGB, #RRGGBB or #AARRGGBB.</summary>
    public static SolidColorBrush? GetBrushFromHex(string hexValue)
    {
        ColorHelper.ThrowIfNotAHexValue(hexValue);

        return GetBrushFromString(
            hexValue,
            CultureInfo.InvariantCulture);
    }

    /// <summary>Gets all localized brush names for the current UI culture, sorted.</summary>
    public static IList<string> GetAllBrushNames()
        => GetAllBrushNames(CultureInfo.CurrentUICulture);

    /// <summary>Gets all localized brush names for the specified culture, sorted.</summary>
    public static IList<string> GetAllBrushNames(CultureInfo culture)
        => ColorHelper.GetAllColorNames(culture);

    /// <summary>Gets the keys of all known brushes.</summary>
    public static IList<string> GetBrushKeys()
    {
        EnsureBaseBrushes();

        return BaseBrushes
            .Select(x => x.Key)
            .ToList();
    }

    /// <summary>Gets the keys of the basic brushes, sorted.</summary>
    public static IList<string> GetBasicBrushKeys()
        => ColorHelper.GetBasicColorKeys();

    /// <summary>Gets the key of the known brush whose color matches the brush, or <see langword="null"/> if there is none.</summary>
    public static string? GetBrushKeyFromBrush(SolidColorBrush brush)
    {
        ArgumentNullException.ThrowIfNull(brush);

        return GetBrushKeyFromColor(brush.Color);
    }

    /// <summary>Gets the localized name of the brush in the current UI culture.</summary>
    public static string? GetBrushNameFromBrush(SolidColorBrush brush)
        => GetBrushNameFromBrush(brush, CultureInfo.CurrentUICulture);

    /// <summary>Gets the localized name of the brush in the specified culture, optionally followed by its hex value.</summary>
    public static string? GetBrushNameFromBrush(
        SolidColorBrush brush,
        CultureInfo culture,
        bool includeColorHex = false,
        bool useAlphaChannel = true)
    {
        ArgumentNullException.ThrowIfNull(brush);
        ArgumentNullException.ThrowIfNull(culture);

        ColorHelper
            .GetColorNameTable(culture)
            .BrushNamesByColor
            .TryGetValue(ColorHelper.ToArgbColor(brush.Color), out var brushName);

        return includeColorHex
            ? ColorHelper.WithHex(brushName, brush.Color, useAlphaChannel)
            : brushName;
    }

    /// <summary>Gets the key of the known brush that matches a hex value starting with # or 0x, or <see langword="null"/> if there is none.</summary>
    /// <remarks>The hex digits and the 0x prefix may be in any case, with or without the alpha channel (#RGB, #ARGB, #RRGGBB, #AARRGGBB).</remarks>
    public static string? GetBrushKeyFromHex(string hexValue)
        => ColorHelper.TryParseHex(hexValue, out var color)
            ? GetBrushKeyFromColor(color)
            : null;

    /// <summary>Gets the localized name of the brush for a hex value in the current UI culture.</summary>
    public static string? GetBrushNameFromHex(string hexValue)
        => GetBrushNameFromHex(hexValue, CultureInfo.CurrentUICulture);

    /// <summary>Gets the localized name of the brush for a hex value in the specified culture, optionally followed by its hex value.</summary>
    public static string? GetBrushNameFromHex(
        string hexValue,
        CultureInfo culture,
        bool includeColorHex = false,
        bool useAlphaChannel = true)
    {
        var brush = GetBrushFromHex(hexValue);
        return brush is null
            ? null
            : GetBrushNameFromBrush(
                brush,
                culture,
                includeColorHex,
                useAlphaChannel);
    }

    /// <summary>Gets the localized name of the brush with the given key in the specified culture.</summary>
    public static string? GetBrushNameFromKey(
        string brushKey,
        CultureInfo culture)
    {
        EnsureBaseBrushes();

        if ("Aqua".Equals(
                brushKey,
                StringComparison.Ordinal))
        {
            brushKey = "Cyan";
        }
        else if ("Fuchsia".Equals(
                     brushKey,
                     StringComparison.Ordinal))
        {
            brushKey = "Magenta";
        }

        return brushKey is not null && BaseBrushes.TryGetValue(brushKey, out var brush)
            ? GetBrushNameFromBrush(
                brush,
                culture)
            : null;
    }

    /// <summary>
    /// Gets the key of the known brush with the color. Where two keys share a color the one a scan of the known brushes
    /// finds first wins, as before this lookup was a dictionary.
    /// </summary>
    private static string? GetBrushKeyFromColor(Color color)
    {
        EnsureBaseBrushes();

        var keys = baseBrushKeys;
        if (keys is null)
        {
            lock (BaseBrushKeysLock)
            {
                keys = baseBrushKeys;
                if (keys is null)
                {
                    keys = new Dictionary<Color, string>(BaseBrushes.Count);

                    foreach (var (key, brush) in BaseBrushes)
                    {
                        keys.TryAdd(brush.Color, key);
                    }

                    baseBrushKeys = keys;
                }
            }
        }

        return keys.TryGetValue(ColorHelper.ToArgbColor(color), out var brushKey)
            ? brushKey
            : null;
    }

    /// <summary>
    /// Gets the shared, frozen known brush of a known color.
    /// </summary>
    private static SolidColorBrush GetKnownBrush(Color color)
    {
        if (GetBrushKeyFromColor(color) is { } key &&
            BaseBrushes.TryGetValue(key, out var brush))
        {
            return brush;
        }

        var newBrush = new SolidColorBrush(color);
        newBrush.Freeze();
        return newBrush;
    }

    /// <summary>
    /// Gets the known brushes. They are made once, and every brush is there before any thread sees them: a thread
    /// that comes while another is making them waits, so no lookup is ever built from part of them.
    /// </summary>
    private static ConcurrentDictionary<string, SolidColorBrush> BaseBrushes
        => LazyBaseBrushes.Value;

    private static void EnsureBaseBrushes()
        => _ = LazyBaseBrushes.Value;

    private static ConcurrentDictionary<string, SolidColorBrush> CreateBaseBrushes()
    {
        var baseBrushes = new ConcurrentDictionary<string, SolidColorBrush>(StringComparer.Ordinal);

        // The known colors, in ordinal order of their keys.
        foreach (var item in ColorHelper.KnownColors)
        {
            var brush = new SolidColorBrush(item.Value);
            brush.Freeze();

            baseBrushes.TryAdd(
                item.Key,
                brush);
        }

        return baseBrushes;
    }
}