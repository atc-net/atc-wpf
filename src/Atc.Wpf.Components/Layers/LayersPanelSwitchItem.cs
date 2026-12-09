namespace Atc.Wpf.Components.Layers;

/// <summary>
/// One of the owner's switches on one row of a <see cref="LayersPanel"/>: on the row itself
/// (<see cref="LayersPanelViewModel.Switches"/>) or on its fold-open line (<see cref="LayersPanelViewModel.ContentSwitches"/>).
/// </summary>
public sealed class LayersPanelSwitchItem : ViewModelBase
{
    private readonly LayersPanelItem row;
    private readonly bool isContent;

    /// <summary>
    /// Initializes a new instance of the <see cref="LayersPanelSwitchItem"/> class.
    /// </summary>
    /// <param name="row">The row.</param>
    /// <param name="layerSwitch">The owner's switch.</param>
    /// <param name="isContent">Whether it is a content switch on the fold-open line.</param>
    internal LayersPanelSwitchItem(
        LayersPanelItem row,
        LayerSwitch layerSwitch,
        bool isContent)
    {
        this.row = row;
        this.isContent = isContent;
        Switch = layerSwitch;
    }

    /// <summary>
    /// Gets the owner's switch.
    /// </summary>
    public LayerSwitch Switch { get; }

    /// <summary>
    /// Gets the switch's key.
    /// </summary>
    public string Key
        => Switch.Key;

    /// <summary>
    /// Gets the switch's icons, labels and colours.
    /// </summary>
    public IconTogglePreset Preset
        => Switch.Preset;

    /// <summary>
    /// Gets the automation id of the switch, for UI tests: the row's and the key (<c>Layer_1_Numbers</c>), with
    /// <c>_Content_</c> between them for a content switch (<c>Layer_1_Content_Signals</c>).
    /// </summary>
    public string AutomationId
        => row.AutomationId + (isContent ? "_Content_" : "_") + Key;

    /// <summary>
    /// Gets or sets a value indicating whether the switch is on: for a content switch, whether that content is shown.
    /// Setting it changes the layer and tells the owner, unless the switch can't be changed
    /// (<see cref="LayersPanelViewModel.CanChangeSwitches"/>, <see cref="LayersPanelViewModel.CanChangeContent"/>).
    /// </summary>
    public bool IsOn
    {
        get
            => isContent
                ? row.Layer.IsContentShown(Key)
                : row.Layer.IsSwitchOn(Key);
        set
        {
            // A switch that can't be changed says so again, so the toggle bound to it flips back.
            if (!row.SetSwitch(Key, isContent, value))
            {
                RaisePropertyChanged();
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether the switch can be clicked (<see cref="LayersPanelViewModel.CanChangeSwitches"/>
    /// or, for a content switch, <see cref="LayersPanelViewModel.CanChangeContent"/>).
    /// </summary>
    public bool CanChange
        => isContent
            ? row.Panel.CanChangeContent
            : row.Panel.CanChangeSwitches;

    /// <summary>
    /// Raises the properties that follow the layer, the panel's prefix and its settings.
    /// </summary>
    internal void RaiseAll()
    {
        RaisePropertyChanged(nameof(IsOn));
        RaisePropertyChanged(nameof(CanChange));
        RaisePropertyChanged(nameof(AutomationId));
    }
}