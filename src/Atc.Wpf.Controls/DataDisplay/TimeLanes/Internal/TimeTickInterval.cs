#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// A tick interval of a time ruler, with the shortest real time between two of its ticks (a 3-hour interval is
/// 2 hours over a daylight-saving change), so labels are never closer than asked.
/// </summary>
[StructLayout(LayoutKind.Auto)]
internal readonly record struct TimeTickInterval(
    TimeTickUnit Unit,
    int Count,
    TimeSpan Shortest);