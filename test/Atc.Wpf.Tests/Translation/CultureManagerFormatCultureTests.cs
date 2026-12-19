namespace Atc.Wpf.Tests.Translation;

/// <summary>
/// CultureManager.FormatCulturePolicy: numbers and dates follow the language, keep Windows' regional format, or stay as
/// they are; SynchronizeThreadCulture and SetCultures map onto it; Atc's own texts follow the language in every flow.
/// </summary>
[Collection(nameof(UiCultureTestGroup))]
public sealed class CultureManagerFormatCultureTests : IDisposable
{
    private readonly CultureInfo uiCulture = CultureManager.UiCulture;
    private readonly FormatCulturePolicy policy = CultureManager.FormatCulturePolicy;
    private readonly CultureInfo formatCulture = CultureManager.FormatCulture;
    private readonly CultureInfo threadCulture = CultureInfo.CurrentCulture;
    private readonly CultureInfo threadUiCulture = CultureInfo.CurrentUICulture;
    private readonly CultureInfo? defaultCulture = CultureInfo.DefaultThreadCurrentCulture;
    private readonly CultureInfo? defaultUiCulture = CultureInfo.DefaultThreadCurrentUICulture;

    public void Dispose()
    {
        CultureManager.FormatCulturePolicy = FormatCulturePolicy.Fixed;
        CultureManager.UiCulture = uiCulture;
        CultureManager.SetBackendCulture(formatCulture);
        CultureManager.FormatCulturePolicy = policy;
        CultureInfo.DefaultThreadCurrentCulture = defaultCulture;
        CultureInfo.DefaultThreadCurrentUICulture = defaultUiCulture;
        CultureInfo.CurrentCulture = threadCulture;
        CultureInfo.CurrentUICulture = threadUiCulture;
    }

    [Fact]
    public void FollowLanguage_formats_numbers_and_dates_in_the_language()
    {
        CultureManager.FormatCulturePolicy = FormatCulturePolicy.FollowLanguage;
        CultureManager.UiCulture = new CultureInfo("da-DK");

        Assert.True(CultureManager.SynchronizeThreadCulture);
        Assert.Equal("da-DK", CultureManager.FormatCulture.Name);
        Assert.Equal("da-DK", CultureInfo.CurrentCulture.Name);
        Assert.Equal("da-DK", CultureInfo.DefaultThreadCurrentCulture?.Name);
        Assert.Equal("1.234,5", 1234.5.ToString("#,##0.#", CultureInfo.CurrentCulture));
    }

    [Fact]
    public void Regional_keeps_Windows_regional_format_whatever_the_language()
    {
        var regional = RequireRegionalCulture();
        var language = PickLanguageOtherThan(regional);

        CultureManager.FormatCulturePolicy = FormatCulturePolicy.Regional;
        CultureManager.UiCulture = language;

        Assert.False(CultureManager.SynchronizeThreadCulture);
        Assert.Equal(language.Name, CultureInfo.CurrentUICulture.Name);
        Assert.Equal(regional.Name, CultureManager.FormatCulture.Name);
        Assert.Equal(regional.Name, CultureInfo.CurrentCulture.Name);
        Assert.Equal(regional.Name, CultureInfo.DefaultThreadCurrentCulture?.Name);
    }

    [Fact]
    public void RegionalCulture_is_the_users_Windows_region_with_their_own_changes()
    {
        var regional = RequireRegionalCulture();
        using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\International");
        if (key?.GetValue("LocaleName") is not string localeName || localeName.Length == 0)
        {
            Assert.Skip("Windows' regional format is not in the registry here.");
            return;
        }

        Assert.Equal(localeName, regional.Name, ignoreCase: true);
        Assert.True(regional.UseUserOverride);
        Assert.True(regional.IsReadOnly);
        Assert.Same(regional, CultureManager.RegionalCulture);
    }

