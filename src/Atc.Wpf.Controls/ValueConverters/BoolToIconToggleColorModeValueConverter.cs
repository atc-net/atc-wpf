// ReSharper disable CheckNamespace
namespace Atc.Wpf.Controls.ValueConverters;

/// <summary>
/// Maps a bool to an <see cref="Atc.Wpf.Controls.Buttons.IconToggleColorMode"/>: <c>true</c> → Colored,
/// <c>false</c> → Monochrome. Binds an <see cref="Atc.Wpf.Controls.Buttons.IconToggleButton"/>'s colour mode to a
/// "coloured icons" setting or check box; converts back as well.
/// </summary>
[ValueConversion(typeof(bool), typeof(Buttons.IconToggleColorMode))]
public sealed class BoolToIconToggleColorModeValueConverter : IValueConverter
{
    /// <summary>The shared instance of the converter.</summary>
    public static readonly BoolToIconToggleColorModeValueConverter Instance = new();

    /// <inheritdoc />
    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => value is true
            ? Buttons.IconToggleColorMode.Colored
            : Buttons.IconToggleColorMode.Monochrome;

    /// <inheritdoc />
    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => value is Buttons.IconToggleColorMode.Colored;
}