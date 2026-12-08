namespace Atc.Wpf.AppVersion.Tests;

public sealed class GitHubReleaseJsonTests
{
    [Fact]
    public void ParseLatest_ReadsARecordedRelease()
    {
        // Arrange
        var json = TestDataFiles.Read("video-surveillance-latest.json");

        // Act
        var release = GitHubReleaseJson.ParseLatest(json, includePrereleases: false);

        // Assert
        release.Should().NotBeNull();
        release!.Version.Should().Be(ApplicationVersion.Parse("1.7.0"));
        release.PublishedAt.Should().NotBeNull();
        release.ReleaseNotes.Should().Contain("New features");
        release.ReleasePageUrl!.AbsoluteUri.Should().Be("https://github.com/atc-net-apps/atc-soft-video-surveillance/releases/tag/v1.7.0");
        release.Assets.Select(asset => asset.Name).Should().Contain(
        [
            "AtcSoft.Video.Surveillance.Client.Installer.msi",
            "AtcSoft.Video.Surveillance.CameraWall.Installer.msi",
            "AtcSoft.Video.Surveillance.Server.Installer.msi",
        ]);
        release.Assets.Should().OnlyContain(asset => asset.DownloadUrl != null && asset.Size > 0);
    }

    [Fact]
    public void ParseLatest_PicksTheNewestOfARecordedList()
    {
        // Arrange
        var json = TestDataFiles.Read("video-surveillance-releases.json");

        // Act
        var release = GitHubReleaseJson.ParseLatest(json, includePrereleases: false);

        // Assert
        release!.Version.Should().Be(ApplicationVersion.Parse("1.7.0"));
    }

    [Theory]
    [InlineData("log-viewer-latest.json", "1.1.0", "AtcSoft.Log.Viewer.Installer.msi")]
    [InlineData("deployment-manager-latest.json", "2.0.0", "AtcSoft.Deployment.Manager.Installer.msi")]
    public void ParseLatest_ReadsTheOtherConsumerApps(
        string fileName,
        string expectedVersion,
        string expectedInstaller)
    {
        // Act
        var release = GitHubReleaseJson.ParseLatest(TestDataFiles.Read(fileName), includePrereleases: false);

        // Assert
        release!.Version.Should().Be(ApplicationVersion.Parse(expectedVersion));
        InstallerAssetSelector.Select(release.Assets, pattern: null)!.Name.Should().Be(expectedInstaller);
    }

    [Fact]
    public void ParseLatest_ReadsEachAssetsSha256DigestAsItsChecksum()
    {
        // Arrange
        var json = TestDataFiles.Read("log-viewer-latest.json");

        // Act
        var release = GitHubReleaseJson.ParseLatest(json, includePrereleases: false);

        // Assert
        release.Should().NotBeNull();
        release!.Assets.Single(asset => asset.Name == "AtcSoft.Log.Viewer.Installer.msi").Sha256
            .Should().Be("2a90636ae80a9363256aaf92d6e3872e7a8b7ff624ff2eaf4fc22efe3a661d3b");
    }

    [Fact]
    public void ParseLatest_LeavesOutADigestThatIsNotSha256()
    {
        // Arrange
        const string json = """
            { "tag_name": "v2.0.0", "assets": [
              { "name": "a.msi", "browser_download_url": "https://example.com/a.msi", "size": 1, "digest": "sha512:abcd" },
              { "name": "b.msi", "browser_download_url": "https://example.com/b.msi", "size": 1 } ] }
            """;

        // Act
        var release = GitHubReleaseJson.ParseLatest(json, includePrereleases: false);

        // Assert
        release!.Assets.Should().OnlyContain(asset => asset.Sha256 == null);
    }

    [Fact]
    public void ParseLatest_SkipsDraftsPrereleasesAndTagsThatAreNotVersions()
    {
        // Arrange
        const string json = """
            [
              { "tag_name": "v3.0.0", "draft": true, "prerelease": false },
              { "tag_name": "v2.1.0-beta.1", "draft": false, "prerelease": false },
              { "tag_name": "v2.0.5", "draft": false, "prerelease": true },
              { "tag_name": "nightly", "draft": false, "prerelease": false },
              { "tag_name": "v2.0.0", "draft": false, "prerelease": false },
              { "tag_name": "v1.9.0", "draft": false, "prerelease": false }
            ]
            """;

        // Act
        var stable = GitHubReleaseJson.ParseLatest(json, includePrereleases: false);
        var withPrereleases = GitHubReleaseJson.ParseLatest(json, includePrereleases: true);

        // Assert
        stable!.Version.Should().Be(ApplicationVersion.Parse("2.0.0"));
        withPrereleases!.Version.Should().Be(ApplicationVersion.Parse("2.1.0-beta.1"));
    }

    [Fact]
    public void ParseLatest_ReturnsNullForAnEmptyList()
        => GitHubReleaseJson.ParseLatest("[]", includePrereleases: true).Should().BeNull();

    [Fact]
    public void ParseLatest_ToleratesMissingFields()
    {
        // Arrange
        const string json = """{ "tag_name": "1.2.3", "assets": [ { "name": "" }, { "name": "app.msi", "browser_download_url": "javascript:alert(1)" } ] }""";

        // Act
        var release = GitHubReleaseJson.ParseLatest(json, includePrereleases: false);

        // Assert
        release!.Version.Should().Be(ApplicationVersion.Parse("1.2.3"));
        release.PublishedAt.Should().BeNull();
        release.ReleaseNotes.Should().BeNull();
        release.ReleasePageUrl.Should().BeNull();
        release.Assets.Should().ContainSingle().Which.Should().Be(new ApplicationReleaseAsset("app.msi", null, null));
    }
}