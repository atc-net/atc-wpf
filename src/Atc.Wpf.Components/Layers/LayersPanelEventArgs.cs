namespace Atc.Wpf.Components.Layers;

/// <summary>
/// The layers a <see cref="LayersPanelViewModel"/> changed, for its owner to put in its model as one step (one undo).
/// </summary>
public sealed class LayersPanelEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LayersPanelEventArgs"/> class.
    /// </summary>
    /// <param name="layers">The changed layers; for a move every layer, bottom first.</param>
    public LayersPanelEventArgs(IReadOnlyList<LayersPanelLayer> layers)
    {
        ArgumentNullException.ThrowIfNull(layers);

        Layers = layers;
    }

    /// <summary>
    /// Gets the changed layers as they are now; for a move every layer, bottom first.
    /// </summary>
    public IReadOnlyList<LayersPanelLayer> Layers { get; }
}