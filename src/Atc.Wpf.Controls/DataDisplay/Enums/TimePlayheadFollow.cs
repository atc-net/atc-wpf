// ReSharper disable CheckNamespace
namespace Atc.Wpf.Controls;

/// <summary>
/// How the visible window follows a playhead that leaves it.
/// </summary>
public enum TimePlayheadFollow
{
    /// <summary>The window stays where it is.</summary>
    None,

    /// <summary>When the playhead leaves the window, the window jumps so it starts at the playhead.</summary>
    Page,

    /// <summary>The window keeps the playhead in its middle.</summary>
    Center,
}