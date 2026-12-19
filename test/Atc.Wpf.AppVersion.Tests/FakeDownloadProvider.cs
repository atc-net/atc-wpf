namespace Atc.Wpf.AppVersion.Tests;

/// <summary>
/// A provider whose release files are fetched through it, like blobs in a private container.
/// </summary>
internal sealed class FakeDownloadProvider : IApplicationUpdateProvider, IApplicationReleaseAssetSource
{
    private int openCount;

    public FakeDownloadProvider(
        string version,
        string assetName,
        byte[] content,
        bool publishChecksum = true,
        long? publishedSize = null)
    {
        Content = content;
        Release = new ApplicationRelease(
            ApplicationVersion.Parse(version),
            new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero),
            "## New",
            ReleasePageUrl: null,
            [
                new ApplicationReleaseAsset(assetName, DownloadUrl: null, publishedSize ?? content.Length)
                {
                    Sha256 = publishChecksum ? Convert.ToHexString(SHA256.HashData(content)) : null,
                    Location = $"product/{version}/{assetName}",
                },
            ]);
    }

    public ApplicationRelease? Release { get; set; }

    public byte[] Content { get; set; }

    /// <summary>
    /// Gets or sets an exception a check throws, as when the server can't be reached.
    /// </summary>
    public Exception? Failure { get; set; }

    /// <summary>
    /// Gets or sets how the content is opened; the default streams <see cref="Content"/>.
    /// </summary>
    public Func<ApplicationReleaseAsset, CancellationToken, Task<ApplicationReleaseAssetContent>>? Open { get; set; }

    public int OpenCount => Volatile.Read(ref openCount);

    public ApplicationReleaseAsset? LastOpened { get; private set; }

    public static byte[] CreateContent(int length)
    {
        var bytes = new byte[length];

        for (var i = 0; i < length; i++)
        {
            bytes[i] = (byte)((i * 7919) ^ (i >> 8));
        }

        return bytes;
    }

    public Task<ApplicationRelease?> GetLatestReleaseAsync(
        bool includePrereleases,
        CancellationToken cancellationToken)
        => Failure is null
            ? Task.FromResult(Release)
            : Task.FromException<ApplicationRelease?>(Failure);

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "The downloader disposes the content it opens.")]
    public Task<ApplicationReleaseAssetContent> OpenReadAsync(
        ApplicationReleaseAsset asset,
        CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref openCount);
        LastOpened = asset;

        return Open is null
            ? Task.FromResult(new ApplicationReleaseAssetContent(new MemoryStream(Content, writable: false), Content.Length))
            : Open(asset, cancellationToken);
    }
}