    [Fact]
    public void Fixed_keeps_the_format_when_the_language_changes()
    {
        CultureManager.FormatCulturePolicy = FormatCulturePolicy.Fixed;
        CultureManager.SetBackendCulture(new CultureInfo("de-DE"));

        CultureManager.UiCulture = new CultureInfo("da-DK");

        Assert.Equal("de-DE", CultureManager.FormatCulture.Name);
        Assert.Equal("de-DE", CultureInfo.CurrentCulture.Name);
        Assert.Equal("da-DK", CultureInfo.CurrentUICulture.Name);
    }

    /// <summary>
    /// Before anything sets it, numbers and dates are in the language of the thread that shows them, as Atc's controls
    /// were before there was a format culture: not Windows' regional format, nor the first thread's language.
    /// </summary>
    [Fact]
    public void Before_any_is_set_the_format_culture_is_the_language_of_the_thread_that_asks()
    {
        var english = CultureInfo.GetCultureInfo("en-GB");

        var danish = CultureManager.FormatCultureBeforeAnyIsSet(CultureInfo.GetCultureInfo("da"));

        Assert.Equal("da-DK", danish.Name);
        Assert.Same(danish, CultureManager.FormatCultureBeforeAnyIsSet(CultureInfo.GetCultureInfo("da")));
        Assert.Same(english, CultureManager.FormatCultureBeforeAnyIsSet(english));
    }

    [Fact]
    public void FormatCultureChanged_tells_of_every_new_format_culture_and_nothing_else()
    {
        CultureManager.FormatCulturePolicy = FormatCulturePolicy.Fixed;
        CultureManager.SetBackendCulture(CultureInfo.GetCultureInfo("en-US"));
        var told = new List<string>();
        EventHandler handler = (_, _) => told.Add(CultureManager.FormatCulture.Name);
        CultureManager.FormatCultureChanged += handler;

        try
        {
            CultureManager.UiCulture = CultureInfo.GetCultureInfo("de-DE");
            CultureManager.SetBackendCulture(CultureInfo.GetCultureInfo("da-DK"));
            CultureManager.SetBackendCulture(CultureInfo.GetCultureInfo("da-DK"));
            CultureManager.FormatCulturePolicy = FormatCulturePolicy.FollowLanguage;
            CultureManager.UiCulture = CultureInfo.GetCultureInfo("en-GB");
        }
        finally
        {
            CultureManager.FormatCultureChanged -= handler;
        }

        // A fixed format stays when the language changes; the same culture again is no change.
        Assert.Equal(["da-DK", "de-DE", "en-GB"], told);
    }

    /// <summary>
    /// A culture equal to the format culture (the same language set again, made anew) is no new format.
    /// </summary>
    [Fact]
    public void FormatCultureChanged_is_not_raised_for_the_same_format_made_anew()
    {
        CultureManager.FormatCulturePolicy = FormatCulturePolicy.FollowLanguage;
        CultureManager.UiCulture = new CultureInfo("da");
        CultureManager.SetBackendCulture(new CultureInfo("de-DE"));
        var told = new List<string>();
        EventHandler handler = (_, _) => told.Add(CultureManager.FormatCulture.Name);
        CultureManager.FormatCultureChanged += handler;

        try
        {
            CultureManager.SetBackendCulture(new CultureInfo("de-DE"));
            CultureManager.UiCulture = new CultureInfo("da");
            CultureManager.UiCulture = new CultureInfo("da");
            CultureManager.UiCulture = new CultureInfo("en-GB");
        }
        finally
        {
            CultureManager.FormatCultureChanged -= handler;
        }

        Assert.Equal(["da-DK", "en-GB"], told);
    }

