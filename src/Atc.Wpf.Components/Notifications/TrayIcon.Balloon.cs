namespace Atc.Wpf.Components.Notifications;

/// <content>
/// The shell's balloon notification from the icon, which Windows shows as a notification banner.
/// </content>
public partial class TrayIcon
{
    /// <summary>
    /// Occurs when the user clicks the balloon shown with <see cref="ShowBalloonTip"/>.
    /// </summary>
    public event EventHandler? BalloonTipClicked;

    /// <summary>
    /// Occurs when the balloon shown with <see cref="ShowBalloonTip"/> closes without a click: it timed out, the user
    /// closed it, it was removed, or it was never shown because the user is new to the computer (quiet time).
    /// </summary>
    public event EventHandler? BalloonTipClosed;

    /// <summary>
    /// Shows a balloon notification from the icon, which Windows shows as a notification banner and, in Windows 10, keeps
    /// in the notification center. Unlike <see cref="ShowNotification"/>, it is shown by Windows, also over a full-screen
    /// application, and follows the user's notification settings (do not disturb, quiet time).
    /// </summary>
    /// <param name="title">The title; Windows shows at most 63 characters.</param>
    /// <param name="message">The text; Windows shows at most 255 characters.</param>
    /// <param name="icon">The icon next to the title.</param>
    /// <param name="playSound">Whether the notification sound plays.</param>
    /// <returns>
    /// <see langword="true"/> if Windows took the balloon; <see langword="false"/> when the icon is not shown
    /// (<see cref="IsCreated"/> is <see langword="false"/>) or Windows refused it.
    /// </returns>
    public bool ShowBalloonTip(
        string title,
        string message,
        TrayIconBalloonIcon icon = TrayIconBalloonIcon.Information,
        bool playSound = true)
    {
        ArgumentNullException.ThrowIfNull(title);
        ArgumentNullException.ThrowIfNull(message);

        return IsCreated &&
               host is not null &&
               host.ShowBalloon(title, message, icon, playSound);
    }

    /// <summary>
    /// Removes the balloon shown with <see cref="ShowBalloonTip"/>, if it shows or waits to be shown.
    /// </summary>
    public void HideBalloonTip()
    {
        if (IsCreated)
        {
            host?.HideBalloon();
        }
    }
}