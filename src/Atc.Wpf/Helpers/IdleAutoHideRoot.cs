namespace Atc.Wpf.Helpers;

/// <summary>
/// Watches one window (or other root visual) for the overlays with <see cref="IdleAutoHide.AfterProperty"/> in it: one
/// input hook and one timer for all of them.
/// </summary>
internal sealed class IdleAutoHideRoot
{
    private static readonly DependencyProperty WatchProperty = DependencyProperty.RegisterAttached(
        "IdleAutoHideWatch",
        typeof(IdleAutoHideRoot),
        typeof(IdleAutoHideRoot),
        new PropertyMetadata(defaultValue: null));

    private readonly Visual root;
    private readonly List<IdleAutoHideOverlay> overlays = [];
    private readonly Dictionary<FrameworkElement, HiddenCursor> hiddenCursors = [];
    private readonly DispatcherTimer timer;
    private readonly InputManager inputManager;
    private Point? lastPointer;
    private bool lastPressWasKey;

    private IdleAutoHideRoot(Visual root)
    {
        this.root = root;
        inputManager = InputManager.Current;
        timer = new DispatcherTimer(DispatcherPriority.Normal, root.Dispatcher);
        timer.Tick += OnTick;
        inputManager.PreProcessInput += OnPreProcessInput;
    }

    /// <summary>Gets the overlays watched, for tests.</summary>
    internal IReadOnlyList<IdleAutoHideOverlay> Overlays => overlays;

    /// <summary>Gets the watch of a root visual, made when the first overlay in it is loaded.</summary>
    /// <param name="root">The root visual of the overlay's presentation source (its window).</param>
    /// <returns>The watch.</returns>
    public static IdleAutoHideRoot For(Visual root)
    {
        if (root.GetValue(WatchProperty) is IdleAutoHideRoot watch)
        {
            return watch;
        }

        watch = new IdleAutoHideRoot(root);
        root.SetValue(WatchProperty, watch);
        return watch;
    }

    /// <summary>Gets the watch of a root visual, if there is one.</summary>
    /// <param name="root">The root visual.</param>
    /// <returns>The watch, or <see langword="null"/>.</returns>
    internal static IdleAutoHideRoot? Find(Visual root)
        => root.GetValue(WatchProperty) as IdleAutoHideRoot;

    /// <summary>
    /// Gets whether <paramref name="element"/> is <paramref name="ancestor"/> or inside it, also through the popups,
    /// menus and tooltips that belong to it.
    /// </summary>
    /// <param name="element">The element to look up from.</param>
    /// <param name="ancestor">The element to look for.</param>
    /// <param name="throughPopup">Whether the way up went through a popup, menu or tooltip.</param>
    /// <returns><see langword="true"/> when the element is inside the ancestor.</returns>
    internal static bool IsInside(
        DependencyObject? element,
        DependencyObject ancestor,
        out bool throughPopup)
    {
        throughPopup = false;

        for (var depth = 0; element is not null && depth < 1000; depth++)
        {
            if (ReferenceEquals(element, ancestor))
            {
                return true;
            }

            element = GetParent(element, ref throughPopup);
        }

        return false;
    }

    public void Add(IdleAutoHideOverlay overlay)
    {
        overlay.Root = this;
        overlays.Add(overlay);
        overlay.LastActive = Stopwatch.GetTimestamp();
        SetShown(overlay, shown: true, animate: false);
        Schedule();
    }

    public void Remove(IdleAutoHideOverlay overlay)
    {
        SetShown(overlay, shown: true, animate: false);
        overlays.Remove(overlay);
        overlay.Root = null;

        if (overlays.Count > 0)
        {
            return;
        }

        timer.Stop();
        timer.Tick -= OnTick;
        inputManager.PreProcessInput -= OnPreProcessInput;
        root.ClearValue(WatchProperty);
    }

