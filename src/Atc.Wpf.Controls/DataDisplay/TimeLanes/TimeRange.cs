namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// A stretch of time on a <see cref="TimeLane"/>: a background range or a band. A range whose
/// <paramref name="End"/> is before its <paramref name="Start"/> is empty.
/// </summary>
/// <param name="Start">When the range starts.</param>
/// <param name="End">When the range ends.</param>
/// <param name="Category">A category, such as "Offline", that picks the brush from <c>CategoryBrushes</c>.</param>
/// <param name="ToolTip">The text the hover tool tip shows for the range.</param>
/// <param name="Tag">Any value the application keeps with the range.</param>
public sealed record TimeRange(
    DateTimeOffset Start,
    DateTimeOffset End,
    string? Category = null,
    string? ToolTip = null,
    object? Tag = null);