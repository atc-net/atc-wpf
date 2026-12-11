namespace Atc.Wpf.Components.Internal;

/// <summary>
/// The error dialog box shown when an export fails (the application monitor's log, the terminal's output).
/// </summary>
internal static class ExportFailureDialog
{
    /// <summary>
    /// Shows the export failure over the window <see cref="DialogService.GetOwnerWindow"/> picks, or on its own,
    /// centred on the screen, when there is no window to own it.
    /// </summary>
    /// <param name="messageFormat1">The message, with <c>{0}</c> for the exception's message.</param>
    /// <param name="exception">The failure.</param>
    public static void Show(
        string messageFormat1,
        Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        var settings = new DialogBoxSettings(DialogBoxType.Ok, LogCategoryType.Error)
        {
            TitleBarText = Atc.Wpf.Components.Resources.Miscellaneous.ExportFailed,
        };

        var message = string.Format(
            CultureInfo.CurrentCulture,
            messageFormat1,
            exception.Message);

        new InfoDialogBox(DialogService.GetOwnerWindow()!, settings, message).ShowDialog();
    }
}