    /// <summary>Shows the overlay, if it is hidden, and starts its idle time over.</summary>
    /// <param name="overlay">The overlay.</param>
    public void Activate(IdleAutoHideOverlay overlay)
    {
        overlay.LastActive = Stopwatch.GetTimestamp();

        if (!overlay.IsShown)
        {
            SetShown(overlay, shown: true, animate: true);
        }
        else
        {
            // A new watched element or cursor setting: the cursor follows when it hides next time.
            RestoreCursor(overlay);
        }

        Schedule();
    }

    /// <summary>The mouse moved to a point on the screen (in device pixels).</summary>
    /// <param name="screenPosition">The mouse position on the screen.</param>
    internal void ReportPointerMove(Point screenPosition)
    {
        // WPF raises a move for a resting mouse when the layout under it changes; that is not the user.
        if (lastPointer == screenPosition)
        {
            return;
        }

        lastPointer = screenPosition;
        ActivateOver(screenPosition);
    }

    /// <summary>A key was pressed in the window: every overlay in it shows.</summary>
    internal void ReportKeyPress()
    {
        foreach (var overlay in overlays.ToArray())
        {
            Activate(overlay);
        }
    }

    /// <summary>Checks the overlays now instead of when the timer is due, for tests.</summary>
    internal void CheckNow()
        => OnTick(this, EventArgs.Empty);

    private static DependencyObject? GetParent(
        DependencyObject element,
        ref bool throughPopup)
    {
        switch (element)
        {
            case ContextMenu contextMenu:
                throughPopup = true;
                return contextMenu.PlacementTarget;
            case ToolTip toolTip:
                throughPopup = true;
                return toolTip.PlacementTarget;
        }

        // The content of a popup (a drop-down, a sub menu) is the logical child of the popup.
        if (LogicalTreeHelper.GetParent(element) is Popup popup)
        {
            throughPopup = true;
            return popup;
        }

        var parent = element is Visual or Visual3D
            ? VisualTreeHelper.GetParent(element)
            : null;

        parent ??= LogicalTreeHelper.GetParent(element);

        if (parent is null &&
            element is Popup { PlacementTarget: { } placementTarget })
        {
            return placementTarget;
        }

        return parent;
    }

    private static bool IsOver(
        UIElement element,
        Point screenPosition)
    {
        if (!element.IsVisible ||
            PresentationSource.FromVisual(element) is null)
        {
            return false;
        }

        var point = element.PointFromScreen(screenPosition);
        return new Rect(element.RenderSize).Contains(point);
    }

    /// <summary>
    /// The overlay stays while the user is using it, even when the idle time is over.
    /// </summary>
    private bool IsKeptShown(IdleAutoHideOverlay overlay)
    {
        var element = overlay.Element;

        if (element.IsMouseOver ||
            IsInside(Mouse.Captured as DependencyObject, element, out _))
        {
            return true;
        }

        if (!IsInside(Keyboard.FocusedElement as DependencyObject, element, out var inPopup))
        {
            return false;
        }

        // An open menu or drop-down keeps it; a button that kept the focus after a click does not.
        return inPopup ||
               lastPressWasKey;
    }

    private UIElement? GetWatchedElement(IdleAutoHideOverlay overlay)
        => IdleAutoHide.GetWatchElement(overlay.Element) ?? root as UIElement;

