namespace Atc.Wpf.Helpers;

/// <summary>
/// Fades an overlay out when the user has been idle for a while, and back in on the next mouse move, key press or
/// touch: the controls over a video, a picture, a slide show or a kiosk screen.
/// </summary>
/// <remarks>
/// <para>Activity is a mouse move, a mouse button, the wheel or a touch over the watched element
/// (<see cref="WatchElementProperty"/>, by default the overlay's window), or a key press in the window. It is read before
/// any element handles it, so a video surface that swallows the mouse does not keep the overlay hidden. A move to the
/// same position (WPF raises one when the layout under a resting mouse changes) does not count.</para>
/// <para>An overlay is not hidden while the mouse is over it, while a menu or a drop-down from it is open, while the
/// mouse is captured inside it (a slider being dragged), or while it has the keyboard focus from the keyboard (a user
/// who tabbed into it). A click on a button in it does not keep it shown.</para>
/// <para>Hiding animates <see cref="UIElement.Opacity"/> to 0 and sets <see cref="UIElement.IsHitTestVisible"/> to
/// <see langword="false"/>; <see cref="UIElement.Visibility"/> is left alone, so the layout does not jump and UI
/// Automation still finds the controls.</para>
/// <para>All the overlays in a window share one timer and one input hook.</para>
/// </remarks>
/// <example>
/// <code>
/// &lt;Grid x:Name="Root"&gt;
///     &lt;Image Source="{Binding Frame}" /&gt;
///     &lt;Border VerticalAlignment="Bottom"
///             atc:IdleAutoHide.After="0:0:3"
///             atc:IdleAutoHide.WatchElement="{Binding ElementName=Root}"
///             atc:IdleAutoHide.HideCursor="True"&gt;
///         &lt;!-- the controls --&gt;
///     &lt;/Border&gt;
/// &lt;/Grid&gt;
/// </code>
/// </example>
public static class IdleAutoHide
{
    /// <summary>
    /// Identifies the After attached property: how long the user must be idle before the overlay hides;
    /// <see langword="null"/> (the default) or a time not longer than zero switches it off.
    /// </summary>
    public static readonly DependencyProperty AfterProperty = DependencyProperty.RegisterAttached(
        "After",
        typeof(TimeSpan?),
        typeof(IdleAutoHide),
        new PropertyMetadata(defaultValue: null, OnAfterChanged));

    /// <summary>
    /// Identifies the WatchElement attached property: the element whose mouse moves and touches count as activity.
    /// The default (<see langword="null"/>) is the overlay's window.
    /// </summary>
    public static readonly DependencyProperty WatchElementProperty = DependencyProperty.RegisterAttached(
        "WatchElement",
        typeof(UIElement),
        typeof(IdleAutoHide),
        new PropertyMetadata(defaultValue: null, OnSettingChanged));

    /// <summary>
    /// Identifies the HideCursor attached property: whether the mouse cursor is hidden over the watched element while
    /// the overlay is hidden. The default is <see langword="false"/>.
    /// </summary>
    public static readonly DependencyProperty HideCursorProperty = DependencyProperty.RegisterAttached(
        "HideCursor",
        typeof(bool),
        typeof(IdleAutoHide),
        new PropertyMetadata(BooleanBoxes.FalseBox, OnSettingChanged));

    /// <summary>
    /// Identifies the FadeDuration attached property: how long the overlay takes to fade out and in. The default is
    /// 0.2 seconds; <see cref="TimeSpan.Zero"/> shows and hides it at once, as does Windows' setting to show no
    /// animations.
    /// </summary>
    public static readonly DependencyProperty FadeDurationProperty = DependencyProperty.RegisterAttached(
        "FadeDuration",
        typeof(TimeSpan),
        typeof(IdleAutoHide),
        new PropertyMetadata(TimeSpan.FromMilliseconds(200)));

    /// <summary>
    /// The key of the IsShown attached property; set by the watch only.
    /// </summary>
    internal static readonly DependencyPropertyKey IsShownPropertyKey = DependencyProperty.RegisterAttachedReadOnly(
        "IsShown",
        typeof(bool),
        typeof(IdleAutoHide),
        new PropertyMetadata(BooleanBoxes.TrueBox));

