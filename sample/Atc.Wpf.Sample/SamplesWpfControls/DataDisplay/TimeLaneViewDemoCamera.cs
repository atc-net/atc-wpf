namespace Atc.Wpf.Sample.SamplesWpfControls.DataDisplay;

/// <summary>
/// A camera of the time lane view sample: its recording gaps, its activity, its motion events and its bookmarks.
/// </summary>
/// <param name="Name">The camera's name, shown as the lane's header.</param>
/// <param name="Gaps">The stretches without recording, one category per reason.</param>
/// <param name="Activity">The activity every 10 seconds, 0 to 100; not analysed where it has no value.</param>
/// <param name="Events">The motion events.</param>
/// <param name="Bookmarks">The bookmarks.</param>
public sealed record TimeLaneViewDemoCamera(
    string Name,
    IReadOnlyList<TimeRange> Gaps,
    IReadOnlyList<TimeValue> Activity,
    IReadOnlyList<TimeRange> Events,
    IReadOnlyList<TimeMarker> Bookmarks);