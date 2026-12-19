namespace Atc.Wpf.AppVersion.Tests;

/// <summary>
/// The default <see cref="UpdateAction.DownloadInstaller"/> opens a GitHub installer's link in the browser, with a token
/// or without one: the provider fetching assets itself (a private repository) changes only the download in the app.
/// </summary>
[Collection(nameof(UrlLauncherTestGroup))]
public sealed class GitHubDownloadInstallerActionTests
{
    private const string BrowserUrl = "https://github.com/my-org/my-app/releases/download/v2.0.0/App.Installer.msi";
    private const string AssetApiUrl = "https://api.github.com/repos/my-org/my-app/releases/assets/4242";

    [Theory]
    [InlineData(null)]
    [InlineData("secret-token")]
    public async Task ApplyUpdate_DownloadInstaller_OpensTheBrowserLink_AndDownloadsNothingInTheApp(
        string? token)
    {
        // Arrange
        var opened = new List<Uri>();
        var previous = UrlLauncher.Open;
        UrlLauncher.Open = opened.Add;

        try
        {
            var content = FakeDownloadProvider.CreateContent(1000);
            using var handler = new GitHubAssetDownloadTests.PrivateGitHubHandler(content, isPublic: token is null);
            using var httpClient = new HttpClient(handler);
            var provider = new GitHubApplicationUpdateProvider("my-org", "my-app", token, httpClient);
            var options = new AppVersionOptions
            {
                Provider = provider,
                CurrentVersion = ApplicationVersion.Parse("1.0.0"),
            };
            using var service = new ApplicationUpdateService(options, logger: null, _ => null, entryAssembly: null, httpClient);
            await service.CheckAsync(TestContext.Current.CancellationToken);
            service.IsUpdateAvailable.Should().BeTrue();

            // Act
            service.ApplyUpdate();

            // Assert
            options.UpdateAction.Should().Be(UpdateAction.DownloadInstaller);
            opened.Should().Equal(new Uri(BrowserUrl));
            service.DownloadState.Should().Be(ApplicationUpdateDownloadState.None);
            handler.Requests.Should().NotContain(r => r.Url == AssetApiUrl || r.Url == BrowserUrl);
        }
        finally
        {
            UrlLauncher.Open = previous;
        }
    }
}