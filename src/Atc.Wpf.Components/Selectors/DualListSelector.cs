// ReSharper disable InconsistentNaming
// ReSharper disable InvertIf
// ReSharper disable UnusedMember.Local
#pragma warning disable IDE0051

namespace Atc.Wpf.Components.Selectors;

/// <summary>
/// A dual-list transfer control that lets users move items between an Available list
/// and a Selected list, with support for reordering.
/// </summary>
[DefaultStyleKey]
public sealed partial class DualListSelector : Control
{
    [TemplatePartField("PART_AvailableListBox")]
    private ListBox? availableListBox;

    [TemplatePartField("PART_SelectedListBox")]
    private ListBox? selectedListBox;

    [TemplatePartField("PART_AvailableFilterTextBox")]
    private TextBox? availableFilterTextBox;

    [TemplatePartField("PART_SelectedFilterTextBox")]
    private TextBox? selectedFilterTextBox;

    [TemplatePartField("PART_AvailableItemCount")]
    private TextBlock? availableItemCount;

    [TemplatePartField("PART_SelectedItemCount")]
    private TextBlock? selectedItemCount;

    [TemplatePartField("PART_AvailableEmptyText")]
    private TextBlock? availableEmptyText;

    [TemplatePartField("PART_SelectedEmptyText")]
    private TextBlock? selectedEmptyText;

    [TemplatePartField("PART_AvailableSelectAll")]
    private CheckBox? availableSelectAll;

    [TemplatePartField("PART_SelectedSelectAll")]
    private CheckBox? selectedSelectAll;

    [TemplatePartField("PART_AvailableHeaderCount")]
    private TextBlock? availableHeaderCount;

    [TemplatePartField("PART_SelectedHeaderCount")]
    private TextBlock? selectedHeaderCount;

    private ListCollectionView? availableView;
    private ListCollectionView? selectedView;
    private List<DualListSelectorItem>? keptAvailableHighlight;
    private List<DualListSelectorItem>? keptSelectedHighlight;
    private bool isGroupingPending;
    private bool isSyncingSelectAll;
    private int transferDepth;
    private Point? dragStartPoint;
    private ListBox? dragSourceListBox;
    private DragDropAdorner? dragAdorner;
    private DropTargetInsertionAdorner? dropIndicatorAdorner;

    /// <summary>
    /// The source list of available items.
    /// </summary>
    [DependencyProperty(Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, PropertyChangedCallback = nameof(OnItemsCollectionChanged))]
    private ObservableCollection<DualListSelectorItem> availableItems = [];

    /// <summary>
    /// The target list of selected items.
    /// </summary>
    [DependencyProperty(Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, PropertyChangedCallback = nameof(OnItemsCollectionChanged))]
    private ObservableCollection<DualListSelectorItem> selectedItems = [];

    /// <summary>
    /// Controls left/right placement of Available and Selected lists.
    /// </summary>
    [DependencyProperty(DefaultValue = default(DualListSelectorLayoutMode))]
    private DualListSelectorLayoutMode layoutMode;

    /// <summary>
    /// Header content above the available list.
    /// </summary>
    [DependencyProperty]
    private object? availableHeader;

    /// <summary>
    /// Header content above the selected list.
    /// </summary>
    [DependencyProperty]
    private object? selectedHeader;

    /// <summary>
    /// Minimum height of each ListBox.
    /// </summary>
    [DependencyProperty(DefaultValue = 200d)]
    private double listMinHeight;

    /// <summary>
    /// Minimum width of each ListBox.
    /// </summary>
    [DependencyProperty(DefaultValue = 200d)]
    private double listMinWidth;

    /// <summary>
    /// Whether to show the reorder buttons.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool showReorderButtons;

    /// <summary>
    /// Whether to show the "Move All" transfer buttons.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool showTransferAllButtons;

    /// <summary>
    /// Whether to auto-recalculate SortOrderNumber on every move.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool autoRecalculateSortOrder;

    /// <summary>
    /// Custom item DataTemplate for both ListBoxes.
    /// When null, the built-in default template is used.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnItemTemplateChanged))]
    private DataTemplate? itemTemplate;

    /// <summary>
    /// Maximum height for each ListBox, enabling scrolling when exceeded.
    /// </summary>
    [DependencyProperty]
    private double listMaxHeight;

    /// <summary>
    /// Whether to show a filter TextBox above each ListBox.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool showFilter;

    /// <summary>
    /// Whether to allow drag-and-drop between lists and reordering within the Selected list.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool allowDragDrop;

    /// <summary>
    /// Whether to allow selecting multiple items in the list boxes.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool allowMultiSelect;

    /// <summary>
    /// Width of the transfer and reorder button columns.
    /// </summary>
    [DependencyProperty(DefaultValue = 48d)]
    private double buttonAreaWidth;

