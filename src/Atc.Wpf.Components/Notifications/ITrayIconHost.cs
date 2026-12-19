namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// The native side of a <see cref="TrayIcon"/>: the notification area icon and the hidden window
/// that receives its callback messages.
/// </summary>
internal interface ITrayIconHost : IDisposable
{
    /// <summary>
    /// Gets or sets the callback for a user action on the icon or its balloon.
    /// </summary>
    Action<TrayIconMessage>? ActionReceived { get; set; }

    /// <summary>
    /// Gets or sets the callback for an Explorer restart, after which the icon must be added again.
    /// </summary>
    Action? TaskbarCreated { get; set; }

    /// <summary>
    /// Gets the longest time between the clicks of a double-click.
    /// </summary>
    TimeSpan DoubleClickTime { get; }

    /// <summary>
    /// Adds the icon to the notification area.
    /// </summary>
    /// <param name="icon">The image, or <see langword="null"/> for the application's icon.</param>
    /// <param name="toolTip">The text of the standard tooltip, also read by screen readers.</param>
    /// <param name="showsStandardToolTip">
    /// Whether the shell shows <paramref name="toolTip"/> on hover; otherwise it sends the popup actions instead.
    /// </param>
    /// <returns><see langword="true"/> if the shell accepted the icon.</returns>
    bool Add(
        ImageSource? icon,
        string toolTip,
        bool showsStandardToolTip);

    /// <summary>
    /// Updates the image and tooltip of the added icon.
    /// </summary>
    /// <param name="icon">The image, or <see langword="null"/> for the application's icon.</param>
    /// <param name="toolTip">The text of the standard tooltip, also read by screen readers.</param>
    /// <param name="showsStandardToolTip">
    /// Whether the shell shows <paramref name="toolTip"/> on hover; otherwise it sends the popup actions instead.
    /// </param>
    void Update(
        ImageSource? icon,
        string toolTip,
        bool showsStandardToolTip);

    /// <summary>
    /// Shows a balloon notification from the icon; Windows shows it as a notification banner.
    /// </summary>
    /// <param name="title">The title.</param>
    /// <param name="message">The text.</param>
    /// <param name="icon">The icon next to the title.</param>
    /// <param name="playSound">Whether the notification sound plays.</param>
    /// <returns><see langword="true"/> if the shell accepted the balloon.</returns>
    bool ShowBalloon(
        string title,
        string message,
        TrayIconBalloonIcon icon,
        bool playSound);

    /// <summary>
    /// Removes the icon's balloon, if one shows or waits to be shown.
    /// </summary>
    void HideBalloon();

    /// <summary>
    /// Converts a point the shell gave, in screen pixels, to device-independent units at the DPI of the monitor
    /// the point is on.
    /// </summary>
    /// <param name="x">The horizontal screen coordinate, in pixels.</param>
    /// <param name="y">The vertical screen coordinate, in pixels.</param>
    /// <returns>The point in device-independent units.</returns>
    Point ToDeviceIndependent(
        int x,
        int y);

    /// <summary>
    /// Brings the given window to the foreground, so an open context menu closes when the user clicks elsewhere.
    /// </summary>
    void SetForegroundWindow(nint handle);
}