    /// <summary>
    /// Identifies the read-only IsShown attached property: whether the overlay is shown (<see langword="true"/>) or
    /// hidden because the user is idle. A trigger or a view model can follow it.
    /// </summary>
    public static readonly DependencyProperty IsShownProperty = IsShownPropertyKey.DependencyProperty;

    private static readonly DependencyProperty OverlayProperty = DependencyProperty.RegisterAttached(
        "Overlay",
        typeof(IdleAutoHideOverlay),
        typeof(IdleAutoHide),
        new PropertyMetadata(defaultValue: null));

    /// <summary>
    /// Gets how long the user must be idle before the element hides.
    /// </summary>
    /// <param name="element">The overlay.</param>
    /// <returns>The idle time, or <see langword="null"/> when it never hides.</returns>
    [AttachedPropertyBrowsableForType(typeof(FrameworkElement))]
    public static TimeSpan? GetAfter(DependencyObject element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return (TimeSpan?)element.GetValue(AfterProperty);
    }

    /// <summary>
    /// Sets how long the user must be idle before the element hides.
    /// </summary>
    /// <param name="element">The overlay.</param>
    /// <param name="value">The idle time; <see langword="null"/> switches it off.</param>
    public static void SetAfter(
        DependencyObject element,
        TimeSpan? value)
    {
        ArgumentNullException.ThrowIfNull(element);
        element.SetValue(AfterProperty, value);
    }

    /// <summary>
    /// Gets the element whose mouse moves and touches count as activity for the overlay.
    /// </summary>
    /// <param name="element">The overlay.</param>
    /// <returns>The watched element, or <see langword="null"/> for the overlay's window.</returns>
    [AttachedPropertyBrowsableForType(typeof(FrameworkElement))]
    public static UIElement? GetWatchElement(DependencyObject element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return (UIElement?)element.GetValue(WatchElementProperty);
    }

    /// <summary>
    /// Sets the element whose mouse moves and touches count as activity for the overlay.
    /// </summary>
    /// <param name="element">The overlay.</param>
    /// <param name="value">The watched element, or <see langword="null"/> for the overlay's window.</param>
    public static void SetWatchElement(
        DependencyObject element,
        UIElement? value)
    {
        ArgumentNullException.ThrowIfNull(element);
        element.SetValue(WatchElementProperty, value);
    }

    /// <summary>
    /// Gets whether the mouse cursor is hidden over the watched element while the overlay is hidden.
    /// </summary>
    /// <param name="element">The overlay.</param>
    /// <returns><see langword="true"/> when the cursor is hidden with the overlay.</returns>
    [AttachedPropertyBrowsableForType(typeof(FrameworkElement))]
    public static bool GetHideCursor(DependencyObject element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return (bool)element.GetValue(HideCursorProperty);
    }

    /// <summary>
    /// Sets whether the mouse cursor is hidden over the watched element while the overlay is hidden.
    /// </summary>
    /// <param name="element">The overlay.</param>
    /// <param name="value"><see langword="true"/> to hide the cursor with the overlay.</param>
    public static void SetHideCursor(
        DependencyObject element,
        bool value)
    {
        ArgumentNullException.ThrowIfNull(element);
        element.SetValue(HideCursorProperty, BooleanBoxes.Box(value));
    }

    /// <summary>
    /// Gets how long the overlay takes to fade out and in.
    /// </summary>
    /// <param name="element">The overlay.</param>
    /// <returns>The fade time.</returns>
    [AttachedPropertyBrowsableForType(typeof(FrameworkElement))]
    public static TimeSpan GetFadeDuration(DependencyObject element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return (TimeSpan)element.GetValue(FadeDurationProperty);
    }

    /// <summary>
    /// Sets how long the overlay takes to fade out and in.
    /// </summary>
    /// <param name="element">The overlay.</param>
    /// <param name="value">The fade time; <see cref="TimeSpan.Zero"/> for none.</param>
    public static void SetFadeDuration(
        DependencyObject element,
        TimeSpan value)
    {
        ArgumentNullException.ThrowIfNull(element);
        element.SetValue(FadeDurationProperty, value);
    }

