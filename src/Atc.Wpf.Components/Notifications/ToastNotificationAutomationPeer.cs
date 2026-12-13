namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// Tells UI Automation that a toast with a click action is a button that runs it, named with the text a screen reader
/// says for the toast. The close button stays a child. A toast without an action has no peer: its title and close
/// button are children of the area.
/// </summary>
internal sealed class ToastNotificationAutomationPeer : FrameworkElementAutomationPeer, IInvokeProvider
{
    private readonly ToastNotification toast;

    /// <summary>
    /// Initializes a new instance of the <see cref="ToastNotificationAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The toast.</param>
    public ToastNotificationAutomationPeer(ToastNotification owner)
        : base(owner)
        => toast = owner;

    /// <inheritdoc />
    public void Invoke()
    {
        if (!toast.IsEnabled)
        {
            throw new ElementNotEnabledException();
        }

        _ = toast.Dispatcher.InvokeAsync(toast.Activate);
    }

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface == PatternInterface.Invoke && toast.ClickAction is not null
            ? this
            : base.GetPattern(patternInterface);

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(ToastNotification);

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Button;

    /// <inheritdoc />
    protected override string GetNameCore()
    {
        var name = base.GetNameCore();
        return string.IsNullOrEmpty(name)
            ? ToastNotification.GetAnnouncement(toast.Content)
            : name;
    }
}