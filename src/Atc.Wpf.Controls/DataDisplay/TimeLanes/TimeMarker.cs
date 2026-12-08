namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// A moment marked on a <see cref="TimeLane"/>: a thin line with a small triangle.
/// </summary>
/// <param name="At">The moment.</param>
/// <param name="Category">A category that picks the brush from <c>CategoryBrushes</c>.</param>
/// <param name="ToolTip">The text the hover tool tip shows for the marker.</param>
/// <param name="Tag">Any value the application keeps with the marker.</param>
public sealed record TimeMarker(
    DateTimeOffset At,
    string? Category = null,
    string? ToolTip = null,
    object? Tag = null);