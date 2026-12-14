namespace Atc.Wpf.Hardware.Pickers.Internal;

/// <summary>
/// The validation every <c>Label*</c> picker wrapper shares: a mandatory field needs a device, a disconnected device is
/// invalid, a device in use only shows a note, and the selected device's state is watched while it is selected.
/// </summary>
/// <typeparam name="TInfo">The type of the selected device.</typeparam>
internal sealed class LabelDevicePickerValidation<TInfo>
    where TInfo : class, IDeviceInfo, INotifyPropertyChanged
{
    private readonly LabelControl owner;
    private readonly Func<TInfo?> getValue;
    private readonly Action<ValueChangedEventArgs<TInfo?>> raiseValid;
    private readonly Action<ValueChangedEventArgs<TInfo?>> raiseInvalid;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelDevicePickerValidation{TInfo}"/> class.
    /// </summary>
    /// <param name="owner">The wrapper whose <c>ValidationText</c> is set.</param>
    /// <param name="getValue">Reads the wrapper's <c>Value</c>.</param>
    /// <param name="raiseValid">Raises the wrapper's <c>LostFocusValid</c> event.</param>
    /// <param name="raiseInvalid">Raises the wrapper's <c>LostFocusInvalid</c> event.</param>
    public LabelDevicePickerValidation(
        LabelControl owner,
        Func<TInfo?> getValue,
        Action<ValueChangedEventArgs<TInfo?>> raiseValid,
        Action<ValueChangedEventArgs<TInfo?>> raiseInvalid)
    {
        this.owner = owner;
        this.getValue = getValue;
        this.raiseValid = raiseValid;
        this.raiseInvalid = raiseInvalid;
    }

    /// <summary>
    /// Validates without raising events and tells whether the field is valid.
    /// A device in use only shows a note in the validation slot; it does not make the field invalid.
    /// </summary>
    /// <returns><see langword="true"/> when the field is valid.</returns>
    public bool IsValid()
    {
        Validate(oldValue: null, getValue(), raiseEvents: false);

        return string.IsNullOrEmpty(owner.ValidationText) || getValue() is { State: DeviceState.InUse };
    }

    /// <summary>
    /// Follows the selected device's state and validates; call it when the picker's value changes.
    /// </summary>
    /// <param name="e">The value change.</param>
    public void OnValueChanged(RoutedPropertyChangedEventArgs<TInfo?> e)
    {
        if (e.OldValue is not null)
        {
            e.OldValue.PropertyChanged -= OnValueStatePropertyChanged;
        }

        if (e.NewValue is not null)
        {
            e.NewValue.PropertyChanged += OnValueStatePropertyChanged;
        }

        Validate(e.OldValue, e.NewValue, raiseEvents: true);
    }

    // Re-validates when the selected device's state changes (it is in use after a probe, or unplugged);
    // without it the text only refreshes when another device is selected.
    private void OnValueStatePropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(IDeviceInfo.State))
        {
            return;
        }

        var value = getValue();
        Validate(value, value, raiseEvents: false);
    }

    private void Validate(
        TInfo? oldValue,
        TInfo? newValue,
        bool raiseEvents)
    {
        owner.IsValidationTextNote = false;
        owner.ValidationText = string.Empty;

        // The value the control holds is the one that counts, as the picker's change has reached it already.
        var value = getValue();

        if (owner.IsMandatory && value is null)
        {
            owner.ValidationText = Validations.DeviceIsRequired;
            Raise(raiseEvents, raiseInvalid);
            return;
        }

        if (value is { State: DeviceState.Disconnected })
        {
            owner.ValidationText = Validations.DeviceNoLongerAvailable;
            Raise(raiseEvents, raiseInvalid);
            return;
        }

        if (value is { State: DeviceState.InUse })
        {
            // Informational, not a hard validation failure: it stays inline in the validation slot
            // (no layout shift) and fires no event. A binding's error (a view model's) is shown in its place.
            owner.IsValidationTextNote = true;
            owner.ValidationText = Miscellaneous.DeviceInUse;
            return;
        }

        Raise(raiseEvents, raiseValid);

        void Raise(
            bool raise,
            Action<ValueChangedEventArgs<TInfo?>> action)
        {
            if (raise)
            {
                action(new ValueChangedEventArgs<TInfo?>(
                    ControlHelper.GetIdentifier(owner),
                    oldValue,
                    newValue));
            }
        }
    }
}