    private void OnPreProcessInput(
        object sender,
        PreProcessInputEventArgs e)
    {
        var input = e.StagingItem.Input;
        var routedEvent = input.RoutedEvent;

        // Like a browser's focus-visible: the focus counts as the keyboard's until a button or a finger is pressed.
        if (routedEvent == Keyboard.PreviewKeyDownEvent)
        {
            lastPressWasKey = true;
        }
        else if (routedEvent == Mouse.PreviewMouseDownEvent ||
                 routedEvent == UIElement.PreviewTouchDownEvent ||
                 routedEvent == Stylus.PreviewStylusDownEvent)
        {
            lastPressWasKey = false;
        }

        if (routedEvent is null ||
            !IsInputInside(input))
        {
            return;
        }

        if (routedEvent == Keyboard.PreviewKeyDownEvent)
        {
            ReportKeyPress();
            return;
        }

        Func<IInputElement, Point>? getPosition = input switch
        {
            TouchEventArgs touch when routedEvent == UIElement.PreviewTouchDownEvent ||
                                      routedEvent == UIElement.PreviewTouchMoveEvent
                => x => touch.GetTouchPoint(x).Position,
            MouseEventArgs mouse when routedEvent == Mouse.PreviewMouseMoveEvent ||
                                      routedEvent == Mouse.PreviewMouseDownEvent ||
                                      routedEvent == Mouse.PreviewMouseWheelEvent
                => mouse.GetPosition,
            _ => null,
        };

        if (getPosition is null ||
            !TryGetScreenPosition(getPosition, out var screenPosition))
        {
            return;
        }

        if (routedEvent == Mouse.PreviewMouseMoveEvent)
        {
            ReportPointerMove(screenPosition);
        }
        else
        {
            ActivateOver(screenPosition);
        }
    }

    private bool IsInputInside(InputEventArgs input)
    {
        if (input.Source is DependencyObject source)
        {
            return IsInside(source, root, out _);
        }

        // A user's input gets its source only after it has been pre-processed: the window it came to (the event's own
        // or the device's) tells where it is. That is also cheap for input to other windows.
        var presentationSource = (input as KeyEventArgs)?.InputSource ?? input.Device?.ActiveSource;
        return presentationSource?.RootVisual is { } rootVisual &&
               IsInside(rootVisual, root, out _);
    }

    private bool TryGetScreenPosition(
        Func<IInputElement, Point> getPosition,
        out Point screenPosition)
    {
        screenPosition = default;

        if (root is not UIElement rootElement ||
            PresentationSource.FromVisual(rootElement) is null)
        {
            return false;
        }

        screenPosition = rootElement.PointToScreen(getPosition(rootElement));
        return true;
    }

    private void ActivateOver(Point screenPosition)
    {
        foreach (var overlay in overlays.ToArray())
        {
            if (GetWatchedElement(overlay) is { } watched &&
                IsOver(watched, screenPosition))
            {
                Activate(overlay);
            }
        }
    }

    private void OnTick(
        object? sender,
        EventArgs e)
    {
        timer.Stop();

        var now = Stopwatch.GetTimestamp();

        foreach (var overlay in overlays.ToArray())
        {
            if (!overlay.IsShown ||
                IdleAutoHide.GetAfter(overlay.Element) is not { } after ||
                Stopwatch.GetElapsedTime(overlay.LastActive, now) < after)
            {
                continue;
            }

            if (IsKeptShown(overlay))
            {
                overlay.LastActive = now;
            }
            else
            {
                SetShown(overlay, shown: false, animate: true);
            }
        }

        Schedule();
    }

    /// <summary>
    /// The timer runs until the first shown overlay is due; with every overlay hidden it stops, and input starts it.
    /// </summary>
    private void Schedule()
    {
        if (timer.IsEnabled)
        {
            // It ticks early at the worst, and then schedules itself again.
            return;
        }

        TimeSpan? next = null;
        var now = Stopwatch.GetTimestamp();

        foreach (var overlay in overlays)
        {
            if (!overlay.IsShown ||
                IdleAutoHide.GetAfter(overlay.Element) is not { } after)
            {
                continue;
            }

            var remaining = after - Stopwatch.GetElapsedTime(overlay.LastActive, now);
            if (next is null ||
                remaining < next)
            {
                next = remaining;
            }
        }

        if (next is null)
        {
            return;
        }

        timer.Interval = next.Value > TimeSpan.FromMilliseconds(1)
            ? next.Value
            : TimeSpan.FromMilliseconds(1);
        timer.Start();
    }

