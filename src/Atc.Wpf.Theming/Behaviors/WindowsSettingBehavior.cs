// ReSharper disable ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
namespace Atc.Wpf.Theming.Behaviors;

/// <summary>
/// Saves and restores the placement and state of a <see cref="NiceWindow"/>.
/// </summary>
[SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "OK.")]
[SuppressMessage("Design", "MA0150:Do not call the default object.ToString explicitly", Justification = "OK.")]
[SuppressMessage("Security", "S6640:Make sure that using \"unsafe\" is safe here", Justification = "OK - By design.")]
public sealed class WindowsSettingBehavior : Behavior<NiceWindow>
{
    /// <summary>
    /// The height, in physical pixels, of the strip at the top of a window that is treated as its title bar.
    /// </summary>
    internal const double TitleBarHeight = 32;

    /// <summary>
    /// The width, in physical pixels, of the title bar that must be on a work area for a saved placement to be applied.
    /// </summary>
    internal const double MinVisibleTitleBarWidth = 100;

    /// <summary>
    /// The height, in physical pixels, of the title bar that must be on a work area for a saved placement to be applied.
    /// </summary>
    internal const double MinVisibleTitleBarHeight = 16;

    /// <inheritdoc />
    protected override void OnAttached()
    {
        base.OnAttached();

        AssociatedObject.SourceInitialized += OnSourceInitialized;
    }

    /// <inheritdoc />
    protected override void OnDetaching()
    {
        CleanUp("from OnDetaching");
        base.OnDetaching();
    }

    private void OnSourceInitialized(
        object? sender,
        EventArgs e)
    {
        LoadWindowState();

        var window = AssociatedObject;
        if (window is null)
        {
            Trace.TraceError($"{this}: Can not attach to nested events, cause the AssociatedObject is null.");
            return;
        }

        window.StateChanged += OnStateChanged;
        window.Closing += OnClosing;
        window.Closed += OnClosed;

        try
        {
            Application.Current?.BeginInvoke(app =>
            {
                if (app is not null)
                {
                    app.SessionEnding += CurrentApplicationSessionEnding;
                }
            });
        }
        catch (InvalidOperationException)
        {
            // Application may be shutting down
        }
    }

    private void OnClosing(
        object? sender,
        CancelEventArgs e)
    {
        SaveWindowState();
    }

    private void OnClosed(
        object? sender,
        EventArgs e)
    {
        CleanUp("from AssociatedObject closed event");
    }

    private void CurrentApplicationSessionEnding(
        object? sender,
        SessionEndingCancelEventArgs e)
    {
        SaveWindowState();
    }

    private void OnStateChanged(
        object? sender,
        EventArgs e)
    {
        if (AssociatedObject?.WindowState == WindowState.Minimized)
        {
            SaveWindowState();
        }
    }

    private void CleanUp(string fromWhere)
    {
        var window = AssociatedObject;
        if (window is null)
        {
            Trace.TraceWarning($"{this}: Can not clean up {fromWhere}, cause the AssociatedObject is null. This can maybe happen if this Behavior was already detached.");
            return;
        }

        Debug.WriteLine($"{this}: Clean up {fromWhere}.");

        window.StateChanged -= OnStateChanged;
        window.Closing -= OnClosing;
        window.Closed -= OnClosed;
        window.SourceInitialized -= OnSourceInitialized;

        // This operation must be thread safe
        try
        {
            Application.Current?.BeginInvoke(app =>
            {
                if (app is not null)
                {
                    app.SessionEnding -= CurrentApplicationSessionEnding;
                }
            });
        }
        catch (InvalidOperationException)
        {
            // Application may be shutting down
        }
    }

