namespace Atc.Wpf.Testing.Tests;

public sealed class CodeComplianceTests
{
    private readonly Assembly sourceAssembly = typeof(IAssemblyMarkerAtcWpfTesting).Assembly;

    [Fact]
    public void AssertAssemblyHasExpectedName()
    {
        // Arrange & Act
        var name = sourceAssembly.GetName().Name;

        // Assert
        name.Should().Be("Atc.Wpf.Testing");
    }

    [Fact]
    public void The_package_does_not_depend_on_a_test_framework()
    {
        // Act
        var references = sourceAssembly
            .GetReferencedAssemblies()
            .Select(x => x.Name ?? string.Empty)
            .ToList();

        // Assert
        references.Should().NotContain(x => x.StartsWith("xunit", StringComparison.OrdinalIgnoreCase) ||
                                            x.StartsWith("nunit", StringComparison.OrdinalIgnoreCase) ||
                                            x.StartsWith("Microsoft.VisualStudio.TestPlatform", StringComparison.OrdinalIgnoreCase));
    }
}