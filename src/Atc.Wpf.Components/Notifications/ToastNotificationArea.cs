namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// A named area that hosts and stacks toast notifications shown by <see cref="ToastNotificationManager"/>.
/// </summary>
[DefaultStyleKey]
public sealed partial class ToastNotificationArea : Control
{
    private readonly Lock itemsLock = new();
    private IList? items;

    [DependencyProperty(DefaultValue = ToastNotificationPosition.BottomRight)]
    private ToastNotificationPosition position;

    [DependencyProperty(DefaultValue = int.MaxValue)]
    private int maxItems;

    /// <summary>
    /// Gets or sets a value indicating whether a notification's expiration time stops running while the mouse is
    /// over it, so it does not close while the user reads it or moves to one of its buttons. Defaults to <see langword="true"/>.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool pauseOnHover;

    /// <summary>
    /// Gets or sets a value indicating whether a toast like one already open, with the same kind, title and message,
    /// counts on that toast (shown as a badge) and starts its time again instead of stacking a second toast. Only a
    /// <see cref="ToastNotificationContent"/> without actions is merged; the newest one's click action is kept and every
    /// close action runs when the toast closes. Defaults to <see langword="false"/>; see also
    /// <see cref="ToastNotificationService.MergeDuplicates"/>.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool mergeDuplicates;

