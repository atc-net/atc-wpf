namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Shows a <see cref="TimeLane"/> to UI Automation as a slider: the playhead is its value, in seconds from the start of
/// the viewport's extent, and setting the value seeks as a click does. Its name is the lane's
/// <see cref="AutomationProperties.NameProperty"/>, else its <see cref="TimeLane.Header"/>; its help text is the
/// visible window.
/// </summary>
public sealed class TimeLaneAutomationPeer : FrameworkElementAutomationPeer, IRangeValueProvider
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TimeLaneAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The lane.</param>
    public TimeLaneAutomationPeer(TimeLane owner)
        : base(owner)
    {
    }

    /// <summary>
    /// Gets a value indicating whether the value cannot be set: seeking is switched off or there is no viewport.
    /// </summary>
    public bool IsReadOnly
        => !Lane.IsSeekEnabled || Lane.Viewport is null;

    /// <summary>
    /// Gets the change of a large step: the visible window, in seconds.
    /// </summary>
    public double LargeChange
        => Lane.Viewport?.VisibleSpan.TotalSeconds ?? 0;

    /// <summary>
    /// Gets the end of the viewport's extent, in seconds from its start.
    /// </summary>
    public double Maximum
        => Lane.Viewport?.ExtentSeconds ?? 0;

    /// <summary>
    /// Gets the start of the viewport's extent: 0.
    /// </summary>
    public double Minimum => 0;

    /// <summary>
    /// Gets the change of a small step: a tenth of the visible window, in seconds.
    /// </summary>
    public double SmallChange
        => LargeChange / 10;

    /// <summary>
    /// Gets the playhead, in seconds from the start of the viewport's extent; 0 without one.
    /// </summary>
    public double Value
        => Lane.SecondsOf(Lane.Position);

    private TimeLane Lane => (TimeLane)Owner;

    /// <summary>
    /// Seeks to a number of seconds from the start of the viewport's extent, as a click there does.
    /// </summary>
    /// <param name="value">The seconds.</param>
    /// <exception cref="ElementNotEnabledException">The lane is not enabled.</exception>
    /// <exception cref="InvalidOperationException">Seeking is switched off or there is no viewport.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The value is outside 0 to <see cref="Maximum"/>.</exception>
    public void SetValue(double value)
    {
        if (!IsEnabled())
        {
            throw new ElementNotEnabledException();
        }

        if (IsReadOnly || Lane.Viewport is not { } viewport)
        {
            throw new InvalidOperationException("The time lane does not seek.");
        }

        if (double.IsNaN(value) || value < Minimum || value > Maximum)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "The value is outside the time lane's extent.");
        }

        Lane.SeekTo(viewport.Minimum + TimeSpan.FromSeconds(value));
    }

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface == PatternInterface.RangeValue
            ? this
            : base.GetPattern(patternInterface);

    /// <summary>
    /// Tells UI Automation the playhead moved.
    /// </summary>
    /// <param name="oldValue">The old value, in seconds.</param>
    /// <param name="newValue">The new value, in seconds.</param>
    internal void RaiseValueChanged(
        double oldValue,
        double newValue)
        => RaisePropertyChangedEvent(RangeValuePatternIdentifiers.ValueProperty, oldValue, newValue);

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Slider;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(TimeLane);

    /// <inheritdoc />
    protected override string GetNameCore()
    {
        var name = base.GetNameCore();

        if (!string.IsNullOrEmpty(name))
        {
            return name;
        }

        return Lane.Header switch
        {
            null => string.Empty,
            string text => text,
            FrameworkElement element when AutomationProperties.GetName(element) is { Length: > 0 } elementName => elementName,
            TextBlock textBlock => textBlock.Text,
            FrameworkElement => string.Empty,
            var other => other.ToString() ?? string.Empty,
        };
    }

    /// <inheritdoc />
    protected override string GetHelpTextCore()
    {
        var helpText = base.GetHelpTextCore();
        return string.IsNullOrEmpty(helpText)
            ? Lane.GetVisibleWindowText()
            : helpText;
    }
}