    private void SetShown(
        IdleAutoHideOverlay overlay,
        bool shown,
        bool animate)
    {
        var element = overlay.Element;
        var fade = animate && SystemParameters.ClientAreaAnimation
            ? IdleAutoHide.GetFadeDuration(element)
            : TimeSpan.Zero;

        if (shown)
        {
            if (!overlay.IsShown)
            {
                element.SetCurrentValue(UIElement.IsHitTestVisibleProperty, BooleanBoxes.Box(overlay.WasHitTestVisible));
            }

            overlay.IsShown = true;
            element.ClearValue(IdleAutoHide.IsShownPropertyKey);
            RestoreCursor(overlay);

            if (fade > TimeSpan.Zero)
            {
                var fadeIn = new DoubleAnimation
                {
                    To = (double)element.GetAnimationBaseValue(UIElement.OpacityProperty),
                    Duration = fade,
                    FillBehavior = FillBehavior.Stop,
                };
                fadeIn.Freeze();
                element.BeginAnimation(UIElement.OpacityProperty, fadeIn);
            }
            else
            {
                element.BeginAnimation(UIElement.OpacityProperty, animation: null);
            }

            return;
        }

        overlay.IsShown = false;
        overlay.WasHitTestVisible = element.IsHitTestVisible;
        element.SetCurrentValue(UIElement.IsHitTestVisibleProperty, BooleanBoxes.FalseBox);
        element.SetValue(IdleAutoHide.IsShownPropertyKey, BooleanBoxes.FalseBox);

        var fadeOut = new DoubleAnimation
        {
            To = 0,
            Duration = fade,
            FillBehavior = FillBehavior.HoldEnd,
        };
        fadeOut.Freeze();
        element.BeginAnimation(UIElement.OpacityProperty, fadeOut);

        if (IdleAutoHide.GetHideCursor(element) &&
            GetWatchedElement(overlay) is FrameworkElement watched)
        {
            HideCursor(overlay, watched);
        }
    }

    /// <summary>
    /// More overlays can hide the cursor of the same element; it comes back when the last of them shows.
    /// </summary>
    private void HideCursor(
        IdleAutoHideOverlay overlay,
        FrameworkElement watched)
    {
        if (overlay.CursorHiddenOn is not null)
        {
            return;
        }

        if (hiddenCursors.TryGetValue(watched, out var hidden))
        {
            hidden.Count++;
        }
        else
        {
            hiddenCursors[watched] = new HiddenCursor(watched.Cursor, watched.ForceCursor);
            watched.SetCurrentValue(FrameworkElement.CursorProperty, Cursors.None);
            watched.SetCurrentValue(FrameworkElement.ForceCursorProperty, BooleanBoxes.TrueBox);
            Mouse.UpdateCursor();
        }

        overlay.CursorHiddenOn = watched;
    }

    private void RestoreCursor(IdleAutoHideOverlay overlay)
    {
        if (overlay.CursorHiddenOn is not { } watched)
        {
            return;
        }

        overlay.CursorHiddenOn = null;

        if (!hiddenCursors.TryGetValue(watched, out var hidden))
        {
            return;
        }

        hidden.Count--;

        if (hidden.Count > 0)
        {
            return;
        }

        hiddenCursors.Remove(watched);

        // What the app set while the cursor was hidden (a busy cursor) is the app's: only what was written here goes back.
        if (ReferenceEquals(watched.Cursor, Cursors.None))
        {
            watched.SetCurrentValue(FrameworkElement.CursorProperty, hidden.Cursor);
        }

        if (watched.ForceCursor)
        {
            watched.SetCurrentValue(FrameworkElement.ForceCursorProperty, BooleanBoxes.Box(hidden.ForceCursor));
        }

        Mouse.UpdateCursor();
    }

    private sealed class HiddenCursor(
        Cursor? cursor,
        bool forceCursor)
    {
        public Cursor? Cursor { get; } = cursor;

        public bool ForceCursor { get; } = forceCursor;

        public int Count { get; set; } = 1;
    }
}