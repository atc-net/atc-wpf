namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for graphic design and layout: a pen tool, bezier curves, aligning and distributing objects, arranging layers, boolean shapes, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class DesignIcons
{
    /// <summary>Gets a vector pen tool: a pen nib.</summary>
    public static Geometry PenTool { get; } = IconGeometries.Create("M12,3 L18,12 L15,17 H9 L6,12 Z M12,3 V9.5 M12,10 A1.5,1.5 0 1 1 11.99,10 Z M9,17 V21 H15 V17");

    /// <summary>Gets a Bezier curve with its handle.</summary>
    public static Geometry Bezier { get; } = IconGeometries.Create("M4,7.5 A1.5,1.5 0 1 1 3.99,7.5 Z M20,7.5 A1.5,1.5 0 1 1 19.99,7.5 Z M5.5,9 H10 M14,9 H18.5 M10,7 H14 V11 H10 Z M3.5,20 C4.5,13 7,10 10,9.3 M14,9.3 C17,10 19.5,13 20.5,20");

    /// <summary>Gets an anchor point on a path.</summary>
    public static Geometry VectorNode { get; } = IconGeometries.Create("M9,9 H15 V15 H9 Z M3,12 H9 M15,12 H21");

    /// <summary>Gets objects aligned to the left.</summary>
    public static Geometry AlignObjectsLeft { get; } = IconGeometries.Create("M4,3 V21 M8,6 H20 V10 H8 Z M8,14 H15 V18 H8 Z");

    /// <summary>Gets objects aligned to the right.</summary>
    public static Geometry AlignObjectsRight { get; } = IconGeometries.Create("M20,3 V21 M4,6 H16 V10 H4 Z M9,14 H16 V18 H9 Z");

    /// <summary>Gets objects aligned to the top.</summary>
    public static Geometry AlignObjectsTop { get; } = IconGeometries.Create("M3,4 H21 M6,8 H10 V20 H6 Z M14,8 H18 V15 H14 Z");

    /// <summary>Gets objects aligned to the bottom.</summary>
    public static Geometry AlignObjectsBottom { get; } = IconGeometries.Create("M3,20 H21 M6,4 H10 V16 H6 Z M14,9 H18 V16 H14 Z");

    /// <summary>Gets objects centred on a vertical line.</summary>
    public static Geometry AlignObjectsCenterHorizontal { get; } = IconGeometries.Create("M12,3 V6 M12,10 V14 M12,18 V21 M5,6 H19 V10 H5 Z M8,14 H16 V18 H8 Z");

    /// <summary>Gets objects centred on a horizontal line.</summary>
    public static Geometry AlignObjectsCenterVertical { get; } = IconGeometries.Create("M3,12 H6 M10,12 H14 M18,12 H21 M6,5 H10 V19 H6 Z M14,8 H18 V16 H14 Z");

    /// <summary>Gets objects spaced evenly across.</summary>
    public static Geometry DistributeHorizontal { get; } = IconGeometries.Create("M3,4 V20 M21,4 V20 M9,7 H15 V17 H9 Z");

    /// <summary>Gets objects spaced evenly down.</summary>
    public static Geometry DistributeVertical { get; } = IconGeometries.Create("M4,3 H20 M4,21 H20 M7,9 H17 V15 H7 Z");

    /// <summary>Gets the selected object brought to the front.</summary>
    public static Geometry BringToFront { get; } = IconGeometries.Create("M9,9 H20 V20 H9 Z M9,15 H4 V4 H15 V9");

    /// <summary>Gets the selected object sent to the back.</summary>
    public static Geometry SendToBack { get; } = IconGeometries.Create("M4,4 H15 V15 H4 Z M15,9 H20 V20 H9 V15");

    /// <summary>Gets an object brought one layer forward.</summary>
    public static Geometry BringForward { get; } = IconGeometries.Create("M4,16 H20 M4,20 H20 M12,12 V3 M8.5,6.5 L12,3 L15.5,6.5");

    /// <summary>Gets an object sent one layer backward.</summary>
    public static Geometry SendBackward { get; } = IconGeometries.Create("M4,4 H20 M4,8 H20 M12,12 V21 M8.5,17.5 L12,21 L15.5,17.5");

    /// <summary>Gets an artboard: a sheet with corner guides.</summary>
    public static Geometry Artboard { get; } = IconGeometries.Create("M7,7 H17 V17 H7 Z M7,2 V4 M17,2 V4 M7,20 V22 M17,20 V22 M2,7 H4 M2,17 H4 M20,7 H22 M20,17 H22");

    /// <summary>Gets a frame: crossing guide lines.</summary>
    public static Geometry Frame { get; } = IconGeometries.Create("M3,8 V3 H8 M16,3 H21 V8 M21,16 V21 H16 M8,21 H3 V16 M10,8 V16 M14,8 V16 M8,10 H16 M8,14 H16");

    /// <summary>Gets a slice tool: a craft knife.</summary>
    public static Geometry Slice { get; } = IconGeometries.Create("M3,21 L8,16 M8,16 L18,4 C21,6 17,13 11,19 Z");

    /// <summary>Gets a gradient: solid lines fading into dots.</summary>
    public static Geometry Gradient { get; } = IconGeometries.Create("M4,4 H20 V20 H4 Z M8,4 V20 M12,4 V20 M16,7.5 H16.1 M16,12 H16.1 M16,16.5 H16.1");

    /// <summary>Gets opacity: a square, half hatched.</summary>
    public static Geometry Opacity { get; } = IconGeometries.Create("M4,4 H20 V20 H4 Z M4,20 L20,4 M12,20 L20,12");

    /// <summary>Gets a blur: a drop fading into dots.</summary>
    public static Geometry Blur { get; } = IconGeometries.Create("M12,3 C9,7 5,11 5,15 A7,7 0 0 0 12,22 M15,8 H15.1 M18,12.5 H18.1 M18.5,17 H18.6 M15,20.5 H15.1");

    /// <summary>Gets a drop shadow behind a square.</summary>
    public static Geometry Shadow { get; } = IconGeometries.Create("M4,4 H16 V16 H4 Z M16,8 H20 V20 H8 V16");

    /// <summary>Gets typography: a capital and a small a.</summary>
    public static Geometry Typography { get; } = IconGeometries.Create("M3,19 L8,5 L13,19 M5,14 H11 M17.5,13 A3,3 0 1 1 17.49,13 Z M20.5,12.5 V19");

    /// <summary>Gets colour swatches: fanned cards.</summary>
    public static Geometry Swatches { get; } = IconGeometries.Create("M3,3 H9 V18 A3,3 0 0 1 3,18 Z M6,18 H6.1 M9,8.5 L13,4.5 L19.5,11 L15.5,15 M9,21 H21 V15 H9");

    /// <summary>Gets a component: four diamonds.</summary>
    public static Geometry Component { get; } = IconGeometries.Create("M12,2 L15,5 L12,8 L9,5 Z M5,9 L8,12 L5,15 L2,12 Z M19,9 L22,12 L19,15 L16,12 Z M12,16 L15,19 L12,22 L9,19 Z");

    /// <summary>Gets a mask: a circle cut out of a square.</summary>
    public static Geometry Mask { get; } = IconGeometries.Create("M3,3 H21 V21 H3 Z M12,7 A5,5 0 1 1 11.99,7 Z");

    /// <summary>Gets a union of two shapes: one outline round both.</summary>
    public static Geometry BooleanUnion { get; } = IconGeometries.Create("M4,4 H15 V9 H20 V20 H9 V15 H4 Z");

    /// <summary>Gets one shape subtracted from another.</summary>
    public static Geometry BooleanSubtract { get; } = IconGeometries.Create("M4,4 H15 V9 H9 V15 H4 Z M15,9 L16.5,9 M18.5,9 L20,9 M20,11 L20,12.5 M20,14.5 L20,16 M20,18 L20,19.5 M18.5,20 L17,20 M15,20 L13.5,20 M11.5,20 L10,20 M9,19 L9,17.5 M9,15.5 L9,15");

    /// <summary>Gets the intersection of two shapes.</summary>
    public static Geometry BooleanIntersect { get; } = IconGeometries.Create("M9,9 H15 V15 H9 Z M9,9 L7.5,9 M5.5,9 L4,9 M4,7 L4,5.5 M4.5,4 L6,4 M8,4 L9.5,4 M11.5,4 L13,4 M15,4 L15,5.5 M15,7.5 L15,9 M15,15 L16.5,15 M18.5,15 L20,15 M20,17 L20,18.5 M19.5,20 L18,20 M16,20 L14.5,20 M12.5,20 L11,20 M9,20 L9,18.5 M9,16.5 L9,15");

    /// <summary>Gets two shapes with their overlap left out.</summary>
    public static Geometry BooleanExclude { get; } = IconGeometries.Create("M4,4 H15 V15 H4 Z M9,9 H20 V20 H9 Z");

    /// <summary>Gets a corner radius.</summary>
    public static Geometry CornerRadius { get; } = IconGeometries.Create("M4,21 V12 A8,8 0 0 1 12,4 H21 M4,4 H4.1 M8,4 H8.1");

    /// <summary>Gets scaling an object: a small square growing.</summary>
    public static Geometry Scale { get; } = IconGeometries.Create("M3,13 H11 V21 H3 Z M3,9 V3 H21 V21 H15 M13,11 L19,5 M14,5 H19 V10");

    /// <summary>Gets a prototype: two screens linked by an arrow.</summary>
    public static Geometry Prototype { get; } = IconGeometries.Create("M2,5 H8 V19 H2 Z M16,5 H22 V19 H16 Z M8,12 H15 M12.5,9.5 L15,12 L12.5,14.5");

    /// <summary>Gets a polyline with a plus at a node (add vertex).</summary>
    public static Geometry VertexAdd { get; } = IconGeometries.Create("M3,19 L8,9 L14,15 M8,7 A2,2 0 1 1 7.99,7 Z M18,3 V9 M15,6 H21");

    /// <summary>Gets a polyline with a minus at a node (remove vertex).</summary>
    public static Geometry VertexRemove { get; } = IconGeometries.Create("M3,19 L8,9 L14,15 M8,7 A2,2 0 1 1 7.99,7 Z M15,6 H21");

    /// <summary>Gets a hatched area with a border (keep-out zone).</summary>
    public static Geometry KeepOutArea { get; } = IconGeometries.Create("M3,3 H21 V21 H3 Z M3,9 L9,3 M3,15 L15,3 M3,21 L21,3 M9,21 L21,9 M15,21 L21,15");
}