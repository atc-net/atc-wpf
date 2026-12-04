namespace Atc.Wpf.AppVersion;

/// <summary>
/// Data for <see cref="IApplicationUpdateService.UpdateAvailable"/>.
/// </summary>
public sealed class ApplicationUpdateAvailableEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApplicationUpdateAvailableEventArgs"/> class.
    /// </summary>
    /// <param name="currentVersion">The installed version.</param>
    /// <param name="release">The newer release.</param>
    public ApplicationUpdateAvailableEventArgs(
        ApplicationVersion currentVersion,
        ApplicationRelease release)
    {
        ArgumentNullException.ThrowIfNull(release);

        CurrentVersion = currentVersion;
        Release = release;
    }

    /// <summary>
    /// Gets the installed version.
    /// </summary>
    public ApplicationVersion CurrentVersion { get; }

    /// <summary>
    /// Gets the newer release.
    /// </summary>
    public ApplicationRelease Release { get; }
}