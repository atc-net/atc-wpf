namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons of tools: a screwdriver, a saw, a shovel, a ladder, pens, brushes, rulers, a drill, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class ToolIcons
{
    /// <summary>Gets a screwdriver.</summary>
    public static Geometry Screwdriver { get; } = IconGeometries.Create("M9.5,2.5 H14.5 V10.5 H9.5 Z M11,10.5 V13 H13 V10.5 M12,13 V21", angleDeg: 45);

    /// <summary>Gets a hand saw.</summary>
    public static Geometry Saw { get; } = IconGeometries.Create("M15,6 L3,12 V15 L4.5,17 L6,15 L7.5,17 L9,15 L10.5,17 L12,15 L13.5,17 L15,15 Z M15,5 H20 A1,1 0 0 1 21,6 V16 A1,1 0 0 1 20,17 H15 M17.5,8.5 V13.5");

    /// <summary>Gets an axe.</summary>
    public static Geometry Axe { get; } = IconGeometries.Create("M12,3 V22 M12,5 L6,3 C3.5,6 3.5,11 6,14 L12,11", angleDeg: 315);

    /// <summary>Gets a pickaxe.</summary>
    public static Geometry Pickaxe { get; } = IconGeometries.Create("M3,8 Q12,1 21,8 M12,4.5 V21", angleDeg: 45);

    /// <summary>Gets a shovel.</summary>
    public static Geometry Shovel { get; } = IconGeometries.Create("M10,2.5 H14 M12,2.5 V12 M8,12 H16 V17 L12,21 L8,17 Z", angleDeg: 45);

    /// <summary>Gets a garden rake.</summary>
    public static Geometry Rake { get; } = IconGeometries.Create("M12,2 V14 M5,14 H19 M5,14 V19 M9.67,14 V19 M14.33,14 V19 M19,14 V19");

    /// <summary>Gets a toolbox.</summary>
    public static Geometry Toolbox { get; } = IconGeometries.Create("M3,10 H21 V20 H3 Z M9,10 V6 H15 V10 M3,14 H9 M15,14 H21 M9,13 H15 V16 H9 Z");

    /// <summary>Gets a bolt (screw with a hexagonal head).</summary>
    public static Geometry Bolt { get; } = IconGeometries.Create("M7,3 H17 V7 H7 Z M9.5,7 V21 H14.5 V7 M9.5,11 L14.5,10 M9.5,14.5 L14.5,13.5 M9.5,18 L14.5,17");

    /// <summary>Gets a hexagonal nut.</summary>
    public static Geometry Nut { get; } = IconGeometries.Create("M12,3 L19.79,7.5 V16.5 L12,21 L4.21,16.5 V7.5 Z M12,8.5 A3.5,3.5 0 1 1 11.99,8.5 Z");

    /// <summary>Gets a trowel.</summary>
    public static Geometry Trowel { get; } = IconGeometries.Create("M12,2 L18,9 L12,15 L6,9 Z M12,15 V17 M10.5,17 H13.5 V22 H10.5 Z", angleDeg: 45);

    /// <summary>Gets a ladder.</summary>
    public static Geometry Ladder { get; } = IconGeometries.Create("M7,2 V22 M17,2 V22 M7,6 H17 M7,10 H17 M7,14 H17 M7,18 H17");

    /// <summary>Gets a bucket with a handle.</summary>
    public static Geometry Bucket { get; } = IconGeometries.Create("M4,9 H20 L18,21 H6 Z M5,9 A7,6 0 0 1 19,9");

    /// <summary>Gets a fountain pen nib.</summary>
    public static Geometry Pen { get; } = IconGeometries.Create("M9,3 H15 V8 L18,13 L12,21 L6,13 L9,8 Z M12,21 V15 M12,12 H12.1");

    /// <summary>Gets a marker pen.</summary>
    public static Geometry Marker { get; } = IconGeometries.Create("M9,2 H15 V14 H9 Z M9,14 L10,18 H14 L15,14 M11,18 V21 H13 V18", angleDeg: 45);

    /// <summary>Gets a highlighter with a chisel tip.</summary>
    public static Geometry Highlighter { get; } = IconGeometries.Create("M8,2 H16 V12 H8 Z M9,12 L10,16 H14 L15,12 M10,16 V20 L14,18 V16", angleDeg: 45);

    /// <summary>Gets a paintbrush.</summary>
    public static Geometry Paintbrush { get; } = IconGeometries.Create("M12,2 V10 M8.5,10 H15.5 V13 H8.5 Z M8.5,13 H15.5 V16 C15.5,19 13,20 12,22 C11,20 8.5,19 8.5,16 Z", angleDeg: 45);

    /// <summary>Gets a paint roller.</summary>
    public static Geometry PaintRoller { get; } = IconGeometries.Create("M4,3 H18 V8 H4 Z M18,5.5 H21 V11 H12 V15 M10.5,15 H13.5 V21 H10.5 Z");

    /// <summary>Gets a paint bucket pouring.</summary>
    public static Geometry PaintBucket { get; } = IconGeometries.Create("M11,4 L19,12 L12,19 L4,12 Z M4,12 H19 M6,3 L10,7 M20,15 C18.5,17.5 18.5,19.5 20,19.5 C21.5,19.5 21.5,17.5 20,15 Z");

    /// <summary>Gets a pipette (eyedropper).</summary>
    public static Geometry Pipette { get; } = IconGeometries.Create("M10,7 V4 A2,2 0 0 1 14,4 V7 M8,7 H16 M10,7 V16 L12,20 L14,16 V7", angleDeg: 45);

    /// <summary>Gets a straight ruler.</summary>
    public static Geometry Ruler { get; } = IconGeometries.Create("M2,8 H22 V16 H2 Z M6,8 V11 M10,8 V12 M14,8 V11 M18,8 V12");

    /// <summary>Gets a set square (triangle ruler).</summary>
    public static Geometry SetSquare { get; } = IconGeometries.Create("M4,3 V20 H21 Z M8,11 V16 H13 Z");

    /// <summary>Gets a protractor.</summary>
    public static Geometry Protractor { get; } = IconGeometries.Create("M2,18 A10,10 0 0 1 22,18 Z M8,18 A4,4 0 0 1 16,18 M12,8 V10 M5,11 L6.5,12.5 M19,11 L17.5,12.5");

    /// <summary>Gets a drawing compass.</summary>
    public static Geometry DrawingCompass { get; } = IconGeometries.Create("M12,2 V5 M12,5 A2,2 0 1 1 11.99,5 Z M10.8,8.6 L6,21 M13.2,8.6 L18,21 M7,17 Q12,19 17,17");

    /// <summary>Gets a spirit level.</summary>
    public static Geometry Level { get; } = IconGeometries.Create("M2,8 H22 V16 H2 Z M9,8 V16 M15,8 V16 M12,12 H12.1");

    /// <summary>Gets a tape measure.</summary>
    public static Geometry TapeMeasure { get; } = IconGeometries.Create("M4,6 H14 A2,2 0 0 1 16,8 V18 H6 A2,2 0 0 1 4,16 Z M10,9.5 A2.5,2.5 0 1 1 9.99,9.5 Z M16,18 H22 V16");

    /// <summary>Gets a power drill.</summary>
    public static Geometry Drill { get; } = IconGeometries.Create("M3,5 H15 V12 H3 Z M15,7 H18 V10 H15 M18,8.5 H22 M7,12 V20 H12 V12");

    /// <summary>Gets a stapler.</summary>
    public static Geometry Stapler { get; } = IconGeometries.Create("M3,13 L19,9 A2,2 0 0 1 21,11 V12.5 L3,16 Z M4,16 V19 M3,19 H21");

    /// <summary>Gets a sewing needle with thread.</summary>
    public static Geometry Needle { get; } = IconGeometries.Create("M12,22 L10.5,8 V4 A1.5,1.5 0 0 1 13.5,4 V8 Z M12,4 C18,1 21,8 16,11 C12,13 14,17 18,17", angleDeg: 45);

    /// <summary>Gets a brick wall.</summary>
    public static Geometry BrickWall { get; } = IconGeometries.Create("M3,4 H21 V19 H3 Z M3,9 H21 M3,14 H21 M9,4 V9 M15,4 V9 M6,9 V14 M12,9 V14 M18,9 V14 M9,14 V19 M15,14 V19");
}