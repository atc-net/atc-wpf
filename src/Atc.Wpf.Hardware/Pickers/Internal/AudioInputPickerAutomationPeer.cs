namespace Atc.Wpf.Hardware.Pickers.Internal;

/// <summary>
/// Exposes an <see cref="AudioInputPicker"/> to UI Automation, including the value pattern for reading and setting the selected device.
/// </summary>
public class AudioInputPickerAutomationPeer : UserControlAutomationPeer, IValueProvider
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AudioInputPickerAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The picker this peer exposes.</param>
    public AudioInputPickerAutomationPeer(AudioInputPicker owner)
        : base(owner)
    {
    }

    private AudioInputPicker AudioInputPicker => (AudioInputPicker)Owner;

    /// <inheritdoc />
    public bool IsReadOnly => false;

    /// <inheritdoc />
    public string Value => AudioInputPicker.Value?.FriendlyName ?? string.Empty;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(AudioInputPicker);

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Custom;

    /// <inheritdoc />
    protected override string GetLocalizedControlTypeCore()
        => "audio input picker";

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface == PatternInterface.Value
            ? this
            : base.GetPattern(patternInterface);

    /// <summary>
    /// Selects the device whose device ID or friendly name matches <paramref name="value"/>; an empty value clears the selection.
    /// </summary>
    /// <param name="value">The device ID or friendly name to select.</param>
    /// <exception cref="ElementNotEnabledException">The picker is disabled.</exception>
    /// <exception cref="ArgumentException">No item matches <paramref name="value"/>; a refresh of the list is started, so a retry can find an item that is new since the list was read.</exception>
    public void SetValue(string value)
        => PickerValuePattern.SetValue(
            this,
            AudioInputPicker,
            AudioInputPicker.ValueProperty,
            AudioInputPicker.Devices,
            value,
            d => d.DeviceId,
            d => d.FriendlyName,
            AudioInputPicker.RefreshListAsync);
}