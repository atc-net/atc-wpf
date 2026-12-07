namespace Atc.Wpf.Components.Flyouts;

/// <summary>
/// Exposes a <see cref="Flyout"/> to UI Automation as a pane named after its header, holding the header, the pin
/// and close buttons and the content. Without it, the parts of every flyout of a <see cref="FlyoutHost"/> would run
/// together, with nothing to tell one flyout from another.
/// </summary>
public sealed class FlyoutAutomationPeer : FrameworkElementAutomationPeer
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FlyoutAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The flyout.</param>
    public FlyoutAutomationPeer(Flyout owner)
        : base(owner)
    {
    }

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Pane;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(Flyout);

    /// <summary>
    /// Gets the name: the <see cref="System.Windows.Automation.AutomationProperties.NameProperty"/> or the element
    /// the flyout is labelled by when set, otherwise the header when it is text, otherwise the text of the content.
    /// </summary>
    /// <returns>The name of the flyout.</returns>
    protected override string GetNameCore()
    {
        var owner = (Flyout)Owner;
        var isNamed = !string.IsNullOrEmpty(System.Windows.Automation.AutomationProperties.GetName(owner)) ||
                      System.Windows.Automation.AutomationProperties.GetLabeledBy(owner) is not null;

        if (!isNamed && owner.Header is string { Length: > 0 } header)
        {
            return header;
        }

        return base.GetNameCore() ?? string.Empty;
    }
}