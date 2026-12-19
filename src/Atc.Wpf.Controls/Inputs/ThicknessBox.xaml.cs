// ReSharper disable InconsistentNaming
namespace Atc.Wpf.Controls.Inputs;

/// <summary>
/// A control for editing <see cref="Thickness"/> values with four separate input boxes
/// for Left, Top, Right, and Bottom values.
/// </summary>
public partial class ThicknessBox
{
    /// <summary>
    /// Occurs when the <see cref="Thickness"/> value changes: once for each side that changed (typed, or set
    /// through <see cref="Value"/> or a side property), with that side's old and new value.
    /// </summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(RoutedPropertyChangedEventHandler<double?>))]
    private static readonly RoutedEvent valueChanged;

    [DependencyProperty]
    private bool hideUpDownButtons;

    [DependencyProperty(
        DefaultValue = PropertyDefaultValueConstants.MaxValue,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal)]
    private double maximum;

    [DependencyProperty(
        DefaultValue = PropertyDefaultValueConstants.MinValue,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal)]
    private double minimum;

    [DependencyProperty(
        PropertyChangedCallback = nameof(OnValuePropertyChanged),
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        IsAnimationProhibited = true)]
    private Thickness value;

    [DependencyProperty(
        PropertyChangedCallback = nameof(OnLeftPropertyChanged),
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        IsAnimationProhibited = true)]
    private double left;

    [DependencyProperty(
        PropertyChangedCallback = nameof(OnTopPropertyChanged),
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        IsAnimationProhibited = true)]
    private double top;

    [DependencyProperty(
        PropertyChangedCallback = nameof(OnRightPropertyChanged),
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        IsAnimationProhibited = true)]
    private double right;

    [DependencyProperty(
        PropertyChangedCallback = nameof(OnBottomPropertyChanged),
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        IsAnimationProhibited = true)]
    private double bottom;

    /// <summary>
    /// Occurs when the Left value has changed.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<double?>>? ValueLeftChanged;

    /// <summary>
    /// Occurs when the Top value has changed.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<double?>>? ValueTopChanged;

    /// <summary>
    /// Occurs when the Right value has changed.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<double?>>? ValueRightChanged;

    /// <summary>
    /// Occurs when the Bottom value has changed.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<double?>>? ValueBottomChanged;

    private bool suppressValueSync;

    /// <summary>
    /// Initializes a new instance of the <see cref="ThicknessBox"/> class.
    /// </summary>
    public ThicknessBox()
    {
        InitializeComponent();
    }

    private void OnValueLeftChanged(
        object sender,
        RoutedPropertyChangedEventArgs<double?> e)
    {
        if (e.OldValue is null || e.NewValue is null)
        {
            return;
        }

        ValueLeftChanged?.Invoke(
            this,
            new ValueChangedEventArgs<double?>(
                ControlHelper.GetIdentifier(this),
                e.OldValue,
                e.NewValue));
    }

    private void OnValueTopChanged(
        object sender,
        RoutedPropertyChangedEventArgs<double?> e)
    {
        if (e.OldValue is null || e.NewValue is null)
        {
            return;
        }

        ValueTopChanged?.Invoke(
            this,
            new ValueChangedEventArgs<double?>(
                ControlHelper.GetIdentifier(this),
                e.OldValue,
                e.NewValue));
    }

    private void OnValueRightChanged(
        object sender,
        RoutedPropertyChangedEventArgs<double?> e)
    {
        if (e.OldValue is null || e.NewValue is null)
        {
            return;
        }

        ValueRightChanged?.Invoke(
            this,
            new ValueChangedEventArgs<double?>(
                ControlHelper.GetIdentifier(this),
                e.OldValue,
                e.NewValue));
    }

    private void OnValueBottomChanged(
        object sender,
        RoutedPropertyChangedEventArgs<double?> e)
    {
        if (e.OldValue is null || e.NewValue is null)
        {
            return;
        }

        ValueBottomChanged?.Invoke(
            this,
            new ValueChangedEventArgs<double?>(
                ControlHelper.GetIdentifier(this),
                e.OldValue,
                e.NewValue));
    }

    private static void OnValuePropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (ThicknessBox)d;
        if (control.suppressValueSync)
        {
            return;
        }

        var oldValue = (Thickness)e.OldValue;
        var newValue = (Thickness)e.NewValue;
        control.suppressValueSync = true;

        try
        {
            // SetCurrentValue keeps bindings on the sides.
            control.SetCurrentValue(LeftProperty, newValue.Left);
            control.SetCurrentValue(TopProperty, newValue.Top);
            control.SetCurrentValue(RightProperty, newValue.Right);
            control.SetCurrentValue(BottomProperty, newValue.Bottom);
        }
        finally
        {
            control.suppressValueSync = false;
        }

        control.RaiseValueChangedForEachSide(oldValue, newValue);
    }

    private static void OnLeftPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (ThicknessBox)d;
        control.SyncValueFromComponents();
    }

    private static void OnTopPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (ThicknessBox)d;
        control.SyncValueFromComponents();
    }

    private static void OnRightPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (ThicknessBox)d;
        control.SyncValueFromComponents();
    }

    private static void OnBottomPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (ThicknessBox)d;
        control.SyncValueFromComponents();
    }

    private void SyncValueFromComponents()
    {
        if (suppressValueSync)
        {
            return;
        }

        suppressValueSync = true;

        Thickness oldValue;
        Thickness newValue;

        try
        {
            oldValue = Value;
            newValue = new Thickness(Left, Top, Right, Bottom);

            // SetCurrentValue keeps a binding on Value (a two-way binding still gets the new value).
            SetCurrentValue(ValueProperty, newValue);
        }
        finally
        {
            suppressValueSync = false;
        }

        RaiseValueChangedForEachSide(oldValue, newValue);
    }

    /// <summary>
    /// Raises <see cref="ValueChangedEvent"/> once for each side that changed, with that side's old and new value.
    /// </summary>
    private void RaiseValueChangedForEachSide(
        Thickness oldValue,
        Thickness newValue)
    {
        RaiseValueChangedIfChanged(oldValue.Left, newValue.Left);
        RaiseValueChangedIfChanged(oldValue.Top, newValue.Top);
        RaiseValueChangedIfChanged(oldValue.Right, newValue.Right);
        RaiseValueChangedIfChanged(oldValue.Bottom, newValue.Bottom);
    }

    [SuppressMessage("Major Code Smell", "S1244:Floating point numbers should not be tested for equality", Justification = "Any change of a side is reported.")]
    private void RaiseValueChangedIfChanged(
        double oldSide,
        double newSide)
    {
        if (oldSide.Equals(newSide))
        {
            return;
        }

        RaiseEvent(new RoutedPropertyChangedEventArgs<double?>(
            oldSide,
            newSide,
            ValueChangedEvent));
    }
}