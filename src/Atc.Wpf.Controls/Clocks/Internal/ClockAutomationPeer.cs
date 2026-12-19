namespace Atc.Wpf.Controls.Clocks.Internal;

/// <summary>
/// Tells a screen reader the time a clock shows: the clock is a text element named with the time (a name the app
/// gives with <see cref="AutomationProperties.NameProperty"/> wins), and the hands, segments and numbers it is drawn
/// with are not read one by one.
/// </summary>
internal sealed class ClockAutomationPeer : FrameworkElementAutomationPeer
{
    private readonly string className;
    private readonly Func<string> timeText;

    /// <summary>
    /// Initializes a new instance of the <see cref="ClockAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The clock.</param>
    /// <param name="className">The clock's class name.</param>
    /// <param name="timeText">Gets the time as it is read.</param>
    public ClockAutomationPeer(
        FrameworkElement owner,
        string className,
        Func<string> timeText)
        : base(owner)
    {
        this.className = className;
        this.timeText = timeText;
    }

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => className;

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Text;

    /// <inheritdoc />
    protected override string GetNameCore()
    {
        var name = base.GetNameCore();
        return string.IsNullOrEmpty(name)
            ? timeText()
            : name;
    }

    /// <inheritdoc />
    protected override List<AutomationPeer>? GetChildrenCore()
        => null;
}