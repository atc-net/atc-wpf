namespace Atc.Wpf.AppVersion.Providers;

/// <summary>
/// Finds the latest release in a repository's GitHub releases, through the GitHub REST API.
/// </summary>
/// <remarks>
/// Without prereleases it reads <c>/repos/{owner}/{repo}/releases/latest</c>; with prereleases the newest of
/// <c>/repos/{owner}/{repo}/releases?per_page=10</c> (drafts skipped). A repository without releases (HTTP 404)
/// has no latest release. Unauthenticated requests are limited to 60 an hour per IP address; pass a token for
/// private repositories or a higher limit. With a token, an installer downloaded in the app is fetched through the
/// REST API as well (<see cref="OpenReadAsync"/>): the browser link of a private repository's asset only works in a
/// browser that is signed in to GitHub.
/// </remarks>
public sealed class GitHubApplicationUpdateProvider : IApplicationUpdateProvider, IApplicationReleaseAssetSource, ISelectiveReleaseAssetSource
{
    private const string ApiVersion = "2022-11-28";
    private const int MaxRedirects = 5;
    private static readonly Lazy<HttpClient> SharedHttpClient = new(() => AppVersionHttp.CreateClient(TimeSpan.FromSeconds(100)));

    /// <summary>
    /// Follows no redirect by itself, so the token goes on the request to api.github.com only; the downloader's own
    /// limits (an answer in RequestTimeout, data every DownloadIdleTimeout) time the download.
    /// </summary>
    private static readonly Lazy<HttpClient> SharedAssetHttpClient = new(() => AppVersionHttp.CreateClient(Timeout.InfiniteTimeSpan, followRedirects: false));

    private readonly HttpClient httpClient;
    private readonly HttpClient assetHttpClient;
    private readonly string? token;

    /// <summary>
    /// Initializes a new instance of the <see cref="GitHubApplicationUpdateProvider"/> class.
    /// </summary>
    /// <param name="owner">The repository owner (user or organization).</param>
    /// <param name="repository">The repository name.</param>
    /// <param name="token">An optional token, for private repositories or a higher rate limit.</param>
    /// <param name="httpClient">
    /// The HTTP client to use, also for the files of a release; <see langword="null"/> uses shared ones. A client that
    /// follows redirects itself clears the Authorization header on a redirect, as .NET's handlers do.
    /// </param>
    public GitHubApplicationUpdateProvider(
        string owner,
        string repository,
        string? token = null,
        HttpClient? httpClient = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(owner);
        ArgumentException.ThrowIfNullOrWhiteSpace(repository);

        Owner = owner.Trim();
        Repository = repository.Trim();
        this.token = string.IsNullOrWhiteSpace(token) ? null : token.Trim();
        this.httpClient = httpClient ?? SharedHttpClient.Value;
        assetHttpClient = httpClient ?? SharedAssetHttpClient.Value;
    }

    /// <summary>
    /// Gets the repository owner.
    /// </summary>
    public string Owner { get; }

    /// <summary>
    /// Gets the repository name.
    /// </summary>
    public string Repository { get; }

    /// <summary>
    /// Gets the repository's releases page, e.g. <c>https://github.com/atc-net/atc-wpf/releases</c>.
    /// </summary>
    public Uri ReleasesPageUrl
        => new($"https://github.com/{Owner}/{Repository}/releases");

