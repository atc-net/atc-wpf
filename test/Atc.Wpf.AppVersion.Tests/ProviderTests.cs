namespace Atc.Wpf.AppVersion.Tests;

public sealed class ProviderTests
{
    [Fact]
    public async Task GitHub_RequestsTheLatestReleaseWithTheGitHubHeaders()
    {
        // Arrange
        using var handler = new RecordingHandler(HttpStatusCode.OK, TestDataFiles.Read("log-viewer-latest.json"));
        using var httpClient = new HttpClient(handler);
        var provider = new GitHubApplicationUpdateProvider("atc-net-apps", "atc-soft-log-viewer", token: "secret", httpClient);

        // Act
        var release = await provider.GetLatestReleaseAsync(includePrereleases: false, TestContext.Current.CancellationToken);

        // Assert
        release!.Version.Should().Be(ApplicationVersion.Parse("1.1.0"));
        var request = handler.Requests.Should().ContainSingle().Subject;
        request.RequestUri!.AbsoluteUri.Should().Be("https://api.github.com/repos/atc-net-apps/atc-soft-log-viewer/releases/latest");
        request.Headers.UserAgent.Should().NotBeEmpty();
        request.Headers.Accept.ToString().Should().Contain("application/vnd.github+json");
        request.Headers.Authorization!.ToString().Should().Be("Bearer secret");
    }

    [Fact]
    public async Task GitHub_WithPrereleases_ReadsTheReleaseList()
    {
        // Arrange
        using var handler = new RecordingHandler(HttpStatusCode.OK, TestDataFiles.Read("video-surveillance-releases.json"));
        using var httpClient = new HttpClient(handler);
        var provider = new GitHubApplicationUpdateProvider("atc-net-apps", "atc-soft-video-surveillance", httpClient: httpClient);

        // Act
        var release = await provider.GetLatestReleaseAsync(includePrereleases: true, TestContext.Current.CancellationToken);

        // Assert
        release!.Version.Should().Be(ApplicationVersion.Parse("1.7.0"));
        handler.Requests.Single().RequestUri!.AbsoluteUri.Should().EndWith("/releases?per_page=10");
        handler.Requests.Single().Headers.Authorization.Should().BeNull();
    }

    [Fact]
    public async Task GitHub_NotFound_MeansNoRelease()
    {
        // Arrange
        using var handler = new RecordingHandler(HttpStatusCode.NotFound, """{"message":"Not Found"}""");
        using var httpClient = new HttpClient(handler);
        var provider = new GitHubApplicationUpdateProvider("atc-net-apps", "atc-soft-storage-organizer", httpClient: httpClient);

        // Act
        var release = await provider.GetLatestReleaseAsync(includePrereleases: false, TestContext.Current.CancellationToken);

        // Assert
        release.Should().BeNull();
    }

    [Fact]
    public async Task GitHub_RateLimited_Throws()
    {
        // Arrange
        using var handler = new RecordingHandler(HttpStatusCode.Forbidden, """{"message":"API rate limit exceeded"}""");
        using var httpClient = new HttpClient(handler);
        var provider = new GitHubApplicationUpdateProvider("owner", "repo", httpClient: httpClient);

        // Act
        var act = () => provider.GetLatestReleaseAsync(includePrereleases: false, TestContext.Current.CancellationToken);

        // Assert
        await act.Should().ThrowAsync<HttpRequestException>();
    }

    [Fact]
    public async Task ReleaseSource_ReadsALocalFile()
    {
        // Arrange
        var provider = new ReleaseSourceApplicationUpdateProvider(TestDataFiles.GetPath("deployment-manager-latest.json"));

        // Act
        var release = await provider.GetLatestReleaseAsync(includePrereleases: false, TestContext.Current.CancellationToken);

        // Assert
        release!.Version.Should().Be(ApplicationVersion.Parse("2.0.0"));
    }

    [Fact]
    public async Task ReleaseSource_ReadsAFileUri()
    {
        // Arrange
        var path = new Uri(TestDataFiles.GetPath("log-viewer-latest.json")).AbsoluteUri;
        var provider = new ReleaseSourceApplicationUpdateProvider(path);

        // Act
        var release = await provider.GetLatestReleaseAsync(includePrereleases: false, TestContext.Current.CancellationToken);

        // Assert
        release!.Version.Should().Be(ApplicationVersion.Parse("1.1.0"));
    }

    [Fact]
    public async Task ReleaseSource_ReadsAUrl()
    {
        // Arrange
        using var handler = new RecordingHandler(HttpStatusCode.OK, TestDataFiles.Read("log-viewer-latest.json"));
        using var httpClient = new HttpClient(handler);
        var provider = new ReleaseSourceApplicationUpdateProvider("http://localhost:5000/release.json", httpClient);

        // Act
        var release = await provider.GetLatestReleaseAsync(includePrereleases: false, TestContext.Current.CancellationToken);

        // Assert
        release!.Version.Should().Be(ApplicationVersion.Parse("1.1.0"));
    }

    [Theory]
    [InlineData("http://example.com/release.json")]
    [InlineData("http://192.168.1.10/release.json")]
    public async Task ReleaseSource_AUrlOverPlainHttpToAnotherComputer_IsRefused(
        string address)
    {
        // Arrange
        using var handler = new RecordingHandler(HttpStatusCode.OK, TestDataFiles.Read("log-viewer-latest.json"));
        using var httpClient = new HttpClient(handler);
        var provider = new ReleaseSourceApplicationUpdateProvider(address, httpClient);

        // Act
        var act = () => provider.GetLatestReleaseAsync(includePrereleases: false, TestContext.Current.CancellationToken);

        // Assert
        await act.Should().ThrowAsync<InvalidDataException>();
        handler.Requests.Should().BeEmpty();
    }

    [Fact]
    public void UseGitHub_SetsTheProviderAndTheRepositoryLink()
    {
        // Arrange
        var options = new AppVersionOptions();

        // Act
        options.UseGitHub("atc-net-apps", "atc-soft-video-surveillance");

        // Assert
        options.Provider.Should().BeOfType<GitHubApplicationUpdateProvider>()
            .Which.ReleasesPageUrl.AbsoluteUri.Should().Be("https://github.com/atc-net-apps/atc-soft-video-surveillance/releases");
        options.About.RepositoryUrl!.AbsoluteUri.Should().Be("https://github.com/atc-net-apps/atc-soft-video-surveillance");
    }

    private sealed class RecordingHandler(
        HttpStatusCode statusCode,
        string content) : HttpMessageHandler
    {
        public List<HttpRequestMessage> Requests { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Requests.Add(request);
            return Task.FromResult(new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(content),
            });
        }
    }
}