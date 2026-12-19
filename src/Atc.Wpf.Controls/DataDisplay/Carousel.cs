namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// A carousel control for rotating display of images or content with navigation,
/// dot indicators, auto-play, transition animations, and infinite loop support.
/// </summary>
/// <remarks>
/// Features:
/// <list type="bullet">
///   <item>Navigation arrows (optional)</item>
///   <item>Dot indicators (optional)</item>
///   <item>Auto-play with configurable interval</item>
///   <item>Pause on hover</item>
///   <item>Multiple transition types (Slide, Fade, SlideAndFade)</item>
///   <item>Infinite loop option</item>
///   <item>Drag/swipe navigation</item>
///   <item>Keyboard navigation</item>
/// </list>
/// </remarks>
[DefaultStyleKey]
public sealed partial class Carousel : Selector
{
    private const string PartPreviousButton = "PART_PreviousButton";
    private const string PartNextButton = "PART_NextButton";
    private const string PartIndicatorsPanel = "PART_IndicatorsPanel";
    private const string PartContentCanvas = "PART_ContentCanvas";
    private const string PartCurrentContent = "PART_CurrentContent";
    private const string PartNextContent = "PART_NextContent";
    private const string PartPlayPauseButton = "PART_PlayPauseButton";

    private readonly List<CarouselIndicator> indicators = [];

    [TemplatePartField(PartPreviousButton)]
    private Button? previousButton;

    [TemplatePartField(PartNextButton)]
    private Button? nextButton;

    [TemplatePartField(PartIndicatorsPanel)]
    private Panel? indicatorsPanel;

    [TemplatePartField(PartContentCanvas)]
    private Canvas? contentCanvas;

    [TemplatePartField(PartCurrentContent)]
    private ContentPresenter? currentContent;

    [TemplatePartField(PartNextContent)]
    private ContentPresenter? nextContent;

    [TemplatePartField(PartPlayPauseButton)]
    private Button? playPauseButton;

    private DispatcherTimer? autoPlayTimer;
    private bool isTransitioning;
    private Point dragStartPoint;
    private bool isDragging;
    private bool isAutoAdvancing;
    private bool isKeyboardInside;
    private bool hasAppliedReducedMotionPause;
    private bool focusWasInSlide;
    private int lastSelectedIndex = -1;

    /// <summary>
    /// Gets or sets whether navigation arrows are shown.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool showNavigationArrows;

    /// <summary>
    /// Gets or sets whether dot indicators are shown.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool showIndicators;

    /// <summary>
    /// Gets or sets the position of the indicators.
    /// </summary>
    [DependencyProperty(DefaultValue = IndicatorPosition.Bottom, PropertyChangedCallback = nameof(OnIndicatorAppearanceChanged))]
    private IndicatorPosition indicatorPosition;

    /// <summary>
    /// Gets or sets whether auto-play is enabled.
    /// </summary>
    [DependencyProperty(DefaultValue = false, PropertyChangedCallback = nameof(OnAutoPlayChanged))]
    private bool autoPlay;

    /// <summary>
    /// Gets or sets the auto-play interval in milliseconds.
    /// </summary>
    [DependencyProperty(DefaultValue = 5000.0, PropertyChangedCallback = nameof(OnAutoPlayIntervalChanged))]
    private double autoPlayInterval;

    /// <summary>
    /// Gets or sets whether auto-play pauses when the mouse hovers over the control.
    /// </summary>
    [DependencyProperty(DefaultValue = true, PropertyChangedCallback = nameof(OnAutoPlayConditionChanged))]
    private bool pauseOnHover;

