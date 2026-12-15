namespace Atc.Wpf.Tests.Translation;

/// <summary>
/// A resx is found in an assembly of the app that .NET has not loaded yet: XAML that names a resx only as text does
/// not load its assembly.
/// </summary>
public sealed class ResourceLookupTests
{
    private const string LazyAssemblyName = "Atc.Wpf.Tests.LazyResources";

    /// <summary>
    /// In one test on purpose: once the assembly is loaded, it stays loaded for the rest of the run.
    /// </summary>
    [StaFact]
    public void A_resx_in_an_assembly_that_is_not_loaded_yet_is_found_and_an_earlier_miss_is_found_once_it_is_loaded()
    {
        Assert.False(IsLoaded(), "The test assembly with the texts was loaded before the test; nothing else may touch it.");

        // Named so that no assembly name starts it, and its assembly is not loaded: found nowhere, and nothing loaded.
        Assert.Null(Atc.Wpf.Helpers.AssemblyHelper.FindResourceAssembly("LazyOther.Texts"));
        Assert.False(IsLoaded());

        var textBlock = (TextBlock)XamlReader.Parse(
            "<TextBlock xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' " +
            "xmlns:atcTranslation='clr-namespace:Atc.Wpf.Translation;assembly=Atc.Wpf' " +
            "Text='{atcTranslation:Resx ResxName=Atc.Wpf.Tests.LazyResources.Translations, Key=Hello}' />");

        Assert.True(
            textBlock.Text is "Hello from an assembly that was not loaded" or "Hej fra en assembly der ikke var indlæst",
            textBlock.Text);
        Assert.True(IsLoaded());

        // Loading an assembly forgets the misses, so the name found nowhere before is found now.
        Assert.Equal(LazyAssemblyName, Atc.Wpf.Helpers.AssemblyHelper.FindResourceAssembly("LazyOther.Texts")?.GetName().Name);
    }

    /// <summary>
    /// An assembly loaded while a resx is searched for can have it: that search's miss is not kept.
    /// </summary>
    [Fact]
    public void A_miss_is_not_kept_when_an_assembly_is_loaded_during_the_search()
    {
        const string resxName = "Loaded.During.The.Search.Texts";
        var owner = typeof(ResourceLookupTests).Assembly;
        var searches = 0;

        var first = Atc.Wpf.Helpers.AssemblyHelper.FindResourceAssembly(resxName, _ =>
        {
            searches++;
            Atc.Wpf.Helpers.AssemblyHelper.ForgetMisses();
            return null;
        });
        var second = Atc.Wpf.Helpers.AssemblyHelper.FindResourceAssembly(resxName, _ =>
        {
            searches++;
            return owner;
        });

        Assert.Null(first);
        Assert.Same(owner, second);
        Assert.Equal(2, searches);
    }

    [Fact]
    public void A_resx_found_nowhere_throws_and_says_what_to_call()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => GlobalizationHelper.GetResourceManager("Nowhere.At.All.Texts"));

        Assert.Contains("CultureManager.FollowResources", exception.Message, StringComparison.Ordinal);
        Assert.Null(Atc.Wpf.Helpers.AssemblyHelper.FindResourceAssembly("Nowhere.At.All.Texts"));
    }

    private static bool IsLoaded()
        => Array.Exists(
            AppDomain.CurrentDomain.GetAssemblies(),
            x => string.Equals(x.GetName().Name, LazyAssemblyName, StringComparison.Ordinal));
}