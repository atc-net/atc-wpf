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
        if (owner is not null)
        {
            return owner;
        }

        var application = Application.Current;
        if (application is null)
        {
            return null;
        }

        return application.Windows
                   .OfType<Window>()
                   .FirstOrDefault(window => window.IsVisible && window.IsActive)
               ?? application.MainWindow;
    }
}