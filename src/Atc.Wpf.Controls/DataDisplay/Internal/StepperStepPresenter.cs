#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Shows one step of a <see cref="Stepper"/> with the step template. It is the step's keyboard focus target and its
/// UI Automation element, because the <see cref="StepperItem"/> itself is only the data the template shows.
/// </summary>
internal sealed class StepperStepPresenter : ContentPresenter
{
    public StepperStepPresenter(
        Stepper owner,
        StepperItem item)
    {
        Owner = owner;
        Item = item;
        Content = item;
    }

    /// <summary>
    /// Gets the stepper the step belongs to.
    /// </summary>
    public Stepper Owner { get; }

    /// <summary>
    /// Gets the step shown.
    /// </summary>
    public StepperItem Item { get; }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new StepperStepAutomationPeer(this);
}