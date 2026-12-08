namespace Atc.Wpf.Components.Toolboxes;

/// <summary>
/// Tells which toolbox item an event of a <see cref="Toolbox"/> is about.
/// </summary>
public sealed class ToolboxItemEventArgs : RoutedEventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ToolboxItemEventArgs"/> class.
    /// </summary>
    /// <param name="routedEvent">The event.</param>
    /// <param name="source">The toolbox.</param>
    /// <param name="item">The item.</param>
    public ToolboxItemEventArgs(
        RoutedEvent routedEvent,
        object source,
        IToolboxItem item)
        : base(routedEvent, source)
    {
        ArgumentNullException.ThrowIfNull(item);

        Item = item;
    }

    /// <summary>
    /// Gets the item.
    /// </summary>
    public IToolboxItem Item { get; }
}