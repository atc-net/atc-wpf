namespace Atc.Wpf.Forms.PropertyEditing;

/// <summary>
/// A control for displaying and editing properties of an object.
/// </summary>
public partial class PropertyGrid
{
    private readonly Factories.PropertyGridEditorFactory editorFactory = new();
    private readonly List<(FrameworkElement Container, List<(PropertyGridItem Item, FrameworkElement Row)> Rows)> shownCategories = [];

    /// <summary>
    /// The rows built so far, by their item: a setting change moves them instead of building their editors again.
    /// </summary>
    private readonly Dictionary<PropertyGridItem, FrameworkElement> builtRows = [];

    /// <summary>
    /// The panels of the nested objects opened so far, by their item, so a new sort order can move their rows.
    /// </summary>
    private readonly Dictionary<PropertyGridItem, Panel> builtChildPanels = [];
    private INotifyPropertyChanged? subscribedObject;
    private bool rebuildPending;

    [DependencyProperty(PropertyChangedCallback = nameof(OnSelectedObjectChanged))]
    private object? selectedObject;

    [DependencyProperty(
        DefaultValue = true,
        PropertyChangedCallback = nameof(OnArrangementChanged))]
    private bool showCategories;

    [DependencyProperty(
        DefaultValue = true,
        PropertyChangedCallback = nameof(OnShowDescriptionsChanged))]
    private bool showDescriptions;

    /// <summary>
    /// Disables every editor. Each editor follows it in place, and a property that is read-only on its own stays
    /// disabled when it is turned off.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool isReadOnly;

    [DependencyProperty(
        DefaultValue = PropertySortMode.Categorized,
        PropertyChangedCallback = nameof(OnArrangementChanged))]
    private PropertySortMode sortMode;

    [DependencyProperty(DefaultValue = "Misc", PropertyChangedCallback = nameof(OnArrangementChanged))]
    private string defaultCategoryName;

    [DependencyProperty(DefaultValue = 3, PropertyChangedCallback = nameof(OnMaxNestedDepthChanged))]
    private int maxNestedDepth;

    /// <summary>
    /// The text to search the properties for: only rows whose display name or property name holds it (any case) are
    /// shown, and categories without such a row are hidden. Empty shows every row.
    /// </summary>
    [DependencyProperty(DefaultValue = "", PropertyChangedCallback = nameof(OnFilterTextChanged))]
    private string filterText;

    /// <summary>
    /// Shows a search box above the properties, bound to <see cref="FilterText"/>.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool showSearchBox;

    /// <summary>
    /// Gets the categories collection.
    /// </summary>
    public ObservableCollection<PropertyGridCategory> Categories { get; } = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="PropertyGrid"/> class.
    /// </summary>
    public PropertyGrid()
    {
        InitializeComponent();

        // An instance handler: the event holds it weakly and calls it on this grid's thread.
        CultureManager.UiCultureChanged += OnUiCultureChanged;
    }

    /// <summary>
    /// Refreshes the property grid from the selected object.
    /// Call this method when properties on the selected object have changed
    /// but the object does not implement INotifyPropertyChanged.
    /// </summary>
    public void Refresh()
    {
        if (SelectedObject is null)
        {
            return;
        }

        foreach (var category in Categories)
        {
            foreach (var item in category.Properties)
            {
                item.RefreshValue();
            }
        }
    }

    /// <summary>
    /// Registers a custom editor for specific types.
    /// </summary>
    /// <param name="editor">The editor to register.</param>
    public void RegisterEditor(Abstractions.IPropertyGridEditor editor)
    {
        editorFactory.RegisterEditor(editor);
    }

