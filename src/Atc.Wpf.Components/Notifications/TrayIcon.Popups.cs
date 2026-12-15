namespace Atc.Wpf.Components.Notifications;

/// <content>
/// What opens at the icon: the context menu, a WPF tooltip on hover and a WPF popup on a click, each placed at the
/// point the shell gives (the mouse, or the icon itself when the keyboard was used).
/// </content>
public partial class TrayIcon
{
    private ToolTip? ownToolTip;

    /// <summary>
    /// A WPF tooltip shown while the mouse is over the icon, instead of the shell's text tooltip: any content, or a
    /// <see cref="ToolTip"/> of its own. <see cref="ToolTipText"/> is still given to the shell for screen readers and
    /// the notification area's overflow; set it as well.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnTrayToolTipChanged))]
    private object? trayToolTip;

    /// <summary>
    /// A WPF popup opened at the icon when it is clicked or selected with Enter or Space, such as a small panel with
    /// the application's status and actions. It closes when the user clicks elsewhere, presses Escape or clicks the
    /// icon again. Give the content its own background; the popup has none.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnTrayPopupChanged))]
    private UIElement? trayPopup;

    /// <summary>
    /// Gets the tooltip shown for <see cref="TrayToolTip"/> while the mouse is over the icon.
    /// </summary>
    internal ToolTip? OpenToolTip { get; private set; }

    /// <summary>
    /// Gets the popup that shows <see cref="TrayPopup"/>, made the first time it opens.
    /// </summary>
    internal Popup? TrayPopupHost { get; private set; }

    private static void OnTrayToolTipChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var trayIcon = (TrayIcon)d;
        trayIcon.CloseTrayToolTip();

        if (trayIcon.ownToolTip is not null)
        {
            trayIcon.ownToolTip.Content = null;
            trayIcon.ownToolTip = null;
        }

        // The shell shows its own tooltip only without a WPF one.
        if (trayIcon.isActive && (e.OldValue is null) != (e.NewValue is null))
        {
            trayIcon.UpdateIcon();
        }
    }

    private static void OnTrayPopupChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var trayIcon = (TrayIcon)d;
        trayIcon.CloseTrayPopup();

        if (trayIcon.TrayPopupHost is not null)
        {
            trayIcon.TrayPopupHost.Child = null;
        }
    }

    private void OpenContextMenu(TrayIconMessage message)
    {
        var menu = ContextMenu;
        if (menu is null || host is null)
        {
            return;
        }

        CloseTrayToolTip();
        CloseTrayPopup();
        InheritDataContext(menu);

        // At the shell's point, so a menu opened with the keyboard (Shift+F10 or the menu key) opens at the icon and
        // not where the mouse happens to be.
        var point = host.ToDeviceIndependent(message.X, message.Y);
        menu.PlacementTarget = this;
        menu.Placement = PlacementMode.AbsolutePoint;
        menu.HorizontalOffset = point.X;
        menu.VerticalOffset = point.Y;
        menu.Opened -= OnContextMenuOpened;
        menu.Opened += OnContextMenuOpened;
        menu.IsOpen = true;
    }

    private void OnContextMenuOpened(
        object sender,
        RoutedEventArgs e)
        => BringToForeground((Visual)sender);

    private void OpenTrayToolTip(TrayIconMessage message)
    {
        if (TrayToolTip is null ||
            host is null ||
            TrayPopupHost is { IsOpen: true } ||
            ContextMenu is { IsOpen: true })
        {
            return;
        }

        var toolTip = TrayToolTip as ToolTip ?? (ownToolTip ??= new ToolTip { Content = TrayToolTip });
        InheritDataContext(toolTip);

        var point = host.ToDeviceIndependent(message.X, message.Y);
        toolTip.Placement = PlacementMode.AbsolutePoint;
        toolTip.HorizontalOffset = point.X;
        toolTip.VerticalOffset = point.Y;
        toolTip.IsOpen = true;
        OpenToolTip = toolTip;
    }

    private void CloseTrayToolTip()
    {
        if (OpenToolTip is null)
        {
            return;
        }

        OpenToolTip.IsOpen = false;
        OpenToolTip = null;
    }

    /// <summary>
    /// Opens <see cref="TrayPopup"/> at the icon, or closes it when it is open.
    /// </summary>
    private void ToggleTrayPopup(TrayIconMessage message)
    {
        if (TrayPopup is null || host is null)
        {
            return;
        }

        if (TrayPopupHost is { IsOpen: true })
        {
            CloseTrayPopup();
            return;
        }

        CloseTrayToolTip();

        var popup = TrayPopupHost ??= CreateTrayPopupHost();
        if (!ReferenceEquals(popup.Child, TrayPopup))
        {
            popup.Child = TrayPopup;
        }

        var point = host.ToDeviceIndependent(message.X, message.Y);
        popup.HorizontalOffset = point.X;
        popup.VerticalOffset = point.Y;
        popup.IsOpen = true;
    }

    private void CloseTrayPopup()
    {
        if (TrayPopupHost is { IsOpen: true })
        {
            TrayPopupHost.IsOpen = false;
        }
    }

    /// <summary>
    /// Whether the popup closed a moment ago: a click on the icon while it is open first closes it (a click outside
    /// it), and that click must not open it again.
    /// </summary>
    private bool TrayPopupJustClosed()
        => TrayPopupHost is TrayIconPopup { ClosedAt: > 0 } popup &&
           host is not null &&
           Environment.TickCount64 - popup.ClosedAt < host.DoubleClickTime.TotalMilliseconds;

    private Popup CreateTrayPopupHost()
    {
        var popup = new TrayIconPopup
        {
            AllowsTransparency = true,
            Placement = PlacementMode.AbsolutePoint,
            StaysOpen = false,
        };
        InheritDataContext(popup);
        popup.Opened += OnTrayPopupOpened;
        popup.PreviewKeyDown += OnTrayPopupPreviewKeyDown;
        return popup;
    }

    private void OnTrayPopupOpened(
        object? sender,
        EventArgs e)
    {
        if (TrayPopupHost?.Child is not { } child)
        {
            return;
        }

        BringToForeground(child);
        child.MoveFocus(new TraversalRequest(FocusNavigationDirection.First));
    }

    private void OnTrayPopupPreviewKeyDown(
        object sender,
        KeyEventArgs e)
    {
        if (e.Key != Key.Escape)
        {
            return;
        }

        e.Handled = true;
        CloseTrayPopup();
    }

    /// <summary>
    /// The popup for <see cref="TrayPopup"/>, which knows when it closed: the moment <see cref="Popup.IsOpen"/> turns
    /// false, which is not always when <see cref="Popup.Closed"/> is raised.
    /// </summary>
    private sealed class TrayIconPopup : Popup
    {
        /// <summary>
        /// Gets when the popup closed last (<see cref="Environment.TickCount64"/>), or 0 while it is open.
        /// </summary>
        public long ClosedAt { get; private set; }

        protected override void OnPropertyChanged(
            DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);

            if (e.Property == IsOpenProperty)
            {
                ClosedAt = e.NewValue is true
                    ? 0
                    : Environment.TickCount64;
            }
        }
    }
}