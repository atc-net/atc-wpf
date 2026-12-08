// ReSharper disable CheckNamespace
namespace Atc.Wpf.ValueConverters;

/// <summary>
/// ValueConverter: TimeSpan To a media player's clock text (<c>1:05</c>, <c>1:02:03</c>); see
/// <see cref="DurationFormatter.ToClock(TimeSpan)"/>.
/// </summary>
/// <remarks>
/// Takes a <see cref="TimeSpan"/> or a number of seconds (<see cref="double"/>, <see cref="int"/>,
/// <see cref="long"/>, <see cref="decimal"/>). Anything else (null, NaN, infinity) gives an empty string.
/// </remarks>
[ValueConversion(typeof(TimeSpan), typeof(string))]
public sealed class TimeSpanToClockStringValueConverter : IValueConverter
{
    /// <summary>
    /// Gets a static default instance of <see cref="TimeSpanToClockStringValueConverter"/>.
    /// </summary>
    public static readonly TimeSpanToClockStringValueConverter Instance = new();

    /// <inheritdoc />
    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => DurationValue.TryGet(value, out var duration)
            ? DurationFormatter.ToClock(duration)
            : string.Empty;

    /// <inheritdoc />
    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => throw new NotSupportedException("This is a OneWay converter.");
}