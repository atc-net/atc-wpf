namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Exposes a <see cref="Breadcrumb"/> to UI Automation as a group of its items and the overflow button. The
/// separators between the items are only drawn, so they are left out.
/// </summary>
public sealed class BreadcrumbAutomationPeer : FrameworkElementAutomationPeer
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BreadcrumbAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The breadcrumb.</param>
    public BreadcrumbAutomationPeer(Breadcrumb owner)
        : base(owner)
    {
    }

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Group;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(Breadcrumb);

    /// <inheritdoc />
    protected override List<AutomationPeer>? GetChildrenCore()
        => base.GetChildrenCore()?
            .Where(x => x is UIElementAutomationPeer { Owner: BreadcrumbItem or ButtonBase })
            .ToList();
}