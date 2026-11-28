namespace Atc.Wpf.Hardware.Pickers.Internal;

/// <summary>
/// Exposes a <see cref="NetworkAdapterPicker"/> to UI Automation, including the value pattern for reading and setting the selected adapter.
/// </summary>
public class NetworkAdapterPickerAutomationPeer : UserControlAutomationPeer, IValueProvider
{
    /// <summary>
    /// Initializes a new instance of the <see cref="NetworkAdapterPickerAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The picker this peer exposes.</param>
    public NetworkAdapterPickerAutomationPeer(NetworkAdapterPicker owner)
        : base(owner)
    {
    }

    private NetworkAdapterPicker NetworkAdapterPicker
        => (NetworkAdapterPicker)Owner;

    /// <inheritdoc />
    public bool IsReadOnly => false;

    /// <inheritdoc />
    public string Value
        => NetworkAdapterPicker.Value?.FriendlyName ?? string.Empty;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(NetworkAdapterPicker);

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Custom;

    /// <inheritdoc />
    protected override string GetLocalizedControlTypeCore()
        => "network adapter picker";

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface == PatternInterface.Value
            ? this
            : base.GetPattern(patternInterface);

    /// <summary>
    /// Selects the adapter whose device ID or friendly name matches <paramref name="value"/>; an empty value clears the selection.
    /// </summary>
    /// <param name="value">The device ID or friendly name to select.</param>
    /// <exception cref="ElementNotEnabledException">The picker is disabled.</exception>
    /// <exception cref="ArgumentException">No item matches <paramref name="value"/>; a refresh of the list is started, so a retry can find an item that is new since the list was read.</exception>
    public void SetValue(string value)
        => PickerValuePattern.SetValue(
            this,
            NetworkAdapterPicker,
            NetworkAdapterPicker.ValueProperty,
            NetworkAdapterPicker.Adapters,
            value,
            a => a.DeviceId,
            a => a.FriendlyName,
            NetworkAdapterPicker.RefreshListAsync);
}