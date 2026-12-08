// ReSharper disable CheckNamespace
namespace Atc.Wpf.Controls;

/// <summary>
/// What the labels of a time ruler show.
/// </summary>
public enum TimeRulerLabelMode
{
    /// <summary>The time of day and the date, in the viewport's time zone.</summary>
    Clock,

    /// <summary>The time since an origin, such as the start of a recording: <c>m:ss</c> or <c>h:mm:ss</c>.</summary>
    Elapsed,
}