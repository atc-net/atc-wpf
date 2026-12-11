namespace Atc.Wpf.Controls.Buttons;

/// <summary>
/// Exposes a <see cref="SplitButton"/> to UI Automation as a split button: Invoke runs the primary action, and
/// ExpandCollapse opens and closes the drop-down.
/// </summary>
public sealed class SplitButtonAutomationPeer : FrameworkElementAutomationPeer, IInvokeProvider, IExpandCollapseProvider
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SplitButtonAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The split button.</param>
    public SplitButtonAutomationPeer(SplitButton owner)
        : base(owner)
    {
    }

    /// <inheritdoc />
    public ExpandCollapseState ExpandCollapseState
        => OwnerButton.IsDropdownOpen
            ? ExpandCollapseState.Expanded
            : ExpandCollapseState.Collapsed;

    private SplitButton OwnerButton => (SplitButton)Owner;

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface is PatternInterface.Invoke or PatternInterface.ExpandCollapse
            ? this
            : base.GetPattern(patternInterface);

    /// <inheritdoc />
    public void Invoke()
    {
        ThrowIfNotEnabled();
        OwnerButton.ExecutePrimaryAction();
    }

    /// <inheritdoc />
    public void Expand()
    {
        ThrowIfNotEnabled();
        OwnerButton.SetCurrentValue(SplitButton.IsDropdownOpenProperty, value: true);
    }

    /// <inheritdoc />
    public void Collapse()
    {
        ThrowIfNotEnabled();
        OwnerButton.SetCurrentValue(SplitButton.IsDropdownOpenProperty, value: false);
    }

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.SplitButton;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(SplitButton);

    /// <inheritdoc />
    protected override string GetNameCore()
    {
        var name = base.GetNameCore();
        if (!string.IsNullOrEmpty(name))
        {
            return name;
        }

        return OwnerButton.Content as string ?? string.Empty;
    }

    internal void RaiseExpandCollapseStateChanged(
        bool oldValue,
        bool newValue)
        => RaisePropertyChangedEvent(
            ExpandCollapsePatternIdentifiers.ExpandCollapseStateProperty,
            oldValue ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed,
            newValue ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed);

    private void ThrowIfNotEnabled()
    {
        if (!IsEnabled())
        {
            throw new ElementNotEnabledException();
        }
    }
}