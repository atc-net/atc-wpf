namespace Atc.Wpf.Controls.Designer;

/// <summary>
/// A surface of <see cref="DesignerItem"/>s that the user selects (a click, Shift or Ctrl and a click, a rubber
/// band), moves, resizes and turns with handles; for a diagram, a floor plan, a switchboard or a form designer.
/// </summary>
/// <remarks>
/// <para>
/// Put it in a <see cref="Zoom.ZoomBox"/> with a size of its own: the zoom box zooms and pans,
/// <see cref="Zoom.ZoomGridOverlay"/> draws a grid, <see cref="Zoom.ZoomRuler"/> the rulers. The handles keep their
/// size on screen at any zoom. Inside a zoom box, a press with Space held, and Ctrl with a press on the empty canvas,
/// are left to the zoom box, so it pans and zooms as it does without the canvas.
/// </para>
/// <para>
/// The canvas tells the owner what the user did (<see cref="SelectionChanged"/>, <see cref="ItemsMoved"/>,
/// <see cref="ItemsResized"/>, <see cref="ItemsRotated"/>), each with the values before and after, so the owner can
/// put them on its undo stack. Keys: the arrows move the selection (Shift ten times as far), Ctrl+A selects all,
/// Escape cancels a drag or clears the selection.
/// </para>
/// </remarks>
[DefaultStyleKey]
public partial class DesignerCanvas : Canvas
{
    private static readonly DependencyPropertyKey PointerPositionPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(PointerPosition),
        typeof(Point?),
        typeof(DesignerCanvas),
        new PropertyMetadata(defaultValue: null));

    private static readonly DependencyPropertyKey HasSelectedDesignerItemsPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(HasSelectedDesignerItems),
        typeof(bool),
        typeof(DesignerCanvas),
        new PropertyMetadata(BooleanBoxes.FalseBox));

    /// <summary>
    /// Identifies the <see cref="PointerPosition"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty PointerPositionProperty = PointerPositionPropertyKey.DependencyProperty;

    /// <summary>
    /// Identifies the <see cref="HasSelectedDesignerItems"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty HasSelectedDesignerItemsProperty = HasSelectedDesignerItemsPropertyKey.DependencyProperty;

    private readonly Dictionary<DesignerItem, DesignerSelectionAdorner> adorners = [];
    private readonly HashSet<DesignerItem> reportedSelection = [];
    private int selectionBatch;
    private int selectedCount = -1;
    private Zoom.ZoomBox? watchedZoomBox;

    /// <summary>
    /// The zoom box whose zoom and pan move the handles, for a canvas that is not inside it (a mirror whose scale
    /// follows the box, an overlay layer); <see langword="null"/> uses the zoom box the canvas sits in, also through a
    /// <see cref="Zoom.ZoomScrollViewer"/>.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnZoomBoxChanged))]
    private Zoom.ZoomBox? zoomBox;

    /// <summary>
    /// Whether the user may change the drawing; <see langword="false"/> shows it only: nothing is selected, moved,
    /// resized or turned, and no handles are drawn.
    /// </summary>
    [DependencyProperty(DefaultValue = true, PropertyChangedCallback = nameof(OnChromeChanged))]
    private bool isEditingMode;

    /// <summary>
    /// Whether the user may select items with a click, a rubber band or Ctrl+A; <see langword="true"/> by default.
    /// Items selected in code can still be moved, resized and turned.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool allowSelection;

    /// <summary>
    /// The grid that moves snap the item's top left to, and resizes snap an upright item's sides to, in canvas
    /// units; 0 (the default) for none. Alt held while dragging leaves the grid out. The arrow keys move one grid step.
    /// </summary>
    [DependencyProperty(DefaultValue = 0d)]
    private double gridSnapSize;

    /// <summary>
    /// The owner's own snapping while an item is moved: given the item the user drags and its proposed top left, it
    /// returns the top left to use (such as the end of a neighbouring piece). Every selected item moves by the same
    /// amount. Alt held while dragging leaves it out.
    /// </summary>
    [DependencyProperty]
    private Func<DesignerItem, Point, Point>? snapPosition;

    /// <summary>
    /// The step in degrees the angle snaps to while Shift is held during a turn; 15 by default.
    /// </summary>
    [DependencyProperty(DefaultValue = 15d)]
    private double rotationSnapAngle;

    /// <summary>
    /// Whether a move keeps items inside the canvas: never left of or above 0, and, when the canvas has a width and
    /// a height, never past them; <see langword="true"/> by default.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool clampToBounds;

    /// <summary>
    /// The size of a handle on screen, in device-independent pixels at any zoom; 8 by default.
    /// </summary>
    [DependencyProperty(DefaultValue = 8d, PropertyChangedCallback = nameof(OnChromeChanged))]
    private double handleSize;

    /// <summary>
    /// The brush of the selection outline, the handles' edges and the measurements; the theme's
    /// <c>AtcApps.Brushes.Accent</c> by default.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnChromeChanged))]
    private Brush? selectionBrush;

    /// <summary>
    /// The brush inside the handles and behind the measurements; the theme's <c>AtcApps.Brushes.ThemeBackground</c>
    /// by default.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnChromeChanged))]
    private Brush? handleFillBrush;

    /// <summary>
    /// The brush of the rubber band's edge; the theme's <c>AtcApps.Brushes.SelectionOverlayBorder</c> by default.
    /// </summary>
    [DependencyProperty]
    private Brush? rubberBandBrush;

    /// <summary>
    /// The brush inside the rubber band; the theme's <c>AtcApps.Brushes.SelectionOverlayBackground</c> by default.
    /// </summary>
    [DependencyProperty]
    private Brush? rubberBandFillBrush;

    /// <summary>
    /// Occurs when the selection changes: once per click, key or call, and while a rubber band is drawn, each time an
    /// item comes inside it or leaves it.
    /// </summary>
    [RoutedEvent(RoutingStrategy.Bubble, HandlerType = typeof(EventHandler<DesignerSelectionChangedEventArgs>))]
    private static readonly RoutedEvent selectionChanged;

    /// <summary>Occurs when a move ends (a drag, an arrow key or UI Automation), with every item that moved.</summary>
    [RoutedEvent(RoutingStrategy.Bubble, HandlerType = typeof(EventHandler<DesignerItemsChangedEventArgs>))]
    private static readonly RoutedEvent itemsMoved;

    /// <summary>Occurs when a resize ends, with the item and its bounds before and after.</summary>
    [RoutedEvent(RoutingStrategy.Bubble, HandlerType = typeof(EventHandler<DesignerItemsChangedEventArgs>))]
    private static readonly RoutedEvent itemsResized;

    /// <summary>Occurs when a turn ends, with the item and its angle before and after.</summary>
    [RoutedEvent(RoutingStrategy.Bubble, HandlerType = typeof(EventHandler<DesignerItemsChangedEventArgs>))]
    private static readonly RoutedEvent itemsRotated;

    /// <summary>Occurs when the pointer moves over the canvas, or leaves it.</summary>
    [RoutedEvent(RoutingStrategy.Bubble, HandlerType = typeof(RoutedPropertyChangedEventHandler<Point?>))]
    private static readonly RoutedEvent pointerPositionChanged;

    static DesignerCanvas()
    {
        OverrideDefaultStyleKey();
        FocusableProperty.OverrideMetadata(typeof(DesignerCanvas), new FrameworkPropertyMetadata(BooleanBoxes.TrueBox));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DesignerCanvas"/> class.
    /// </summary>
    public DesignerCanvas()
    {
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    /// <summary>
    /// Gets the pointer's position over the canvas in canvas units, or <see langword="null"/> while it is not over
    /// the canvas.
    /// </summary>
    public Point? PointerPosition
    {
        get => (Point?)GetValue(PointerPositionProperty);
        private set => SetValue(PointerPositionPropertyKey, value);
    }

    /// <summary>
    /// Gets a value indicating whether any item is selected.
    /// </summary>
    public bool HasSelectedDesignerItems
    {
        get => (bool)GetValue(HasSelectedDesignerItemsProperty);
        private set => SetValue(HasSelectedDesignerItemsPropertyKey, BooleanBoxes.Box(value));
    }

    /// <summary>
    /// Gets the items on the canvas, in the order of its children.
    /// </summary>
    public IEnumerable<DesignerItem> DesignerItems
        => Children.OfType<DesignerItem>();

    /// <summary>
    /// Gets the selected items, in the order of the canvas's children.
    /// </summary>
    public IEnumerable<DesignerItem> SelectedDesignerItems
        => DesignerItems.Where(x => x.IsSelected);

    /// <summary>
    /// Selects every item that is not locked.
    /// </summary>
    public void SelectAll()
        => ChangeSelection(() =>
        {
            foreach (var item in DesignerItems.Where(x => !x.IsLocked))
            {
                item.SetCurrentValue(DesignerItem.IsSelectedProperty, BooleanBoxes.TrueBox);
            }
        });

    /// <summary>
    /// Deselects every item.
    /// </summary>
    public void DeselectAll()
        => ChangeSelection(() =>
        {
            foreach (var item in DesignerItems.Where(x => x.IsSelected))
            {
                item.SetCurrentValue(DesignerItem.IsSelectedProperty, BooleanBoxes.FalseBox);
            }
        });

    /// <summary>
    /// Selects an item and the rest of its group, as a click does.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="addToSelection"><see langword="true"/> keeps the rest of the selection, as Shift and a click do.</param>
    public void Select(
        DesignerItem item,
        bool addToSelection = false)
    {
        ArgumentNullException.ThrowIfNull(item);
        ChangeSelection(() =>
        {
            var group = GroupOf(item);

            foreach (var other in DesignerItems)
            {
                var selected = group.Contains(other) || (addToSelection && other.IsSelected);
                if (other.IsSelected != selected)
                {
                    other.SetCurrentValue(DesignerItem.IsSelectedProperty, BooleanBoxes.Box(selected));
                }
            }
        });
    }

    /// <summary>
    /// Gets the item and the rest of its group: the items selected and moved with it. A locked item is left out.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <returns>The item's group, or the item alone.</returns>
    public IReadOnlyList<DesignerItem> GroupOf(DesignerItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        var group = item.OutermostGroupId;
        if (group == Guid.Empty)
        {
            return item.IsLocked ? [] : [item];
        }

        return DesignerItems.Where(x => !x.IsLocked && x.IsInGroup(group)).ToList();
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new DesignerCanvasAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnVisualChildrenChanged(
        DependencyObject visualAdded,
        DependencyObject visualRemoved)
    {
        base.OnVisualChildrenChanged(visualAdded, visualRemoved);
        VerifyChildrenChange();

        if (visualRemoved is DesignerItem removed)
        {
            RemoveAdorner(removed);
        }

        if (visualAdded is DesignerItem added)
        {
            added.SetCurrentValue(LeftProperty, added.Left);
            added.SetCurrentValue(TopProperty, added.Top);
        }

        // While every item is made again, the handles are drawn once at the end.
        if ((visualRemoved is DesignerItem || visualAdded is DesignerItem) && !isMakingAllItems)
        {
            selectedCount = -1;
            RefreshAllAdorners();
            RaiseSelectionChangedIfDone();
        }
    }

    /// <summary>
    /// Called by an item when its place, size or angle changed, so its handles follow.
    /// </summary>
    /// <param name="item">The item.</param>
    internal void OnItemPlaced(DesignerItem item)
    {
        if (adorners.TryGetValue(item, out var adorner))
        {
            adorner.InvalidateVisual();
        }
    }

    /// <summary>
    /// Called by an item when it was selected or deselected, from a click, a call or a binding.
    /// </summary>
    internal void OnItemSelectionChanged()
    {
        selectedCount = -1;
        RefreshAllAdorners();
        RaiseSelectionChangedIfDone();
    }

    /// <summary>
    /// Called by an item when its lock, its permissions or its measurements changed, so its handles follow.
    /// </summary>
    internal void OnItemEditStateChanged()
        => RefreshAllAdorners();

    /// <summary>
    /// Gets the adorner that draws an item's selection, for tests.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <returns>The adorner, or <see langword="null"/> while the item shows none.</returns>
    internal DesignerSelectionAdorner? AdornerOf(DesignerItem item)
        => adorners.GetValueOrDefault(item);

    /// <summary>
    /// Runs changes to the selection as one: <see cref="SelectionChanged"/> is raised once, at the end.
    /// </summary>
    /// <param name="change">The changes.</param>
    internal void ChangeSelection(Action change)
    {
        selectionBatch++;

        try
        {
            change();
        }
        finally
        {
            selectionBatch--;
            RaiseSelectionChangedIfDone();
        }
    }

    /// <summary>
    /// Gets the handle the item shows, given the canvas's mode and the selection.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <returns>Whether the item shows its resize handles and its rotate handle.</returns>
    internal (bool Resize, bool Rotate) HandlesOf(DesignerItem item)
    {
        if (!IsEditingMode ||
            item.IsLocked ||
            !item.IsSelected ||
            SelectedCount() != 1)
        {
            return (false, false);
        }

        return (item.AllowResize, item.AllowRotate);
    }

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        // A zoom box zooms by changing its content's transform, which lays nothing out again: the handles are moved
        // to the item when it zooms or pans.
        WatchZoomBox(ZoomBox ?? FindZoomBox());
        RefreshAllAdorners();
    }

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
    {
        WatchZoomBox(null);
        RemoveAllAdorners();
    }

    private static void OnZoomBoxChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var canvas = (DesignerCanvas)d;
        if (!canvas.IsLoaded)
        {
            return;
        }

        canvas.WatchZoomBox(canvas.ZoomBox ?? canvas.FindZoomBox());
        canvas.OnZoomBoxViewChanged(sender: null, EventArgs.Empty);
    }

    private Zoom.ZoomBox? FindZoomBox()
    {
        DependencyObject? parent = VisualTreeHelper.GetParent(this);
        while (parent is not null and not Zoom.ZoomBox)
        {
            parent = VisualTreeHelper.GetParent(parent);
        }

        return parent as Zoom.ZoomBox;
    }

    private void WatchZoomBox(Zoom.ZoomBox? box)
    {
        if (ReferenceEquals(watchedZoomBox, box))
        {
            return;
        }

        if (watchedZoomBox is not null)
        {
            watchedZoomBox.ContentZoomChanged -= OnZoomBoxViewChanged;
            watchedZoomBox.ContentOffsetXChanged -= OnZoomBoxViewChanged;
            watchedZoomBox.ContentOffsetYChanged -= OnZoomBoxViewChanged;
        }

        watchedZoomBox = box;
        if (watchedZoomBox is not null)
        {
            watchedZoomBox.ContentZoomChanged += OnZoomBoxViewChanged;
            watchedZoomBox.ContentOffsetXChanged += OnZoomBoxViewChanged;
            watchedZoomBox.ContentOffsetYChanged += OnZoomBoxViewChanged;
        }
    }

    private void OnZoomBoxViewChanged(
        object? sender,
        EventArgs e)
    {
        foreach (var item in adorners.Keys)
        {
            AdornerLayer.GetAdornerLayer(item)?.Update(item);
        }

        UpdateRubberBandPlacement();
    }

    private static void OnChromeChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((DesignerCanvas)d).RefreshAllAdorners();

    /// <summary>
    /// The one selected item, or null when none or several are selected.
    /// </summary>
    private DesignerItem? OnlySelectedItem()
    {
        DesignerItem? only = null;

        foreach (var item in SelectedDesignerItems)
        {
            if (only is not null)
            {
                return null;
            }

            only = item;
        }

        return only;
    }

    /// <summary>
    /// Gets how many times the selected items were counted by walking the children, for tests.
    /// </summary>
    internal int SelectionCountWalks { get; private set; }

    /// <summary>
    /// Counted once per change of the selection or the children, not once for every outline drawn.
    /// </summary>
    private int SelectedCount()
    {
        if (selectedCount >= 0)
        {
            return selectedCount;
        }

        SelectionCountWalks++;
        var count = 0;

        foreach (var child in Children)
        {
            if (child is DesignerItem { IsSelected: true })
            {
                count++;
            }
        }

        selectedCount = count;
        return count;
    }

    /// <summary>
    /// The selection is compared with the one last reported, so an item selected and deselected again in one batch
    /// is no change, and an item that leaves the canvas selected is reported as deselected.
    /// </summary>
    private void RaiseSelectionChangedIfDone()
    {
        if (selectionBatch > 0)
        {
            return;
        }

        var selected = SelectedDesignerItems.ToList();
        var added = selected.Where(x => !reportedSelection.Contains(x)).ToList();
        var removed = reportedSelection.Where(x => !x.IsSelected || !Children.Contains(x)).ToList();
        HasSelectedDesignerItems = selected.Count > 0;

        if (added.Count == 0 && removed.Count == 0)
        {
            return;
        }

        reportedSelection.Clear();
        reportedSelection.UnionWith(selected);
        RaiseEvent(new DesignerSelectionChangedEventArgs(SelectionChangedEvent, this, added, removed, selected));
    }

    private void RefreshAllAdorners()
    {
        foreach (var item in DesignerItems)
        {
            RefreshAdorner(item);
        }

        foreach (var gone in adorners.Keys.Where(x => !Children.Contains(x)).ToList())
        {
            RemoveAdorner(gone);
        }
    }

    /// <summary>
    /// A selected item on an editable canvas shows an adorner: the outline, and the handles while it is the only one.
    /// </summary>
    private void RefreshAdorner(DesignerItem item)
    {
        if (!item.IsSelected || !IsEditingMode || !IsLoaded)
        {
            RemoveAdorner(item);
            return;
        }

        if (adorners.TryGetValue(item, out var existing))
        {
            existing.InvalidateVisual();
            return;
        }

        if (AdornerLayer.GetAdornerLayer(item) is not { } layer)
        {
            return;
        }

        var adorner = new DesignerSelectionAdorner(item, this);
        layer.Add(adorner);
        adorners[item] = adorner;
    }

    private void RemoveAdorner(DesignerItem item)
    {
        if (!adorners.Remove(item, out var adorner))
        {
            return;
        }

        (VisualTreeHelper.GetParent(adorner) as AdornerLayer)?.Remove(adorner);
    }

    private void RemoveAllAdorners()
    {
        foreach (var item in adorners.Keys.ToList())
        {
            RemoveAdorner(item);
        }
    }
}