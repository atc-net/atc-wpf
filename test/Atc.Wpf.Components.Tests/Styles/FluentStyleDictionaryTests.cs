namespace Atc.Wpf.Components.Tests.Styles;

/// <summary>
/// The Fluent dictionary of Atc.Wpf.Components (<c>Styles/Fluent.xaml</c>) has every key and implicit style of its Classic
/// dictionary (<c>Styles/Controls.xaml</c>), each for the same type, so an app gets every control's style in either
/// look.
/// </summary>
public sealed class FluentStyleDictionaryTests
{
    private const string PackageStyles = "pack://application:,,,/Atc.Wpf.Components;component/Styles/";

    [StaFact]
    public void The_fluent_dictionary_has_every_key_of_the_classic_dictionary()
    {
        using var classic = Show(AtcLook.Classic);
        using var fluent = Show(AtcLook.Fluent);

        var classicKeys = AllKeys(PackageDictionary(classic, AtcLook.Classic));
        var fluentKeys = AllKeys(PackageDictionary(fluent, AtcLook.Fluent));

        Assert.NotEmpty(classicKeys.OfType<Type>());
        var missing = classicKeys.Where(key => !fluentKeys.Contains(key)).Select(Name).ToList();
        Assert.True(missing.Count == 0, "Missing in the Fluent dictionary: " + string.Join(", ", missing));
    }

    [StaFact]
    public void Every_resource_of_the_classic_dictionary_has_the_same_type_in_the_fluent_dictionary()
    {
        using var classic = Show(AtcLook.Classic);
        using var fluent = Show(AtcLook.Fluent);

        var otherTypes = AllKeys(PackageDictionary(classic, AtcLook.Classic))
            .Select(key => (Key: key, Classic: Describe(classic, key), Fluent: Describe(fluent, key)))
            .Where(x => !string.Equals(x.Classic, x.Fluent, StringComparison.Ordinal) && !NeedsApplicationResources(x.Classic, x.Fluent))
            .Select(x => $"{Name(x.Key)}: {x.Classic} in Classic, {x.Fluent} in Fluent")
            .ToList();

        Assert.True(otherTypes.Count == 0, "Another type in the Fluent dictionary: " + string.Join(", ", otherTypes));
    }

    /// <summary>
    /// Shows an empty view with the dictionaries an app of <paramref name="look"/> merges, in their order.
    /// </summary>
    private static OffScreenHost Show(AtcLook look)
        => OffScreenHost.Show(
            new Border(),
            new OffScreenHostOptions
            {
                IncludeAtcStyles = false,
                ExtraResources = [
                    AtcLooks.GetThemingDictionary(look),
                    new Uri("pack://application:,,,/Atc.Wpf.Controls;component/Styles/" + (look == AtcLook.Fluent ? "Fluent.xaml" : "Controls.xaml"), UriKind.Absolute),
                    PackageUri(look),
                ],
            });

    private static Uri PackageUri(AtcLook look)
        => new(PackageStyles + (look == AtcLook.Fluent ? "Fluent.xaml" : "Controls.xaml"), UriKind.Absolute);

    private static ResourceDictionary PackageDictionary(
        OffScreenHost host,
        AtcLook look)
        => host.Window.Resources.MergedDictionaries.Single(dictionary => PackageUri(look).Equals(dictionary.Source));

    /// <summary>
    /// Every key in <paramref name="resources"/> and the dictionaries merged into it.
    /// </summary>
    private static HashSet<object> AllKeys(ResourceDictionary resources)
    {
        var keys = new HashSet<object>();
        Collect(resources);
        return keys;

        void Collect(ResourceDictionary dictionary)
        {
            foreach (var key in dictionary.Keys)
            {
                keys.Add(key);
            }

            foreach (var merged in dictionary.MergedDictionaries)
            {
                Collect(merged);
            }
        }
    }

    /// <summary>
    /// The type of the resource <paramref name="key"/> finds in the window of <paramref name="host"/> (a style's target
    /// type), or the exception its lookup gives.
    /// </summary>
    /// <remarks>
    /// A static resource in a merged dictionary finds a key of another dictionary in the application's resources, not
    /// in a window's, so a few resources fail in a test window; they fail in both looks alike.
    /// </remarks>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "An exception is a result to compare.")]
    private static string Describe(
        OffScreenHost host,
        object key)
    {
        try
        {
            var resource = host.Window.TryFindResource(key);
            var type = resource is Style style ? style.TargetType : resource?.GetType();
            return type?.FullName ?? "nothing";
        }
        catch (Exception ex)
        {
            return "an exception: " + (ex.InnerException ?? ex).Message;
        }
    }

    /// <summary>
    /// A Classic resource that fails in a test window for a key of another dictionary (see <see cref="Describe"/>)
    /// can't be compared; its Fluent one, written to need no other dictionary, must then resolve.
    /// </summary>
    private static bool NeedsApplicationResources(
        string classic,
        string fluent)
        => classic.StartsWith("an exception: Cannot find resource named", StringComparison.Ordinal) &&
           !fluent.StartsWith("an exception", StringComparison.Ordinal) &&
           !string.Equals(fluent, "nothing", StringComparison.Ordinal);

    private static string Name(object key)
        => key is Type type ? "{x:Type " + type.Name + "}" : key.ToString() ?? string.Empty;
}