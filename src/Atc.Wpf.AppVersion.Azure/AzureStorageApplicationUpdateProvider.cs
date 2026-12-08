namespace Atc.Wpf.AppVersion.Azure;

/// <summary>
/// Finds the latest release of an application in an Azure Storage blob container: a <c>latest.json</c> in the
/// product's folder names the version, the release notes and the installer blobs. The installer is downloaded
/// through this provider (<see cref="IApplicationReleaseAssetSource"/>), so the container can stay private.
/// </summary>
/// <remarks>
/// <para>
/// A <c>latest.json</c> as a release pipeline writes it, e.g. <c>my-app/latest.json</c> in the container
/// <c>app-releases</c>:
/// </para>
/// <code>
/// {
///   "version": "1.4.0",
///   "publishedAt": "2026-12-01T10:00:00Z",
///   "releaseNotes": "## New\n* Something",
///   "msiFileName": "my-app/1.4.0-abcd1234/my-app.msi",
///   "msiSha256": "4f6c...e1",
///   "msiSize": 41234567
/// }
/// </code>
/// <para>
/// <c>version</c> is required; everything else is optional. <c>msiFileName</c>, <c>exeFileName</c> and
/// <c>zipFileName</c> name the release's files, each with an optional <c>...Sha256</c> and <c>...Size</c>; an
/// <c>assets</c> array (<c>name</c>, <c>path</c>, <c>size</c>, <c>sha256</c>) adds more. A file name with a folder
/// is the blob's path in the container; a file name without one is the blob next to <c>latest.json</c>.
/// <c>releasePageUrl</c> gives the release a web page. A missing <c>latest.json</c> means no release has been
/// published yet.
/// </para>
/// </remarks>
public sealed class AzureStorageApplicationUpdateProvider : IApplicationUpdateProvider, IApplicationReleaseAssetSource
{
    /// <summary>
    /// The default name of the blob that describes the latest release.
    /// </summary>
    public const string DefaultLatestBlobName = "latest.json";

    /// <summary>
    /// Initializes a new instance of the <see cref="AzureStorageApplicationUpdateProvider"/> class.
    /// </summary>
    /// <param name="container">The container with the releases, with the credentials to read it.</param>
    /// <param name="productFolder">
    /// The application's folder in the container, e.g. <c>my-app</c>; <see langword="null"/> or empty for the root.
    /// </param>
    /// <param name="latestBlobName">The name of the blob in that folder that describes the latest release.</param>
    public AzureStorageApplicationUpdateProvider(
        BlobContainerClient container,
        string? productFolder = null,
        string latestBlobName = DefaultLatestBlobName)
    {
        ArgumentNullException.ThrowIfNull(container);
        ArgumentException.ThrowIfNullOrWhiteSpace(latestBlobName);

        Container = container;
        ProductFolder = (productFolder ?? string.Empty).Trim().Replace('\\', '/').Trim('/');
        LatestBlobPath = LatestReleaseJson.ToBlobPath(latestBlobName.Trim().Trim('/'), ProductFolder);
    }

    /// <summary>
    /// Gets the container with the releases.
    /// </summary>
    public BlobContainerClient Container { get; }

    /// <summary>
    /// Gets the application's folder in the container; empty for the root.
    /// </summary>
    public string ProductFolder { get; }

    /// <summary>
    /// Gets the path of the blob that describes the latest release, e.g. <c>my-app/latest.json</c>.
    /// </summary>
    public string LatestBlobPath { get; }

    /// <inheritdoc />
    public async Task<ApplicationRelease?> GetLatestReleaseAsync(
        bool includePrereleases,
        CancellationToken cancellationToken)
    {
        var blob = Container.GetBlobClient(LatestBlobPath);
        BinaryData content;

        try
        {
            var response = await blob
                .DownloadContentAsync(cancellationToken)
                .ConfigureAwait(false);

            content = response.Value.Content;
        }
        catch (RequestFailedException ex) when (IsBlobNotFound(ex))
        {
            return null;
        }

        var folder = LatestBlobPath.Contains('/', StringComparison.Ordinal)
            ? LatestBlobPath[..LatestBlobPath.LastIndexOf('/')]
            : string.Empty;

        return LatestReleaseJson.Parse(content.ToString(), folder, includePrereleases);
    }

    /// <inheritdoc />
    public async Task<ApplicationReleaseAssetContent> OpenReadAsync(
        ApplicationReleaseAsset asset,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(asset);

        if (string.IsNullOrWhiteSpace(asset.Location))
        {
            throw new ArgumentException($"The file {asset.Name} has no blob path in Location.", nameof(asset));
        }

        var blob = Container.GetBlobClient(asset.Location);
        var response = await blob
            .DownloadStreamingAsync(cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        var result = response.Value;
        return new ApplicationReleaseAssetContent(result.Content, result.Details.ContentLength);
    }

    private static bool IsBlobNotFound(RequestFailedException exception)
        => exception.Status == 404 &&
           !string.Equals(exception.ErrorCode, BlobErrorCode.ContainerNotFound.ToString(), StringComparison.Ordinal);
}