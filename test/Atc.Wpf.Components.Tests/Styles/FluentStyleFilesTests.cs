namespace Atc.Wpf.Components.Tests.Styles;

/// <summary>
/// The Fluent files of Atc.Wpf.Components (<c>Styles/Fluent/*.xaml</c>) are merged into its Fluent dictionary
/// (<c>Styles/Fluent.xaml</c>) after its Classic dictionary, hold every key and implicit style of the Classic file they
/// restyle, and keep its template parts, so each of their keys wins over the Classic one.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class FluentStyleFilesTests
{
    private const string PackageRoot = "pack://application:,,,/Atc.Wpf.Components;component/";
    private const string Xaml = "http://schemas.microsoft.com/winfx/2006/xaml";

    /// <summary>
    /// Each restyled surface: its Fluent file in Styles/Fluent and the Classic file it restyles.
    /// </summary>
    private static readonly (string Name, string Classic)[] RestyledSurfaces =
    [
        ("DualListSelector", "Selectors/DualListSelector.xaml"),
        ("Flyout", "Flyouts/Flyout.xaml"),
        ("FlyoutHost", "Flyouts/FlyoutHost.xaml"),
        ("SplashView", "Progressing/SplashView.xaml"),
        ("ToastNotification", "Notifications/ToastNotification.xaml"),
    ];

    /// <summary>
    /// The one exception to "a Fluent file holds every key of its Classic file itself": SplashView.xaml merges its
    /// Classic file and redefines the Card, Side and Minimal looks, so a Classic key it does not redefine (the Hero
    /// look, drawn over a picture with fixed colours that are the same in every theme on purpose) counts as present
    /// when that file's own merges reach it. Every other Fluent file must hold each key of its Classic file itself.
    /// </summary>
    private static readonly string[] FilesThatMergeTheirClassicFile =
    [
        "SplashView",
    ];

    [StaFact]
    public void The_fluent_dictionary_merges_every_fluent_file_after_the_classic_dictionary()
    {
        var sources = PackageDictionary().MergedDictionaries.Select(d => d.Source?.OriginalString ?? string.Empty).ToList();
        var classic = sources.FindIndex(s => s.EndsWith("/Atc.Wpf.Components;component/Styles/Controls.xaml", StringComparison.OrdinalIgnoreCase));
        var lastOfControls = sources.FindLastIndex(s => s.Contains("/Atc.Wpf.Controls;component/", StringComparison.OrdinalIgnoreCase));

        Assert.Equal(0, classic);
        Assert.Equal(
            RestyledSurfaces.Select(x => x.Name).Order(StringComparer.Ordinal),
            FluentFiles().Select(Path.GetFileNameWithoutExtension).Order(StringComparer.Ordinal),
            StringComparer.Ordinal);

        foreach (var (name, _) in RestyledSurfaces)
        {
            var index = sources.IndexOf(PackageRoot + "Styles/Fluent/" + name + ".xaml");
            Assert.True(index > lastOfControls, $"{name}.xaml is not merged after Controls.xaml and the dictionaries of Atc.Wpf.Controls merged again.");
        }
    }

    [StaFact]
    public void Every_key_of_a_classic_file_is_in_its_fluent_file_with_the_same_target()
    {
        var missing = new List<string>();

        foreach (var (name, classic) in RestyledSurfaces)
        {
            var classicKeys = TopLevelEntries(RepositoryRoot.Combine("src/Atc.Wpf.Components/" + classic));
            var fluentKeys = TopLevelEntries(FluentFile(name));
            var fluent = Load("Styles/Fluent/" + name + ".xaml");

            var mergesItsClassicFile = FilesThatMergeTheirClassicFile.Contains(name, StringComparer.Ordinal);

            foreach (var (key, target) in classicKeys)
            {
                if (!fluentKeys.TryGetValue(key, out var fluentTarget))
                {
                    if (!mergesItsClassicFile || !fluent.Contains(key))
                    {
                        missing.Add($"{key} of {classic}: not in {name}.xaml");
                    }
                }
                else if (target.Length > 0 && !string.Equals(target, fluentTarget, StringComparison.Ordinal))
                {
                    missing.Add($"{key} of {classic}: {target} there, {fluentTarget} in {name}.xaml");
                }
            }
        }

        Assert.True(missing.Count == 0, string.Join(Environment.NewLine, missing));
    }

    [StaFact]
    public void Every_template_part_of_a_classic_file_is_in_its_fluent_file()
    {
        var missing = new List<string>();

        foreach (var (name, classic) in RestyledSurfaces)
        {
            var fluentParts = TemplateParts(FluentFile(name));

            var fluentKeys = TopLevelEntries(FluentFile(name));
            var mergesItsClassicFile = FilesThatMergeTheirClassicFile.Contains(name, StringComparer.Ordinal);

            foreach (var (key, parts) in TemplateParts(RepositoryRoot.Combine("src/Atc.Wpf.Components/" + classic)))
            {
                // A key that comes through the Classic file's merge keeps its parts (it is the Classic style).
                if (mergesItsClassicFile && !fluentKeys.ContainsKey(key))
                {
                    continue;
                }

                var fluent = fluentParts.TryGetValue(key, out var found) ? found : [];
                missing.AddRange(parts.Except(fluent, StringComparer.Ordinal).Select(part => $"{part} of {key} ({classic}) is not in {name}.xaml"));
            }
        }

        Assert.True(missing.Count == 0, string.Join(Environment.NewLine, missing));
    }

    [StaFact]
    public void Every_restyled_component_has_its_implicit_style_in_a_fluent_file()
    {
        var fluent = PackageDictionary();
        var types = new[]
        {
            typeof(Flyout),
            typeof(FlyoutPresenter),
            typeof(FlyoutHost),
            typeof(ToastNotification),
            typeof(ToastNotificationArea),
            typeof(DualListSelector),
            typeof(SplashView),
        };

        var classic = types
            .Select(type => (Type: type, Source: Owner(fluent, type)?.Source?.OriginalString))
            .Where(x => x.Source?.Contains("/Styles/Fluent/", StringComparison.OrdinalIgnoreCase) != true)
            .Select(x => $"{x.Type.Name}: {x.Source ?? "nothing"}")
            .ToList();

        Assert.True(classic.Count == 0, "Implicit styles not in a Fluent file: " + string.Join(", ", classic));
    }

    [StaFact]
    public void Every_key_of_a_fluent_file_resolves_to_that_file_with_every_fluent_dictionary_merged()
    {
        using var host = OffScreenHost.Show(
            new Border(),
            new OffScreenHostOptions
            {
                Look = AtcLook.Fluent,
                IncludeAtcStyles = false,
                ExtraResources = AtcLooks.GetStyleDictionaries(AtcLook.Fluent),
            });
        var package = PackageDictionary();
        var wrong = new List<string>();

        foreach (var (name, _) in RestyledSurfaces)
        {
            var own = Load("Styles/Fluent/" + name + ".xaml");

            foreach (var key in own.Keys)
            {
                var file = "/Styles/Fluent/" + name + ".xaml";
                var inPackage = Owner(package, key)?.Source?.OriginalString;
                var owner = Owner(host.Window.Resources, key);
                var source = owner?.Source?.OriginalString;

                if (inPackage?.EndsWith(file, StringComparison.OrdinalIgnoreCase) != true)
                {
                    wrong.Add($"{Name(key)} of {name}.xaml resolves to {inPackage ?? "nothing"} in Styles/Fluent.xaml");
                }
                else if (source?.EndsWith(file, StringComparison.OrdinalIgnoreCase) != true)
                {
                    wrong.Add($"{Name(key)} of {name}.xaml resolves to {source ?? "nothing"} with every Fluent dictionary merged");
                }
                else if (!IsFoundIn(host, owner!, key))
                {
                    wrong.Add($"{Name(key)} of {name}.xaml is found by the window in another dictionary than {source}");
                }
            }
        }

        Assert.True(wrong.Count == 0, string.Join(Environment.NewLine, wrong));
    }

    /// <summary>
    /// Whether the window finds the resource <paramref name="key"/> of <paramref name="owner"/>: the same object, or
    /// for a resource that is made anew for each use (<c>x:Shared="False"</c>), one of the same type.
    /// </summary>
    private static bool IsFoundIn(
        OffScreenHost host,
        ResourceDictionary owner,
        object key)
    {
        var value = owner[key];
        var found = host.Window.FindResource(key);

        return ReferenceEquals(value, owner[key])
            ? ReferenceEquals(found, value)
            : found?.GetType() == value?.GetType();
    }

    private static ResourceDictionary PackageDictionary()
        => Load("Styles/Fluent.xaml");

    private static ResourceDictionary Load(string path)
        => new()
        {
            Source = new Uri(PackageRoot + path, UriKind.Absolute),
        };

    private static string[] FluentFiles()
    {
        var folder = RepositoryRoot.Combine("src/Atc.Wpf.Components/Styles/Fluent");
        return Directory.Exists(folder)
            ? Directory.GetFiles(folder, "*.xaml")
            : [];
    }

    private static string FluentFile(string name)
        => RepositoryRoot.Combine("src/Atc.Wpf.Components/Styles/Fluent/" + name + ".xaml");

    /// <summary>
    /// The resources of a dictionary file, read as text: each key (an implicit style by its target type) and what it
    /// is for (the element and its target or data type; empty for a resource without one).
    /// </summary>
    private static Dictionary<string, string> TopLevelEntries(string path)
    {
        var entries = new Dictionary<string, string>(StringComparer.Ordinal);

        if (!File.Exists(path))
        {
            return entries;
        }

        foreach (var element in System.Xml.Linq.XDocument.Load(path).Root!.Elements())
        {
            if (element.Name.LocalName.Contains('.', StringComparison.Ordinal))
            {
                continue;
            }

            var target = (string?)element.Attribute("TargetType") ?? (string?)element.Attribute("DataType") ?? string.Empty;
            var key = (string?)element.Attribute(System.Xml.Linq.XName.Get("Key", Xaml)) ?? "{implicit " + target + "}";

            // A style or a template is for its target; another resource (a glyph, a selector) only has to be there.
            entries[key] = target.Length == 0 ? string.Empty : element.Name.LocalName + " " + target;
        }

        return entries;
    }

    /// <summary>
    /// The template parts (<c>PART_*</c> names) under each resource of a dictionary file, read as text.
    /// </summary>
    private static Dictionary<string, string[]> TemplateParts(string path)
    {
        var parts = new Dictionary<string, string[]>(StringComparer.Ordinal);

        if (!File.Exists(path))
        {
            return parts;
        }

        var name = System.Xml.Linq.XName.Get("Name", Xaml);

        foreach (var element in System.Xml.Linq.XDocument.Load(path).Root!.Elements())
        {
            var target = (string?)element.Attribute("TargetType") ?? string.Empty;
            var key = (string?)element.Attribute(System.Xml.Linq.XName.Get("Key", Xaml)) ?? "{implicit " + target + "}";
            parts[key] = element
                .Descendants()
                .Select(x => (string?)x.Attribute(name))
                .OfType<string>()
                .Where(x => x.StartsWith("PART_", StringComparison.Ordinal))
                .Distinct(StringComparer.Ordinal)
                .ToArray();
        }

        return parts;
    }

    /// <summary>
    /// The dictionary a lookup of <paramref name="key"/> in <paramref name="dictionary"/> finds it in, in WPF's order:
    /// its own keys, then its merged dictionaries from the last to the first.
    /// </summary>
    private static ResourceDictionary? Owner(
        ResourceDictionary dictionary,
        object key)
    {
        if (dictionary.Keys.Cast<object>().Any(k => Equals(k, key)))
        {
            return dictionary;
        }

        for (var i = dictionary.MergedDictionaries.Count - 1; i >= 0; i--)
        {
            var owner = Owner(dictionary.MergedDictionaries[i], key);
            if (owner is not null)
            {
                return owner;
            }
        }

        return null;
    }

    private static string Name(object key)
        => key is Type type ? "{x:Type " + type.Name + "}" : key.ToString() ?? string.Empty;
}