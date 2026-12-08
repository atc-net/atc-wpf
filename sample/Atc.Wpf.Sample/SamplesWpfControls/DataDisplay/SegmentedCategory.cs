namespace Atc.Wpf.Sample.SamplesWpfControls.DataDisplay;

/// <summary>
/// A category of the Segmented "made from data" sample: a key, a text and a built-in icon.
/// </summary>
/// <param name="Key">The key of the category.</param>
/// <param name="Text">The text, also the tooltip.</param>
/// <param name="Icon">The built-in icon, or null for a text-only segment.</param>
public sealed record SegmentedCategory(
    string Key,
    string Text,
    Geometry? Icon)
{
    /// <summary>Gets the UI Automation id of the category's segment.</summary>
    public string AutomationId => "SegmentedCategory_" + Key;
}