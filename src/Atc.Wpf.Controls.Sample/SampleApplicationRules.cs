namespace Atc.Wpf.Controls.Sample;

/// <summary>
/// The decisions <see cref="SampleApplication"/> makes at start-up, kept apart so they are tested without an
/// application.
/// </summary>
internal static class SampleApplicationRules
{
    private const string PackApplicationPrefix = "pack://application:,,,";
    private const string ThemingFluentStyles = "Atc.Wpf.Theming;component/Styles/Fluent/";
    private const string ThemingClassicControls = "Atc.Wpf.Theming;component/Styles/Controls.xaml";

    /// <summary>
    /// Gets the Atc style dictionaries a sample app needs in the <see cref="AtcLook.Classic"/> look, in the order they
    /// are merged.
    /// </summary>
    public static IReadOnlyList<Uri> StyleDictionaries { get; } = AtcLooks.GetStyleDictionaries(AtcLook.Classic);

    /// <summary>
    /// Gets the Atc style dictionaries a sample app needs in <paramref name="look"/>, in the order they are merged.
    /// </summary>
    /// <param name="look">The look.</param>
    /// <returns>The style dictionaries of the look.</returns>
    public static IReadOnlyList<Uri> StyleDictionariesFor(AtcLook look)
        => AtcLooks.GetStyleDictionaries(look);

    /// <summary>
    /// Determines whether data binding errors are traced: always with a debugger, else when the environment
    /// variable is <c>1</c>.
    /// </summary>
    /// <param name="isDebuggerAttached">Whether a debugger is attached.</param>
    /// <param name="variableName">The name of the environment variable, or <see langword="null"/> for none.</param>
    /// <param name="getEnvironmentVariable">Reads an environment variable.</param>
    /// <returns><see langword="true"/> to trace binding errors.</returns>
    public static bool ShouldTraceBindingErrors(
        bool isDebuggerAttached,
        string? variableName,
        Func<string, string?> getEnvironmentVariable)
    {
        if (isDebuggerAttached)
        {
            return true;
        }

        return !string.IsNullOrEmpty(variableName) &&
               string.Equals(getEnvironmentVariable(variableName), "1", StringComparison.Ordinal);
    }

    /// <summary>
    /// Gets the <see cref="StyleDictionaries"/> not among the merged dictionary sources (compared without the
    /// <c>pack://application:,,,</c> prefix, ignoring case).
    /// </summary>
    /// <param name="mergedSources">The sources of the dictionaries already merged.</param>
    /// <returns>The missing style dictionaries, in merge order.</returns>
    public static IReadOnlyList<Uri> MissingStyleDictionaries(
        IEnumerable<Uri?> mergedSources)
        => MissingStyleDictionaries(mergedSources, AtcLook.Classic);

    /// <summary>
    /// Gets the style dictionaries of <paramref name="look"/> not among the merged dictionary sources (compared
    /// without the <c>pack://application:,,,</c> prefix, ignoring case).
    /// </summary>
    /// <param name="mergedSources">The sources of the dictionaries already merged.</param>
    /// <param name="look">The look.</param>
    /// <returns>The missing style dictionaries, in merge order.</returns>
    public static IReadOnlyList<Uri> MissingStyleDictionaries(
        IEnumerable<Uri?> mergedSources,
        AtcLook look)
    {
        var merged = NormalizeAll(mergedSources);

        return StyleDictionariesFor(look)
            .Where(x => !merged.Contains(Normalize(x)))
            .ToList();
    }

