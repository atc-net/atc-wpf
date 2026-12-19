namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// The size the tray icon is made at: the small icon size at the DPI of the taskbar's notification area. That DPI can
/// differ from the system DPI, which Windows fixes at sign-in: the taskbar can be on a monitor with another scale, or
/// the scale can have changed since.
/// </summary>
internal static class TrayIconSize
{
    /// <summary>
    /// The DPI of a screen at 100 % scale.
    /// </summary>
    internal const uint DefaultDpi = 96;

    private const int SmallIconSizeAtDefaultDpi = 16;

    /// <summary>
    /// Gets the small icon size, in pixels, for the notification area as it is now.
    /// </summary>
    /// <returns>The size of the icon's sides.</returns>
    public static int ForNotificationArea()
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 14393))
        {
            // Without per-monitor DPI, the system metric is the notification area's.
            return PInvoke.GetSystemMetrics(SYSTEM_METRICS_INDEX.SM_CXSMICON);
        }

        var dpi = ChooseDpi(ReadNotificationAreaDpi(), PInvoke.GetDpiForSystem());
        return ForDpi(dpi, ReadSmallIconSize);
    }

    /// <summary>
    /// The DPI the icon is made for: the notification area's, else the system DPI, else <see cref="DefaultDpi"/>.
    /// </summary>
    /// <param name="notificationAreaDpi">The DPI of the taskbar's notification area, or 0 when it can't be read.</param>
    /// <param name="systemDpi">The system DPI, or 0 when it can't be read.</param>
    /// <returns>The DPI.</returns>
    internal static uint ChooseDpi(
        uint notificationAreaDpi,
        uint systemDpi)
    {
        if (notificationAreaDpi > 0)
        {
            return notificationAreaDpi;
        }

        return systemDpi > 0
            ? systemDpi
            : DefaultDpi;
    }

    /// <summary>
    /// The small icon size at a DPI: Windows' size for that DPI, or 16 pixels scaled to it when Windows gives none.
    /// </summary>
    /// <param name="dpi">The DPI; 0 counts as <see cref="DefaultDpi"/>.</param>
    /// <param name="smallIconSizeForDpi">Windows' small icon size at a DPI; 0 when it can't be read.</param>
    /// <returns>The size of the icon's sides, in pixels.</returns>
    internal static int ForDpi(
        uint dpi,
        Func<uint, int> smallIconSizeForDpi)
    {
        ArgumentNullException.ThrowIfNull(smallIconSizeForDpi);

        if (dpi == 0)
        {
            dpi = DefaultDpi;
        }

        var size = smallIconSizeForDpi(dpi);
        return size > 0
            ? size
            : (int)System.Math.Round(SmallIconSizeAtDefaultDpi * dpi / (double)DefaultDpi, MidpointRounding.AwayFromZero);
    }

    [System.Runtime.Versioning.SupportedOSPlatform("windows10.0.14393")]
    private static int ReadSmallIconSize(uint dpi)
        => PInvoke.GetSystemMetricsForDpi(SYSTEM_METRICS_INDEX.SM_CXSMICON, dpi);

    /// <summary>
    /// The DPI of the taskbar that holds the notification area (Explorer's Shell_TrayWnd, which follows the DPI of its
    /// monitor), or 0 when there is no taskbar (Explorer is not running).
    /// </summary>
    [System.Runtime.Versioning.SupportedOSPlatform("windows10.0.14393")]
    private static uint ReadNotificationAreaDpi()
    {
        var taskbar = PInvoke.FindWindow("Shell_TrayWnd", lpWindowName: null);
        return taskbar.IsNull
            ? 0
            : PInvoke.GetDpiForWindow(taskbar);
    }
}