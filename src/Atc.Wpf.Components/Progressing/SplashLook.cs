namespace Atc.Wpf.Components.Progressing;

/// <summary>
/// The looks Atc ships for a <see cref="SplashView"/> (and so for a <see cref="SplashWindow"/>).
/// </summary>
public enum SplashLook
{
    /// <summary>
    /// A card in the app's theme: logo, title, version, message and bar (450 × 240). The default.
    /// </summary>
    Card,

    /// <summary>
    /// The picture fills the splash; the texts and a thin bar sit at the bottom on a dark scrim (640 × 360).
    /// </summary>
    Hero,

    /// <summary>
    /// The picture fills the left part; the texts and the bar are on the right, in the app's theme (640 × 320).
    /// </summary>
    Side,

    /// <summary>
    /// The logo and the title on one line, a thin bar and the message under them (360 × 140).
    /// </summary>
    Minimal,
}