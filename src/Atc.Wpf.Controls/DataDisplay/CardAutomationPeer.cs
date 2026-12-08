namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Exposes a <see cref="Card"/> to UI Automation as a group named after its header, holding the header, the
/// expander toggle, the content and the footer. A card that folds (<see cref="Card.IsExpandable"/>) offers the
/// expand/collapse pattern. Without it, the card would not be in the UI Automation tree at all: its children would
/// sit under the card's parent, and an automation id set on the card could not be found.
/// </summary>
public sealed class CardAutomationPeer : FrameworkElementAutomationPeer, IExpandCollapseProvider
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CardAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The card.</param>
    public CardAutomationPeer(Card owner)
        : base(owner)
    {
    }

    /// <inheritdoc />
    public ExpandCollapseState ExpandCollapseState
        => OwnerCard.IsExpandable
            ? OwnerCard.IsExpanded ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed
            : ExpandCollapseState.LeafNode;

    private Card OwnerCard => (Card)Owner;

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface == PatternInterface.ExpandCollapse && OwnerCard.IsExpandable
            ? this
            : base.GetPattern(patternInterface);

    /// <inheritdoc />
    public void Expand()
        => SetExpanded(isExpanded: true);

    /// <inheritdoc />
    public void Collapse()
        => SetExpanded(isExpanded: false);

    /// <summary>
    /// Raises the expand/collapse state change for a card that folds.
    /// </summary>
    /// <param name="oldValue">The old <see cref="Card.IsExpanded"/>.</param>
    /// <param name="newValue">The new <see cref="Card.IsExpanded"/>.</param>
    internal void RaiseExpandCollapseStateChanged(
        bool oldValue,
        bool newValue)
    {
        if (!OwnerCard.IsExpandable)
        {
            return;
        }

        RaisePropertyChangedEvent(
            ExpandCollapsePatternIdentifiers.ExpandCollapseStateProperty,
            oldValue ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed,
            newValue ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed);
    }

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Group;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(Card);

    /// <summary>
    /// Gets the name: the <see cref="System.Windows.Automation.AutomationProperties.NameProperty"/> or the element
    /// the card is labelled by when set, otherwise the header when it is text, otherwise the text of the content.
    /// </summary>
    /// <returns>The name of the card.</returns>
    protected override string GetNameCore()
    {
        var owner = OwnerCard;
        var isNamed = !string.IsNullOrEmpty(System.Windows.Automation.AutomationProperties.GetName(owner)) ||
                      System.Windows.Automation.AutomationProperties.GetLabeledBy(owner) is not null;

        if (!isNamed && owner.Header is string { Length: > 0 } header)
        {
            return header;
        }

        return base.GetNameCore() ?? string.Empty;
    }

    private void SetExpanded(bool isExpanded)
    {
        if (!IsEnabled())
        {
            throw new ElementNotEnabledException();
        }

        if (!OwnerCard.IsExpandable)
        {
            throw new InvalidOperationException("The card does not fold (IsExpandable is false).");
        }

        OwnerCard.SetCurrentValue(Card.IsExpandedProperty, isExpanded);
    }
}