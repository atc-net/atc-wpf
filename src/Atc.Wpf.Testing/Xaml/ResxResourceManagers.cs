namespace Atc.Wpf.Testing.Xaml;

/// <summary>
/// The resources of assemblies, for <see cref="XamlRules.FindMissingResxKeys"/>.
/// </summary>
public static class ResxResourceManagers
{
    /// <summary>
    /// Makes a <see cref="ResourceManager"/> for every resx embedded in the assemblies (the compiled XAML of WPF
    /// assemblies, <c>*.g.resources</c>, left out).
    /// </summary>
    /// <param name="assemblies">The assemblies, such as <c>typeof(Translations).Assembly</c>.</param>
    /// <returns>One resource manager per resx, named by its base name (<c>MyApp.Resources.Translations</c>).</returns>
    public static IReadOnlyList<ResourceManager> From(
        params Assembly[] assemblies)
    {
        ArgumentNullException.ThrowIfNull(assemblies);

        const string extension = ".resources";
        var managers = new List<ResourceManager>();

        foreach (var assembly in assemblies.Distinct())
        {
            if (assembly is null)
            {
                throw new ArgumentException("An assembly is null.", nameof(assemblies));
            }

            foreach (var name in assembly.GetManifestResourceNames().Order(StringComparer.Ordinal))
            {
                if (name.EndsWith(extension, StringComparison.Ordinal) &&
                    !name.EndsWith(".g" + extension, StringComparison.Ordinal))
                {
                    managers.Add(new ResourceManager(name[..^extension.Length], assembly));
                }
            }
        }

        return managers;
    }
}