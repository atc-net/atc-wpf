namespace Atc.Wpf.Components.Notifications;

public partial class ToastNotificationsOverlayWindow
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ToastNotificationsOverlayWindow"/> class.
    /// </summary>
    public ToastNotificationsOverlayWindow()
    {
        // WPF made this window the app's MainWindow if it had none (a tray app): give that back, so the app's own
        // first window becomes its main window and the overlay never owns a dialog.
        if (Application.Current is { } application &&
            application.CheckAccess() &&
            ReferenceEquals(application.MainWindow, this))
        {
            application.MainWindow = null;
        }

        InitializeComponent();
    }
}