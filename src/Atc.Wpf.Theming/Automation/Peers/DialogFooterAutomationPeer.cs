namespace Atc.Wpf.Theming.Automation.Peers;

/// <summary>
/// Exposes a <see cref="Controls.DialogFooter"/> to UI Automation as a group of its children. As an
/// <see cref="ItemsControl"/>, the footer would show each button as a data item of a list, which hides the button
/// (its type and its invoke pattern) from screen readers and UI tests. Here every child keeps its own peer: a button
/// in the footer is a button.
/// </summary>
public sealed class DialogFooterAutomationPeer : FrameworkElementAutomationPeer
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DialogFooterAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The footer.</param>
    public DialogFooterAutomationPeer(Controls.DialogFooter owner)
        : base(owner)
    {
    }

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Group;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(Controls.DialogFooter);
}