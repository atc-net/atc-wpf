// ReSharper disable InvertIf
namespace Atc.Wpf.Hardware;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[UseDependencyPropertyTemplate(
    typeof(DevicePickerMembers),
    Exclude = ["DeviceError", "AutoRefreshOnDeviceChange", "ResolvedItemTemplate", "HasSelectedStateMessage"])]
[UseDependencyPropertyTemplate(typeof(LabelDevicePickerMembers<RunningProcessInfo?>))]
public partial class LabelProcessPicker : ILabelProcessPicker
{
    /// <summary>
    /// Occurs when the selection changes and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<RunningProcessInfo?>>? LostFocusValid;

    /// <summary>
    /// Occurs when the selection changes and fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<RunningProcessInfo?>>? LostFocusInvalid;

    private readonly LabelDevicePickerValidation<RunningProcessInfo> validation;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelProcessPicker"/> class.
    /// </summary>
    public LabelProcessPicker()
    {
        validation = new LabelDevicePickerValidation<RunningProcessInfo>(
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
        RoutedPropertyChangedEventArgs<RunningProcessInfo?> e)
        => validation.OnValueChanged(e);
}