namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Exposes a <see cref="Stepper"/> to UI Automation as a list of its steps with the selection pattern: the active
/// step is the selected item. Each step is a list item named after its title, with its position, its status and
/// its subtitle.
/// </summary>
public sealed class StepperAutomationPeer : FrameworkElementAutomationPeer, ISelectionProvider
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StepperAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The stepper.</param>
    public StepperAutomationPeer(Stepper owner)
        : base(owner)
    {
    }

    /// <inheritdoc />
    public bool CanSelectMultiple => false;

    /// <inheritdoc />
    public bool IsSelectionRequired
        => OwnerStepper.Items.Count > 0;

    private Stepper OwnerStepper => (Stepper)Owner;

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface == PatternInterface.Selection
            ? this
            : base.GetPattern(patternInterface);

    /// <inheritdoc />
    public IRawElementProviderSimple[] GetSelection()
        => OwnerStepper.GetStepPresenter(OwnerStepper.ActiveStepIndex) is { } step &&
           CreatePeerForElement(step) is { } peer
            ? [ProviderFromPeer(peer)]
            : [];

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.List;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(Stepper);
}