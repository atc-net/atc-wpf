namespace Atc.Wpf.Network.Tests;

public sealed class XamlNamespaceTests
{
    private const string AtcSchema = "https://github.com/atc-net/atc-wpf/tree/main/schemas";

    private static readonly Assembly NetworkAssembly = typeof(IAssemblyMarkerAtcWpfNetwork).Assembly;

    /// <summary>
    /// Names that are in the atc schema twice on purpose. <c>DesignModeHelper</c> (Scanner and
    /// Components.Monitoring) is a static class with methods only, so XAML never names it.
    /// </summary>
    private static readonly HashSet<string> AllowedClashes = new(StringComparer.Ordinal)
    {
        "DesignModeHelper",
    };

    [Theory]
    [InlineData("Atc.Wpf.Network.Clients")]
    [InlineData("Atc.Wpf.Network.Diagnostics")]
    [InlineData("Atc.Wpf.Network.Discovery")]
    [InlineData("Atc.Wpf.Network.Onvif")]
    [InlineData("Atc.Wpf.Network.Scanner")]
    [InlineData("Atc.Wpf.Network.ValueConverters")]
    [InlineData("Atc.Wpf.Network.Vnc")]
    public void Namespace_IsMappedIntoTheAtcSchema(string clrNamespace)
    {
        var mapped = MappedNamespaces(NetworkAssembly);

        Assert.Contains(clrNamespace, mapped);
    }

    [Fact]
    public void AtcPrefix_IsSuggestedForTheSchema()
    {
        var prefix = NetworkAssembly
            .GetCustomAttributes<XmlnsPrefixAttribute>()
            .SingleOrDefault(x => string.Equals(x.XmlNamespace, AtcSchema, StringComparison.Ordinal));

        Assert.Equal("atc", prefix?.Prefix);
    }

    [Fact]
    public void MappedTypeNames_DoNotClashWithTheOtherAtcAssemblies()
    {
        var networkNames = PublicTypeNamesInTheAtcSchema(NetworkAssembly);
        var others = AppDomain.CurrentDomain
            .GetAssemblies()
            .Concat(LoadAtcAssembliesFromTheOutputFolder())
            .Where(x => x != NetworkAssembly && !x.IsDynamic)
            .DistinctBy(x => x.FullName, StringComparer.Ordinal)
            .ToList();

        Assert.Contains(others, x => string.Equals(x.GetName().Name, "Atc.Wpf.Controls", StringComparison.Ordinal));

        var clashes = others
            .SelectMany(x => PublicTypeNamesInTheAtcSchema(x).Select(name => (Assembly: x.GetName().Name, Name: name)))
            .Where(x => networkNames.Contains(x.Name) && !AllowedClashes.Contains(x.Name))
            .Select(x => $"{x.Assembly}: {x.Name}")
            .ToList();

        Assert.Empty(clashes);
    }

    private static HashSet<string> MappedNamespaces(Assembly assembly)
        => assembly
            .GetCustomAttributes<XmlnsDefinitionAttribute>()
            .Where(x => string.Equals(x.XmlNamespace, AtcSchema, StringComparison.Ordinal))
            .Select(x => x.ClrNamespace)
            .ToHashSet(StringComparer.Ordinal);

    private static HashSet<string> PublicTypeNamesInTheAtcSchema(
        Assembly assembly)
    {
        var mapped = MappedNamespaces(assembly);
        if (mapped.Count == 0)
        {
            return [];
        }

        return assembly
            .GetExportedTypes()
            .Where(x => !x.IsNested && x.Namespace is not null && mapped.Contains(x.Namespace))
            .Select(x => x.Name)
            .ToHashSet(StringComparer.Ordinal);
    }

    private static IEnumerable<Assembly> LoadAtcAssembliesFromTheOutputFolder()
        => Directory
            .EnumerateFiles(AppContext.BaseDirectory, "Atc.Wpf*.dll")
            .Where(x => !Path.GetFileName(x).Contains(".Tests", StringComparison.Ordinal))
            .Select(Assembly.LoadFrom);
}