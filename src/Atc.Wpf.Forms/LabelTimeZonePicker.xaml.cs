// ReSharper disable InvertIf
namespace Atc.Wpf.Forms;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
public partial class LabelTimeZonePicker : ILabelTimeZonePicker
{
    [DependencyProperty]
    private TimeZoneInfo? value;

    /// <summary>
    /// Whether an × in the drop-down clears the selected time zone (a mandatory field then shows its validation message). Off by
    /// default.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool showClearTextButton;

    [DependencyProperty(DefaultValue = "")]
    private string watermarkText;

    /// <summary>
    /// Occurs when the selected time zone changes and passes validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<TimeZoneInfo?>>? LostFocusValid;

    /// <summary>
    /// Occurs when the selected time zone changes and fails validation.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<TimeZoneInfo?>>? LostFocusInvalid;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelTimeZonePicker"/> class.
    /// </summary>
    public LabelTimeZonePicker()
    {
        InitializeComponent();
    }

    /// <inheritdoc />
    public override bool IsValid()
    {
        Validate(
            this,
            new RoutedPropertyChangedEventArgs<TimeZoneInfo?>(oldValue: null, newValue: Value),
            raiseEvents: false);

        return string.IsNullOrEmpty(ValidationText) && !HasDataErrors;
    }

    private void OnValueChanged(
        object sender,
        RoutedPropertyChangedEventArgs<TimeZoneInfo?> e)
    {
        Validate(this, e, raiseEvents: true);
    }

    private static void Validate(
        LabelTimeZonePicker control,
        RoutedPropertyChangedEventArgs<TimeZoneInfo?> e,
        bool raiseEvents)
    {
        control.ValidationText = string.Empty;

        if (control is { IsMandatory: true, Value: null })
        {
            control.ValidationText = Validations.FieldIsRequired;

            if (raiseEvents)
            {
                OnLostFocusFireInvalidEvent(control, e);
            }

            return;
        }

        if (raiseEvents)
        {
            OnLostFocusFireValidEvent(control, e);
        }
    }

    private static void OnLostFocusFireValidEvent(
        LabelTimeZonePicker control,
        RoutedPropertyChangedEventArgs<TimeZoneInfo?> e)
    {
        control.LostFocusValid?.Invoke(
            control,
            new ValueChangedEventArgs<TimeZoneInfo?>(
                ControlHelper.GetIdentifier(control),
                e.OldValue,
                e.NewValue));
    }

    private static void OnLostFocusFireInvalidEvent(
        LabelTimeZonePicker control,
        RoutedPropertyChangedEventArgs<TimeZoneInfo?> e)
    {
        control.LostFocusInvalid?.Invoke(
            control,
            new ValueChangedEventArgs<TimeZoneInfo?>(
                ControlHelper.GetIdentifier(control),
                e.OldValue,
                e.NewValue));
    }
}