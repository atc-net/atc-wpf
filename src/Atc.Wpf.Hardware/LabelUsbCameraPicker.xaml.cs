// ReSharper disable InvertIf
namespace Atc.Wpf.Hardware;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[UseDependencyPropertyTemplate(
    typeof(DevicePickerMembers),
    Exclude = ["DeviceError", "AutoRefreshOnDeviceChange", "ResolvedItemTemplate", "HasSelectedStateMessage"])]
[UseDependencyPropertyTemplate(typeof(LabelDevicePickerMembers<UsbCameraInfo?>))]
public partial class LabelUsbCameraPicker : ILabelUsbCameraPicker
{
    [DependencyProperty(DefaultValue = false)]
    private bool showLivePreview;

    [DependencyProperty(DefaultValue = 240.0)]
    private double previewHeight;

    /// <summary>
    /// Gets or sets the preferred resolution and frame rate for the live preview; the device default is used when no exact match exists.
    /// </summary>
    [DependencyProperty(Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault)]
    private UsbCameraFormat? preferredFormat;

    /// <summary>
    /// Occurs when the selection changes and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<UsbCameraInfo?>>? LostFocusValid;

    /// <summary>
    /// Occurs when the selection changes and fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<UsbCameraInfo?>>? LostFocusInvalid;

    private readonly LabelDevicePickerValidation<UsbCameraInfo> validation;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelUsbCameraPicker"/> class.
    /// </summary>
    public LabelUsbCameraPicker()
    {
        validation = new LabelDevicePickerValidation<UsbCameraInfo>(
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
        RoutedPropertyChangedEventArgs<UsbCameraInfo?> e)
        => validation.OnValueChanged(e);
}