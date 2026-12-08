namespace Atc.Wpf.Controls.Selectors.Internal;

/// <summary>
/// Hands a selector's text key (an LCID such as "1030") to its drop-down as the number its items are found by, and the
/// number back as text. A key that is not a number (empty after a clear) is no value, instead of a text the drop-down
/// fails to read as a number.
/// </summary>
internal sealed class LcidKeyValueConverter : IValueConverter
{
    /// <summary>The shared instance.</summary>
    public static readonly LcidKeyValueConverter Instance = new();

    public object? Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => value is string text &&
           int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var lcid)
            ? lcid
            : null;

    public object? ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => value is int lcid
            ? lcid.ToString(CultureInfo.InvariantCulture)
            : null;
}