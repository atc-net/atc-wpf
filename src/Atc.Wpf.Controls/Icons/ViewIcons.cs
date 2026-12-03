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

    /// <summary>Gets a box split into three columns.</summary>
    public static Geometry LayoutColumns { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M9,4 V20 M15,4 V20");

    /// <summary>Gets a box split into three rows.</summary>
    public static Geometry LayoutRows { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M3,9.3 H21 M3,14.7 H21");

    /// <summary>Gets a window with a left side bar.</summary>
    public static Geometry SidebarLeft { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M9,4 V20");

    /// <summary>Gets a window with a right side bar.</summary>
    public static Geometry SidebarRight { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M15,4 V20");

    /// <summary>Gets a window with a top panel.</summary>
    public static Geometry PanelTop { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M3,9 H21");

    /// <summary>Gets a window with a bottom panel.</summary>
    public static Geometry PanelBottom { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M3,15 H21");

    /// <summary>Gets a window split into a left and a right pane.</summary>
    public static Geometry SplitHorizontal { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M12,4 V20");

    /// <summary>Gets a window split into a top and a bottom pane.</summary>
    public static Geometry SplitVertical { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M3,12 H21");

    /// <summary>Gets stacked layers.</summary>
    public static Geometry Layers { get; } = IconGeometries.Create("M12,3 L21,8 L12,13 L3,8 Z M3,12 L12,17 L21,12 M3,16 L12,21 L21,16");

    /// <summary>Gets a point between four corners (focus).</summary>
    public static Geometry Focus { get; } = IconGeometries.Create("M4,8 V4 H8 M16,4 H20 V8 M20,16 V20 H16 M8,20 H4 V16 M12,9 A3,3 0 1 1 11.99,9 Z");

    /// <summary>Gets a half-shaded circle (contrast).</summary>
    public static Geometry Contrast { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,3 V21 M12,7.5 H19 M12,12 H20.5 M12,16.5 H19");

    /// <summary>Gets tiles of different sizes (dashboard).</summary>
    public static Geometry Dashboard { get; } = IconGeometries.Create("M3,3 H10 V12 H3 Z M14,3 H21 V8 H14 Z M14,12 H21 V21 H14 Z M3,16 H10 V21 H3 Z");

    /// <summary>Gets an outline tree (tree view).</summary>
    public static Geometry Tree { get; } = IconGeometries.Create("M3,4 H9 V9 H3 Z M6,9 V18 H12 M6,13 H12 M12,6.5 H21 M15,13 H21 M15,18 H21");

    /// <summary>Gets rows with small pictures (list view).</summary>
    public static Geometry ListView { get; } = IconGeometries.Create("M3,5 H7 V9 H3 Z M3,15 H7 V19 H3 Z M10,7 H21 M10,17 H21");

    /// <summary>Gets four squares (thumbnails).</summary>
    public static Geometry Thumbnails { get; } = IconGeometries.Create("M4,4 H10 V10 H4 Z M14,4 H20 V10 H14 Z M4,14 H10 V20 H4 Z M14,14 H20 V20 H14 Z");

    /// <summary>Gets a page with an eye (preview).</summary>
    public static Geometry Preview { get; } = IconGeometries.Create("M5,3 H19 V21 H5 Z M8,12 C9.5,9.5 14.5,9.5 16,12 C14.5,14.5 9.5,14.5 8,12 Z M12,12 H12.1");

    /// <summary>Gets expand all: a tree with chevrons pointing down.</summary>
    public static Geometry ExpandAll { get; } = IconGeometries.Create("M3,3 H9 V8 H3 Z M6,8 V19 H11 M6,13.5 H11 M15,8 L18,11 L21,8 M15,14 L18,17 L21,14");

    /// <summary>Gets collapse all: a tree with chevrons pointing up.</summary>
    public static Geometry CollapseAll { get; } = IconGeometries.Create("M3,3 H9 V8 H3 Z M6,8 V19 H11 M6,13.5 H11 M15,11 L18,8 L21,11 M15,17 L18,14 L21,17");

    /// <summary>Gets document tabs: a window with an active and an inactive tab.</summary>
    public static Geometry Tabs { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M10,4 V9 H21 M16,4 V9");

    /// <summary>Gets follow the system theme: a monitor with a half-shaded circle.</summary>
    public static Geometry ThemeSystem { get; } = IconGeometries.Create("M3,3 H21 V16 H3 Z M12,16 V20 M8,20 H16 M12,6 A3.5,3.5 0 1 1 11.99,6 Z M12,6 V13 M14,7 V12");

    /// <summary>Gets an object detection box around a person, with a label line.</summary>
    public static Geometry BoundingBox { get; } = IconGeometries.Create("M5,8 H19 V21 H5 Z M5,4 H12 M12,10.5 A2,2 0 1 1 11.99,10.5 Z M8.5,21 V20 A3.5,3.5 0 0 1 15.5,20 V21");

    /// <summary>Gets an object detection box crossed out.</summary>
    public static Geometry BoundingBoxOff { get; } = IconGeometries.Create("M5,8 H19 V21 H5 Z M5,4 H12 M12,10.5 A2,2 0 1 1 11.99,10.5 Z M8.5,21 V20 A3.5,3.5 0 0 1 15.5,20 V21 M3,3 L21,21");

    /// <summary>Gets a camera wall with one view.</summary>
    public static Geometry Grid1x1 { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z");

    /// <summary>Gets a camera wall with 2 x 2 views.</summary>
    public static Geometry Grid2x2 { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M12,4 V20 M3,12 H21");

    /// <summary>Gets a camera wall with 3 x 3 views.</summary>
    public static Geometry Grid3x3 { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M9,4 V20 M15,4 V20 M3,9.33 H21 M3,14.67 H21");

    /// <summary>Gets a camera wall with 4 x 4 views.</summary>
    public static Geometry Grid4x4 { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M7.5,4 V20 M12,4 V20 M16.5,4 V20 M3,8 H21 M3,12 H21 M3,16 H21");

    /// <summary>Gets a camera wall that picks its layout automatically: a grid with a sparkle.</summary>
    public static Geometry GridAuto { get; } = IconGeometries.Create("M12,20 H3 V4 H21 V12 M12,4 V20 M3,12 H12 M17,12.5 Q17,16.5 21,16.5 Q17,16.5 17,20.5 Q17,16.5 13,16.5 Q17,16.5 17,12.5 Z");

    /// <summary>Gets actual size (1:1).</summary>
    public static Geometry ActualSize { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M6.5,10 L8,8.5 V15.5 M14.5,10 L16,8.5 V15.5 M11.5,10.5 H11.6 M11.5,14 H11.6");

    /// <summary>Gets a square with a mark in the top left corner.</summary>
    public static Geometry CornerTopLeft { get; } = IconGeometries.Create("M4,4 H20 V20 H4 Z M7.5,7.5 H11 V11 H7.5 Z");

    /// <summary>Gets a square with a mark in the top right corner.</summary>
    public static Geometry CornerTopRight { get; } = IconGeometries.Create("M4,4 H20 V20 H4 Z M7.5,7.5 H11 V11 H7.5 Z", angleDeg: 90);

    /// <summary>Gets a square with a mark in the bottom right corner.</summary>
    public static Geometry CornerBottomRight { get; } = IconGeometries.Create("M4,4 H20 V20 H4 Z M7.5,7.5 H11 V11 H7.5 Z", angleDeg: 180);

    /// <summary>Gets a square with a mark in the bottom left corner.</summary>
    public static Geometry CornerBottomLeft { get; } = IconGeometries.Create("M4,4 H20 V20 H4 Z M7.5,7.5 H11 V11 H7.5 Z", angleDeg: 270);

    /// <summary>Gets stacked layers with a plus (add a layer).</summary>
    public static Geometry LayerAdd { get; } = IconGeometries.Create("M10,3 L18,7.5 L10,12 L2,7.5 Z M2,12 L10,16.5 L14,14.25 M2,16.5 L10,21 L12,19.9 M19,14 V20 M16,17 H22");

    /// <summary>Gets stacked layers with a minus (remove a layer).</summary>
    public static Geometry LayerRemove { get; } = IconGeometries.Create("M10,3 L18,7.5 L10,12 L2,7.5 Z M2,12 L10,16.5 L14,14.25 M2,16.5 L10,21 L12,19.9 M16,17 H22");

    /// <summary>Gets stacked layers where only the top layer is solid and the others are dotted (show only this layer).</summary>
    public static Geometry LayerSolo { get; } = IconGeometries.Create("M12,3 L21,8 L12,13 L3,8 Z M3,12 H3.1 M7.5,14.5 H7.6 M12,17 H12.1 M16.5,14.5 H16.6 M21,12 H21.1 M3,16 H3.1 M7.5,18.5 H7.6 M12,21 H12.1 M16.5,18.5 H16.6 M21,16 H21.1");

    /// <summary>Gets stacked layers with a check mark (show all layers).</summary>
    public static Geometry LayersAllOn { get; } = IconGeometries.Create("M10,3 L18,7.5 L10,12 L2,7.5 Z M2,12 L10,16.5 L13,14.8 M2,16.5 L10,21 L12,19.9 M15,17 L17.5,19.5 L22,14.5");

    /// <summary>Gets an arrow pointing down onto stacked layers (move to layer).</summary>
    public static Geometry MoveToLayer { get; } = IconGeometries.Create("M12,2 V9 M9,6 L12,9 L15,6 M12,11 L20,14.5 L12,18 L4,14.5 Z M4,18.5 L12,21.5 L20,18.5");

    /// <summary>Gets window panels with a circular reset arrow (reset the layout).</summary>
    public static Geometry LayoutReset { get; } = IconGeometries.Create("M9,19 H3 V3 H19 V9 M8,3 V19 M11,16.5 A5.5,5.5 0 1 0 12.61,12.61 M12.38,9.63 V12.72 H15.47");

    /// <summary>Gets window panels with a history clock (restore a saved layout).</summary>
    public static Geometry LayoutRestore { get; } = IconGeometries.Create("M9,19 H3 V3 H19 V9 M8,3 V19 M11,16.5 A5.5,5.5 0 1 0 12.61,12.61 M12.38,9.63 V12.72 H15.47 M16.5,14 V16.5 L18.5,17.5");

    /// <summary>Gets stacked windows with a cross (close all windows).</summary>
    public static Geometry WindowsCloseAll { get; } = IconGeometries.Create("M8,6 V3 H21 V16 H18 M3,8 H16 V21 H3 Z M7,12.5 L12,17.5 M12,12.5 L7,17.5");
}