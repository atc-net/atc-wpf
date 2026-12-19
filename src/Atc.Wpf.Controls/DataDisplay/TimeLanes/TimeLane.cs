namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// One row of a time axis shared through a <see cref="TimeViewport"/>: background ranges, a strip of values, bands,
/// markers, a playhead and a now line. Use it alone (a media player's activity strip) or as a lane of a
/// <see cref="TimeLaneView"/>.
/// </summary>
/// <remarks>
/// <para>
/// The data is drawn once per change of the data, the size, the DPI or the viewport, as a few frozen geometries per
/// brush; values become at most one bar per device pixel, the largest (or the average) of the values under it, so a
/// short peak never disappears when zoomed out. A range or band narrower than <see cref="MinimumRangeWidth"/> is drawn
/// that wide, so a one-second event shows on a week. Lists that raise <see cref="INotifyCollectionChanged"/> are
/// followed (weakly); each list is sorted once per change.
/// </para>
/// <para>
/// The playhead (<see cref="Position"/>) and the now line (<see cref="Now"/>) are drawn on a layer of their own, so a
/// playhead that moves four times a second does not draw the data again.
/// </para>
/// <para>
/// Click to seek, the mouse wheel to zoom about the mouse (Shift to pan), drag to pan, a hover tool tip that follows
/// the mouse and a context menu built per point; each can be switched off. Keys: Left and Right pan, Ctrl+Left and
/// Ctrl+Right go to the previous and next band, + and - zoom, 0 shows the whole extent, Home and End go to its start
/// and end, Enter seeks at the playhead. In a right-to-left layout time runs from right to left. Screen readers get a
/// slider whose value is the playhead's seconds from the extent's start.
/// </para>
/// </remarks>
[DefaultStyleKey]
public sealed partial class TimeLane : FrameworkElement
{
    private static readonly SolidColorBrush FallbackRangeBrush = Frozen(Color.FromArgb(0x40, 0x9E, 0x9E, 0x9E));
    private static readonly SolidColorBrush FallbackBandBrush = Frozen(Color.FromRgb(0xFF, 0x8C, 0x00));
    private static readonly SolidColorBrush FallbackValueBrush = Frozen(Color.FromRgb(0x9E, 0x9E, 0x9E));
    private static readonly SolidColorBrush FallbackMissingValueBrush = Frozen(Color.FromArgb(0x40, 0x80, 0x80, 0x80));
    internal static readonly SolidColorBrush FallbackPlayheadBrush = Frozen(Color.FromRgb(0x20, 0x20, 0x20));
    internal static readonly SolidColorBrush FallbackNowBrush = Frozen(Color.FromRgb(0xDC, 0x35, 0x45));

    private readonly DrawingVisual overlay = new();
    private readonly Dictionary<object, INotifyCollectionChanged> watchedLists = [];
    private readonly NowLineTimer nowTimer;
    private SortedTimeRanges sortedRanges = SortedTimeRanges.Empty;
    private SortedTimeRanges sortedBands = SortedTimeRanges.Empty;
    private SortedTimeValues sortedValues = SortedTimeValues.Empty;
    private IReadOnlyList<TimeMarker> sortedMarkers = [];
    private bool rangesStale;
    private bool bandsStale;
    private bool valuesStale;
    private bool markersStale;
    private TimeColumn[]? columnBuffer;
    private LaneDrawing? drawing;
    private DrawingKey drawingKey;
    private int dataVersion;
    private ICommand? zoomInCommand;
    private ICommand? zoomOutCommand;
    private ICommand? resetZoomCommand;
    private ICommand? nextRangeCommand;
    private ICommand? previousRangeCommand;

    /// <summary>
    /// The shared time scale of the lane. The lane follows its changes weakly.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnViewportChanged))]
    private TimeViewport? viewport;

    /// <summary>
    /// The background ranges, drawn over the full height with <see cref="RangeBrush"/> or their category's brush.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnRangesChanged))]
    private IReadOnlyList<TimeRange>? ranges;

