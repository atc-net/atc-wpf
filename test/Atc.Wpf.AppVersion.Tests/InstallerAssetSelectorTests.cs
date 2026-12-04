namespace Atc.Wpf.AppVersion.Tests;

public sealed class InstallerAssetSelectorTests
{
    private static readonly ApplicationReleaseAsset[] VideoSurveillanceAssets =
    [
        Asset("AtcSoft.Video.Surveillance.CameraWall.Installer.msi"),
        Asset("AtcSoft.Video.Surveillance.Client.Installer.msi"),
        Asset("AtcSoft.Video.Surveillance.IIS.web.config"),
        Asset("AtcSoft.Video.Surveillance.Server.Installer.msi"),
        Asset("AtcSoft.Video.Surveillance.WebClient-1.7.0.zip"),
    ];

    [Theory]
    [InlineData("AtcSoft.Video.Surveillance.Client.Installer.msi", "AtcSoft.Video.Surveillance.Client.Installer.msi")]
    [InlineData("AtcSoft.Video.Surveillance.CameraWall.Installer.msi", "AtcSoft.Video.Surveillance.CameraWall.Installer.msi")]
    [InlineData("*.client.installer.MSI", "AtcSoft.Video.Surveillance.Client.Installer.msi")]
    [InlineData("*CameraWall*", "AtcSoft.Video.Surveillance.CameraWall.Installer.msi")]
    [InlineData("*WebClient-?.?.?.zip", "AtcSoft.Video.Surveillance.WebClient-1.7.0.zip")]
    public void Select_MatchesThePattern(
        string pattern,
        string expected)
        => InstallerAssetSelector.Select(VideoSurveillanceAssets, pattern)!.Name.Should().Be(expected);

    [Fact]
    public void Select_ReturnsNullWhenThePatternMatchesNothing()
        => InstallerAssetSelector.Select(VideoSurveillanceAssets, "Other.msi").Should().BeNull();

    [Fact]
    public void Select_TreatsRegexCharactersLiterally()
        => InstallerAssetSelector.Select([Asset("a+b.msi"), Asset("aab.msi")], "a+b.msi")!.Name.Should().Be("a+b.msi");

    [Fact]
    public void Select_WithoutPattern_DoesNotGuessBetweenSeveralMsis()
        => InstallerAssetSelector.Select(VideoSurveillanceAssets, pattern: null).Should().BeNull();

    [Fact]
    public void Select_WithoutPattern_PicksTheOnlyMsi()
        => InstallerAssetSelector.Select([Asset("App.msi"), Asset("App.msi.sha256"), Asset("Setup.exe")], pattern: null)!.Name.Should().Be("App.msi");

    [Fact]
    public void Select_WithoutPattern_FallsBackToTheOnlyExe()
        => InstallerAssetSelector.Select([Asset("MTS-Setup-1.2.0.exe"), Asset("notes.txt")], pattern: null)!.Name.Should().Be("MTS-Setup-1.2.0.exe");

    private static ApplicationReleaseAsset Asset(string name)
        => new(name, new Uri($"https://example.com/{Uri.EscapeDataString(name)}"), 1);
}