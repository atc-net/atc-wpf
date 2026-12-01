namespace Atc.Wpf.Components.ValueConverters;

/// <summary>
/// ValueConverter: a <see cref="LogCategoryType"/> to its shared, frozen colour (<see cref="LogCategoryIcons.GetBrush"/>);
/// anything else to <see langword="null"/>.
/// </summary>
[ValueConversion(typeof(LogCategoryType), typeof(Brush))]
public sealed class LogCategoryTypeToBrushValueConverter : IValueConverter
{
    /// <summary>
    /// Gets the shared instance of the converter.
    /// </summary>
    public static readonly LogCategoryTypeToBrushValueConverter Instance = new();

    /// <inheritdoc />
    public object? Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => value is LogCategoryType logCategoryType
            ? LogCategoryIcons.GetBrush(logCategoryType)
            : null;

    /// <inheritdoc />
    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => throw new NotSupportedException("This is a one-way converter.");
}