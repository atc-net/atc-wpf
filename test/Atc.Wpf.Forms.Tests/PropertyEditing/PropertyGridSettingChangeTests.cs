namespace Atc.Wpf.Forms.Tests.PropertyEditing;

/// <summary>
/// A setting changed on a shown PropertyGrid keeps its rows and editors (read-only, sort order, categories), the rows
/// of a nested object are built when it is opened, and every setting takes effect also after the object is shown.
/// </summary>
[Collection(nameof(FormatCultureTestGroup))]
public sealed class PropertyGridSettingChangeTests : IDisposable
{
    private readonly CultureInfo originalUiCulture = CultureManager.UiCulture;

    public PropertyGridSettingChangeTests()
        => CultureManager.UiCulture = CultureInfo.GetCultureInfo("en-US");

    public void Dispose()
    {
        CultureManager.UiCulture = originalUiCulture;
        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
    }

    [StaFact]
    public void A_nested_object_builds_its_rows_when_it_is_opened()
    {
        var sut = new PropertyGrid { SelectedObject = new Rack() };
        Assert.False(Editors(sut).ContainsKey("TCP port"));

        Item(sut, nameof(Rack.Device)).IsExpanded = true;

        Assert.True(Editors(sut).ContainsKey("TCP port"));
    }

    [StaFact]
    public void A_nested_object_left_open_shows_its_rows_after_a_language_switch()
    {
        var sut = new PropertyGrid { SelectedObject = new Rack() };
        Item(sut, nameof(Rack.Device)).IsExpanded = true;

        CultureManager.UiCulture = CultureInfo.GetCultureInfo("da-DK");
        DispatcherPump.Idle();

        Assert.True(Item(sut, nameof(Rack.Device)).IsExpanded);
        Assert.True(Editors(sut).ContainsKey("TCP port"));
    }

    [StaFact]
    public void Changing_IsReadOnly_keeps_the_editors_and_disables_them()
    {
        var sut = new PropertyGrid { SelectedObject = new Device() };
        var before = Editors(sut);

        sut.IsReadOnly = true;

        var readOnly = Editors(sut);
        Assert.Equal(before.Keys, readOnly.Keys, StringComparer.Ordinal);
        Assert.All(before, x => Assert.Same(x.Value, readOnly[x.Key]));
        Assert.All(readOnly.Values, x => Assert.False(x.IsEnabled));

        sut.IsReadOnly = false;

        Assert.All(before, x => Assert.Same(x.Value, Editors(sut)[x.Key]));
        Assert.True(before["Name"].IsEnabled);
    }

    [StaFact]
    public void Turning_IsReadOnly_off_leaves_a_read_only_property_disabled()
    {
        var sut = new PropertyGrid { SelectedObject = new Switches(), IsReadOnly = true };

        sut.IsReadOnly = false;

        var editors = Editors(sut);
        Assert.False(editors["Is locked"].IsEnabled);
        Assert.True(editors["Is active"].IsEnabled);
    }

    [StaFact]
    public void The_rows_of_a_nested_object_opened_in_a_read_only_grid_are_disabled()
    {
        var sut = new PropertyGrid { SelectedObject = new Rack(), IsReadOnly = true };

        Item(sut, nameof(Rack.Device)).IsExpanded = true;

        Assert.False(Editors(sut)["TCP port"].IsEnabled);
    }

    /// <summary>
    /// A nested object's editor shows its type and opens it: looking, not editing, so a read-only grid leaves it on.
    /// </summary>
    [StaFact]
    public void A_nested_object_can_be_opened_from_its_editor_in_a_read_only_grid()
    {
        var sut = new PropertyGrid { SelectedObject = new Rack(), IsReadOnly = true };

        var typeExpander = FindDescendants<Expander>(sut).Single(x => x.Header is TextBlock { Text: nameof(Device) });

        Assert.True(typeExpander.IsEnabled);
    }

    [StaFact]
    public void Changing_SortMode_keeps_the_items_and_editors_in_the_new_order()
    {
        var sut = new PropertyGrid { SelectedObject = new Ordered() };
        var items = AllItems(sut).ToList();
        var before = Editors(sut);
        Assert.Equal(["Bravo", "Alpha", "Charlie"], before.Keys, StringComparer.Ordinal);

        sut.SortMode = PropertySortMode.Alphabetical;

        var after = Editors(sut);
        Assert.Equal(["Alpha", "Bravo", "Charlie"], after.Keys, StringComparer.Ordinal);
        Assert.All(before, x => Assert.Same(x.Value, after[x.Key]));
        Assert.Equal(items.OrderBy(x => x.DisplayName, StringComparer.Ordinal), AllItems(sut));
    }

    [StaFact]
    public void Changing_SortMode_orders_the_rows_of_an_open_nested_object()
    {
        var sut = new PropertyGrid { SelectedObject = new Shelf() };
        Item(sut, nameof(Shelf.Box)).IsExpanded = true;

        sut.SortMode = PropertySortMode.Alphabetical;

        Assert.Equal(["Box", "Alpha", "Bravo", "Charlie"], Editors(sut).Keys, StringComparer.Ordinal);
    }

