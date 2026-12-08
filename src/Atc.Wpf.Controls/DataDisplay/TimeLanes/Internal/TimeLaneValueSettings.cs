#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// How a time lane turns values into bars.
/// </summary>
/// <param name="Aggregation">The largest or the average of the values in a column.</param>
/// <param name="Maximum">The value of a full-height bar; anything not above 0 counts as 1.</param>
/// <param name="Scale">Linear or square-root heights.</param>
[StructLayout(LayoutKind.Auto)]
internal readonly record struct TimeLaneValueSettings(
    TimeValueAggregation Aggregation,
    double Maximum,
    ValueScale Scale);