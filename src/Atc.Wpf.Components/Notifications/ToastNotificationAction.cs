namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// A button on a toast notification, such as Undo, Retry or Open: clicking it runs the action and closes the toast.
/// </summary>
public sealed class ToastNotificationAction
{
    private readonly Action onInvoke;

    /// <summary>
    /// Initializes a new instance of the <see cref="ToastNotificationAction"/> class.
    /// </summary>
    /// <param name="text">The button's text, short and in the app's language, such as "Undo".</param>
    /// <param name="onInvoke">What the button does; it runs on the UI thread, before the toast closes.</param>
    public ToastNotificationAction(
        string text,
        Action onInvoke)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        ArgumentNullException.ThrowIfNull(onInvoke);

        Text = text;
        this.onInvoke = onInvoke;
    }

    /// <summary>
    /// Gets the button's text.
    /// </summary>
    public string Text { get; }

    /// <summary>
    /// Runs the action.
    /// </summary>
    internal void Invoke()
        => onInvoke();
}