namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Data of a right-click on a <see cref="TimeLane"/>: what lies under the mouse, and the menu to open there.
/// </summary>
public sealed class TimeLaneContextMenuEventArgs : RoutedEventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TimeLaneContextMenuEventArgs"/> class.
    /// </summary>
    /// <param name="routedEvent">The routed event.</param>
    /// <param name="source">The lane.</param>
    /// <param name="hit">What lies under the mouse.</param>
    public TimeLaneContextMenuEventArgs(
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
    /// Gets or sets the menu to open at the mouse; no menu opens while it is <see langword="null"/>.
    /// </summary>
    public ContextMenu? Menu { get; set; }

    /// <inheritdoc />
    protected override void InvokeEventHandler(
        Delegate genericHandler,
        object genericTarget)
    {
        ArgumentNullException.ThrowIfNull(genericHandler);
        ((EventHandler<TimeLaneContextMenuEventArgs>)genericHandler)(genericTarget, this);
    }
}