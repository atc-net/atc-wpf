namespace Atc.Wpf.AppVersion.Tests;

public sealed class ResolveProviderTests
{
    private const string DisableVariable = "ATCSOFT_LOGVIEWER_SKIP_UPDATE_CHECK";
    private const string SourceVariable = "ATCSOFT_LOGVIEWER_RELEASE_URL";

    [Theory]
    [InlineData("1")]
    [InlineData("true")]
    [InlineData("TRUE")]
    public void DisableVariable_TurnsChecksOff(string value)
    {
        // Arrange
        var options = CreateOptions();
        var environment = new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            [DisableVariable] = value,
            [SourceVariable] = "C:/releases.json",
        };

        // Act
        var provider = ApplicationUpdateService.ResolveProvider(options, name => environment.GetValueOrDefault(name), NullLogger.Instance, out var reason);

        // Assert
        provider.Should().BeNull();
        reason.Should().Contain(DisableVariable);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("false")]
    [InlineData("")]
    public void DisableVariable_OtherValuesKeepTheProvider(string value)
    {
        // Arrange
        var options = CreateOptions();

        // Act
        var provider = ApplicationUpdateService.ResolveProvider(options, name => name == DisableVariable ? value : null, NullLogger.Instance, out var reason);

        // Assert
        provider.Should().BeSameAs(options.Provider);
        reason.Should().BeNull();
    }

    [Fact]
    public void SourceVariable_ReplacesTheProvider()
    {
        // Arrange
        var options = CreateOptions();

        // Act
        var provider = ApplicationUpdateService.ResolveProvider(options, name => name == SourceVariable ? "https://localhost:5001/release.json" : null, NullLogger.Instance, out _);

        // Assert
        provider.Should().BeOfType<ReleaseSourceApplicationUpdateProvider>()
            .Which.Source.Should().Be("https://localhost:5001/release.json");
    }

    [Fact]
    public void VariablesAreIgnoredWhenTheirNamesAreNotSet()
    {
        // Arrange
        var options = new AppVersionOptions { Provider = new FakeUpdateProvider() };

        // Act
        var provider = ApplicationUpdateService.ResolveProvider(options, _ => "1", NullLogger.Instance, out _);

        // Assert
        provider.Should().BeSameAs(options.Provider);
    }

    [Fact]
    public void NoProvider_GivesAReason()
    {
        // Act
        var provider = ApplicationUpdateService.ResolveProvider(new AppVersionOptions(), _ => null, NullLogger.Instance, out var reason);

        // Assert
        provider.Should().BeNull();
        reason.Should().NotBeNullOrEmpty();
    }

    private static AppVersionOptions CreateOptions()
        => new()
        {
            Provider = new FakeUpdateProvider(),
            DisableEnvironmentVariable = DisableVariable,
            ReleaseSourceEnvironmentVariable = SourceVariable,
        };
}