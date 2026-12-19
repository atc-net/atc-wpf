namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// The texts <see cref="ToastNotificationHistoryView"/> shows for a record, in the app's language.
/// </summary>
internal static class ToastNotificationRecordText
{
    public static string TypeText(ToastNotificationType type)
        => type switch
        {
            ToastNotificationType.Success => Resources.Miscellaneous.NotificationTypeSuccess,
            ToastNotificationType.Warning => Resources.Miscellaneous.NotificationTypeWarning,
            ToastNotificationType.Error => Resources.Miscellaneous.NotificationTypeError,
            _ => Resources.Miscellaneous.NotificationTypeInformation,
        };

    /// <summary>
    /// What a screen reader says for a row: "Warning, 14:02:11: Porch. Connection lost. Not shown as a toast".
    /// </summary>
    public static string AutomationName(ToastNotificationRecord record)
    {
        var builder = new StringBuilder();
        builder
            .Append(TypeText(record.Type))
            .Append(", ")
            .Append(record.Time.LocalDateTime.ToString("T", CultureInfo.CurrentCulture))
            .Append(": ")
            .Append(record.Title);

        if (!string.IsNullOrWhiteSpace(record.Message))
        {
            builder.Append(". ").Append(record.Message);
        }

        if (!record.WasShown)
        {
            builder.Append(". ").Append(Resources.Miscellaneous.NotShownAsToast);
        }

        return builder.ToString();
    }
}