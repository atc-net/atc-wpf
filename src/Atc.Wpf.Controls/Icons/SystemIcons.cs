namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for the operating system and app states: restart, update, install, toggles, window buttons, a log, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class SystemIcons
{
    /// <summary>Gets a power symbol with a turning arrow (restart).</summary>
    public static Geometry Restart { get; } = IconGeometries.Create("M12,3 V11 M17.14,5.87 A8,8 0 1 1 6.86,5.87 M17.14,2.5 V5.87 H20.5");

    /// <summary>Gets a circular arrow round a down arrow (update).</summary>
    public static Geometry Update { get; } = IconGeometries.Create("M20,12 A8,8 0 1 1 17.66,6.34 M18,2 V6.5 H13.5 M12,8 V15.5 M9,12.5 L12,15.5 L15,12.5");

    /// <summary>Gets an open box with an arrow going in (install).</summary>
    public static Geometry Install { get; } = IconGeometries.Create("M4,13 H20 V21 H4 Z M4,13 L2,10 M20,13 L22,10 M12,2 V9.5 M9,6.5 L12,9.5 L15,6.5");

    /// <summary>Gets an open box with a cross (uninstall).</summary>
    public static Geometry Uninstall { get; } = IconGeometries.Create("M4,13 H20 V21 H4 Z M4,13 L2,10 M20,13 L22,10 M9.5,3.5 L14.5,8.5 M14.5,3.5 L9.5,8.5");

    /// <summary>Gets a toggle switch turned on.</summary>
    public static Geometry Toggle { get; } = IconGeometries.Create("M7,7 H17 A5,5 0 0 1 17,17 H7 A5,5 0 0 1 7,7 Z M17,10 A2,2 0 1 1 16.99,10 Z");

    /// <summary>Gets a toggle switch turned off.</summary>
    public static Geometry ToggleOff { get; } = IconGeometries.Create("M7,7 H17 A5,5 0 0 1 17,17 H7 A5,5 0 0 1 7,7 Z M7,10 A2,2 0 1 1 6.99,10 Z");

    /// <summary>Gets a slider with its thumb.</summary>
    public static Geometry Slider { get; } = IconGeometries.Create("M3,12 H9 M15,12 H21 M12,9 A3,3 0 1 1 11.99,9 Z");

    /// <summary>Gets a gear with a play sign (a running process).</summary>
    public static Geometry Process { get; } = IconGeometries.Create("M9.59,4.79 L10.81,4.49 L10.95,2.05 L13.05,2.05 L13.19,4.49 L14.41,4.79 L15.39,5.2 L16.47,5.85 L18.29,4.23 L19.77,5.71 L18.15,7.53 L18.8,8.61 L19.21,9.59 L19.51,10.81 L21.95,10.95 L21.95,13.05 L19.51,13.19 L19.21,14.41 L18.8,15.39 L18.15,16.47 L19.77,18.29 L18.29,19.77 L16.47,18.15 L15.39,18.8 L14.41,19.21 L13.19,19.51 L13.05,21.95 L10.95,21.95 L10.81,19.51 L9.59,19.21 L8.61,18.8 L7.53,18.15 L5.71,19.77 L4.23,18.29 L5.85,16.47 L5.2,15.39 L4.79,14.41 L4.49,13.19 L2.05,13.05 L2.05,10.95 L4.49,10.81 L4.79,9.59 L5.2,8.61 L5.85,7.53 L4.23,5.71 L5.71,4.23 L7.53,5.85 L8.61,5.2 Z M10.5,9 V15 L15,12 Z");

    /// <summary>Gets the maximize button of a title bar.</summary>
    public static Geometry WindowMaximize { get; } = IconGeometries.Create("M5,5 H19 V19 H5 Z M5,7.5 H19");

    /// <summary>Gets the minimize button of a title bar.</summary>
    public static Geometry WindowMinimize { get; } = IconGeometries.Create("M5,18 H19");

    /// <summary>Gets the restore button of a title bar.</summary>
    public static Geometry WindowRestore { get; } = IconGeometries.Create("M4,9 H15 V20 H4 Z M4,11.5 H15 M9,9 V4 H20 V15 H15 M9,6.5 H20");

    /// <summary>Gets the close button of a title bar.</summary>
    public static Geometry WindowClose { get; } = IconGeometries.Create("M7,7 L17,17 M17,7 L7,17");

    /// <summary>Gets a screen with a taskbar along the bottom.</summary>
    public static Geometry Taskbar { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M3,15 H21 M9,17.5 H9.1 M12,17.5 H12.1 M15,17.5 H15.1");

    /// <summary>Gets a window with a magnifier (command palette).</summary>
    public static Geometry CommandPalette { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M3,8 H21 M11,11 A2.5,2.5 0 1 1 10.99,11 Z M12.8,15.3 L15.5,18");

    /// <summary>Gets a box with a curved arrow (a shortcut).</summary>
    public static Geometry Shortcut { get; } = IconGeometries.Create("M4,4 H20 V20 H4 Z M9,16 V13 A3,3 0 0 1 12,10 H16 M13,7 L16,10 L13,13");

    /// <summary>Gets a log: a document with lines and a clock.</summary>
    public static Geometry Log { get; } = IconGeometries.Create("M11,21 H5 V3 H14 L18,7 V10.5 M8,8 H13 M8,12 H11 M8,16 H9 M17,12.5 A4.5,4.5 0 1 1 16.99,12.5 Z M17,15 V17 H18.5");

    /// <summary>Gets a globe with the letter A (language).</summary>
    public static Geometry Language { get; } = IconGeometries.Create("M8,2.5 A5.5,5.5 0 1 1 7.99,2.5 Z M2.5,8 H13.5 M8,2.5 C5,5.5 5,10.5 8,13.5 M8,2.5 C11,5.5 11,10.5 8,13.5 M13,21 L17,11 L21,21 M14.6,17.5 H19.4");

    /// <summary>Gets a key cap seen from above.</summary>
    public static Geometry Keycap { get; } = IconGeometries.Create("M3,3 H21 V21 H3 Z M7,7 H17 V15 H7 Z M3,3 L7,7 M21,3 L17,7 M3,21 L7,15 M21,21 L17,15");

    /// <summary>Gets the resize grip in a window corner.</summary>
    public static Geometry ResizeGrip { get; } = IconGeometries.Create("M21,8 L8,21 M21,13 L13,21 M21,18 L18,21");

    /// <summary>Gets a background service: a gear in a window.</summary>
    public static Geometry Service { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M3,8 H21 M12,11.8 A2.2,2.2 0 1 1 11.99,11.8 Z M12,10.6 L12,9.3 M14.94,12.3 L16.07,11.65 M14.94,15.7 L16.07,16.35 M12,17.4 L12,18.7 M9.06,15.7 L7.93,16.35 M9.06,12.3 L7.93,11.65");

    /// <summary>Gets a package struck through (not installed).</summary>
    public static Geometry NotInstalled { get; } = IconGeometries.Create("M12,3 L20,7.5 V16.5 L12,21 L4,16.5 V7.5 Z M4,7.5 L12,12 L20,7.5 M12,12 V21 M3,3 L21,21");

    /// <summary>Gets a server with log lines below it (log source).</summary>
    public static Geometry LogSource { get; } = IconGeometries.Create("M4,3 H20 V9 H4 Z M7.5,6 H7.6 M4,13 H20 M4,17 H16 M4,21 H11");

    /// <summary>Gets a power sign with a play triangle (start automatically).</summary>
    public static Geometry Autostart { get; } = IconGeometries.Create("M12,3 V8.5 M7,6.5 A8,8 0 1 0 17,6.5 M10,11 V18 L15.5,14.5 Z");

    /// <summary>Gets an archive box with an arrow turning back (restore a backup).</summary>
    public static Geometry RestoreBackup { get; } = IconGeometries.Create("M3,4 H21 V8 H3 Z M5,8 V20 H19 V8 M15.5,17.5 V15 A2.5,2.5 0 0 0 13,12.5 H9 M11,10.5 L9,12.5 L11,14.5");
}