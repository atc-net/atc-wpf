namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Shows a <see cref="TimeRuler"/> to UI Automation as text named after the visible window, such as
/// "01-06-2026 06:00 – 18:00".
/// </summary>
public sealed class TimeRulerAutomationPeer : FrameworkElementAutomationPeer
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TimeRulerAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The ruler.</param>
    public TimeRulerAutomationPeer(TimeRuler owner)
        : base(owner)
    {
    }

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Text;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(TimeRuler);

    /// <inheritdoc />
    protected override string GetNameCore()
    {
        var name = base.GetNameCore();

        return string.IsNullOrEmpty(name)
            ? ((TimeRuler)Owner).GetVisibleWindowText()
            : name;
    }
}