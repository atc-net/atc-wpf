namespace Atc.Wpf.AppVersion.Tests;

/// <summary>
/// Every resource class of the package follows CultureManager.UiCulture from the moment the package loads, so a
/// text read in code is in the language the app shows.
/// </summary>
public sealed class ResourceClassesFollowUiCultureTests
{
    private const System.Reflection.BindingFlags AnyStatic =
        System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;

    [Fact]
    public void Every_resource_class_follows_the_UI_culture()
        => AssertEveryResourceClassFollows(typeof(Atc.Wpf.AppVersion.Resources.Miscellaneous).Assembly);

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