namespace Atc.Wpf.Controls.Zoom.Internal;

/// <summary>
/// A tick of a <see cref="ZoomRuler"/>.
/// </summary>
/// <param name="Value">The ruler value at the tick, in the ruler's unit (content units without a unit of length).</param>
/// <param name="ScreenPosition">The position along the ruler, in screen units.</param>
/// <param name="IsMajor">Whether the tick is a long, labelled one.</param>
/// <param name="Label">The label of a major tick.</param>
[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Auto)]
internal readonly record struct ZoomRulerTick(
    double Value,
    double ScreenPosition,
    bool IsMajor,
    string? Label);