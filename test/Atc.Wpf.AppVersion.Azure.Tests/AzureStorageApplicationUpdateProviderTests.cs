namespace Atc.Wpf.AppVersion.Azure.Tests;

public sealed class AzureStorageApplicationUpdateProviderTests : IDisposable
{
    /// <summary>
    /// <c>latest.json</c> as a release pipeline writes it: the file names are paths from the container's root that
    /// already start with the product's folder.
    /// </summary>
    private const string PipelineLatestJson = """
        {
            "releaseNotes":  "Automated build 1.4.0",
            "msiFileName":  "iot-edge-management-app/1.4.0-abcd1234/iot-edge-management-app.msi",
            "version":  "1.4.0",
            "publishedAt":  "2026-12-01T10:00:00.0000000+01:00",
            "zipFileName":  "iot-edge-management-app/1.4.0-abcd1234/iot-edge-management-app.zip"
        }
        """;

    private readonly FakeBlobServer server = new();
    private readonly string folder = Path.Combine(Path.GetTempPath(), "Atc.Wpf.AppVersion.Azure.Tests", Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        server.Dispose();

        try
        {
            Directory.Delete(folder, recursive: true);
        }
        catch (DirectoryNotFoundException)
        {
            // Nothing was downloaded.
        }
    }

    [Fact]
    public async Task GetLatestRelease_ReadsLatestJsonInTheLayoutAPipelineWrites()
    {
        // Arrange
        server.Add("app-releases/iot-edge-management-app/latest.json", PipelineLatestJson);
        var provider = new AzureStorageApplicationUpdateProvider(server.CreateContainer(), "iot-edge-management-app");

        // Act
        var release = await provider.GetLatestReleaseAsync(includePrereleases: false, TestContext.Current.CancellationToken);

        // Assert
        server.Requests.Should().Equal("GET app-releases/iot-edge-management-app/latest.json");
        release.Should().NotBeNull();
        release!.Version.Should().Be(ApplicationVersion.Parse("1.4.0"));
        release.PublishedAt.Should().Be(new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.Zero));
        release.ReleaseNotes.Should().Be("Automated build 1.4.0");
        release.ReleasePageUrl.Should().BeNull();
        release.Assets.Select(asset => asset.Name).Should().Equal("iot-edge-management-app.msi", "iot-edge-management-app.zip");
        release.Assets.Select(asset => asset.Location).Should().Equal(
            "iot-edge-management-app/1.4.0-abcd1234/iot-edge-management-app.msi",
            "iot-edge-management-app/1.4.0-abcd1234/iot-edge-management-app.zip");
        release.Assets.Should().OnlyContain(asset => asset.DownloadUrl == null && asset.Sha256 == null);
    }

    [Fact]
    public async Task OpenRead_DownloadsTheBlobFromTheContainersRoot()
    {
        // Arrange
        var content = Encoding.UTF8.GetBytes(new string('x', 70_000));
        server.Add("app-releases/iot-edge-management-app/latest.json", PipelineLatestJson);
        server.Add("app-releases/iot-edge-management-app/1.4.0-abcd1234/iot-edge-management-app.msi", content);
        var provider = new AzureStorageApplicationUpdateProvider(server.CreateContainer(), "iot-edge-management-app");
        var release = await provider.GetLatestReleaseAsync(includePrereleases: false, TestContext.Current.CancellationToken);

        // Act
        await using var download = await provider.OpenReadAsync(release!.Assets[0], TestContext.Current.CancellationToken);
        using var copy = new MemoryStream();
        await download.Content.CopyToAsync(copy, TestContext.Current.CancellationToken);

        // Assert
        server.Requests.Should().Contain("GET app-releases/iot-edge-management-app/1.4.0-abcd1234/iot-edge-management-app.msi");
        download.Length.Should().Be(content.Length);
        copy.ToArray().Should().Equal(content);
    }

    [Fact]
    public async Task GetLatestRelease_WithoutLatestJson_ReportsNoRelease()
    {
        // Arrange
        var provider = new AzureStorageApplicationUpdateProvider(server.CreateContainer(), "my-app");

        // Act
        var release = await provider.GetLatestReleaseAsync(includePrereleases: false, TestContext.Current.CancellationToken);

        // Assert
        release.Should().BeNull();
    }

    [Fact]
    public Task GetLatestRelease_AContainerThatDoesNotExist_Fails()
    {
        // Arrange
        server.FailWith = "ContainerNotFound";
        var provider = new AzureStorageApplicationUpdateProvider(server.CreateContainer(), "my-app");

        // Act
        var act = () => provider.GetLatestReleaseAsync(includePrereleases: false, TestContext.Current.CancellationToken);

        // Assert
        return act.Should().ThrowAsync<global::Azure.RequestFailedException>();
    }

    [Fact]
    public async Task GetLatestRelease_ReadsNamesNextToLatestJson_ChecksumsSizesAssetsAndAReleasePage()
    {
        // Arrange
        server.Add("app-releases/my-app/latest.json", """
            {
              "Version": "2.0.0",
              "ReleasePageUrl": "https://example.com/my-app/2.0.0",
              "MsiFileName": "my-app.msi",
              "MsiSha256": "AB12",
              "MsiSize": "1234",
              "exeFileName": "setups\\setup.exe",
              "exeSize": 99,
              "assets": [
                { "name": "Readme", "path": "readme.txt", "size": 5, "sha256": "cd34" },
                { "path": "" },
                "not an object"
              ]
            }
            """);
        var provider = new AzureStorageApplicationUpdateProvider(server.CreateContainer(), "/my-app/");

        // Act
        var release = await provider.GetLatestReleaseAsync(includePrereleases: false, TestContext.Current.CancellationToken);

        // Assert
        release!.ReleasePageUrl.Should().Be(new Uri("https://example.com/my-app/2.0.0"));
        release.Assets.Should().HaveCount(3);
        release.Assets[0].Should().BeEquivalentTo(new { Name = "my-app.msi", Location = "my-app/my-app.msi", Size = 1234L, Sha256 = "AB12" });
        release.Assets[1].Should().BeEquivalentTo(new { Name = "setup.exe", Location = "setups/setup.exe", Size = 99L });
        release.Assets[2].Should().BeEquivalentTo(new { Name = "Readme", Location = "my-app/readme.txt", Size = 5L, Sha256 = "cd34" });
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public async Task GetLatestRelease_APrerelease_OnlyWhenPrereleasesAreIncluded(
        bool includePrereleases,
        bool expected)
    {
        // Arrange
        server.Add("app-releases/latest.json", """{ "version": "2.0.0-beta.1", "msiFileName": "app.msi" }""");
        var provider = new AzureStorageApplicationUpdateProvider(server.CreateContainer());

        // Act
        var release = await provider.GetLatestReleaseAsync(includePrereleases, TestContext.Current.CancellationToken);

        // Assert
        (release is not null).Should().Be(expected);
        provider.LatestBlobPath.Should().Be("latest.json");
    }

    [Theory]
    [InlineData("""{ "msiFileName": "app.msi" }""")]
    [InlineData("""{ "version": "next" }""")]
    [InlineData("[]")]
    [InlineData("not json")]
    public Task GetLatestRelease_LatestJsonWithoutAVersion_Fails(string json)
    {
        // Arrange
        server.Add("app-releases/my-app/latest.json", json);
        var provider = new AzureStorageApplicationUpdateProvider(server.CreateContainer(), "my-app");

        // Act
        var act = () => provider.GetLatestReleaseAsync(includePrereleases: false, TestContext.Current.CancellationToken);

        // Assert
        return act.Should().ThrowAsync<InvalidDataException>();
    }

    [Fact]
    public async Task TheUpdateService_DownloadsTheInstallerInTheApp_AndChecksIt()
    {
        // Arrange
        var content = Encoding.UTF8.GetBytes(new string('m', 150_000));
        var checksum = Convert.ToHexString(SHA256.HashData(content));
        server.Add("app-releases/my-app/latest.json", $$"""
            { "version": "2.0.0", "msiFileName": "my-app/2.0.0/my-app.msi", "msiSha256": "{{checksum}}" }
            """);
        server.Add("app-releases/my-app/2.0.0/my-app.msi", content);

        var started = new List<string>();
        var options = new AppVersionOptions
        {
            CurrentVersion = ApplicationVersion.Parse("1.0.0"),
            DownloadFolder = folder,
            StartInstaller = started.Add,
        }.UseAzureStorage(server.CreateContainer(), "my-app");

        using var service = new ApplicationUpdateService(options);
        await service.CheckAsync(TestContext.Current.CancellationToken);

        // Act
        var downloadsInApp = service.DownloadsInApp;
        service.ApplyUpdate();
        await WaitUntilAsync(() => service.DownloadState != ApplicationUpdateDownloadState.Downloading);

        // Assert
        service.UpdateAction.Should().Be(UpdateAction.DownloadInstaller);
        downloadsInApp.Should().BeTrue();
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.ReadyToInstall, service.DownloadErrorMessage);
        (await File.ReadAllBytesAsync(service.DownloadedInstallerPath!, TestContext.Current.CancellationToken)).Should().Equal(content);
    }

    [Fact]
    public void UseAzureStorage_WithAConnectionString_UsesTheNamedContainer()
    {
        // Act
        var options = new AppVersionOptions().UseAzureStorage("UseDevelopmentStorage=true", "app-releases", "my-app");

        // Assert
        var provider = options.Provider.Should().BeOfType<AzureStorageApplicationUpdateProvider>().Subject;
        provider.Container.Name.Should().Be("app-releases");
        provider.ProductFolder.Should().Be("my-app");
        provider.LatestBlobPath.Should().Be("my-app/latest.json");
    }

    [Fact]
    public void UseAzureStorage_WithASasUrl_KeepsTheToken()
    {
        // Arrange
        var sasUri = new Uri("https://account.blob.core.windows.net/app-releases?sv=2025-01-05&sr=c&sp=rl&sig=abc");

        // Act
        var options = new AppVersionOptions().UseAzureStorage(sasUri);

        // Assert
        var provider = options.Provider.Should().BeOfType<AzureStorageApplicationUpdateProvider>().Subject;
        provider.Container.Name.Should().Be("app-releases");
        provider.Container.Uri.Query.Should().Contain("sig=abc");
        provider.ProductFolder.Should().BeEmpty();
    }

    [Fact]
    public void UseAzureStorage_WithATokenCredential_UsesTheContainer()
    {
        // Act
        var options = new AppVersionOptions().UseAzureStorage(
            new Uri("https://account.blob.core.windows.net/app-releases"),
            new FakeTokenCredential(),
            "my-app");

        // Assert
        var provider = options.Provider.Should().BeOfType<AzureStorageApplicationUpdateProvider>().Subject;
        provider.Container.AccountName.Should().Be("account");
        provider.LatestBlobPath.Should().Be("my-app/latest.json");
    }

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow.AddSeconds(15);

        while (!condition())
        {
            if (DateTime.UtcNow > deadline)
            {
                throw new TimeoutException("The condition was not met in time.");
            }

            await Task.Delay(10, TestContext.Current.CancellationToken).ConfigureAwait(false);
        }
    }

    private sealed class FakeTokenCredential : TokenCredential
    {
        public override AccessToken GetToken(
            TokenRequestContext requestContext,
            CancellationToken cancellationToken)
            => new("token", DateTimeOffset.UtcNow.AddHours(1));

        public override ValueTask<AccessToken> GetTokenAsync(
            TokenRequestContext requestContext,
            CancellationToken cancellationToken)
            => ValueTask.FromResult(GetToken(requestContext, cancellationToken));
    }
}