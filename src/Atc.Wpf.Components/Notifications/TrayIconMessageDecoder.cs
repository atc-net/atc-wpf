namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// Decodes the shell callback message of a notification area icon that uses
/// <c>NOTIFYICON_VERSION_4</c>, where the low word of <c>lParam</c> holds the notification and <c>wParam</c> the anchor
/// point, and makes the texts and flags the shell takes.
/// </summary>
internal static class TrayIconMessageDecoder
{
    /// <summary>
    /// The shell truncates szTip to 127 characters plus the terminating null.
    /// </summary>
    internal const int MaxToolTipLength = 127;

    /// <summary>
    /// szInfo holds 255 characters plus the terminating null.
    /// </summary>
    internal const int MaxBalloonTextLength = 255;

    /// <summary>
    /// szInfoTitle holds 63 characters plus the terminating null.
    /// </summary>
    internal const int MaxBalloonTitleLength = 63;

    private const uint DefaultDpi = 96;

    /// <summary>
    /// The shell's notification codes (shellapi.h) start here: NIN_SELECT is WM_USER, NIN_KEYSELECT is NIN_SELECT | NINF_KEY.
    /// </summary>
    private const int NinSelect = 0x0400;
    private const int NinKeySelect = 0x0401;
    private const int NinBalloonHide = 0x0403;
    private const int NinBalloonTimeout = 0x0404;
    private const int NinBalloonUserClick = 0x0405;
    private const int NinPopupOpen = 0x0406;
    private const int NinPopupClose = 0x0407;
    private const int WmLeftButtonDoubleClick = 0x0203;
    private const int WmContextMenu = 0x007B;

    /// <summary>
    /// The action of a notification. A balloon that times out, is closed by the user or is removed (also one never
    /// shown because of a new user's quiet time) is closed.
    /// </summary>
    public static TrayIconAction Decode(long lParam)
        => (lParam & 0xFFFF) switch
        {
            NinSelect => TrayIconAction.Click,
            NinKeySelect => TrayIconAction.KeyClick,
            WmLeftButtonDoubleClick => TrayIconAction.DoubleClick,
            WmContextMenu => TrayIconAction.ContextMenu,
            NinPopupOpen => TrayIconAction.PopupOpen,
            NinPopupClose => TrayIconAction.PopupClose,
            NinBalloonUserClick => TrayIconAction.BalloonClick,
            NinBalloonTimeout or NinBalloonHide => TrayIconAction.BalloonClosed,
            _ => TrayIconAction.None,
        };

    /// <summary>
    /// The anchor point in screen pixels, as <c>GET_X_LPARAM</c> and <c>GET_Y_LPARAM</c> read it: signed, so a monitor
    /// left of or above the primary one gives negative coordinates.
    /// </summary>
    public static (int X, int Y) DecodeAnchor(long wParam)
        => (unchecked((short)(wParam & 0xFFFF)), unchecked((short)((wParam >> 16) & 0xFFFF)));

    /// <summary>
    /// A point in screen pixels in device-independent units at a DPI; at 96 DPI when the DPI is not known (0).
    /// </summary>
    public static Point ToDeviceIndependent(
        int x,
        int y,
        uint dpi)
    {
        var scale = (dpi == 0 ? DefaultDpi : dpi) / (double)DefaultDpi;
        return new Point(x / scale, y / scale);
    }

    /// <summary>
    /// Cut at a length, one character earlier when the cut would split a character made of two (an emoji).
    /// </summary>
    public static string Truncate(
        string text,
        int maxLength)
        => text.Length <= maxLength
            ? text
            : text[..(char.IsHighSurrogate(text[maxLength - 1]) ? maxLength - 1 : maxLength)];

    /// <summary>
    /// Cut at the shell's limit, one character earlier when the cut would split a character made of two (an emoji).
    /// </summary>
    public static string TruncateToolTip(string toolTip)
        => Truncate(toolTip, MaxToolTipLength);

    /// <summary>
    /// The balloon's info flags: its icon, without sound when asked, and never during a new user's quiet time, as
    /// Microsoft recommends for every notification that is not a direct answer to something the user did.
    /// </summary>
    public static uint GetBalloonFlags(
        TrayIconBalloonIcon icon,
        bool playSound)
    {
        var flags = icon switch
        {
            TrayIconBalloonIcon.Information => NotifyIconNativeMethods.NiifInfo,
            TrayIconBalloonIcon.Warning => NotifyIconNativeMethods.NiifWarning,
            TrayIconBalloonIcon.Error => NotifyIconNativeMethods.NiifError,
            _ => NotifyIconNativeMethods.NiifNone,
        };

        flags |= NotifyIconNativeMethods.NiifRespectQuietTime;

        if (!playSound)
        {
            flags |= NotifyIconNativeMethods.NiifNoSound;
        }

        return flags;
    }
}