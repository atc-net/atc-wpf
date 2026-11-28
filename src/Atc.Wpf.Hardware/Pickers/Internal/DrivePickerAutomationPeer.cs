namespace Atc.Wpf.Hardware.Pickers.Internal;

/// <summary>
/// Exposes a <see cref="DrivePicker"/> to UI Automation, including the value pattern for reading and setting the selected drive.
/// </summary>
public class DrivePickerAutomationPeer : UserControlAutomationPeer, IValueProvider
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DrivePickerAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The picker this peer exposes.</param>
    public DrivePickerAutomationPeer(DrivePicker owner)
        : base(owner)
    {
    }

    private DrivePicker DrivePicker => (DrivePicker)Owner;

    /// <inheritdoc />
    public bool IsReadOnly => false;

    /// <inheritdoc />
    public string Value => DrivePicker.Value?.FriendlyName ?? string.Empty;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(DrivePicker);

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Custom;

    /// <inheritdoc />
    protected override string GetLocalizedControlTypeCore()
        => "drive picker";

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface == PatternInterface.Value
            ? this
            : base.GetPattern(patternInterface);

    /// <summary>
    /// Selects the drive whose device ID or friendly name matches <paramref name="value"/>; an empty value clears the selection.
    /// </summary>
    /// <param name="value">The device ID or friendly name to select.</param>
    /// <exception cref="ElementNotEnabledException">The picker is disabled.</exception>
    /// <exception cref="ArgumentException">No item matches <paramref name="value"/>; a refresh of the list is started, so a retry can find an item that is new since the list was read.</exception>
    public void SetValue(string value)
        => PickerValuePattern.SetValue(
            this,
            DrivePicker,
            DrivePicker.ValueProperty,
            DrivePicker.Drives,
            value,
            d => d.DeviceId,
            d => d.FriendlyName,
            DrivePicker.RefreshListAsync);
}