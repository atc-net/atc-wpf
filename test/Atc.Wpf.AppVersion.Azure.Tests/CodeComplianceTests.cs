namespace Atc.Wpf.AppVersion.Azure.Tests;

public sealed class CodeComplianceTests
{
    [Fact]
    public void AssertAssemblyHasExpectedName()
    {
        // Act
        var name = typeof(IAssemblyMarkerAtcWpfAppVersionAzure).Assembly.GetName().Name;

        // Assert
        name.Should().Be("Atc.Wpf.AppVersion.Azure");
    }

    [Fact]
    public void TheProviderFetchesItsOwnFiles()
        => typeof(AzureStorageApplicationUpdateProvider).Should().Implement<IApplicationReleaseAssetSource>();
}