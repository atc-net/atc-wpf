namespace Atc.Wpf.Controls.Designer;

/// <summary>
/// Data of a change to the selection of a <see cref="DesignerCanvas"/>: one event per click, rubber band or call.
/// </summary>
public sealed class DesignerSelectionChangedEventArgs : RoutedEventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DesignerSelectionChangedEventArgs"/> class.
    /// </summary>
    /// <param name="routedEvent">The routed event.</param>
    /// <param name="source">The canvas.</param>
    /// <param name="addedItems">The items that were selected.</param>
    /// <param name="removedItems">The items that were deselected.</param>
    /// <param name="selectedItems">The items selected now.</param>
    public DesignerSelectionChangedEventArgs(
        RoutedEvent routedEvent,
        object source,
        IReadOnlyList<DesignerItem> addedItems,
        IReadOnlyList<DesignerItem> removedItems,
        IReadOnlyList<DesignerItem> selectedItems)
        : base(routedEvent, source)
    {
        ArgumentNullException.ThrowIfNull(addedItems);
        ArgumentNullException.ThrowIfNull(removedItems);
        ArgumentNullException.ThrowIfNull(selectedItems);
        AddedItems = addedItems;
        RemovedItems = removedItems;
        SelectedItems = selectedItems;
    }

    /// <summary>
    /// Gets the items that were selected.
    /// </summary>
    public IReadOnlyList<DesignerItem> AddedItems { get; }

    /// <summary>
    /// Gets the items that were deselected.
    /// </summary>
    public IReadOnlyList<DesignerItem> RemovedItems { get; }

    /// <summary>
    /// Gets the items selected now, in the canvas's order.
    /// </summary>
    public IReadOnlyList<DesignerItem> SelectedItems { get; }

    /// <inheritdoc />
    protected override void InvokeEventHandler(
        Delegate genericHandler,
        object genericTarget)
    {
        ArgumentNullException.ThrowIfNull(genericHandler);
        ((EventHandler<DesignerSelectionChangedEventArgs>)genericHandler)(genericTarget, this);
    }
}