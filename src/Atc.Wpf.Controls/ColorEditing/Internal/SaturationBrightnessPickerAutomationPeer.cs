namespace Atc.Wpf.Controls.ColorEditing.Internal;

/// <summary>
/// Tells a screen reader the saturation and the brightness a <see cref="SaturationBrightnessPicker"/> shows, as one text
/// ("Saturation 25 %, brightness 75 %"). The keys change them; the text is read only. A name the app gives with
/// <see cref="AutomationProperties.NameProperty"/> wins.
/// </summary>
internal sealed class SaturationBrightnessPickerAutomationPeer : FrameworkElementAutomationPeer, IValueProvider
{
    private readonly SaturationBrightnessPicker picker;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaturationBrightnessPickerAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The picker.</param>
    public SaturationBrightnessPickerAutomationPeer(
        SaturationBrightnessPicker owner)
        : base(owner)
        => picker = owner;

    /// <inheritdoc />
    public string Value
        => SaturationBrightnessPicker.Describe(picker.Saturation, picker.Brightness);

    /// <inheritdoc />
    public bool IsReadOnly
        => true;

    /// <inheritdoc />
    public void SetValue(string value)
        => throw new InvalidOperationException("The value is read only; use the arrow keys.");

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface == PatternInterface.Value
            ? this
            : base.GetPattern(patternInterface);

    /// <summary>
    /// Raises the change of the value for an assistive technology.
    /// </summary>
    /// <param name="oldValue">The old text.</param>
    public void RaiseValueChanged(string oldValue)
        => RaisePropertyChangedEvent(
            ValuePatternIdentifiers.ValueProperty,
            oldValue,
            Value);

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(SaturationBrightnessPicker);

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Custom;

    /// <inheritdoc />
    protected override string GetNameCore()
    {
        var name = base.GetNameCore();
        return string.IsNullOrEmpty(name)
            ? Atc.Wpf.Controls.Resources.Miscellaneous.SaturationAndBrightness
            : name;
    }

    /// <inheritdoc />
    protected override List<AutomationPeer>? GetChildrenCore()
        => null;
}