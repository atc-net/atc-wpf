namespace Atc.Wpf.AppVersion;

/// <summary>
/// Shows the <see cref="AboutDialogBox"/> and the <see cref="ApplicationUpdateDialogBox"/>.
/// </summary>
public sealed class AppVersionDialogService : IAppVersionDialogService
{
    private readonly AppVersionOptions options;
    private readonly IApplicationUpdateService updateService;

    /// <summary>
    /// Initializes a new instance of the <see cref="AppVersionDialogService"/> class.
    /// </summary>
    /// <param name="options">The options; the About box shows <see cref="AppVersionOptions.About"/>.</param>
    /// <param name="updateService">The update service the update dialog uses.</param>
    public AppVersionDialogService(
        AppVersionOptions options,
        IApplicationUpdateService updateService)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(updateService);

        this.options = options;
        this.updateService = updateService;
    }

    /// <inheritdoc />
    public void ShowAbout(Window? owner = null)
    {
        var dialog = new AboutDialogBox(ResolveOwner(owner), options.About, updateService.CurrentVersion);
        dialog.ShowDialog();
    }

    /// <inheritdoc />
    public void ShowCheckForUpdates(Window? owner = null)
    {
        var dialog = new ApplicationUpdateDialogBox(ResolveOwner(owner), updateService, options.About);
        dialog.ShowDialog();
    }

    internal static Window? ResolveOwner(Window? owner)
    {
        var application = Application.Current;

        return ResolveOwner(
            owner,
            application?.Windows.OfType<Window>() ?? [],
            application?.MainWindow,
            window => window.IsActive);
    }

    /// <summary>
    /// Picks the owner of a dialog box by the rule <c>DialogService.GetOwnerWindow</c> in Atc.Wpf.Components uses: the
    /// given owner; else the active window; else the main window when it is visible; else the newest visible window
    /// (a main window that was never shown is passed over, as WPF refuses it as an owner); else a hidden main window
    /// that was shown once (a tray app); else none, and the dialog is centred on the screen.
    /// </summary>
    /// <param name="owner">The owner the caller gave.</param>
    /// <param name="openWindows">The application's windows, oldest first.</param>
    /// <param name="mainWindow">The application's main window.</param>
    /// <param name="isActive">Tells whether a window is active.</param>
    /// <returns>The owner; <see langword="null"/> for none.</returns>
    internal static Window? ResolveOwner(
        Window? owner,
        IEnumerable<Window> openWindows,
        Window? mainWindow,
        Func<Window, bool> isActive)
    {
        if (owner is not null)
        {
            return owner;
        }

        var windows = openWindows.ToList();

        return windows.Find(window => window.IsVisible && isActive(window))
               ?? (mainWindow is { IsVisible: true } ? mainWindow : null)
               ?? windows.FindLast(window => window.IsVisible)
               ?? (mainWindow is not null && WasShown(mainWindow) ? mainWindow : null);
    }

    // WPF refuses a window as an owner until it has been shown once, which gives it its handle.
    private static bool WasShown(Window window)
        => new System.Windows.Interop.WindowInteropHelper(window).Handle != nint.Zero;
}