namespace Atc.Wpf.Controls.ColorEditing.Internal;

/// <summary>
/// Tells a screen reader that a colour slider is a vertical slider: its name, its range and its value, which it can set.
/// A name the app gives with <see cref="AutomationProperties.NameProperty"/> wins.
/// </summary>
internal sealed class ColorSliderAutomationPeer : FrameworkElementAutomationPeer, IRangeValueProvider
{
    private readonly SliderBase slider;

    /// <summary>
    /// Initializes a new instance of the <see cref="ColorSliderAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The slider.</param>
    public ColorSliderAutomationPeer(SliderBase owner)
        : base(owner)
        => slider = owner;

    /// <inheritdoc />
    public double Value
        => slider.RangeValue;

    /// <inheritdoc />
    public bool IsReadOnly
        => !slider.IsEnabled;

    /// <inheritdoc />
    public double Maximum
        => slider.RangeMaximum;

    /// <inheritdoc />
    public double Minimum
        => slider.RangeMinimum;

    /// <inheritdoc />
    public double LargeChange
        => (Maximum - Minimum) / 10;

    /// <inheritdoc />
    public double SmallChange
        => (Maximum - Minimum) / 100;

    /// <inheritdoc />
    public void SetValue(double value)
    {
        if (!slider.IsEnabled)
        {
            throw new ElementNotEnabledException();
        }

        if (value < Minimum || value > Maximum)
        {
            throw new ArgumentOutOfRangeException(nameof(value));
        }

        slider.RangeValue = value;
    }

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface == PatternInterface.RangeValue
            ? this
            : base.GetPattern(patternInterface);

    /// <summary>
    /// Raises the change of the value for an assistive technology.
    /// </summary>
    /// <param name="oldValue">The old value.</param>
    /// <param name="newValue">The new value.</param>
    public void RaiseValueChanged(
        double oldValue,
        double newValue)
        => RaisePropertyChangedEvent(
            RangeValuePatternIdentifiers.ValueProperty,
            oldValue,
            newValue);

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => slider.GetType().Name;

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Slider;

    /// <inheritdoc />
    protected override AutomationOrientation GetOrientationCore()
        => AutomationOrientation.Vertical;

    /// <inheritdoc />
    protected override string GetNameCore()
    {
        var name = base.GetNameCore();
        return string.IsNullOrEmpty(name)
            ? slider.AutomationLabel
            : name;
    }

    /// <inheritdoc />
    protected override List<AutomationPeer>? GetChildrenCore()
        => null;
}