namespace Atc.Wpf.Forms.Pickers.Internal;

/// <summary>
/// Exposes a <c>TimeZonePicker</c> to UI Automation, including the Value pattern for reading and setting the selected time zone by id or display name.
/// </summary>
public class TimeZonePickerAutomationPeer : UserControlAutomationPeer, IValueProvider
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TimeZonePickerAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The time zone picker this peer represents.</param>
    public TimeZonePickerAutomationPeer(TimeZonePicker owner)
        : base(owner)
    {
    }

    private TimeZonePicker TimeZonePicker => (TimeZonePicker)Owner;

    /// <inheritdoc />
    public bool IsReadOnly => false;

    /// <inheritdoc />
    public string Value
        => TimeZonePicker.Value?.Id ?? string.Empty;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(TimeZonePicker);

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Custom;

    /// <inheritdoc />
    protected override string GetLocalizedControlTypeCore()
        => "time zone picker";

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface == PatternInterface.Value
            ? this
            : base.GetPattern(patternInterface);

    /// <summary>
    /// Selects the time zone whose id or display name matches <paramref name="value"/>; an empty value clears the selection.
    /// </summary>
    /// <param name="value">The time zone id (for example "Romance Standard Time") or display name to select.</param>
    /// <exception cref="ElementNotEnabledException">The picker is disabled.</exception>
    /// <exception cref="ArgumentException">No time zone matches <paramref name="value"/>.</exception>
    public void SetValue(string value)
    {
        if (!IsEnabled())
        {
            throw new ElementNotEnabledException();
        }

        if (string.IsNullOrEmpty(value))
        {
            TimeZonePicker.SetCurrentValue(TimeZonePicker.ValueProperty, null);
            return;
        }

        var match = TimeZonePicker.TimeZones.FirstOrDefault(tz =>
            string.Equals(tz.Id, value, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(tz.DisplayName, value, StringComparison.OrdinalIgnoreCase));

        if (match is null)
        {
            throw new ArgumentException(
                $"No TimeZonePicker item matches the value '{value}'.",
                nameof(value));
        }

        TimeZonePicker.SetCurrentValue(TimeZonePicker.ValueProperty, match);
    }
}