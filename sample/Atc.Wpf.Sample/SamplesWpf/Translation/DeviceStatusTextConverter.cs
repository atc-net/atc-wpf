namespace Atc.Wpf.Sample.SamplesWpf.Translation;

/// <summary>
/// Gives a device status as a word in the converter's culture, as an app would with a resx; the sample keeps the words
/// here so they need no resource file.
/// </summary>
[ValueConversion(typeof(DeviceStatus), typeof(string))]
public sealed class DeviceStatusTextConverter : IValueConverter
{
    public static readonly DeviceStatusTextConverter Instance = new();

    public object? Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(culture);

        return value is DeviceStatus status
            ? GetText(status, culture)
            : value;
    }

    public object? ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => throw new NotSupportedException();

    private static string GetText(
        DeviceStatus status,
        CultureInfo culture)
        => (culture.TwoLetterISOLanguageName, status) switch
        {
            ("da", DeviceStatus.Online) => "Forbundet",
            ("da", DeviceStatus.Offline) => "Afbrudt",
            ("da", DeviceStatus.Maintenance) => "Under vedligeholdelse",
            ("de", DeviceStatus.Online) => "Verbunden",
            ("de", DeviceStatus.Offline) => "Getrennt",
            ("de", DeviceStatus.Maintenance) => "In Wartung",
            (_, DeviceStatus.Online) => "Online",
            (_, DeviceStatus.Offline) => "Offline",
            _ => "In maintenance",
        };
}