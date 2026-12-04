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
}