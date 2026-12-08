namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Many <see cref="TimeLane"/>s over one <see cref="TimeViewport"/>: a header column, a <see cref="TimeRuler"/>, one
/// playhead and one now line across every lane, zoom buttons, keys, and virtualization for long lists.
/// </summary>
/// <remarks>
/// <para>
/// An item that is not a <see cref="TimeLane"/> gets one; bind its data with <see cref="ItemsControl.ItemContainerStyle"/>
/// setters, such as <c>&lt;Setter Property="Ranges" Value="{Binding Gaps}" /&gt;</c>. Its header is the item, or the
/// property <see cref="HeaderMemberPath"/> names.
/// </para>
/// <para>
/// The view gives every lane its viewport, playhead, seek command, header column, height, spacing, label mode, wheel
/// zoom keys and brushes; a value the lane has of its own (set on it, or by a setter of the item container style) wins.
/// Inside a view the lanes draw no playhead of their own, run no now timer, follow nothing and take no keyboard focus:
/// the view does that once for all of them. The plain wheel scrolls the list; Ctrl and the wheel zoom
/// (<see cref="WheelZoomModifiers"/>), Shift and the wheel pan.
/// </para>
/// <para>
/// Keys, with the focus on the view: Left and Right pan, Ctrl+Left and Ctrl+Right go to the previous and next band of
/// the lanes there are (with virtualization, those on screen and just around it), + and - zoom about the playhead,
/// 0 shows the whole extent, Home and End go to its ends, Enter seeks at the playhead, Up, Down, Page Up and Page Down
/// scroll the lanes.
/// </para>
/// </remarks>
[TemplatePart(Name = PartRuler, Type = typeof(TimeRuler))]
[TemplatePart(Name = PartScrollViewer, Type = typeof(ScrollViewer))]
[TemplatePart(Name = PartOverlay, Type = typeof(Decorator))]
[TemplatePart(Name = PartZoomButtons, Type = typeof(Panel))]
[DefaultStyleKey]
public sealed partial class TimeLaneView : ItemsControl
{
    /// <summary>
    /// Identifies the <see cref="TimeClicked"/> routed event, the one a lane raises.
    /// </summary>
    public static readonly RoutedEvent TimeClickedEvent = TimeLane.TimeClickedEvent.AddOwner(typeof(TimeLaneView));

    /// <summary>
    /// Identifies the <see cref="HoverToolTipOpening"/> routed event, the one a lane raises.
    /// </summary>
    public static readonly RoutedEvent HoverToolTipOpeningEvent = TimeLane.HoverToolTipOpeningEvent.AddOwner(typeof(TimeLaneView));

    /// <summary>
    /// Identifies the <see cref="TimeContextMenuOpening"/> routed event, the one a lane raises.
    /// </summary>
    public static readonly RoutedEvent TimeContextMenuOpeningEvent = TimeLane.TimeContextMenuOpeningEvent.AddOwner(typeof(TimeLaneView));

    private const string PartRuler = "PART_Ruler";
    private const string PartScrollViewer = "PART_ScrollViewer";
    private const string PartOverlay = "PART_Overlay";
    private const string PartZoomButtons = "PART_ZoomButtons";

