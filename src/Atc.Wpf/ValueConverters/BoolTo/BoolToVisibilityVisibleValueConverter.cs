// ReSharper disable CheckNamespace
namespace Atc.Wpf.ValueConverters;

/// <summary>
/// ValueConverter: Bool To Visibility-Visible. <see langword="true"/> shows: <see langword="true"/> gives
/// <see cref="Visibility.Visible"/> and <see langword="false"/> gives <see cref="Visibility.Collapsed"/>. Back,
/// <see cref="Visibility.Visible"/> gives <see langword="true"/>. For the other way round, see
/// <see cref="BoolToVisibilityCollapsedValueConverter"/>.
/// </summary>
[ValueConversion(typeof(bool), typeof(Visibility))]
public sealed class BoolToVisibilityVisibleValueConverter : IValueConverter
{
    /// <summary>
    /// Gets a static default instance of <see cref="BoolToVisibilityVisibleValueConverter"/>.
    /// </summary>
    public static readonly BoolToVisibilityVisibleValueConverter Instance = new();

    /// <inheritdoc />
    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (value is not bool boolValue)
        {
            throw new UnexpectedTypeException($"Type {value.GetType().FullName} is not typeof(bool)");
        }

        return boolValue
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    /// <inheritdoc />
    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (value is not Visibility visibility)
        {
            throw new UnexpectedTypeException($"Type {value.GetType().FullName} is not typeof(Visibility)");
        }

        return visibility == Visibility.Visible;
    }
}