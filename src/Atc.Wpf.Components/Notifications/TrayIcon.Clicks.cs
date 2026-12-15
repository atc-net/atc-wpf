namespace Atc.Wpf.Components.Notifications;

/// <content>
/// A click and a double-click told apart: with something listening for the double-click, a click waits for the
/// system's double-click time.
/// </content>
public partial class TrayIcon
{
    private DispatcherTimer? clickTimer;
    private TrayIconMessage waitingClick;
    private bool isWaitingClickClosingThePopup;
    private long ignoresSelectUntil;

    private bool WaitsForDoubleClick
        => DoubleClick is not null || DoubleClickCommand is not null;

    /// <summary>
    /// A select by the mouse: the click, unless it is the start of a double-click or the release that ends one.
    /// </summary>
    private void OnSelect(TrayIconMessage message)
    {
        if (ignoresSelectUntil != 0 && Environment.TickCount64 < ignoresSelectUntil)
        {
            // Windows sends a select for the second release of a double-click as well.
            ignoresSelectUntil = 0;
            return;
        }

        ignoresSelectUntil = 0;
        var popupJustClosed = TrayPopupJustClosed();

        if (!WaitsForDoubleClick || host is null)
        {
            RaiseClick(message, popupJustClosed);
            return;
        }

        waitingClick = message;
        isWaitingClickClosingThePopup = popupJustClosed;
        clickTimer ??= CreateClickTimer();
        clickTimer.Stop();
        clickTimer.Interval = host.DoubleClickTime;
        clickTimer.Start();
    }

    /// <summary>
    /// Enter or Space on the icon: never the start of a double-click.
    /// </summary>
    private void OnKeySelect(TrayIconMessage message)
    {
        StopWaitingForDoubleClick();
        RaiseClick(message, TrayPopupJustClosed());
    }

    private void OnDoubleClick()
    {
        var waited = StopWaitingForDoubleClick();

        if (waited && host is not null)
        {
            ignoresSelectUntil = Environment.TickCount64 + (long)host.DoubleClickTime.TotalMilliseconds;
        }

        DoubleClick?.Invoke(this, EventArgs.Empty);
        ExecuteCommand(DoubleClickCommand);
    }

    private void RaiseClick(
        TrayIconMessage message,
        bool popupJustClosed)
    {
        Click?.Invoke(this, EventArgs.Empty);
        ExecuteCommand(ClickCommand);

        // The click on the icon that closed the open popup (a click outside it) does not open it again.
        if (!popupJustClosed)
        {
            ToggleTrayPopup(message);
        }
    }

    /// <summary>
    /// Stops waiting for a double-click and drops the waiting click.
    /// </summary>
    /// <returns><see langword="true"/> if a click was waiting.</returns>
    private bool StopWaitingForDoubleClick()
    {
        if (clickTimer is not { IsEnabled: true })
        {
            return false;
        }

        clickTimer.Stop();
        return true;
    }

    private DispatcherTimer CreateClickTimer()
    {
        var timer = new DispatcherTimer(DispatcherPriority.Input, Dispatcher);
        timer.Tick += OnClickTimerTick;
        return timer;
    }

    private void OnClickTimerTick(
        object? sender,
        EventArgs e)
    {
        clickTimer?.Stop();

        if (!isDisposed)
        {
            RaiseClick(waitingClick, isWaitingClickClosingThePopup);
        }
    }
}