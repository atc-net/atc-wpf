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

    /// <summary>Gets an arrow pointing up to a bar (to the top).</summary>
    public static Geometry ArrowToTop { get; } = IconGeometries.Create("M5,4 H19 M12,20 V8 M7,13 L12,8 L17,13");

    /// <summary>Gets an arrow pointing right to a bar (to the end).</summary>
    public static Geometry ArrowToRight { get; } = IconGeometries.Create("M5,4 H19 M12,20 V8 M7,13 L12,8 L17,13", angleDeg: 90);

    /// <summary>Gets an arrow pointing down to a bar (to the bottom).</summary>
    public static Geometry ArrowToBottom { get; } = IconGeometries.Create("M5,4 H19 M12,20 V8 M7,13 L12,8 L17,13", angleDeg: 180);

    /// <summary>Gets an arrow pointing left to a bar (to the start).</summary>
    public static Geometry ArrowToLeft { get; } = IconGeometries.Create("M5,4 H19 M12,20 V8 M7,13 L12,8 L17,13", angleDeg: 270);

    /// <summary>Gets an arrow pointing up in a circle.</summary>
    public static Geometry ArrowCircleUp { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,16.5 V7.5 M8,11.5 L12,7.5 L16,11.5");

    /// <summary>Gets an arrow pointing right in a circle.</summary>
    public static Geometry ArrowCircleRight { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,16.5 V7.5 M8,11.5 L12,7.5 L16,11.5", angleDeg: 90);

    /// <summary>Gets an arrow pointing down in a circle.</summary>
    public static Geometry ArrowCircleDown { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,16.5 V7.5 M8,11.5 L12,7.5 L16,11.5", angleDeg: 180);

    /// <summary>Gets an arrow pointing left in a circle.</summary>
    public static Geometry ArrowCircleLeft { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,16.5 V7.5 M8,11.5 L12,7.5 L16,11.5", angleDeg: 270);

    /// <summary>Gets an arrow going up and turning right.</summary>
    public static Geometry ArrowCornerUpRight { get; } = IconGeometries.Create("M6,20 V12 A4,4 0 0 1 10,8 H19 M15,4 L19,8 L15,12");

    /// <summary>Gets an arrow going up and turning left.</summary>
    public static Geometry ArrowCornerUpLeft { get; } = IconGeometries.Create("M18,20 V12 A4,4 0 0 0 14,8 H5 M9,4 L5,8 L9,12");

    /// <summary>Gets an arrow going down and turning right.</summary>
    public static Geometry ArrowCornerDownRight { get; } = IconGeometries.Create("M6,4 V12 A4,4 0 0 0 10,16 H19 M15,12 L19,16 L15,20");

    /// <summary>Gets an arrow going down and turning left.</summary>
    public static Geometry ArrowCornerDownLeft { get; } = IconGeometries.Create("M18,4 V12 A4,4 0 0 1 14,16 H5 M9,12 L5,16 L9,20");

    /// <summary>Gets an arrow making a U-turn to the left.</summary>
    public static Geometry ArrowUTurnLeft { get; } = IconGeometries.Create("M16,20 V10 A4,4 0 0 0 8,10 V17 M4.5,13.5 L8,17 L11.5,13.5");

    /// <summary>Gets an arrow making a U-turn to the right.</summary>
    public static Geometry ArrowUTurnRight { get; } = IconGeometries.Create("M8,20 V10 A4,4 0 0 1 16,10 V17 M12.5,13.5 L16,17 L19.5,13.5");

    /// <summary>Gets an arrow pointing both up and down.</summary>
    public static Geometry ArrowsUpDown { get; } = IconGeometries.Create("M12,3 V21 M8,7 L12,3 L16,7 M8,17 L12,21 L16,17");

    /// <summary>Gets an arrow pointing both left and right.</summary>
    public static Geometry ArrowsLeftRight { get; } = IconGeometries.Create("M12,3 V21 M8,7 L12,3 L16,7 M8,17 L12,21 L16,17", angleDeg: 90);

    /// <summary>Gets an arrow pointing both up-right and down-left.</summary>
    public static Geometry ArrowsDiagonal { get; } = IconGeometries.Create("M12,3 V21 M8,7 L12,3 L16,7 M8,17 L12,21 L16,17", angleDeg: 45);

    /// <summary>Gets an arrow pointing both down-right and up-left.</summary>
    public static Geometry ArrowsDiagonalBack { get; } = IconGeometries.Create("M12,3 V21 M8,7 L12,3 L16,7 M8,17 L12,21 L16,17", angleDeg: 135);

    /// <summary>Gets a small triangle pointing up.</summary>
    public static Geometry CaretUp { get; } = IconGeometries.Create("M5.5,15.75 L12,8.25 L18.5,15.75 Z");

    /// <summary>Gets a small triangle pointing right.</summary>
    public static Geometry CaretRight { get; } = IconGeometries.Create("M5.5,15.75 L12,8.25 L18.5,15.75 Z", angleDeg: 90);

    /// <summary>Gets a small triangle pointing down.</summary>
    public static Geometry CaretDown { get; } = IconGeometries.Create("M5.5,15.75 L12,8.25 L18.5,15.75 Z", angleDeg: 180);

    /// <summary>Gets a small triangle pointing left.</summary>
    public static Geometry CaretLeft { get; } = IconGeometries.Create("M5.5,15.75 L12,8.25 L18.5,15.75 Z", angleDeg: 270);

    /// <summary>Gets three dots in a column (more, vertical).</summary>
    public static Geometry MenuVertical { get; } = IconGeometries.Create("M5.5,12 A0.5,0.5 0 1 1 5.49,11.9 M12.5,12 A0.5,0.5 0 1 1 12.49,11.9 M19.5,12 A0.5,0.5 0 1 1 19.49,11.9", angleDeg: 90);

    /// <summary>Gets nine dots in a grid (app launcher).</summary>
    public static Geometry MenuGrid { get; } = IconGeometries.Create("M5.5,5 A0.5,0.5 0 1 1 5.49,4.9 M12.5,5 A0.5,0.5 0 1 1 12.49,4.9 M19.5,5 A0.5,0.5 0 1 1 19.49,4.9 M5.5,12 A0.5,0.5 0 1 1 5.49,11.9 M12.5,12 A0.5,0.5 0 1 1 12.49,11.9 M19.5,12 A0.5,0.5 0 1 1 19.49,11.9 M5.5,19 A0.5,0.5 0 1 1 5.49,18.9 M12.5,19 A0.5,0.5 0 1 1 12.49,18.9 M19.5,19 A0.5,0.5 0 1 1 19.49,18.9");

    /// <summary>Gets a trail of steps (breadcrumb).</summary>
    public static Geometry Breadcrumb { get; } = IconGeometries.Create("M3,7 H8 L11,12 L8,17 H3 L6,12 Z M13,7 H18 L21,12 L18,17 H13 L16,12 Z");

    /// <summary>Gets a chevron pointing left to a bar (first page).</summary>
    public static Geometry FirstPage { get; } = IconGeometries.Create("M7,6 V18 M17,6 L11,12 L17,18");

    /// <summary>Gets a chevron pointing right to a bar (last page).</summary>
    public static Geometry LastPage { get; } = IconGeometries.Create("M7,6 V18 M17,6 L11,12 L17,18", angleDeg: 180);

    /// <summary>Gets a row of page dots with the current page marked.</summary>
    public static Geometry Pagination { get; } = IconGeometries.Create("M4,11 A1,1 0 1 1 3.99,11 Z M20,11 A1,1 0 1 1 19.99,11 Z M9.5,12 H14.5");

    /// <summary>Gets a signpost with two signs.</summary>
    public static Geometry Signpost { get; } = IconGeometries.Create("M12,3 V5 M12,10 V12 M12,17 V21 M8,21 H16 M5,5 H17 L19.5,7.5 L17,10 H5 Z M19,12 H7 L4.5,14.5 L7,17 H19 Z");

    /// <summary>Gets a path through three stops (waypoints).</summary>
    public static Geometry Waypoints { get; } = IconGeometries.Create("M5,19 A2,2 0 1 1 4.99,19 Z M12,12 A2,2 0 1 1 11.99,12 Z M19,5 A2,2 0 1 1 18.99,5 Z M6.4,15.6 L10.6,13.4 M13.4,10.6 L17.6,8.4");

    /// <summary>Gets a diamond road sign with a turn arrow (directions).</summary>
    public static Geometry Directions { get; } = IconGeometries.Create("M12,2.5 L21.5,12 L12,21.5 L2.5,12 Z M9,16 V13 A2,2 0 0 1 11,11 H15.5 M13,8.5 L15.5,11 L13,13.5");

    /// <summary>Gets a navigation arrow (heading).</summary>
    public static Geometry NavigationArrow { get; } = IconGeometries.Create("M12,3 L19,20 L12,16 L5,20 Z", angleDeg: 45);

    /// <summary>Gets a map marker with a plus (add a location).</summary>
    public static Geometry MapMarkerAdd { get; } = IconGeometries.Create("M12,21 C8,16 5,12.5 5,9.5 A7,7 0 0 1 19,9.5 C19,12.5 16,16 12,21 Z M12,6.5 V12.5 M9,9.5 H15");

    /// <summary>Gets a map marker with a minus (remove a location).</summary>
    public static Geometry MapMarkerRemove { get; } = IconGeometries.Create("M12,21 C8,16 5,12.5 5,9.5 A7,7 0 0 1 19,9.5 C19,12.5 16,16 12,21 Z M9,9.5 H15");

    /// <summary>Gets a map marker struck through (location off).</summary>
    public static Geometry MapMarkerOff { get; } = IconGeometries.Create("M12,21 C8,16 5,12.5 5,9.5 A7,7 0 0 1 19,9.5 C19,12.5 16,16 12,21 Z M12,7 A2.5,2.5 0 1 1 11.99,7 Z M3,3 L21,21");

    /// <summary>Gets a ring with a dot in the middle (current location).</summary>
    public static Geometry Pinpoint { get; } = IconGeometries.Create("M12,4 A8,8 0 1 1 11.99,4 Z M12,9.5 A2.5,2.5 0 1 1 11.99,9.5 Z");

    /// <summary>Gets two map markers joined by a dashed line (distance).</summary>
    public static Geometry Distance { get; } = IconGeometries.Create("M6,12 C4.5,10 3,8.5 3,6.5 A3,3 0 0 1 9,6.5 C9,8.5 7.5,10 6,12 Z M18,12 C16.5,10 15,8.5 15,6.5 A3,3 0 0 1 21,6.5 C21,8.5 19.5,10 18,12 Z M6,16 V20 M18,16 V20 M6,18 H8 M11,18 H13 M16,18 H18");

    /// <summary>Gets a mountain profile with an up arrow (elevation).</summary>
    public static Geometry Elevation { get; } = IconGeometries.Create("M3,20 L9,11 L12,15 L15,10 L21,20 Z M18,3 V8 M16,5 L18,3 L20,5");
}