// ReSharper disable InvertIf
namespace Atc.Wpf.Hardware;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[UseDependencyPropertyTemplate(
    typeof(DevicePickerMembers),
    Exclude = ["DeviceError", "AutoRefreshOnDeviceChange", "ResolvedItemTemplate", "HasSelectedStateMessage"])]
[UseDependencyPropertyTemplate(typeof(LabelDevicePickerMembers<AudioDeviceInfo?>))]
public partial class LabelAudioOutputPicker : ILabelAudioOutputPicker
{
    [DependencyProperty(DefaultValue = false)]
    private bool showLivePreview;

    [DependencyProperty(DefaultValue = 120.0)]
    private double previewHeight;

    /// <summary>
    /// Occurs when the selection changes and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<AudioDeviceInfo?>>? LostFocusValid;

    /// <summary>
    /// Occurs when the selection changes and fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<AudioDeviceInfo?>>? LostFocusInvalid;

    private readonly LabelDevicePickerValidation<AudioDeviceInfo> validation;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelAudioOutputPicker"/> class.
    /// </summary>
    public LabelAudioOutputPicker()
    {
        validation = new LabelDevicePickerValidation<AudioDeviceInfo>(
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
        RoutedPropertyChangedEventArgs<AudioDeviceInfo?> e)
        => validation.OnValueChanged(e);
}