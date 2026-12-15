namespace Atc.Wpf.Components.Toolboxes;

/// <summary>
/// One tab of a <see cref="Toolbox"/>: an icon and a title on the tab, and a list of items to drag out, grouped by
/// <see cref="IToolboxItem.GroupName"/> when any item has one and filtered by what is typed in the toolbox's filter. A
/// tab can also sort its items into categories, shown as a row under its title: choosing one lists only its items.
/// </summary>
/// <remarks>
/// <see cref="Items"/> can change after the tab is made: the categories offered and the grouping follow.
/// </remarks>
public sealed class ToolboxTab : ViewModelBase
{
    /// <summary>
    /// The key of the choice that lists every category: the first in the row, and the default.
    /// </summary>
    public const string AllCategoryKey = "All";

    private readonly Func<IToolboxItem, string, bool> matches;
    private readonly Func<IToolboxItem, string?>? categoryOf;
    private readonly IReadOnlyList<ToolboxCategory> givenCategories;
    private string filter = string.Empty;
    private string selectedCategoryKey = AllCategoryKey;
    private IReadOnlyList<ToolboxCategory> categories = [];
    private IReadOnlyList<ToolboxCategory> categoryChoices = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolboxTab"/> class.
    /// </summary>
    /// <param name="key">The tab's key, also in its automation id (<c>ToolboxTab_{key}</c>).</param>
    /// <param name="title">The tab's title: its tooltip and UI Automation name, and the heading over its list.</param>
    /// <param name="icon">The tab's icon: a line drawing in a 24 × 24 box, as the built-in icon sets (<c>Atc.Wpf.Controls.Icons</c>) have them.</param>
    /// <param name="items">The items, in the order they are listed (within their group).</param>
    /// <param name="matches">Whether an item matches what is typed (never called with empty text); by default its title or automation id contains the text, ignoring case.</param>
    /// <param name="categories">The categories, in the order they are shown; only those with items are offered, and none when fewer than two are.</param>
    /// <param name="categoryOf">The key of an item's category, or <see langword="null"/> for none; needed with <paramref name="categories"/>.</param>
    public ToolboxTab(
        string key,
        string title,
        Geometry icon,
        IEnumerable<IToolboxItem> items,
        Func<IToolboxItem, string, bool>? matches = null,
        IEnumerable<ToolboxCategory>? categories = null,
        Func<IToolboxItem, string?>? categoryOf = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(title);
        ArgumentNullException.ThrowIfNull(icon);
        ArgumentNullException.ThrowIfNull(items);

        if (categories is not null && categoryOf is null)
        {
            throw new ArgumentNullException(nameof(categoryOf), "A tab with categories needs to know each item's category.");
        }

        Key = key;
        Title = title;
        Icon = icon;
        this.matches = matches ?? MatchesTitle;
        this.categoryOf = categoryOf;
        givenCategories = categories?.ToList() ?? [];
        Items = new ObservableCollection<IToolboxItem>(items);
        ItemsView = new ListCollectionView(Items) { Filter = x => x is IToolboxItem item && Matches(item) };

        UpdateGrouping();
        UpdateCategories();
        Items.CollectionChanged += OnItemsChanged;
        CultureManager.UiCultureChanged += OnUiCultureChanged;
    }

    /// <summary>
    /// Gets the tab's key.
    /// </summary>
    public string Key { get; }

    /// <summary>
    /// Gets the tab's title.
    /// </summary>
    public string Title { get; }

    /// <summary>
    /// Gets the tab's icon.
    /// </summary>
    public Geometry Icon { get; }

    /// <summary>
    /// Gets the automation id of the tab.
    /// </summary>
    public string AutomationId
        => "ToolboxTab_" + Key;

    /// <summary>
    /// Gets all the items.
    /// </summary>
    public ObservableCollection<IToolboxItem> Items { get; }

    /// <summary>
    /// Gets the items as listed: grouped, and filtered by the text and the category.
    /// </summary>
    public ListCollectionView ItemsView { get; }

    /// <summary>
    /// Gets the categories offered: those with items, in their order, without the "All" choice; empty when fewer than
    /// two have items.
    /// </summary>
    public IReadOnlyList<ToolboxCategory> Categories
        => categories;

    /// <summary>
    /// Gets the choices of the category row: "All" (<see cref="AllCategoryKey"/>, in the app's language) and then
    /// <see cref="Categories"/>; empty when the tab offers no categories.
    /// </summary>
    public IReadOnlyList<ToolboxCategory> CategoryChoices
        => categoryChoices;

    /// <summary>
    /// Gets a value indicating whether the tab offers categories, and shows their row.
    /// </summary>
    public bool HasCategories
        => categories.Count > 0;

