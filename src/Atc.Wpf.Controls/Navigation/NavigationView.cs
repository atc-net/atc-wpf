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
/// </remarks>
[ContentProperty(nameof(MenuItems))]
[DefaultStyleKey]
public partial class NavigationView : Control
{
    // The items whose Click this view listens to, so a Reset (Clear) can still unhook the removed ones.
    private readonly HashSet<NavigationViewItem> subscribedItems = [];

    [TemplatePartField("PART_MenuItemsHost")]
    private Panel? menuItemsHost;

    [TemplatePartField("PART_FooterMenuItemsHost")]
    private Panel? footerMenuItemsHost;

    [TemplatePartField("PART_BackButton")]
    private ButtonBase? backButton;

    private bool isSyncingSelection;
    private bool isRevertingSelection;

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
    /// Whether the pane is open (icons and labels) or compact (icons only).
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

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        if (backButton is not null)
        {
            backButton.Click -= OnBackButtonClick;
        }

        base.OnApplyTemplate();

        ResolveTemplateParts();

        if (backButton is not null)
        {
            backButton.Click += OnBackButtonClick;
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
            Keyboard.Modifiers != ModifierKeys.None ||
            e.OriginalSource is not NavigationViewItem current)
        {
            return;
        }

        e.Handled = MoveFocus(current, e.Key);
    }

    /// <summary>
    /// Navigates back through <see cref="NavigationService"/>.
    /// </summary>
    /// <returns>True if the navigation succeeded; otherwise, false.</returns>
    public bool GoBack()
        => NavigationService is { CanGoBack: true } service &&
           service.GoBack();

    private static void OnSelectedItemChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((NavigationView)d).OnSelectedItemChanged(
            (NavigationViewItem?)e.OldValue,
            (NavigationViewItem?)e.NewValue);

    private static void OnIsPaneOpenChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((NavigationView)d).UpdateCompactToolTips();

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

        RaiseSelectionAutomationEvents(oldItem, newItem);

        SelectionChanged?.Invoke(
            this,
            new NavigationViewSelectionChangedEventArgs(oldItem, newItem));
    }

    // A screen reader hears the new selection: ElementSelected on the new item, IsSelected changed on both.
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
        // Reconcile against both collections instead of trusting OldItems: a Reset (Clear) reports none.
        var currentItems = new HashSet<NavigationViewItem>(AllItems());

        foreach (var item in subscribedItems.Where(x => !currentItems.Contains(x)).ToList())
        {
            item.Click -= OnItemClick;
            subscribedItems.Remove(item);
        }

        foreach (var item in currentItems.Where(subscribedItems.Add))
        {
            item.Click += OnItemClick;
        }

        if (SelectedItem is { } selected &&
            !currentItems.Contains(selected))
        {
            selected.IsSelected = false;
            SetSelectedItemWithoutNavigating(null);
        }

        RebuildItemsHosts();
        UpdateCompactToolTips();
    }

    private void OnItemClick(
        object sender,
        RoutedEventArgs e)
    {
        var item = (NavigationViewItem)sender;

        ItemInvoked?.Invoke(
            this,
            new NavigationViewItemInvokedEventArgs(item));

        if (item.SelectsOnInvoked)
        {
            SetCurrentValue(SelectedItemProperty, item);
        }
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

    private IEnumerable<NavigationViewItem> AllItems()
        => MenuItems.Concat(FooterMenuItems);

    // Up and Down go to the previous and the next item that can take the focus, through the menu into the footer,
    // without wrapping around; Home and End to the first and the last. Moving the focus does not select.
    private bool MoveFocus(
        NavigationViewItem current,
        Key key)
    {
        var items = AllItems()
            .Where(x => ReferenceEquals(x, current) || (x.IsEnabled && x.IsVisible && x.Focusable))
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

    // In the compact pane only the icons show, so an item without its own tooltip shows its text as one.
    private void UpdateCompactToolTips()
    {
        var isCompact = !IsPaneOpen;

        foreach (var item in AllItems())
        {
            item.ShowTextAsToolTip(isCompact);
        }
    }

    private void RebuildItemsHosts()
    {
        RebuildItemsHost(menuItemsHost, MenuItems);
        RebuildItemsHost(footerMenuItemsHost, FooterMenuItems);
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