namespace Atc.Wpf.Controls.Buttons;

/// <summary>The icon, label (in the current UI culture), colour and direction of a built-in kind.</summary>
internal sealed record IconButtonKindInfo(
    Geometry Icon,
    string Label,
    Brush Brush,
    bool IsDirectional);