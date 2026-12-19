namespace Atc.Wpf.Components.Toolboxes;

/// <summary>
/// A panel to drag new things from, as Visual Studio's Toolbox: icon tabs, a row of categories when the open tab has
/// them, one filter for every tab, and a list per tab grouped by the items' group names. The app gives each item type
/// its look as a <see cref="DataTemplate"/> in the resources around the toolbox (its own <c>Resources</c> too).
/// </summary>
/// <remarks>
/// Pressing an item and moving the pointer past the drag distance starts a <see cref="ToolboxDragSession"/> and lets
/// the mouse go, so the place under the pointer (a canvas, a plan) can take the item and run its own drag. A session
/// nobody takes ends when the button is let go, or with Escape. A double-click or Enter on an item raises
/// <see cref="ItemActivated"/> instead, for a keyboard user to place an item without dragging.
/// </remarks>
public partial class Toolbox
{
    /// <summary>
    /// The resource key of the style of the list's rows, made from the theme's when the toolbox loads.
    /// </summary>
    internal const string ItemContainerStyleKey = "AtcApps.Styles.ToolboxItemContainer";

    /// <summary>
    /// The view model shown; when <see langword="null"/>, the toolbox's <see cref="FrameworkElement.DataContext"/> if
    /// that is a <see cref="ToolboxViewModel"/>.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnViewModelChanged))]
    private ToolboxViewModel? viewModel;

    /// <summary>
    /// The automation id of the filter box; <c>ToolboxFilter</c> by default.
    /// </summary>
    [DependencyProperty(DefaultValue = "ToolboxFilter")]
    private string filterAutomationId;

    /// <summary>
    /// The text shown when the pointer rests on the filter box, such as what can be searched for.
    /// </summary>
    [DependencyProperty]
    private string? filterToolTip;

    /// <summary>
    /// Occurs when an item starts being dragged out; <see cref="ToolboxDragSession.Current"/> is the item.
    /// </summary>
    [RoutedEvent(RoutingStrategy.Bubble, HandlerType = typeof(EventHandler<ToolboxItemEventArgs>))]
    private static readonly RoutedEvent itemDragStarted;

    /// <summary>
    /// Occurs when an item is chosen without a drag, by a double-click or Enter: place it somewhere sensible, such
    /// as the middle of the view.
    /// </summary>
    [RoutedEvent(RoutingStrategy.Bubble, HandlerType = typeof(EventHandler<ToolboxItemEventArgs>))]
    private static readonly RoutedEvent itemActivated;

    private IToolboxItem? pressedItem;
    private Point pressedAt;
    private bool listeningForEnd;

