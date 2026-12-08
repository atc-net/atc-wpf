namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Data of a click on a <see cref="TimeLane"/>: what lies under the mouse.
/// </summary>
public sealed class TimeLaneHitEventArgs : RoutedEventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TimeLaneHitEventArgs"/> class.
    /// </summary>
    /// <param name="routedEvent">The routed event.</param>
    /// <param name="source">The lane.</param>
    /// <param name="hit">What lies under the mouse.</param>
    public TimeLaneHitEventArgs(
        RoutedEvent routedEvent,
        object source,
        TimeLaneHit hit)
        : base(routedEvent, source)
    {
        ArgumentNullException.ThrowIfNull(hit);
        Hit = hit;
    }

    /// <summary>
    /// Gets what lies under the mouse; <see cref="TimeLaneHit.Time"/> is the time clicked.
    /// </summary>
    public TimeLaneHit Hit { get; }

    /// <inheritdoc />
    protected override void InvokeEventHandler(
        Delegate genericHandler,
        object genericTarget)
    {
        ArgumentNullException.ThrowIfNull(genericHandler);
        ((EventHandler<TimeLaneHitEventArgs>)genericHandler)(genericTarget, this);
    }
}