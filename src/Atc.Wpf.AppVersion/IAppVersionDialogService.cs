namespace Atc.Wpf.AppVersion;

/// <summary>
/// Shows the About box and the Check for updates dialog. Wrap the methods in the application's own commands.
/// </summary>
public interface IAppVersionDialogService
{
    /// <summary>
    /// Shows the About box as a modal dialog.
    /// </summary>
    /// <param name="owner">The owner window; <see langword="null"/> uses the active window, else the main window.</param>
    void ShowAbout(Window? owner = null);

    /// <summary>
    /// Shows the Check for updates dialog as a modal dialog; it checks when it opens.
    /// </summary>
    /// <param name="owner">The owner window; <see langword="null"/> uses the active window, else the main window.</param>
    void ShowCheckForUpdates(Window? owner = null);
}