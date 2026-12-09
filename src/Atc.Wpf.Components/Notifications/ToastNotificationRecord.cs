namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// A toast notification as an <see cref="IToastNotificationHistory"/> keeps it: one that was shown, or one that a
/// <see cref="ToastBurstLimit"/> held back.
/// </summary>
/// <param name="Time">When the toast was asked for.</param>
/// <param name="Type">The kind of toast.</param>
/// <param name="Title">The title.</param>
/// <param name="Message">The text.</param>
/// <param name="WasShown">
/// <see langword="false"/> when the burst limit held the toast back, so it went only into the history.
/// </param>
/// <param name="Category">
/// The app's own kind of toast, such as <c>MotionDetected</c>, given to
/// <see cref="ToastNotificationService.Show"/>: <see cref="ToastNotificationHistoryView"/> filters by it when it has
/// <see cref="ToastNotificationHistoryView.Categories"/>. <see langword="null"/> for a toast without one.
/// </param>
public sealed record ToastNotificationRecord(
    DateTimeOffset Time,
    ToastNotificationType Type,
    string Title,
    string Message,
    bool WasShown,
    string? Category = null);