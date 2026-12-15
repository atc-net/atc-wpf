// ReSharper disable InconsistentNaming
namespace Atc.Wpf.Controls.Progressing;

/// <summary>An animated indicator that signals an ongoing operation, in one of several visual styles.</summary>
/// <remarks>
/// The indicator animates only while it is active and seen (loaded and visible), and stands still when Windows'
/// "Show animations" setting is off.
/// </remarks>
[DefaultStyleKey]
public sealed partial class LoadingIndicator : Control
{
    internal const string TemplateBorderName = "PART_Border";

    [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1306:Field names should begin with lower-case letter", Justification = "OK.")]
    [SuppressMessage("Style", "IDE1006:Naming Styles", Justification = "OK.")]
    [TemplatePartField(TemplateBorderName)]
    private Border? PART_Border;

    [DependencyProperty(
        PropertyChangedCallback = nameof(OnCustomColorBrushChanged))]
    private Brush? customColorBrush;

    [DependencyProperty(
        DefaultValue = 1,
        PropertyChangedCallback = nameof(OnSpeedRatioChanged))]
    private double speedRatio;

    [DependencyProperty(
        DefaultValue = true,
        PropertyChangedCallback = nameof(OnIsActiveChanged))]
    private bool isActive;

    [DependencyProperty(
        DefaultValue = LoadingIndicatorType.ArcsRing)]
    private LoadingIndicatorType mode;

    static LoadingIndicator()
    {
        OverrideDefaultStyleKey();
        StyleCheck.Register(typeof(LoadingIndicator));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LoadingIndicator"/> class.
    /// </summary>
    public LoadingIndicator()
    {
        // The animation repeats forever, so it runs only while the indicator is seen.
        IsVisibleChanged += OnIsVisibleChanged;
    }

    /// <summary>
    /// Gets or sets whether Windows shows animations (the "Show animations in Windows" setting); when it does not,
    /// the indicator stands still. Replaced in tests.
    /// </summary>
    internal Func<bool> AreAnimationsEnabled { get; set; } = static () => SystemParameters.ClientAreaAnimation;

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (CustomColorBrush is not null)
        {
            SetCurrentValue(ForegroundProperty, CustomColorBrush);
        }

        ResolveTemplateParts();
        UpdateAnimation();
    }

    private static void OnCustomColorBrushChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var loadingIndicator = (LoadingIndicator)d;

        if (e.NewValue is Brush newBrush)
        {
            loadingIndicator.SetCurrentValue(ForegroundProperty, newBrush);
        }
        else
        {
            loadingIndicator.ClearValue(ForegroundProperty);
        }
    }

    private static void OnSpeedRatioChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var loadingIndicator = (LoadingIndicator)d;

        if (loadingIndicator.PART_Border == null || !loadingIndicator.IsActive)
        {
            return;
        }

        SetStoryBoardSpeedRatio(loadingIndicator.PART_Border, (double)e.NewValue);
    }

    private static void OnIsActiveChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        ((LoadingIndicator)d).UpdateAnimation();
    }

    private void OnIsVisibleChanged(
        object sender,
        DependencyPropertyChangedEventArgs e)
    {
        // Windows' "Show animations" can be switched while the indicator is seen. The event is static, so it is
        // listened to only while the indicator is seen; a closed window leaves nothing behind.
        SystemParameters.StaticPropertyChanged -= OnSystemParametersChanged;

        if (IsVisible)
        {
            SystemParameters.StaticPropertyChanged += OnSystemParametersChanged;
        }

        UpdateAnimation();
    }

    private void OnSystemParametersChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (!string.Equals(e.PropertyName, nameof(SystemParameters.ClientAreaAnimation), StringComparison.Ordinal) ||
            Dispatcher.HasShutdownStarted)
        {
            return;
        }

        if (Dispatcher.CheckAccess())
        {
            UpdateAnimation();
        }
        else
        {
            _ = Dispatcher.BeginInvoke(UpdateAnimation);
        }
    }

    /// <summary>
    /// Shown while active; animated while active and seen, and paused on its first frame without Windows' animations.
    /// </summary>
    private void UpdateAnimation()
    {
        if (PART_Border == null)
        {
            return;
        }

        var animate = IsActive && IsVisible;

        VisualStateManager.GoToElementState(
            PART_Border,
            animate ? IndicatorVisualStateNames.ActiveState.Name : IndicatorVisualStateNames.InactiveState.Name,
            useTransitions: false);

        PART_Border.SetCurrentValue(
            VisibilityProperty,
            IsActive ? Visibility.Visible : Visibility.Collapsed);

        if (!animate)
        {
            return;
        }

        SetStoryBoardSpeedRatio(PART_Border, SpeedRatio);

        var animationsEnabled = AreAnimationsEnabled();

        foreach (var activeState in PART_Border.GetActiveVisualStates())
        {
            if (activeState.Storyboard is not { } storyboard)
            {
                continue;
            }

            if (!animationsEnabled)
            {
                storyboard.Pause(PART_Border);
            }
            else if (storyboard.GetIsPaused(PART_Border))
            {
                storyboard.Resume(PART_Border);
            }
        }
    }

    private static void SetStoryBoardSpeedRatio(
        FrameworkElement element,
        double speedRatio)
    {
        var activeStates = element.GetActiveVisualStates();
        foreach (var activeState in activeStates)
        {
            activeState.Storyboard.SetSpeedRatio(element, speedRatio);
        }
    }
}