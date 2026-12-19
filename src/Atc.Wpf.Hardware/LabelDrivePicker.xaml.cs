// ReSharper disable InvertIf
namespace Atc.Wpf.Hardware;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[UseDependencyPropertyTemplate(
    typeof(DevicePickerMembers),
    Exclude = ["DeviceError", "AutoRefreshOnDeviceChange", "ResolvedItemTemplate", "HasSelectedStateMessage"])]
[UseDependencyPropertyTemplate(typeof(LabelDevicePickerMembers<DiskDriveInfo?>))]
public partial class LabelDrivePicker : ILabelDrivePicker
{
    /// <summary>
    /// Occurs when the selection changes and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<DiskDriveInfo?>>? LostFocusValid;

    /// <summary>
    /// Occurs when the selection changes and fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<DiskDriveInfo?>>? LostFocusInvalid;

    private readonly LabelDevicePickerValidation<DiskDriveInfo> validation;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelDrivePicker"/> class.
    /// </summary>
    public LabelDrivePicker()
    {
        validation = new LabelDevicePickerValidation<DiskDriveInfo>(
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
        RoutedPropertyChangedEventArgs<DiskDriveInfo?> e)
        => validation.OnValueChanged(e);
}