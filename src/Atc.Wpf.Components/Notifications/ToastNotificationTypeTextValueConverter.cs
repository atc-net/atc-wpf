namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// The kind of a <see cref="ToastNotificationRecord"/> as a text in the app's language, for a tooltip.
/// </summary>
internal sealed class ToastNotificationTypeTextValueConverter : IValueConverter
{
    public static readonly ToastNotificationTypeTextValueConverter Instance = new();

    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => value is ToastNotificationType type
            ? ToastNotificationRecordText.TypeText(type)
            : string.Empty;

    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => throw new NotSupportedException();
}