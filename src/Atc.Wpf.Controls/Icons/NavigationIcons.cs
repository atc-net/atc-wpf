namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for moving around: arrows and double arrows in every direction, chevrons, home, menu, a route, a map, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class NavigationIcons
{
    /// <summary>Gets an arrow pointing left (reverse).</summary>
    public static Geometry ArrowLeft { get; } = IconGeometries.Create("M20,12 H4 M10,6 L4,12 L10,18");

    /// <summary>Gets an arrow pointing right (forward).</summary>
    public static Geometry ArrowRight { get; } = IconGeometries.Create("M4,12 H20 M14,6 L20,12 L14,18");

    /// <summary>Gets an arrow pointing up.</summary>
    public static Geometry ArrowUp { get; } = IconGeometries.Create("M12,19 V5 M6,11 L12,5 L18,11");

    /// <summary>Gets an arrow pointing down.</summary>
    public static Geometry ArrowDown { get; } = IconGeometries.Create("M12,5 V19 M6,13 L12,19 L18,13");

    /// <summary>Gets a chevron pointing down (expanded).</summary>
    public static Geometry ChevronDown { get; } = IconGeometries.Create("M6,9 L12,15 L18,9");

    /// <summary>Gets a chevron pointing right (collapsed).</summary>
    public static Geometry ChevronRight { get; } = IconGeometries.Create("M9,6 L15,12 L9,18");

    /// <summary>Gets two chevrons pointing left (a side panel shown, to be folded to the side).</summary>
    public static Geometry ChevronsLeft { get; } = IconGeometries.Create("M12,6 L6,12 L12,18 M18,6 L12,12 L18,18");

    /// <summary>Gets two chevrons pointing right (a side panel folded to the side).</summary>
    public static Geometry ChevronsRight { get; } = IconGeometries.Create("M6,6 L12,12 L6,18 M12,6 L18,12 L12,18");

    /// <summary>Gets two arrows pointing out to the corners (all expanded).</summary>
    public static Geometry ArrowsOut { get; } = IconGeometries.Create("M14,4 H20 V10 M20,4 L13,11 M10,20 H4 V14 M4,20 L11,13");

    /// <summary>Gets two arrows pointing in from the corners (all collapsed).</summary>
    public static Geometry ArrowsIn { get; } = IconGeometries.Create("M14,4 V10 H20 M14,10 L21,3 M10,20 V14 H4 M10,14 L3,21");

    /// <summary>Gets two arrows the opposite way (inverted).</summary>
    public static Geometry ArrowsOpposite { get; } = IconGeometries.Create("M4,8 H18 M15,5 L18,8 L15,11 M20,16 H6 M9,13 L6,16 L9,19");

    /// <summary>Gets one arrow (normal).</summary>
    public static Geometry ArrowSingle { get; } = IconGeometries.Create("M4,12 H18 M15,9 L18,12 L15,15");

    /// <summary>Gets a house.</summary>
    public static Geometry Home { get; } = IconGeometries.Create("M3,11 L12,4 L21,11 M5,9.5 V20 H10 V14 H14 V20 H19 V9.5");

    /// <summary>Gets three lines.</summary>
    public static Geometry Menu { get; } = IconGeometries.Create("M4,6 H20 M4,12 H20 M4,18 H20");

    /// <summary>Gets three dots.</summary>
    public static Geometry More { get; } = IconGeometries.Create("M5.5,12 A0.5,0.5 0 1 1 5.49,11.9 M12.5,12 A0.5,0.5 0 1 1 12.49,11.9 M19.5,12 A0.5,0.5 0 1 1 19.49,11.9");

    /// <summary>Gets a winding route between two points (trace).</summary>
    public static Geometry Route { get; } = IconGeometries.Create("M5,19 A2,2 0 1 1 4.99,19 Z M19,5 A2,2 0 1 1 18.99,5 Z M7,19 H14 A3,3 0 0 0 14,13 H10 A3,3 0 0 1 10,7 H17");

    /// <summary>Gets a compass.</summary>
    public static Geometry Compass { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M15.5,8.5 L13.5,13.5 L8.5,15.5 L10.5,10.5 Z");

    /// <summary>Gets a folded map.</summary>
    public static Geometry Map { get; } = IconGeometries.Create("M3,6 L9,4 L15,6 L21,4 V18 L15,20 L9,18 L3,20 Z M9,4 V18 M15,6 V20");

    /// <summary>Gets a road.</summary>
    public static Geometry Road { get; } = IconGeometries.Create("M8,3 L4,21 M16,3 L20,21 M12,4 V7 M12,10.5 V13.5 M12,17 V20");

    /// <summary>Gets a flag.</summary>
    public static Geometry Flag { get; } = IconGeometries.Create("M5,21 V4 M5,4 H17 L14.5,8 L17,12 H5");

    /// <summary>Gets an arrow pointing up and to the right.</summary>
    public static Geometry ArrowUpRight { get; } = IconGeometries.Create("M12,19 V5 M6,11 L12,5 L18,11", angleDeg: 45);

    /// <summary>Gets an arrow pointing down and to the right.</summary>
    public static Geometry ArrowDownRight { get; } = IconGeometries.Create("M12,19 V5 M6,11 L12,5 L18,11", angleDeg: 135);

    /// <summary>Gets an arrow pointing down and to the left.</summary>
    public static Geometry ArrowDownLeft { get; } = IconGeometries.Create("M12,19 V5 M6,11 L12,5 L18,11", angleDeg: 225);

    /// <summary>Gets an arrow pointing up and to the left.</summary>
    public static Geometry ArrowUpLeft { get; } = IconGeometries.Create("M12,19 V5 M6,11 L12,5 L18,11", angleDeg: 315);

    /// <summary>Gets four arrows pointing every way (move).</summary>
    public static Geometry ArrowsMove { get; } = IconGeometries.Create("M12,3 V21 M3,12 H21 M9,6 L12,3 L15,6 M9,18 L12,21 L15,18 M6,9 L3,12 L6,15 M18,9 L21,12 L18,15");

    /// <summary>Gets a chevron pointing up.</summary>
    public static Geometry ChevronUp { get; } = IconGeometries.Create("M6,15 L12,9 L18,15");

    /// <summary>Gets a chevron pointing left.</summary>
    public static Geometry ChevronLeft { get; } = IconGeometries.Create("M15,6 L9,12 L15,18");

    /// <summary>Gets a double chevron pointing up.</summary>
    public static Geometry ChevronsUp { get; } = IconGeometries.Create("M6,12 L12,6 L18,12 M6,18 L12,12 L18,18");

    /// <summary>Gets a double chevron pointing down.</summary>
    public static Geometry ChevronsDown { get; } = IconGeometries.Create("M6,12 L12,6 L18,12 M6,18 L12,12 L18,18", angleDeg: 180);

    /// <summary>Gets a double chevron pointing up and to the right.</summary>
    public static Geometry ChevronsUpRight { get; } = IconGeometries.Create("M6,12 L12,6 L18,12 M6,18 L12,12 L18,18", angleDeg: 45);

    /// <summary>Gets a double chevron pointing down and to the right.</summary>
    public static Geometry ChevronsDownRight { get; } = IconGeometries.Create("M6,12 L12,6 L18,12 M6,18 L12,12 L18,18", angleDeg: 135);

    /// <summary>Gets a double chevron pointing down and to the left.</summary>
    public static Geometry ChevronsDownLeft { get; } = IconGeometries.Create("M6,12 L12,6 L18,12 M6,18 L12,12 L18,18", angleDeg: 225);

    /// <summary>Gets a double chevron pointing up and to the left.</summary>
    public static Geometry ChevronsUpLeft { get; } = IconGeometries.Create("M6,12 L12,6 L18,12 M6,18 L12,12 L18,18", angleDeg: 315);

    /// <summary>Gets a globe (world, language).</summary>
    public static Geometry Globe { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M3,12 H21 M12,3 C8.5,6.5 8.5,17.5 12,21 M12,3 C15.5,6.5 15.5,17.5 12,21");

    /// <summary>Gets a map marker (location).</summary>
    public static Geometry MapMarker { get; } = IconGeometries.Create("M12,21 C8,16 5,12.5 5,9.5 A7,7 0 0 1 19,9.5 C19,12.5 16,16 12,21 Z M12,7 A2.5,2.5 0 1 1 11.99,7 Z");
}