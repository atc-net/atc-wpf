namespace Atc.Wpf.Controls.Navigation;

/// <summary>
/// Exposes a <see cref="NavigationView"/> to UI Automation as a pane that holds a single selected item
/// (the Selection pattern).
/// </summary>
public class NavigationViewAutomationPeer : FrameworkElementAutomationPeer, ISelectionProvider
{
    /// <summary>Initializes a new instance of the <see cref="NavigationViewAutomationPeer"/> class.</summary>
    public NavigationViewAutomationPeer(NavigationView owner)
        : base(owner)
    {
    }

    /// <inheritdoc />
    public bool CanSelectMultiple
        => false;

    /// <inheritdoc />
    public bool IsSelectionRequired
        => false;

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface == PatternInterface.Selection
            ? this
            : base.GetPattern(patternInterface);

    /// <inheritdoc />
    public IRawElementProviderSimple[] GetSelection()
        => ((NavigationView)Owner).SelectedItem is { } selected &&
           CreatePeerForElement(selected) is { } peer
            ? [ProviderFromPeer(peer)]
            : [];

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(NavigationView);

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Pane;
}