namespace Atc.Wpf.AppVersion;

/// <summary>
/// Finds the latest published release of the application, e.g. from GitHub releases.
/// </summary>
public interface IApplicationUpdateProvider
{
    /// <summary>
    /// Gets the latest published release.
    /// </summary>
    /// <param name="includePrereleases">Whether prereleases count as the latest release.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The latest release, or <see langword="null"/> when nothing has been published yet.</returns>
    Task<ApplicationRelease?> GetLatestReleaseAsync(
        bool includePrereleases,
        CancellationToken cancellationToken);
}