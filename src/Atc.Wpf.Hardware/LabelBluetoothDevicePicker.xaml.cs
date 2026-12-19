// ReSharper disable InvertIf
namespace Atc.Wpf.Hardware;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[UseDependencyPropertyTemplate(
    typeof(DevicePickerMembers),
    Exclude = ["DeviceError", "AutoRefreshOnDeviceChange", "ResolvedItemTemplate", "HasSelectedStateMessage"])]
[UseDependencyPropertyTemplate(typeof(LabelDevicePickerMembers<BluetoothDeviceInfo?>))]
public partial class LabelBluetoothDevicePicker : ILabelBluetoothDevicePicker
{
    /// <summary>
    /// Occurs when the selection changes and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<BluetoothDeviceInfo?>>? LostFocusValid;

    /// <summary>
    /// Occurs when the selection changes and fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<BluetoothDeviceInfo?>>? LostFocusInvalid;

    private readonly LabelDevicePickerValidation<BluetoothDeviceInfo> validation;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelBluetoothDevicePicker"/> class.
    /// </summary>
    public LabelBluetoothDevicePicker()
    {
        validation = new LabelDevicePickerValidation<BluetoothDeviceInfo>(
            this,
            () => Value,
            args => LostFocusValid?.Invoke(this, args),
            args => LostFocusInvalid?.Invoke(this, args));

        InitializeComponent();
    }

    /// <inheritdoc />
    public override bool IsValid()
        => validation.IsValid() && !HasDataErrors;

    private void OnValueChanged(
        object sender,
        RoutedPropertyChangedEventArgs<BluetoothDeviceInfo?> e)
        => validation.OnValueChanged(e);
}