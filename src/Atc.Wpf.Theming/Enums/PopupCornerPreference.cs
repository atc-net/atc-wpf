// ReSharper disable CheckNamespace
namespace Atc.Wpf.Theming;

/// <summary>
/// The corners Windows 11 gives a pop-up's window, as the DWM window corner preference names them. Windows 10 keeps
/// square corners whatever is asked.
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
    /// Rounded corners with the Windows shadow, as Windows rounds its own menus.
    /// </summary>
    Round = 2,

    /// <summary>
    /// Slightly rounded corners with the Windows shadow, as Windows rounds its own tooltips.
    /// </summary>
    RoundSmall = 3,
}