namespace Atc.Wpf.AppVersion;

/// <summary>
/// The state of an <see cref="IApplicationUpdateService"/>.
/// </summary>
public enum ApplicationUpdateState
{
    /// <summary>
    /// No check has run yet.
    /// </summary>
    Unknown,

    /// <summary>
    /// Update checks are turned off: no provider is set, or the disable environment variable is set.
    /// </summary>
    Disabled,

    /// <summary>
    /// A check is running.
    /// </summary>
    Checking,

    /// <summary>
    /// The installed version is the latest (or no release has been published).
    /// </summary>
    UpToDate,

    /// <summary>
    /// A newer version has been published.
    /// </summary>
    UpdateAvailable,

    /// <summary>
    /// The last check failed, e.g. because the computer is offline.
    /// </summary>
    Failed,
}