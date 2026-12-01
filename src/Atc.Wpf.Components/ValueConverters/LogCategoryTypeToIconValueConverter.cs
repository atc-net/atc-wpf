namespace Atc.Wpf.Components.ValueConverters;

/// <summary>
/// ValueConverter: a <see cref="LogCategoryType"/> to its shared, frozen line icon (<see cref="LogCategoryIcons.GetIcon"/>);
/// anything else to <see langword="null"/>.
/// </summary>
[ValueConversion(typeof(LogCategoryType), typeof(Geometry))]
public sealed class LogCategoryTypeToIconValueConverter : IValueConverter
{
    /// <summary>
    /// Gets the shared instance of the converter.
    /// </summary>
    public static readonly LogCategoryTypeToIconValueConverter Instance = new();

    /// <inheritdoc />
    public object? Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => value is LogCategoryType logCategoryType
            ? LogCategoryIcons.GetIcon(logCategoryType)
            : null;

    /// <inheritdoc />
    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => throw new NotSupportedException("This is a one-way converter.");
}