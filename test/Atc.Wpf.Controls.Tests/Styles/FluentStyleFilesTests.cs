namespace Atc.Wpf.Controls.Tests.Styles;

/// <summary>
/// The Fluent files of Atc.Wpf.Controls (<c>Styles/Fluent/*.xaml</c>) are merged into its Fluent dictionary
/// (<c>Styles/Fluent.xaml</c>) after its Classic dictionary, so each of their keys wins over the Classic one.
/// </summary>
public sealed class FluentStyleFilesTests
{
    private const string PackageStyles = "pack://application:,,,/Atc.Wpf.Controls;component/Styles/";

    private static readonly string[] RestyledControls =
    [
        "Alert",
        "Badge",
        "Breadcrumb",
        "BusyOverlay",
        "Card",
        "CardSelector",
        "Carousel",
        "Chip",
        "Divider",
        "DockPanelPro",
        "EmptyStateMessage",
        "GroupBoxExpander",
        "IconButton",
        "IconToggleButton",
        "ImageButton",
        "NavigationView",
        "NumericBox",
        "Overlay",
        "Popover",
        "RangeSlider",
        "Segmented",
        "SkeletonElement",
        "SplitButton",
        "Stepper",
        "Timeline",
        "ToggleSwitch",
    ];

    [StaFact]
    public void The_fluent_dictionary_merges_every_fluent_file_after_the_classic_dictionary()
    {
        var fluent = PackageDictionary();
        var sources = fluent.MergedDictionaries.Select(d => d.Source?.OriginalString ?? string.Empty).ToList();
        var classic = sources.FindIndex(s => s.EndsWith("/Styles/Controls.xaml", StringComparison.OrdinalIgnoreCase));
        var files = FluentFiles();

        Assert.Equal(0, classic);
        Assert.Equal(RestyledControls, files.Select(System.IO.Path.GetFileNameWithoutExtension).Order(StringComparer.Ordinal), StringComparer.Ordinal);

        foreach (var name in files.Select(System.IO.Path.GetFileName))
        {
            Assert.Contains(PackageStyles + "Fluent/" + name, sources, StringComparer.Ordinal);
        }
    }

    [StaFact]
    public void Every_key_of_a_fluent_file_resolves_to_that_file()
    {
        var fluent = PackageDictionary();
        var wrong = new List<string>();

        foreach (var name in FluentFiles().Select(System.IO.Path.GetFileName))
        {
            var own = new ResourceDictionary
            {
                Source = new Uri(PackageStyles + "Fluent/" + name, UriKind.Absolute),
            };

            foreach (var key in own.Keys)
            {
                var source = Owner(fluent, key)?.Source?.OriginalString;
                if (source?.EndsWith("/Styles/Fluent/" + name, StringComparison.OrdinalIgnoreCase) != true)
                {
                    wrong.Add($"{Name(key)} of {name} resolves to {source ?? "nothing"}");
                }
            }
        }

        Assert.True(wrong.Count == 0, string.Join(Environment.NewLine, wrong));
    }

    [StaFact]
    public void Every_key_of_a_fluent_file_resolves_to_that_file_with_every_fluent_dictionary_merged()
    {
        // An app's Fluent look is the dictionaries of AtcLooks in their order. A later dictionary that merges a Classic
        // file of Atc.Wpf.Controls again, for its own controls, must not hide the Fluent keys of that file.
        using var host = OffScreenHost.Show(
            new Border(),
            new OffScreenHostOptions
            {
                Look = AtcLook.Fluent,
                IncludeAtcStyles = false,
                ExtraResources = AtcLooks.GetStyleDictionaries(AtcLook.Fluent),
            });
        var wrong = new List<string>();

        foreach (var name in FluentFiles().Select(System.IO.Path.GetFileName))
        {
            var own = new ResourceDictionary
            {
                Source = new Uri(PackageStyles + "Fluent/" + name, UriKind.Absolute),
            };

            foreach (var key in own.Keys)
            {
                var owner = Owner(host.Window.Resources, key);
                var source = owner?.Source?.OriginalString;
                if (source?.EndsWith("/Styles/Fluent/" + name, StringComparison.OrdinalIgnoreCase) != true)
                {
                    wrong.Add($"{Name(key)} of {name} resolves to {source ?? (owner is null ? "nothing" : "a dictionary without a source")}");
                }
                else if (!ReferenceEquals(host.Window.FindResource(key), owner![key]))
                {
                    wrong.Add($"{Name(key)} of {name} is found by the window in another dictionary than {source}");
                }
            }
        }

        Assert.NotEmpty(FluentFiles());
        Assert.True(wrong.Count == 0, string.Join(Environment.NewLine, wrong));
    }

    [StaFact]
    public void Every_restyled_control_has_its_implicit_style_in_its_fluent_file()
    {
        var fluent = PackageDictionary();
        var types = new[]
        {
            typeof(IconButton),
            typeof(IconToggleButton),
            typeof(ImageButton),
            typeof(NumericBox),
            typeof(IntegerBox),
            typeof(DecimalBox),
            typeof(CurrencyBox),
            typeof(RangeSlider),
            typeof(SplitButton),
            typeof(ToggleSwitch),
            typeof(Alert),
            typeof(Badge),
            typeof(Breadcrumb),
            typeof(BreadcrumbItem),
            typeof(Card),
            typeof(Carousel),
            typeof(Chip),
            typeof(Divider),
            typeof(EmptyStateMessage),
            typeof(Popover),
            typeof(Segmented),
            typeof(SegmentedItem),
            typeof(Stepper),
            typeof(StepperItem),
            typeof(Timeline),
            typeof(TimelineItem),
            typeof(NavigationView),
            typeof(NavigationViewItem),
            typeof(GroupBoxExpander),
            typeof(CardSelector),
            typeof(CardSelectorItem),
            typeof(DockPanelPro),
            typeof(DockRegion),
            typeof(DockPane),
            typeof(BusyOverlay),
            typeof(SkeletonElement),
            typeof(Overlay),
        };

        var classic = types
            .Select(type => (Type: type, Source: Owner(fluent, type)?.Source?.OriginalString))
            .Where(x => x.Source?.Contains("/Styles/Fluent/", StringComparison.OrdinalIgnoreCase) != true)
            .Select(x => $"{x.Type.Name}: {x.Source ?? "nothing"}")
            .ToList();

        Assert.True(classic.Count == 0, "Implicit styles not in a Fluent file: " + string.Join(", ", classic));
    }

    private static ResourceDictionary PackageDictionary()
        => new()
        {
            Source = new Uri(PackageStyles + "Fluent.xaml", UriKind.Absolute),
        };

    private static string[] FluentFiles()
    {
        var folder = RepositoryRoot.Combine("src/Atc.Wpf.Controls/Styles/Fluent");
        return System.IO.Directory.Exists(folder)
            ? System.IO.Directory.GetFiles(folder, "*.xaml")
            : [];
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