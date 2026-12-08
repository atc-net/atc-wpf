namespace Atc.Wpf.Components.Layers;

/// <summary>
/// What a <see cref="LayersPanel"/> lets the user see and do on each row, besides the layer's name and its show/hide
/// switch, which every row has.
/// </summary>
[Flags]
public enum LayersPanelFeatures
{
    /// <summary>Only the name and the show/hide switch.</summary>
    None = 0,

    /// <summary>A pencil (and F2 or a double-click on the name) that renames the layer.</summary>
    Rename = 1,

    /// <summary>A lock switch: a locked layer can be seen, not changed.</summary>
    Lock = 2,

    /// <summary>The layer's elevation, as text.</summary>
    Elevation = 4,

    /// <summary>The layer's elevation, which can be clicked to change it; includes <see cref="Elevation"/>.</summary>
    EditElevation = 8,

    /// <summary>A grip to drag the row up or down, and Alt+Up / Alt+Down for the selected row.</summary>
    Reorder = 16,

    /// <summary>The owner's own switches on each row (<see cref="LayersPanelViewModel.Switches"/>).</summary>
    Switches = 32,

    /// <summary>A line that folds open under each row with the owner's switches for what is on the layer (<see cref="LayersPanelViewModel.ContentSwitches"/>).</summary>
    Content = 64,

    /// <summary>Everything.</summary>
    All = Rename | Lock | Elevation | EditElevation | Reorder | Switches | Content,
}