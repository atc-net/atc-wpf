namespace Atc.Wpf.Tests.Translation;

/// <summary>
/// Keeps the culture a binding hands its converter: the culture <c>StringFormat</c> formats in too.
/// </summary>
internal sealed class CultureRecordingConverter : IValueConverter
{
    public CultureInfo? Culture { get; private set; }

    public object? Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        Culture = culture;
        return value?.ToString();
    }

    public object? ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => throw new NotSupportedException();
}