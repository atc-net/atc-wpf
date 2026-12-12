namespace Atc.Wpf.Components.Flyouts;

/// <summary>
/// A container control that manages multiple flyouts with support for nesting.
/// Place this control at the root level of your window/page to enable flyout functionality.
/// </summary>
[ContentProperty(nameof(Items))]
[DefaultStyleKey]
public partial class FlyoutHost : ItemsControl
{
    private readonly Stack<Flyout> openFlyouts = new();

    /// <summary>
    /// Gets or sets the maximum nesting depth allowed.
    /// </summary>
    [DependencyProperty(DefaultValue = 5)]
    private int maxNestingDepth;

    /// <summary>
    /// Gets the number of currently open flyouts.
    /// </summary>
    [DependencyProperty(DefaultValue = 0)]
    private int openFlyoutCount;

    /// <summary>
    /// Gets whether any flyout is currently open.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool isAnyFlyoutOpen;

    /// <summary>
    /// Initializes a new instance of the <see cref="FlyoutHost"/> class.
    /// </summary>
    public FlyoutHost()
    {
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    /// <summary>
    /// Gets the stack of currently open flyouts.
    /// </summary>
    public IReadOnlyCollection<Flyout> OpenFlyouts => openFlyouts;

    /// <summary>
    /// Gets the topmost open flyout, if any.
    /// </summary>
    public Flyout? TopFlyout
        => openFlyouts.Count > 0 ? openFlyouts.Peek() : null;

    /// <summary>
    /// Gets a value indicating whether as many flyouts are open as <see cref="MaxNestingDepth"/> allows, so the host
    /// refuses another one.
    /// </summary>
    internal bool IsAtMaxNestingDepth
        => openFlyouts.Count >= MaxNestingDepth;

    /// <summary>
    /// Opens the specified flyout.
    /// </summary>
    /// <param name="flyout">The flyout to open.</param>
    /// <returns>True if the flyout was opened; otherwise, false.</returns>
    public bool OpenFlyout(Flyout flyout)
    {
        ArgumentNullException.ThrowIfNull(flyout);

        if (openFlyouts.Contains(flyout))
        {
            return false;
        }

        if (IsAtMaxNestingDepth)
        {
            TraceNestingDepthReached(flyout);
            return false;
        }

        // Subscribe to closing event - unsubscribe first to prevent duplicate handlers
        flyout.Closed -= OnFlyoutClosed;
        flyout.Closed += OnFlyoutClosed;

        openFlyouts.Push(flyout);
        UpdateState();

        flyout.IsOpen = true;
        return true;
    }

    /// <summary>
    /// Closes the topmost flyout.
    /// </summary>
    /// <returns>True if a flyout was closed; otherwise, false.</returns>
    public bool CloseTopFlyout()
    {
        if (openFlyouts.Count == 0)
        {
            return false;
        }

        var topFlyout = openFlyouts.Peek();
        topFlyout.IsOpen = false;
        return true;
    }

    /// <summary>
    /// Closes all open flyouts.
    /// </summary>
    public void CloseAllFlyouts()
    {
        // Close a snapshot (top first). A flyout with a close animation only leaves the stack when its
        // Closed event fires after the animation, so waiting for the stack to empty here would never end.
        foreach (var flyout in openFlyouts.ToArray())
        {
            flyout.IsOpen = false;
        }
    }

    /// <summary>
    /// Closes a specific flyout and all flyouts opened after it.
    /// </summary>
    /// <param name="flyout">The flyout to close.</param>
    public void CloseFlyoutAndDescendants(Flyout flyout)
    {
        ArgumentNullException.ThrowIfNull(flyout);

        var flyoutsToClose = new List<Flyout>();

        foreach (var openFlyout in openFlyouts)
        {
            flyoutsToClose.Add(openFlyout);

            if (openFlyout == flyout)
            {
                break;
            }
        }

        foreach (var flyoutToClose in flyoutsToClose)
        {
            flyoutToClose.IsOpen = false;
        }
    }

    /// <inheritdoc />
    protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnItemsChanged(e);

        // Track flyouts added after the host was created (e.g. by FlyoutService), not only the
        // ones present when it loaded.
        if (e.Action == NotifyCollectionChangedAction.Reset)
        {
            var remaining = Items.OfType<Flyout>().ToList();
            foreach (var flyout in openFlyouts.Where(f => !remaining.Contains(f)).ToList())
            {
                UnsubscribeFromFlyout(flyout);
                RemoveFromOpenFlyouts(flyout);
            }

            foreach (var flyout in remaining)
            {
                SubscribeToFlyout(flyout);
            }

            return;
        }

        if (e.OldItems is not null)
        {
            foreach (var flyout in e.OldItems.OfType<Flyout>())
            {
                UnsubscribeFromFlyout(flyout);
                RemoveFromOpenFlyouts(flyout);
            }
        }

        if (e.NewItems is not null)
        {
            foreach (var flyout in e.NewItems.OfType<Flyout>())
            {
                SubscribeToFlyout(flyout);
            }
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new FlyoutHostAutomationPeer(this);

    /// <inheritdoc />
    protected override bool IsItemItsOwnContainerOverride(object item)
        => item is Flyout;

    /// <inheritdoc />
    protected override DependencyObject GetContainerForItemOverride()
        => new Flyout();

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        // Subscribe to child flyout events
        foreach (var item in Items)
        {
            if (item is Flyout flyout)
            {
                SubscribeToFlyout(flyout);
            }
        }

        // A flyout closed while the host was unloaded is no longer open.
        RemoveClosedFlyouts();
    }

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
    {
        // Unsubscribe from child flyout events. The open flyouts stay open while the host is away (another tab, a
        // move in its window), so it keeps them; the ones closed meanwhile are left out when it loads again.
        foreach (var item in Items)
        {
            if (item is Flyout flyout)
            {
                UnsubscribeFromFlyout(flyout);
            }
        }
    }

    private void RemoveClosedFlyouts()
    {
        if (openFlyouts.All(x => x.IsOpen))
        {
            return;
        }

        // The stack enumerates top first; push the open ones back bottom first to keep their order.
        var stillOpen = openFlyouts
            .Where(x => x.IsOpen)
            .Reverse()
            .ToList();
        openFlyouts.Clear();

        foreach (var flyout in stillOpen)
        {
            openFlyouts.Push(flyout);
        }

        UpdateState();
    }

    private void TraceNestingDepthReached(Flyout flyout)
        => Trace.TraceWarning(
            $"{nameof(FlyoutHost)}: the flyout '{flyout.Header}' was not opened, because {openFlyouts.Count} flyouts " +
            $"are open and {nameof(MaxNestingDepth)} is {MaxNestingDepth}. Raise {nameof(MaxNestingDepth)} or close a " +
            "flyout first.");

    private void SubscribeToFlyout(Flyout flyout)
    {
        // Unsubscribe first: a flyout is subscribed both when it is added and when the host loads.
        UnsubscribeFromFlyout(flyout);
        flyout.Opening += OnFlyoutOpening;
        flyout.Closed += OnFlyoutClosed;
    }

    private void UnsubscribeFromFlyout(Flyout flyout)
    {
        flyout.Opening -= OnFlyoutOpening;
        flyout.Closed -= OnFlyoutClosed;
    }

    private void OnFlyoutOpening(
        object? sender,
        FlyoutOpeningEventArgs e)
    {
        if (sender is not Flyout flyout)
        {
            return;
        }

        // Check nesting depth
        if (IsAtMaxNestingDepth && !openFlyouts.Contains(flyout))
        {
            TraceNestingDepthReached(flyout);
            e.Cancel = true;
            return;
        }

        // Add to stack if not already present
        if (!openFlyouts.Contains(flyout))
        {
            openFlyouts.Push(flyout);
            UpdateState();
        }
    }

    private void OnFlyoutClosed(
        object? sender,
        RoutedEventArgs e)
    {
        if (sender is not Flyout flyout)
        {
            return;
        }

        RemoveFromOpenFlyouts(flyout);
    }

    private void RemoveFromOpenFlyouts(Flyout flyout)
    {
        if (!openFlyouts.Contains(flyout))
        {
            return;
        }

        var tempStack = new Stack<Flyout>();

        while (openFlyouts.Count > 0)
        {
            var current = openFlyouts.Pop();
            if (current == flyout)
            {
                break;
            }

            tempStack.Push(current);
        }

        // Restore remaining flyouts (though typically closed flyout should be on top)
        while (tempStack.Count > 0)
        {
            openFlyouts.Push(tempStack.Pop());
        }

        UpdateState();
    }

    private void UpdateState()
    {
        OpenFlyoutCount = openFlyouts.Count;
        IsAnyFlyoutOpen = openFlyouts.Count > 0;
    }
}