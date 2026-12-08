namespace Atc.Wpf.AppVersion;

/// <summary>
/// The content of a release file an <see cref="IApplicationReleaseAssetSource"/> opened.
/// </summary>
public sealed class ApplicationReleaseAssetContent : IDisposable, IAsyncDisposable
{
    private readonly IDisposable? owner;

    /// <summary>
    /// Initializes a new instance of the <see cref="ApplicationReleaseAssetContent"/> class.
    /// </summary>
    /// <param name="content">The content; it is disposed with this instance.</param>
    /// <param name="length">The length in bytes, if known; it shows the download's progress.</param>
    public ApplicationReleaseAssetContent(
        Stream content,
        long? length)
    {
        ArgumentNullException.ThrowIfNull(content);

        Content = content;
        Length = length;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ApplicationReleaseAssetContent"/> class whose content belongs to
    /// another object, e.g. an HTTP response, that is disposed with it.
    /// </summary>
    /// <param name="content">The content.</param>
    /// <param name="length">The length in bytes, if known.</param>
    /// <param name="owner">The object the content belongs to.</param>
    internal ApplicationReleaseAssetContent(
        Stream content,
        long? length,
        IDisposable? owner)
        : this(content, length)
    {
        this.owner = owner;
    }

    /// <summary>
    /// Gets the content.
    /// </summary>
    public Stream Content { get; }

    /// <summary>
    /// Gets the length in bytes, if known.
    /// </summary>
    public long? Length { get; }

    /// <inheritdoc />
    public void Dispose()
    {
        Content.Dispose();
        owner?.Dispose();
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        await Content.DisposeAsync().ConfigureAwait(false);
        owner?.Dispose();
    }
}