namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Shows a <see cref="TimeLaneView"/> to UI Automation as a group: its zoom buttons (when shown), its ruler (when
/// shown) and its lanes, each lane as the slider it is on its own rather than a data item that hides it.
/// </summary>
public sealed class TimeLaneViewAutomationPeer : FrameworkElementAutomationPeer
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TimeLaneViewAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The view.</param>
    public TimeLaneViewAutomationPeer(TimeLaneView owner)
        : base(owner)
    {
    }

    private TimeLaneView View => (TimeLaneView)Owner;

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Group;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(TimeLaneView);

    /// <inheritdoc />
    protected override List<AutomationPeer> GetChildrenCore()
    {
        var children = new List<AutomationPeer>();

        if (View.ZoomButtons is { IsVisible: true } buttons)
        {
            foreach (var button in buttons.Children.OfType<UIElement>().Where(b => b.IsVisible))
            {
                Add(children, button);
            }
        }

        if (View.Ruler is { IsVisible: true } ruler)
        {
            Add(children, ruler);
        }

        foreach (var lane in View.RealizedLanes())
        {
            Add(children, lane);
        }

        return children;
    }

    private static void Add(
        List<AutomationPeer> children,
        UIElement element)
    {
        if (CreatePeerForElement(element) is { } peer)
        {
            children.Add(peer);
        }
    }
}