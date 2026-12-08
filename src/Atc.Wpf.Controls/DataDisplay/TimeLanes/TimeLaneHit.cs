namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// What lies under a point of a <see cref="TimeLane"/>.
/// </summary>
/// <param name="Time">The time at the point.</param>
/// <param name="Ranges">The background ranges under the point.</param>
/// <param name="Bands">The bands under the point.</param>
/// <param name="Value">The value under the point, or <see langword="null"/>.</param>
/// <param name="Marker">The nearest marker within a few pixels, or <see langword="null"/>.</param>
public sealed record TimeLaneHit(
    DateTimeOffset Time,
    IReadOnlyList<TimeRange> Ranges,
    IReadOnlyList<TimeRange> Bands,
    TimeValue? Value,
    TimeMarker? Marker);