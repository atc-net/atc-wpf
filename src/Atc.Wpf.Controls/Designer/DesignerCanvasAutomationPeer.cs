namespace Atc.Wpf.Controls.Designer;

/// <summary>
/// Shows a <see cref="DesignerCanvas"/> to UI Automation as a list of its items in which several can be selected.
/// </summary>
public sealed class DesignerCanvasAutomationPeer : FrameworkElementAutomationPeer, ISelectionProvider
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DesignerCanvasAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The canvas.</param>
    public DesignerCanvasAutomationPeer(DesignerCanvas owner)
        : base(owner)
    {
    }

    /// <inheritdoc />
    public bool CanSelectMultiple => true;

    /// <inheritdoc />
    public bool IsSelectionRequired => false;

    /// <inheritdoc />
    public IRawElementProviderSimple[] GetSelection()
        => ((DesignerCanvas)Owner).SelectedDesignerItems
            .Select(CreatePeerForElement)
            .OfType<AutomationPeer>()
            .Select(ProviderFromPeer)
            .ToArray();

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface == PatternInterface.Selection
            ? this
            : base.GetPattern(patternInterface);

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.List;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(DesignerCanvas);
}