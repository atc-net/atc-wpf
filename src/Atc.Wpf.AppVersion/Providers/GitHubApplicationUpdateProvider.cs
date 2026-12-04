namespace Atc.Wpf.AppVersion.Providers;

/// <summary>
/// Finds the latest release in a repository's GitHub releases, through the GitHub REST API.
/// </summary>
/// <remarks>
/// Without prereleases it reads <c>/repos/{owner}/{repo}/releases/latest</c>; with prereleases the newest of
/// <c>/repos/{owner}/{repo}/releases?per_page=10</c> (drafts skipped). A repository without releases (HTTP 404)
/// has no latest release. Unauthenticated requests are limited to 60 an hour per IP address; pass a token for
/// private repositories or a higher limit.
/// </remarks>
public sealed class GitHubApplicationUpdateProvider : IApplicationUpdateProvider
{
    private static readonly Lazy<HttpClient> SharedHttpClient = new(() => new HttpClient());

    private readonly HttpClient httpClient;
    private readonly string? token;

    /// <summary>
    /// Initializes a new instance of the <see cref="GitHubApplicationUpdateProvider"/> class.
    /// </summary>
    /// <param name="owner">The repository owner (user or organization).</param>
    /// <param name="repository">The repository name.</param>
    /// <param name="token">An optional token, for private repositories or a higher rate limit.</param>
    /// <param name="httpClient">The HTTP client to use; <see langword="null"/> uses a shared one.</param>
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
        request.Headers.Add("X-GitHub-Api-Version", "2022-11-28");
        request.Headers.UserAgent.Add(new ProductInfoHeaderValue(CreateUserAgentProduct(), productVersion: null));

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

    private static string CreateUserAgentProduct()
    {
        var name = EntryAssemblyInfo.EntryAssembly?.GetName().Name ?? "Atc.Wpf.AppVersion";
        var product = new string(name.Where(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '-' or '_').ToArray());

        return product.Length == 0
            ? "Atc.Wpf.AppVersion"
            : product;
    }
}