    /// <summary>
    /// NoSort is the declared order: back to it from another sort order, the rows are in that order again, also in
    /// an open nested object, and so are the categories.
    /// </summary>
    [StaFact]
    public void Back_to_NoSort_shows_the_declared_order_again()
    {
        var sut = new PropertyGrid { SelectedObject = new Crate(), SortMode = PropertySortMode.NoSort };
        Item(sut, nameof(Crate.Box)).IsExpanded = true;
        var declared = Editors(sut).Keys.ToList();
        var categories = sut.Categories.Select(x => x.DisplayName).ToList();
        Assert.Equal(["Zulu", "Charlie", "Alpha", "Bravo", "Box", "Yankee", "Xray", "Whiskey"], declared, StringComparer.Ordinal);

        sut.SortMode = PropertySortMode.Alphabetical;
        sut.SortMode = PropertySortMode.NoSort;

        Assert.Equal(declared, Editors(sut).Keys, StringComparer.Ordinal);
        Assert.Equal(categories, sut.Categories.Select(x => x.DisplayName), StringComparer.Ordinal);
    }

    [StaFact]
    public void Changing_ShowCategories_keeps_the_editors()
    {
        var sut = new PropertyGrid { SelectedObject = new Device() };
        var before = Editors(sut);

        sut.ShowCategories = false;

        Assert.Single(sut.Categories);
        Assert.All(before, x => Assert.Same(x.Value, Editors(sut)[x.Key]));

        sut.ShowCategories = true;

        Assert.Equal(["Connection", "Identity", "Misc"], sut.Categories.Select(x => x.DisplayName), StringComparer.Ordinal);
        Assert.All(before, x => Assert.Same(x.Value, Editors(sut)[x.Key]));
    }

    [StaFact]
    public void Changing_DefaultCategoryName_after_the_object_is_shown_renames_the_category()
    {
        var sut = new PropertyGrid { SelectedObject = new Device(), ShowCategories = false };

        sut.DefaultCategoryName = "Everything";

        Assert.Equal("Everything", Assert.Single(sut.Categories).DisplayName);
    }

    [StaFact]
    public void Changing_MaxNestedDepth_after_the_object_is_shown_takes_effect()
    {
        var sut = new PropertyGrid { SelectedObject = new Rack() };
        Assert.True(Item(sut, nameof(Rack.Device)).HasChildren);

        sut.MaxNestedDepth = 0;

        Assert.False(Item(sut, nameof(Rack.Device)).HasChildren);
    }

    [StaFact]
    public void A_category_folded_in_code_folds_its_expander()
    {
        var sut = new PropertyGrid { SelectedObject = new Device() };
        var category = sut.Categories.Single(x => x.DisplayName == "Identity");

        category.IsExpanded = false;

        Assert.False(FindDescendants<Expander>(sut).Single(x => Equals(x.Header, "Identity")).IsExpanded);
    }

    /// <summary>
    /// Expanded and Collapsed bubble: folding a nested object must not mark the category around it as folded.
    /// </summary>
    [StaFact]
    public void Folding_a_nested_object_leaves_its_category_open()
    {
        var sut = new PropertyGrid { SelectedObject = new Rack() };
        var nestedExpander = FindDescendants<Expander>(sut).Single(x => x.Header is TextBlock { Text: "Device (expand)" });
        nestedExpander.IsExpanded = true;

        nestedExpander.IsExpanded = false;

        Assert.False(Item(sut, nameof(Rack.Device)).IsExpanded);
        Assert.True(Assert.Single(sut.Categories).IsExpanded);
    }

    private static IEnumerable<PropertyGridItem> AllItems(PropertyGrid grid)
        => grid.Categories.SelectMany(c => c.Properties);

    private static PropertyGridItem Item(
        PropertyGrid grid,
        string propertyName)
        => AllItems(grid).Single(i => i.PropertyName == propertyName);

    /// <summary>
    /// The editors in the grid by their row's label, in the order they are shown.
    /// </summary>
    private static OrderedDictionary<string, FrameworkElement> Editors(
        PropertyGrid grid)
    {
        var editors = new OrderedDictionary<string, FrameworkElement>(StringComparer.Ordinal);

        foreach (var element in FindDescendants<FrameworkElement>(grid))
        {
            if (System.Windows.Automation.AutomationProperties.GetLabeledBy(element) is TextBlock label)
            {
                editors.Add(label.Text, element);
            }
        }

        return editors;
    }

    private static IEnumerable<T> FindDescendants<T>(DependencyObject root)
        where T : DependencyObject
    {
        foreach (var child in LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>())
        {
            if (child is T match)
            {
                yield return match;
            }

            foreach (var descendant in FindDescendants<T>(child))
            {
                yield return descendant;
            }
        }
    }

    private sealed class Device
    {
        [Category("Identity")]
        public string Name { get; set; } = string.Empty;

        [Category("Connection")]
        [DisplayName("TCP port")]
        public int Port { get; set; }

        public string Notes { get; set; } = string.Empty;
    }

    private sealed class Rack
    {
        public Device Device { get; set; } = new();
    }

    private sealed class Switches
    {
        [DisplayName("Is locked")]
        [ReadOnly(true)]
        public bool IsLocked { get; set; }

        [DisplayName("Is active")]
        public bool IsActive { get; set; }
    }

    private sealed class Ordered
    {
        [Display(Order = 2)]
        public string Alpha { get; set; } = string.Empty;

        [Display(Order = 1)]
        public string Bravo { get; set; } = string.Empty;

        public string Charlie { get; set; } = string.Empty;
    }

    private sealed class Shelf
    {
        public Ordered Box { get; set; } = new();
    }

    private sealed class Crate
    {
        [Category("Zeta")]
        public string Zulu { get; set; } = string.Empty;

        public string Charlie { get; set; } = string.Empty;

        public string Alpha { get; set; } = string.Empty;

        public string Bravo { get; set; } = string.Empty;

        public Unordered Box { get; set; } = new();
    }

    private sealed class Unordered
    {
        public string Yankee { get; set; } = string.Empty;

        public string Xray { get; set; } = string.Empty;

        public string Whiskey { get; set; } = string.Empty;
    }
}