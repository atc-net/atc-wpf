namespace Atc.Wpf.AppVersion.Tests;

/// <summary>
/// An installer of a private GitHub repository downloaded in the app: with a token, the provider fetches the asset
/// itself through the REST API, and the token never leaves api.github.com.
/// </summary>
public sealed class GitHubAssetDownloadTests : IDisposable
{
    private const string Owner = "my-org";
    private const string Repository = "my-app";
    private const string Token = "secret-token";
    private const string AssetApiUrl = "https://api.github.com/repos/my-org/my-app/releases/assets/4242";
    private const string BrowserUrl = "https://github.com/my-org/my-app/releases/download/v2.0.0/App.Installer.msi";
    private const string SignedUrl = "https://release-assets.githubusercontent.com/github-production-release-asset/4242?sig=abc&se=2026";

    private readonly string folder = Path.Combine(Path.GetTempPath(), "Atc.Wpf.AppVersion.Tests", Guid.NewGuid().ToString("N"));
    private readonly List<string> started = [];

    public void Dispose()
    {
        try
        {
            Directory.Delete(folder, recursive: true);
        }
        catch (DirectoryNotFoundException)
        {
            // Nothing was downloaded.
        }
        catch (IOException)
        {
            // A file still closing stays in the temporary folder.
        }
    }

    [Fact]
    public async Task DownloadAndInstall_APrivateRepositoryWithAToken_DownloadsTheInstallerThroughTheApi()
    {
        // Arrange
        var content = FakeDownloadProvider.CreateContent(200_000);
        using var handler = new PrivateGitHubHandler(content);
        using var httpClient = new HttpClient(handler);
        var provider = new GitHubApplicationUpdateProvider(Owner, Repository, Token, httpClient);
        using var service = await CreateCheckedServiceAsync(provider, httpClient);

        // Act
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // Assert
        service.DownloadErrorMessage.Should().BeNull();
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.ReadyToInstall);
        (await File.ReadAllBytesAsync(service.DownloadedInstallerPath!, TestContext.Current.CancellationToken)).Should().Equal(content);
        handler.Requests.Select(r => r.Url).Should().NotContain(BrowserUrl, "the browser link of a private repository needs a signed-in browser");

        var assetRequest = handler.Requests.Should().ContainSingle(r => r.Url == AssetApiUrl).Subject;
        assetRequest.Accept.Should().Be("application/octet-stream");
        assetRequest.Authorization.Should().Be("Bearer " + Token);