    /// <summary>
    /// The bands, drawn as a strip of <see cref="BandHeight"/> at <see cref="BandPlacement"/>, with
    /// <see cref="BandBrush"/> or their category's brush. Ctrl+Left and Ctrl+Right go from band to band.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnBandsChanged))]
    private IReadOnlyList<TimeRange>? bands;

    /// <summary>
    /// The values, drawn as bars between the band strip and the top; a value that was not measured is drawn as a dim
    /// block.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnValuesChanged))]
    private IReadOnlyList<TimeValue>? values;

    /// <summary>
    /// The markers, drawn as a line over the full height with a small triangle at the band side.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnMarkersChanged))]
    private IReadOnlyList<TimeMarker>? markers;

    /// <summary>
    /// The value of a full-height bar; 1 by default. A larger value is drawn full height.
    /// </summary>
    [DependencyProperty(DefaultValue = 1d, Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private double valueMaximum;

    /// <summary>
    /// How a value becomes the height of its bar: <see cref="Controls.ValueScale.Linear"/> (the default), or
    /// <see cref="Controls.ValueScale.SquareRoot"/> so a small value still shows.
    /// </summary>
    [DependencyProperty(DefaultValue = ValueScale.Linear, Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private ValueScale valueScale;

    /// <summary>
    /// The largest (the default) or the average of the values under one pixel.
    /// </summary>
    [DependencyProperty(DefaultValue = TimeValueAggregation.Maximum, Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private TimeValueAggregation valueAggregation;

    /// <summary>
    /// Whether the band strip is at the bottom (the default) or the top of the lane.
    /// </summary>
    [DependencyProperty(DefaultValue = TimeBandPlacement.Bottom, Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private TimeBandPlacement bandPlacement;

    /// <summary>
    /// The height of the band strip, in pixels; 4 by default.
    /// </summary>
    [DependencyProperty(DefaultValue = 4d, Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private double bandHeight;

    /// <summary>
    /// The narrowest a range or band is drawn, in pixels; 3 by default. A narrower one is drawn this wide, centred on
    /// its middle.
    /// </summary>
    [DependencyProperty(DefaultValue = 3d, Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private double minimumRangeWidth;

    /// <summary>
    /// The playhead; <see langword="null"/> (the default) draws none. A click sets it (and runs
    /// <see cref="SeekCommand"/>).
    /// </summary>
    [DependencyProperty(
        MetadataType = DependencyPropertyMetadataType.FrameworkPropertyMetadata,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnPositionChanged))]
    private DateTimeOffset? position;

    /// <summary>
    /// The now line; <see langword="null"/> (the default) draws none.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnOverlayChanged))]
    private DateTimeOffset? now;

    /// <summary>
    /// When set, <see cref="Now"/> is set to the current time on this interval while the lane is loaded.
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
    /// The command a seek runs, with the time as its parameter.
    /// </summary>
    [DependencyProperty]
    private ICommand? seekCommand;

    /// <summary>
    /// How far before a band's start Ctrl+Left and Ctrl+Right put the playhead; 1 second by default.
    /// </summary>
    [DependencyProperty(DefaultValueExpression = "TimeSpan.FromSeconds(1)")]
    private TimeSpan navigationLeadIn;

    /// <summary>
    /// How the hover tool tip writes the time: clock times in the viewport's time zone (the default), or the time
    /// elapsed since the viewport's minimum.
    /// </summary>
    [DependencyProperty(DefaultValue = TimeRulerLabelMode.Clock)]
    private TimeRulerLabelMode labelMode;

    /// <summary>
    /// The brush of the background ranges; the theme's <c>AtcApps.Brushes.Gray8</c> by default.
    /// </summary>
    [DependencyProperty(Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private Brush? rangeBrush;

    /// <summary>
    /// The brush of the bands; the theme's <c>AtcApps.Brushes.Accent</c> by default.
    /// </summary>
    [DependencyProperty(Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private Brush? bandBrush;

    /// <summary>
    /// The brush of the value bars; the theme's <c>AtcApps.Brushes.Gray6</c> by default.
    /// </summary>
    [DependencyProperty(Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private Brush? valueBrush;

    /// <summary>
    /// The brush of the values that were not measured; the theme's <c>AtcApps.Brushes.Gray.SemiTransparent</c> by
    /// default.
    /// </summary>
    [DependencyProperty(Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private Brush? missingValueBrush;

    /// <summary>
    /// The brush of the markers; the theme's <c>AtcApps.Brushes.Accent</c> by default.
    /// </summary>
    [DependencyProperty(Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private Brush? markerBrush;

    /// <summary>
    /// The brush of the playhead; the theme's <c>AtcApps.Brushes.ThemeForeground</c> by default.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnOverlayChanged))]
    private Brush? playheadBrush;

    /// <summary>
    /// The brush of the now line; the theme's <c>AtcApps.Brushes.Danger</c> by default.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnOverlayChanged))]
    private Brush? nowBrush;

    /// <summary>
    /// Brushes per category: a range, band or marker whose category is found here is drawn with that brush.
    /// </summary>
    [DependencyProperty(Flags = FrameworkPropertyMetadataOptions.AffectsRender)]
    private IReadOnlyDictionary<string, Brush>? categoryBrushes;

    /// <summary>
    /// The lane's header, shown in a column of <see cref="HeaderWidth"/> at the lane's leading edge, and the name
    /// screen readers hear when <see cref="AutomationProperties.NameProperty"/> is not set.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnHeaderChanged))]
    private object? header;

    /// <summary>
    /// The modifier keys the wheel zooms with; none (the default) zooms with the plain wheel. A
    /// <see cref="TimeLaneView"/> sets Ctrl, so the plain wheel scrolls its list of lanes. Shift and the wheel pan.
    /// </summary>
    [DependencyProperty(DefaultValue = ModifierKeys.None)]
    private ModifierKeys wheelZoomModifiers;

    /// <summary>
    /// The width of the header column at the lane's leading edge; 0 (the default) shows no header and gives the whole
    /// lane to time. A <see cref="TimeLaneView"/> sets it on its lanes.
    /// </summary>
    [DependencyProperty(
        DefaultValue = 0d,
        Flags = FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender,
        PropertyChangedCallback = nameof(OnHeaderChanged))]
    private double headerWidth;

    /// <summary>
    /// The template of the header; without one the header is shown as it is (text for a string).
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnHeaderChanged))]
    private DataTemplate? headerTemplate;

    /// <summary>
    /// The template of the hover tool tip, applied to the <see cref="TimeLaneHit"/> under the mouse; without it the
    /// tool tip is a text with the time and the tool tips of the ranges, bands and marker there.
    /// </summary>
    [DependencyProperty]
    private DataTemplate? hoverToolTipTemplate;

    /// <summary>
    /// Whether a click seeks; <see langword="true"/> by default.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool isSeekEnabled;

    /// <summary>
    /// Whether the mouse wheel zooms about the mouse; <see langword="true"/> by default.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool isZoomEnabled;

    /// <summary>
    /// Whether a drag (and Shift with the mouse wheel) pans; <see langword="true"/> by default.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool isPanEnabled;

    /// <summary>
    /// Whether a tool tip follows the mouse; <see langword="true"/> by default.
    /// </summary>
    [DependencyProperty(DefaultValue = true, PropertyChangedCallback = nameof(OnIsHoverToolTipEnabledChanged))]
    private bool isHoverToolTipEnabled;

    /// <summary>
    /// Whether the lane takes the keyboard focus and keys; <see langword="true"/> by default.
    /// </summary>
    [DependencyProperty(DefaultValue = true, PropertyChangedCallback = nameof(OnIsKeyboardEnabledChanged))]
    private bool isKeyboardEnabled;

    /// <summary>Occurs when the lane is clicked to seek: before <see cref="Position"/> is set; handle it to stop that.</summary>
    [RoutedEvent(RoutingStrategy.Bubble, HandlerType = typeof(EventHandler<TimeLaneHitEventArgs>))]
    private static readonly RoutedEvent timeClicked;

    /// <summary>Occurs when the hover tool tip is about to show or change; set its content here.</summary>
    [RoutedEvent(RoutingStrategy.Bubble, HandlerType = typeof(EventHandler<TimeLaneHoverEventArgs>))]
    private static readonly RoutedEvent hoverToolTipOpening;

    /// <summary>Occurs on a right-click; set a menu to open it at the mouse.</summary>
    [RoutedEvent(RoutingStrategy.Bubble, HandlerType = typeof(EventHandler<TimeLaneContextMenuEventArgs>))]
    private static readonly RoutedEvent timeContextMenuOpening;

    static TimeLane()
    {
        OverrideDefaultStyleKey();
        FocusableProperty.OverrideMetadata(typeof(TimeLane), new FrameworkPropertyMetadata(true));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TimeLane"/> class.
    /// </summary>
    public TimeLane()
    {
        nowTimer = new NowLineTimer(this, NowProperty);
        AddVisualChild(headerPresenter);
        AddVisualChild(overlay);
        UpdateHeader();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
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
    /// Gets the command that seeks to the start of the next band, <see cref="NavigationLeadIn"/> before it.
    /// </summary>
    public ICommand NextRangeCommand
        => nextRangeCommand ??= new RelayCommand(() => GoToRange(next: true), () => Viewport is not null);

    /// <summary>
    /// Gets the command that seeks to the start of the previous band, <see cref="NavigationLeadIn"/> before it.
    /// </summary>
    public ICommand PreviousRangeCommand
        => previousRangeCommand ??= new RelayCommand(() => GoToRange(next: false), () => Viewport is not null);

    /// <summary>
    /// Gets the properties whose values a <see cref="TimeLaneView"/> gave the lane, so it can take them back.
    /// </summary>
    internal HashSet<DependencyProperty> ViewValues { get; } = [];

    /// <summary>
    /// Gets or sets a value indicating whether the lane draws its own playhead and now line; a
    /// <see cref="TimeLaneView"/> draws one across all its lanes instead.
    /// </summary>
    internal bool DrawsOverlay
    {
        get => drawsOverlay;
        set
        {
            drawsOverlay = value;
            RenderOverlay();
        }
    }

    /// <summary>
    /// Gets how many times the data has been worked out, for tests.
    /// </summary>
    internal int LayoutCount { get; private set; }

    /// <summary>
    /// Gets how many times the lane itself (not the playhead layer) has been drawn, for tests.
    /// </summary>
    internal int RenderCount { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the now line is being moved on <see cref="NowRefreshInterval"/>, for tests.
    /// </summary>
    internal bool IsNowTimerRunning => nowTimer.IsRunning;

    /// <summary>
    /// Gets how many times the playhead layer has been drawn, for tests.
    /// </summary>
    internal int OverlayRenderCount { get; private set; }

    /// <summary>
    /// Gets the shapes as last worked out, for tests.
    /// </summary>
    internal LaneDrawing? Drawing => drawing;

    /// <summary>
    /// Gets the hover tool tip, for tests.
    /// </summary>
    internal ToolTip HoverToolTip
        => hoverToolTip ??= new ToolTip { Placement = PlacementMode.Relative, PlacementTarget = this };

    /// <inheritdoc />
    protected override int VisualChildrenCount => 2;

    private readonly ContentPresenter headerPresenter = new()
    {
        Focusable = false,
        ClipToBounds = true,
        Margin = new Thickness(8, 0, 8, 0),
        VerticalAlignment = VerticalAlignment.Center,
    };
    private bool drawsOverlay = true;
    private ToolTip? hoverToolTip;

    /// <summary>
    /// The header column; 0 when it is not a positive width.
    /// </summary>
    private double HeaderColumnWidth
        => double.IsNaN(HeaderWidth) || HeaderWidth <= 0 ? 0 : HeaderWidth;

    /// <summary>
    /// The width time is drawn over: the lane without its header column.
    /// </summary>
    private double TimeWidth
        => System.Math.Max(0, RenderSize.Width - HeaderColumnWidth);

    /// <summary>
    /// Gets what lies under a point of the lane: the time, the ranges and bands drawn there, the value and the nearest
    /// marker within 4 pixels.
    /// </summary>
    /// <param name="point">The point, in the lane's coordinates.</param>
    /// <returns>What lies under the point.</returns>
    public TimeLaneHit HitTest(Point point)
    {
        var scale = Scale();
        var x = point.X - HeaderColumnWidth;

        return scale.IsEmpty || x < 0
            ? new TimeLaneHit(Viewport?.VisibleStart ?? default, [], [], Value: null, Marker: null)
            : HitAt(scale, scale.ToTime(x));
    }

    /// <summary>
    /// Gets the visible window as text, such as "01-06-2026 06:00 – 18:00", or elapsed times in
    /// <see cref="TimeRulerLabelMode.Elapsed"/>; empty without a viewport.
    /// </summary>
    /// <returns>The text.</returns>
    public string GetVisibleWindowText()
        => Viewport is { } current
            ? TimeText.Window(current.VisibleStart, current.VisibleEnd, current.TimeZone, LabelMode, current.Minimum, CultureManager.FormatCulture)
            : string.Empty;

    /// <inheritdoc />
    protected override Visual GetVisualChild(int index)
        => index switch
        {
            0 => headerPresenter,
            1 => overlay,
            _ => throw new ArgumentOutOfRangeException(nameof(index)),
        };

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new TimeLaneAutomationPeer(this);

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var height = double.IsInfinity(availableSize.Height) ? 36 : availableSize.Height;
        var column = HeaderColumnWidth;

        if (column > 0)
        {
            headerPresenter.Measure(new Size(column, height));
        }

        return new Size(column, double.IsInfinity(availableSize.Height) ? 36 : 0);
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var column = HeaderColumnWidth;
        headerPresenter.Arrange(new Rect(0, 0, column, finalSize.Height));
        overlay.Offset = new Vector(column, 0);
        return finalSize;
    }

    /// <inheritdoc />
    protected override void OnDpiChanged(
        DpiScale oldDpi,
        DpiScale newDpi)
    {
        base.OnDpiChanged(oldDpi, newDpi);
        InvalidateVisual();
    }

    private static SolidColorBrush Frozen(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }

    private static void OnViewportChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var lane = (TimeLane)d;

        if (e.OldValue is TimeViewport oldViewport)
        {
            WeakEventManager<TimeViewport, EventArgs>.RemoveHandler(oldViewport, nameof(TimeViewport.Changed), lane.OnViewportWindowChanged);
        }

        if (e.NewValue is TimeViewport newViewport)
        {
            WeakEventManager<TimeViewport, EventArgs>.AddHandler(newViewport, nameof(TimeViewport.Changed), lane.OnViewportWindowChanged);
        }

        lane.Redraw();
    }

    private static void OnRangesChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var lane = (TimeLane)d;
        lane.Watch(e.OldValue, e.NewValue);
        lane.rangesStale = true;
        lane.DataChanged();
    }

    private static void OnBandsChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var lane = (TimeLane)d;
        lane.Watch(e.OldValue, e.NewValue);
        lane.bandsStale = true;
        lane.DataChanged();
    }

    private static void OnValuesChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var lane = (TimeLane)d;
        lane.Watch(e.OldValue, e.NewValue);
        lane.valuesStale = true;
        lane.DataChanged();
    }

    private static void OnMarkersChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var lane = (TimeLane)d;
        lane.Watch(e.OldValue, e.NewValue);
        lane.markersStale = true;
        lane.DataChanged();
    }

    private static void OnPositionChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var lane = (TimeLane)d;
        lane.FollowPosition();
        lane.RenderOverlay();

        if (e.Property == PositionProperty)
        {
            lane.RaisePositionChangedToAutomation(e.OldValue as DateTimeOffset?, e.NewValue as DateTimeOffset?);
        }
    }

    private static void OnOverlayChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((TimeLane)d).RenderOverlay();

    private static void OnNowRefreshIntervalChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((TimeLane)d).UpdateNowTimer();

    private static void OnHeaderChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((TimeLane)d).UpdateHeader();

    private static void OnIsHoverToolTipEnabledChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is false)
        {
            ((TimeLane)d).CloseHover();
        }
    }

    private static void OnIsKeyboardEnabledChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((TimeLane)d).SetCurrentValue(FocusableProperty, e.NewValue);

    /// <summary>
    /// The window, the extent or the time zone changed.
    /// </summary>
    private void OnViewportWindowChanged(
        object? sender,
        EventArgs e)
    {
        if (CheckAccess())
        {
            Redraw();
        }
        else
        {
            _ = Dispatcher.BeginInvoke(Redraw);
        }
    }

    /// <summary>
    /// The header is built only while it has a column to be shown in.
    /// </summary>
    private void UpdateHeader()
    {
        var shown = HeaderColumnWidth > 0;
        headerPresenter.Visibility = shown ? Visibility.Visible : Visibility.Collapsed;
        headerPresenter.Content = shown ? Header : null;
        headerPresenter.ContentTemplate = HeaderTemplate;
    }

    private void Redraw()
    {
        InvalidateVisual();
        RenderOverlay();
    }

    private void DataChanged()
    {
        dataVersion++;
        InvalidateVisual();
    }

    /// <summary>
    /// Lists that change are followed weakly: the lane does not live as long as its data.
    /// </summary>
    private void Watch(
        object? oldList,
        object? newList)
    {
        if (oldList is INotifyCollectionChanged oldWatched &&
            watchedLists.Remove(oldList))
        {
            CollectionChangedEventManager.RemoveHandler(oldWatched, OnListChanged);
        }

        if (newList is INotifyCollectionChanged newWatched &&
            watchedLists.TryAdd(newList, newWatched))
        {
            CollectionChangedEventManager.AddHandler(newWatched, OnListChanged);
        }
    }

    private void OnListChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        // Sorted when next drawn or asked about: a list filled item by item is sorted once, not once per item.
        rangesStale |= ReferenceEquals(sender, Ranges);
        bandsStale |= ReferenceEquals(sender, Bands);
        valuesStale |= ReferenceEquals(sender, Values);
        markersStale |= ReferenceEquals(sender, Markers);

        DataChanged();
    }

    /// <summary>
    /// The lists that changed since they were last sorted are sorted again.
    /// </summary>
    private void EnsureSorted()
    {
        if (rangesStale)
        {
            rangesStale = false;
            SortRanges();
        }

        if (bandsStale)
        {
            bandsStale = false;
            SortBands();
        }

        if (valuesStale)
        {
            valuesStale = false;
            SortValues();
        }

        if (markersStale)
        {
            markersStale = false;
            SortMarkers();
        }
    }

    /// <summary>
    /// Gets how many times the lane sorted one of its lists, for tests.
    /// </summary>
    internal int SortCount { get; private set; }

    private void SortRanges()
    {
        SortCount++;
        sortedRanges = Ranges is { Count: > 0 } list ? new SortedTimeRanges(list) : SortedTimeRanges.Empty;
    }

    private void SortBands()
    {
        SortCount++;
        sortedBands = Bands is { Count: > 0 } list ? new SortedTimeRanges(list) : SortedTimeRanges.Empty;
    }

    private void SortValues()
    {
        SortCount++;
        sortedValues = Values is { Count: > 0 } list ? new SortedTimeValues(list) : SortedTimeValues.Empty;
    }

    private void SortMarkers()
    {
        SortCount++;
        sortedMarkers = Markers is { Count: > 0 } list ? TimeSorted.EnsureSorted(list, m => m.At) : [];
    }

    private TimeLaneScale Scale()
        => Scale(TimeWidth);

    private TimeValue? ValueAt(DateTimeOffset time)
    {
        EnsureSorted();
        return sortedValues.At(time);
    }

    private TimeMarker? MarkerNear(
        TimeLaneScale scale,
        double x)
    {
        EnsureSorted();
        var time = scale.ToTime(x);
        var index = TimeLaneShapes.FirstMarkerAtOrAfter(sortedMarkers, time);
        TimeMarker? nearest = null;
        var nearestDistance = 4.0;

        for (var i = System.Math.Max(0, index - 1); i < System.Math.Min(sortedMarkers.Count, index + 1); i++)
        {
            var distance = System.Math.Abs(scale.ToX(sortedMarkers[i].At) - x);

            if (distance <= nearestDistance)
            {
                nearest = sortedMarkers[i];
                nearestDistance = distance;
            }
        }

        return nearest;
    }

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
        => UpdateNowTimer();

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
    {
        UpdateNowTimer();
        CloseHover();
    }

    private void UpdateNowTimer()
        => nowTimer.Update(NowRefreshInterval);

    private void FollowPosition()
    {
        if (Position is { } current &&
            PlayheadFollow != TimePlayheadFollow.None &&
            Viewport is { } scale)
        {
            scale.EnsureVisible(current, PlayheadFollow);
        }
    }

    private void RaisePositionChangedToAutomation(
        DateTimeOffset? oldValue,
        DateTimeOffset? newValue)
    {
        if (AutomationPeer.ListenerExists(AutomationEvents.PropertyChanged) &&
            UIElementAutomationPeer.FromElement(this) is TimeLaneAutomationPeer peer)
        {
            peer.RaiseValueChanged(SecondsOf(oldValue), SecondsOf(newValue));
        }
    }

    /// <summary>
    /// Gets a moment as seconds from the viewport's minimum, as screen readers get the playhead.
    /// </summary>
    /// <param name="moment">The moment.</param>
    /// <returns>The seconds; 0 without a moment or a viewport.</returns>
    internal double SecondsOf(DateTimeOffset? moment)
        => moment is { } value && Viewport is { } current
            ? System.Math.Clamp((value - current.Minimum).TotalSeconds, 0, current.ExtentSeconds)
            : 0;

    /// <summary>
    /// The shapes of a lane as worked out for one window, size and DPI.
    /// </summary>
    internal sealed class LaneDrawing
    {
        /// <summary>Gets the range rectangles per category.</summary>
        public required List<KeyValuePair<string, List<Rect>>> Ranges { get; init; }

        /// <summary>Gets the band rectangles per category.</summary>
        public required List<KeyValuePair<string, List<Rect>>> Bands { get; init; }

        /// <summary>Gets the value bars.</summary>
        public required List<Rect> Bars { get; init; }

        /// <summary>Gets the blocks of values that were not measured.</summary>
        public required List<Rect> Missing { get; init; }

        /// <summary>Gets the marker x per category.</summary>
        public required List<KeyValuePair<string, List<double>>> Markers { get; init; }

        /// <summary>Gets the frozen geometries to draw, with the category they take their brush from.</summary>
        public required List<(LaneLayer Layer, string Category, Geometry Geometry)> Geometries { get; init; }
    }

    /// <summary>
    /// What a geometry of a lane draws.
    /// </summary>
    internal enum LaneLayer
    {
        /// <summary>Background ranges.</summary>
        Range,

        /// <summary>Unmeasured values.</summary>
        Missing,

        /// <summary>Value bars.</summary>
        Value,

        /// <summary>Bands.</summary>
        Band,

        /// <summary>Markers.</summary>
        Marker,
    }

    /// <summary>
    /// Everything the shapes depend on; brushes are picked when drawn.
    /// </summary>
    [StructLayout(LayoutKind.Auto)]
    private readonly record struct DrawingKey(
        DateTimeOffset Start,
        DateTimeOffset End,
        Size Size,
        double PixelsPerDip,
        int DataVersion,
        TimeLaneValueSettings Values,
        TimeBandPlacement BandPlacement,
        double BandHeight,
        double MinimumRangeWidth);
}