    /// <summary>
    /// Footer content below the available list.
    /// </summary>
    [DependencyProperty]
    private object? availableFooter;

    /// <summary>
    /// Footer content below the selected list.
    /// </summary>
    [DependencyProperty]
    private object? selectedFooter;

    /// <summary>
    /// Whether to show an item count below each list.
    /// </summary>
    [DependencyProperty(DefaultValue = false, PropertyChangedCallback = nameof(OnStateChanged))]
    private bool showItemCount;

    /// <summary>
    /// How the rows show that they are picked: highlighted (the default) or with a check box per row
    /// and a tri-state "Select all" check box with a "checked / total" count in each list header.
    /// </summary>
    [DependencyProperty(DefaultValue = DualListItemSelectionStyle.Highlight, PropertyChangedCallback = nameof(OnStateChanged))]
    private DualListItemSelectionStyle itemSelectionStyle;

    /// <summary>
    /// The format of the "checked / total" count next to each "Select all" check box when
    /// <see cref="ItemSelectionStyle"/> is <see cref="DualListItemSelectionStyle.CheckBox"/>:
    /// <c>{0}</c> is the number of checked rows and <c>{1}</c> the number of shown rows.
    /// <see langword="null"/> uses the translated default <c>"{0}/{1}"</c>.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnStateChanged))]
    private string? headerCountFormat;

    /// <summary>
    /// Whether the selected list is just "what was picked": the "move to available" buttons are hidden,
    /// each selected row gets a × button and <c>Delete</c> removes the highlighted rows.
    /// </summary>
    [DependencyProperty(DefaultValue = false, PropertyChangedCallback = nameof(OnStateChanged))]
    private bool isOneWay;

