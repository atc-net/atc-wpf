namespace Atc.Wpf.AppVersion;

/// <summary>
/// The outcome of an update check.
/// </summary>
/// <param name="State">
/// The state after the check: <see cref="ApplicationUpdateState.UpToDate"/>,
/// <see cref="ApplicationUpdateState.UpdateAvailable"/>, <see cref="ApplicationUpdateState.Failed"/> or
/// <see cref="ApplicationUpdateState.Disabled"/>.
/// </param>
/// <param name="CurrentVersion">The installed version.</param>
/// <param name="LatestRelease">The latest published release; <see langword="null"/> when none was found.</param>
/// <param name="ErrorMessage">Why the check failed; <see langword="null"/> when it did not fail.</param>
public sealed record ApplicationUpdateCheckResult(
    ApplicationUpdateState State,
    ApplicationVersion CurrentVersion,
    ApplicationRelease? LatestRelease,
    string? ErrorMessage)
{
    /// <summary>
    /// Gets a value indicating whether a newer version has been published.
    /// </summary>
    public bool IsUpdateAvailable
        => State == ApplicationUpdateState.UpdateAvailable;
}