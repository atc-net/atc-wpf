namespace Atc.Wpf.AppVersion;

/// <summary>
/// Checks for a newer version of the application and runs the update action.
/// </summary>
/// <remarks>
/// Property changes and events are raised on the UI thread. Checks run off the UI thread and never throw because
/// the provider failed (e.g. offline): the state becomes <see cref="ApplicationUpdateState.Failed"/> instead.
/// </remarks>
public interface IApplicationUpdateService : INotifyPropertyChanged
{
    /// <summary>
    /// Raised once per newer release, when a check finds it.
    /// </summary>
    event EventHandler<ApplicationUpdateAvailableEventArgs>? UpdateAvailable;

    /// <summary>
    /// Raised by <see cref="ApplyUpdate"/> before the update action runs; set
    /// <see cref="ApplicationUpdateRequestedEventArgs.Handled"/> to run your own.
    /// </summary>
    event EventHandler<ApplicationUpdateRequestedEventArgs>? UpdateRequested;

    /// <summary>
    /// Gets the installed version.
    /// </summary>
    ApplicationVersion CurrentVersion { get; }

    /// <summary>
    /// Gets the state of the service.
    /// </summary>
    ApplicationUpdateState State { get; }

    /// <summary>
    /// Gets the latest release the last successful check found, if any.
    /// </summary>
    ApplicationRelease? LatestRelease { get; }

    /// <summary>
    /// Gets a value indicating whether the last check found a newer version.
    /// </summary>
    bool IsUpdateAvailable { get; }

    /// <summary>
    /// Gets why the last check failed; <see langword="null"/> when it did not fail.
    /// </summary>
    string? LastErrorMessage { get; }

    /// <summary>
    /// Gets when the last check finished, if one has.
    /// </summary>
    DateTimeOffset? LastCheckedAt { get; }

    /// <summary>
    /// Gets what <see cref="ApplyUpdate"/> does (<see cref="AppVersionOptions.UpdateAction"/>).
    /// </summary>
    UpdateAction UpdateAction { get; }

    /// <summary>
    /// Gets the installer of <see cref="LatestRelease"/>: the asset that matches
    /// <see cref="AppVersionOptions.InstallerAssetPattern"/>, or the only <c>.msi</c>, else the only <c>.exe</c>.
    /// </summary>
    ApplicationReleaseAsset? LatestInstaller { get; }

    /// <summary>
    /// Gets a value indicating whether <see cref="ApplyUpdate"/> downloads <see cref="LatestInstaller"/> in the app:
    /// with <see cref="UpdateAction.DownloadAndInstall"/>, or with <see cref="UpdateAction.DownloadInstaller"/> for an
    /// installer without a link that the provider fetches itself.
    /// </summary>
    bool DownloadsInApp { get; }

    /// <summary>
    /// Gets the state of the installer download in the app.
    /// </summary>
    ApplicationUpdateDownloadState DownloadState { get; }

    /// <summary>
    /// Gets the version being downloaded, or ready to install.
    /// </summary>
    ApplicationVersion? DownloadVersion { get; }

    /// <summary>
    /// Gets how many bytes of the installer have been downloaded.
    /// </summary>
    long DownloadedBytes { get; }

    /// <summary>
    /// Gets the size of the installer in bytes, when known.
    /// </summary>
    long? DownloadTotalBytes { get; }

    /// <summary>
    /// Gets why the download failed; <see langword="null"/> when it did not fail.
    /// </summary>
    string? DownloadErrorMessage { get; }

    /// <summary>
    /// Gets the path of the downloaded installer once it is <see cref="ApplicationUpdateDownloadState.ReadyToInstall"/>.
    /// </summary>
    string? DownloadedInstallerPath { get; }

    /// <summary>
    /// Checks now. A check that is already running is joined instead of started again.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome of the check.</returns>
    Task<ApplicationUpdateCheckResult> CheckAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Starts the background checks: one after <see cref="AppVersionOptions.StartupDelay"/> when
    /// <see cref="AppVersionOptions.CheckOnStartup"/> is set, then one every
    /// <see cref="AppVersionOptions.CheckInterval"/> when that is set. Calling it again does nothing.
    /// </summary>
    void StartBackgroundChecks();

    /// <summary>
    /// Runs <see cref="AppVersionOptions.UpdateAction"/> for <see cref="LatestRelease"/>; does nothing without a newer release.
    /// A download in the app runs in the background (see <see cref="DownloadState"/>); calling it again while it
    /// runs, or once the installer is ready, does not download again.
    /// </summary>
    void ApplyUpdate();

    /// <summary>
    /// Cancels the installer download, or the installer that is ready to run when the application exits.
    /// </summary>
    void CancelDownload();

    /// <summary>
    /// Ends the application now, so the downloaded installer runs (<see cref="AppVersionOptions.ExitApplication"/>);
    /// does nothing unless <see cref="DownloadState"/> is <see cref="ApplicationUpdateDownloadState.ReadyToInstall"/>.
    /// </summary>
    void InstallNow();
}