    /// <summary>
    /// The maximum number of items in the selected list; <see langword="null"/> for no limit.
    /// A transfer that would exceed the limit is blocked (buttons disabled, drop refused),
    /// and the selected list footer shows "{0} of max {1}".
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnStateChanged), GeneratePartialHooks = true)]
    private int? maxSelectedCount;

    /// <summary>
    /// The same limit as <see cref="MaxSelectedCount"/>, under the name the other multi-select controls use
    /// (<c>CheckListBox</c>, <c>MultiSelectComboBox</c>, ...); setting either one sets the other.
    /// </summary>
    [DependencyProperty(GeneratePartialHooks = true)]
    private int? maxSelectionCount;

    /// <summary>
    /// The <see cref="DualListSelectorItem.Identifier"/>s of the items in the selected list, in list order, like the
    /// <c>SelectedKeys</c> of the other multi-select controls. Two-way by default and updated in place. Setting it (or
    /// changing it in place) moves the items with those identifiers to the selected list (new ones at the end) and the
    /// other selected items back, except locked ones; keys without an item are dropped. Items without an identifier
    /// are not reflected in it.
    /// </summary>
    [DependencyProperty(
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        GeneratePartialHooks = true)]
    private ObservableCollection<string>? selectedKeys;

    /// <summary>
    /// Whether both lists virtualize their rows (with container recycling), so lists of thousands of items stay fast.
    /// Virtualization needs a bounded list height, e.g. <see cref="ListMaxHeight"/>.
    /// </summary>
    [DependencyProperty(DefaultValue = true, PropertyChangedCallback = nameof(OnIsVirtualizingChanged))]
    private bool isVirtualizing;

    /// <summary>
    /// The item property to group both lists by (e.g. <c>"Tag"</c> or a property of a derived item);
    /// <see langword="null"/> groups by <see cref="DualListSelectorItem.Group"/> when an item has one.
    /// The filter keeps only the groups with matches.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnGroupMemberPathChanged))]
    private string? groupMemberPath;

    /// <summary>
    /// Custom header template for the available list.
    /// </summary>
    [DependencyProperty]
    private DataTemplate? availableHeaderTemplate;

    /// <summary>
    /// Custom header template for the selected list.
    /// </summary>
    [DependencyProperty]
    private DataTemplate? selectedHeaderTemplate;

    /// <summary>
    /// Initializes a new instance of the <see cref="DualListSelector"/> class.
    /// </summary>
    public DualListSelector()
    {
        // Range-capable, so a transfer of many items reaches the lists as one Reset instead of one event per item.
        AvailableItems = new ObservableCollectionEx<DualListSelectorItem>();
        SelectedItems = new ObservableCollectionEx<DualListSelectorItem>();
        ListMaxHeight = double.PositiveInfinity;
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    /// <summary>
    /// Occurs when items are transferred between lists.
    /// </summary>
    public event EventHandler<DualListSelectorItemsTransferredEventArgs>? ItemsTransferred;

    /// <summary>
    /// Occurs when <see cref="SelectedKeys"/> changes because the selected list changed: once per transfer, reorder,
    /// removal or applied key change.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<IReadOnlyList<string>>>? SelectedKeysChanged;

    /// <summary>
    /// Occurs when items are reordered in the Selected list.
    /// </summary>
    public event EventHandler<DualListSelectorItemsReorderedEventArgs>? ItemsReordered;

    /// <summary>
    /// Occurs when the selection changes in either list box.
    /// </summary>
    public event EventHandler<SelectionChangedEventArgs>? SelectionChanged;

    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK - Command registrations.")]
    static DualListSelector()
    {
        OverrideDefaultStyleKey();

        CommandManager.RegisterClassCommandBinding(
            typeof(DualListSelector),
            new CommandBinding(
                DualListSelectorCommands.MoveToSelected,
                OnMoveToSelectedExecuted,
                OnMoveToSelectedCanExecute));
        CommandManager.RegisterClassCommandBinding(
            typeof(DualListSelector),
            new CommandBinding(
                DualListSelectorCommands.MoveToAvailable,
                OnMoveToAvailableExecuted,
                OnMoveToAvailableCanExecute));
        CommandManager.RegisterClassCommandBinding(
            typeof(DualListSelector),
            new CommandBinding(
                DualListSelectorCommands.MoveAllToSelected,
                OnMoveAllToSelectedExecuted,
                OnMoveAllToSelectedCanExecute));
        CommandManager.RegisterClassCommandBinding(
            typeof(DualListSelector),
            new CommandBinding(
                DualListSelectorCommands.MoveAllToAvailable,
                OnMoveAllToAvailableExecuted,
                OnMoveAllToAvailableCanExecute));
        CommandManager.RegisterClassCommandBinding(
            typeof(DualListSelector),
            new CommandBinding(
                DualListSelectorCommands.MoveToTop,
                OnMoveToTopExecuted,
                OnMoveToTopCanExecute));
        CommandManager.RegisterClassCommandBinding(
            typeof(DualListSelector),
            new CommandBinding(
                DualListSelectorCommands.MoveUp,
                OnMoveUpExecuted,
                OnMoveUpCanExecute));
        CommandManager.RegisterClassCommandBinding(
            typeof(DualListSelector),
            new CommandBinding(
                DualListSelectorCommands.MoveDown,
                OnMoveDownExecuted,
                OnMoveDownCanExecute));
        CommandManager.RegisterClassCommandBinding(
            typeof(DualListSelector),
            new CommandBinding(
                DualListSelectorCommands.MoveToBottom,
                OnMoveToBottomExecuted,
                OnMoveToBottomCanExecute));
        CommandManager.RegisterClassCommandBinding(
            typeof(DualListSelector),
            new CommandBinding(
                DualListSelectorCommands.RemoveFromSelected,
                OnRemoveFromSelectedExecuted,
                OnRemoveFromSelectedCanExecute));
    }

    /// <inheritdoc />
    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK - Template part wiring.")]
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        ResolveTemplateParts();

        if (availableSelectAll is not null)
        {
            availableSelectAll.Checked += OnSelectAllToggled;
            availableSelectAll.Unchecked += OnSelectAllToggled;
            availableSelectAll.Indeterminate += OnSelectAllToggled;
        }

        if (selectedSelectAll is not null)
        {
            selectedSelectAll.Checked += OnSelectAllToggled;
            selectedSelectAll.Unchecked += OnSelectAllToggled;
            selectedSelectAll.Indeterminate += OnSelectAllToggled;
        }

        // Give the lists their final views before the first layout: swapping ItemsSource on Loaded would throw
        // away the rows of the first pass, and their ancestor bindings would then fail.
        if (availableView is null && selectedView is null)
        {
            ReplaceView(isAvailable: true, AvailableItems);
            ReplaceView(isAvailable: false, SelectedItems);
        }

        if (availableListBox is not null)
        {
            availableListBox.ItemsSource = availableView;
            availableListBox.SelectionChanged += OnListBoxSelectionChanged;
            availableListBox.MouseDoubleClick += OnAvailableListBoxDoubleClick;
        }

        if (selectedListBox is not null)
        {
            selectedListBox.ItemsSource = selectedView;
            selectedListBox.SelectionChanged += OnListBoxSelectionChanged;
            selectedListBox.MouseDoubleClick += OnSelectedListBoxDoubleClick;
        }

        if (availableFilterTextBox is not null)
        {
            availableFilterTextBox.TextChanged += OnAvailableFilterTextChanged;
        }

        if (selectedFilterTextBox is not null)
        {
            selectedFilterTextBox.TextChanged += OnSelectedFilterTextChanged;
        }

        SetupDragDrop();
        ApplyVirtualization();
        ApplyGrouping();
        UpdateItemCounts();
    }

    /// <inheritdoc />
    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnPreviewKeyDown(e);

        if (e.Handled)
        {
            return;
        }

        switch (e.Key)
        {
            case Key.Enter when IsSourcedFrom(e, availableListBox) && CanMoveToSelected():
                MoveToSelected();
                e.Handled = true;
                break;
            case Key.Enter when IsSourcedFrom(e, selectedListBox) && CanMoveToAvailable():
                MoveToAvailable();
                e.Handled = true;
                break;
            case Key.Delete when IsOneWay && IsSourcedFrom(e, selectedListBox) && CanMoveToAvailable():
                TransferToAvailable(DualListItemOperations.GetHighlighted(selectedListBox), clearFilters: false, focusAvailable: false);
                e.Handled = true;
                break;
            case Key.Up when Keyboard.Modifiers == ModifierKeys.Control &&
                             IsSourcedFrom(e, selectedListBox) && CanMoveUp():
                MoveUp();
                e.Handled = true;
                break;
            case Key.Down when Keyboard.Modifiers == ModifierKeys.Control &&
                               IsSourcedFrom(e, selectedListBox) && CanMoveDown():
                MoveDown();
                e.Handled = true;
                break;
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new DualListSelectorAutomationPeer(this);

    private static void OnStateChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is DualListSelector selector)
        {
            selector.SyncRowValues();
            selector.UpdateItemCounts();
            CommandManager.InvalidateRequerySuggested();
        }
    }

    private void OnListBoxSelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        CommandManager.InvalidateRequerySuggested();
        UpdateHeaderCounts();
        SelectionChanged?.Invoke(this, e);
    }

    private static void OnItemsCollectionChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not DualListSelector selector)
        {
            return;
        }

        // The footer counts and the empty texts must follow changes made outside the control too (a view
        // model filling the list after load, or rebinding it). Weak, so a long-lived collection does not
        // keep the control alive.
        if (e.OldValue is INotifyCollectionChanged oldItems)
        {
            CollectionChangedEventManager.RemoveHandler(oldItems, selector.OnItemsChanged);
        }

        if (e.NewValue is INotifyCollectionChanged newItems)
        {
            CollectionChangedEventManager.AddHandler(newItems, selector.OnItemsChanged);
        }

        // The views live only while the control is loaded: a view subscribes strongly to its collection.
        if (selector.IsLoaded)
        {
            selector.ReplaceView(
                isAvailable: e.Property == AvailableItemsProperty,
                e.NewValue as ObservableCollection<DualListSelectorItem>);
        }

        selector.UpdateItemCounts();

        // Wait until the other bindings settle (e.g. a DataContext swap replaces the keys too).
        selector.ScheduleKeySync();
    }

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        if (availableView is not null || selectedView is not null)
        {
            return;
        }

        RestoreView(isAvailable: true, AvailableItems, availableListBox, keptAvailableHighlight);
        RestoreView(isAvailable: false, SelectedItems, selectedListBox, keptSelectedHighlight);
        keptAvailableHighlight = null;
        keptSelectedHighlight = null;
        UpdateItemCounts();
    }

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
    {
        // A collection view subscribes strongly to its collection: let go of it, so a long-lived collection
        // does not keep one view per selector ever shown. The views (filter, grouping, highlight) come back on Loaded.
        keptAvailableHighlight = DualListItemOperations.GetHighlighted(availableListBox);
        keptSelectedHighlight = DualListItemOperations.GetHighlighted(selectedListBox);
        ReplaceView(isAvailable: true, items: null);
        ReplaceView(isAvailable: false, items: null);
    }

    private void OnItemsChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        // A Reset (a range change) carries no new items, so the whole collection is checked then.
        var added = e.Action == NotifyCollectionChangedAction.Reset
            ? sender as IEnumerable
            : e.NewItems;

        if (added?.OfType<DualListSelectorItem>().Any(i => i.Group is not null) == true &&
            sender is ObservableCollection<DualListSelectorItem> items &&
            GetView(items)?.GroupDescriptions.OfType<OwnGroupDescription>().Any() == false)
        {
            ScheduleGroupingCheck();
        }

        UpdateItemCounts();

        if (ReferenceEquals(sender, SelectedItems) && transferDepth == 0)
        {
            OnSelectedListChanged();
        }
    }

    /// <summary>
    /// Exposes the selector as a group in the UI Automation tree (with its automation id and name), so the
    /// lists, buttons and check boxes inside it can be found under it.
    /// </summary>
    private sealed class DualListSelectorAutomationPeer : FrameworkElementAutomationPeer
    {
        public DualListSelectorAutomationPeer(DualListSelector owner)
            : base(owner)
        {
        }

        protected override string GetClassNameCore()
            => nameof(DualListSelector);

        protected override AutomationControlType GetAutomationControlTypeCore()
            => AutomationControlType.Group;
    }
}