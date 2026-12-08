namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// A measured value over a stretch of time, drawn in the value strip of a <see cref="TimeLane"/>.
/// </summary>
/// <param name="Start">When the stretch starts.</param>
/// <param name="End">When the stretch ends; the same as <paramref name="Start"/> for a value at one moment.</param>
/// <param name="Value">The value, from 0 to the lane's <c>ValueMaximum</c>.</param>
/// <param name="HasValue">
/// Whether the stretch was measured; <see langword="false"/> is drawn as a dim block, not as a low value.
/// </param>
public sealed record TimeValue(
    DateTimeOffset Start,
    DateTimeOffset End,
    double Value,
    bool HasValue = true);