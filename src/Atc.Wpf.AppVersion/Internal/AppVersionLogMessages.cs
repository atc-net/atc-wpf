namespace Atc.Wpf.AppVersion.Internal;

/// <summary>
/// The package's log messages.
/// </summary>
internal static partial class AppVersionLogMessages
{
    [LoggerMessage(EventId = LoggingEventIdConstants.UpdateCheckStarted, Level = LogLevel.Debug, Message = "Checking for updates (installed version {CurrentVersion})")]
    public static partial void LogUpdateCheckStarted(this ILogger logger, ApplicationVersion currentVersion);

    [LoggerMessage(EventId = LoggingEventIdConstants.UpdateCheckSucceeded, Level = LogLevel.Information, Message = "Update check done: installed version {CurrentVersion}, latest version {LatestVersion}")]
    public static partial void LogUpdateCheckSucceeded(this ILogger logger, ApplicationVersion currentVersion, string latestVersion);

    [LoggerMessage(EventId = LoggingEventIdConstants.UpdateAvailable, Level = LogLevel.Information, Message = "Version {LatestVersion} is available (installed version {CurrentVersion})")]
    public static partial void LogUpdateAvailable(this ILogger logger, ApplicationVersion latestVersion, ApplicationVersion currentVersion);

    [LoggerMessage(EventId = LoggingEventIdConstants.UpdateCheckFailed, Level = LogLevel.Warning, Message = "Could not check for updates: {ErrorMessage}")]
    public static partial void LogUpdateCheckFailed(this ILogger logger, Exception exception, string errorMessage);

    [LoggerMessage(EventId = LoggingEventIdConstants.UpdateChecksDisabled, Level = LogLevel.Information, Message = "Update checks are turned off ({Reason})")]
    public static partial void LogUpdateChecksDisabled(this ILogger logger, string reason);

    [LoggerMessage(EventId = LoggingEventIdConstants.ReleaseSourceOverridden, Level = LogLevel.Information, Message = "Releases are read from {Source} (environment variable {VariableName})")]
    public static partial void LogReleaseSourceOverridden(this ILogger logger, string source, string variableName);

    [LoggerMessage(EventId = LoggingEventIdConstants.UpdateApplied, Level = LogLevel.Information, Message = "Update to version {LatestVersion}: {Action} {Url}")]
    public static partial void LogUpdateApplied(this ILogger logger, ApplicationVersion latestVersion, UpdateAction action, Uri? url);

    [LoggerMessage(EventId = LoggingEventIdConstants.UpdateLinkFailed, Level = LogLevel.Warning, Message = "Could not open {Url}")]
    public static partial void LogUpdateLinkFailed(this ILogger logger, Exception exception, Uri? url);

    [LoggerMessage(EventId = LoggingEventIdConstants.DownloadStarted, Level = LogLevel.Information, Message = "Downloading {FileName} of version {LatestVersion} to {Folder}")]
    public static partial void LogDownloadStarted(this ILogger logger, string fileName, ApplicationVersion latestVersion, string folder);

    [LoggerMessage(EventId = LoggingEventIdConstants.DownloadCompleted, Level = LogLevel.Information, Message = "Downloaded {Path} ({Size} bytes) of version {LatestVersion}; it runs when the application exits")]
    public static partial void LogDownloadCompleted(this ILogger logger, string path, long size, ApplicationVersion latestVersion);

    [LoggerMessage(EventId = LoggingEventIdConstants.DownloadFailed, Level = LogLevel.Warning, Message = "Could not download version {LatestVersion}: {ErrorMessage}")]
    public static partial void LogDownloadFailed(this ILogger logger, Exception exception, ApplicationVersion latestVersion, string errorMessage);

    [LoggerMessage(EventId = LoggingEventIdConstants.DownloadCancelled, Level = LogLevel.Information, Message = "The download of version {LatestVersion} was cancelled")]
    public static partial void LogDownloadCancelled(this ILogger logger, ApplicationVersion? latestVersion);

    [LoggerMessage(EventId = LoggingEventIdConstants.InstallerStarted, Level = LogLevel.Information, Message = "Started the installer {Path}")]
    public static partial void LogInstallerStarted(this ILogger logger, string path);

    [LoggerMessage(EventId = LoggingEventIdConstants.InstallerNotStarted, Level = LogLevel.Warning, Message = "Did not start the installer {Path}: {Reason}")]
    public static partial void LogInstallerNotStarted(this ILogger logger, Exception? exception, string path, string reason);

    [LoggerMessage(EventId = LoggingEventIdConstants.InstallerWaiterStarted, Level = LogLevel.Information, Message = "The installer {Path} starts once the application has ended (a waiter process waits up to {WaitSeconds} seconds for it)")]
    public static partial void LogInstallerWaiterStarted(this ILogger logger, string path, int waitSeconds);

    [LoggerMessage(EventId = LoggingEventIdConstants.InstallerWaiterNotStarted, Level = LogLevel.Warning, Message = "Could not start the process that waits for the application to end, so the installer {Path} starts while the application is still running: {Reason}")]
    public static partial void LogInstallerWaiterNotStarted(this ILogger logger, Exception? exception, string path, string reason);

    [LoggerMessage(EventId = LoggingEventIdConstants.NoChecksumPublished, Level = LogLevel.Information, Message = "The release publishes no checksum for {FileName}; only its size is checked")]
    public static partial void LogNoChecksumPublished(this ILogger logger, string fileName);

    [LoggerMessage(EventId = LoggingEventIdConstants.OldDownloadsNotDeleted, Level = LogLevel.Debug, Message = "Could not delete the old download folder {Folder}")]
    public static partial void LogOldDownloadNotDeleted(this ILogger logger, string folder);

    [LoggerMessage(EventId = LoggingEventIdConstants.InstallNow, Level = LogLevel.Information, Message = "Ending the application to install version {LatestVersion}")]
    public static partial void LogInstallNow(this ILogger logger, ApplicationVersion? latestVersion);

    [LoggerMessage(EventId = LoggingEventIdConstants.DownloadDropped, Level = LogLevel.Information, Message = "Dropped the download of version {DownloadVersion}: the latest release is now {LatestVersion}")]
    public static partial void LogDownloadDropped(this ILogger logger, ApplicationVersion downloadVersion, string latestVersion);

    [LoggerMessage(EventId = LoggingEventIdConstants.NoReleaseFound, Level = LogLevel.Warning, Message = "The update check found no release ({Provider}, prereleases included: {IncludePrereleases}): none is published yet, the latest is a prerelease, the repository or container name is wrong, or the token or credential has no access")]
    public static partial void LogNoReleaseFound(this ILogger logger, string provider, bool includePrereleases);

    [LoggerMessage(EventId = LoggingEventIdConstants.UpdateCheckCancelled, Level = LogLevel.Debug, Message = "The update check was cancelled: the update service was disposed")]
    public static partial void LogUpdateCheckCancelled(this ILogger logger);
}