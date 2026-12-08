#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// One bar of a <see cref="Sparkline"/>: where it is drawn, and whether it is at or above the highlight threshold.
/// </summary>
internal readonly record struct SparklineBar(
    Rect Bounds,
    bool IsHighlighted);