namespace Atc.Wpf.AppVersion.Providers;

/// <summary>
/// Reads releases from a GitHub release JSON (one release or an array of releases) at a URL or in a local file.
/// Used when <see cref="AppVersionOptions.ReleaseSourceEnvironmentVariable"/> is set, e.g. by UI tests, and for
/// release feeds that use the GitHub format.
/// </summary>
public sealed class ReleaseSourceApplicationUpdateProvider : IApplicationUpdateProvider
{
    private static readonly Lazy<HttpClient> SharedHttpClient = new(() => AppVersionHttp.CreateClient(TimeSpan.FromSeconds(100)));

    private readonly HttpClient httpClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReleaseSourceApplicationUpdateProvider"/> class.
    /// </summary>
    /// <param name="source">
    /// An <c>https</c> URL, a local file path, or an <c>http</c> URL on this computer (<c>localhost</c>); plain
    /// <c>http</c> to another computer is refused when releases are read.
    /// </param>
    /// <param name="httpClient">The HTTP client to use for a URL; <see langword="null"/> uses a shared one.</param>
    public ReleaseSourceApplicationUpdateProvider(
        string source,
        HttpClient? httpClient = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(source);

        Source = source.Trim();
        this.httpClient = httpClient ?? SharedHttpClient.Value;
    }

    /// <summary>
    /// Gets the URL or file path the releases are read from.
    /// </summary>
    public string Source { get; }

    /// <inheritdoc />
    public async Task<ApplicationRelease?> GetLatestReleaseAsync(
        bool includePrereleases,
        CancellationToken cancellationToken)
    {
        string json;

        if (Uri.TryCreate(Source, UriKind.Absolute, out var uri) &&
            AppVersionHttp.IsWebLink(uri))
        {
            if (!AppVersionHttp.IsTrustedSource(uri))
            {
                throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, Translations.UntrustedReleaseSource1, Source));
            }

            using var response = await httpClient
                .GetAsync(uri, cancellationToken)
                .ConfigureAwait(false);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();
            json = await response.Content
                .ReadAsStringAsync(cancellationToken)
                .ConfigureAwait(false);
        }
        else
        {
            var path = uri is not null && uri.IsFile
                ? uri.LocalPath
                : Source;

            json = await File
                .ReadAllTextAsync(path, cancellationToken)
                .ConfigureAwait(false);
        }

        return string.IsNullOrWhiteSpace(json)
            ? null
            : GitHubReleaseJson.ParseLatest(json, includePrereleases);
    }
}