namespace Atc.Wpf.Components.Layers;

/// <summary>
/// The color square of a <see cref="LayersPanel"/> row when the color can't be changed: it looks like the editable one,
/// takes no focus, and is an image to UI Automation, so a screen reader and a UI test still find its name and id.
/// </summary>
internal sealed class LayerSwatchView : Border
{
    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new LayerSwatchViewAutomationPeer(this);

    private sealed class LayerSwatchViewAutomationPeer(LayerSwatchView owner)
        : FrameworkElementAutomationPeer(owner)
    {
        protected override AutomationControlType GetAutomationControlTypeCore()
            => AutomationControlType.Image;

        protected override string GetClassNameCore()
            => nameof(LayerSwatchView);

        protected override bool IsControlElementCore()
            => true;

        /// <summary>
        /// The square's parts are drawing, not elements of their own.
        /// </summary>
        protected override List<AutomationPeer>? GetChildrenCore()
            => null;
    }
}