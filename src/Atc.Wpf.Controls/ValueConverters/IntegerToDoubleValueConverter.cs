namespace Atc.Wpf.Controls.ValueConverters;

/// <summary>
/// ValueConverter: passes an <see cref="int"/> or a <see cref="decimal"/> through as it is, and gives zero for anything else.
/// </summary>
/// <remarks>
/// <para>
/// Despite its name, the converter does not turn a number into a <see cref="double"/>.
/// <c>Convert</c> returns an <see cref="int"/> or a <see cref="decimal"/> unchanged, and <c>0.0</c> (a
/// <see cref="double"/>) for any other value, <see langword="null"/> included.
/// <c>ConvertBack</c> returns a <see cref="double"/> unchanged, and <c>0</c> (an <see cref="int"/>) for any other value.
/// </para>
/// <para>
/// Atc's own number boxes bind it between two properties of the same type, where it passes the number on.
/// For a real conversion between <see cref="decimal"/> and <see cref="double"/>, use
/// <c>DecimalToDoubleValueConverter</c> from Atc.Wpf.
/// </para>
/// </remarks>
[ValueConversion(typeof(int), typeof(double))]
[ValueConversion(typeof(decimal), typeof(double))]
public sealed class IntegerToDoubleValueConverter : IValueConverter
{
    /// <summary>The shared instance of the converter.</summary>
    public static readonly IntegerToDoubleValueConverter Instance = new();

    /// <inheritdoc />
    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => value switch
        {
            int i => i,
            decimal d => d,
            _ => 0D,
        };

    /// <inheritdoc />
    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    => value switch
        {
            double d => d,
            _ => 0,
        };
}