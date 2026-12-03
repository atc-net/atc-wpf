namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons of shapes, for drawing tools and markers: a circle, a triangle, a hexagon, a cylinder, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class ShapeIcons
{
    /// <summary>Gets a circle.</summary>
    public static Geometry Circle { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z");

    /// <summary>Gets an ellipse.</summary>
    public static Geometry Ellipse { get; } = IconGeometries.Create("M3,12 A9,6 0 1 1 21,12 A9,6 0 1 1 3,12 Z");

    /// <summary>Gets a triangle.</summary>
    public static Geometry Triangle { get; } = IconGeometries.Create("M12,3.5 L21,19.5 H3 Z");

    /// <summary>Gets a right-angled triangle.</summary>
    public static Geometry RightTriangle { get; } = IconGeometries.Create("M5,4 V20 H20 Z");

    /// <summary>Gets a pentagon.</summary>
    public static Geometry Pentagon { get; } = IconGeometries.Create("M12,3.8 L20.56,10.02 L17.29,20.08 H6.71 L3.44,10.02 Z");

    /// <summary>Gets a hexagon.</summary>
    public static Geometry Hexagon { get; } = IconGeometries.Create("M21,12 L16.5,19.79 H7.5 L3,12 L7.5,4.21 H16.5 Z");

    /// <summary>Gets an octagon.</summary>
    public static Geometry Octagon { get; } = IconGeometries.Create("M8.56,3.69 H15.44 L20.31,8.56 V15.44 L15.44,20.31 H8.56 L3.69,15.44 V8.56 Z");

    /// <summary>Gets a rhombus.</summary>
    public static Geometry Rhombus { get; } = IconGeometries.Create("M12,2.5 L20,12 L12,21.5 L4,12 Z");

    /// <summary>Gets a rectangle.</summary>
    public static Geometry Rectangle { get; } = IconGeometries.Create("M3,6 H21 V18 H3 Z");

    /// <summary>Gets a rectangle with rounded corners.</summary>
    public static Geometry RoundedRectangle { get; } = IconGeometries.Create("M6,6 H18 A3,3 0 0 1 21,9 V15 A3,3 0 0 1 18,18 H6 A3,3 0 0 1 3,15 V9 A3,3 0 0 1 6,6 Z");

    /// <summary>Gets a parallelogram.</summary>
    public static Geometry Parallelogram { get; } = IconGeometries.Create("M7,6 H21 L17,18 H3 Z");

    /// <summary>Gets a trapezoid.</summary>
    public static Geometry Trapezoid { get; } = IconGeometries.Create("M7,6 H17 L21,18 H3 Z");

    /// <summary>Gets a four-pointed star (sparkle).</summary>
    public static Geometry StarFourPoint { get; } = IconGeometries.Create("M12,3 Q13,11 21,12 Q13,13 12,21 Q11,13 3,12 Q11,11 12,3 Z");

    /// <summary>Gets a line with end handles (line tool).</summary>
    public static Geometry Line { get; } = IconGeometries.Create("M3,18 H6 V21 H3 Z M18,3 H21 V6 H18 Z M6,18 L18,6");

    /// <summary>Gets a line through several points (polyline tool).</summary>
    public static Geometry Polyline { get; } = IconGeometries.Create("M3,19 L8,9 L14,15 L21,5");

    /// <summary>Gets an arc.</summary>
    public static Geometry Arc { get; } = IconGeometries.Create("M4,17 A8,8 0 0 1 20,17");

    /// <summary>Gets a spiral.</summary>
    public static Geometry Spiral { get; } = IconGeometries.Create("M12,12 A1.75,1.75 0 0 1 15.5,12 A3.5,3.5 0 0 1 8.5,12 A5.25,5.25 0 0 1 19,12 A7,7 0 0 1 5,12");

    /// <summary>Gets a cylinder (3D).</summary>
    public static Geometry Cylinder { get; } = IconGeometries.Create("M5,6 A7,2.5 0 1 1 19,6 A7,2.5 0 1 1 5,6 Z M5,6 V18 A7,2.5 0 0 0 19,18 V6");

    /// <summary>Gets a cone (3D).</summary>
    public static Geometry Cone { get; } = IconGeometries.Create("M12,3 L19,18 M12,3 L5,18 M5,18 A7,2.5 0 1 0 19,18 A7,2.5 0 1 0 5,18 Z");

    /// <summary>Gets a pyramid (3D).</summary>
    public static Geometry Pyramid { get; } = IconGeometries.Create("M12,3 L21,17 L13,21 L3,16 Z M12,3 L13,21");

    /// <summary>Gets a sphere (3D).</summary>
    public static Geometry Sphere { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M3,12 A9,3.5 0 0 0 21,12");
}