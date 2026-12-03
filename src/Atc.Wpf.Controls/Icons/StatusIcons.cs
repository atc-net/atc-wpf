namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for states and messages: information, warning, error, help, thumbs up and down, a heart, an hourglass, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class StatusIcons
{
    /// <summary>Gets a circle with an i (information).</summary>
    public static Geometry Information { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,11 V17 M12,7.5 V7.6");

    /// <summary>Gets a circle with an i, crossed out (information hidden).</summary>
    public static Geometry InformationOff { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,11 V17 M12,7.5 V7.6 M2,2 L22,22");

    /// <summary>Gets a triangle with an exclamation mark (warning).</summary>
    public static Geometry Warning { get; } = IconGeometries.Create("M12,3 L22,20 H2 Z M12,9 V14 M12,17 V17.1");

    /// <summary>Gets a triangle with an exclamation mark, crossed out (warnings hidden).</summary>
    public static Geometry WarningOff { get; } = IconGeometries.Create("M12,3 L22,20 H2 Z M12,9 V14 M12,17 V17.1 M2,2 L22,22");

    /// <summary>Gets a circle with a cross (error).</summary>
    public static Geometry Error { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M9,9 L15,15 M15,9 L9,15");

    /// <summary>Gets a circle with a cross, crossed out (errors hidden).</summary>
    public static Geometry ErrorOff { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M9,9 L15,15 M15,9 L9,15 M2,2 L22,22");

    /// <summary>Gets an octagon with an exclamation mark (critical).</summary>
    public static Geometry Critical { get; } = IconGeometries.Create("M8,3 H16 L21,8 V16 L16,21 H8 L3,16 V8 Z M12,7.5 V13 M12,16.5 V16.6");

    /// <summary>Gets a question mark in a circle.</summary>
    public static Geometry Help { get; } = IconGeometries.Create("M21,12 A9,9 0 1 1 20.99,11.9 M9.5,9.5 A2.5,2.5 0 1 1 13,11.8 C12.4,12.1 12,12.6 12,13.5 M12,17 V17.01");

    /// <summary>Gets a bug (debug).</summary>
    public static Geometry Bug { get; } = IconGeometries.Create("M8,9 H16 V15 A4,4 0 0 1 8,15 Z M9,9 A3,3 0 0 1 15,9 M12,9 V19 M4,12 H8 M16,12 H20 M5,7 L8,9.5 M19,7 L16,9.5 M5,18 L8,15.5 M19,18 L16,15.5");

    /// <summary>Gets a shield with a tick (security).</summary>
    public static Geometry Shield { get; } = IconGeometries.Create("M12,3 L19,6 V11 C19,16 16,19.5 12,21 C8,19.5 5,16 5,11 V6 Z M9,12 L11,14 L15,10");

    /// <summary>Gets a thumb up (like, approve).</summary>
    public static Geometry ThumbsUp { get; } = IconGeometries.Create("M7,10 V20 H4 V10 Z M7,10 L11,3 A2,2 0 0 1 14,5 V9 H19 A2,2 0 0 1 21,11.3 L19.6,18.3 A2,2 0 0 1 17.6,20 H7");

    /// <summary>Gets a thumb down (dislike, reject).</summary>
    public static Geometry ThumbsDown { get; } = IconGeometries.Create("M7,10 V20 H4 V10 Z M7,10 L11,3 A2,2 0 0 1 14,5 V9 H19 A2,2 0 0 1 21,11.3 L19.6,18.3 A2,2 0 0 1 17.6,20 H7", angleDeg: 180);

    /// <summary>Gets a heart (favourite).</summary>
    public static Geometry Heart { get; } = IconGeometries.Create("M12,20 L4.5,12.5 A4.5,4.5 0 0 1 12,6.5 A4.5,4.5 0 0 1 19.5,12.5 Z");

    /// <summary>Gets a heart (filled when used for on).</summary>
    public static Geometry HeartFilled { get; } = IconGeometries.Create("M12,20 L4.5,12.5 A4.5,4.5 0 0 1 12,6.5 A4.5,4.5 0 0 1 19.5,12.5 Z");

    /// <summary>Gets an hourglass (waiting).</summary>
    public static Geometry Hourglass { get; } = IconGeometries.Create("M6,3 H18 M6,21 H18 M7,3 C7,9 12,10 12,12 C12,14 7,15 7,21 M17,3 C17,9 12,10 12,12 C12,14 17,15 17,21");

    /// <summary>Gets signal-strength bars.</summary>
    public static Geometry Signal { get; } = IconGeometries.Create("M5,20 V17 M10,20 V13 M15,20 V9 M20,20 V5");

    /// <summary>Gets a circle with a bar (blocked, not allowed).</summary>
    public static Geometry Blocked { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M5.6,5.6 L18.4,18.4");

    /// <summary>Gets a lightning bolt (power, fast).</summary>
    public static Geometry Lightning { get; } = IconGeometries.Create("M13,2 L5,13 H11 L10,22 L19,10 H13 Z");

    /// <summary>Gets a target (goal, focus).</summary>
    public static Geometry Target { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,7 A5,5 0 1 1 11.99,7 Z M12,11 A1,1 0 1 1 11.99,11 Z");

    /// <summary>Gets a tick in a circle (success).</summary>
    public static Geometry CheckCircle { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M8,12 L11,15 L16,9");

    /// <summary>Gets two ticks (read, done).</summary>
    public static Geometry CheckDouble { get; } = IconGeometries.Create("M2,12 L6,16 L14,8 M11,15 L12,16 L20,8");

    /// <summary>Gets an exclamation mark in a circle (attention).</summary>
    public static Geometry WarningCircle { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,7 V13 M12,16.5 V16.6");

    /// <summary>Gets three dots in a circle (pending).</summary>
    public static Geometry Pending { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M8,12 H8.1 M12,12 H12.1 M16,12 H16.1");

    /// <summary>Gets a half-filled circle (in progress).</summary>
    public static Geometry InProgress { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,7 A5,5 0 0 1 12,17 Z");

    /// <summary>Gets a spinner (loading).</summary>
    public static Geometry Loading { get; } = IconGeometries.Create("M12,2 V6 M12,18 V22 M4.9,4.9 L7.8,7.8 M16.2,16.2 L19.1,19.1 M2,12 H6 M18,12 H22 M4.9,19.1 L7.8,16.2 M16.2,7.8 L19.1,4.9");

    /// <summary>Gets a dot in a circle (online).</summary>
    public static Geometry Online { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,9 A3,3 0 1 1 11.99,9 Z");

    /// <summary>Gets a dashed circle (offline).</summary>
    public static Geometry Offline { get; } = IconGeometries.Create("M12,3 A9,9 0 0 1 18.4,5.6 M21,12 A9,9 0 0 1 18.4,18.4 M12,21 A9,9 0 0 1 5.6,18.4 M3,12 A9,9 0 0 1 5.6,5.6");

    /// <summary>Gets a bar in a circle (busy, do not disturb).</summary>
    public static Geometry Busy { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M7.5,10.5 H16.5 V13.5 H7.5 Z");

    /// <summary>Gets two letters Z (away, idle).</summary>
    public static Geometry Away { get; } = IconGeometries.Create("M4,5 H10 L4,12 H10 M13,12 H20 L13,20 H20");

    /// <summary>Gets a star-burst badge (new).</summary>
    public static Geometry New { get; } = IconGeometries.Create("M12.0,3.0 L13.8,5.2 L16.5,4.2 L16.9,7.1 L19.8,7.5 L18.8,10.2 L21.0,12.0 L18.8,13.8 L19.8,16.5 L16.9,16.9 L16.5,19.8 L13.8,18.8 L12.0,21.0 L10.2,18.8 L7.5,19.8 L7.1,16.9 L4.2,16.5 L5.2,13.8 L3.0,12.0 L5.2,10.2 L4.2,7.5 L7.1,7.1 L7.5,4.2 L10.2,5.2 Z");

    /// <summary>Gets a partial state: a circle half solid, half dashed.</summary>
    public static Geometry Partial { get; } = IconGeometries.Create("M12,21 A9,9 0 0 1 12,3 M13.87,3.2 A9,9 0 0 1 18.02,5.31 M20.46,8.92 A9,9 0 0 1 20.86,13.56 M19.09,17.54 A9,9 0 0 1 15.37,20.34");

    /// <summary>Gets a calendar with a clock (scheduled, coming soon).</summary>
    public static Geometry Scheduled { get; } = IconGeometries.Create("M11,20 H3 V6 H19 V10 M3,10 H19 M7,4 V8 M15,4 V8 M17,12.5 A4.5,4.5 0 1 1 16.99,12.5 Z M17,15 V17 L18.5,18");

    /// <summary>Gets a confidence level: three rising bars, two of them filled.</summary>
    public static Geometry ConfidenceLevel { get; } = IconGeometries.Create("M3,15 H7 V20 H3 Z M5,15 V20 M10,10 H14 V20 H10 Z M12,10 V20 M17,4 H21 V20 H17 Z");

    /// <summary>Gets an hourglass with a pause mark (stalled).</summary>
    public static Geometry Stalled { get; } = IconGeometries.Create("M3,3 H13 M3,21 H13 M4,3 C4,8 8,9.5 8,12 C8,14.5 4,16 4,21 M12,3 C12,8 8,9.5 8,12 C8,14.5 12,16 12,21 M17,14 V21 M21,14 V21");

    /// <summary>Gets a power symbol inside a growing progress arc (starting).</summary>
    public static Geometry Starting { get; } = IconGeometries.Create("M12,7.5 V12 M9.5,9 A4,4 0 1 0 14.5,9 M12,3 A9,9 0 1 1 3,12");

    /// <summary>Gets a power symbol inside a dashed ring (stopping).</summary>
    public static Geometry Stopping { get; } = IconGeometries.Create("M12,7.5 V12 M9.5,9 A4,4 0 1 0 14.5,9 M13.76,3.17 A9,9 0 0 1 17,4.52 M19.48,7 A9,9 0 0 1 20.83,10.24 M20.83,13.76 A9,9 0 0 1 19.48,17 M17,19.48 A9,9 0 0 1 13.76,20.83 M10.24,20.83 A9,9 0 0 1 7,19.48 M4.52,17 A9,9 0 0 1 3.17,13.76 M3.17,10.24 A9,9 0 0 1 4.52,7 M7,4.52 A9,9 0 0 1 10.24,3.17");
}