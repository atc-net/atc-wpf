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
    private const string LightTheme = "Light";
    private const string DarkTheme = "Dark";
    private const string DefaultAccent = "Blue";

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
    /// Gets the look a sample app is forced to start in by an environment variable: <c>Classic</c> or <c>Fluent</c>,
    /// in any case, around blanks.
    /// </summary>
    /// <param name="variableName">The name of the environment variable, or <see langword="null"/> for none.</param>
    /// <param name="getEnvironmentVariable">Reads an environment variable.</param>
    /// <param name="warn">Told why a value that is set is ignored.</param>
    /// <returns>
    /// The look; <see langword="null"/> when there is no variable name, the variable is not set or blank, or its value
    /// is another (then with a warning).
    /// </returns>
    public static AtcLook? ForcedLook(
        string? variableName,
        Func<string, string?> getEnvironmentVariable,
        Action<string> warn)
    {
        ArgumentNullException.ThrowIfNull(getEnvironmentVariable);
        ArgumentNullException.ThrowIfNull(warn);

        var value = ReadVariable(variableName, getEnvironmentVariable);
        if (value is null)
        {
            return null;
        }

        foreach (var look in (AtcLook[])[AtcLook.Classic, AtcLook.Fluent])
        {
            if (string.Equals(value, look.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                return look;
            }
        }

        warn($"The environment variable {variableName} is '{value}', not Classic or Fluent; the sample app starts in its own look.");
        return null;
    }

    /// <summary>
    /// Gets the base theme a sample app is forced to start in by an environment variable: <c>Light</c> or
    /// <c>Dark</c>, in any case, around blanks.
    /// </summary>
    /// <param name="variableName">The name of the environment variable, or <see langword="null"/> for none.</param>
    /// <param name="getEnvironmentVariable">Reads an environment variable.</param>
    /// <param name="warn">Told why a value that is set is ignored.</param>
    /// <returns>
    /// <c>Light</c> or <c>Dark</c>; <see langword="null"/> when there is no variable name, the variable is not set or
    /// blank, or its value is another (then with a warning).
    /// </returns>
    public static string? ForcedTheme(
        string? variableName,
        Func<string, string?> getEnvironmentVariable,
        Action<string> warn)
    {
        ArgumentNullException.ThrowIfNull(getEnvironmentVariable);
        ArgumentNullException.ThrowIfNull(warn);

        var value = ReadVariable(variableName, getEnvironmentVariable);
        if (value is null)
        {
            return null;
        }

        foreach (var theme in (string[])[LightTheme, DarkTheme])
        {
            if (string.Equals(value, theme, StringComparison.OrdinalIgnoreCase))
            {
                return theme;
            }
        }

        warn($"The environment variable {variableName} is '{value}', not Light or Dark; the sample app starts in its own theme.");
        return null;
    }

    /// <summary>
    /// Gets the theme and accent a sample app starts in: <paramref name="theme"/> as it is, or with a
    /// <paramref name="forcedTheme"/> that base theme with the accent of <paramref name="theme"/>
    /// (<c>Light.Steel</c> forced to <c>Dark</c> is <c>Dark.Steel</c>), in <c>Blue</c> when it has none.
    /// </summary>
    /// <param name="theme">The theme and accent the app would start in, e.g. <c>Dark.Blue</c>; may be <see langword="null"/>.</param>
    /// <param name="forcedTheme">The forced base theme (<see cref="ForcedTheme"/>), or <see langword="null"/>.</param>
    /// <returns>The theme and accent.</returns>
    public static string? StartupTheme(
        string? theme,
        string? forcedTheme)
    {
        if (string.IsNullOrEmpty(forcedTheme))
        {
            return theme;
        }

        var dot = theme?.IndexOf('.', StringComparison.Ordinal) ?? -1;
        var accent = dot >= 0 && dot < theme!.Length - 1
            ? theme[(dot + 1)..]
            : DefaultAccent;

        return forcedTheme + "." + accent;
    }

    private static string? ReadVariable(
        string? variableName,
        Func<string, string?> getEnvironmentVariable)
    {
        if (string.IsNullOrEmpty(variableName))
        {
            return null;
        }

        var value = getEnvironmentVariable(variableName)?.Trim();
        return string.IsNullOrEmpty(value)
            ? null
            : value;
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