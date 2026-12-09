namespace Atc.Wpf.Components.Layers;

/// <summary>
/// What a button of a <see cref="LayersPanel"/> shows, such as Show all and Hide all
/// (<see cref="LayersPanelViewModel.VisibilityButtonsDisplay"/>).
/// </summary>
public enum LayersPanelButtonDisplay
{
    /// <summary>The text alone.</summary>
    Text,

    /// <summary>The icon alone, with the text as its tooltip and screen-reader name.</summary>
    Icon,

    /// <summary>The icon and the text after it.</summary>
    IconAndText,
}