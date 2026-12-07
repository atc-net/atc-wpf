#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Exposes one step of a <see cref="Stepper"/> to UI Automation as a list item: named after its title, with its
/// position ("2 of 4"), its status ("Completed", "Error", ...) and its subtitle as help text. The active step is the
/// selected one, and selecting a step goes to it when the stepper is clickable. The number, check mark or "!" in
/// the circle repeats the position and the status, so it is left out.
/// </summary>
internal sealed class StepperStepAutomationPeer : FrameworkElementAutomationPeer, ISelectionItemProvider
{
    public StepperStepAutomationPeer(StepperStepPresenter owner)
        : base(owner)
    {
    }

    /// <inheritdoc />
    public bool IsSelected
        => Step.Item.StepIndex == Step.Owner.ActiveStepIndex;

    /// <inheritdoc />
    public IRawElementProviderSimple? SelectionContainer
        => CreatePeerForElement(Step.Owner) is { } peer
            ? ProviderFromPeer(peer)
            : null;

    private StepperStepPresenter Step => (StepperStepPresenter)Owner;

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface == PatternInterface.SelectionItem
            ? this
            : base.GetPattern(patternInterface);

    /// <inheritdoc />
    public void Select()
    {
        if (!IsEnabled())
        {
            throw new ElementNotEnabledException();
        }

        if (!Step.Owner.IsClickable)
        {
            throw new InvalidOperationException("The steps of this stepper cannot be chosen (IsClickable is false).");
        }

        Step.Owner.GoToStep(Step.Item.StepIndex);
    }

    /// <inheritdoc />
    public void AddToSelection()
    {
        if (!IsSelected)
        {
            throw new InvalidOperationException("A stepper has one active step; use Select.");
        }
    }

    /// <inheritdoc />
    public void RemoveFromSelection()
    {
        if (IsSelected)
        {
            throw new InvalidOperationException("A stepper always has an active step.");
        }
    }

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.ListItem;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(StepperItem);

    /// <inheritdoc />
    protected override string GetNameCore()
    {
        var item = Step.Item;

        var name = AutomationProperties.GetName(item);
        if (!string.IsNullOrEmpty(name))
        {
            return name;
        }

        if (!string.IsNullOrEmpty(item.Title))
        {
            return item.Title;
        }

        return item.Content as string ?? Step.Owner.GetStepPositionText(item.StepIndex);
    }

    /// <inheritdoc />
    protected override string GetHelpTextCore()
    {
        var helpText = AutomationProperties.GetHelpText(Step.Item);
        return string.IsNullOrEmpty(helpText)
            ? Step.Item.Subtitle ?? string.Empty
            : helpText;
    }

    /// <inheritdoc />
    protected override string GetItemStatusCore()
        => Step.Item.Status switch
        {
            StepperStepStatus.Active => Atc.Wpf.Controls.Resources.Miscellaneous.StepStatusActive,
            StepperStepStatus.Completed => Atc.Wpf.Controls.Resources.Miscellaneous.StepStatusCompleted,
            StepperStepStatus.Error => Atc.Wpf.Controls.Resources.Miscellaneous.StepStatusError,
            _ => Atc.Wpf.Controls.Resources.Miscellaneous.StepStatusPending,
        };

    /// <inheritdoc />
    protected override int GetPositionInSetCore()
        => Step.Item.StepIndex + 1;

    /// <inheritdoc />
    protected override int GetSizeOfSetCore()
        => Step.Owner.Items.Count;

    /// <inheritdoc />
    protected override List<AutomationPeer>? GetChildrenCore()
        => base.GetChildrenCore()?
            .Where(x => x is not UIElementAutomationPeer { Owner: FrameworkElement { Name: "PART_IndicatorText" } })
            .ToList();
}