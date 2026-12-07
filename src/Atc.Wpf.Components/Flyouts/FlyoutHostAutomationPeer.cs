namespace Atc.Wpf.Components.Flyouts;

/// <summary>
/// Exposes a <see cref="FlyoutHost"/> to UI Automation as the layer that holds its open flyouts, each with its own
/// <see cref="FlyoutAutomationPeer"/>. As an <see cref="ItemsControl"/>, the host would show every flyout as a data
/// item of a list, named after the flyout's content rather than its header.
/// </summary>
/// <remarks>
/// The host only covers the page and draws nothing itself, so it is left out of the control view: there, its open
/// flyouts appear as children of the element that holds the host. Closed flyouts are not offered.
/// </remarks>
public sealed class FlyoutHostAutomationPeer : FrameworkElementAutomationPeer
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FlyoutHostAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The flyout host.</param>
    public FlyoutHostAutomationPeer(FlyoutHost owner)
        : base(owner)
    {
    }

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Pane;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(FlyoutHost);

    /// <inheritdoc />
    protected override bool IsControlElementCore()
        => false;

    /// <inheritdoc />
    protected override bool IsContentElementCore()
        => false;

    /// <inheritdoc />
    protected override List<AutomationPeer>? GetChildrenCore()
        => base.GetChildrenCore()?
            .Where(x => x is not FlyoutAutomationPeer { Owner.Visibility: not Visibility.Visible })
            .ToList();
}