    private static readonly DependencyPropertyKey LaneMarginPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(LaneMargin),
        typeof(Thickness),
        typeof(TimeLaneView),
        new PropertyMetadata(new Thickness(0, 0, 0, 4)));

    private readonly TimeLaneViewOverlay overlay;
    private ScrollViewer? scrollViewer;
    private Decorator? overlayHost;
    private TimeRuler? ruler;
    private Panel? zoomButtons;
    private DispatcherTimer? nowTimer;
    private ICommand? zoomInCommand;
    private ICommand? zoomOutCommand;
    private ICommand? resetZoomCommand;
    private ICommand? nextRangeCommand;
    private ICommand? previousRangeCommand;

    /// <summary>
    /// The time scale every lane and the ruler share; each view has a viewport of its own (today) until one is set.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnViewportChanged))]
    private TimeViewport? viewport;

    /// <summary>
    /// The width of the header column at the lanes' leading edge; 160 by default, 0 shows no headers.
    /// </summary>
    [DependencyProperty(DefaultValue = 160d, PropertyChangedCallback = nameof(OnTimeColumnChanged))]
    private double headerWidth;

    /// <summary>
    /// The template of each lane's header; without one the header is shown as it is (text for a string).
    /// </summary>
    [DependencyProperty]
    private DataTemplate? headerTemplate;

    /// <summary>
    /// The path of the item property shown as the lane's header; without one the item itself is the header.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnHeaderMemberPathChanged))]
    private string? headerMemberPath;

    /// <summary>
    /// Where the ruler is: above the lanes (the default), below them, or nowhere.
    /// </summary>
    [DependencyProperty(DefaultValue = TimeRulerPlacement.Top)]
    private TimeRulerPlacement rulerPlacement;

    /// <summary>
    /// The height of each lane; 36 by default.
    /// </summary>
    [DependencyProperty(DefaultValue = 36d)]
    private double laneHeight;

    /// <summary>
    /// The space below each lane; 4 by default.
    /// </summary>
    [DependencyProperty(DefaultValue = 4d, PropertyChangedCallback = nameof(OnLaneSpacingChanged))]
    private double laneSpacing;

    /// <summary>
    /// The playhead, drawn once across every lane; <see langword="null"/> (the default) draws none. A click on a lane
    /// sets it (or runs <see cref="SeekCommand"/>).
    /// </summary>
    [DependencyProperty(
        MetadataType = DependencyPropertyMetadataType.FrameworkPropertyMetadata,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnPositionChanged))]
    private DateTimeOffset? position;

    /// <summary>
    /// The now line, drawn once across every lane; <see langword="null"/> (the default) draws none.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnOverlayChanged))]
    private DateTimeOffset? now;

    /// <summary>
    /// When set, <see cref="Now"/> is set to the current time on this interval while the view is loaded.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnNowRefreshIntervalChanged))]
    private TimeSpan? nowRefreshInterval;

    /// <summary>
    /// Whether the visible window follows <see cref="Position"/>: not at all (the default), a page at a time, or with
    /// the playhead in the middle.
    /// </summary>
    [DependencyProperty(DefaultValue = TimePlayheadFollow.None, PropertyChangedCallback = nameof(OnPositionChanged))]
    private TimePlayheadFollow playheadFollow;

    /// <summary>
    /// The command a seek runs, with the time as its parameter; without one a seek sets <see cref="Position"/>.
    /// </summary>
    [DependencyProperty]
    private ICommand? seekCommand;

    /// <summary>
    /// How far before a band's start the next and previous band commands put the playhead; 1 second by default.
    /// </summary>
    [DependencyProperty(DefaultValueExpression = "TimeSpan.FromSeconds(1)")]
    private TimeSpan navigationLeadIn;

    /// <summary>
    /// How the ruler and the hover tool tips write time: clock times in the viewport's time zone (the default), or the
    /// time elapsed since the viewport's minimum.
    /// </summary>
    [DependencyProperty(DefaultValue = TimeRulerLabelMode.Clock)]
    private TimeRulerLabelMode labelMode;

    /// <summary>
    /// The modifier keys the wheel zooms with over a lane; Ctrl by default, so the plain wheel scrolls the lanes.
    /// </summary>
    [DependencyProperty(DefaultValue = ModifierKeys.Control)]
    private ModifierKeys wheelZoomModifiers;

    /// <summary>
    /// The brush of the lanes' background ranges.
    /// </summary>
    [DependencyProperty]
    private Brush? rangeBrush;

    /// <summary>
    /// The brush of the lanes' bands.
    /// </summary>
    [DependencyProperty]
    private Brush? bandBrush;

    /// <summary>
    /// The brush of the lanes' value bars.
    /// </summary>
    [DependencyProperty]
    private Brush? valueBrush;

    /// <summary>
    /// The brush of the lanes' unmeasured values.
    /// </summary>
    [DependencyProperty]
    private Brush? missingValueBrush;

    /// <summary>
    /// The brush of the lanes' markers.
    /// </summary>
    [DependencyProperty]
    private Brush? markerBrush;

    /// <summary>
    /// The brush of the playhead.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnOverlayChanged))]
    private Brush? playheadBrush;

    /// <summary>
    /// The brush of the now line.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnOverlayChanged))]
    private Brush? nowBrush;

    /// <summary>
    /// A brush per category for the lanes' ranges, bands and markers; a category without one takes the layer's brush.
    /// </summary>
    [DependencyProperty]
    private IReadOnlyDictionary<string, Brush>? categoryBrushes;

    /// <summary>
    /// Whether the zoom in, zoom out and zoom to fit buttons are shown in the ruler's header corner; off by default.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool showZoomButtons;

    static TimeLaneView()
    {
        OverrideDefaultStyleKey();
        StyleCheck.Register(typeof(TimeLaneView));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TimeLaneView"/> class.
    /// </summary>
    public TimeLaneView()
    {
        overlay = new TimeLaneViewOverlay(this);

        // A viewport of its own, not one shared by every view through the property's default; a binding still wins.
        SetCurrentValue(ViewportProperty, new TimeViewport());
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    /// <summary>
    /// Occurs when a lane is clicked to seek, before the playhead moves; handle it to stop that.
    /// </summary>
    public event EventHandler<TimeLaneHitEventArgs> TimeClicked
    {
        add => AddHandler(TimeClickedEvent, value);
        remove => RemoveHandler(TimeClickedEvent, value);
    }

    /// <summary>
    /// Occurs when a lane's hover tool tip is about to show or change; set its content here.
    /// </summary>
    public event EventHandler<TimeLaneHoverEventArgs> HoverToolTipOpening
    {
        add => AddHandler(HoverToolTipOpeningEvent, value);
        remove => RemoveHandler(HoverToolTipOpeningEvent, value);
    }

    /// <summary>
    /// Occurs on a right-click on a lane; set a menu to open it at the mouse.
    /// </summary>
    public event EventHandler<TimeLaneContextMenuEventArgs> TimeContextMenuOpening
    {
        add => AddHandler(TimeContextMenuOpeningEvent, value);
        remove => RemoveHandler(TimeContextMenuOpeningEvent, value);
    }

    /// <summary>
    /// Gets the command that zooms in about the playhead (or the middle).
    /// </summary>
    public ICommand ZoomInCommand
        => zoomInCommand ??= new RelayCommand(() => ZoomAboutPlayhead(0.5), () => Viewport is not null);

    /// <summary>
    /// Gets the command that zooms out about the playhead (or the middle).
    /// </summary>
    public ICommand ZoomOutCommand
        => zoomOutCommand ??= new RelayCommand(() => ZoomAboutPlayhead(2), () => Viewport is not null);

    /// <summary>
    /// Gets the command that shows the whole extent.
    /// </summary>
    public ICommand ResetZoomCommand
        => resetZoomCommand ??= new RelayCommand(() => Viewport?.Reset(), () => Viewport is not null);

    /// <summary>
    /// Gets the command that seeks to the start of the next band of the lanes there are,
    /// <see cref="NavigationLeadIn"/> before it.
    /// </summary>
    public ICommand NextRangeCommand
        => nextRangeCommand ??= new RelayCommand(() => GoToRange(next: true), () => Viewport is not null);

    /// <summary>
    /// Gets the command that seeks to the start of the previous band of the lanes there are,
    /// <see cref="NavigationLeadIn"/> before it.
    /// </summary>
    public ICommand PreviousRangeCommand
        => previousRangeCommand ??= new RelayCommand(() => GoToRange(next: false), () => Viewport is not null);

    /// <summary>
    /// Gets the margin each lane gets: <see cref="LaneSpacing"/> below it.
    /// </summary>
    internal static DependencyProperty LaneMarginProperty
        => LaneMarginPropertyKey.DependencyProperty;

    /// <summary>
    /// Gets the margin each lane gets.
    /// </summary>
    internal Thickness LaneMargin
        => (Thickness)GetValue(LaneMarginProperty);

    /// <summary>
    /// Gets the element the playhead and the now line are drawn on, for tests.
    /// </summary>
    internal TimeLaneViewOverlay Overlay => overlay;

    /// <summary>
    /// Gets the ruler of the template, for tests.
    /// </summary>
    internal TimeRuler? Ruler => ruler;

    /// <summary>
    /// Gets the scroll viewer of the template, for tests.
    /// </summary>
    internal ScrollViewer? LaneScrollViewer => scrollViewer;

    /// <summary>
    /// Gets the panel of zoom buttons of the template, for the automation peer.
    /// </summary>
    internal Panel? ZoomButtons => zoomButtons;

    /// <summary>
    /// Gets a value indicating whether the now timer runs, for tests.
    /// </summary>
    internal bool IsNowTimerRunning => nowTimer?.IsEnabled == true;

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        if (scrollViewer is not null)
        {
            scrollViewer.ScrollChanged -= OnScrollChanged;
            scrollViewer.SizeChanged -= OnScrollViewerSizeChanged;
        }

        if (overlayHost is not null)
        {
            overlayHost.Child = null;
        }

        base.OnApplyTemplate();

        scrollViewer = GetTemplateChild(PartScrollViewer) as ScrollViewer;
        overlayHost = GetTemplateChild(PartOverlay) as Decorator;
        ruler = GetTemplateChild(PartRuler) as TimeRuler;
        zoomButtons = GetTemplateChild(PartZoomButtons) as Panel;

        if (scrollViewer is not null)
        {
            scrollViewer.ScrollChanged += OnScrollChanged;
            scrollViewer.SizeChanged += OnScrollViewerSizeChanged;
        }

        if (overlayHost is not null)
        {
            overlayHost.Child = overlay;
        }

        UpdateTimeColumn();
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new TimeLaneViewAutomationPeer(this);

    private static void OnViewportChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var view = (TimeLaneView)d;

        if (e.OldValue is TimeViewport oldViewport)
        {
            WeakEventManager<TimeViewport, EventArgs>.RemoveHandler(oldViewport, nameof(TimeViewport.Changed), view.OnViewportWindowChanged);
        }

        if (e.NewValue is TimeViewport newViewport)
        {
            WeakEventManager<TimeViewport, EventArgs>.AddHandler(newViewport, nameof(TimeViewport.Changed), view.OnViewportWindowChanged);
        }

        view.overlay.InvalidateVisual();
    }

    private static void OnTimeColumnChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((TimeLaneView)d).UpdateTimeColumn();

    private static void OnHeaderMemberPathChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((TimeLaneView)d).GiveHeadersAgain();

    private static void OnLaneSpacingChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var spacing = e.NewValue is double value && double.IsFinite(value) && value > 0 ? value : 0;
        d.SetValue(LaneMarginPropertyKey, new Thickness(0, 0, 0, spacing));
    }

    private static void OnPositionChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var view = (TimeLaneView)d;
        view.FollowPosition();
        view.overlay.InvalidateVisual();
    }

    private static void OnOverlayChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((TimeLaneView)d).overlay.InvalidateVisual();

    private static void OnNowRefreshIntervalChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((TimeLaneView)d).UpdateNowTimer();

    // The window, the extent or the time zone changed; the viewport may be changed from another thread.
    private void OnViewportWindowChanged(
        object? sender,
        EventArgs e)
    {
        if (CheckAccess())
        {
            overlay.InvalidateVisual();
        }
        else
        {
            _ = Dispatcher.BeginInvoke(overlay.InvalidateVisual);
        }
    }

    private void OnScrollChanged(
        object sender,
        ScrollChangedEventArgs e)
    {
        if (e.ViewportWidthChange != 0 || e.ExtentWidthChange != 0)
        {
            UpdateTimeColumn();
        }
    }

    private void OnScrollViewerSizeChanged(
        object sender,
        SizeChangedEventArgs e)
        => UpdateTimeColumn();

    // The ruler and the overlay cover the lanes' time column: after the header column and before the vertical scroll
    // bar, which takes its width from the lanes when it shows. Right to left the margins mirror with the layout.
    private void UpdateTimeColumn()
    {
        var header = double.IsFinite(HeaderWidth) && HeaderWidth > 0 ? HeaderWidth : 0;
        var scrollBar = scrollViewer is { ViewportWidth: > 0 } current
            ? System.Math.Max(0, current.ActualWidth - current.ViewportWidth)
            : 0;
        var margin = new Thickness(header, 0, scrollBar, 0);

        if (ruler is not null)
        {
            ruler.Margin = margin;
        }

        if (overlayHost is not null)
        {
            overlayHost.Margin = margin;
        }
    }

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
        => UpdateNowTimer();

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
        => UpdateNowTimer();

    // The now line moves only while the view is loaded, so a view that is gone does not keep a timer running.
    private void UpdateNowTimer()
    {
        if (NowRefreshInterval is { } interval &&
            interval > TimeSpan.Zero &&
            IsLoaded)
        {
            nowTimer ??= new DispatcherTimer(DispatcherPriority.Normal, Dispatcher);
            nowTimer.Tick -= OnNowTimerTick;
            nowTimer.Tick += OnNowTimerTick;
            nowTimer.Interval = interval;
            SetCurrentValue(NowProperty, DateTimeOffset.Now);
            nowTimer.Start();
            return;
        }

        nowTimer?.Stop();
    }

    private void OnNowTimerTick(
        object? sender,
        EventArgs e)
        => SetCurrentValue(NowProperty, DateTimeOffset.Now);

    private void FollowPosition()
    {
        if (Position is { } current &&
            PlayheadFollow != TimePlayheadFollow.None &&
            Viewport is { } scale)
        {
            scale.EnsureVisible(current, PlayheadFollow);
        }
    }
}