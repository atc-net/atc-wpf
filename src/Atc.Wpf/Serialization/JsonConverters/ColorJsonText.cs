namespace Atc.Wpf.Serialization.JsonConverters;

/// <summary>
/// Writes a color as JSON text and reads it back: the part <see cref="ColorToNameJsonConverter"/> and
/// <see cref="ColorToHexJsonConverter"/> share for <see cref="Color"/> and <see cref="Nullable{T}"/> of <see cref="Color"/>.
/// </summary>
internal static class ColorJsonText
{
    public static string Format(
        Color color,
        ColorJsonFormat format)
    {
        var colorHex = color.ToString(GlobalizationConstants.EnglishCultureInfo);

        if (format == ColorJsonFormat.Hex)
        {
            return colorHex;
        }

        // A color without a name is written as its hex value, which Read accepts.
        var colorName = ColorHelper.GetColorKeyFromHex(colorHex);
        return string.IsNullOrEmpty(colorName)
            ? colorHex
            : colorName;
    }

    /// <exception cref="ArgumentException">The format is <see cref="ColorJsonFormat.Hex"/> and the text is not a hex value.</exception>
    public static Color? Parse(
        string text,
        ColorJsonFormat format)
        => format == ColorJsonFormat.Hex
            ? ColorHelper.GetColorFromHex(text)
            : ColorHelper.GetColorFromString(text, GlobalizationConstants.EnglishCultureInfo);
}