namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Exposes a <see cref="Carousel"/> to UI Automation as a group of its parts: the slide shown, the previous and
/// next buttons. As a <see cref="Selector"/> without an items panel, the carousel would show an empty list, which
/// hides the slide and the buttons from screen readers and UI tests.
/// </summary>
public sealed class CarouselAutomationPeer : FrameworkElementAutomationPeer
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
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Group;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(Carousel);
}