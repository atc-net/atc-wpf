// ReSharper disable LoopCanBeConvertedToQuery
namespace Atc.Wpf.Helpers;

/// <summary>Provides helper methods for getting <see cref="ColorItem"/> lists with names localized to the current UI culture.</summary>
public static class ColorItemHelper
{
    /// <summary>
    /// Keyed by culture name, not by LCID: every culture Windows has no LCID for reports 4096, and two of them in other
    /// languages would otherwise share one entry.
    /// </summary>
    private static readonly ConcurrentDictionary<string, ColorItem[]> CacheColorItems = new(StringComparer.OrdinalIgnoreCase);
    private static readonly ConcurrentDictionary<string, ColorItem[]> CacheBasicColorItems = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Gets color items for all known colors, localized to the current UI culture and ordered by display name.</summary>
    public static ColorItem[] GetColorItems()
    {
        if (CacheColorItems.TryGetValue(
                CultureInfo.CurrentUICulture.Name,
                out var cacheItems))
        {
            return cacheItems;
        }

        var coloKeys = ColorHelper.GetColorKeys();
        var items = GetColorItemsByKeys(coloKeys);

        CacheColorItems.TryAdd(
            CultureInfo.CurrentUICulture.Name,
            items);

        return items;
    }

    /// <summary>Gets color items for the basic colors, localized to the current UI culture and ordered by display name.</summary>
    public static ColorItem[] GetBasicColorItems()
    {
        if (CacheBasicColorItems.TryGetValue(
                CultureInfo.CurrentUICulture.Name,
                out var cacheItems))
        {
            return cacheItems;
        }

        var coloKeys = ColorHelper.GetBasicColorKeys();
        var items = GetColorItemsByKeys(coloKeys);

        CacheBasicColorItems.TryAdd(
            CultureInfo.CurrentUICulture.Name,
            items);

        return items;
    }

    private static ColorItem[] GetColorItemsByKeys(IEnumerable<string> coloKeys)
    {
        var list = new List<ColorItem>();

        foreach (var itemKey in coloKeys)
        {
            var translatedName = ColorHelper.GetColorNameFromKey(
                itemKey,
                CultureInfo.CurrentUICulture);

            var color = ColorHelper.GetColorFromName(
                itemKey,
                GlobalizationConstants.EnglishCultureInfo);
            if (color is null)
            {
                continue;
            }

            var showcaseBrush = SolidColorBrushHelper.GetBrushFromName(
                itemKey,
                GlobalizationConstants.EnglishCultureInfo);
            if (showcaseBrush is null)
            {
                continue;
            }

            list.Add(
                new ColorItem(
                    Key: itemKey,
                    DisplayName: translatedName ?? "#" + itemKey,
                    DisplayHexCode: color.Value
                        .ToString(GlobalizationConstants.EnglishCultureInfo),
                    BorderColorBrush: showcaseBrush,
                    ColorBrush: showcaseBrush));
        }

        return list
            .OrderBy(x => x.DisplayName, StringComparer.Ordinal)
            .ToArray();
    }
}