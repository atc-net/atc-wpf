namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// Runs a <see cref="ToastNotification"/>'s expiration time and completes <see cref="Task"/> when the time has run out
/// or the notification starts closing. The time does not run while the keyboard focus is inside the notification, so a
/// keyboard user can reach its buttons, nor (optionally) while the mouse is over it.
/// </summary>
internal sealed class ToastNotificationExpiry
{
    private static readonly TimeSpan MaxTimerInterval = TimeSpan.FromMilliseconds(int.MaxValue);

    private readonly ToastNotification notification;
    private readonly bool pauseOnHover;
    private readonly TaskCompletionSource completion = new();
    private readonly Stopwatch stopwatch = new();
    private readonly DispatcherTimer timer;
    private TimeSpan remaining;
    private bool isMouseOver;
    private bool isFocusInside;

    public ToastNotificationExpiry(
        ToastNotification notification,
        TimeSpan expirationTime,
        bool pauseOnHover)
    {
        this.notification = notification;
        this.pauseOnHover = pauseOnHover;
        remaining = expirationTime;
        timer = new DispatcherTimer(DispatcherPriority.Normal, notification.Dispatcher);

        timer.Tick += OnTick;
        notification.NotificationCloseInvoked += OnCloseInvoked;
        notification.GotKeyboardFocus += OnGotKeyboardFocus;
        notification.LostKeyboardFocus += OnLostKeyboardFocus;

        if (pauseOnHover)
        {
            notification.MouseEnter += OnMouseEnter;
            notification.MouseLeave += OnMouseLeave;
            isMouseOver = notification.IsMouseOver;
        }

        isFocusInside = notification.IsKeyboardFocusWithin;

        if (notification.IsClosing)
        {
            Finish();
        }
        else if (!IsHeld)
        {
            Run();
        }
    }

    /// <summary>
    /// Gets the task that completes when the notification has expired or starts closing.
    /// </summary>
    public Task Task => completion.Task;

    private bool IsHeld
        => isMouseOver || isFocusInside;

    /// <summary>
    /// Starts the time again from <paramref name="expirationTime"/>, as when the same toast is shown again.
    /// </summary>
    /// <param name="expirationTime">How long the notification is shown from now.</param>
    public void Restart(TimeSpan expirationTime)
    {
        if (completion.Task.IsCompleted)
        {
            return;
        }

        timer.Stop();
        remaining = expirationTime;

        if (!IsHeld)
        {
            Run();
        }
    }

    private void Run()
    {
        if (remaining <= TimeSpan.Zero)
        {
            Finish();
            return;
        }

        timer.Interval = remaining < MaxTimerInterval
            ? remaining
            : MaxTimerInterval;
        stopwatch.Restart();
        timer.Start();
    }

    private void Hold()
    {
        if (!timer.IsEnabled)
        {
            return;
        }

        timer.Stop();
        remaining -= stopwatch.Elapsed;
    }

    private void ReleaseIfFree()
    {
        if (!IsHeld && !timer.IsEnabled && !completion.Task.IsCompleted)
        {
            Run();
        }
    }

    private void Finish()
    {
        timer.Stop();
        timer.Tick -= OnTick;
        notification.NotificationCloseInvoked -= OnCloseInvoked;
        notification.GotKeyboardFocus -= OnGotKeyboardFocus;
        notification.LostKeyboardFocus -= OnLostKeyboardFocus;

        if (pauseOnHover)
        {
            notification.MouseEnter -= OnMouseEnter;
            notification.MouseLeave -= OnMouseLeave;
        }

        completion.TrySetResult();
    }

    /// <summary>
    /// Whether an element is the notification or inside it, through its visual or logical parents.
    /// </summary>
    private bool IsInside(object? element)
    {
        var current = element as DependencyObject;

        while (current is not null)
        {
            if (ReferenceEquals(current, notification))
            {
                return true;
            }

            current = (current is Visual or System.Windows.Media.Media3D.Visual3D
                          ? VisualTreeHelper.GetParent(current)
                          : null)
                      ?? LogicalTreeHelper.GetParent(current);
        }

        return false;
    }

    private void OnTick(
        object? sender,
        EventArgs e)
    {
        timer.Stop();
        remaining -= stopwatch.Elapsed;

        // An expiration time longer than one timer interval allows runs in several steps.
        if (remaining > TimeSpan.Zero && timer.Interval == MaxTimerInterval)
        {
            Run();
            return;
        }

        Finish();
    }

    private void OnMouseEnter(
        object sender,
        MouseEventArgs e)
    {
        isMouseOver = true;
        Hold();
    }

    private void OnMouseLeave(
        object sender,
        MouseEventArgs e)
    {
        isMouseOver = false;
        ReleaseIfFree();
    }

    private void OnGotKeyboardFocus(
        object sender,
        KeyboardFocusChangedEventArgs e)
    {
        isFocusInside = true;
        Hold();
    }

    private void OnLostKeyboardFocus(
        object sender,
        KeyboardFocusChangedEventArgs e)
    {
        // Focus moving from one button of the toast to another stays inside.
        isFocusInside = IsInside(e.NewFocus);
        ReleaseIfFree();
    }

    private void OnCloseInvoked(
        object sender,
        RoutedEventArgs e)
        => Finish();
}