    /// <inheritdoc />
    public async Task<ApplicationRelease?> GetLatestReleaseAsync(
        bool includePrereleases,
        CancellationToken cancellationToken)
    {
        var requestUri = includePrereleases
            ? new Uri($"https://api.github.com/repos/{Owner}/{Repository}/releases?per_page=10")
            : new Uri($"https://api.github.com/repos/{Owner}/{Repository}/releases/latest");

        using var request = new HttpRequestMessage(HttpMethod.Get, requestUri);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        request.Headers.Add("X-GitHub-Api-Version", ApiVersion);
        request.Headers.UserAgent.Add(new ProductInfoHeaderValue(EntryAssemblyInfo.GetUserAgentProduct(), productVersion: null));

        if (token is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        using var response = await httpClient
            .SendAsync(request, cancellationToken)
            .ConfigureAwait(false);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        var json = await response.Content
            .ReadAsStringAsync(cancellationToken)
            .ConfigureAwait(false);

        return GitHubReleaseJson.ParseLatest(json, includePrereleases);
    }

    /// <summary>
    /// Opens a file of a release for reading. With a token, through the REST API ("Get a release asset": the asset's
    /// <c>url</c>, <c>https://api.github.com/repos/{owner}/{repo}/releases/assets/{id}</c>, with
    /// <c>Accept: application/octet-stream</c>), which a private repository needs; else through its browser link.
    /// </summary>
    /// <remarks>
    /// The token goes on the request to <c>api.github.com</c> only, and only when the asset's <c>url</c> is an asset of
    /// this repository there. The API answers with the file, or redirects to a signed link on another host; a redirect
    /// is followed without the token (the signed link refuses a second authorization, and the token must not reach
    /// another host), and only to an <c>https</c> address.
    /// </remarks>
    /// <param name="asset">The file, as this provider returned it in an <see cref="ApplicationRelease"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The content of the file, with its length when known.</returns>
    /// <exception cref="InvalidDataException">The file has no address this provider may read from.</exception>
    /// <exception cref="HttpRequestException">The server refused the request, or redirected too often or elsewhere.</exception>
    public Task<ApplicationReleaseAssetContent> OpenReadAsync(
        ApplicationReleaseAsset asset,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(asset);

        if (token is not null &&
            GetApiAssetUrl(asset) is { } apiUrl)
        {
            return OpenUrlAsync(apiUrl, token, cancellationToken);
        }

        if (!AppVersionHttp.IsTrustedSource(asset.DownloadUrl))
        {
            throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, Translations.InvalidInstallerName1, asset.Name));
        }

        return OpenUrlAsync(asset.DownloadUrl, bearerToken: null, cancellationToken);
    }

    /// <inheritdoc />
    bool ISelectiveReleaseAssetSource.FetchesItself(
        ApplicationReleaseAsset asset)
        => token is not null &&
           GetApiAssetUrl(asset) is not null;

    /// <summary>
    /// Gets the asset's address in the REST API (its <c>url</c>), when it is an asset of this repository on
    /// <c>https://api.github.com</c>: the only address the token is sent to.
    /// </summary>
    /// <param name="asset">The file.</param>
    /// <returns>The address; <see langword="null"/> when the asset has none, or one elsewhere.</returns>
    private Uri? GetApiAssetUrl(ApplicationReleaseAsset asset)
    {
        if (!Uri.TryCreate(asset.Location, UriKind.Absolute, out var url) ||
            url.Scheme != Uri.UriSchemeHttps ||
            !url.IsDefaultPort ||
            !string.Equals(url.Host, "api.github.com", StringComparison.OrdinalIgnoreCase) ||
            url.Query.Length > 0 ||
            url.Fragment.Length > 0 ||
            url.UserInfo.Length > 0)
        {
            return null;
        }

        var prefix = $"/repos/{Owner}/{Repository}/releases/assets/";
        var path = url.AbsolutePath;
        var isAssetOfThisRepository = path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) &&
                                      path.Length > prefix.Length &&
                                      path[prefix.Length..].All(char.IsAsciiDigit);

        return isAssetOfThisRepository
            ? url
            : null;
    }

    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "The last response is handed to the content, which disposes it; a redirect is disposed before it is followed.")]
    private async Task<ApplicationReleaseAssetContent> OpenUrlAsync(
        Uri url,
        string? bearerToken,
        CancellationToken cancellationToken)
    {
        var requestUrl = url;
        var redirects = 0;

        while (true)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/octet-stream"));
            request.Headers.UserAgent.Add(new ProductInfoHeaderValue(EntryAssemblyInfo.GetUserAgentProduct(), productVersion: null));

            // The first request only: a redirect leads to a signed link on another host.
            if (redirects == 0 &&
                bearerToken is not null)
            {
                request.Headers.Add("X-GitHub-Api-Version", ApiVersion);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
            }

            var response = await assetHttpClient
                .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                .ConfigureAwait(false);

            try
            {
                if (AppVersionHttp.IsRedirect(response))
                {
                    var next = new Uri(requestUrl, response.Headers.Location!);

                    if (redirects >= MaxRedirects ||
                        !AppVersionHttp.IsTrustedSource(next))
                    {
                        throw new HttpRequestException(
                            string.Format(CultureInfo.InvariantCulture, "The download of {0} was redirected too often, or to an address that is not https.", url),
                            inner: null,
                            response.StatusCode);
                    }

                    response.Dispose();
                    requestUrl = next;
                    redirects++;
                    continue;
                }

                response.EnsureSuccessStatusCode();

                var stream = await response.Content
                    .ReadAsStreamAsync(cancellationToken)
                    .ConfigureAwait(false);

                return new ApplicationReleaseAssetContent(stream, response.Content.Headers.ContentLength, response);
            }
            catch
            {
                response.Dispose();
                throw;
            }
        }
    }
}