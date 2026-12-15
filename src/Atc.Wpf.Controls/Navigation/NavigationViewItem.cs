namespace Atc.Wpf.Controls.Navigation;

/// <summary>
/// An entry in the pane of a <see cref="NavigationView"/>.
/// </summary>
/// <remarks>
/// <para>
/// Set <see cref="TargetViewModelType"/> to navigate through the view's <see cref="INavigationService"/>
/// when the item is invoked, or handle <see cref="NavigationView.ItemInvoked"/> or <see cref="ButtonBase.Command"/>.
/// </para>
/// <para>
/// Items in <see cref="MenuItems"/> are shown under this one, indented, while it is expanded and the pane is open.
/// Invoking an item with child items opens or closes it, and selects it too unless <see cref="SelectsOnInvoked"/> is
/// false.
/// </para>
/// </remarks>
[DefaultStyleKey]
public partial class NavigationViewItem : ButtonBase
{
    /// <summary>
    /// The width the item is indented by for each level under the top.
    /// </summary>
    internal const double IndentPerLevel = 16;

    private static readonly object CollapsedBox = Visibility.Collapsed;

    private static readonly DependencyPropertyKey HasMenuItemsPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(HasMenuItems),
        typeof(bool),
        typeof(NavigationViewItem),
        new PropertyMetadata(defaultValue: false));

    private static readonly DependencyPropertyKey DepthPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(Depth),
        typeof(int),
        typeof(NavigationViewItem),
        new PropertyMetadata(0, OnDepthChanged));

    private static readonly DependencyPropertyKey IsChildSelectedPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(IsChildSelected),
        typeof(bool),
        typeof(NavigationViewItem),
        new PropertyMetadata(defaultValue: false));

    /// <summary>
    /// Identifies the <see cref="HasMenuItems"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty HasMenuItemsProperty = HasMenuItemsPropertyKey.DependencyProperty;

    /// <summary>
    /// Identifies the <see cref="Depth"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty DepthProperty = DepthPropertyKey.DependencyProperty;

    /// <summary>
    /// Identifies the <see cref="IsChildSelected"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty IsChildSelectedProperty = IsChildSelectedPropertyKey.DependencyProperty;

    [TemplatePartField("PART_Indent")]
    private FrameworkElement? indent;

    private NavigationViewItem? parentItem;

    /// <summary>
    /// The icon shown in the compact part of the pane.
    /// </summary>
    [DependencyProperty]
    private object? icon;

    /// <summary>
    /// The ViewModel type to navigate to when the item is invoked.
    /// </summary>
    [DependencyProperty]
    private Type? targetViewModelType;

    /// <summary>
    /// The parameters passed with the navigation to <see cref="TargetViewModelType"/>.
    /// </summary>
    [DependencyProperty]
    private NavigationParameters? navigationParameters;

    /// <summary>
    /// Whether invoking the item selects it. Set to false for items that only run a command,
    /// such as opening a dialog, and for items that only group their child items.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool selectsOnInvoked;

    /// <summary>
    /// Whether the item is the selected item of its <see cref="NavigationView"/>. Set by the view.
    /// </summary>
    [DependencyProperty]
    private bool isSelected;

    /// <summary>
    /// Whether the item's <see cref="MenuItems"/> are shown under it (two-way).
    /// </summary>
    [DependencyProperty(
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnIsExpandedChanged))]
    private bool isExpanded;

    static NavigationViewItem()
    {
        OverrideDefaultStyleKey();
        StyleCheck.Register(typeof(NavigationViewItem));

        // The view hides a child item while its parent is closed or the pane is compact, on top of the item's own
        // Visibility: a child the app hid stays hidden when its parent opens.
        VisibilityProperty.OverrideMetadata(
            typeof(NavigationViewItem),
            new FrameworkPropertyMetadata(Visibility.Visible, OnVisibilityChanged, CoerceVisibility));
    }

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItem"/> class.</summary>
    public NavigationViewItem()
    {
        MenuItems.CollectionChanged += OnMenuItemsCollectionChanged;
        IsEnabledChanged += OnIsEnabledChanged;
    }

    /// <summary>
    /// Occurs when <see cref="IsExpanded"/> changes; the view listens to it.
    /// </summary>
    internal event EventHandler? IsExpandedChanged;

    /// <summary>
    /// Occurs when the item's <see cref="UIElement.Visibility"/> changes, by the app or the view; the view listens to it, as
    /// the child items of a hidden item are hidden too.
    /// </summary>
    internal event EventHandler? VisibilityChanged;

    /// <summary>
    /// Gets the items shown under this one, indented, while it is expanded.
    /// </summary>
    public ObservableCollection<NavigationViewItem> MenuItems { get; } = [];

    /// <summary>
    /// Gets a value indicating whether the item has child items in <see cref="MenuItems"/>.
    /// </summary>
    public bool HasMenuItems
        => (bool)GetValue(HasMenuItemsProperty);

    /// <summary>
    /// Gets how deep the item is in its view: 0 for an item of <see cref="NavigationView.MenuItems"/> or
    /// <see cref="NavigationView.FooterMenuItems"/>, 1 for its child items, and so on. Set by the view.
    /// </summary>
    public int Depth
        => (int)GetValue(DepthProperty);

    /// <summary>
    /// Gets a value indicating whether an item under this one is selected while it can't be seen, because an item
    /// between them is closed or the pane is compact. The item then shows the selection mark in its place. Set by
    /// the view.
    /// </summary>
    public bool IsChildSelected
        => (bool)GetValue(IsChildSelectedProperty);

    /// <summary>
    /// Gets or sets the item this one is a child item of; set by the view.
    /// </summary>
    internal NavigationViewItem? ParentItem
    {
        get => parentItem;
        set
        {
            if (ReferenceEquals(parentItem, value))
            {
                return;
            }

            parentItem = value;
            CoerceValue(IsEnabledProperty);
        }
    }

    /// <summary>
    /// Gets or sets the view the item is in; set by the view.
    /// </summary>
    internal NavigationView? OwnerView { get; set; }

    /// <summary>
    /// Gets a value indicating whether the view hides the item: its parent is closed or hidden, the pane is compact, or
    /// a search leaves it out.
    /// </summary>
    internal bool IsHiddenByView { get; private set; }

    /// <inheritdoc />
    /// <remarks>A child item is disabled while its parent is: the view lists it beside its parent, not inside it, so it
    /// can't take that from the visual tree.</remarks>
    protected override bool IsEnabledCore
        => base.IsEnabledCore &&
           parentItem is not { IsEnabled: false };

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        ResolveTemplateParts();
        UpdateIndent();
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new NavigationViewItemAutomationPeer(this);

    internal void AutomationInvoke()
        => OnClick();

    /// <summary>
    /// Shows the item's text as its tooltip, or takes that tooltip away again; a tooltip the app gave the item is
    /// left alone. Called by the view when its pane turns compact or open.
    /// </summary>
    /// <param name="show">Whether to show the text.</param>
    internal void ShowTextAsToolTip(bool show)
    {
        var source = DependencyPropertyHelper.GetValueSource(this, ToolTipProperty);
        if (source.BaseValueSource > BaseValueSource.Default)
        {
            return;
        }

        var text = GetText();
        SetCurrentValue(
            ToolTipProperty,
            show && !string.IsNullOrWhiteSpace(text) ? text : null);
    }

    /// <summary>
    /// Gets the item's text: its content when that is text, else its UI Automation name.
    /// </summary>
    /// <returns>The text, or null or empty when the item has none.</returns>
    internal string? GetText()
        => Content as string ?? AutomationProperties.GetName(this);

    internal void SetDepth(int depth)
        => SetValue(DepthPropertyKey, depth);

    internal void SetIsChildSelected(bool value)
    {
        if (IsChildSelected != value)
        {
            SetValue(IsChildSelectedPropertyKey, value);
        }
    }

    internal void SetHiddenByView(bool hidden)
    {
        if (IsHiddenByView == hidden)
        {
            return;
        }

        IsHiddenByView = hidden;
        CoerceValue(VisibilityProperty);
    }

    /// <summary>
    /// Gets the items this one is listed among: its parent's child items, or the view's items or footer items.
    /// </summary>
    /// <returns>The items, or an empty list when the item is in no view.</returns>
    internal IList<NavigationViewItem> GetSiblings()
    {
        if (ParentItem is { } parent)
        {
            return parent.MenuItems;
        }

        if (OwnerView is { } view)
        {
            return view.FooterMenuItems.Contains(this)
                ? view.FooterMenuItems
                : view.MenuItems;
        }

        return [];
    }

    private static object CoerceVisibility(
        DependencyObject d,
        object baseValue)
        => ((NavigationViewItem)d).IsHiddenByView
            ? CollapsedBox
            : baseValue;

    private static void OnVisibilityChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var item = (NavigationViewItem)d;
        item.VisibilityChanged?.Invoke(item, EventArgs.Empty);
    }

    private static void OnDepthChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((NavigationViewItem)d).UpdateIndent();

    private static void OnIsExpandedChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var item = (NavigationViewItem)d;
        item.IsExpandedChanged?.Invoke(item, EventArgs.Empty);

        if (item.HasMenuItems &&
            UIElementAutomationPeer.FromElement(item) is { } peer)
        {
            peer.RaisePropertyChangedEvent(
                ExpandCollapsePatternIdentifiers.ExpandCollapseStateProperty,
                (bool)e.OldValue ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed,
                (bool)e.NewValue ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed);
        }
    }

    private void OnMenuItemsCollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
        => SetValue(HasMenuItemsPropertyKey, MenuItems.Count > 0);

    private void OnIsEnabledChanged(
        object sender,
        DependencyPropertyChangedEventArgs e)
    {
        foreach (var child in MenuItems)
        {
            child.CoerceValue(IsEnabledProperty);
        }
    }

    private void UpdateIndent()
    {
        if (indent is not null)
        {
            indent.Width = Depth * IndentPerLevel;
        }
    }
}