namespace Atc.Wpf.AppVersion.Controls;

/// <summary>
/// How an <see cref="ApplicationUpdateNotice"/> looks.
/// </summary>
public enum ApplicationUpdateNoticeMode
{
    /// <summary>
    /// Compact: an icon and a link-like text in the accent colour, for a <c>StatusBar</c> or a toolbar.
    /// </summary>
    StatusBar,

    /// <summary>
    /// A full-width bar in the accent colour, for a window without a status bar.
    /// </summary>
    Banner,
}