    /// <summary>
    /// Gets or sets the key of the category listed, or <see cref="AllCategoryKey"/> for every item. A key the tab does
    /// not offer means all.
    /// </summary>
    public string SelectedCategoryKey
    {
        get => selectedCategoryKey;
        set
        {
            if (value is null || !IsOffered(value))
            {
                value = AllCategoryKey;
            }

            if (string.Equals(value, selectedCategoryKey, StringComparison.Ordinal))
            {
                return;
            }

            selectedCategoryKey = value;
            RaisePropertyChanged();
            Refresh();
        }
    }

    /// <summary>
    /// Gets how many items the filter and the category let through.
    /// </summary>
    public int ShownCount
        => ItemsView.Count;

    /// <summary>
    /// Filters the list by what is typed; the toolbox's view model does it for every tab.
    /// </summary>
    /// <param name="text">The text; empty or white space shows every item.</param>
    public void ApplyFilter(string? text)
    {
        text = text?.Trim() ?? string.Empty;

        if (string.Equals(text, filter, StringComparison.Ordinal))
        {
            return;
        }

        filter = text;
        Refresh();
    }

    private static bool MatchesTitle(
        IToolboxItem item,
        string text)
        => item.Title.Contains(text, StringComparison.CurrentCultureIgnoreCase) ||
           item.AutomationId.Contains(text, StringComparison.OrdinalIgnoreCase);

    private static ToolboxCategory AllChoice()
        => new(AllCategoryKey, Word.All);

    private static List<ToolboxCategory> ChoicesOf(
        IReadOnlyList<ToolboxCategory> offered)
    {
        var choices = new List<ToolboxCategory>(offered.Count + 1) { AllChoice() };
        choices.AddRange(offered);
        return choices;
    }

    private bool IsOffered(string key)
        => string.Equals(key, AllCategoryKey, StringComparison.Ordinal) ||
           categories.Any(x => string.Equals(x.Key, key, StringComparison.Ordinal));

    private bool Matches(IToolboxItem item)
        => InSelectedCategory(item) &&
           (filter.Length == 0 || matches(item, filter));

    private bool InSelectedCategory(IToolboxItem item)
        => string.Equals(selectedCategoryKey, AllCategoryKey, StringComparison.Ordinal) ||
           string.Equals(categoryOf?.Invoke(item), selectedCategoryKey, StringComparison.Ordinal);

    private void OnItemsChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        UpdateGrouping();
        UpdateCategories();
        RaisePropertyChanged(nameof(ShownCount));
    }

    /// <summary>
    /// The "All" choice is made again in the new language; the chosen category stays.
    /// </summary>
    private void OnUiCultureChanged(
        object? sender,
        UiCultureEventArgs e)
    {
        if (categories.Count == 0)
        {
            return;
        }

        categoryChoices = ChoicesOf(categories);
        RaisePropertyChanged(nameof(CategoryChoices));
    }

    private void UpdateGrouping()
    {
        var grouped = Items.Any(x => x.GroupName is not null);

        if (grouped == ItemsView.GroupDescriptions.Count > 0)
        {
            return;
        }

        if (grouped)
        {
            ItemsView.GroupDescriptions.Add(new PropertyGroupDescription(nameof(IToolboxItem.GroupName)));
        }
        else
        {
            ItemsView.GroupDescriptions.Clear();
        }
    }

    private void UpdateCategories()
    {
        var offered = OfferedCategories();

        if (offered.Select(x => x.Key).SequenceEqual(categories.Select(x => x.Key), StringComparer.Ordinal))
        {
            return;
        }

        categories = offered;
        categoryChoices = offered.Count == 0 ? [] : ChoicesOf(offered);
        RaisePropertyChanged(nameof(Categories));
        RaisePropertyChanged(nameof(CategoryChoices));
        RaisePropertyChanged(nameof(HasCategories));

        if (!IsOffered(selectedCategoryKey))
        {
            SelectedCategoryKey = AllCategoryKey;
        }
    }

    private List<ToolboxCategory> OfferedCategories()
    {
        if (categoryOf is null || givenCategories.Count == 0)
        {
            return [];
        }

        var used = Items
            .Select(categoryOf)
            .OfType<string>()
            .ToHashSet(StringComparer.Ordinal);
        var offered = givenCategories
            .Where(x => used.Contains(x.Key))
            .ToList();

        return offered.Count >= 2 ? offered : [];
    }

    private void Refresh()
    {
        ItemsView.Refresh();
        RaisePropertyChanged(nameof(ShownCount));
    }
}