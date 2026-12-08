namespace Atc.Wpf.AppVersion;

/// <summary>
/// What <see cref="IApplicationUpdateService.ApplyUpdate"/> does with the latest release.
/// </summary>
public enum UpdateAction
{
    /// <summary>
    /// Opens the direct download link of the release's installer, so the browser downloads it.
    /// The installer is the asset that matches <see cref="AppVersionOptions.InstallerAssetPattern"/>
    /// (or the only <c>.msi</c>, else the only <c>.exe</c>); without one, the release page opens instead.
    /// An installer without a link that the provider fetches itself (<see cref="IApplicationReleaseAssetSource"/>,
    /// e.g. a blob in a private container) is downloaded in the app, as with <see cref="DownloadAndInstall"/>.
    /// </summary>
    DownloadInstaller,

    /// <summary>
    /// Opens the web page of the release.
    /// </summary>
    OpenReleasePage,

    /// <summary>
    /// Does nothing; the application handles <see cref="IApplicationUpdateService.UpdateRequested"/>.
    /// </summary>
    None,

    /// <summary>
    /// Downloads the release's installer in the app, with progress, and checks its size and SHA-256 checksum
    /// when the release publishes them. The installer then runs when the application exits
    /// (<see cref="IApplicationUpdateService.InstallNow"/> closes it at once). An installer that is not an
    /// <c>.msi</c> or <c>.exe</c>, or that cannot be fetched, falls back to <see cref="DownloadInstaller"/>.
    /// </summary>
    DownloadAndInstall,
}