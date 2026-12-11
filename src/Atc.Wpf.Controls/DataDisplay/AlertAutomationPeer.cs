namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Exposes an <see cref="Alert"/> to UI Automation as a live region, so a screen reader reads it when it is shown or
/// its message changes: an <see cref="AlertSeverity.Error"/> at once (<see cref="AutomationLiveSetting.Assertive"/>),
/// the other severities when the reader is idle (<see cref="AutomationLiveSetting.Polite"/>). A live setting other
/// than <see cref="AutomationLiveSetting.Off"/> that the app gives the alert with
/// <see cref="AutomationProperties.LiveSettingProperty"/> wins. The name falls back to the
/// alert's text content.
/// </summary>
public sealed class AlertAutomationPeer : FrameworkElementAutomationPeer
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AlertAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The alert.</param>
    public AlertAutomationPeer(Alert owner)
        : base(owner)
    {
    }

    private Alert OwnerAlert => (Alert)Owner;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(Alert);

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.StatusBar;

    /// <inheritdoc />
    protected override string GetNameCore()
    {
        var name = base.GetNameCore();
        if (!string.IsNullOrEmpty(name))
        {
            return name;
        }

        return OwnerAlert.Content as string ?? string.Empty;
    }

    /// <inheritdoc />
    protected override AutomationLiveSetting GetLiveSettingCore()
    {
        var setting = AutomationProperties.GetLiveSetting(OwnerAlert);
        if (setting != AutomationLiveSetting.Off)
        {
            return setting;
        }

        return OwnerAlert.Severity == AlertSeverity.Error
            ? AutomationLiveSetting.Assertive
            : AutomationLiveSetting.Polite;
    }
}