    [Fact]
    public void Choosing_a_policy_applies_it_at_once()
    {
        CultureManager.FormatCulturePolicy = FormatCulturePolicy.Fixed;
        CultureManager.UiCulture = new CultureInfo("da-DK");
        CultureManager.SetBackendCulture(new CultureInfo("de-DE"));

        CultureManager.FormatCulturePolicy = FormatCulturePolicy.FollowLanguage;

        Assert.Equal("da-DK", CultureInfo.CurrentCulture.Name);
        Assert.Throws<ArgumentOutOfRangeException>(() => CultureManager.FormatCulturePolicy = (FormatCulturePolicy)42);
    }

    [Fact]
    public void SynchronizeThreadCulture_maps_onto_the_policy()
    {
        CultureManager.SynchronizeThreadCulture = true;
        Assert.Equal(FormatCulturePolicy.FollowLanguage, CultureManager.FormatCulturePolicy);

        CultureManager.SynchronizeThreadCulture = false;
        Assert.Equal(FormatCulturePolicy.Fixed, CultureManager.FormatCulturePolicy);

        // False does not undo a regional format chosen before it; true always follows the language.
        CultureManager.FormatCulturePolicy = FormatCulturePolicy.Regional;
        CultureManager.SynchronizeThreadCulture = false;
        Assert.Equal(FormatCulturePolicy.Regional, CultureManager.FormatCulturePolicy);

        CultureManager.SynchronizeThreadCulture = true;
        Assert.Equal(FormatCulturePolicy.FollowLanguage, CultureManager.FormatCulturePolicy);
    }

    [Fact]
    public void SetCultures_by_name_keeps_the_en_US_backend_as_before()
    {
        CultureManager.FormatCulturePolicy = FormatCulturePolicy.FollowLanguage;

        CultureManager.SetCultures("da-DK");

        Assert.Equal(FormatCulturePolicy.Fixed, CultureManager.FormatCulturePolicy);
        Assert.Equal("en-US", CultureInfo.CurrentCulture.Name);
        Assert.Equal("da-DK", CultureInfo.CurrentUICulture.Name);
    }

    [Fact]
    public void SetCultures_by_name_keeps_a_regional_format_chosen_before_it()
    {
        var regional = RequireRegionalCulture();

        CultureManager.FormatCulturePolicy = FormatCulturePolicy.Regional;
        CultureManager.SetCultures(PickLanguageOtherThan(regional).Name);

        Assert.Equal(FormatCulturePolicy.Regional, CultureManager.FormatCulturePolicy);
        Assert.Equal(regional.Name, CultureInfo.CurrentCulture.Name);
    }

    [Fact]
    public async Task Atc_texts_read_in_another_async_flow_are_in_the_language_the_app_shows()
    {
        var resourcesFollow = CultureManager.ResourcesFollowUiCulture;
        CultureManager.ResourcesFollowUiCulture = true;

        try
        {
            CultureManager.UiCulture = new CultureInfo("en-US");

            // .NET keeps a culture set in an async method in that method's flow ...
            await Task.Run(() => CultureManager.UiCulture = new CultureInfo("da-DK"), TestContext.Current.CancellationToken);
            CultureInfo.CurrentUICulture = new CultureInfo("en-US");

            // ... so this flow still reads English, but Atc's own texts are in the app's language.
            Assert.Equal("en-US", CultureInfo.CurrentUICulture.Name);
            Assert.Equal("Ja", Atc.Wpf.Resources.Word.Yes);
            Assert.Equal("Nej", Atc.Wpf.Resources.Word.No);
        }
        finally
        {
            CultureManager.ResourcesFollowUiCulture = resourcesFollow;
        }
    }

    private static CultureInfo RequireRegionalCulture()
    {
        var regional = CultureManager.RegionalCulture;
        if (regional.Name.Length == 0)
        {
            Assert.Skip("Windows does not tell its regional format here.");
        }

        return regional;
    }

    private static CultureInfo PickLanguageOtherThan(CultureInfo regional)
        => new(string.Equals(regional.Name, "da-DK", StringComparison.OrdinalIgnoreCase) ? "de-DE" : "da-DK");
}