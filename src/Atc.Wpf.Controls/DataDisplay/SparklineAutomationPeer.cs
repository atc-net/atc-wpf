namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Shows a <see cref="Sparkline"/> to UI Automation as an image: named by <c>AutomationProperties.Name</c> (else by its
/// summary), with its summary as the help text, such as "24 values, highest 87, 5 at or above 20".
/// </summary>
public sealed class SparklineAutomationPeer : FrameworkElementAutomationPeer
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SparklineAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The sparkline.</param>
    public SparklineAutomationPeer(Sparkline owner)
        : base(owner)
    {
    }

    private Sparkline Sparkline => (Sparkline)Owner;

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Image;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(Sparkline);

    /// <inheritdoc />
    protected override string GetNameCore()
    {
        var name = base.GetNameCore();
        return string.IsNullOrEmpty(name) ? Sparkline.GetSummary() : name;
    }

    /// <inheritdoc />
    protected override string GetHelpTextCore()
    {
        var helpText = base.GetHelpTextCore();
        return string.IsNullOrEmpty(helpText) ? Sparkline.GetSummary() : helpText;
    }
}