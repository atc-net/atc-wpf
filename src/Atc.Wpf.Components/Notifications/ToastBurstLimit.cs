namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// A limit for a burst of toasts: at most <see cref="MaxToasts"/> are shown in any <see cref="Window"/>, and the rest
/// go only into <see cref="ToastNotificationService.History"/>. 30 cameras that reconnect at once then show 3 toasts,
/// not 30.
/// </summary>
public sealed record ToastBurstLimit
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ToastBurstLimit"/> class.
    /// </summary>
    /// <param name="maxToasts">The most toasts shown in <paramref name="window"/>; at least 1.</param>
    /// <param name="window">The time the toasts are counted over; more than zero.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="maxToasts"/> is less than 1, or <paramref name="window"/> is not more than zero.
    /// </exception>
    public ToastBurstLimit(
        int maxToasts,
        TimeSpan window)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maxToasts, 1);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(window, TimeSpan.Zero);

        MaxToasts = maxToasts;
        Window = window;
    }

    /// <summary>
    /// Gets the most toasts shown in <see cref="Window"/>.
    /// </summary>
    public int MaxToasts { get; }

    /// <summary>
    /// Gets the time the shown toasts are counted over: any stretch of this length has at most
    /// <see cref="MaxToasts"/>.
    /// </summary>
    public TimeSpan Window { get; }
}