// ReSharper disable PreferConcreteValueOverDefault
namespace Atc.Wpf.Forms;

/// <summary>
/// A labeled width × height input with decimal values and a unit, for example <c>3,00 m × 5,00 m</c>.
/// </summary>
public partial class LabelDecimalSizeBox : ILabelDecimalSizeBox
{
    /// <summary>
    /// Occurs when the width value changes in the inner width input box.
    /// </summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(RoutedPropertyChangedEventHandler<decimal>))]
    private static readonly RoutedEvent valueWidthChanged;

    /// <summary>
    /// Occurs when the height value changes in the inner height input box.
    /// </summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(RoutedPropertyChangedEventHandler<decimal>))]
    private static readonly RoutedEvent valueHeightChanged;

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

    /// <summary>
    /// Initializes static members of the <see cref="LabelDecimalSizeBox"/> class.
    /// A size can't be negative, so <c>Minimum</c> defaults to 0 here, and a change of <c>Minimum</c> or
    /// <c>Maximum</c> clamps the width and the height again.
    /// </summary>
    static LabelDecimalSizeBox()
    {
        MinimumProperty.OverrideMetadata(
            typeof(LabelDecimalSizeBox),
            new FrameworkPropertyMetadata(0m, OnLimitPropertyChanged));

        MaximumProperty.OverrideMetadata(
            typeof(LabelDecimalSizeBox),
            new FrameworkPropertyMetadata(OnLimitPropertyChanged));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelDecimalSizeBox"/> class.
    /// </summary>
    public LabelDecimalSizeBox()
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

    /// <summary>
    /// Occurs when an edit of <c>ValueWidth</c> ends: focus leaves the input box after the value changed.
    /// Carries the control identifier and the value from before and after the edit.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<decimal?>>? ValueWidthLostFocus;

    /// <summary>
    /// Occurs when an edit of <c>ValueHeight</c> ends: focus leaves the input box after the value changed.
    /// Carries the control identifier and the value from before and after the edit.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<decimal?>>? ValueHeightLostFocus;

    /// <inheritdoc />
    public override bool IsValid()
        => string.IsNullOrEmpty(ValidationText) && !HasDataErrors;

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
        var control = (LabelDecimalSizeBox)d;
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
        RoutedPropertyChangedEventArgs<decimal> e)
    {
        RaiseEvent(new RoutedPropertyChangedEventArgs<decimal>(
            e.OldValue,
            e.NewValue,
            ValueWidthChangedEvent));
    }

    private void OnValueHeightChanged(
        object sender,
        RoutedPropertyChangedEventArgs<decimal> e)
    {
        RaiseEvent(new RoutedPropertyChangedEventArgs<decimal>(
            e.OldValue,
            e.NewValue,
            ValueHeightChangedEvent));
    }
}