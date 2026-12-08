// ReSharper disable CheckNamespace
namespace Atc.Wpf.ValueConverters;

/// <summary>
/// ValueConverter: Decimal To Double, for a <see cref="decimal"/> in a view model bound to a control that works in
/// <see cref="double"/> (a <see cref="System.Windows.Controls.Slider"/>, a spinner).
/// </summary>
/// <remarks>
/// <para>Supports two-way binding.</para>
/// <para>Convert: decimal → double (12.5m → 12.5).</para>
/// <para>
/// ConvertBack: double → decimal with the shortest digits that give the double back, so 0.2 comes back as 0.2m,
/// not as 0.2000000000000000111022302463m.
/// </para>
/// <para>
/// A value it can't convert (not a number, null, NaN, infinity, or a double beyond the decimal range) gives
/// <see cref="DependencyProperty.UnsetValue"/>, so it does not silently become 0.
/// </para>
/// </remarks>
[ValueConversion(typeof(decimal), typeof(double))]
public sealed class DecimalToDoubleValueConverter : IValueConverter
{
    /// <summary>
    /// Gets a static default instance of <see cref="DecimalToDoubleValueConverter"/>.
    /// </summary>
    public static readonly DecimalToDoubleValueConverter Instance = new();

    /// <inheritdoc />
    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => value is decimal number
            ? (double)number
            : DependencyProperty.UnsetValue;

    /// <inheritdoc />
    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        if (value is not double number ||
            double.IsNaN(number) ||
            double.IsInfinity(number))
        {
            return DependencyProperty.UnsetValue;
        }

        // The shortest text that round-trips the double holds the digits the user saw ("0.2"), not its binary value.
        var text = number.ToString("R", CultureInfo.InvariantCulture);

        return decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result)
            ? result
            : DependencyProperty.UnsetValue;
    }
}