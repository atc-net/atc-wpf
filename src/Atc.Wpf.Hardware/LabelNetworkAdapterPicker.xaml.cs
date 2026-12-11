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

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelNetworkAdapterPicker"/> class.
    /// </summary>
    public LabelNetworkAdapterPicker()
    {
        InitializeComponent();
    }

    /// <inheritdoc />
    public override bool IsValid()
    {
        Validate(
            this,
            new RoutedPropertyChangedEventArgs<NetworkAdapterInfo?>(oldValue: null, newValue: Value),
            raiseEvents: false);

        // A device in use only shows a note in the validation slot; it does not make the field invalid.
        return string.IsNullOrEmpty(ValidationText) || Value is { State: DeviceState.InUse };
    }

    private void OnValueChanged(
        object sender,
        RoutedPropertyChangedEventArgs<NetworkAdapterInfo?> e)
    {
        if (e.OldValue is not null)
        {
            e.OldValue.PropertyChanged -= OnValueStatePropertyChanged;
        }

        if (e.NewValue is not null)
        {
            e.NewValue.PropertyChanged += OnValueStatePropertyChanged;
        }

        Validate(this, e, raiseEvents: true);
    }

    /// <summary>
    /// Re-validates when the selected device's <see cref="DeviceState"/> changes
    /// (e.g. it transitions to <see cref="DeviceState.InUse"/> after an in-use probe,
    /// or to <see cref="DeviceState.Disconnected"/> when the device is unplugged).
    /// Without this hook, the validation text only refreshes when a different
    /// device is selected.
    /// </summary>
    private void OnValueStatePropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(NetworkAdapterInfo.State))
        {
            return;
        }

        Validate(
            this,
            new RoutedPropertyChangedEventArgs<NetworkAdapterInfo?>(Value, Value),
            raiseEvents: false);
    }

    private static void Validate(
        LabelNetworkAdapterPicker control,
        RoutedPropertyChangedEventArgs<NetworkAdapterInfo?> e,
        bool raiseEvents)
    {
        control.ValidationText = string.Empty;

        if (control is { IsMandatory: true, Value: null })
        {
            control.ValidationText = Validations.DeviceIsRequired;

            if (raiseEvents)
            {
                OnLostFocusFireInvalidEvent(control, e);
            }

            return;
        }

        if (control.Value is { State: DeviceState.Disconnected })
        {
            control.ValidationText = Validations.DeviceNoLongerAvailable;

            if (raiseEvents)
            {
                OnLostFocusFireInvalidEvent(control, e);
            }

            return;
        }

        if (control.Value is { State: DeviceState.InUse })
        {
            control.ValidationText = Miscellaneous.DeviceInUse;
            return;
        }

        if (raiseEvents)
        {
            OnLostFocusFireValidEvent(control, e);
        }
    }

    private static void OnLostFocusFireValidEvent(
        LabelNetworkAdapterPicker control,
        RoutedPropertyChangedEventArgs<NetworkAdapterInfo?> e)
    {
        control.LostFocusValid?.Invoke(
            control,
            new ValueChangedEventArgs<NetworkAdapterInfo?>(
                ControlHelper.GetIdentifier(control),
                e.OldValue,
                e.NewValue));
    }

    private static void OnLostFocusFireInvalidEvent(
        LabelNetworkAdapterPicker control,
        RoutedPropertyChangedEventArgs<NetworkAdapterInfo?> e)
    {
        control.LostFocusInvalid?.Invoke(
            control,
            new ValueChangedEventArgs<NetworkAdapterInfo?>(
                ControlHelper.GetIdentifier(control),
                e.OldValue,
                e.NewValue));
    }
}