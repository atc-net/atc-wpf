namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Exposes a <see cref="Carousel"/> to UI Automation as a group of its parts: the slide shown, the pause/play,
/// previous and next buttons, and the dots as radio buttons ("Slide 3", position 3 of 5). Through the selection
/// pattern, the dot of the slide shown is the selection, and the item status tells which slide is shown
/// ("Slide 3 of 5"). As a <see cref="Selector"/> without an items panel, the carousel would show an empty list,
/// which hides the slide and the buttons from screen readers and UI tests.
/// </summary>
public sealed class CarouselAutomationPeer : FrameworkElementAutomationPeer, ISelectionProvider
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CarouselAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The carousel.</param>
    public CarouselAutomationPeer(Carousel owner)
        : base(owner)
    {
    }

    /// <inheritdoc />
    public bool CanSelectMultiple => false;

    /// <inheritdoc />
    public bool IsSelectionRequired
        => OwnerCarousel.Items.Count > 0;

    private Carousel OwnerCarousel => (Carousel)Owner;

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface == PatternInterface.Selection
            ? this
            : base.GetPattern(patternInterface);

    /// <inheritdoc />
    public IRawElementProviderSimple[] GetSelection()
        => OwnerCarousel.GetIndicator(OwnerCarousel.SelectedIndex) is { } dot &&
           CreatePeerForElement(dot) is { } peer
            ? [ProviderFromPeer(peer)]
            : [];

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Group;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(Carousel);

    /// <summary>
    /// Gets the item status: which slide is shown, as "Slide 3 of 5" in the UI culture.
    /// </summary>
    /// <returns>The item status, or the one set with <see cref="System.Windows.Automation.AutomationProperties.ItemStatusProperty"/>.</returns>
    protected override string GetItemStatusCore()
    {
        var itemStatus = base.GetItemStatusCore();
        if (!string.IsNullOrEmpty(itemStatus))
        {
            return itemStatus;
        }

        return OwnerCarousel.SelectedIndex >= 0
            ? OwnerCarousel.GetSlidePositionText(OwnerCarousel.SelectedIndex)
            : string.Empty;
    }
}