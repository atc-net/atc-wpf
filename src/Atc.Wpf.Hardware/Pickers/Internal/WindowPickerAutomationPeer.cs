namespace Atc.Wpf.Hardware.Pickers.Internal;

/// <summary>
/// Exposes a <see cref="WindowPicker"/> to UI Automation, including the value pattern for reading and setting the selected window.
/// </summary>
public class WindowPickerAutomationPeer : UserControlAutomationPeer, IValueProvider
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WindowPickerAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The picker this peer exposes.</param>
    public WindowPickerAutomationPeer(WindowPicker owner)
        : base(owner)
    {
    }

    private WindowPicker WindowPicker => (WindowPicker)Owner;

    /// <inheritdoc />
    public bool IsReadOnly => false;

    /// <inheritdoc />
    public string Value => WindowPicker.Value?.FriendlyName ?? string.Empty;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(WindowPicker);

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Custom;

    /// <inheritdoc />
    protected override string GetLocalizedControlTypeCore()
        => "window picker";

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface == PatternInterface.Value
            ? this
            : base.GetPattern(patternInterface);

    /// <summary>
    /// Selects the window whose device ID or friendly name matches <paramref name="value"/>; an empty value clears the selection.
    /// </summary>
    /// <param name="value">The device ID or friendly name to select.</param>
    /// <exception cref="ElementNotEnabledException">The picker is disabled.</exception>
    /// <exception cref="ArgumentException">No item matches <paramref name="value"/>; a refresh of the list is started, so a retry can find an item that is new since the list was read.</exception>
    public void SetValue(string value)
        => PickerValuePattern.SetValue(
            this,
            WindowPicker,
            WindowPicker.ValueProperty,
            WindowPicker.Windows,
            value,
            w => w.DeviceId,
            w => w.FriendlyName,
            WindowPicker.RefreshListAsync);
}