namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// <see cref="ITrayIconHost"/> on top of <c>Shell_NotifyIcon</c>, with a hidden top-level window for the callbacks.
/// </summary>
/// <remarks>
/// The window is a top-level window (never shown) rather than a message-only window, because message-only
/// windows don't receive the broadcast <c>TaskbarCreated</c> message that Explorer sends after a restart.
/// The icon is identified by window and id, not by GUID: a GUID is bound to the executable path.
/// </remarks>
[SuppressMessage("Security", "S6640:Make sure that using \"unsafe\" is safe here", Justification = "OK - By design.")]
internal sealed class ShellTrayIconHost : ITrayIconHost
{
    private const uint CallbackMessage = PInvoke.WM_APP + 1;

    private static readonly Lazy<HICON> ApplicationIcon = new(LoadApplicationIcon);

    private static int lastId;

    private readonly uint id = (uint)Interlocked.Increment(ref lastId);
    private readonly uint taskbarCreatedMessage;
    private readonly HwndSource window;
    private HICON icon;
    private bool isAdded;
    private string currentToolTip = string.Empty;
    private bool currentShowsStandardToolTip = true;

    public ShellTrayIconHost()
    {
        taskbarCreatedMessage = PInvoke.RegisterWindowMessage("TaskbarCreated");
        window = new HwndSource(new HwndSourceParameters("AtcTrayIcon")
        {
            Width = 0,
            Height = 0,
            WindowStyle = 0,
        });
        window.AddHook(WndProc);
    }

    public Action<TrayIconMessage>? ActionReceived { get; set; }

    public Action? TaskbarCreated { get; set; }

    public TimeSpan DoubleClickTime
        => TimeSpan.FromMilliseconds(PInvoke.GetDoubleClickTime());

    public bool Add(
        ImageSource? icon,
        string toolTip,
        bool showsStandardToolTip)
    {
        currentToolTip = toolTip;
        currentShowsStandardToolTip = showsStandardToolTip;

        // Add runs again after an Explorer restart, so release the icon of the previous add.
        DestroyIcon(ReplaceIcon(icon));

        var data = CreateData();
        isAdded = NotifyIconNativeMethods.ShellNotifyIcon(NotifyIconNativeMethods.NimAdd, ref data);
        if (!isAdded)
        {
            return false;
        }

        data.VersionOrTimeout = NotifyIconNativeMethods.NotifyIconVersion4;
        NotifyIconNativeMethods.ShellNotifyIcon(NotifyIconNativeMethods.NimSetVersion, ref data);
        return true;
    }

    public void Update(
        ImageSource? icon,
        string toolTip,
        bool showsStandardToolTip)
    {
        currentToolTip = toolTip;
        currentShowsStandardToolTip = showsStandardToolTip;

        if (!isAdded)
        {
            return;
        }

        var previousIcon = ReplaceIcon(icon);
        var data = CreateData();
        NotifyIconNativeMethods.ShellNotifyIcon(NotifyIconNativeMethods.NimModify, ref data);
        DestroyIcon(previousIcon);
    }

    public bool ShowBalloon(
        string title,
        string message,
        TrayIconBalloonIcon icon,
        bool playSound)
    {
        if (!isAdded)
        {
            return false;
        }

        // The same flags as the icon's own, so the balloon does not turn the standard tooltip on or off.
        var data = CreateData();
        data.Flags |= NotifyIconNativeMethods.NifInfo;
        data.InfoFlags = TrayIconMessageDecoder.GetBalloonFlags(icon, playSound);
        data.SetInfoTitle(TrayIconMessageDecoder.Truncate(title, TrayIconMessageDecoder.MaxBalloonTitleLength));

        // An empty text removes a balloon instead of showing one.
        data.SetInfo(TrayIconMessageDecoder.Truncate(
            string.IsNullOrEmpty(message) ? " " : message,
            TrayIconMessageDecoder.MaxBalloonTextLength));
        return NotifyIconNativeMethods.ShellNotifyIcon(NotifyIconNativeMethods.NimModify, ref data);
    }

    public void HideBalloon()
    {
        if (!isAdded)
        {
            return;
        }

        var data = CreateData();
        data.Flags |= NotifyIconNativeMethods.NifInfo;
        data.SetInfo(string.Empty);
        NotifyIconNativeMethods.ShellNotifyIcon(NotifyIconNativeMethods.NimModify, ref data);
    }

    public Point ToDeviceIndependent(
        int x,
        int y)
    {
        // Windows gives the DPI for the app's awareness: 96 when unaware, the system DPI when system aware, and the
        // monitor's own DPI when per-monitor aware.
        var dpi = 0u;

        if (OperatingSystem.IsWindowsVersionAtLeast(8, 1))
        {
            var monitor = PInvoke.MonitorFromPoint(new System.Drawing.Point(x, y), MONITOR_FROM_FLAGS.MONITOR_DEFAULTTONEAREST);
            if (PInvoke.GetDpiForMonitor(monitor, MONITOR_DPI_TYPE.MDT_EFFECTIVE_DPI, out var dpiX, out _).Failed)
            {
                dpiX = 0;
            }

            dpi = dpiX;
        }

        return TrayIconMessageDecoder.ToDeviceIndependent(x, y, dpi);
    }

