// ReSharper disable InvertIf
namespace Atc.Wpf.Hardware;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[UseDependencyPropertyTemplate(
    typeof(DevicePickerMembers),
    Exclude = ["DeviceError", "AutoRefreshOnDeviceChange", "ResolvedItemTemplate", "HasSelectedStateMessage"])]
[UseDependencyPropertyTemplate(typeof(LabelDevicePickerMembers<SerialPortInfo?>))]
public partial class LabelSerialPortPicker : ILabelSerialPortPicker
{
    [DependencyProperty(DefaultValue = false)]
    private bool detectInUseState;

    /// <summary>
    /// Occurs when the selection changes and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<SerialPortInfo?>>? LostFocusValid;

    /// <summary>
    /// Occurs when the selection changes and fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<SerialPortInfo?>>? LostFocusInvalid;

    private readonly LabelDevicePickerValidation<SerialPortInfo> validation;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelSerialPortPicker"/> class.
    /// </summary>
    public LabelSerialPortPicker()
    {
        validation = new LabelDevicePickerValidation<SerialPortInfo>(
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
        RoutedPropertyChangedEventArgs<SerialPortInfo?> e)
        => validation.OnValueChanged(e);
}