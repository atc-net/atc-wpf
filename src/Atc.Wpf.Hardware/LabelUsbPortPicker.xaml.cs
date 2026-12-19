// ReSharper disable InvertIf
namespace Atc.Wpf.Hardware;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[UseDependencyPropertyTemplate(
    typeof(DevicePickerMembers),
    Exclude = ["DeviceError", "AutoRefreshOnDeviceChange", "ResolvedItemTemplate", "HasSelectedStateMessage"])]
[UseDependencyPropertyTemplate(typeof(LabelDevicePickerMembers<UsbDeviceInfo?>))]
public partial class LabelUsbPortPicker : ILabelUsbPortPicker
{
    [DependencyProperty(DefaultValue = UsbDeviceClassFilter.None)]
    private UsbDeviceClassFilter classFilter;

    /// <summary>
    /// Occurs when the selection changes and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<UsbDeviceInfo?>>? LostFocusValid;

    /// <summary>
    /// Occurs when the selection changes and fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<UsbDeviceInfo?>>? LostFocusInvalid;

    private readonly LabelDevicePickerValidation<UsbDeviceInfo> validation;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelUsbPortPicker"/> class.
    /// </summary>
    public LabelUsbPortPicker()
    {
        validation = new LabelDevicePickerValidation<UsbDeviceInfo>(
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
        RoutedPropertyChangedEventArgs<UsbDeviceInfo?> e)
        => validation.OnValueChanged(e);
}