    private void LoadWindowState()
    {
        var window = AssociatedObject;

        var settings = window?.GetWindowPlacementSettings();
        if (settings is null || !window!.SaveWindowPosition)
        {
            return;
        }

        try
        {
            settings.Reload();
        }
        catch (Exception e)
        {
            Trace.TraceError($"{this}: The settings for {window} could not be reloaded! {e}");
            return;
        }

        UpgradeSettingsIfRequired(settings);

        // check for existing placement and prevent empty bounds
        if (settings.Placement is null || settings.Placement.normalPosition.IsEmpty)
        {
            return;
        }

        // A placement saved on a monitor that is no longer attached, or with its title bar out of reach,
        // would open the window where it cannot be moved; leave the default placement in that case.
        var monitors = GetMonitorWorkAreas();
        if (monitors.Count > 0 &&
            !IsPlacementOnScreen(settings.Placement.normalPosition, monitors))
        {
            Trace.TraceInformation($"{this}: The saved placement for {window} is outside the current screens and is not applied.");
            return;
        }

        try
        {
            var wp = settings.Placement.ToWindowPlacement();
            WinApiHelper.SetWindowPlacement(
                window,
                wp);
        }
        catch (Exception ex)
        {
            throw new AtcAppsException($"Failed to set the window state for {window} from the settings.", ex);
        }
    }

