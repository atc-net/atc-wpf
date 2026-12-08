namespace Atc.Wpf.Controls.Designer;

/// <summary>
/// Data of a finished move, resize or turn on a <see cref="DesignerCanvas"/>: every item that changed, with its
/// values before and after.
/// </summary>
public sealed class DesignerItemsChangedEventArgs : RoutedEventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DesignerItemsChangedEventArgs"/> class.
    /// </summary>
    /// <param name="routedEvent">The routed event.</param>
    /// <param name="source">The canvas.</param>
    /// <param name="changes">The items that changed.</param>
    public DesignerItemsChangedEventArgs(
        RoutedEvent routedEvent,
        object source,
        IReadOnlyList<DesignerItemChange> changes)
        : base(routedEvent, source)
    {
        ArgumentNullException.ThrowIfNull(changes);
        Changes = changes;
    }

    /// <summary>
    /// Gets the items that changed, each with its values before and after.
    /// </summary>
    public IReadOnlyList<DesignerItemChange> Changes { get; }

    /// <inheritdoc />
    protected override void InvokeEventHandler(
        Delegate genericHandler,
        object genericTarget)
    {
        ArgumentNullException.ThrowIfNull(genericHandler);
        ((EventHandler<DesignerItemsChangedEventArgs>)genericHandler)(genericTarget, this);
    }
}