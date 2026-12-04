namespace Atc.Wpf.AppVersion.Tests;

public sealed class CodeComplianceTests
{
    private readonly Assembly sourceAssembly = typeof(IAssemblyMarkerAtcWpfAppVersion).Assembly;

    [Fact]
    public void AssertAssemblyHasExpectedName()
    {
        // Arrange & Act
        var name = sourceAssembly.GetName().Name;

        // Assert
        name.Should().Be("Atc.Wpf.AppVersion");
    }

    [Fact]
    public void EveryResourceKeyIsTranslated()
    {
        // Arrange
        var manager = Atc.Wpf.AppVersion.Resources.Miscellaneous.ResourceManager;
        var neutral = manager.GetResourceSet(CultureInfo.InvariantCulture, createIfNotExists: true, tryParents: false)!;
        var keys = neutral.Cast<System.Collections.DictionaryEntry>().Select(entry => (string)entry.Key).ToList();

        // Act & Assert
        keys.Should().NotBeEmpty();

        foreach (var cultureName in new[] { "da-DK", "de-DE" })
        {
            var set = manager.GetResourceSet(CultureInfo.GetCultureInfo(cultureName), createIfNotExists: true, tryParents: false);
            set.Should().NotBeNull(cultureName);

            foreach (var key in keys)
            {
                set!.GetString(key).Should().NotBeNullOrWhiteSpace($"{key} in {cultureName}");
            }
        }
    }
}