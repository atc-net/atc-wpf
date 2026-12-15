namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// An icon in the Windows notification area (system tray), with a tooltip, click commands,
/// a context menu and desktop toast notifications.
/// </summary>
/// <remarks>
/// The icon is shown while <see cref="UIElement.Visibility"/> is <see cref="Visibility.Visible"/>.
/// When the element is in the visual tree, it follows the tree: unloading removes the icon and loading adds it again.
/// The icon is removed on <see cref="Dispose()"/> and when the dispatcher shuts down.
/// </remarks>
public partial class TrayIcon : FrameworkElement, IDisposable
{
    private readonly Func<ITrayIconHost> hostFactory;
    private ITrayIconHost? host;
    private Dispatcher? shutdownDispatcher;
    private bool isActive;
    private bool isUnloaded;
    private bool isDisposed;

    /// <summary>
    /// Gets a value indicating whether the icon is currently shown in the notification area.
    /// </summary>
    [DependencyProperty(DefaultValue = false, IsReadOnly = true)]
    private bool isCreated;

    /// <summary>
    /// The image shown in the notification area; the application icon when <see langword="null"/>.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnIconPropertyChanged))]
    private ImageSource? iconSource;

    /// <summary>
    /// The tooltip shown when the mouse hovers over the icon; the shell shows at most 127 characters.
    /// </summary>
    [DependencyProperty(DefaultValue = "", PropertyChangedCallback = nameof(OnIconPropertyChanged))]
    private string toolTipText;

    /// <summary>
    /// The command executed when the icon is clicked or selected with the keyboard.
    /// </summary>
    [DependencyProperty]
    private ICommand? clickCommand;

    /// <summary>
    /// The command executed when the icon is double-clicked.
    /// </summary>
    [DependencyProperty]
    private ICommand? doubleClickCommand;

    /// <summary>
    /// The parameter passed to <see cref="ClickCommand"/> and <see cref="DoubleClickCommand"/>.
    /// </summary>
    [DependencyProperty]
    private object? commandParameter;

    /// <summary>
    /// Initializes a new instance of the <see cref="TrayIcon"/> class.
    /// </summary>
    public TrayIcon()
        : this(static () => new ShellTrayIconHost())
    {
    }

    internal TrayIcon(Func<ITrayIconHost> hostFactory)
    {
        this.hostFactory = hostFactory;
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;

        // Created in code and never added to a tree, the element is never initialized; add the icon once
        // the caller has set the properties.
        _ = Dispatcher.BeginInvoke(DispatcherPriority.Loaded, UpdateIcon);
    }

    /// <summary>
    /// Occurs when the icon is clicked or selected with the keyboard.
    /// </summary>
    /// <remarks>
    /// When a <see cref="DoubleClick"/> handler or a <see cref="DoubleClickCommand"/> is set, a click waits for the system's
    /// double-click time and is not raised for a double-click; otherwise it is raised at once. Enter or Space on the
    /// icon raises it at once.
    /// </remarks>
    public event EventHandler? Click;

    /// <summary>
    /// Occurs when the icon is double-clicked.
    /// </summary>
    public event EventHandler? DoubleClick;

    /// <summary>
    /// Gets or sets the service used by <see cref="ShowNotification"/>; a <see cref="ToastNotificationService"/>
    /// when not set.
    /// </summary>
    public IToastNotificationService? NotificationService { get; set; }

    /// <summary>
    /// Shows a desktop toast notification, typically to report something while the application is in the tray.
    /// </summary>
    /// <param name="title">The title.</param>
    /// <param name="message">The message.</param>
    /// <param name="type">The notification type.</param>
    /// <param name="expirationTime">How long the notification is shown; the service default when <see langword="null"/>.</param>
    /// <param name="onClick">Called when the user clicks the notification, for example to restore the main window.</param>
    public void ShowNotification(
        string title,
        string message,
        ToastNotificationType type = ToastNotificationType.Information,
        TimeSpan? expirationTime = null,
        Action? onClick = null)
    {
        var service = NotificationService ??= new ToastNotificationService(Dispatcher);

        switch (type)
        {
            case ToastNotificationType.Success:
                service.ShowSuccess(title, message, expirationTime: expirationTime, useDesktop: true, onClick: onClick);
                break;
            case ToastNotificationType.Warning:
                service.ShowWarning(title, message, expirationTime: expirationTime, useDesktop: true, onClick: onClick);
                break;
            case ToastNotificationType.Error:
                service.ShowError(title, message, expirationTime: expirationTime, useDesktop: true, onClick: onClick);
                break;
            default:
                service.ShowInformation(title, message, expirationTime: expirationTime, useDesktop: true, onClick: onClick);
                break;
        }
    }