    /// <summary>
    /// Gets or sets whether auto-play is paused. The pause/play button (shown when <see cref="AutoPlay"/> is on)
    /// switches it; it binds two-way by default. When Windows is set not to show animations, auto-play starts
    /// paused.
    /// </summary>
    [DependencyProperty(
        DefaultValue = false,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnAutoPlayConditionChanged))]
    private bool isAutoPlayPaused;

    /// <summary>
    /// Gets or sets whether the carousel loops infinitely.
    /// </summary>
    [DependencyProperty(DefaultValue = true, PropertyChangedCallback = nameof(OnIsInfiniteLoopChanged))]
    private bool isInfiniteLoop;

    /// <summary>
    /// Gets or sets the transition animation type.
    /// </summary>
    [DependencyProperty(DefaultValue = CarouselTransitionType.Slide)]
    private CarouselTransitionType transitionType;

    /// <summary>
    /// Gets or sets the transition duration in milliseconds.
    /// </summary>
    [DependencyProperty(DefaultValue = 300.0)]
    private double transitionDuration;

    /// <summary>
    /// Gets or sets the brush used for active indicators.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnIndicatorAppearanceChanged))]
    private Brush? indicatorActiveBrush;

    /// <summary>
    /// Gets or sets the brush used for inactive indicators.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnIndicatorAppearanceChanged))]
    private Brush? indicatorInactiveBrush;

    /// <summary>
    /// Gets or sets the size of the indicators.
    /// </summary>
    [DependencyProperty(DefaultValue = 10.0, PropertyChangedCallback = nameof(OnIndicatorAppearanceChanged))]
    private double indicatorSize;

    /// <summary>
    /// Gets or sets the spacing between indicators.
    /// </summary>
    [DependencyProperty(DefaultValue = 8.0, PropertyChangedCallback = nameof(OnIndicatorAppearanceChanged))]
    private double indicatorSpacing;

    /// <summary>
    /// Gets or sets the corner radius for the carousel container.
    /// </summary>
    [DependencyProperty]
    private CornerRadius cornerRadius;

    /// <summary>
    /// Gets or sets whether drag/swipe navigation is enabled.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool isDragEnabled;

    /// <summary>
    /// Gets or sets the minimum drag distance (as a percentage of width) to trigger navigation.
    /// </summary>
    [DependencyProperty(DefaultValue = 0.2)]
    private double dragThreshold;

    /// <summary>
    /// Occurs after a slide change completes.
    /// </summary>
    public event EventHandler<CarouselSlideChangedEventArgs>? SlideChanged;

    /// <summary>
    /// Occurs before a slide change begins. Can be canceled.
    /// </summary>
    public event EventHandler<CarouselSlideChangingEventArgs>? SlideChanging;

    static Carousel()
    {
        OverrideDefaultStyleKey();
        StyleCheck.Register(typeof(Carousel));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Carousel"/> class.
    /// </summary>
    public Carousel()
    {
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    /// <summary>
    /// Gets or sets whether Windows shows animations (the "Show animations in Windows" setting); when it does not,
    /// slides change without a transition and auto-play starts paused. Replaced in tests.
    /// </summary>
    internal Func<bool> AreAnimationsEnabled { get; set; } = static () => SystemParameters.ClientAreaAnimation;

    /// <summary>
    /// Gets a value indicating whether the auto-play timer is running.
    /// </summary>
    internal bool IsAutoPlayRunning => autoPlayTimer is { IsEnabled: true };

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        UnhookEvents();

        ResolveTemplateParts();

        HookEvents();
        RebuildIndicators();
        UpdateContent();
        UpdateNavigationButtons();
    }

    /// <summary>
    /// Gets the dot of the slide at the index, or <see langword="null"/> when there is none.
    /// </summary>
    internal CarouselIndicator? GetIndicator(int index)
        => index >= 0 && index < indicators.Count
            ? indicators[index]
            : null;

    /// <summary>
    /// Gets "Slide 2 of 5", in the UI culture.
    /// </summary>
    internal string GetSlidePositionText(int index)
        => string.Format(
            CultureInfo.CurrentCulture,
            Atc.Wpf.Controls.Resources.Miscellaneous.SlideOf2,
            index + 1,
            Items.Count);

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new CarouselAutomationPeer(this);

    /// <summary>
    /// Navigates to the previous slide.
    /// </summary>
    public void Previous()
    {
        if (isTransitioning || Items.Count == 0)
        {
            return;
        }

        var newIndex = SelectedIndex - 1;
        if (newIndex < 0)
        {
            newIndex = IsInfiniteLoop ? Items.Count - 1 : 0;
        }

        if (newIndex != SelectedIndex)
        {
            NavigateToIndex(newIndex, isForward: false);
        }
    }

    /// <summary>
    /// Navigates to the next slide.
    /// </summary>
    public void Next()
    {
        if (isTransitioning || Items.Count == 0)
        {
            return;
        }

        var newIndex = SelectedIndex + 1;
        if (newIndex >= Items.Count)
        {
            newIndex = IsInfiniteLoop ? 0 : Items.Count - 1;
        }

        if (newIndex != SelectedIndex)
        {
            NavigateToIndex(newIndex, isForward: true);
        }
    }

    /// <summary>
    /// Navigates to a specific slide by index.
    /// </summary>
    /// <param name="index">The zero-based index of the slide to navigate to.</param>
    public void GoToSlide(int index)
    {
        if (isTransitioning || Items.Count == 0)
        {
            return;
        }

        if (index < 0)
        {
            index = 0;
        }
        else if (index >= Items.Count)
        {
            index = Items.Count - 1;
        }

        if (index != SelectedIndex)
        {
            NavigateToIndex(index, isForward: index > SelectedIndex);
        }
    }

    /// <inheritdoc />
    protected override void OnSelectionChanged(SelectionChangedEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnSelectionChanged(e);

        // A dot with the focus hands it to the dot of the new slide.
        var dotHadFocus = indicators.Exists(x => x.IsFocused);

        UpdateIndicatorStates();
        UpdateContent();
        UpdateNavigationButtons();

        if (dotHadFocus)
        {
            GetIndicator(SelectedIndex)?.Focus();
        }

        RaiseSlideChangedAutomationEvents(lastSelectedIndex, SelectedIndex);
        lastSelectedIndex = SelectedIndex;
    }

    /// <inheritdoc />
    protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
    {
        base.OnItemsChanged(e);
        RebuildIndicators();

        if (SelectedIndex < 0 && Items.Count > 0)
        {
            SelectedIndex = 0;
        }

        UpdateContent();
        UpdateNavigationButtons();
        UpdateAutoPlay();
    }

    /// <inheritdoc />
    protected override void OnIsKeyboardFocusWithinChanged(
        DependencyPropertyChangedEventArgs e)
    {
        base.OnIsKeyboardFocusWithinChanged(e);

        // Auto-play stops while a keyboard user is in the carousel, so slides do not move under them. A mouse click
        // on an arrow also gives it the focus; that stops auto-play only while the mouse is over the carousel.
        isKeyboardInside = IsKeyboardFocusWithin &&
                           InputManager.Current.MostRecentInputDevice is KeyboardDevice;
        UpdateAutoPlay();
    }

    /// <inheritdoc />
    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        base.OnPreviewKeyDown(e);

        if (!isKeyboardInside && IsKeyboardFocusWithin)
        {
            isKeyboardInside = true;
            UpdateAutoPlay();
        }
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnKeyDown(e);

        if (e.Handled)
        {
            return;
        }

        var key = FlowDirectionKeyHelper.ToLayoutKey(e.Key, FlowDirection);

        // Up and Down move along dots stacked on the left or right side.
        if (e.OriginalSource is CarouselIndicator && indicatorsPanel is StackPanel { Orientation: Orientation.Vertical })
        {
            key = key switch
            {
                Key.Up => Key.Left,
                Key.Down => Key.Right,
                _ => key,
            };
        }

        switch (key)
        {
            case Key.Left:
                Previous();
                e.Handled = true;
                break;

            case Key.Right:
                Next();
                e.Handled = true;
                break;

            case Key.Home:
                GoToSlide(0);
                e.Handled = true;
                break;

            case Key.End:
                GoToSlide(Items.Count - 1);
                e.Handled = true;
                break;
        }
    }

    /// <inheritdoc />
    protected override void OnMouseEnter(MouseEventArgs e)
    {
        base.OnMouseEnter(e);
        UpdateAutoPlay();
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(MouseEventArgs e)
    {
        base.OnMouseLeave(e);
        UpdateAutoPlay();
    }

    /// <inheritdoc />
    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnMouseLeftButtonDown(e);

        if (!IsDragEnabled || isTransitioning)
        {
            return;
        }

        dragStartPoint = e.GetPosition(this);
        isDragging = true;
        _ = CaptureMouse();
        UpdateAutoPlay();
    }

    /// <inheritdoc />
    protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnMouseLeftButtonUp(e);

        if (!isDragging)
        {
            return;
        }

        isDragging = false;
        ReleaseMouseCapture();

        var currentPoint = e.GetPosition(this);
        var dragDistance = currentPoint.X - dragStartPoint.X;
        var threshold = ActualWidth * DragThreshold;

        if (System.Math.Abs(dragDistance) >= threshold)
        {
            if (dragDistance > 0)
            {
                Previous();
            }
            else
            {
                Next();
            }
        }

        UpdateAutoPlay();
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        // Could add drag preview animation here in the future
    }

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        ApplyReducedMotionPause();
        RebuildIndicators();
        UpdateContent();
        UpdateNavigationButtons();
        UpdateAutoPlay();
    }

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
    {
        StopAutoPlay();
    }

    /// <summary>
    /// When Windows is set not to show animations, auto-play starts paused (once; the user can still start it).
    /// </summary>
    private void ApplyReducedMotionPause()
    {
        if (hasAppliedReducedMotionPause || !AutoPlay || AreAnimationsEnabled())
        {
            return;
        }

        hasAppliedReducedMotionPause = true;
        SetCurrentValue(IsAutoPlayPausedProperty, true);
    }

    private void UnhookEvents()
    {
        if (previousButton is not null)
        {
            previousButton.Click -= OnPreviousButtonClick;
        }

        if (nextButton is not null)
        {
            nextButton.Click -= OnNextButtonClick;
        }

        if (playPauseButton is not null)
        {
            playPauseButton.Click -= OnPlayPauseButtonClick;
        }
    }

    private void HookEvents()
    {
        if (previousButton is not null)
        {
            previousButton.Click += OnPreviousButtonClick;
        }

        if (nextButton is not null)
        {
            nextButton.Click += OnNextButtonClick;
        }

        if (playPauseButton is not null)
        {
            playPauseButton.Click += OnPlayPauseButtonClick;
        }
    }

    private void OnPreviousButtonClick(
        object sender,
        RoutedEventArgs e)
        => Previous();

    private void OnNextButtonClick(
        object sender,
        RoutedEventArgs e)
        => Next();

    private void OnPlayPauseButtonClick(
        object sender,
        RoutedEventArgs e)
        => SetCurrentValue(IsAutoPlayPausedProperty, !IsAutoPlayPaused);

    private void NavigateToIndex(
        int newIndex,
        bool isForward)
    {
        var oldIndex = SelectedIndex;

        // Raise SlideChanging event (cancelable)
        var changingArgs = new CarouselSlideChangingEventArgs(oldIndex, newIndex);
        SlideChanging?.Invoke(this, changingArgs);

        if (changingArgs.Cancel)
        {
            return;
        }

        focusWasInSlide = IsFocusIn(currentContent);

        if (TransitionType == CarouselTransitionType.None ||
            !AreAnimationsEnabled() ||
            currentContent is null ||
            nextContent is null ||
            contentCanvas is null)
        {
            SelectedIndex = newIndex;
            KeepFocusInCarousel();
            SlideChanged?.Invoke(this, new CarouselSlideChangedEventArgs(oldIndex, newIndex));
            return;
        }

        isTransitioning = true;
        SetupNextContent(newIndex, isForward);

        var duration = TimeSpan.FromMilliseconds(TransitionDuration);
        AnimateTransition(isForward, duration);
        ScheduleTransitionCompletion(newIndex, oldIndex, duration);
    }

    private void SetupNextContent(
        int newIndex,
        bool isForward)
    {
        if (nextContent is null || contentCanvas is null)
        {
            return;
        }

        nextContent.Content = GetItemContent(newIndex);
        nextContent.Opacity = TransitionType is CarouselTransitionType.Fade or CarouselTransitionType.SlideAndFade ? 0 : 1;

        var startPosition = isForward ? contentCanvas.ActualWidth : -contentCanvas.ActualWidth;

        if (TransitionType is CarouselTransitionType.Slide or CarouselTransitionType.SlideAndFade)
        {
            Canvas.SetLeft(nextContent, startPosition);
        }
        else
        {
            Canvas.SetLeft(nextContent, 0);
        }
    }

    private void AnimateTransition(
        bool isForward,
        TimeSpan duration)
    {
        if (currentContent is null || nextContent is null || contentCanvas is null)
        {
            return;
        }

        var width = contentCanvas.ActualWidth;
        var startPosition = isForward ? width : -width;

        if (TransitionType is CarouselTransitionType.Slide or CarouselTransitionType.SlideAndFade)
        {
            AnimateSlide(currentContent, 0, isForward ? -width : width, duration);
            AnimateSlide(nextContent, startPosition, 0, duration);
        }

        if (TransitionType is CarouselTransitionType.Fade or CarouselTransitionType.SlideAndFade)
        {
            AnimateFade(currentContent, 1, 0, duration);
            AnimateFade(nextContent, 0, 1, duration);
        }
    }

    private void ScheduleTransitionCompletion(
        int newIndex,
        int oldIndex,
        TimeSpan duration)
    {
        var timer = new DispatcherTimer
        {
            Interval = duration,
        };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            CompleteTransition(newIndex, oldIndex);
        };
        timer.Start();
    }

    private void AnimateSlide(
        ContentPresenter presenter,
        double from,
        double to,
        TimeSpan duration)
    {
        var animation = new DoubleAnimation
        {
            From = from,
            To = to,
            Duration = duration,
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut },
        };

        presenter.BeginAnimation(Canvas.LeftProperty, animation);
    }

    private static void AnimateFade(
        ContentPresenter presenter,
        double from,
        double to,
        TimeSpan duration)
    {
        var animation = new DoubleAnimation
        {
            From = from,
            To = to,
            Duration = duration,
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut },
        };

        presenter.BeginAnimation(OpacityProperty, animation);
    }

    private void CompleteTransition(
        int newIndex,
        int oldIndex)
    {
        if (currentContent is not null && nextContent is not null)
        {
            currentContent.BeginAnimation(Canvas.LeftProperty, null);
            currentContent.BeginAnimation(OpacityProperty, null);
            nextContent.BeginAnimation(Canvas.LeftProperty, null);
            nextContent.BeginAnimation(OpacityProperty, null);

            Canvas.SetLeft(currentContent, 0);
            Canvas.SetLeft(nextContent, 0);
            currentContent.Opacity = 1;
            nextContent.Opacity = 1;

            // The current presenter shows the new slide from here on; leaving it in this one too would show
            // (and expose to UI Automation) the same slide twice.
            nextContent.Content = null;
        }

        SelectedIndex = newIndex;
        isTransitioning = false;
        isAutoAdvancing = false;
        KeepFocusInCarousel();

        SlideChanged?.Invoke(this, new CarouselSlideChangedEventArgs(oldIndex, newIndex));
    }

    /// <summary>
    /// A slide that had the focus is gone; the focus stays in the carousel instead of being lost.
    /// </summary>
    private void KeepFocusInCarousel()
    {
        if (focusWasInSlide && !IsFocusIn(this))
        {
            Focus();
        }

        focusWasInSlide = false;
    }

    /// <summary>
    /// Whether the focused element of the focus scope (the keyboard focus when the window is active) is inside.
    /// </summary>
    private bool IsFocusIn(Visual? container)
        => container is not null &&
           FocusManager.GetFocusedElement(FocusManager.GetFocusScope(this)) is Visual focused &&
           container.IsAncestorOf(focused);

    private object? GetItemContent(int index)
    {
        if (index < 0 || index >= Items.Count)
        {
            return null;
        }

        var item = Items[index];

        // If using ItemTemplate, let the ContentPresenter handle it
        if (ItemTemplate is not null)
        {
            return item;
        }

        // If item is already a UIElement, use it directly
        if (item is UIElement)
        {
            return item;
        }

        // Otherwise return the item and let default binding handle it
        return item;
    }

    private void UpdateContent()
    {
        if (currentContent is null)
        {
            return;
        }

        currentContent.Content = GetItemContent(SelectedIndex);
        currentContent.ContentTemplate = ItemTemplate;

        if (nextContent is not null)
        {
            nextContent.ContentTemplate = ItemTemplate;
        }
    }

    /// <summary>
    /// Builds the dots again; only when the number of slides or the template changes, so a dot keeps its focus.
    /// </summary>
    private void RebuildIndicators()
    {
        if (indicatorsPanel is null)
        {
            return;
        }

        if (indicators.Count == Items.Count &&
            indicators.TrueForAll(x => ReferenceEquals(VisualTreeHelper.GetParent(x), indicatorsPanel)))
        {
            UpdateIndicatorStates();
            return;
        }

        foreach (var indicator in indicators)
        {
            (VisualTreeHelper.GetParent(indicator) as Panel)?.Children.Remove(indicator);
        }

        indicators.Clear();
        indicatorsPanel.Children.Clear();

        for (var i = 0; i < Items.Count; i++)
        {
            var indicator = new CarouselIndicator(this, i);
            indicators.Add(indicator);
            indicatorsPanel.Children.Add(indicator);
        }

        UpdateIndicatorStates();
    }

    /// <summary>
    /// The dot of the shown slide is selected and is the dots' single tab stop; the arrow keys move between them.
    /// </summary>
    private void UpdateIndicatorStates()
    {
        foreach (var indicator in indicators)
        {
            var isSelected = indicator.Index == SelectedIndex;
            indicator.IsSelected = isSelected;
            KeyboardNavigation.SetIsTabStop(indicator, isSelected);
            indicator.InvalidateVisual();
        }
    }

    private static void OnIndicatorAppearanceChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not Carousel carousel)
        {
            return;
        }

        foreach (var indicator in carousel.indicators)
        {
            indicator.InvalidateMeasure();
            indicator.InvalidateVisual();
        }
    }

    /// <summary>
    /// Without a loop, the previous arrow is off on the first slide and the next arrow on the last.
    /// </summary>
    private void UpdateNavigationButtons()
    {
        var canMove = Items.Count > 1;
        var focusedArrow = previousButton is { IsFocused: true }
            ? previousButton
            : nextButton is { IsFocused: true } ? nextButton : null;

        previousButton?.SetCurrentValue(IsEnabledProperty, canMove && (IsInfiniteLoop || SelectedIndex > 0));
        nextButton?.SetCurrentValue(IsEnabledProperty, canMove && (IsInfiniteLoop || SelectedIndex < Items.Count - 1));

        // An arrow turned off with the focus on it would lose the focus; it stays in the carousel.
        if (focusedArrow is { IsEnabled: false })
        {
            Focus();
        }
    }

    private static void OnIsInfiniteLoopChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is Carousel carousel)
        {
            carousel.UpdateNavigationButtons();
        }
    }

    private void RaiseSlideChangedAutomationEvents(
        int oldIndex,
        int newIndex)
    {
        // Only when a UI Automation client has asked for the carousel: no peers are created just to raise events.
        if (newIndex < 0 || UIElementAutomationPeer.FromElement(this) is not { } carouselPeer)
        {
            return;
        }

        if (GetIndicator(oldIndex) is { } oldDot &&
            UIElementAutomationPeer.FromElement(oldDot) is { } oldPeer)
        {
            oldPeer.RaisePropertyChangedEvent(SelectionItemPatternIdentifiers.IsSelectedProperty, true, false);
        }

        if (GetIndicator(newIndex) is { } newDot &&
            UIElementAutomationPeer.CreatePeerForElement(newDot) is { } newPeer)
        {
            newPeer.RaisePropertyChangedEvent(SelectionItemPatternIdentifiers.IsSelectedProperty, false, true);
            newPeer.RaiseAutomationEvent(AutomationEvents.SelectionItemPatternOnElementSelected);
        }

        // Announced when the user (or the app) changes the slide; auto-play would talk over everything else.
        if (!isAutoAdvancing)
        {
            carouselPeer.RaiseNotificationEvent(
                AutomationNotificationKind.ActionCompleted,
                AutomationNotificationProcessing.MostRecent,
                GetSlidePositionText(newIndex),
                "AtcCarouselSlideChanged");
        }
    }

    /// <summary>
    /// Auto-play runs only when it is on, not paused, and nobody is hovering, dragging or in the carousel.
    /// </summary>
    private void UpdateAutoPlay()
    {
        var shouldRun = AutoPlay &&
                        !IsAutoPlayPaused &&
                        IsLoaded &&
                        Items.Count > 1 &&
                        !(PauseOnHover && IsMouseOver) &&
                        !(isKeyboardInside && IsKeyboardFocusWithin) &&
                        !isDragging;

        if (!shouldRun)
        {
            StopAutoPlay();
        }
        else if (!IsAutoPlayRunning)
        {
            StartAutoPlay();
        }
    }

    private void StartAutoPlay()
    {
        if (autoPlayTimer is not null)
        {
            autoPlayTimer.Stop();
        }

        autoPlayTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(AutoPlayInterval),
        };
        autoPlayTimer.Tick += OnAutoPlayTick;
        autoPlayTimer.Start();
    }

    private void StopAutoPlay()
    {
        if (autoPlayTimer is not null)
        {
            autoPlayTimer.Stop();
            autoPlayTimer.Tick -= OnAutoPlayTick;
            autoPlayTimer = null;
        }
    }

    private void OnAutoPlayTick(
        object? sender,
        EventArgs e)
    {
        if (isTransitioning)
        {
            return;
        }

        isAutoAdvancing = true;
        Next();

        // With a transition, the slide changes when it ends (CompleteTransition clears the flag then).
        if (!isTransitioning)
        {
            isAutoAdvancing = false;
        }
    }

    private static void OnAutoPlayChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is Carousel { IsLoaded: true } carousel)
        {
            carousel.ApplyReducedMotionPause();
            carousel.UpdateAutoPlay();
        }
    }

    private static void OnAutoPlayConditionChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is Carousel carousel)
        {
            carousel.UpdateAutoPlay();
        }
    }

    private static void OnAutoPlayIntervalChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is Carousel { autoPlayTimer: not null } carousel)
        {
            carousel.autoPlayTimer.Interval = TimeSpan.FromMilliseconds((double)e.NewValue);
        }
    }
}