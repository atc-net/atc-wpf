// ReSharper disable InvertIf
namespace Atc.Wpf.Hardware;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[UseDependencyPropertyTemplate(
    typeof(DevicePickerMembers),
    Exclude = ["DeviceError", "AutoRefreshOnDeviceChange", "ResolvedItemTemplate", "HasSelectedStateMessage"])]
[UseDependencyPropertyTemplate(typeof(LabelDevicePickerMembers<NetworkAdapterInfo?>))]
public partial class LabelNetworkAdapterPicker : ILabelNetworkAdapterPicker
{
    /// <summary>
    /// Occurs when the selection changes and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<NetworkAdapterInfo?>>? LostFocusValid;

    /// <summary>
    /// Occurs when the selection changes and fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<NetworkAdapterInfo?>>? LostFocusInvalid;

    private readonly LabelDevicePickerValidation<NetworkAdapterInfo> validation;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelNetworkAdapterPicker"/> class.
    /// </summary>
    public LabelNetworkAdapterPicker()
    {
        validation = new LabelDevicePickerValidation<NetworkAdapterInfo>(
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
        RoutedPropertyChangedEventArgs<NetworkAdapterInfo?> e)
        => validation.OnValueChanged(e);
}