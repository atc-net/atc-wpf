namespace Atc.Wpf.Controls.Progressing;

/// <summary>An animated placeholder shape used to build skeleton loading screens.</summary>
/// <remarks>
/// The placeholder animates (<see cref="IsAnimating"/>) only while it is active and seen (loaded and visible), and
/// stands still when Windows' "Show animations" setting is off.
/// </remarks>
[DefaultStyleKey]
public sealed partial class SkeletonElement : Control
{
    private static readonly DependencyPropertyKey IsAnimatingPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(IsAnimating),
        typeof(bool),
        typeof(SkeletonElement),
        new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

    /// <summary>Identifies the <see cref="IsAnimating"/> property.</summary>
    public static readonly DependencyProperty IsAnimatingProperty = IsAnimatingPropertyKey.DependencyProperty;

    [DependencyProperty(DefaultValue = SkeletonShape.Rectangle)]
    private SkeletonShape shape;

    [DependencyProperty(DefaultValue = SkeletonAnimationType.Shimmer)]
    private SkeletonAnimationType animationType;

    [DependencyProperty(DefaultValue = "new CornerRadius(4)")]
    private CornerRadius cornerRadius;

    [DependencyProperty(
        DefaultValue = true,
        PropertyChangedCallback = nameof(OnIsActiveChanged))]
    private bool isActive;

    static SkeletonElement()
    {
        OverrideDefaultStyleKey();
        StyleCheck.Register(typeof(SkeletonElement));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SkeletonElement"/> class.
    /// </summary>
    public SkeletonElement()
    {
        // The animation repeats forever, so it runs only while the placeholder is seen.
        IsVisibleChanged += OnIsVisibleChanged;
    }

    /// <summary>
    /// Gets a value indicating whether the placeholder animates: it is <see cref="IsActive"/>, it is seen (loaded and
    /// visible), and Windows shows animations. The templates start and stop their animation on it.
    /// </summary>
    public bool IsAnimating
        => (bool)GetValue(IsAnimatingProperty);

    /// <summary>
    /// Gets or sets whether Windows shows animations (the "Show animations in Windows" setting); when it does not,
    /// the placeholder stands still. Replaced in tests.
    /// </summary>
    internal Func<bool> AreAnimationsEnabled { get; set; } = static () => SystemParameters.ClientAreaAnimation;

    private static void OnIsActiveChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((SkeletonElement)d).UpdateIsAnimating();

    private void OnIsVisibleChanged(
        object sender,
        DependencyPropertyChangedEventArgs e)
    {
        // Windows' "Show animations" can be switched while the placeholder is seen. The event is static, so it is
        // listened to only while the placeholder is seen; a closed window leaves nothing behind.
        SystemParameters.StaticPropertyChanged -= OnSystemParametersChanged;

        if (IsVisible)
        {
            SystemParameters.StaticPropertyChanged += OnSystemParametersChanged;
        }

        UpdateIsAnimating();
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
            UpdateIsAnimating();
        }
        else
        {
            _ = Dispatcher.BeginInvoke(UpdateIsAnimating);
        }
    }

    private void UpdateIsAnimating()
        => SetValue(
            IsAnimatingPropertyKey,
            BooleanBoxes.Box(IsActive && IsVisible && AreAnimationsEnabled()));
}