        var signedRequest = handler.Requests.Should().ContainSingle(r => r.Url == SignedUrl).Subject;
        signedRequest.Authorization.Should().BeNull("the token goes on the request to api.github.com only");
    }

    [Fact]
    public async Task OpenReadAsync_WithAToken_AsksTheApiWithTheToken_AndFollowsTheRedirectWithoutIt()
    {
        // Arrange
        var content = FakeDownloadProvider.CreateContent(5000);
        using var handler = new PrivateGitHubHandler(content);
        using var httpClient = new HttpClient(handler);
        var provider = new GitHubApplicationUpdateProvider(Owner, Repository, Token, httpClient);
        var asset = CreateAsset(content, AssetApiUrl);

        // Act
        var opened = await provider.OpenReadAsync(asset, TestContext.Current.CancellationToken);
        byte[] read;

        await using (opened)
        {
            using var copy = new MemoryStream();
            await opened.Content.CopyToAsync(copy, TestContext.Current.CancellationToken);
            read = copy.ToArray();
        }

        // Assert
        read.Should().Equal(content);
        handler.Requests.Should().HaveCount(2);
        handler.Requests[0].Should().Be(new RecordedRequest(AssetApiUrl, "Bearer " + Token, "application/octet-stream", "2022-11-28"));
        handler.Requests[1].Should().Be(new RecordedRequest(SignedUrl, Authorization: null, "application/octet-stream", ApiVersion: null));
        InstallerDownloader.GetAssetSource(provider, asset).Should().BeSameAs(provider);
    }

    [Fact]
    public async Task OpenReadAsync_AnApiThatStreamsTheAssetItself_ReadsItWithoutARedirect()
    {
        // Arrange
        var content = FakeDownloadProvider.CreateContent(3000);
        using var handler = new PrivateGitHubHandler(content, redirect: false);
        using var httpClient = new HttpClient(handler);
        var provider = new GitHubApplicationUpdateProvider(Owner, Repository, Token, httpClient);

        // Act
        var opened = await provider.OpenReadAsync(CreateAsset(content, AssetApiUrl), TestContext.Current.CancellationToken);
        byte[] read;

        await using (opened)
        {
            using var copy = new MemoryStream();
            await opened.Content.CopyToAsync(copy, TestContext.Current.CancellationToken);
            read = copy.ToArray();
        }

        // Assert
        read.Should().Equal(content);
        opened.Length.Should().Be(content.Length);
        handler.Requests.Should().ContainSingle().Which.Url.Should().Be(AssetApiUrl);
    }

    [Fact]
    public async Task DownloadAndInstall_ThroughTheApi_StillChecksGitHubsDigest()
    {
        // Arrange
        var content = FakeDownloadProvider.CreateContent(4000);
        using var handler = new PrivateGitHubHandler(content, digestOf: "another file");
        using var httpClient = new HttpClient(handler);
        var provider = new GitHubApplicationUpdateProvider(Owner, Repository, Token, httpClient);
        using var service = await CreateCheckedServiceAsync(provider, httpClient);

        // Act
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // Assert
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.Failed);
        service.DownloadErrorMessage.Should().Be(Atc.Wpf.AppVersion.Resources.Miscellaneous.DownloadDoesNotMatch);
        handler.Requests.Select(r => r.Url).Should().Contain(SignedUrl, "the file was read through the API, then refused");
        Directory.GetFiles(folder, "*", SearchOption.AllDirectories).Should().BeEmpty();
    }

    [Fact]
    public async Task DownloadAndInstall_WithoutAToken_DownloadsTheBrowserLinkAsBefore()
    {
        // Arrange
        var content = FakeDownloadProvider.CreateContent(6000);
        using var handler = new PrivateGitHubHandler(content, isPublic: true);
        using var httpClient = new HttpClient(handler);
        var provider = new GitHubApplicationUpdateProvider(Owner, Repository, token: null, httpClient);
        using var service = await CreateCheckedServiceAsync(provider, httpClient);

        // Act
        var source = InstallerDownloader.GetAssetSource(provider, service.LatestInstaller!);
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // Assert
        source.Should().BeNull("without a token the downloader fetches the browser link itself, as before");
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.ReadyToInstall);
        (await File.ReadAllBytesAsync(service.DownloadedInstallerPath!, TestContext.Current.CancellationToken)).Should().Equal(content);
        handler.Requests.Should().NotContain(r => r.Url == AssetApiUrl);
        handler.Requests.Should().ContainSingle(r => r.Url == BrowserUrl).Which.Authorization.Should().BeNull();
    }

    /// <summary>
    /// The token goes to the asset's API address only when it is an asset of this repository on api.github.com.
    /// </summary>
    [Theory]
    [InlineData("https://evil.example.com/repos/my-org/my-app/releases/assets/4242")]
    [InlineData("http://api.github.com/repos/my-org/my-app/releases/assets/4242")]
    [InlineData("https://api.github.com:8443/repos/my-org/my-app/releases/assets/4242")]
    [InlineData("https://api.github.com/repos/other-org/my-app/releases/assets/4242")]
    [InlineData("https://api.github.com/repos/my-org/my-app/releases/assets/4242?redirect=https://evil.example.com")]
    [InlineData("https://api.github.com/repos/my-org/my-app/releases/assets/../../../../user")]
    [InlineData("https://user:password@api.github.com/repos/my-org/my-app/releases/assets/4242")]
    [InlineData(null)]
    public async Task OpenReadAsync_AnAssetAddressElsewhere_GetsNoToken(
        string? location)
    {
        // Arrange
        var content = FakeDownloadProvider.CreateContent(1000);
        using var handler = new PrivateGitHubHandler(content, isPublic: true);
        using var httpClient = new HttpClient(handler);
        var provider = new GitHubApplicationUpdateProvider(Owner, Repository, Token, httpClient);
        var asset = CreateAsset(content, location);

        // Act
        var opened = await provider.OpenReadAsync(asset, TestContext.Current.CancellationToken);
        await opened.DisposeAsync();

        // Assert
        InstallerDownloader.GetAssetSource(provider, asset).Should().BeNull();
        handler.Requests.Should().ContainSingle().Which.Should().Be(new RecordedRequest(BrowserUrl, Authorization: null, "application/octet-stream", ApiVersion: null));
    }

    [Theory]
    [InlineData("http://release-assets.example.com/App.msi")]
    [InlineData("ftp://release-assets.example.com/App.msi")]
    public async Task OpenReadAsync_ARedirectToAnAddressThatIsNotHttps_IsRefused(
        string location)
    {
        // Arrange
        var content = FakeDownloadProvider.CreateContent(1000);
        using var handler = new PrivateGitHubHandler(content, redirectLocation: location);
        using var httpClient = new HttpClient(handler);
        var provider = new GitHubApplicationUpdateProvider(Owner, Repository, Token, httpClient);

        // Act
        var act = () => provider.OpenReadAsync(CreateAsset(content, AssetApiUrl), TestContext.Current.CancellationToken);

        // Assert
        await act.Should().ThrowAsync<HttpRequestException>();
        handler.Requests.Should().ContainSingle().Which.Url.Should().Be(AssetApiUrl);
    }

    [Fact]
    public async Task OpenReadAsync_RedirectsWithoutEnd_AreRefused()
    {
        // Arrange
        var content = FakeDownloadProvider.CreateContent(1000);
        using var handler = new PrivateGitHubHandler(content, redirectLocation: AssetApiUrl);
        using var httpClient = new HttpClient(handler);
        var provider = new GitHubApplicationUpdateProvider(Owner, Repository, Token, httpClient);

        // Act
        var act = () => provider.OpenReadAsync(CreateAsset(content, AssetApiUrl), TestContext.Current.CancellationToken);

        // Assert: the token went on the first request only, so the API refuses the second one.
        await act.Should().ThrowAsync<HttpRequestException>();
        handler.Requests.Should().HaveCount(2);
        handler.Requests[1].Authorization.Should().BeNull();
    }

    [Fact]
    public void TheAssetDownloadHandler_FollowsNoRedirect_AndRefreshesItsConnections()
    {
        AppVersionHttp.NoRedirectHandler.AllowAutoRedirect.Should().BeFalse();
        AppVersionHttp.NoRedirectHandler.PooledConnectionLifetime.Should().BeLessThan(TimeSpan.FromHours(1));
        AppVersionHttp.Handler.AllowAutoRedirect.Should().BeTrue("release checks and browser links follow redirects as before");
    }

    [Fact]
    public void ParseLatest_ReadsTheAssetsApiAddress()
    {
        // Act
        var release = GitHubReleaseJson.ParseLatest(TestDataFiles.Read("log-viewer-latest.json"), includePrereleases: false);

        // Assert
        var installer = release!.Assets.Should().ContainSingle(a => a.Name == "AtcSoft.Log.Viewer.Installer.msi").Subject;
        installer.Location.Should().Be("https://api.github.com/repos/atc-net-apps/atc-soft-log-viewer/releases/assets/699686265");
        installer.DownloadUrl!.AbsoluteUri.Should().Be("https://github.com/atc-net-apps/atc-soft-log-viewer/releases/download/v1.1.0/AtcSoft.Log.Viewer.Installer.msi");
    }

    private static ApplicationReleaseAsset CreateAsset(
        byte[] content,
        string? location)
        => new("App.Installer.msi", new Uri(BrowserUrl), content.Length)
        {
            Sha256 = Convert.ToHexString(SHA256.HashData(content)),
            Location = location,
        };

    private static Task WaitForDownloadAsync(ApplicationUpdateService service)
        => WaitUntilAsync(() => service.DownloadState != ApplicationUpdateDownloadState.Downloading);

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow.AddSeconds(15);

        while (!condition())
        {
            if (DateTime.UtcNow > deadline)
            {
                throw new TimeoutException("The condition was not met in time.");
            }

            await Task.Delay(10, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }
    }

    private async Task<ApplicationUpdateService> CreateCheckedServiceAsync(
        IApplicationUpdateProvider provider,
        HttpClient downloadHttpClient)
    {
        var options = new AppVersionOptions
        {
            Provider = provider,
            CurrentVersion = ApplicationVersion.Parse("1.0.0"),
            UpdateAction = UpdateAction.DownloadAndInstall,
            DownloadFolder = folder,
            StartInstaller = started.Add,
        };

        var service = new ApplicationUpdateService(options, logger: null, _ => null, entryAssembly: null, downloadHttpClient);
        await service.CheckAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
        service.LastErrorMessage.Should().BeNull();
        service.IsUpdateAvailable.Should().BeTrue();
        return service;
    }

    /// <summary>
    /// A request as it was sent: the message itself is disposed once it has been answered.
    /// </summary>
    internal sealed record RecordedRequest(
        string Url,
        string? Authorization,
        string Accept,
        string? ApiVersion);

    /// <summary>
    /// Answers like GitHub for a private repository: the API with the token, the browser link not at all, and the
    /// signed link the API redirects to refuses a request that also carries an Authorization header.
    /// </summary>
    /// <param name="content">The installer's content.</param>
    /// <param name="redirect">Whether the API redirects to a signed link, or streams the asset itself.</param>
    /// <param name="digestOf">Other content the release's digest is computed from; <see langword="null"/> for the installer's.</param>
    /// <param name="isPublic">Whether the repository is public: the API and the browser link answer without a token.</param>
    /// <param name="redirectLocation">Where the API redirects the asset's request to.</param>
    internal sealed class PrivateGitHubHandler(
        byte[] content,
        bool redirect = true,
        string? digestOf = null,
        bool isPublic = false,
        string redirectLocation = SignedUrl) : HttpMessageHandler
    {
        private readonly Lock syncLock = new();
        private readonly List<RecordedRequest> requests = [];

        public IReadOnlyList<RecordedRequest> Requests
        {
            get
            {
                lock (syncLock)
                {
                    return [.. requests];
                }
            }
        }

        public static string CreateReleaseJson(
            byte[] content,
            byte[]? digestOf = null,
            string assetApiUrl = AssetApiUrl)
            => $$"""
                {
                  "tag_name": "v2.0.0",
                  "draft": false,
                  "prerelease": false,
                  "published_at": "2026-12-01T10:00:00Z",
                  "html_url": "https://github.com/my-org/my-app/releases/tag/v2.0.0",
                  "body": "## New",
                  "assets": [
                    {
                      "url": "{{assetApiUrl}}",
                      "name": "App.Installer.msi",
                      "size": {{content.Length}},
                      "digest": "sha256:{{Convert.ToHexString(SHA256.HashData(digestOf ?? content)).ToLowerInvariant()}}",
                      "browser_download_url": "{{BrowserUrl}}"
                    }
                  ]
                }
                """;

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var url = request.RequestUri!.AbsoluteUri;
            var authorization = request.Headers.Authorization?.ToString();

            lock (syncLock)
            {
                requests.Add(new RecordedRequest(
                    url,
                    authorization,
                    request.Headers.Accept.ToString(),
                    request.Headers.TryGetValues("X-GitHub-Api-Version", out var versions) ? string.Join(",", versions) : null));
            }

            var hasToken = isPublic || string.Equals(authorization, "Bearer " + Token, StringComparison.Ordinal);

            return Task.FromResult(url switch
            {
                "https://api.github.com/repos/my-org/my-app/releases/latest" when hasToken
                    => Json(CreateReleaseJson(content, digestOf is null ? null : Encoding.UTF8.GetBytes(digestOf))),
                AssetApiUrl when hasToken && request.Headers.Accept.ToString() == "application/octet-stream"
                    => redirect ? Redirect(redirectLocation) : Content(content),
                BrowserUrl when isPublic && authorization is null
                    => Content(content),
                SignedUrl when authorization is null
                    => Content(content),
                SignedUrl
                    => new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = new StringContent("Only one auth mechanism allowed") },
                _ => new HttpResponseMessage(HttpStatusCode.NotFound) { Content = new StringContent("""{"message":"Not Found"}""") },
            });
        }

        private static HttpResponseMessage Json(string json)
            => new(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

        private static HttpResponseMessage Content(byte[] bytes)
            => new(HttpStatusCode.OK) { Content = new ByteArrayContent(bytes) };

        private static HttpResponseMessage Redirect(string location)
        {
            var response = new HttpResponseMessage(HttpStatusCode.Found);
            response.Headers.Location = new Uri(location);
            return response;
        }
    }
}