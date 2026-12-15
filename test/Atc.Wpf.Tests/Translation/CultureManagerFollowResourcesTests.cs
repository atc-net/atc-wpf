namespace Atc.Wpf.Tests.Translation;

/// <summary>
/// CultureManager.FollowResources: resource classes get the UI culture as their Culture, so texts read in code are in
/// the app's language in every async flow.
/// </summary>
[Collection(nameof(UiCultureTestGroup))]
public sealed class CultureManagerFollowResourcesTests : IDisposable
{
    private readonly CultureInfo uiCulture = CultureManager.UiCulture;
    private readonly bool synchronizeThreadCulture = CultureManager.SynchronizeThreadCulture;
    private readonly bool resourcesFollowUiCulture = CultureManager.ResourcesFollowUiCulture;
    private readonly CultureInfo threadCulture = CultureInfo.CurrentCulture;
    private readonly CultureInfo threadUiCulture = CultureInfo.CurrentUICulture;
    private readonly CultureInfo? defaultCulture = CultureInfo.DefaultThreadCurrentCulture;
    private readonly CultureInfo? defaultUiCulture = CultureInfo.DefaultThreadCurrentUICulture;

    public void Dispose()
    {
        CultureManager.ResourcesFollowUiCulture = resourcesFollowUiCulture;
        CultureManager.SynchronizeThreadCulture = synchronizeThreadCulture;
        CultureManager.UiCulture = uiCulture;
        CultureInfo.DefaultThreadCurrentCulture = defaultCulture;
        CultureInfo.DefaultThreadCurrentUICulture = defaultUiCulture;
        CultureInfo.CurrentCulture = threadCulture;
        CultureInfo.CurrentUICulture = threadUiCulture;
    }

    [Fact]
    public void A_followed_class_gets_the_UI_culture_now_and_on_every_change()
    {
        CultureManager.ResourcesFollowUiCulture = true;
        CultureManager.UiCulture = new CultureInfo("da-DK");

        CultureManager.FollowResources(typeof(PublicTexts), typeof(InternalTexts));

        Assert.Equal("da-DK", PublicTexts.Culture?.Name);
        Assert.Equal("da-DK", InternalTexts.Culture?.Name);

        CultureManager.UiCulture = new CultureInfo("de-DE");

        Assert.Equal("de-DE", PublicTexts.Culture?.Name);
        Assert.Equal("de-DE", InternalTexts.Culture?.Name);
    }

    [Fact]
    public async Task A_language_set_in_an_async_flow_reaches_the_texts_read_in_another_flow()
    {
        CultureManager.ResourcesFollowUiCulture = true;
        CultureManager.FollowResources(typeof(PublicTexts));
        CultureManager.UiCulture = new CultureInfo("en-US");

        // .NET keeps a culture set in an async method in that method's flow ...
        await Task.Run(() => CultureManager.UiCulture = new CultureInfo("da-DK"), TestContext.Current.CancellationToken);
        CultureInfo.CurrentUICulture = new CultureInfo("en-US");

        // ... so the reading code's culture is still English, but the followed class has the app's language.
        Assert.Equal("en-US", CultureInfo.CurrentUICulture.Name);
        Assert.Equal("da-DK", PublicTexts.Culture?.Name);
    }

    [Fact]
    public void Switching_off_ResourcesFollowUiCulture_gives_the_texts_back_to_the_reading_code()
    {
        CultureManager.ResourcesFollowUiCulture = true;
        CultureManager.FollowResources(typeof(SwitchedTexts));
        CultureManager.UiCulture = new CultureInfo("da-DK");
        Assert.Equal("da-DK", SwitchedTexts.Culture?.Name);

        CultureManager.ResourcesFollowUiCulture = false;
        Assert.Null(SwitchedTexts.Culture);

        CultureManager.UiCulture = new CultureInfo("de-DE");
        Assert.Null(SwitchedTexts.Culture);

        CultureManager.ResourcesFollowUiCulture = true;
        Assert.Equal("de-DE", SwitchedTexts.Culture?.Name);
    }

    [Fact]
    public void A_type_without_a_static_Culture_property_is_refused_when_it_is_given()
    {
        var exception = Assert.Throws<ArgumentException>(() => CultureManager.FollowResources(typeof(NoCulture)));

        Assert.Contains(nameof(NoCulture), exception.Message, StringComparison.Ordinal);
        Assert.Throws<ArgumentException>(() => CultureManager.FollowResources(typeof(ReadOnlyCulture)));
    }

    [Fact]
    public void A_library_with_the_assembly_attribute_follows_once_it_loads_without_a_call_of_its_own()
    {
        const string assemblyName = "Atc.Wpf.Tests.FollowedResources";
        CultureManager.ResourcesFollowUiCulture = true;
        CultureManager.UiCulture = new CultureInfo("da-DK");

        // The tests never name its types, so .NET loads it here, after the language was set.
        var culture = Assembly
            .Load(assemblyName)
            .GetType($"{assemblyName}.AssetTexts", throwOnError: true)!
            .GetProperty("Culture")!;

        Assert.Equal("da-DK", ((CultureInfo?)culture.GetValue(obj: null))?.Name);

        CultureManager.UiCulture = new CultureInfo("de-DE");

        Assert.Equal("de-DE", ((CultureInfo?)culture.GetValue(obj: null))?.Name);
    }

    private static class PublicTexts
    {
        [SuppressMessage("Major Code Smell", "S3459:Unassigned members should be removed", Justification = "Set by CultureManager through reflection.")]
        public static CultureInfo? Culture { get; set; }
    }

    /// <summary>
    /// As made by ResXFileCodeGenerator: an internal class with an internal Culture property.
    /// </summary>
    private static class InternalTexts
    {
        [SuppressMessage("Major Code Smell", "S3459:Unassigned members should be removed", Justification = "Set by CultureManager through reflection.")]
        internal static CultureInfo? Culture { get; set; }
    }

    private static class SwitchedTexts
    {
        [SuppressMessage("Major Code Smell", "S3459:Unassigned members should be removed", Justification = "Set by CultureManager through reflection.")]
        public static CultureInfo? Culture { get; set; }
    }

    private static class NoCulture
    {
        public static string Name => nameof(NoCulture);
    }

    private static class ReadOnlyCulture
    {
        public static CultureInfo Culture => CultureInfo.InvariantCulture;
    }
}