    private static void OnSelectedObjectChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var propertyGrid = (PropertyGrid)d;
        propertyGrid.UnsubscribeFromPropertyChanges();
        propertyGrid.BuildPropertyGrid();
        propertyGrid.SubscribeToPropertyChanges();
    }

    private static void OnFilterTextChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((PropertyGrid)d).ApplyFilter();

    /// <summary>
    /// A new sort order, categories shown or not, or another name for the category without one: the rows that are
    /// built are moved into place instead of being built again.
    /// </summary>
    private static void OnArrangementChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((PropertyGrid)d).Rearrange();

    /// <summary>
    /// Another depth changes which nested objects have rows, so the grid is made again, keeping what was opened.
    /// </summary>
    private static void OnMaxNestedDepthChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var propertyGrid = (PropertyGrid)d;
        propertyGrid.BuildPropertyGrid(propertyGrid.GetExpansion());
    }

    private static void OnShowDescriptionsChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var propertyGrid = (PropertyGrid)d;
        propertyGrid.DescriptionPanel.Visibility = (bool)e.NewValue
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    /// <summary>
    /// Makes the grid again in the new language once the switch is over, keeping the filter; a run of switches makes it once.
    /// </summary>
    private void OnUiCultureChanged(
        object? sender,
        UiCultureEventArgs e)
    {
        if (rebuildPending)
        {
            return;
        }

        rebuildPending = true;
        _ = Dispatcher.BeginInvoke(
            System.Windows.Threading.DispatcherPriority.Background,
            () =>
            {
                rebuildPending = false;
                BuildPropertyGrid(GetExpansion());
            });
    }

    /// <summary>
    /// Gets what the user folded and opened: each category by its key and each item by its path of property names.
    /// </summary>
    private Dictionary<string, bool> GetExpansion()
    {
        var expansion = new Dictionary<string, bool>(StringComparer.Ordinal);

        foreach (var category in Categories)
        {
            expansion["category|" + category.Name] = category.IsExpanded;
            AddItemExpansion(category.Properties, "item|", expansion);
        }

        return expansion;

        static void AddItemExpansion(
            IEnumerable<PropertyGridItem> items,
            string parentPath,
            Dictionary<string, bool> expansion)
        {
            foreach (var item in items)
            {
                var path = parentPath + "." + item.PropertyName;
                expansion[path] = item.IsExpanded;
                AddItemExpansion(item.Children, path, expansion);
            }
        }
    }

    /// <summary>
    /// Folds and opens the new categories and items as the user left the old ones.
    /// </summary>
    private static void SetExpansion(
        IEnumerable<PropertyGridCategory> categories,
        IReadOnlyDictionary<string, bool> expansion)
    {
        foreach (var category in categories)
        {
            if (expansion.TryGetValue("category|" + category.Name, out var isCategoryExpanded))
            {
                category.IsExpanded = isCategoryExpanded;
            }

            SetItemExpansion(category.Properties, "item|");
        }

        void SetItemExpansion(
            IEnumerable<PropertyGridItem> items,
            string parentPath)
        {
            foreach (var item in items)
            {
                var path = parentPath + "." + item.PropertyName;
                if (expansion.TryGetValue(path, out var isItemExpanded))
                {
                    item.IsExpanded = isItemExpanded;
                }

                SetItemExpansion(item.Children, path);
            }
        }
    }

    /// <summary>
    /// The grid listens through a weak event manager, so a long-lived selected object (a view model that outlives a
    /// closed dialog) doesn't keep the grid and its editors alive.
    /// </summary>
    private void SubscribeToPropertyChanges()
    {
        if (SelectedObject is INotifyPropertyChanged notifyPropertyChanged)
        {
            subscribedObject = notifyPropertyChanged;
            PropertyChangedEventManager.AddHandler(subscribedObject, OnSelectedObjectPropertyChanged, string.Empty);
        }
    }

    private void UnsubscribeFromPropertyChanges()
    {
        if (subscribedObject is not null)
        {
            PropertyChangedEventManager.RemoveHandler(subscribedObject, OnSelectedObjectPropertyChanged, string.Empty);
            subscribedObject = null;
        }
    }

    private void OnSelectedObjectPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        // A null or empty property name means that every property may have changed.
        if (string.IsNullOrEmpty(e.PropertyName))
        {
            Refresh();
            return;
        }

        // Find and refresh the specific property item
        foreach (var category in Categories)
        {
            var item = category.Properties.FirstOrDefault(p => p.PropertyName == e.PropertyName);
            if (item is not null)
            {
                item.RefreshValue();
                break;
            }
        }
    }

    private void BuildPropertyGrid(
        IReadOnlyDictionary<string, bool>? expansion = null)
    {
        builtRows.Clear();
        builtChildPanels.Clear();

        if (SelectedObject is null)
        {
            ShowCategoriesOf([]);
            return;
        }

        var items = ExtractPropertyItems(SelectedObject, 0);
        var groupedItems = GroupByCategory(items);

        if (expansion is not null)
        {
            SetExpansion(groupedItems, expansion);
        }

        ShowCategoriesOf(groupedItems);
    }

    /// <summary>
    /// Sorts and groups the items shown again, and moves the rows that are built into their new places: their editors
    /// are kept. A category keeps whether it is folded by its key.
    /// </summary>
    private void Rearrange()
    {
        if (SelectedObject is null)
        {
            return;
        }

        var folding = Categories
            .GroupBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(x => x.Key, x => x.First().IsExpanded, StringComparer.OrdinalIgnoreCase);
        var items = SortItems(Categories.SelectMany(x => x.Properties).ToList());
        foreach (var item in items)
        {
            SortChildren(item);
        }

        var groupedItems = GroupByCategory(items);
        foreach (var category in groupedItems)
        {
            if (folding.TryGetValue(category.Name, out var isExpanded))
            {
                category.IsExpanded = isExpanded;
            }
        }

        ShowCategoriesOf(groupedItems);
    }

    /// <summary>
    /// Puts a nested object's items, and the rows of the ones opened so far, in the sort order.
    /// </summary>
    private void SortChildren(PropertyGridItem item)
    {
        if (item.Children.Count == 0)
        {
            return;
        }

        var sorted = SortItems(item.Children.ToList());
        if (!sorted.SequenceEqual(item.Children))
        {
            item.Children.Clear();

            foreach (var child in sorted)
            {
                item.Children.Add(child);
            }
        }

        foreach (var child in sorted)
        {
            SortChildren(child);
        }

        if (builtChildPanels.TryGetValue(item, out var panel))
        {
            panel.Children.Clear();

            foreach (var child in sorted)
            {
                panel.Children.Add(GetRow(child));
            }
        }
    }

    private void ShowCategoriesOf(
        IReadOnlyList<PropertyGridCategory> categories)
    {
        Categories.Clear();
        ContentPanel.Children.Clear();
        shownCategories.Clear();

        foreach (var category in categories)
        {
            Categories.Add(category);
            BuildCategoryUI(category);
        }

        ApplyFilter();
    }

    /// <summary>
    /// Gets the row of an item, built the first time it is asked for and taken out of the panel it was in.
    /// </summary>
    private FrameworkElement GetRow(PropertyGridItem item)
    {
        if (!builtRows.TryGetValue(item, out var row))
        {
            row = BuildPropertyRow(item);
            builtRows[item] = row;
        }

        if (row.Parent is Panel parent)
        {
            parent.Children.Remove(row);
        }

        return row;
    }

    private void ApplyFilter()
    {
        var filter = string.IsNullOrWhiteSpace(FilterText)
            ? string.Empty
            : FilterText.Trim();

        foreach (var (container, rows) in shownCategories)
        {
            var anyRowShown = false;

            foreach (var (item, row) in rows)
            {
                var isMatch = filter.Length == 0 || Matches(item, filter);
                row.Visibility = isMatch ? Visibility.Visible : Visibility.Collapsed;
                anyRowShown |= isMatch;
            }

            container.Visibility = anyRowShown || filter.Length == 0
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        static bool Matches(
            PropertyGridItem item,
            string filter)
            => item.DisplayName.Contains(filter, StringComparison.CurrentCultureIgnoreCase) ||
               item.PropertyName.Contains(filter, StringComparison.OrdinalIgnoreCase) ||
               item.Children.Any(child => Matches(child, filter));
    }

    private void BuildCategoryUI(PropertyGridCategory category)
    {
        var expander = new Expander
        {
            Header = category.DisplayName,
            Margin = new Thickness(0, 0, 0, 5),
            BorderThickness = new Thickness(0, 0, 0, 1),
        };

        // A resource reference (like DynamicResource in XAML) follows theme switches and does not throw
        // when the brush is not defined.
        expander.SetResourceReference(BorderBrushProperty, "AtcApps.Brushes.Gray7");

        // Bound both ways: folded in code or by the user. Not through Expanded and Collapsed, which bubble up from
        // the nested objects' expanders.
        BindIsExpanded(expander, category);

        var propertiesPanel = new StackPanel
        {
            Margin = new Thickness(10, 0, 0, 0),
        };

        var rows = new List<(PropertyGridItem Item, FrameworkElement Row)>();

        foreach (var item in category.Properties)
        {
            var propertyRow = GetRow(item);
            propertiesPanel.Children.Add(propertyRow);
            rows.Add((item, propertyRow));
        }

        if (ShowCategories)
        {
            expander.Content = propertiesPanel;
            ContentPanel.Children.Add(expander);
            shownCategories.Add((expander, rows));
        }
        else
        {
            // Without categories, just add properties directly
            ContentPanel.Children.Add(propertiesPanel);
            shownCategories.Add((propertiesPanel, rows));
        }
    }

    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
    private Grid BuildPropertyRow(PropertyGridItem item)
    {
        var grid = new Grid
        {
            Margin = new Thickness(0, 2, 0, 2),
        };

        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star), MinWidth = 80 });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star), MinWidth = 100 });

        // Label
        var label = new TextBlock
        {
            Text = item.DisplayName,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(5, 2, 5, 2),
            TextTrimming = TextTrimming.CharacterEllipsis,
            ToolTip = !string.IsNullOrEmpty(item.Description) ? item.Description : null,
        };

        Grid.SetColumn(label, 0);
        grid.Children.Add(label);

        // Editor
        var editor = editorFactory.CreateEditorControl(item);
        if (editor is not null)
        {
            editor.Margin = new Thickness(5, 2, 5, 2);
            editor.VerticalAlignment = VerticalAlignment.Center;

            // A screen reader names the editor after its row's label.
            AutomationProperties.SetLabeledBy(editor, label);

            // Hook up focus for description panel
            editor.GotFocus += (_, _) => UpdateDescription(item);

            // The host follows IsReadOnly, and the editor with it: an editor the factory disabled for a read-only
            // property stays disabled when the grid's IsReadOnly is turned off. A nested object's editor only shows
            // its type and opens it, so it is left on.
            var editorHost = new Border { Child = editor };

            if (editorFactory.GetEditor(item) is not Editors.NestedObjectPropertyEditor)
            {
                editorHost.SetBinding(
                    IsEnabledProperty,
                    new Binding(nameof(IsReadOnly))
                    {
                        Source = this,
                        Converter = BoolToInverseBoolValueConverter.Instance,
                    });
            }

            Grid.SetColumn(editorHost, 1);
            grid.Children.Add(editorHost);
        }
        else
        {
            // Fallback: display value as text
            var valueText = new TextBlock
            {
                Text = item.Value?.ToString() ?? Atc.Wpf.Forms.Resources.Miscellaneous.PropertyGridNull,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(5, 2, 5, 2),
                Foreground = SystemColors.GrayTextBrush,
                FontStyle = FontStyles.Italic,
            };
            AutomationProperties.SetLabeledBy(valueText, label);

            Grid.SetColumn(valueText, 1);
            grid.Children.Add(valueText);
        }

        // Build nested children if any
        if (item.HasChildren)
        {
            var outerPanel = new StackPanel();
            outerPanel.Children.Add(grid);

            var nestedExpander = new Expander
            {
                Header = new TextBlock
                {
                    Text = string.Format(CultureInfo.CurrentCulture, Atc.Wpf.Forms.Resources.Miscellaneous.PropertyGridExpand1, item.DisplayName),
                    FontStyle = FontStyles.Italic,
                },
                Margin = new Thickness(20, 0, 0, 0),
            };

            // The rows of a nested object are built when it is first opened: most are never looked at. Opened
            // already (kept through a language switch), the binding below opens it and builds them at once.
            nestedExpander.Expanded += (_, e) =>
            {
                if (ReferenceEquals(e.OriginalSource, nestedExpander) &&
                    nestedExpander.Content is null)
                {
                    nestedExpander.Content = BuildChildRows(item);
                }
            };

            BindIsExpanded(nestedExpander, item);
            outerPanel.Children.Add(nestedExpander);

            return new Grid { Children = { outerPanel } };
        }

        return grid;
    }

    private StackPanel BuildChildRows(PropertyGridItem item)
    {
        var panel = new StackPanel();

        foreach (var child in item.Children)
        {
            panel.Children.Add(GetRow(child));
        }

        builtChildPanels[item] = panel;
        return panel;
    }

    /// <summary>
    /// Binds an expander to the IsExpanded of its category or item, both ways.
    /// </summary>
    private static void BindIsExpanded(
        Expander expander,
        INotifyPropertyChanged source)
        => expander.SetBinding(
            Expander.IsExpandedProperty,
            new Binding(nameof(PropertyGridItem.IsExpanded))
            {
                Source = source,
                Mode = BindingMode.TwoWay,
            });

    private List<PropertyGridItem> ExtractPropertyItems(
        object obj,
        int depth)
    {
        var items = new List<PropertyGridItem>();
        var type = obj.GetType();
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var propertyInfo in properties)
        {
            // Skip non-readable properties and indexers (they need an index to be read)
            if (!propertyInfo.CanRead ||
                propertyInfo.GetIndexParameters().Length > 0)
            {
                continue;
            }

            var attributes = propertyInfo.GetCustomAttributes(inherit: true)
                .OfType<Attribute>()
                .ToList();

            // Check for Browsable(false)
            var browsableAttr = attributes.OfType<BrowsableAttribute>().FirstOrDefault();
            if (browsableAttr is { Browsable: false })
            {
                continue;
            }

            // Check for IgnoreDisplay attribute, and [Display(AutoGenerateField = false)]
            if (propertyInfo.HasIgnoreDisplayAttribute() ||
                ModelDisplay.IsHidden(propertyInfo))
            {
                continue;
            }

            var item = TryCreateItem(propertyInfo, obj, attributes);
            if (item is null)
            {
                continue;
            }

            // Extract nested properties if applicable
            if (ShouldExpandNestedObject(item, depth))
            {
                var nestedValue = item.Value;
                if (nestedValue is not null)
                {
                    var nestedItems = ExtractPropertyItems(nestedValue, depth + 1);
                    foreach (var nestedItem in nestedItems)
                    {
                        item.Children.Add(nestedItem);
                    }
                }
            }

            item.DeclaredIndex = items.Count;
            items.Add(item);
        }

        return SortItems(items);
    }

    /// <summary>
    /// Makes the item for a property, or null when its getter throws (a model that is not ready, a computed value, a
    /// framework object): the property is left out with a trace warning instead of the whole grid.
    /// </summary>
    private static PropertyGridItem? TryCreateItem(
        PropertyInfo propertyInfo,
        object obj,
        IReadOnlyList<Attribute> attributes)
    {
        try
        {
            return new PropertyGridItem(propertyInfo, obj, attributes);
        }
        catch (TargetInvocationException ex)
        {
            Trace.TraceWarning($"PropertyGrid is skipping property whose getter threw: {obj.GetType().Name}.{propertyInfo.Name}: {ex.InnerException?.Message}");
            return null;
        }
    }

    private bool ShouldExpandNestedObject(
        PropertyGridItem item,
        int depth)
    {
        if (depth >= MaxNestedDepth)
        {
            return false;
        }

        var propertyType = item.PropertyType;

        // Skip primitives, enums, and common types
        if (propertyType.IsPrimitive ||
            propertyType.IsEnum ||
            propertyType == typeof(string) ||
            propertyType == typeof(decimal) ||
            propertyType == typeof(DateTime) ||
            propertyType == typeof(DateOnly) ||
            propertyType == typeof(TimeOnly) ||
            propertyType == typeof(TimeSpan) ||
            propertyType == typeof(Guid) ||
            propertyType == typeof(Color) ||
            propertyType == typeof(Thickness) ||
            typeof(Brush).IsAssignableFrom(propertyType) ||
            typeof(FileSystemInfo).IsAssignableFrom(propertyType))
        {
            return false;
        }

        // Skip collections
        if (propertyType.IsArray ||
            (typeof(System.Collections.IEnumerable).IsAssignableFrom(propertyType) &&
             propertyType != typeof(string)))
        {
            return false;
        }

        // Skip nullable value types of the above
        var underlyingType = Nullable.GetUnderlyingType(propertyType);
        if (underlyingType is not null &&
            (underlyingType.IsPrimitive ||
             underlyingType.IsEnum ||
             underlyingType == typeof(decimal) ||
             underlyingType == typeof(DateTime) ||
             underlyingType == typeof(DateOnly) ||
             underlyingType == typeof(TimeOnly) ||
             underlyingType == typeof(TimeSpan) ||
             underlyingType == typeof(Guid)))
        {
            // Create a temporary check with the underlying type
            return false;
        }

        return true;
    }

    private List<PropertyGridItem> SortItems(List<PropertyGridItem> items)
        => SortMode switch
        {
            PropertySortMode.Alphabetical => items.OrderBy(i => i.DisplayName, StringComparer.Ordinal).ThenBy(i => i.DeclaredIndex).ToList(),
            PropertySortMode.NoSort => items.OrderBy(i => i.Order).ThenBy(i => i.DeclaredIndex).ToList(),
            _ => items.OrderBy(i => i.Order).ThenBy(i => i.DisplayName, StringComparer.Ordinal).ThenBy(i => i.DeclaredIndex).ToList(),
        };

    private List<PropertyGridCategory> GroupByCategory(
        List<PropertyGridItem> items)
    {
        var categories = new Dictionary<string, PropertyGridCategory>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in items)
        {
            var categoryName = ShowCategories ? item.CategoryKey : DefaultCategoryName;

            if (!categories.TryGetValue(categoryName, out var category))
            {
                // The category for properties without one is named in the app's language, unless the app names it.
                var isBuiltInCategory = ShowCategories
                    ? !item.HasOwnCategory
                    : ReadLocalValue(DefaultCategoryNameProperty) == DependencyProperty.UnsetValue;
                if (isBuiltInCategory)
                {
                    category = new PropertyGridCategory(categoryName, Atc.Wpf.Forms.Resources.Miscellaneous.PropertyGridMisc);
                }
                else if (ShowCategories && ModelDisplay.GetGroupName(item.PropertyInfo) is not null)
                {
                    // A group name is shown as its text in the app's language, not formatted.
                    category = new PropertyGridCategory(categoryName, item.Category);
                }
                else
                {
                    category = new PropertyGridCategory(categoryName);
                }

                categories[categoryName] = category;
            }

            category.Properties.Add(item);
        }

        return SortMode == PropertySortMode.Categorized
            ? categories.Values.OrderBy(c => c.DisplayName, StringComparer.Create(CultureManager.UiCulture, ignoreCase: false)).ToList()
            : categories.Values.ToList();
    }

    private void UpdateDescription(PropertyGridItem item)
    {
        if (!ShowDescriptions)
        {
            return;
        }

        SelectedPropertyName.Text = item.DisplayName;
        SelectedPropertyDescription.Text = item.Description;
        DescriptionPanel.Visibility = !string.IsNullOrEmpty(item.Description)
            ? Visibility.Visible
            : Visibility.Collapsed;
    }
}