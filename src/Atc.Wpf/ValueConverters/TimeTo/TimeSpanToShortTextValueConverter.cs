// ReSharper disable CheckNamespace
namespace Atc.Wpf.ValueConverters;

/// <summary>
/// ValueConverter: TimeSpan To a short text in the user's language (<c>45 min</c>, <c>2 h 5 min</c>); see
/// <see cref="DurationFormatter.ToShortText(TimeSpan, CultureInfo?)"/>.
/// </summary>
/// <remarks>
/// <para>The unit names follow <see cref="Translation.CultureManager.UiCulture"/>, not the binding's culture (which is
/// en-US unless the XAML sets a language).</para>
/// <para>Takes a <see cref="TimeSpan"/> or a number of seconds (<see cref="double"/>, <see cref="int"/>,
/// <see cref="long"/>, <see cref="decimal"/>). Anything else (null, NaN, infinity) gives an empty string.</para>
/// </remarks>
[ValueConversion(typeof(TimeSpan), typeof(string))]
public sealed class TimeSpanToShortTextValueConverter : IValueConverter
{
    /// <summary>
    /// Gets a static default instance of <see cref="TimeSpanToShortTextValueConverter"/>.
    /// </summary>
    public static readonly TimeSpanToShortTextValueConverter Instance = new();

    /// <inheritdoc />
    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => DurationValue.TryGet(value, out var duration)
            ? DurationFormatter.ToShortText(duration)
            : string.Empty;

    /// <inheritdoc />
    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => throw new NotSupportedException("This is a OneWay converter.");
}