    /// <summary>
    /// Initializes a new instance of the <see cref="Toolbox"/> class.
    /// </summary>
    public Toolbox()
    {
        InitializeComponent();

        // The tab control never takes a data context that is not a toolbox's: no binding errors on the way in.
        TabStrip.DataContext = null;
        TabStrip.ItemContainerGenerator.StatusChanged += OnTabsGenerated;

        // Rows named from the start, also in a toolbox laid out without a window (a view test); on the theme's row
        // style as soon as the toolbox is placed where the theme is found.
        TabStrip.Resources[ItemContainerStyleKey] = CreateRowStyle(theme: null);
        DataContextChanged += (_, _) => ApplyViewModel();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    /// <summary>
    /// Gets the view model the toolbox shows.
    /// </summary>
    internal ToolboxViewModel? ShownViewModel
        => TabStrip.DataContext as ToolboxViewModel;

    /// <summary>
    /// Gets a value indicating whether the toolbox waits for the input that ends a drag session nobody took.
    /// </summary>
    internal bool IsListeningForEnd
        => listeningForEnd;

    /// <summary>
    /// Remembers a press on an item, or on nothing.
    /// </summary>
    /// <param name="item">The item pressed, or <see langword="null"/>.</param>
    /// <param name="point">Where, relative to the toolbox.</param>
    internal void Press(
        IToolboxItem? item,
        Point point)
    {
        pressedItem = item;
        pressedAt = point;
    }

    /// <summary>
    /// Starts a drag session when the pointer has moved past the drag distance from the press on an item.
    /// </summary>
    /// <param name="point">The pointer, relative to the toolbox.</param>
    /// <returns><see langword="true"/> when a session started.</returns>
    internal bool DragTo(Point point)
    {
        if (pressedItem is not { } item)
        {
            return false;
        }

        var moved = point - pressedAt;

        if (System.Math.Abs(moved.X) < SystemParameters.MinimumHorizontalDragDistance &&
            System.Math.Abs(moved.Y) < SystemParameters.MinimumVerticalDragDistance)
        {
            return false;
        }

        pressedItem = null;
        ToolboxDragSession.Start(item);
        RaiseEvent(new ToolboxItemEventArgs(ItemDragStartedEvent, this, item));
        ListenForEnd();
        return true;
    }

    /// <summary>
    /// Raises <see cref="ItemActivated"/> for an item.
    /// </summary>
    /// <param name="item">The item.</param>
    internal void Activate(IToolboxItem item)
    {
        pressedItem = null;
        RaiseEvent(new ToolboxItemEventArgs(ItemActivatedEvent, this, item));
    }

    /// <summary>
    /// Ends a session nobody took, after the target has had the input that ends it.
    /// </summary>
    internal void EndSession()
    {
        StopListening();
        _ = Dispatcher.BeginInvoke(ToolboxDragSession.Cancel, DispatcherPriority.Background);
    }

    /// <inheritdoc />
    protected override void OnVisualParentChanged(DependencyObject oldParent)
    {
        base.OnVisualParentChanged(oldParent);

        if (VisualParent is not null)
        {
            EnsureRowStyle();
        }
    }

    private static void OnViewModelChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((Toolbox)d).ApplyViewModel();

    /// <summary>
    /// The item of the row a press or a click came from; nothing for a group heading or the empty list.
    /// </summary>
    private static IToolboxItem? ItemOf(
        object sender,
        object? source)
        => sender is ItemsControl list &&
           source is DependencyObject element &&
           ItemsControl.ContainerFromElement(list, element) is ListBoxItem { DataContext: IToolboxItem item }
            ? item
            : null;

    private void ApplyViewModel()
        => TabStrip.DataContext = ViewModel ?? DataContext as ToolboxViewModel;

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
        => EnsureRowStyle();

    /// <summary>
    /// A style of its own for the rows, on the theme's: each is named for a screen reader and a test. It is made as soon
    /// as the theme can be found, before the first rows: a row made without it and styled later is thrown away, and the
    /// theme's row style then looks for a list the row is no longer in. The alignments are set here for the same reason.
    /// </summary>
    private void EnsureRowStyle()
    {
        var theme = TryFindResource(typeof(ListBoxItem)) as Style;

        if (TabStrip.Resources[ItemContainerStyleKey] is Style existing &&
            (existing.BasedOn is not null || theme is null))
        {
            return;
        }

        TabStrip.Resources[ItemContainerStyleKey] = CreateRowStyle(theme);
    }

    private static Style CreateRowStyle(Style? theme)
    {
        var row = new Style(typeof(ListBoxItem), theme);
        row.Setters.Add(new Setter(AutomationProperties.AutomationIdProperty, new Binding(nameof(IToolboxItem.AutomationId))));
        row.Setters.Add(new Setter(AutomationProperties.NameProperty, new Binding(nameof(IToolboxItem.Title))));
        row.Setters.Add(new Setter(ToolTipProperty, new Binding(nameof(IToolboxItem.ToolTip))));
        row.Setters.Add(new Setter(HorizontalContentAlignmentProperty, HorizontalAlignment.Stretch));
        row.Setters.Add(new Setter(VerticalContentAlignmentProperty, VerticalAlignment.Center));
        return row;
    }

    /// <summary>
    /// The tabs are named here rather than by a style of their own: WPF re-styles the tabs it throws away (when the
    /// tabs are shown anew), and the theme's tab style then looks for a tab control the tab is no longer in.
    /// </summary>
    private void OnTabsGenerated(
        object? sender,
        EventArgs e)
    {
        if (TabStrip.ItemContainerGenerator.Status != GeneratorStatus.ContainersGenerated)
        {
            return;
        }

        foreach (var tab in TabStrip.Items.OfType<ToolboxTab>())
        {
            if (TabStrip.ItemContainerGenerator.ContainerFromItem(tab) is TabItem container)
            {
                AutomationProperties.SetAutomationId(container, tab.AutomationId);
                AutomationProperties.SetName(container, tab.Title);
                container.ToolTip = tab.Title;
            }
        }
    }

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
    {
        pressedItem = null;
        StopListening();
    }

    private void OnItemPressed(
        object sender,
        MouseButtonEventArgs e)
        => Press(ItemOf(sender, e.OriginalSource), e.GetPosition(this));

    private void OnItemMoved(
        object sender,
        MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed)
        {
            pressedItem = null;
            return;
        }

        if (DragTo(e.GetPosition(this)))
        {
            // Let the mouse go (the list holds it while the button is down), so the moves reach what is under the pointer.
            _ = Mouse.Capture(null);
        }
    }

    private void OnItemReleased(
        object sender,
        MouseButtonEventArgs e)
        => pressedItem = null;

    private void OnItemDoubleClick(
        object sender,
        MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left &&
            ItemOf(sender, e.OriginalSource) is { } item)
        {
            Activate(item);
            e.Handled = true;
        }
    }

    private void OnItemKeyDown(
        object sender,
        KeyEventArgs e)
    {
        if (e.Key == Key.Enter &&
            Keyboard.Modifiers == ModifierKeys.None &&
            e.OriginalSource is ListBoxItem { DataContext: IToolboxItem item })
        {
            Activate(item);
            e.Handled = true;
        }
    }

    /// <summary>
    /// A session nobody took ends when the button is let go, when a move shows it was let go outside the app, or with
    /// Escape; each after the place under the pointer has had that input.
    /// </summary>
    private void ListenForEnd()
    {
        if (listeningForEnd)
        {
            return;
        }

        listeningForEnd = true;
        InputManager.Current.PostProcessInput += OnInputProcessed;
    }

    private void StopListening()
    {
        if (!listeningForEnd)
        {
            return;
        }

        listeningForEnd = false;
        InputManager.Current.PostProcessInput -= OnInputProcessed;
    }

    private void OnInputProcessed(
        object sender,
        ProcessInputEventArgs e)
    {
        var ends = e.StagingItem.Input switch
        {
            MouseButtonEventArgs { ChangedButton: MouseButton.Left, ButtonState: MouseButtonState.Released } => true,
            MouseEventArgs { RoutedEvent: var routed } when routed == Mouse.MouseMoveEvent => Mouse.LeftButton == MouseButtonState.Released,
            KeyEventArgs { Key: Key.Escape, IsDown: true } => true,
            _ => false,
        };

        if (ends)
        {
            EndSession();
        }
    }
}