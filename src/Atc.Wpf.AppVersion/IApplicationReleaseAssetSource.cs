namespace Atc.Wpf.AppVersion;

/// <summary>
/// A provider that fetches the files of its releases itself, e.g. blobs in a private Azure Storage container that
/// have no public link. The update service downloads an installer through it when the provider implements it;
/// otherwise through the asset's <see cref="ApplicationReleaseAsset.DownloadUrl"/>.
/// </summary>
public interface IApplicationReleaseAssetSource
{
    /// <summary>
    /// Opens a file of a release for reading.
    /// </summary>
    /// <param name="asset">The file, as the provider returned it in an <see cref="ApplicationRelease"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content of the file, with its length when known.</returns>
    Task<ApplicationReleaseAssetContent> OpenReadAsync(
        ApplicationReleaseAsset asset,
        CancellationToken cancellationToken);
}