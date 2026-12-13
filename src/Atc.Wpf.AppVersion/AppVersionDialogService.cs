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
        => DialogOwner.Find(owner);

    /// <summary>
    /// Picks the owner of a dialog box by the rule of <see cref="DialogOwner"/>, which every Atc package shares.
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
        => DialogOwner.Resolve(owner, openWindows, mainWindow, isActive);
}