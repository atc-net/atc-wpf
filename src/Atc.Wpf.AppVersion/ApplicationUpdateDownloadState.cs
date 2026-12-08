namespace Atc.Wpf.AppVersion;

/// <summary>
/// The state of the installer download in the app (<see cref="UpdateAction.DownloadAndInstall"/>).
/// </summary>
public enum ApplicationUpdateDownloadState
{
    /// <summary>
    /// Nothing has been downloaded.
    /// </summary>
    None,

    /// <summary>
    /// The installer is being downloaded.
    /// </summary>
    Downloading,

    /// <summary>
    /// The installer has been downloaded and checked; it runs when the application exits.
    /// </summary>
    ReadyToInstall,

    /// <summary>
    /// The download failed, or the file did not match the release's size or checksum.
    /// </summary>
    Failed,

    /// <summary>
    /// The download was cancelled.
    /// </summary>
    Cancelled,
}