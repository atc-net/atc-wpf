namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// An <see cref="IToastNotificationService"/> that also shows a toast of the app's own kind, tells whether it was
/// shown, and keeps every toast in a <see cref="History"/>. <see cref="ToastNotificationService"/> implements it; a
/// view model takes this interface instead of the class, so its tests can give it a fake.
/// </summary>
public interface IToastNotificationServiceWithHistory : IToastNotificationService
{
    /// <summary>
    /// Gets the toasts shown through this service, and those held back, newest first.
    /// </summary>
    IToastNotificationHistory History { get; }

    /// <summary>
    /// Shows a toast of a kind with the app's own category, and tells whether it was shown: for a sound or a badge
    /// that follows the toast, and for a history filtered by the app's kinds of toast.
    /// </summary>
    /// <param name="type">The kind of toast: its icon and colour.</param>
    /// <param name="title">The title.</param>
    /// <param name="message">The text.</param>
    /// <param name="category">
    /// The app's own kind of toast, such as <c>MotionDetected</c>, kept in the record in <see cref="History"/>; or
    /// <see langword="null"/>.
    /// </param>
    /// <param name="areaName">The name of the <see cref="ToastNotificationArea"/> to show it in; empty for the default.</param>
    /// <param name="expirationTime">How long it shows; <see langword="null"/> for the default.</param>
    /// <param name="useDesktop">Whether it shows on the desktop instead of in a window.</param>
    /// <param name="onClick">Called when the toast is clicked.</param>
    /// <param name="onClose">Called when the toast closes.</param>
    /// <param name="actions">Buttons under the message, such as Undo or Retry; clicking one runs it and closes the toast.</param>
    /// <returns>
    /// <see langword="true"/> when the toast is shown; <see langword="false"/> when it was held back (such as by
    /// <see cref="ToastNotificationService.BurstLimit"/>), so it went only into <see cref="History"/>.
    /// </returns>
    bool Show(
        ToastNotificationType type,
        string title,
        string message,
        string? category = null,
        string areaName = "",
        TimeSpan? expirationTime = null,
        bool useDesktop = false,
        Action? onClick = null,
        Action? onClose = null,
        IReadOnlyList<ToastNotificationAction>? actions = null);
}