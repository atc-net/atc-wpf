namespace Atc.Wpf.Components.Layers;

/// <summary>
/// Where a <see cref="LayersPanel"/> shows Atc's color picker (<see cref="LayersPanelViewModel.DialogMode"/>).
/// </summary>
public enum LayersPanelDialogMode
{
    /// <summary>
    /// In the window when the panel is in a dialog box (a window that has an owner, or is not the application's main
    /// window) with a <see cref="Flyouts.FlyoutHost"/>; else as a dialog box. The default.
    /// </summary>
    Autodetect,

    /// <summary>
    /// As a dialog box, owned by the panel's window.
    /// </summary>
    Dialog,

    /// <summary>
    /// As a modal flyout in the <see cref="Flyouts.FlyoutHost"/> nearest the panel, so a panel in the app's own dialog
    /// box opens no second dialog box over it; as a dialog box when the window has no host.
    /// </summary>
    InWindowDialog,
}