    /// <summary>
    /// Gets whether the overlay is shown, or hidden because the user is idle.
    /// </summary>
    /// <param name="element">The overlay.</param>
    /// <returns><see langword="true"/> while the overlay is shown.</returns>
    [AttachedPropertyBrowsableForType(typeof(FrameworkElement))]
    public static bool GetIsShown(DependencyObject element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return (bool)element.GetValue(IsShownProperty);
    }

    /// <summary>
    /// Shows the overlay and starts its idle time over, as if the user had moved the mouse: for something the user
    /// should see, such as a new status in the controls.
    /// </summary>
    /// <param name="element">The overlay, with <see cref="AfterProperty"/> set.</param>
    public static void Show(FrameworkElement element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (element.GetValue(OverlayProperty) is IdleAutoHideOverlay { Root: { } root } overlay)
        {
            root.Activate(overlay);
        }
    }

    /// <summary>
    /// Tells the overlays of a window that the user is active, for input WPF does not see: such as the mouse over a
    /// video surface that is a window of its own (not WPF), seen by the app's own hook. Without
    /// <paramref name="screenPosition"/> every overlay of the window shows, as for a key; with it, the overlays whose
    /// watched element is under that point show, as for a mouse move. Each starts its idle time over. Call it on the
    /// window's thread.
    /// </summary>
    /// <param name="element">
    /// The window, or an element in it: the overlays of its presentation source (its window, or an overlay window of
    /// its own) are told. Nothing happens for an element that is not shown or a window without overlays.
    /// </param>
    /// <param name="screenPosition">
    /// Where the mouse is, in screen pixels, or <see langword="null"/> for activity without a place. A move to the
    /// same point as the last one is not activity: WPF raises one when the layout under a resting mouse changes.
    /// </param>
    public static void ReportActivity(
        Visual element,
        Point? screenPosition = null)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (PresentationSource.FromVisual(element)?.RootVisual is not { } rootVisual ||
            IdleAutoHideRoot.Find(rootVisual) is not { } root)
        {
            return;
        }

        if (screenPosition is { } position)
        {
            root.ReportPointerMove(position);
        }
        else
        {
            root.ReportKeyPress();
        }
    }

    private static void OnAfterChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not FrameworkElement element)
        {
            return;
        }

        var isOn = e.NewValue is TimeSpan after &&
                   after > TimeSpan.Zero;

        var overlay = element.GetValue(OverlayProperty) as IdleAutoHideOverlay;

        if (!isOn)
        {
            if (overlay is not null)
            {
                Detach(overlay);
                element.Loaded -= OnLoaded;
                element.Unloaded -= OnUnloaded;
                element.ClearValue(OverlayProperty);
                element.ClearValue(IsShownPropertyKey);
            }

            return;
        }

        if (overlay is null)
        {
            overlay = new IdleAutoHideOverlay(element);
            element.SetValue(OverlayProperty, overlay);
            element.Loaded += OnLoaded;
            element.Unloaded += OnUnloaded;
        }

        if (overlay.Root is { } root)
        {
            // A new idle time starts now.
            root.Activate(overlay);
        }
        else if (element.IsLoaded)
        {
            Attach(overlay);
        }
    }

    private static void OnSettingChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d.GetValue(OverlayProperty) is IdleAutoHideOverlay { Root: { } root } overlay)
        {
            // Shown again with the new setting; the cursor of an old watched element is given back.
            root.Activate(overlay);
        }
    }

    private static void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is FrameworkElement element &&
            element.GetValue(OverlayProperty) is IdleAutoHideOverlay overlay)
        {
            Attach(overlay);
        }
    }

    private static void OnUnloaded(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is FrameworkElement element &&
            element.GetValue(OverlayProperty) is IdleAutoHideOverlay overlay)
        {
            Detach(overlay);
        }
    }

    private static void Attach(IdleAutoHideOverlay overlay)
    {
        if (overlay.Root is not null ||
            PresentationSource.FromVisual(overlay.Element)?.RootVisual is not { } rootVisual)
        {
            return;
        }

        IdleAutoHideRoot.For(rootVisual).Add(overlay);
    }

    private static void Detach(IdleAutoHideOverlay overlay)
        => overlay.Root?.Remove(overlay);
}