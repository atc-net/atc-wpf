namespace Atc.Wpf.Sample.SamplesWpfControls.DataDisplay;

/// <summary>
/// An event of the timeline made from the view model's list.
/// </summary>
/// <param name="Title">What happened.</param>
/// <param name="When">When it happened.</param>
/// <param name="Color">The colour of its dot.</param>
public sealed record TimelineSampleEvent(
    string Title,
    string When,
    Brush Color);