    /// <summary>
    /// Determines whether the title bar of a saved window placement is visible enough on one monitor's
    /// work area for the window to be grabbed and moved.
    /// </summary>
    /// <param name="normalPosition">
    /// The saved bounds of the window in its restored state, in physical pixels and workspace coordinates
    /// (relative to the work area, as <c>WINDOWPLACEMENT</c> stores them).
    /// </param>
    /// <param name="monitors">The monitors attached now, in physical pixels and screen coordinates.</param>
    /// <returns>
    /// <see langword="true"/> when the title-bar strip lies on a single work area with at least
    /// <see cref="MinVisibleTitleBarWidth"/> by <see cref="MinVisibleTitleBarHeight"/> pixels
    /// (or the whole strip when it is smaller); otherwise <see langword="false"/>.
    /// </returns>
    internal static bool IsPlacementOnScreen(
        Rect normalPosition,
        IReadOnlyList<MonitorWorkArea> monitors)
    {
        ArgumentNullException.ThrowIfNull(monitors);

        if (normalPosition.IsEmpty ||
            normalPosition.Width <= 0 ||
            normalPosition.Height <= 0)
        {
            return false;
        }

        var titleBarHeight = System.Math.Min(TitleBarHeight, normalPosition.Height);
        var requiredWidth = System.Math.Min(MinVisibleTitleBarWidth, normalPosition.Width);
        var requiredHeight = System.Math.Min(MinVisibleTitleBarHeight, titleBarHeight);

        foreach (var monitor in monitors)
        {
            if (monitor.WorkArea.IsEmpty)
            {
                continue;
            }

            // Workspace coordinates are relative to the work area; convert them to screen coordinates.
            var titleBar = new Rect(
                normalPosition.X + (monitor.WorkArea.X - monitor.Bounds.X),
                normalPosition.Y + (monitor.WorkArea.Y - monitor.Bounds.Y),
                normalPosition.Width,
                titleBarHeight);

            var visible = Rect.Intersect(titleBar, monitor.WorkArea);
            if (!visible.IsEmpty &&
                visible.Width >= requiredWidth &&
                visible.Height >= requiredHeight)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Upgrades the settings once after a version change of the application, so the saved placement is carried over;
    /// user settings are stored per application version and would otherwise start out empty.
    /// </summary>
    /// <param name="settings">The reloaded settings.</param>
    internal static void UpgradeSettingsIfRequired(
        IWindowPlacementSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        if (!settings.UpgradeSettings)
        {
            return;
        }

        try
        {
            settings.Upgrade();
            settings.UpgradeSettings = false;
            settings.Save();
        }
        catch (Exception e)
        {
            Trace.TraceError($"{nameof(WindowsSettingBehavior)}: The settings could not be upgraded! {e}");
        }
    }

    /// <summary>
    /// Gets the bounds and work area of every attached monitor in physical pixels.
    /// </summary>
    internal static unsafe List<MonitorWorkArea> GetMonitorWorkAreas()
    {
        var monitors = new List<MonitorWorkArea>();
        PInvoke.EnumDisplayMonitors(
            HDC.Null,
            (RECT?)null,
            (hMonitor, _, _, _) =>
            {
                var monitorInfo = new MONITORINFO
                {
                    cbSize = (uint)Marshal.SizeOf<MONITORINFO>(),
                };

                if (PInvoke.GetMonitorInfo(hMonitor, &monitorInfo))
                {
                    monitors.Add(new MonitorWorkArea(
                        ToRect(monitorInfo.rcMonitor),
                        ToRect(monitorInfo.rcWork)));
                }

                return true;
            },
            default);

        return monitors;
    }

    private static Rect ToRect(RECT rect)
        => new(
            rect.left,
            rect.top,
            System.Math.Max(0, rect.GetWidth()),
            System.Math.Max(0, rect.GetHeight()));

    [SuppressMessage("Maintainability", "CA1508:Avoid dead conditional code", Justification = "OK.")]
    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
    private void SaveWindowState()
    {
        var window = AssociatedObject;
        if (window is null)
        {
            return;
        }

        var settings = window.GetWindowPlacementSettings();
        if (settings is null || !window.SaveWindowPosition)
        {
            return;
        }

        var windowHandle = new WindowInteropHelper(window).EnsureHandle();
        var wp = new WINDOWPLACEMENT
        {
            length = (uint)Marshal.SizeOf<WINDOWPLACEMENT>(),
        };
        unsafe
        {
            PInvoke.GetWindowPlacement(
                (HWND)windowHandle,
                &wp);
        }

        // A full-screen window is maximized over the taskbar; save it as it was before, with its normal bounds
        // (which Windows keeps in the placement while it is maximized).
        var stateBeforeFullScreen = window.WindowStateBeforeFullScreen;
        if (stateBeforeFullScreen is not null &&
            wp.showCmd != SHOW_WINDOW_CMD.SW_HIDE)
        {
            wp.showCmd = stateBeforeFullScreen == WindowState.Maximized
                ? SHOW_WINDOW_CMD.SW_SHOWMAXIMIZED
                : SHOW_WINDOW_CMD.SW_SHOWNORMAL;
        }

        // check for saveable values
        if (wp.showCmd != SHOW_WINDOW_CMD.SW_HIDE && wp.length > 0)
        {
            if (stateBeforeFullScreen is null &&
                wp.showCmd == SHOW_WINDOW_CMD.SW_NORMAL)
            {
                unsafe
                {
                    var rect = new RECT
                    {
                        left = 0,
                        top = 0,
                        right = 0,
                        bottom = 0,
                    };

                    PInvoke.GetWindowRect(
                        new HWND(windowHandle),
                        &rect);

                    if (rect.left != 0 || rect.top != 0 || rect.right != 0 || rect.bottom != 0)
                    {
                        var monitor = PInvoke.MonitorFromWindow(
                            new HWND(windowHandle),
                            MONITOR_FROM_FLAGS.MONITOR_DEFAULTTONEAREST);
                        if (monitor != nint.Zero)
                        {
                            var monitorInfo = new MONITORINFO
                            {
                                cbSize = (uint)Marshal.SizeOf<MONITORINFO>(),
                            };

                            if (PInvoke.GetMonitorInfo(
                                    monitor,
                                    &monitorInfo))
                            {
                                rect.Offset(
                                    monitorInfo.rcMonitor.left - monitorInfo.rcWork.left,
                                    monitorInfo.rcMonitor.top - monitorInfo.rcWork.top);
                            }
                        }

                        wp.rcNormalPosition = rect;
                    }
                }
            }

            if (!wp.rcNormalPosition.IsEmpty())
            {
                settings.Placement = WindowPlacementSetting.FromWindowPlacement(wp);
            }
        }

        try
        {
            settings.Save();
        }
        catch (Exception e)
        {
            Trace.TraceError($"{this}: The settings could not be saved! {e}");
        }
    }
}