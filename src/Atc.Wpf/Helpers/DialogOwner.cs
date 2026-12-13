namespace Atc.Wpf.Helpers;

/// <summary>
/// The one rule for the window a dialog box is owned by and centred on, used by every Atc package: the owner the
/// caller gives; else the application's active window, so a dialog raised from a second window belongs to that
/// window; else the main window when it is shown; else the newest visible window; else a hidden main window that was
/// shown before (a tray app's). When it gives no window, open the dialog box without an owner, centred on the screen.
/// </summary>
public static class DialogOwner
{
    /// <summary>
    /// Identifies the <c>CanOwnDialogs</c> attached property: set it to <see langword="false"/> on a window that must
    /// never own a dialog box, such as a transparent overlay that closes on its own. The default is <see langword="true"/>.
    /// </summary>
    public static readonly DependencyProperty CanOwnDialogsProperty = DependencyProperty.RegisterAttached(
        "CanOwnDialogs",
        typeof(bool),
        typeof(DialogOwner),
        new PropertyMetadata(defaultValue: true));

    /// <summary>Gets a value indicating whether a window can own a dialog box.</summary>
    /// <param name="window">The window.</param>
    /// <returns><see langword="false"/> when the window never owns a dialog box.</returns>
    public static bool GetCanOwnDialogs(Window window)
    {
        ArgumentNullException.ThrowIfNull(window);

        return (bool)window.GetValue(CanOwnDialogsProperty);
    }

    /// <summary>Sets a value indicating whether a window can own a dialog box.</summary>
    /// <param name="window">The window.</param>
    /// <param name="value"><see langword="false"/> for a window that never owns a dialog box.</param>
    public static void SetCanOwnDialogs(
        Window window,
        bool value)
    {
        ArgumentNullException.ThrowIfNull(window);

        window.SetValue(CanOwnDialogsProperty, value);
    }

    /// <summary>
    /// Gets the owner for a dialog box by the rule of this class.
    /// </summary>
    /// <param name="owner">The owner the caller gave, which wins.</param>
    /// <returns>The owner, or <see langword="null"/> when there is no application or no window that can own a dialog (during start-up, a tray app that never showed a window).</returns>
    public static Window? Find(Window? owner = null)
    {
        if (owner is not null)
        {
            return owner;
        }

        var application = Application.Current;
        if (application is null || !application.CheckAccess())
        {
            return null;
        }

        return Resolve(
            owner: null,
            application.Windows.OfType<Window>(),
            application.MainWindow,
            window => window.IsActive);
    }

    /// <summary>
    /// Gets the owner for a dialog box a control opens: the window the control is in, else by the rule of this class.
    /// </summary>
    /// <param name="element">The control that opens the dialog box.</param>
    /// <returns>The owner, or <see langword="null"/> when there is none.</returns>
    public static Window? Find(DependencyObject element)
    {
        ArgumentNullException.ThrowIfNull(element);

        return Find(element as Window ?? Window.GetWindow(element));
    }

    /// <summary>
    /// Tells whether a window has been shown: WPF refuses a window as an owner until it has, which gives it its handle.
    /// </summary>
    /// <param name="window">The window.</param>
    /// <returns><see langword="true"/> when the window was shown at least once.</returns>
    public static bool WasShown(Window window)
    {
        ArgumentNullException.ThrowIfNull(window);

        return new System.Windows.Interop.WindowInteropHelper(window).Handle != nint.Zero;
    }

    /// <summary>
    /// The rule, on the windows it is given.
    /// </summary>
    /// <param name="owner">The owner the caller gave.</param>
    /// <param name="openWindows">The application's windows, oldest first.</param>
    /// <param name="mainWindow">The application's main window.</param>
    /// <param name="isActive">Tells whether a window is active.</param>
    /// <returns>The owner; <see langword="null"/> for none.</returns>
    internal static Window? Resolve(
        Window? owner,
        IEnumerable<Window> openWindows,
        Window? mainWindow,
        Func<Window, bool> isActive)
    {
        if (owner is not null)
        {
            return owner;
        }

        var windows = openWindows
            .Where(GetCanOwnDialogs)
            .ToList();

        if (mainWindow is not null && !GetCanOwnDialogs(mainWindow))
        {
            mainWindow = null;
        }

        return windows.Find(window => window.IsVisible && isActive(window))
               ?? (mainWindow is { IsVisible: true } ? mainWindow : null)
               ?? windows.FindLast(window => window.IsVisible)
               ?? (mainWindow is not null && WasShown(mainWindow) ? mainWindow : null);
    }
}