    /// <summary>
    /// The notifications shown now, oldest first, without those closing.
    /// </summary>
    internal IReadOnlyList<ToastNotification> GetOpenToasts()
    {
        lock (itemsLock)
        {
            return items?.OfType<ToastNotification>().Where(t => !t.IsClosing).ToList() ?? [];
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ToastNotificationArea"/> class. The area is registered with the
    /// <see cref="ToastNotificationManager"/> while it is loaded, so an area in a view that has been unloaded no longer receives notifications.
    /// </summary>
    public ToastNotificationArea()
    {
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        var itemsControl = GetTemplateChild("PART_Items") as Panel;
        items = itemsControl?.Children;
    }

    /// <summary>
    /// Shows a toast notification. Fire-and-forget wrapper for <see cref="ShowAsync(ContentControl, TimeSpan, Action?, Action?)"/>.
    /// </summary>
    /// <param name="contentControl">The content to display.</param>
    /// <param name="expirationTime">Time before auto-close. Use TimeSpan.MaxValue for no auto-close.</param>
    /// <param name="onClick">Action to invoke when clicked.</param>
    /// <param name="onClose">Action to invoke when closed.</param>
    public void Show(
        ContentControl contentControl,
        TimeSpan expirationTime,
        Action? onClick,
        Action? onClose)
        => _ = ShowAsync(
            contentControl,
            expirationTime,
            onClick,
            onClose);

    /// <summary>
    /// Shows a toast notification, merged into an open one like it when <paramref name="mergeDuplicates"/> or
    /// <see cref="MergeDuplicates"/> says so.
    /// </summary>
    internal void Show(
        ContentControl contentControl,
        TimeSpan expirationTime,
        Action? onClick,
        Action? onClose,
        bool mergeDuplicates)
        => _ = ShowAsync(
            contentControl,
            expirationTime,
            onClick,
            onClose,
            mergeDuplicates);

    /// <summary>
    /// Shows a toast notification asynchronously.
    /// </summary>
    /// <param name="contentControl">The content to display.</param>
    /// <param name="expirationTime">Time before auto-close. Use TimeSpan.MaxValue for no auto-close.</param>
    /// <param name="onClick">Action to invoke when clicked.</param>
    /// <param name="onClose">Action to invoke when closed.</param>
    /// <returns>A task that completes when the notification expires or is closed.</returns>
    public Task ShowAsync(
        ContentControl contentControl,
        TimeSpan expirationTime,
        Action? onClick,
        Action? onClose)
        => ShowAsync(
            contentControl,
            expirationTime,
            onClick,
            onClose,
            mergeDuplicates: false);

    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
    internal async Task ShowAsync(
        ContentControl contentControl,
        TimeSpan expirationTime,
        Action? onClick,
        Action? onClose,
        bool mergeDuplicates)
    {
        // Checked before the content gets a host, so an area that cannot show it does not take the content away from one that can.
        if (!IsLoaded)
        {
            return;
        }

        var w = Window.GetWindow(this);
        if (w is null)
        {
            return;
        }

        var x = PresentationSource.FromVisual(w);
        if (x is null)
        {
            return;
        }

        if ((mergeDuplicates || MergeDuplicates) &&
            TryMerge(contentControl, expirationTime, onClick, onClose))
        {
            return;
        }

        var toastNotification = new ToastNotification
        {
            Content = contentControl,
        };

        toastNotification.ClickAction = onClick;

        toastNotification.NotificationClosed += (_, _) => onClose?.Invoke();
        toastNotification.NotificationClosed += OnNotificationClosed;

        IReadOnlyList<ToastNotification> toastNotificationsToClose;

        lock (itemsLock)
        {
            items ??= new List<ToastNotification>();
            items.Add(toastNotification);

            var openNotifications = items
                .OfType<ToastNotification>()
                .Where(i => !i.IsClosing)
                .ToArray();
            toastNotificationsToClose = SelectOverflow(openNotifications, MaxItems);
        }

        foreach (var toastNotificationToClose in toastNotificationsToClose)
        {
            await toastNotificationToClose
                .CloseAsync()
                .ConfigureAwait(true);
        }

        if (expirationTime == TimeSpan.MaxValue)
        {
            return;
        }

        await toastNotification
            .WaitForExpiryAsync(expirationTime, PauseOnHover)
            .ConfigureAwait(true);
        await toastNotification
            .CloseAsync()
            .ConfigureAwait(true);
    }

    /// <summary>
    /// Whether two contents are the same toast: both plain <see cref="ToastNotificationContent"/> without actions
    /// (delegates can't be compared), with the same kind, title and message.
    /// </summary>
    internal static bool IsDuplicate(
        object? open,
        object? shown)
        => open is ToastNotificationContent { Actions.Count: 0 } a &&
           shown is ToastNotificationContent { Actions.Count: 0 } b &&
           a.Type == b.Type &&
           string.Equals(a.Title, b.Title, StringComparison.Ordinal) &&
           string.Equals(a.Message, b.Message, StringComparison.Ordinal);

    /// <summary>
    /// Counts the toast on an open one like it: the newest click action is kept, every close action runs when the toast
    /// closes, and its time starts again.
    /// </summary>
    private bool TryMerge(
        ContentControl contentControl,
        TimeSpan expirationTime,
        Action? onClick,
        Action? onClose)
    {
        ToastNotification? open;

        lock (itemsLock)
        {
            open = items?
                .OfType<ToastNotification>()
                .LastOrDefault(t => !t.IsClosing && IsDuplicate(t.Content, contentControl));
        }

        if (open is null)
        {
            return false;
        }

        if (onClick is not null)
        {
            open.ClickAction = onClick;
        }

        if (onClose is not null)
        {
            open.NotificationClosed += (_, _) => onClose();
        }

        open.AddDuplicate(expirationTime);
        return true;
    }

    /// <summary>
    /// The notifications to close so that at most <paramref name="maxItems"/> stay open.
    /// </summary>
    /// <param name="openOldestFirst">The open notifications, oldest first.</param>
    internal static IReadOnlyList<T> SelectOverflow<T>(
        IReadOnlyList<T> openOldestFirst,
        int maxItems)
        => openOldestFirst
            .Take(System.Math.Max(0, openOldestFirst.Count - maxItems))
            .ToList();

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
        => ToastNotificationManager.AddArea(this);

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
        => ToastNotificationManager.RemoveArea(this);

    private void OnNotificationClosed(
        object sender,
        RoutedEventArgs routedEventArgs)
    {
        var notification = sender as ToastNotification;

        lock (itemsLock)
        {
            items?.Remove(notification);
        }
    }
}