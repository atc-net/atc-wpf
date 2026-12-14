// ReSharper disable InvertIf
namespace Atc.Wpf.Hardware;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[UseDependencyPropertyTemplate(
    typeof(DevicePickerMembers),
    Exclude = ["DeviceError", "AutoRefreshOnDeviceChange", "ResolvedItemTemplate", "HasSelectedStateMessage"])]
[UseDependencyPropertyTemplate(typeof(LabelDevicePickerMembers<TopLevelWindowInfo?>))]
public partial class LabelWindowPicker : ILabelWindowPicker
{
    /// <summary>
    /// Occurs when the selection changes and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<TopLevelWindowInfo?>>? LostFocusValid;

    /// <summary>
    /// Occurs when the selection changes and fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<TopLevelWindowInfo?>>? LostFocusInvalid;

    private readonly LabelDevicePickerValidation<TopLevelWindowInfo> validation;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelWindowPicker"/> class.
    /// </summary>
    public LabelWindowPicker()
    {
        validation = new LabelDevicePickerValidation<TopLevelWindowInfo>(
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
        RoutedPropertyChangedEventArgs<TopLevelWindowInfo?> e)
        => validation.OnValueChanged(e);
}