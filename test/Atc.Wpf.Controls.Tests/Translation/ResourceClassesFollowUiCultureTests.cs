namespace Atc.Wpf.Controls.Tests.Translation;

/// <summary>
/// Every resource class of Atc.Wpf, Theming, Controls, Forms and Components follows CultureManager.UiCulture from the
/// moment its package loads, so a text read in code (a dialog's buttons) is in the language the app shows.
/// </summary>
[Collection(nameof(UiCultureTestGroup))]
public sealed class ResourceClassesFollowUiCultureTests
{
    private const System.Reflection.BindingFlags AnyStatic =
        System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;

    [Fact]
    public void Every_resource_class_of_the_packages_follows_the_UI_culture()
        => AssertEveryResourceClassFollows(
            typeof(Atc.Wpf.Resources.Word).Assembly,
            typeof(Atc.Wpf.Theming.Resources.Miscellaneous).Assembly,
            typeof(Atc.Wpf.Controls.Resources.Miscellaneous).Assembly,
            typeof(Atc.Wpf.Forms.Resources.Miscellaneous).Assembly,
            typeof(Atc.Wpf.Components.Resources.Miscellaneous).Assembly);

    [StaFact]
    public void A_question_made_in_another_async_flow_has_its_buttons_in_the_language_the_app_shows()
    {
        var uiCulture = Atc.Wpf.Translation.CultureManager.UiCulture;
        var threadUiCulture = CultureInfo.CurrentUICulture;
        var resourcesFollowUiCulture = Atc.Wpf.Translation.CultureManager.ResourcesFollowUiCulture;
        Atc.Wpf.Translation.CultureManager.ResourcesFollowUiCulture = true;

        try
        {
            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("en-US");

            // .NET keeps a culture set in an async method in that method's flow, so this flow still reads English ...
            Task.Run(
                    () => Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK"),
                    TestContext.Current.CancellationToken)
                .Wait(TestContext.Current.CancellationToken);
            CultureInfo.CurrentUICulture = new CultureInfo("en-US");
            Assert.Equal("en-US", CultureInfo.CurrentUICulture.Name);

            // ... but a question made here has the buttons of the language the app shows.
            var settings = Atc.Wpf.Forms.Dialogs.DialogBoxSettings.Create(Atc.Wpf.Forms.Dialogs.DialogBoxType.YesNo);
            Assert.Equal("Ja", settings.AffirmativeButtonText);
            Assert.Equal("Nej", settings.NegativeButtonText);
        }
        finally
        {
            Atc.Wpf.Translation.CultureManager.ResourcesFollowUiCulture = resourcesFollowUiCulture;
            Atc.Wpf.Translation.CultureManager.UiCulture = uiCulture;
            CultureInfo.CurrentUICulture = threadUiCulture;
        }
    }

    private static void AssertEveryResourceClassFollows(
        params System.Reflection.Assembly[] assemblies)
    {
        var types = assemblies
            .SelectMany(x => x.GetTypes())
            .Where(IsResourceClass)
            .ToList();

        foreach (var assembly in assemblies)
        {
            Assert.Contains(types, x => x.Assembly.Equals(assembly));
        }

        // A class that follows gets Culture = null when following is switched off. The stand-in has the language in use,
        // so a text read meanwhile is the same.
        var standIn = new System.Globalization.CultureInfo(System.Globalization.CultureInfo.CurrentUICulture.Name);

        foreach (var type in types)
        {
            GetCultureProperty(type).SetValue(null, standIn);
        }

        var resourcesFollowUiCulture = Atc.Wpf.Translation.CultureManager.ResourcesFollowUiCulture;
        Atc.Wpf.Translation.CultureManager.ResourcesFollowUiCulture = false;

        try
        {
            var notFollowing = types
                .Where(x => GetCultureProperty(x).GetValue(null) is not null)
                .Select(x => x.FullName);

            Assert.Equal(string.Empty, string.Join(", ", notFollowing));
        }
        finally
        {
            Atc.Wpf.Translation.CultureManager.ResourcesFollowUiCulture = resourcesFollowUiCulture;
        }
    }

    private static bool IsResourceClass(Type type)
        => typeof(System.Resources.ResourceManager).Equals(type.GetProperty("ResourceManager", AnyStatic)?.PropertyType) &&
           typeof(System.Globalization.CultureInfo).Equals(type.GetProperty("Culture", AnyStatic)?.PropertyType);

    private static System.Reflection.PropertyInfo GetCultureProperty(Type type)
        => type.GetProperty("Culture", AnyStatic)!;
}