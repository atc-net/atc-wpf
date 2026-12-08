namespace Atc.Wpf.Testing.Xaml;

/// <content>
/// The check that every translation a view names exists.
/// </content>
public static partial class XamlRules
{
    private const string TranslationNamespace = "https://github.com/atc-net/atc-wpf/tree/main/schemas/translations";
    private const string TranslationClrNamespace = "clr-namespace:Atc.Wpf.Translation";

    /// <summary>
    /// Finds the translations a view names that do not exist: a <c>{atcTranslation:Resx ResxName=..., Key=...}</c>
    /// whose key is not in the resx, or whose resx is none of the resources given. Such a view builds and runs, and
    /// shows no translated text.
    /// </summary>
    /// <param name="folders">The folders (or single <c>.xaml</c> files) to check.</param>
    /// <param name="resources">
    /// The resources the views may name, matched by <see cref="ResourceManager.BaseName"/>; for example
    /// <c>[Translations.ResourceManager, Word.ResourceManager]</c>, or every resx of some assemblies with
    /// <see cref="ResxResourceManagers.From"/>.
    /// </param>
    /// <returns>The findings, in file order.</returns>
    /// <remarks>
    /// The extension counts with any prefix mapped to Atc's translation namespace, with named
    /// (<c>ResxName=</c>, <c>Key=</c>) or positional arguments, and as an element. A key counts when the neutral
    /// resources have it.
    /// </remarks>
    public static IReadOnlyList<XamlFinding> FindMissingResxKeys(
        IEnumerable<string> folders,
        IEnumerable<ResourceManager> resources)
    {
        ArgumentNullException.ThrowIfNull(resources);

        var files = XamlFiles.Find(folders);
        var keysByName = new Dictionary<string, Lazy<HashSet<string>>>(StringComparer.Ordinal);

        foreach (var manager in resources)
        {
            keysByName.TryAdd(manager.BaseName, new Lazy<HashSet<string>>(() => KeysOf(manager)));
        }

        var findings = new List<XamlFinding>();

        foreach (var file in files)
        {
            var document = XamlFiles.Load(file, findings);
            if (document is null)
            {
                continue;
            }

            var display = XamlFiles.DisplayPath(file);

            foreach (var reference in ResxReferences(document))
            {
                if (ProblemOf(reference, keysByName) is { } problem)
                {
                    findings.Add(new XamlFinding(display, reference.Line, problem));
                }
            }
        }

        return findings;
    }

    private static string? ProblemOf(
        ResxReference reference,
        Dictionary<string, Lazy<HashSet<string>>> keysByName)
    {
        if (string.IsNullOrEmpty(reference.ResxName))
        {
            return $"{reference.Text} has no ResxName";
        }

        if (string.IsNullOrEmpty(reference.Key))
        {
            return $"{reference.Text} has no Key";
        }

        if (!keysByName.TryGetValue(reference.ResxName, out var keys))
        {
            return $"ResxName={reference.ResxName} is none of the resources given, so Key={reference.Key} has no " +
                   "text; correct the name, or give the check its ResourceManager";
        }

        return keys.Value.Contains(reference.Key)
            ? null
            : $"Key={reference.Key} is not in {reference.ResxName}; add it to the resx, or correct the key";
    }

    private static HashSet<string> KeysOf(ResourceManager manager)
    {
        var set = manager.GetResourceSet(CultureInfo.InvariantCulture, createIfNotExists: true, tryParents: true);
        var keys = new HashSet<string>(StringComparer.Ordinal);

        if (set is null)
        {
            return keys;
        }

        foreach (var entry in set.Cast<DictionaryEntry>())
        {
            if (entry.Key is string key)
            {
                keys.Add(key);
            }
        }

        return keys;
    }

    private static IEnumerable<ResxReference> ResxReferences(XDocument document)
    {
        foreach (var element in XamlFiles.Elements(document))
        {
            if (IsTranslationNamespace(element.Name.Namespace) &&
                element.Name.LocalName is "Resx" or "ResxExtension")
            {
                yield return new ResxReference(
                    $"<{element.Name.LocalName}>",
                    element.Attribute("ResxName")?.Value,
                    element.Attribute("Key")?.Value,
                    XamlFiles.LineOf(element));
            }

            foreach (var attribute in XamlFiles.Attributes(element))
            {
                foreach (Match match in ResxMarkup().Matches(attribute.Value))
                {
                    if (element.GetNamespaceOfPrefix(match.Groups["prefix"].Value) is { } ns &&
                        IsTranslationNamespace(ns))
                    {
                        yield return ParseMarkup(match, XamlFiles.LineOf(attribute));
                    }
                }
            }
        }
    }

    private static ResxReference ParseMarkup(
        Match match,
        int line)
    {
        var named = new Dictionary<string, string>(StringComparer.Ordinal);
        var positional = new List<string>();

        foreach (var argument in match.Groups["args"].Value.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            var equals = argument.IndexOf('=', StringComparison.Ordinal);
            if (equals < 0)
            {
                positional.Add(Unquote(argument));
            }
            else
            {
                named[argument[..equals].Trim()] = Unquote(argument[(equals + 1)..].Trim());
            }
        }

        return new ResxReference(
            match.Value,
            named.GetValueOrDefault("ResxName") ?? positional.ElementAtOrDefault(0),
            named.GetValueOrDefault("Key") ?? positional.ElementAtOrDefault(1),
            line);
    }

    private static string Unquote(string value)
        => value.Length >= 2 && (value[0] == '\'' || value[0] == '"') && value[^1] == value[0]
            ? value[1..^1]
            : value;

    private static bool IsTranslationNamespace(XNamespace ns)
    {
        var name = ns.NamespaceName;
        if (string.Equals(name, TranslationNamespace, StringComparison.Ordinal))
        {
            return true;
        }

        return name.StartsWith(TranslationClrNamespace, StringComparison.Ordinal) &&
               (name.Length == TranslationClrNamespace.Length || name[TranslationClrNamespace.Length] == ';');
    }

    [GeneratedRegex(@"\{\s*(?<prefix>[A-Za-z_][\w.\-]*):Resx(?:Extension)?(?=[\s}])(?<args>[^{}]*)\}", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ResxMarkup();

    private sealed record ResxReference(
        string Text,
        string? ResxName,
        string? Key,
        int Line);
}