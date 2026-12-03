namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for what a view shows: an eye, a grid, rulers, a crosshair, numbers, labels, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class ViewIcons
{
    /// <summary>Gets an open eye: the eye's outline and its pupil.</summary>
    public static Geometry EyeOpen { get; } = IconGeometries.Create("M2,12 C5,6.5 8.5,5 12,5 C15.5,5 19,6.5 22,12 C19,17.5 15.5,19 12,19 C8.5,19 5,17.5 2,12 Z M12,9 A3,3 0 1 1 11.99,9 Z");

    /// <summary>Gets a closed eye: the closed lid with four lashes.</summary>
    public static Geometry EyeClosed { get; } = IconGeometries.Create("M2,10 C5,15.5 8.5,17 12,17 C15.5,17 19,15.5 22,10 M4.5,14 L2.5,16.5 M9,16.6 L8.2,19.5 M15,16.6 L15.8,19.5 M19.5,14 L21.5,16.5");

    /// <summary>Gets a grid of 3 × 3.</summary>
    public static Geometry Grid { get; } = IconGeometries.Create("M4,4 H20 V20 H4 Z M9.3,4 V20 M14.7,4 V20 M4,9.3 H20 M4,14.7 H20");

    /// <summary>Gets a grid crossed out.</summary>
    public static Geometry GridOff { get; } = IconGeometries.Create("M4,4 H20 V20 H4 Z M9.3,4 V20 M14.7,4 V20 M4,9.3 H20 M4,14.7 H20 M3,3 L21,21");

    /// <summary>Gets rulers along the top and left edges.</summary>
    public static Geometry Rulers { get; } = IconGeometries.Create("M3,3 H21 M3,3 V21 M7,3 V6 M11,3 V5 M15,3 V6 M19,3 V5 M3,7 H6 M3,11 H5 M3,15 H6 M3,19 H5");

    /// <summary>Gets edge rulers crossed out.</summary>
    public static Geometry RulersOff { get; } = IconGeometries.Create("M3,3 H21 M3,3 V21 M7,3 V6 M11,3 V5 M15,3 V6 M19,3 V5 M3,7 H6 M3,11 H5 M3,15 H6 M3,19 H5 M3,3 L21,21");

    /// <summary>Gets a ruler laid at a slant.</summary>
    public static Geometry Measure { get; } = IconGeometries.Create("M3,15 L15,3 L21,9 L9,21 Z M7,11 L9,13 M10,8 L12,10 M13,5 L15,7");

    /// <summary>Gets a slanted ruler crossed out.</summary>
    public static Geometry MeasureOff { get; } = IconGeometries.Create("M3,15 L15,3 L21,9 L9,21 Z M7,11 L9,13 M10,8 L12,10 M13,5 L15,7 M3,3 L21,21");

    /// <summary>Gets a crosshair (following).</summary>
    public static Geometry Crosshair { get; } = IconGeometries.Create("M12,7 A5,5 0 1 1 11.99,7 Z M12,2 V6 M12,18 V22 M2,12 H6 M18,12 H22");

    /// <summary>Gets a crosshair crossed out.</summary>
    public static Geometry CrosshairOff { get; } = IconGeometries.Create("M12,7 A5,5 0 1 1 11.99,7 Z M12,2 V6 M12,18 V22 M2,12 H6 M18,12 H22 M3,3 L21,21");

    /// <summary>Gets a number sign.</summary>
    public static Geometry Number { get; } = IconGeometries.Create("M10,4 L8,20 M16,4 L14,20 M4.5,9 H20 M4,15 H19.5");

    /// <summary>Gets a number sign crossed out.</summary>
    public static Geometry NumberOff { get; } = IconGeometries.Create("M10,4 L8,20 M16,4 L14,20 M4.5,9 H20 M4,15 H19.5 M3,3 L21,21");

    /// <summary>Gets a name tag.</summary>
    public static Geometry Tag { get; } = IconGeometries.Create("M3,6 H14 L20,12 L14,18 H3 Z M7,12 H12");

    /// <summary>Gets a name tag crossed out.</summary>
    public static Geometry TagOff { get; } = IconGeometries.Create("M3,6 H14 L20,12 L14,18 H3 Z M7,12 H12 M3,3 L21,21");

    /// <summary>Gets an arrow down to a line.</summary>
    public static Geometry AutoScroll { get; } = IconGeometries.Create("M12,4 V16 M7,11 L12,16 L17,11 M5,20 H19");

    /// <summary>Gets an arrow down to a line, crossed out.</summary>
    public static Geometry AutoScrollOff { get; } = IconGeometries.Create("M12,4 V16 M7,11 L12,16 L17,11 M5,20 H19 M3,3 L21,21");

    /// <summary>Gets a magnet.</summary>
    public static Geometry Magnet { get; } = IconGeometries.Create("M6,4 V12 A6,6 0 0 0 18,12 V4 M10,4 V12 A2,2 0 0 0 14,12 V4 M6,7 H10 M14,7 H18");

    /// <summary>Gets a magnet crossed out.</summary>
    public static Geometry MagnetOff { get; } = IconGeometries.Create("M6,4 V12 A6,6 0 0 0 18,12 V4 M10,4 V12 A2,2 0 0 0 14,12 V4 M6,7 H10 M14,7 H18 M3,3 L21,21");
}