    public void SetForegroundWindow(nint handle)
        => PInvoke.SetForegroundWindow(new HWND(handle));

    public void Dispose()
    {
        if (isAdded)
        {
            var data = new NotifyIconNativeMethods.NotifyIconData
            {
                Size = (uint)Marshal.SizeOf<NotifyIconNativeMethods.NotifyIconData>(),
                WindowHandle = window.Handle,
                Id = id,
            };
            NotifyIconNativeMethods.ShellNotifyIcon(NotifyIconNativeMethods.NimDelete, ref data);
            isAdded = false;
        }

        window.RemoveHook(WndProc);
        window.Dispose();
        DestroyIcon(icon);
        icon = HICON.Null;
    }

    private NotifyIconNativeMethods.NotifyIconData CreateData()
    {
        var data = new NotifyIconNativeMethods.NotifyIconData
        {
            Size = (uint)Marshal.SizeOf<NotifyIconNativeMethods.NotifyIconData>(),
            WindowHandle = window.Handle,
            Id = id,
            Flags = NotifyIconNativeMethods.NifMessage | NotifyIconNativeMethods.NifIcon | NotifyIconNativeMethods.NifTip |
                    (currentShowsStandardToolTip ? NotifyIconNativeMethods.NifShowTip : 0),
            CallbackMessage = CallbackMessage,
            IconHandle = icon.IsNull
                ? ApplicationIcon.Value
                : icon,
        };
        data.SetToolTip(TrayIconMessageDecoder.TruncateToolTip(currentToolTip));
        return data;
    }

    /// <summary>
    /// Returns the previous icon, which the caller destroys once the shell no longer uses it.
    /// </summary>
    private HICON ReplaceIcon(ImageSource? source)
    {
        var previousIcon = icon;
        icon = source is null
            ? HICON.Null
            : CreateIcon(source);
        return previousIcon;
    }

    /// <summary>
    /// The application's own icon (the small icon of its executable), loaded once and kept for the process; Windows'
    /// generic application icon when the executable has none.
    /// </summary>
    private static unsafe HICON LoadApplicationIcon()
    {
        var path = Environment.ProcessPath;
        if (!string.IsNullOrEmpty(path))
        {
            HICON smallIcon = default;

            fixed (char* pathPointer = path)
            {
                if (PInvoke.ExtractIconEx(new PCWSTR(pathPointer), 0, null, &smallIcon, 1) > 0 &&
                    !smallIcon.IsNull)
                {
                    return smallIcon;
                }
            }
        }

        return PInvoke.LoadIcon(HINSTANCE.Null, PInvoke.IDI_APPLICATION);
    }

    private static void DestroyIcon(HICON handle)
    {
        if (!handle.IsNull)
        {
            PInvoke.DestroyIcon(handle);
        }
    }

    private static unsafe HICON CreateIcon(ImageSource source)
    {
        // The small icon size at the DPI of the notification area, which can differ from the system DPI.
        var size = TrayIconSize.ForNotificationArea();
        var pixels = TrayIconImageRenderer.RenderBgra(source, size);

        // 1 bpp mask rows are padded to 16 bits; all zero = opaque, the color bitmap's alpha does the rest.
        var mask = new byte[((size + 15) / 16) * 2 * size];

        fixed (byte* pixelsPointer = pixels)
        {
            fixed (byte* maskPointer = mask)
            {
                var colorBitmap = PInvoke.CreateBitmap(size, size, 1, 32, pixelsPointer);
                var maskBitmap = PInvoke.CreateBitmap(size, size, 1, 1, maskPointer);

                try
                {
                    var iconInfo = new ICONINFO
                    {
                        fIcon = true,
                        hbmColor = colorBitmap,
                        hbmMask = maskBitmap,
                    };
                    return PInvoke.CreateIconIndirect(&iconInfo);
                }
                finally
                {
                    PInvoke.DeleteObject(colorBitmap);
                    PInvoke.DeleteObject(maskBitmap);
                }
            }
        }
    }

    private nint WndProc(
        nint hwnd,
        int msg,
        nint wParam,
        nint lParam,
        ref bool handled)
    {
        if (msg == CallbackMessage)
        {
            var action = TrayIconMessageDecoder.Decode(lParam.ToInt64());
            if (action != TrayIconAction.None)
            {
                var (x, y) = TrayIconMessageDecoder.DecodeAnchor(wParam.ToInt64());
                ActionReceived?.Invoke(new TrayIconMessage(action, x, y));
            }

            handled = true;
        }
        else if (msg == taskbarCreatedMessage)
        {
            isAdded = false;
            TaskbarCreated?.Invoke();
        }

        return nint.Zero;
    }
}