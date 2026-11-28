namespace Atc.Wpf.Hardware.Pickers.Internal;

/// <summary>
/// Exposes a <see cref="SerialPortPicker"/> to UI Automation, including the value pattern for reading and setting the selected port.
/// </summary>
public class SerialPortPickerAutomationPeer : UserControlAutomationPeer, IValueProvider
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SerialPortPickerAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The picker this peer exposes.</param>
    public SerialPortPickerAutomationPeer(SerialPortPicker owner)
        : base(owner)
    {
    }

    private SerialPortPicker SerialPortPicker => (SerialPortPicker)Owner;

    /// <inheritdoc />
    public bool IsReadOnly => false;

    /// <inheritdoc />
    public string Value => SerialPortPicker.Value?.PortName ?? string.Empty;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(SerialPortPicker);

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Custom;

    /// <inheritdoc />
    protected override string GetLocalizedControlTypeCore()
        => "serial port picker";

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface == PatternInterface.Value
            ? this
            : base.GetPattern(patternInterface);

    /// <summary>
    /// Selects the port whose port name or device ID matches <paramref name="value"/>; an empty value clears the selection.
    /// </summary>
    /// <param name="value">The port name (for example "COM3") or device ID to select.</param>
    /// <exception cref="ElementNotEnabledException">The picker is disabled.</exception>
    /// <exception cref="ArgumentException">No item matches <paramref name="value"/>; a refresh of the list is started, so a retry can find an item that is new since the list was read.</exception>
    public void SetValue(string value)
        => PickerValuePattern.SetValue(
            this,
            SerialPortPicker,
            SerialPortPicker.ValueProperty,
            SerialPortPicker.Ports,
            value,
            p => p.PortName,
            p => p.DeviceId,
            SerialPortPicker.RefreshListAsync);
}