namespace Atc.Wpf.Helpers;

/// <summary>
/// The localized names of the known colors in one culture, read once from the <c>ColorNames</c> resources and shared by
/// <see cref="ColorHelper"/> and <see cref="SolidColorBrushHelper"/>.
/// </summary>
/// <remarks>
/// Two known keys share a color: Aqua and Cyan, Fuchsia and Magenta. The color lookups take the name of whichever of
/// the two the resources list first; the brush lookups leave Aqua and Fuchsia out, so a brush is always named Cyan or
/// Magenta.
/// </remarks>
internal sealed class ColorNameTable
{
    private ColorNameTable(
        Dictionary<Color, string> namesByColor,
        Dictionary<string, Color> colorsByName,
        Dictionary<Color, string> brushNamesByColor,
        Dictionary<string, Color> brushColorsByName)
    {
        NamesByColor = namesByColor;
        ColorsByName = colorsByName;
        BrushNamesByColor = brushNamesByColor;
        BrushColorsByName = brushColorsByName;
    }

    /// <summary>Gets the localized name of each known color (8-bit ARGB).</summary>
    public IReadOnlyDictionary<Color, string> NamesByColor { get; }

    /// <summary>Gets the color of each localized name, in any case.</summary>
    public IReadOnlyDictionary<string, Color> ColorsByName { get; }

    /// <summary>Gets the localized name of each known color (8-bit ARGB), without the Aqua and Fuchsia names.</summary>
    public IReadOnlyDictionary<Color, string> BrushNamesByColor { get; }

    /// <summary>Gets the color of each localized name, in any case, without the Aqua and Fuchsia names.</summary>
    public IReadOnlyDictionary<string, Color> BrushColorsByName { get; }

    /// <summary>
    /// Reads the localized names of the known colors for the culture.
    /// </summary>
    /// <param name="culture">The culture whose names are read; a culture without its own falls back to its parents'.</param>
    /// <param name="knownColors">The known colors by key; resources for other keys are left out.</param>
    public static ColorNameTable Create(
        CultureInfo culture,
        IReadOnlyDictionary<string, Color> knownColors)
    {
        var namesByColor = new Dictionary<Color, string>();
        var colorsByName = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase);
        var brushNamesByColor = new Dictionary<Color, string>();
        var brushColorsByName = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase);

        var resourceManager = new ResourceManager(typeof(ColorNames));
        var resourceSet = resourceManager.GetResourceSet(
            culture,
            createIfNotExists: true,
            tryParents: true);

        if (resourceSet is not null)
        {
            foreach (var entry in resourceSet.OfType<DictionaryEntry>())
            {
                var key = entry.Key.ToString()!;
                if (entry.Value?.ToString() is not { } name ||
                    !knownColors.TryGetValue(key, out var color))
                {
                    continue;
                }

                namesByColor.TryAdd(color, name);
                colorsByName.TryAdd(name, color);

                if (IsAliasKey(key))
                {
                    continue;
                }

                brushNamesByColor.TryAdd(color, name);
                brushColorsByName.TryAdd(name, color);
            }
        }

        return new ColorNameTable(
            namesByColor,
            colorsByName,
            brushNamesByColor,
            brushColorsByName);
    }

    private static bool IsAliasKey(string key)
        => "Aqua".Equals(key, StringComparison.Ordinal) ||
           "Fuchsia".Equals(key, StringComparison.Ordinal);
}