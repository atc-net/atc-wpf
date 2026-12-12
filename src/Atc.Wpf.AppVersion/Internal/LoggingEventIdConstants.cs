namespace Atc.Wpf.AppVersion.Internal;

/// <summary>
/// Event ids of the package's log messages.
/// </summary>
internal static class LoggingEventIdConstants
{
    public const int UpdateCheckStarted = 1000;
    public const int UpdateCheckSucceeded = 1001;
    public const int UpdateAvailable = 1002;
    public const int UpdateCheckFailed = 1003;
    public const int UpdateChecksDisabled = 1004;
    public const int ReleaseSourceOverridden = 1005;
    public const int UpdateApplied = 1006;
    public const int UpdateLinkFailed = 1007;
    public const int DownloadStarted = 1008;
    public const int DownloadCompleted = 1009;
    public const int DownloadFailed = 1010;
    public const int DownloadCancelled = 1011;
    public const int InstallerStarted = 1012;
    public const int InstallerNotStarted = 1013;
    public const int NoChecksumPublished = 1014;
    public const int OldDownloadsNotDeleted = 1015;
    public const int InstallNow = 1016;
    public const int DownloadDropped = 1017;
    public const int NoReleaseFound = 1018;
    public const int UpdateCheckCancelled = 1019;
    public const int InstallerWaiterStarted = 1020;
    public const int InstallerWaiterNotStarted = 1021;
}