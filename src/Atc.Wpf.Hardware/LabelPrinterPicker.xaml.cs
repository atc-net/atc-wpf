// ReSharper disable InvertIf
namespace Atc.Wpf.Hardware;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[UseDependencyPropertyTemplate(
    typeof(DevicePickerMembers),
    Exclude = ["DeviceError", "AutoRefreshOnDeviceChange", "ResolvedItemTemplate", "HasSelectedStateMessage"])]
[UseDependencyPropertyTemplate(typeof(LabelDevicePickerMembers<PrinterInfo?>))]
public partial class LabelPrinterPicker : ILabelPrinterPicker
{
    /// <summary>
    /// Occurs when the selection changes and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<PrinterInfo?>>? LostFocusValid;

    /// <summary>
    /// Occurs when the selection changes and fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<PrinterInfo?>>? LostFocusInvalid;

    private readonly LabelDevicePickerValidation<PrinterInfo> validation;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelPrinterPicker"/> class.
    /// </summary>
    public LabelPrinterPicker()
    {
        validation = new LabelDevicePickerValidation<PrinterInfo>(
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
        RoutedPropertyChangedEventArgs<PrinterInfo?> e)
        => validation.OnValueChanged(e);
}