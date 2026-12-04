namespace Atc.Wpf.Theming.ValueConverters;

/// <summary>
/// ValueConverter: keeps only the selected side(s) of a <see cref="CornerRadius"/> and zeroes
/// the rest. Picks the side via <c>ConverterParameter</c> (a <see cref="RadiusType"/>) or the
/// <see cref="Filter"/> property. When the parameter selects a single corner (e.g.
/// <see cref="RadiusType.TopLeft"/>), the converter returns the corresponding <see cref="double"/>
/// value rather than a <see cref="CornerRadius"/>.
/// </summary>
[ValueConversion(typeof(CornerRadius), typeof(CornerRadius), ParameterType = typeof(RadiusType))]
[ValueConversion(typeof(CornerRadius), typeof(double), ParameterType = typeof(RadiusType))]
public sealed class CornerRadiusFilterValueConverter : IValueConverter
{
    /// <summary>
    /// Gets the shared instance of the converter.
    /// </summary>
    public static readonly CornerRadiusFilterValueConverter Instance = new();

    /// <summary>
    /// Gets or sets the side(s) to keep when no <see cref="RadiusType"/> converter parameter is given.
    /// </summary>
    public RadiusType Filter { get; set; } = RadiusType.None;

    /// <inheritdoc />
    public object? Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        if (value is not CornerRadius cornerRadius)
        {
            return Binding.DoNothing;
        }

        var filter = Filter;

        if (parameter is RadiusType radiusType)
        {
            filter = radiusType;
        }

        return filter switch
        {
            RadiusType.Left => new CornerRadius(cornerRadius.TopLeft, 0, 0, cornerRadius.BottomLeft),
            RadiusType.Top => new CornerRadius(cornerRadius.TopLeft, cornerRadius.TopRight, 0, 0),
            RadiusType.Right => new CornerRadius(0, cornerRadius.TopRight, cornerRadius.BottomRight, 0),
            RadiusType.Bottom => new CornerRadius(0, 0, cornerRadius.BottomRight, cornerRadius.BottomLeft),
            RadiusType.TopLeft => cornerRadius.TopLeft,
            RadiusType.TopRight => cornerRadius.TopRight,
            RadiusType.BottomRight => cornerRadius.BottomRight,
            RadiusType.BottomLeft => cornerRadius.BottomLeft,
            _ => cornerRadius,
        };
    }

    /// <inheritdoc />
    public object? ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => DependencyProperty.UnsetValue;
}