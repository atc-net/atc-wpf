namespace Atc.Wpf.Components.Layers;

/// <summary>
/// The parts of a layer's row that its lock can freeze (<see cref="LayersPanelViewModel.LockedParts"/>).
/// </summary>
[Flags]
public enum LayerParts
{
    /// <summary>
    /// Nothing: a locked row can be changed like any other. The default.
    /// </summary>
    None = 0,

    /// <summary>
    /// The name: a locked layer can't be renamed.
    /// </summary>
    Name = 1,

    /// <summary>
    /// The color: a locked layer's color can't be chosen or taken away.
    /// </summary>
    Color = 2,

    /// <summary>
    /// The elevation: a locked layer's elevation can't be edited, and no move gives it another
    /// (a move hands the elevations out again by place, see <see cref="LayerOrdering.Move"/>).
    /// </summary>
    Elevation = 4,

    /// <summary>
    /// The place in the stack: a locked layer can't be moved, and no layer moves past it.
    /// </summary>
    Order = 8,
}