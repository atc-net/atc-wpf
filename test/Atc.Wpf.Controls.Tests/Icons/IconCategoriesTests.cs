namespace Atc.Wpf.Controls.Tests.Icons;

/// <summary>
/// The built-in icons, one class per category (<see cref="ActionIcons"/>, <see cref="NavigationIcons"/>, …): every icon
/// is frozen, draws something inside its 24 × 24 box and has one name only; and the icon labels
/// (<c>Atc.Wpf.Controls.Resources.IconLabels</c>, keys <c>{Category}{Key}</c>) are there in English, Danish and German.
/// </summary>
public sealed class IconCategoriesTests
{
    private static readonly string[] Categories =
        [
            "Action", "Navigation", "Media", "Status", "Object", "View", "Text", "Connectivity", "Weather", "File", "Communication", "People", "Data", "Transport",
            "Activity", "Animal", "Finance", "Food", "Hardware", "Health", "Home", "ModelTrain", "Nature", "Place", "Science", "Security", "Shape", "Symbol", "Tool",
            "Development", "Design", "Photography", "Shopping", "Gesture", "System",
        ];

    [Fact]
    public void ThereIsAClassPerCategory_EachWithIcons()
    {
        var types = BuiltInIcons.CategoryTypes();

        Assert.Equal(Categories.Select(x => x + "Icons").Order(StringComparer.Ordinal), types.Select(x => x.Name).Order(StringComparer.Ordinal));
        Assert.All(types, t => Assert.Contains(BuiltInIcons.All(), x => string.Equals(x.Category, t.Name, StringComparison.Ordinal)));
    }

    [Fact]
    public void EveryIcon_IsFrozenAndDrawsSomethingInsideItsBox_SoAnyNumberOfControlsShareIt()
    {
        var box = new Rect(0, 0, 24, 24);

        Assert.All(BuiltInIcons.All(), x => Assert.True(x.Icon.IsFrozen, $"{x.Category}.{x.Name}"));
        Assert.All(BuiltInIcons.All(), x => Assert.False(x.Icon.Bounds.IsEmpty, $"{x.Category}.{x.Name}"));
        Assert.All(BuiltInIcons.All(), x => Assert.True(box.Contains(x.Icon.Bounds), $"{x.Category}.{x.Name}: {x.Icon.Bounds}"));
    }

    [Fact]
    public void EveryDrawing_HasOneNameOnly()
    {
        var duplicates = BuiltInIcons.All()
            .GroupBy(x => x.Icon)
            .Where(g => g.Count() > 1)
            .Select(g => string.Join(" = ", g.Select(x => $"{x.Category}.{x.Name}")))
            .ToList();

        Assert.True(duplicates.Count == 0, string.Join(Environment.NewLine, duplicates));
    }

    [Fact]
    public void EveryBrush_IsFrozen()
    {
        var brushes = typeof(IconBrushes)
            .GetProperties(BindingFlags.Public | BindingFlags.Static)
            .Select(p => (p.Name, Brush: (Brush)p.GetValue(obj: null)!))
            .ToList();

        Assert.NotEmpty(brushes);
        Assert.All(brushes, x => Assert.True(x.Brush.IsFrozen, x.Name));
    }

    [Fact]
    public void EveryLabelKey_StartsWithItsCategory_AndIsTranslated()
    {
        var manager = Atc.Wpf.Controls.Resources.IconLabels.ResourceManager;
        var english = Entries(manager, CultureInfo.InvariantCulture);

        Assert.NotEmpty(english);
        Assert.All(english.Keys, key => Assert.Contains(Categories, c => key.StartsWith(c, StringComparison.Ordinal) && key.Length > c.Length && char.IsUpper(key[c.Length])));

        foreach (var cultureName in new[] { "da-DK", "de-DE" })
        {
            var translated = Entries(manager, new CultureInfo(cultureName));
            Assert.Equal(english.Keys.Order(StringComparer.Ordinal), translated.Keys.Order(StringComparer.Ordinal));
            Assert.All(translated, x => Assert.False(string.IsNullOrWhiteSpace(x.Value), $"{cultureName} {x.Key}"));
        }
    }

    private static Dictionary<string, string> Entries(
        System.Resources.ResourceManager manager,
        CultureInfo culture)
        => manager
            .GetResourceSet(culture, createIfNotExists: true, tryParents: false)!
            .Cast<System.Collections.DictionaryEntry>()
            .ToDictionary(x => (string)x.Key, x => (string)x.Value!, StringComparer.Ordinal);
}