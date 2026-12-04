namespace Atc.Wpf.AppVersion.Controls;

/// <summary>
/// Exposes an <see cref="ApplicationUpdateNotice"/> to UI Automation as one button with its text as the name,
/// so UI tests find it by its automation id and can invoke it.
/// </summary>
public sealed class ApplicationUpdateNoticeAutomationPeer : FrameworkElementAutomationPeer, IInvokeProvider
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApplicationUpdateNoticeAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The notice.</param>
    public ApplicationUpdateNoticeAutomationPeer(ApplicationUpdateNotice owner)
        : base(owner)
    {
    }

    /// <inheritdoc />
    public void Invoke()
    {
        if (!IsEnabled())
        {
            throw new ElementNotEnabledException();
        }

        ((ApplicationUpdateNotice)Owner).Invoke();
    }

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface == PatternInterface.Invoke
            ? this
            : base.GetPattern(patternInterface);

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Button;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(ApplicationUpdateNotice);

    /// <inheritdoc />
    protected override string GetNameCore()
    {
        var name = base.GetNameCore();
        return string.IsNullOrEmpty(name)
            ? ((ApplicationUpdateNotice)Owner).Text
            : name;
    }

    /// <inheritdoc />
    protected override List<AutomationPeer>? GetChildrenCore()
        => null;
}