    /// <summary>
    /// Gets the look a sample app starts in: the look of the Atc style dictionaries the app merges itself, so the
    /// other look's dictionaries are never added on top of them; <paramref name="look"/> when it merges none.
    /// </summary>
    /// <remarks>
    /// The packages are asked in merge order (Atc.Wpf.Theming, Atc.Wpf.Controls, Atc.Wpf.Components); the first one
    /// with a dictionary of either look merged decides, the Fluent one first, as it merges the package's Classic
    /// <c>Styles/Controls.xaml</c>. The parts of the Atc.Wpf.Theming dictionary merged one by one count as well: one
    /// under <c>Styles/Fluent</c> as the Fluent look (as <see cref="AtcLooks.GetLook"/> reads it), its
    /// <c>Styles/Controls.xaml</c> as the Classic look.
    /// </remarks>
    /// <param name="mergedSources">The sources of the dictionaries already merged.</param>
    /// <param name="look">The look asked for.</param>
    /// <returns>The look to start in.</returns>
    public static AtcLook LookInUse(
        IEnumerable<Uri?> mergedSources,
        AtcLook look)
    {
        var merged = NormalizeAll(mergedSources);
        var classic = StyleDictionariesFor(AtcLook.Classic);
        var fluent = StyleDictionariesFor(AtcLook.Fluent);

        for (var i = 0; i < fluent.Count; i++)
        {
            var isTheming = i == 0;

            if (merged.Contains(Normalize(fluent[i])) ||
                (isTheming && merged.Any(x => x.StartsWith(ThemingFluentStyles, StringComparison.OrdinalIgnoreCase))))
            {
                return AtcLook.Fluent;
            }

            if (merged.Contains(Normalize(classic[i])) ||
                (isTheming && merged.Contains(ThemingClassicControls)))
            {
                return AtcLook.Classic;
            }
        }

        return look;
    }

    /// <summary>
    /// Merges the Atc style dictionaries of the look a sample app starts in (<see cref="LookInUse"/>) that
    /// <paramref name="resources"/> does not merge yet, in merge order: each one after the Atc style dictionaries
    /// before it that are merged already, else before the app's own dictionaries.
    /// </summary>
    /// <param name="resources">The resources, such as the application's.</param>
    /// <param name="look">The look asked for.</param>
    /// <returns>The look the resources are in.</returns>
    public static AtcLook MergeStyleDictionaries(
        ResourceDictionary resources,
        AtcLook look)
    {
        ArgumentNullException.ThrowIfNull(resources);

        var lookInUse = LookInUse(MergedSources(resources).ToList(), look);
        var insertAt = 0;

        foreach (var source in StyleDictionariesFor(lookInUse))
        {
            var index = IndexOfMerged(resources, source);
            if (index >= 0)
            {
                insertAt = System.Math.Max(insertAt, index + 1);
                continue;
            }

            resources.MergedDictionaries.Insert(insertAt, new ResourceDictionary { Source = source });
            insertAt++;
        }

        return lookInUse;
    }

    /// <summary>
    /// Gets the sources of the dictionaries merged into a resource dictionary, nested ones included.
    /// </summary>
    /// <param name="resources">The resource dictionary.</param>
    /// <returns>The sources; <see langword="null"/> for a dictionary without one.</returns>
    public static IEnumerable<Uri?> MergedSources(ResourceDictionary resources)
    {
        foreach (var dictionary in resources.MergedDictionaries)
        {
            yield return dictionary.Source;

            foreach (var source in MergedSources(dictionary))
            {
                yield return source;
            }
        }
    }

    /// <summary>
    /// Gets the index of the dictionary merged into <paramref name="resources"/> that is <paramref name="source"/> or
    /// merges it at any depth; -1 for none.
    /// </summary>
    private static int IndexOfMerged(
        ResourceDictionary resources,
        Uri source)
    {
        var wanted = Normalize(source);

        for (var i = 0; i < resources.MergedDictionaries.Count; i++)
        {
            var dictionary = resources.MergedDictionaries[i];
            if (NormalizeAll([dictionary.Source]).Contains(wanted) ||
                NormalizeAll(MergedSources(dictionary)).Contains(wanted))
            {
                return i;
            }
        }

        return -1;
    }

    private static HashSet<string> NormalizeAll(IEnumerable<Uri?> sources)
        => sources
            .Where(x => x is not null)
            .Select(x => Normalize(x!))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

    private static string Normalize(Uri source)
    {
        var text = source.OriginalString;
        if (text.StartsWith(PackApplicationPrefix, StringComparison.OrdinalIgnoreCase))
        {
            text = text[PackApplicationPrefix.Length..];
        }

        return text.TrimStart('/');
    }
}