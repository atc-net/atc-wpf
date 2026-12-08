namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Data of the hover tool tip of a <see cref="TimeLane"/> about to show or change: what lies under the mouse, and
/// the content to show instead of the default text.
/// </summary>
public sealed class TimeLaneHoverEventArgs : RoutedEventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TimeLaneHoverEventArgs"/> class.
    /// </summary>
    /// <param name="routedEvent">The routed event.</param>
    /// <param name="source">The lane.</param>
    /// <param name="hit">What lies under the mouse.</param>
    public TimeLaneHoverEventArgs(
        RoutedEvent routedEvent,
        object source,
        TimeLaneHit hit)
        : base(routedEvent, source)
    {
        ArgumentNullException.ThrowIfNull(hit);
        Hit = hit;
    }

    /// <summary>
    /// Gets what lies under the mouse.
    /// </summary>
    public TimeLaneHit Hit { get; }

    /// <summary>
    /// Gets or sets the content of the tool tip; <see langword="null"/> keeps the lane's
    /// <see cref="TimeLane.HoverToolTipTemplate"/> or its default text. Set <see cref="RoutedEventArgs.Handled"/>
    /// without content to show no tool tip at this point.
    /// </summary>
    public object? Content { get; set; }

    /// <inheritdoc />
    protected override void InvokeEventHandler(
        Delegate genericHandler,
        object genericTarget)
    {
        ArgumentNullException.ThrowIfNull(genericHandler);
        ((EventHandler<TimeLaneHoverEventArgs>)genericHandler)(genericTarget, this);
    }
}