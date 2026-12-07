namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Exposes a <see cref="BreadcrumbItem"/> to UI Automation as a button that can be invoked, like a click or
/// Enter. The last item is the current location and cannot be activated, so it is text.
/// </summary>
public sealed class BreadcrumbItemAutomationPeer : FrameworkElementAutomationPeer, IInvokeProvider
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BreadcrumbItemAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The breadcrumb item.</param>
    public BreadcrumbItemAutomationPeer(BreadcrumbItem owner)
        : base(owner)
    {
    }

    private BreadcrumbItem OwnerItem => (BreadcrumbItem)Owner;

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface == PatternInterface.Invoke && !OwnerItem.IsLast
            ? this
            : base.GetPattern(patternInterface);

    /// <inheritdoc />
    public void Invoke()
    {
        if (!IsEnabled())
        {
            throw new ElementNotEnabledException();
        }

        OwnerItem.Activate();
    }

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => OwnerItem.IsLast
            ? AutomationControlType.Text
            : AutomationControlType.Button;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(BreadcrumbItem);
}