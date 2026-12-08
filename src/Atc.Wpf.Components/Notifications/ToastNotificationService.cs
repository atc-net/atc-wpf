namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// Default implementation of <see cref="IToastNotificationService"/> that wraps
/// the existing <see cref="ToastNotificationManager"/> for MVVM-friendly notification display.
/// </summary>
/// <remarks>
/// Every toast goes into <see cref="History"/>, and a <see cref="BurstLimit"/> can hold back the rest of a burst so
/// they go only there. Both apply to the toasts shown through this service; a toast shown with
/// <see cref="ToastNotificationManager"/> directly is neither counted nor kept.
/// </remarks>
public class ToastNotificationService : IToastNotificationService
{
    private readonly ToastNotificationManager notificationManager;
    private readonly Queue<DateTimeOffset> shownTimes = new();
    private readonly Lock shownTimesLock = new();
    private TimeProvider timeProvider = TimeProvider.System;

    /// <summary>
    /// Initializes a new instance of the <see cref="ToastNotificationService"/> class.
    /// </summary>
    public ToastNotificationService()
        : this(dispatcher: null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ToastNotificationService"/> class.
    /// </summary>
    /// <param name="dispatcher">Optional dispatcher for thread marshalling.</param>
    public ToastNotificationService(Dispatcher? dispatcher)
    {
        dispatcher ??= Application.Current?.Dispatcher ?? Dispatcher.CurrentDispatcher;
        notificationManager = new ToastNotificationManager(dispatcher);
        History = new ToastNotificationHistory(dispatcher);
    }

    /// <summary>
    /// Gets the toasts shown through this service, and those the <see cref="BurstLimit"/> held back, newest first.
    /// Register it on its own for view models that show it:
    /// <c>services.AddSingleton(toasts.History)</c>.
    /// </summary>
    public IToastNotificationHistory History { get; }

    /// <summary>
    /// Gets or sets the most toasts shown in a stretch of time; the rest go only into <see cref="History"/>, and their
    /// <c>onClick</c> and <c>onClose</c> actions never run. <see langword="null"/> (the default) shows every toast.
    /// </summary>
    public ToastBurstLimit? BurstLimit { get; set; }

    /// <summary>
    /// Gets or sets the clock the toasts are stamped and counted with; the system clock by default. Set it in tests.
    /// </summary>
    /// <exception cref="ArgumentNullException">The value is <see langword="null"/>.</exception>
    public TimeProvider TimeProvider
    {
        get => timeProvider;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            timeProvider = value;
        }
    }

    /// <inheritdoc />
    public void ShowInformation(
        string title,
        string message,
        string areaName = "",
        TimeSpan? expirationTime = null,
        bool useDesktop = false,
        Action? onClick = null,
        Action? onClose = null)
        => Show(
            ToastNotificationType.Information,
            title,
            message,
            areaName,
            expirationTime,
            useDesktop,
            onClick,
            onClose);

    /// <inheritdoc />
    public void ShowSuccess(
        string title,
        string message,
        string areaName = "",
        TimeSpan? expirationTime = null,
        bool useDesktop = false,
        Action? onClick = null,
        Action? onClose = null)
        => Show(
            ToastNotificationType.Success,
            title,
            message,
            areaName,
            expirationTime,
            useDesktop,
            onClick,
            onClose);

    /// <inheritdoc />
    public void ShowWarning(
        string title,
        string message,
        string areaName = "",
        TimeSpan? expirationTime = null,
        bool useDesktop = false,
        Action? onClick = null,
        Action? onClose = null)
        => Show(
            ToastNotificationType.Warning,
            title,
            message,
            areaName,
            expirationTime,
            useDesktop,
            onClick,
            onClose);

    /// <inheritdoc />
    public void ShowError(
        string title,
        string message,
        string areaName = "",
        TimeSpan? expirationTime = null,
        bool useDesktop = false,
        Action? onClick = null,
        Action? onClose = null)
        => Show(
            ToastNotificationType.Error,
            title,
            message,
            areaName,
            expirationTime,
            useDesktop,
            onClick,
            onClose);

    private void Show(
        ToastNotificationType type,
        string title,
        string message,
        string areaName,
        TimeSpan? expirationTime,
        bool useDesktop,
        Action? onClick,
        Action? onClose)
    {
        var time = timeProvider.GetLocalNow();
        var isShown = TakeToast(time);
        History.Add(new ToastNotificationRecord(time, type, title, message, isShown));

        if (!isShown)
        {
            return;
        }

        // The toast is a control, so it is made on the UI thread: the service is called from any thread.
        notificationManager.ShowMadeOnUiThread(
            useDesktop,
            () => new ToastNotificationContent(type, title, message),
            areaName,
            expirationTime,
            onClick,
            onClose);
    }

    // Whether the burst limit lets one more toast show now; called from any thread.
    private bool TakeToast(DateTimeOffset now)
    {
        if (BurstLimit is not { } limit)
        {
            return true;
        }

        lock (shownTimesLock)
        {
            while (shownTimes.Count > 0 && now - shownTimes.Peek() >= limit.Window)
            {
                _ = shownTimes.Dequeue();
            }

            if (shownTimes.Count >= limit.MaxToasts)
            {
                return false;
            }

            shownTimes.Enqueue(now);
            return true;
        }
    }
}