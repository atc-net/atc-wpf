// ReSharper disable CheckNamespace
namespace Atc.Wpf.Theming;

/// <summary>
/// The corners Windows 11 gives an opaque pop-up's window, as the DWM window corner preference names them. Windows 10
/// keeps square corners whatever is asked, and Windows never rounds a pop-up that allows transparency.
/// </summary>
public enum PopupCornerPreference
{
    /// <summary>
    /// Windows decides; nothing is asked.
    /// </summary>
    Default = 0,

    /// <summary>
    /// Square corners.
    /// </summary>
    DoNotRound = 1,

    /// <summary>
    /// Rounded corners, as Windows rounds its own menus.
    /// </summary>
    Round = 2,

    /// <summary>
    /// Slightly rounded corners, as Windows rounds its own tooltips.
    /// </summary>
    RoundSmall = 3,
}