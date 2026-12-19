namespace Atc.Wpf.Controls.Navigation;

/// <summary>
/// An application shell with a collapsible navigation pane and a content area.
/// </summary>
/// <remarks>
/// Set <see cref="NavigationService"/> to let the view drive and follow an <see cref="INavigationService"/>:
/// invoking an item with a <see cref="NavigationViewItem.TargetViewModelType"/> navigates to it, the
/// current ViewModel is shown as <see cref="Content"/> (map it to a view with a DataTemplate), navigation
/// from elsewhere selects the matching item, and a navigation blocked by an <see cref="INavigationGuard"/>
/// keeps the previous selection.
/// The Up and Down arrows move the focus between the items (Home and End to the first and the last), and in the
/// compact pane an item without a tooltip of its own shows its text as one.
/// An item's <see cref="NavigationViewItem.MenuItems"/> are shown under it, indented, while it is expanded and the
/// pane is open; Right opens an item and goes to its first child item, Left closes it or goes to its parent.
/// </remarks>
[ContentProperty(nameof(MenuItems))]
[DefaultStyleKey]
public partial class NavigationView : Control
{
    private static readonly DependencyPropertyKey DisplayModePropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(DisplayMode),
        typeof(NavigationViewDisplayMode),
        typeof(NavigationView),
        new PropertyMetadata(NavigationViewDisplayMode.Expanded, OnDisplayModeChanged));

    /// <summary>
    /// Identifies the <see cref="DisplayMode"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty DisplayModeProperty = DisplayModePropertyKey.DependencyProperty;

    /// <summary>
    /// The items (at any depth) this view listens to, so a Reset (Clear) can still unhook the removed ones.
    /// </summary>
    private readonly HashSet<NavigationViewItem> subscribedItems = [];

    /// <summary>
    /// The items of MenuItems and FooterMenuItems with their child items, each after its parent.
    /// </summary>
    private readonly List<NavigationViewItem> menuTree = [];
    private readonly List<NavigationViewItem> footerTree = [];

    [TemplatePartField("PART_MenuItemsHost")]
    private Panel? menuItemsHost;

    [TemplatePartField("PART_FooterMenuItemsHost")]
    private Panel? footerMenuItemsHost;

    [TemplatePartField("PART_BackButton")]
    private ButtonBase? backButton;

    [TemplatePartField("PART_HeaderBackButton")]
    private ButtonBase? headerBackButton;

    [TemplatePartField("PART_PaneToggleButton")]
    private ButtonBase? paneToggleButton;

    [TemplatePartField("PART_HeaderPaneToggleButton")]
    private ButtonBase? headerPaneToggleButton;

    [TemplatePartField("PART_LightDismissLayer")]
    private FrameworkElement? lightDismissLayer;

    [TemplatePartField("PART_SearchBox")]
    private TextBox? searchBox;

    [TemplatePartField("PART_SearchButton")]
    private ButtonBase? searchButton;

    private bool isSyncingSelection;
    private bool isRevertingSelection;
    private bool isUpdatingItemStates;
    private bool isInvokingSearchMatch;

    /// <summary>
    /// The content shown next to the pane; with a <see cref="NavigationService"/> this is the current ViewModel.
    /// </summary>
    [DependencyProperty]
    private object? content;

    /// <summary>
    /// The template used to display <see cref="Content"/>.
    /// </summary>
    [DependencyProperty]
    private DataTemplate? contentTemplate;

    /// <summary>
    /// The template selector used to display <see cref="Content"/>.
    /// </summary>
    [DependencyProperty]
    private DataTemplateSelector? contentTemplateSelector;

    /// <summary>
    /// The header shown above <see cref="Content"/>, such as the name of the page; nothing is shown while it is null.
    /// </summary>
    [DependencyProperty]
    private object? header;

    /// <summary>
    /// The template used to display <see cref="Header"/>.
    /// </summary>
    [DependencyProperty]
    private DataTemplate? headerTemplate;

    /// <summary>
    /// The title shown at the top of the pane when it is open.
    /// </summary>
    [DependencyProperty]
    private object? paneTitle;

    /// <summary>
    /// The background of the pane.
    /// </summary>
    [DependencyProperty]
    private Brush? paneBackground;

    /// <summary>
    /// How the pane is shown: beside the content (the default), compact or hidden with the pane opening over the
    /// content, or following the width of the view. <see cref="DisplayMode"/> tells how it is shown now.
    /// </summary>
    [DependencyProperty(
        DefaultValue = NavigationViewPaneDisplayMode.Left,
        PropertyChangedCallback = nameof(OnDisplayModeInputChanged))]
    private NavigationViewPaneDisplayMode paneDisplayMode;

    /// <summary>
    /// With <see cref="NavigationViewPaneDisplayMode.Auto"/>, the width from which the pane is compact instead of
    /// hidden.
    /// </summary>
    [DependencyProperty(
        DefaultValue = 641d,
        PropertyChangedCallback = nameof(OnDisplayModeInputChanged))]
    private double compactModeThresholdWidth;

    /// <summary>
    /// With <see cref="NavigationViewPaneDisplayMode.Auto"/>, the width from which the pane is beside the content.
    /// </summary>
    [DependencyProperty(
        DefaultValue = 1008d,
        PropertyChangedCallback = nameof(OnDisplayModeInputChanged))]
    private double expandedModeThresholdWidth;

    /// <summary>
    /// Whether the pane is open (icons and labels) or compact (icons only). In the compact and minimal display modes
    /// the open pane lies over the content, and it closes again when an item is picked, on Escape or on a click
    /// outside it.
    /// </summary>
    [DependencyProperty(
        DefaultValue = true,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnIsPaneOpenChanged))]
    private bool isPaneOpen;

    /// <summary>
    /// The width of the pane when it is open.
    /// </summary>
    [DependencyProperty(DefaultValue = 240d)]
    private double openPaneLength;

    /// <summary>
    /// The width of the pane when it is compact; also the width of the icon column.
    /// </summary>
    [DependencyProperty(DefaultValue = 48d)]
    private double compactPaneLength;

    /// <summary>
    /// Whether a search box is shown at the top of the pane; in the compact pane a search button opens the pane
    /// and puts the focus in it.
    /// </summary>
    [DependencyProperty]
    private bool showSearchBox;

    /// <summary>
    /// The text the items of <see cref="MenuItems"/> are filtered by, ignoring case (two-way). An item is shown when
    /// its text or the text of an item under it holds the search text; the footer items are not filtered. It filters
    /// also when the app shows its own search box instead of <see cref="ShowSearchBox"/>.
    /// </summary>
    [DependencyProperty(
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnSearchTextChanged))]
    private string? searchText;

    /// <summary>
    /// Whether the back button is shown.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool isBackButtonVisible;

    /// <summary>
    /// Whether back navigation is possible. Set by the view from <see cref="NavigationService"/>.
    /// </summary>
    [DependencyProperty]
    private bool isBackEnabled;

    /// <summary>
    /// The selected item, from <see cref="MenuItems"/> or <see cref="FooterMenuItems"/>.
    /// </summary>
    [DependencyProperty(
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnSelectedItemChanged))]
    private NavigationViewItem? selectedItem;

    /// <summary>
    /// The navigation service the view drives and follows.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnNavigationServiceChanged))]
    private INavigationService? navigationService;

    static NavigationView()
    {
        OverrideDefaultStyleKey();
        StyleCheck.Register(typeof(NavigationView));
    }

    /// <summary>Initializes a new instance of the <see cref="NavigationView"/> class.</summary>
    public NavigationView()
    {
        MenuItems.CollectionChanged += OnItemsCollectionChanged;
        FooterMenuItems.CollectionChanged += OnItemsCollectionChanged;
    }

    /// <summary>
    /// Occurs when <see cref="SelectedItem"/> changes.
    /// </summary>
    public event EventHandler<NavigationViewSelectionChangedEventArgs>? SelectionChanged;

    /// <summary>
    /// Occurs when an item is invoked, also when it does not select or navigate.
    /// </summary>
    public event EventHandler<NavigationViewItemInvokedEventArgs>? ItemInvoked;

    /// <summary>
    /// Gets the items shown at the top of the pane.
    /// </summary>
    public ObservableCollection<NavigationViewItem> MenuItems { get; } = [];

    /// <summary>
    /// Gets the items shown at the bottom of the pane, such as Settings.
    /// </summary>
    public ObservableCollection<NavigationViewItem> FooterMenuItems { get; } = [];

    /// <summary>
    /// Gets how the pane is shown now: from <see cref="PaneDisplayMode"/>, and with
    /// <see cref="NavigationViewPaneDisplayMode.Auto"/> from the width of the view. The pane opens when this turns
    /// <see cref="NavigationViewDisplayMode.Expanded"/> and closes when it turns compact or minimal.
    /// </summary>
    public NavigationViewDisplayMode DisplayMode
        => (NavigationViewDisplayMode)GetValue(DisplayModeProperty);

    /// <summary>
    /// The open pane lies over the content: it closes again when an item is picked, on Escape or on a click outside.
    /// </summary>
    private bool IsPaneOverContent
        => IsPaneOpen &&
           DisplayMode != NavigationViewDisplayMode.Expanded;

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        if (backButton is not null)
        {
            backButton.Click -= OnBackButtonClick;
        }

        if (headerBackButton is not null)
        {
            headerBackButton.Click -= OnBackButtonClick;
        }

        if (lightDismissLayer is not null)
        {
            lightDismissLayer.MouseDown -= OnLightDismissLayerMouseDown;
        }

        if (searchButton is not null)
        {
            searchButton.Click -= OnSearchButtonClick;
        }

        base.OnApplyTemplate();

        ResolveTemplateParts();

        if (backButton is not null)
        {
            backButton.Click += OnBackButtonClick;
        }

        if (headerBackButton is not null)
        {
            headerBackButton.Click += OnBackButtonClick;
        }

        if (lightDismissLayer is not null)
        {
            lightDismissLayer.MouseDown += OnLightDismissLayerMouseDown;
        }

        if (searchButton is not null)
        {
            searchButton.Click += OnSearchButtonClick;
        }

        RebuildItemsHosts();
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new NavigationViewAutomationPeer(this);

    /// <inheritdoc />
    /// <remarks>
    /// The arrows are taken on the preview: the pane's scroll viewer would otherwise use them to scroll.
    /// </remarks>
    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnPreviewKeyDown(e);

        if (e.Handled ||
            Keyboard.Modifiers != ModifierKeys.None)
        {
            return;
        }

        if (searchBox is not null &&
            ReferenceEquals(e.OriginalSource, searchBox) &&
            HandleSearchBoxKey(e.Key))
        {
            e.Handled = true;
            return;
        }

        if (e.Key == Key.Escape &&
            IsPaneOverContent)
        {
            ClosePaneOverContent(moveFocusToPaneButton: true);
            e.Handled = true;
            return;
        }

        if (e.OriginalSource is not NavigationViewItem current)
        {
            return;
        }

        e.Handled = MoveFocus(current, e.Key) ||
                    ExpandOrCollapse(current, e.Key);
    }

    /// <summary>
    /// Navigates back through <see cref="NavigationService"/>.
    /// </summary>
    /// <returns>True if the navigation succeeded; otherwise, false.</returns>
    public bool GoBack()
        => NavigationService is { CanGoBack: true } service &&
           service.GoBack();

    /// <inheritdoc />
    /// <remarks>With <see cref="NavigationViewPaneDisplayMode.Auto"/> the width chooses the display mode.</remarks>
    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        ArgumentNullException.ThrowIfNull(sizeInfo);

        base.OnRenderSizeChanged(sizeInfo);

        if (sizeInfo.WidthChanged)
        {
            UpdateDisplayMode();
        }
    }

    private static void OnSearchTextChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((NavigationView)d).UpdateItemStates();

    private static void OnDisplayModeInputChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((NavigationView)d).UpdateDisplayMode();

    /// <summary>
    /// The pane opens beside the content, and closes where it would lie over it; an open overlay closes too when the
    /// view crosses a threshold.
    /// </summary>
    private static void OnDisplayModeChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => d.SetCurrentValue(
            IsPaneOpenProperty,
            (NavigationViewDisplayMode)e.NewValue == NavigationViewDisplayMode.Expanded);

    private static void OnSelectedItemChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((NavigationView)d).OnSelectedItemChanged(
            (NavigationViewItem?)e.OldValue,
            (NavigationViewItem?)e.NewValue);

    private static void OnIsPaneOpenChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var view = (NavigationView)d;
        view.UpdateCompactToolTips();
        view.UpdateItemStates();
    }

    private static void OnNavigationServiceChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var view = (NavigationView)d;

        // Weak subscriptions: a long-lived (e.g. singleton) service must not keep a closed view alive.
        if (e.OldValue is INavigationService oldService)
        {
            WeakEventManager<INavigationService, NavigatedEventArgs>.RemoveHandler(
                oldService,
                nameof(INavigationService.Navigated),
                view.OnNavigated);

            if (oldService is INotifyPropertyChanged oldNotifier)
            {
                PropertyChangedEventManager.RemoveHandler(
                    oldNotifier,
                    view.OnNavigationServicePropertyChanged,
                    nameof(INavigationService.CanGoBack));
            }
        }

        if (e.NewValue is INavigationService newService)
        {
            WeakEventManager<INavigationService, NavigatedEventArgs>.AddHandler(
                newService,
                nameof(INavigationService.Navigated),
                view.OnNavigated);

            // Back can change without a navigation, for example when the history is cleared
            if (newService is INotifyPropertyChanged newNotifier)
            {
                PropertyChangedEventManager.AddHandler(
                    newNotifier,
                    view.OnNavigationServicePropertyChanged,
                    nameof(INavigationService.CanGoBack));
            }
        }

        view.SyncWithNavigationService();
    }

    private void OnSelectedItemChanged(
        NavigationViewItem? oldItem,
        NavigationViewItem? newItem)
    {
        if (isRevertingSelection)
        {
            return;
        }

        if (!isSyncingSelection &&
            newItem?.TargetViewModelType is { } targetViewModelType &&
            NavigationService is { } service &&
            !service.NavigateTo(targetViewModelType, newItem.NavigationParameters))
        {
            // Blocked, for example by a navigation guard: keep the previous selection as if nothing happened.
            isRevertingSelection = true;

            try
            {
                SetCurrentValue(SelectedItemProperty, oldItem);
            }
            finally
            {
                isRevertingSelection = false;
            }

            return;
        }

        foreach (var item in AllItems())
        {
            item.IsSelected = ReferenceEquals(item, newItem);
        }

        UpdateSelectionMark();
        RaiseSelectionAutomationEvents(oldItem, newItem);

        SelectionChanged?.Invoke(
            this,
            new NavigationViewSelectionChangedEventArgs(oldItem, newItem));
    }

    /// <summary>
    /// A screen reader hears the new selection: ElementSelected on the new item, IsSelected changed on both.
    /// </summary>
    private static void RaiseSelectionAutomationEvents(
        NavigationViewItem? oldItem,
        NavigationViewItem? newItem)
    {
        if (newItem is not null &&
            AutomationPeer.ListenerExists(AutomationEvents.SelectionItemPatternOnElementSelected))
        {
            UIElementAutomationPeer
                .CreatePeerForElement(newItem)
                .RaiseAutomationEvent(AutomationEvents.SelectionItemPatternOnElementSelected);
        }

        if (!AutomationPeer.ListenerExists(AutomationEvents.PropertyChanged))
        {
            return;
        }

        if (oldItem is not null)
        {
            UIElementAutomationPeer
                .CreatePeerForElement(oldItem)
                .RaisePropertyChangedEvent(SelectionItemPatternIdentifiers.IsSelectedProperty, oldValue: true, newValue: false);
        }

        if (newItem is not null)
        {
            UIElementAutomationPeer
                .CreatePeerForElement(newItem)
                .RaisePropertyChangedEvent(SelectionItemPatternIdentifiers.IsSelectedProperty, oldValue: false, newValue: true);
        }
    }

    private void OnItemsCollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        // Reconcile against the whole tree instead of trusting OldItems: a Reset (Clear) reports none, and an item
        // taken out takes its child items with it.
        IndexItems();
        var currentItems = new HashSet<NavigationViewItem>(AllItems());

        foreach (var item in subscribedItems.Where(x => !currentItems.Contains(x)).ToList())
        {
            Unhook(item);
            subscribedItems.Remove(item);
        }

        foreach (var item in currentItems.Where(subscribedItems.Add))
        {
            item.Click += OnItemClick;
            item.MenuItems.CollectionChanged += OnItemsCollectionChanged;
            item.IsExpandedChanged += OnItemIsExpandedChanged;
            item.VisibilityChanged += OnItemVisibilityChanged;
        }

        if (SelectedItem is { } selected &&
            !currentItems.Contains(selected))
        {
            selected.IsSelected = false;
            SetSelectedItemWithoutNavigating(null);
        }

        RebuildItemsHosts();
        UpdateItemStates();
        UpdateCompactToolTips();
    }

    private void Unhook(NavigationViewItem item)
    {
        item.Click -= OnItemClick;
        item.MenuItems.CollectionChanged -= OnItemsCollectionChanged;
        item.IsExpandedChanged -= OnItemIsExpandedChanged;
        item.VisibilityChanged -= OnItemVisibilityChanged;

        if (!ReferenceEquals(item.OwnerView, this))
        {
            return;
        }

        item.OwnerView = null;
        item.ParentItem = null;
        item.SetDepth(0);
        item.SetHiddenByView(hidden: false);
        item.SetIsChildSelected(value: false);
    }

    private void OnItemIsExpandedChanged(
        object? sender,
        EventArgs e)
        => UpdateItemStates();

    /// <summary>
    /// The child items of an item the app hides or shows follow it. The view's own changes come back here too: those it
    /// makes while working out the states are left out.
    /// </summary>
    private void OnItemVisibilityChanged(
        object? sender,
        EventArgs e)
    {
        if (!isUpdatingItemStates)
        {
            UpdateItemStates();
        }
    }

    private void OnItemClick(
        object sender,
        RoutedEventArgs e)
    {
        var item = (NavigationViewItem)sender;

        ItemInvoked?.Invoke(
            this,
            new NavigationViewItemInvokedEventArgs(item));

        if (item.HasMenuItems &&
            !isInvokingSearchMatch)
        {
            if (IsPaneOpen)
            {
                item.SetCurrentValue(NavigationViewItem.IsExpandedProperty, !item.IsExpanded);
            }
            else
            {
                // The child items can't be seen in the compact pane: open it with the item expanded.
                SetCurrentValue(IsPaneOpenProperty, value: true);
                item.SetCurrentValue(NavigationViewItem.IsExpandedProperty, value: true);
            }
        }

        if (item.SelectsOnInvoked)
        {
            SetCurrentValue(SelectedItemProperty, item);
        }

        // An item picked in the pane over the content closes it; opening a parent leaves it open to pick a child.
        if (!item.HasMenuItems &&
            IsPaneOverContent)
        {
            ClosePaneOverContent(moveFocusToPaneButton: false);
        }
    }

    private void OnLightDismissLayerMouseDown(
        object sender,
        MouseButtonEventArgs e)
    {
        if (!IsPaneOverContent)
        {
            return;
        }

        ClosePaneOverContent(moveFocusToPaneButton: false);
        e.Handled = true;
    }

    /// <summary>
    /// Escape gives the focus to the button that opens the pane again: in the pane when it is compact, in the header
    /// row when it is hidden.
    /// </summary>
    private void ClosePaneOverContent(bool moveFocusToPaneButton)
    {
        SetCurrentValue(IsPaneOpenProperty, value: false);

        if (!moveFocusToPaneButton)
        {
            return;
        }

        var button = DisplayMode == NavigationViewDisplayMode.Minimal
            ? headerPaneToggleButton
            : paneToggleButton;
        button?.Focus();
    }

    private void UpdateDisplayMode()
    {
        var mode = PaneDisplayMode switch
        {
            NavigationViewPaneDisplayMode.LeftCompact => NavigationViewDisplayMode.Compact,
            NavigationViewPaneDisplayMode.LeftMinimal => NavigationViewDisplayMode.Minimal,
            NavigationViewPaneDisplayMode.Auto => GetDisplayModeForWidth(),
            _ => NavigationViewDisplayMode.Expanded,
        };

        SetValue(DisplayModePropertyKey, mode);
    }

    /// <summary>
    /// Until the view is laid out its width is unknown, and it keeps the mode it has.
    /// </summary>
    private NavigationViewDisplayMode GetDisplayModeForWidth()
    {
        var width = ActualWidth;
        if (width <= 0)
        {
            return DisplayMode;
        }

        if (width >= ExpandedModeThresholdWidth)
        {
            return NavigationViewDisplayMode.Expanded;
        }

        return width >= CompactModeThresholdWidth
            ? NavigationViewDisplayMode.Compact
            : NavigationViewDisplayMode.Minimal;
    }

    private void OnBackButtonClick(
        object sender,
        RoutedEventArgs e)
        => GoBack();

    private void OnNavigated(
        object? sender,
        NavigatedEventArgs e)
        => SyncWithNavigationService();

    private void OnNavigationServicePropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
        => SetCurrentValue(IsBackEnabledProperty, NavigationService?.CanGoBack == true);

    /// <summary>
    /// Shows the service's current ViewModel and selects the item that targets it.
    /// </summary>
    private void SyncWithNavigationService()
    {
        var service = NavigationService;
        SetCurrentValue(IsBackEnabledProperty, service?.CanGoBack == true);

        var currentViewModel = service?.CurrentViewModel;
        if (currentViewModel is null)
        {
            return;
        }

        SetCurrentValue(ContentProperty, currentViewModel);

        var viewModelType = currentViewModel.GetType();
        var match = SelectedItem?.TargetViewModelType == viewModelType
            ? SelectedItem
            : AllItems().FirstOrDefault(x => x.TargetViewModelType == viewModelType);

        if (!ReferenceEquals(match, SelectedItem))
        {
            SetSelectedItemWithoutNavigating(match);
        }
    }

    private void SetSelectedItemWithoutNavigating(NavigationViewItem? item)
    {
        isSyncingSelection = true;

        try
        {
            SetCurrentValue(SelectedItemProperty, item);
        }
        finally
        {
            isSyncingSelection = false;
        }
    }

    /// <summary>
    /// Every item at any depth, each after its parent: the menu, then the footer.
    /// </summary>
    private IEnumerable<NavigationViewItem> AllItems()
        => menuTree.Concat(footerTree);

    /// <summary>
    /// Lists the items depth first and tells each its parent, depth and view. An item listed already (one added under
    /// itself, or twice) is left out the second time, so a cycle can't make the walk endless.
    /// </summary>
    private void IndexItems()
    {
        menuTree.Clear();
        footerTree.Clear();

        var listed = new HashSet<NavigationViewItem>();
        AddToTree(MenuItems, parent: null, depth: 0, menuTree, listed);
        AddToTree(FooterMenuItems, parent: null, depth: 0, footerTree, listed);
    }

    private void AddToTree(
        IEnumerable<NavigationViewItem> items,
        NavigationViewItem? parent,
        int depth,
        List<NavigationViewItem> tree,
        HashSet<NavigationViewItem> listed)
    {
        foreach (var item in items)
        {
            if (!listed.Add(item))
            {
                continue;
            }

            item.OwnerView = this;
            item.ParentItem = parent;
            item.SetDepth(depth);
            tree.Add(item);

            AddToTree(item.MenuItems, item, depth + 1, tree, listed);
        }
    }

    /// <summary>
    /// A child item shows only while every item above it is expanded and the pane is open. While searching, the menu
    /// items show only when they or an item under them match, and a match shows under its parent also when the parent
    /// is not expanded: the search leaves IsExpanded, and the app's binding to it, alone.
    /// The trees list each parent before its child items, so a parent's state is known when its child items get theirs.
    /// </summary>
    private void UpdateItemStates()
    {
        if (isUpdatingItemStates)
        {
            return;
        }

        isUpdatingItemStates = true;

        try
        {
            var searchMatches = FindSearchMatches();

            foreach (var item in menuTree)
            {
                item.SetHiddenByView(IsHiddenByView(item, searchMatches));
            }

            foreach (var item in footerTree)
            {
                item.SetHiddenByView(IsHiddenByView(item, searchMatches: null));
            }

            UpdateSelectionMark();
        }
        finally
        {
            isUpdatingItemStates = false;
        }
    }

    /// <summary>
    /// A parent that isn't shown, whether the app or the view hides it, hides its child items: the panel lists them
    /// beside it, so they can't take that from the visual tree.
    /// </summary>
    private bool IsHiddenByView(
        NavigationViewItem item,
        HashSet<NavigationViewItem>? searchMatches)
    {
        if (searchMatches is not null &&
            !searchMatches.Contains(item))
        {
            return true;
        }

        return item.ParentItem is { } parent &&
               (!IsPaneOpen ||
                parent.Visibility != Visibility.Visible ||
                (searchMatches is null && !parent.IsExpanded));
    }

    /// <summary>
    /// The menu items whose text holds the search text, with every item above them; null while not searching.
    /// </summary>
    private HashSet<NavigationViewItem>? FindSearchMatches()
    {
        var text = SearchText?.Trim();
        if (string.IsNullOrEmpty(text))
        {
            return null;
        }

        var matches = new HashSet<NavigationViewItem>();

        foreach (var item in menuTree.Where(x => IsSearchMatch(x, text)))
        {
            // Stops at an item added already: the items above it are in the set too.
            var current = item;
            while (current is not null &&
                   matches.Add(current))
            {
                current = current.ParentItem;
            }
        }

        return matches;
    }

    /// <summary>
    /// Compared in the language of the UI, which the item texts are written in; the thread's culture follows the format
    /// culture, which may case letters differently (a Turkish format has a dotless i).
    /// </summary>
    private static bool IsSearchMatch(
        NavigationViewItem item,
        string text)
        => item.GetText() is { } itemText &&
           CultureManager.UiCulture.CompareInfo.IndexOf(itemText, text, CompareOptions.IgnoreCase) >= 0;

    /// <summary>
    /// Enter invokes the first match, Down goes to the first item shown, and Escape clears the search; with nothing to
    /// clear, Escape goes on to close the pane over the content.
    /// </summary>
    private bool HandleSearchBoxKey(Key key)
    {
        switch (key)
        {
            case Key.Enter:
                var text = SearchText?.Trim();
                if (string.IsNullOrEmpty(text) ||
                    menuTree.FirstOrDefault(x => x.Visibility == Visibility.Visible &&
                                                 x.IsEnabled &&
                                                 IsSearchMatch(x, text)) is not { } match)
                {
                    return false;
                }

                // A parent invoked from the search is not opened or closed: the search leaves IsExpanded alone.
                isInvokingSearchMatch = true;

                try
                {
                    match.AutomationInvoke();
                }
                finally
                {
                    isInvokingSearchMatch = false;
                }

                return true;

            case Key.Down:
                if (AllItems().FirstOrDefault(CanTakeFocus) is not { } first)
                {
                    return false;
                }

                first.Focus();
                return true;

            case Key.Escape when !string.IsNullOrEmpty(SearchText):
                SetCurrentValue(SearchTextProperty, string.Empty);
                return true;

            default:
                return false;
        }
    }

    private void OnSearchButtonClick(
        object sender,
        RoutedEventArgs e)
    {
        SetCurrentValue(IsPaneOpenProperty, value: true);

        // The box shows once the pane is open; give it the focus when it has been laid out.
        _ = Dispatcher.BeginInvoke(
            DispatcherPriority.Input,
            () => searchBox?.Focus());
    }

    /// <summary>
    /// A selected item that can't be seen has the nearest item above it that can show the selection mark.
    /// </summary>
    private void UpdateSelectionMark()
    {
        var selected = SelectedItem;
        var markHolder = selected;
        while (markHolder is { IsHiddenByView: true })
        {
            markHolder = markHolder.ParentItem;
        }

        foreach (var item in AllItems())
        {
            item.SetIsChildSelected(
                !ReferenceEquals(item, selected) &&
                ReferenceEquals(item, markHolder));
        }
    }

    /// <summary>
    /// Right opens an item with child items, then goes to its first child item; Left closes it, or goes to its parent.
    /// Right to left the two arrows swap. Opening and closing does not select.
    /// </summary>
    private bool ExpandOrCollapse(
        NavigationViewItem current,
        Key key)
    {
        var isRightToLeft = FlowDirection == FlowDirection.RightToLeft;
        var opens = key == (isRightToLeft ? Key.Left : Key.Right);
        var closes = key == (isRightToLeft ? Key.Right : Key.Left);

        if (opens &&
            current.HasMenuItems &&
            IsPaneOpen)
        {
            if (!current.IsExpanded)
            {
                current.SetCurrentValue(NavigationViewItem.IsExpandedProperty, value: true);
                return true;
            }

            current.MenuItems.FirstOrDefault(CanTakeFocus)?.Focus();
            return true;
        }

        if (!closes)
        {
            return false;
        }

        if (current is { HasMenuItems: true, IsExpanded: true })
        {
            current.SetCurrentValue(NavigationViewItem.IsExpandedProperty, value: false);
            return true;
        }

        if (current.ParentItem is { } parent)
        {
            parent.Focus();
            return true;
        }

        return false;
    }

    private static bool CanTakeFocus(NavigationViewItem item)
        => item.IsEnabled &&
           item.IsVisible &&
           item.Focusable;

    /// <summary>
    /// Up and Down go to the previous and the next item that can take the focus, through the menu into the footer,
    /// without wrapping around; Home and End to the first and the last. Moving the focus does not select.
    /// </summary>
    private bool MoveFocus(
        NavigationViewItem current,
        Key key)
    {
        var items = AllItems()
            .Where(x => ReferenceEquals(x, current) || CanTakeFocus(x))
            .ToList();
        var index = items.IndexOf(current);
        if (index < 0)
        {
            return false;
        }

        var target = key switch
        {
            Key.Up => index > 0 ? items[index - 1] : current,
            Key.Down => index < items.Count - 1 ? items[index + 1] : current,
            Key.Home => items[0],
            Key.End => items[^1],
            _ => null,
        };

        if (target is null)
        {
            return false;
        }

        target.Focus();
        return true;
    }

    /// <summary>
    /// In the compact pane only the icons show, so an item without its own tooltip shows its text as one.
    /// </summary>
    private void UpdateCompactToolTips()
    {
        var isCompact = !IsPaneOpen;

        foreach (var item in AllItems())
        {
            item.ShowTextAsToolTip(isCompact);
        }
    }

    /// <summary>
    /// The child items are hosted next to their parent, in the same panel, so the arrows and UI Automation see one list.
    /// </summary>
    private void RebuildItemsHosts()
    {
        RebuildItemsHost(menuItemsHost, menuTree);
        RebuildItemsHost(footerMenuItemsHost, footerTree);
    }

    private static void RebuildItemsHost(
        Panel? host,
        IEnumerable<NavigationViewItem> items)
    {
        if (host is null)
        {
            return;
        }

        host.Children.Clear();

        foreach (var item in items)
        {
            if (VisualTreeHelper.GetParent(item) is Panel previousHost)
            {
                previousHost.Children.Remove(item);
            }

            host.Children.Add(item);
        }
    }
}