    /// <summary>
    /// Removes the icon from the notification area.
    /// </summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Removes the icon from the notification area.
    /// </summary>
    /// <param name="disposing"><see langword="true"/> when called from <see cref="Dispose()"/>.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (isDisposed)
        {
            return;
        }

        isDisposed = true;

        if (disposing)
        {
            ReleaseHost();
            Loaded -= OnLoaded;
            Unloaded -= OnUnloaded;
        }
    }

    /// <inheritdoc />
    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);
        UpdateIcon();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(
        DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.Property == VisibilityProperty && isActive)
        {
            UpdateIcon();
        }
    }

    private static void OnIconPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var trayIcon = (TrayIcon)d;
        if (trayIcon.isActive)
        {
            trayIcon.UpdateIcon();
        }
    }

    private void UpdateIcon()
    {
        if (isDisposed || DesignerProperties.GetIsInDesignMode(this))
        {
            return;
        }

        // From here on, property changes update the icon right away.
        isActive = true;

        if (isUnloaded || Visibility != Visibility.Visible)
        {
            ReleaseHost();
            return;
        }

        if (IsCreated && host is not null)
        {
            host.Update(IconSource, ToolTipText, showsStandardToolTip: TrayToolTip is null);
            return;
        }

        host ??= CreateHost();
        IsCreated = host.Add(IconSource, ToolTipText, showsStandardToolTip: TrayToolTip is null);
    }

    private ITrayIconHost CreateHost()
    {
        var newHost = hostFactory();
        newHost.ActionReceived = OnActionReceived;
        newHost.TaskbarCreated = OnTaskbarCreated;

        shutdownDispatcher = Dispatcher;
        shutdownDispatcher.ShutdownStarted += OnDispatcherShutdownStarted;
        return newHost;
    }

    private void ReleaseHost()
    {
        if (shutdownDispatcher is not null)
        {
            shutdownDispatcher.ShutdownStarted -= OnDispatcherShutdownStarted;
            shutdownDispatcher = null;
        }

        if (host is not null)
        {
            host.ActionReceived = null;
            host.TaskbarCreated = null;
            host.Dispose();
            host = null;
        }

        StopWaitingForDoubleClick();
        CloseTrayToolTip();
        CloseTrayPopup();
        IsCreated = false;
    }

    private void OnActionReceived(TrayIconMessage message)
    {
        switch (message.Action)
        {
            case TrayIconAction.Click:
                OnSelect(message);
                break;
            case TrayIconAction.KeyClick:
                OnKeySelect(message);
                break;
            case TrayIconAction.DoubleClick:
                OnDoubleClick();
                break;
            case TrayIconAction.ContextMenu:
                OpenContextMenu(message);
                break;
            case TrayIconAction.PopupOpen:
                OpenTrayToolTip(message);
                break;
            case TrayIconAction.PopupClose:
                CloseTrayToolTip();
                break;
            case TrayIconAction.BalloonClick:
                BalloonTipClicked?.Invoke(this, EventArgs.Empty);
                break;
            case TrayIconAction.BalloonClosed:
                BalloonTipClosed?.Invoke(this, EventArgs.Empty);
                break;
        }
    }

    private void ExecuteCommand(ICommand? command)
    {
        if (command?.CanExecute(CommandParameter) == true)
        {
            command.Execute(CommandParameter);
        }
    }

    /// <summary>
    /// The menu, popup or tooltip is not opened through a service that would give it the DataContext, so it takes the
    /// icon's unless it has its own.
    /// </summary>
    private void InheritDataContext(FrameworkElement element)
    {
        if (element.ReadLocalValue(DataContextProperty) == DependencyProperty.UnsetValue)
        {
            element.SetBinding(DataContextProperty, new Binding(nameof(DataContext)) { Source = this });
        }
    }

    /// <summary>
    /// Brings the window of an opened menu or popup to the foreground: without it, the menu or popup does not close
    /// when the user clicks outside it.
    /// </summary>
    private void BringToForeground(Visual visual)
    {
        if (PresentationSource.FromVisual(visual) is HwndSource source)
        {
            host?.SetForegroundWindow(source.Handle);
        }
    }

    private void OnTaskbarCreated()
    {
        IsCreated = false;
        UpdateIcon();
    }

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        isUnloaded = false;
        UpdateIcon();
    }

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
    {
        isUnloaded = true;
        UpdateIcon();
    }

    private void OnDispatcherShutdownStarted(
        object? sender,
        EventArgs e)
        => Dispose();
}