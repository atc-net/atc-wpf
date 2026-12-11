// ReSharper disable CheckNamespace
namespace Atc.Wpf.ValueConverters;

/// <summary>
/// ValueConverter: Bool To Visibility-Collapsed. <see langword="true"/> collapses: <see langword="true"/> gives
/// <see cref="Visibility.Collapsed"/> and <see langword="false"/> gives <see cref="Visibility.Visible"/>, such as to hide a
/// hint while a list has items. Back, <see cref="Visibility.Collapsed"/> gives <see langword="true"/>. For the other
/// way round, see <see cref="BoolToVisibilityVisibleValueConverter"/>.
/// </summary>
[ValueConversion(typeof(bool), typeof(Visibility))]
public sealed class BoolToVisibilityCollapsedValueConverter : IValueConverter
{
    /// <summary>
    /// Gets a static default instance of <see cref="BoolToVisibilityCollapsedValueConverter"/>.
    /// </summary>
    public static readonly BoolToVisibilityCollapsedValueConverter Instance = new();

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
            ? Visibility.Collapsed
            : Visibility.Visible;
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

        return visibility == Visibility.Collapsed;
    }
}