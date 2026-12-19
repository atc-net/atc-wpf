namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// Default implementation of <see cref="IToastNotificationService"/> and <see cref="IToastNotificationServiceWithHistory"/>
/// that wraps the existing <see cref="ToastNotificationManager"/> for MVVM-friendly notification display.
/// </summary>
/// <remarks>
/// Every toast goes into <see cref="History"/>, and a <see cref="BurstLimit"/> can hold back the rest of a burst so
/// they go only there. Both apply to the toasts shown through this service; a toast shown with
/// <see cref="ToastNotificationManager"/> directly is neither counted nor kept.
/// </remarks>
public class ToastNotificationService : IToastNotificationServiceWithHistory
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
    /// Gets or sets a value indicating whether a toast like one already open (the same kind, title and message) counts on
    /// that toast instead of stacking a second one, in every area and on the desktop, also where the area's own
    /// <see cref="ToastNotificationArea.MergeDuplicates"/> is off. Every toast still goes into <see cref="History"/> and
    /// counts for <see cref="BurstLimit"/>. Defaults to <see langword="false"/>.
    /// </summary>
    public bool MergeDuplicates { get; set; }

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
            category: null,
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
            category: null,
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
            category: null,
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
            category: null,
            areaName,
            expirationTime,
            useDesktop,
            onClick,
            onClose);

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
    /// <param name="actions">
    /// Buttons under the message, such as Undo or Retry; clicking one runs it and closes the toast. A toast with actions is
    /// never merged.
    /// </param>
    /// <returns>
    /// <see langword="true"/> when the toast is shown; <see langword="false"/> when the <see cref="BurstLimit"/> held it
    /// back, so it went only into <see cref="History"/>.
    /// </returns>
    public bool Show(
        ToastNotificationType type,
        string title,
        string message,
        string? category = null,
        string areaName = "",
        TimeSpan? expirationTime = null,
        bool useDesktop = false,
        Action? onClick = null,
        Action? onClose = null,
        IReadOnlyList<ToastNotificationAction>? actions = null)
    {
        var time = timeProvider.GetLocalNow();
        var isShown = TakeToast(time);
        History.Add(new ToastNotificationRecord(time, type, title, message, isShown, category));

        if (!isShown)
        {
            return false;
        }

        // The toast is a control, so it is made on the UI thread: the service is called from any thread.
        notificationManager.ShowMadeOnUiThread(
            useDesktop,
            () => new ToastNotificationContent(type, title, message) { Actions = actions ?? [] },
            areaName,
            expirationTime,
            onClick,
            onClose,
            MergeDuplicates);
        return true;
    }

    /// <summary>
    /// Whether the burst limit lets one more toast show now; called from any thread.
    /// </summary>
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