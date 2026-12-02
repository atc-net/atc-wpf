// ReSharper disable InconsistentNaming
namespace Atc.Wpf.Controls.Inputs;

/// <summary>
/// A width × height input with decimal values and a unit, for example <c>3,00 m × 5,00 m</c>.
/// </summary>
public partial class DecimalSizeBox
{
    /// <summary>Occurs when the value in the width input box changes.</summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(RoutedPropertyChangedEventHandler<decimal>))]
    private static readonly RoutedEvent valueWidthChanged;

    /// <summary>Occurs when the value in the height input box changes.</summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(RoutedPropertyChangedEventHandler<decimal>))]
    private static readonly RoutedEvent valueHeightChanged;

    /// <summary>Whether the spin buttons of both input boxes are hidden.</summary>
    [DependencyProperty(DefaultValue = false)]
    private bool hideUpDownButtons;

    /// <summary>The number of decimal places shown in both input boxes.</summary>
    [DependencyProperty(
        DefaultValue = 2,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault)]
    private int decimalPlaces;

    /// <summary>The lowest value of both input boxes. A size can't be negative, so the default is 0.</summary>
    [DependencyProperty(
        DefaultValue = 0,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        PropertyChangedCallback = nameof(OnLimitPropertyChanged))]
    private decimal minimum;

    /// <summary>The highest value of both input boxes.</summary>
    [DependencyProperty(
        DefaultValue = PropertyDefaultValueConstants.MaxValue,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        PropertyChangedCallback = nameof(OnLimitPropertyChanged))]
    private decimal maximum;

    /// <summary>The text shown before the width value.</summary>
    [DependencyProperty(
        DefaultValue = "",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal)]
    private string prefixTextWidth;

    /// <summary>The text shown before the height value.</summary>
    [DependencyProperty(
        DefaultValue = "",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal)]
    private string prefixTextHeight;

    /// <summary>The text shown after both values, for example a unit such as <c>m</c>, <c>mm</c> or <c>in</c>.</summary>
    [DependencyProperty(
        DefaultValue = "",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal)]
    private string suffixText;

    /// <summary>The text shown between the width and the height input boxes.</summary>
    [DependencyProperty(
        DefaultValue = "×",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal)]
    private string separator;

    /// <summary>The width value.</summary>
    [DependencyProperty(
        DefaultValue = 0,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        CoerceValueCallback = nameof(CoerceSizeValue),
        IsAnimationProhibited = true,
        DefaultUpdateSourceTrigger = UpdateSourceTrigger.LostFocus)]
    private decimal valueWidth;

    /// <summary>The height value.</summary>
    [DependencyProperty(
        DefaultValue = 0,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        CoerceValueCallback = nameof(CoerceSizeValue),
        IsAnimationProhibited = true,
        DefaultUpdateSourceTrigger = UpdateSourceTrigger.LostFocus)]
    private decimal valueHeight;

    /// <summary>Occurs when an edit of <see cref="ValueWidth"/> ends: focus leaves the input box after the value changed. Carries the control identifier and the value from before and after the edit.</summary>
    public event EventHandler<ValueChangedEventArgs<decimal?>>? ValueWidthLostFocus;

    /// <summary>Occurs when an edit of <see cref="ValueHeight"/> ends: focus leaves the input box after the value changed. Carries the control identifier and the value from before and after the edit.</summary>
    public event EventHandler<ValueChangedEventArgs<decimal?>>? ValueHeightLostFocus;

    static DecimalSizeBox()
    {
        // After a box's clear button has run (the box handles the command), pass the cleared value on at once: a
        // click commits, only typed text waits for the focus to leave.
        EventManager.RegisterClassHandler(
            typeof(DecimalSizeBox),
            CommandManager.ExecutedEvent,
            new ExecutedRoutedEventHandler(OnCommandExecuted),
            handledEventsToo: true);
    }

    /// <summary>Initializes a new instance of the <see cref="DecimalSizeBox"/> class.</summary>
    public DecimalSizeBox()
    {
        InitializeComponent();

        _ = new LostFocusValueTracker<decimal>(
            this,
            () => ValueWidth,
            (oldValue, newValue) => ValueWidthLostFocus?.Invoke(
                this,
                new ValueChangedEventArgs<decimal?>(ControlHelper.GetIdentifier(this), oldValue, newValue)));

        _ = new LostFocusValueTracker<decimal>(
            this,
            () => ValueHeight,
            (oldValue, newValue) => ValueHeightLostFocus?.Invoke(
                this,
                new ValueChangedEventArgs<decimal?>(ControlHelper.GetIdentifier(this), oldValue, newValue)));
    }

    private static void OnLimitPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        d.CoerceValue(ValueWidthProperty);
        d.CoerceValue(ValueHeightProperty);
    }

    private static object CoerceSizeValue(
        DependencyObject d,
        object baseValue)
    {
        var control = (DecimalSizeBox)d;
        var value = (decimal)baseValue;

        // Same order as NumericBox: below Minimum wins over above Maximum.
        if (value < control.Minimum)
        {
            return control.Minimum;
        }

        return value > control.Maximum
            ? control.Maximum
            : value;
    }

    private void OnValueWidthChanged(
        object sender,
        RoutedPropertyChangedEventArgs<double?> e)
    {
        if (e.OldValue is null || e.NewValue is null)
        {
            return;
        }

        RaiseEvent(
            new RoutedPropertyChangedEventArgs<decimal>(
                (decimal)e.OldValue,
                (decimal)e.NewValue,
                ValueWidthChangedEvent));
    }

    private void OnValueHeightChanged(
        object sender,
        RoutedPropertyChangedEventArgs<double?> e)
    {
        if (e.OldValue is null || e.NewValue is null)
        {
            return;
        }

        RaiseEvent(
            new RoutedPropertyChangedEventArgs<decimal>(
                (decimal)e.OldValue,
                (decimal)e.NewValue,
                ValueHeightChangedEvent));
    }

    private static void OnCommandExecuted(
        object sender,
        ExecutedRoutedEventArgs e)
    {
        if (e.Command != AtcAppsCommands.ClearControlCommand || sender is not DecimalSizeBox box)
        {
            return;
        }

        box.GetBindingExpression(ValueWidthProperty)?.UpdateSource();
        box.GetBindingExpression(ValueHeightProperty)?.UpdateSource();
    }
}