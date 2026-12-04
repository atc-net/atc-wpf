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
}