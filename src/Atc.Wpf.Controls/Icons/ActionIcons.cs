namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for actions: add, delete, edit, save, copy, undo, search, zoom, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class ActionIcons
{
    /// <summary>Gets a plus.</summary>
    public static Geometry Plus { get; } = IconGeometries.Create("M12,5 V19 M5,12 H19");

    /// <summary>Gets a minus.</summary>
    public static Geometry Minus { get; } = IconGeometries.Create("M5,12 H19");

    /// <summary>Gets a waste bin (delete, clear).</summary>
    public static Geometry Trash { get; } = IconGeometries.Create("M4,7 H20 M9,7 V4 H15 V7 M6,7 L7,20 H17 L18,7 M10,11 V17 M14,11 V17");

    /// <summary>Gets a pencil.</summary>
    public static Geometry Edit { get; } = IconGeometries.Create("M4,20 V16 L16,4 L20,8 L8,20 Z M14,6 L18,10");

    /// <summary>Gets a pencil crossed out.</summary>
    public static Geometry EditOff { get; } = IconGeometries.Create("M4,20 V16 L16,4 L20,8 L8,20 Z M14,6 L18,10 M3,3 L21,21");

    /// <summary>Gets a floppy disk (save).</summary>
    public static Geometry Save { get; } = IconGeometries.Create("M4,4 H16 L20,8 V20 H4 Z M8,4 V9 H15 V4 M8,20 V14 H16 V20");

    /// <summary>Gets a cross.</summary>
    public static Geometry Cross { get; } = IconGeometries.Create("M6,6 L18,18 M18,6 L6,18");

    /// <summary>Gets a circular arrow.</summary>
    public static Geometry Refresh { get; } = IconGeometries.Create("M20,12 A8,8 0 1 1 17.66,6.34 M18,2 V6.5 H13.5");

    /// <summary>Gets two sheets, one over the other.</summary>
    public static Geometry Copy { get; } = IconGeometries.Create("M8,8 H20 V20 H8 Z M16,8 V4 H4 V16 H8");

    /// <summary>Gets scissors.</summary>
    public static Geometry Scissors { get; } = IconGeometries.Create("M9,18 A3,3 0 1 1 8.99,17.9 M21,18 A3,3 0 1 1 20.99,17.9 M7.9,15.6 L17,4 M16.1,15.6 L7,4");

    /// <summary>Gets a clipboard (copy).</summary>
    public static Geometry Clipboard { get; } = IconGeometries.Create("M9,4 H6 V21 H18 V4 H15 M9,2 H15 V6 H9 Z");

    /// <summary>Gets a clipboard with a tick (audit).</summary>
    public static Geometry ClipboardCheck { get; } = IconGeometries.Create("M8,5 H6 V21 H18 V5 H16 M9,3 H15 V7 H9 Z M9,14 L11,16 L15,12");

    /// <summary>Gets an arrow curving back (undo).</summary>
    public static Geometry Undo { get; } = IconGeometries.Create("M9,14 L4,9 L9,4 M4,9 H15 A5,5 0 0 1 15,19 H11");

    /// <summary>Gets an arrow curving forward (redo).</summary>
    public static Geometry Redo { get; } = IconGeometries.Create("M15,14 L20,9 L15,4 M20,9 H9 A5,5 0 0 0 9,19 H13");

    /// <summary>Gets two arrows back to a bar (undo all).</summary>
    public static Geometry UndoAll { get; } = IconGeometries.Create("M4,5 V19 M12,7 L7,12 L12,17 M19,7 L14,12 L19,17");

    /// <summary>Gets two arrows forward to a bar (redo all).</summary>
    public static Geometry RedoAll { get; } = IconGeometries.Create("M20,5 V19 M12,7 L17,12 L12,17 M5,7 L10,12 L5,17");

    /// <summary>Gets a magnifying glass.</summary>
    public static Geometry Search { get; } = IconGeometries.Create("M17,10.5 A6.5,6.5 0 1 1 16.99,10.4 M15.2,15.2 L20,20");

    /// <summary>Gets an eraser (clear).</summary>
    public static Geometry Eraser { get; } = IconGeometries.Create("M8,20 H20 M5,15 L14,6 L19,11 L11,19 H8 Z M9.5,10.5 L14.5,15.5");

    /// <summary>Gets a check mark.</summary>
    public static Geometry Check { get; } = IconGeometries.Create("M5,12 L10,17 L19,7");

    /// <summary>Gets an arrow down onto a line (download, export).</summary>
    public static Geometry Download { get; } = IconGeometries.Create("M12,4 V15 M7,10 L12,15 L17,10 M5,20 H19");

    /// <summary>Gets an arrow up to a line.</summary>
    public static Geometry Upload { get; } = IconGeometries.Create("M12,20 V9 M7,14 L12,9 L17,14 M5,4 H19");

    /// <summary>Gets an arrow out of a box.</summary>
    public static Geometry Export { get; } = IconGeometries.Create("M14,4 H4 V20 H14 M10,12 H21 M17,8 L21,12 L17,16");

    /// <summary>Gets an arrow into a box.</summary>
    public static Geometry Import { get; } = IconGeometries.Create("M10,4 H20 V20 H10 M3,12 H14 M10,8 L14,12 L10,16");

    /// <summary>Gets a printer.</summary>
    public static Geometry Printer { get; } = IconGeometries.Create("M7,9 V3 H17 V9 M7,17 H4 V9 H20 V17 H17 M7,14 H17 V21 H7 Z");

    /// <summary>Gets a magnifying glass with a plus.</summary>
    public static Geometry ZoomIn { get; } = IconGeometries.Create("M17,10.5 A6.5,6.5 0 1 1 16.99,10.4 M15.2,15.2 L20,20 M10.5,8 V13 M8,10.5 H13");

    /// <summary>Gets a magnifying glass with a minus.</summary>
    public static Geometry ZoomOut { get; } = IconGeometries.Create("M17,10.5 A6.5,6.5 0 1 1 16.99,10.4 M15.2,15.2 L20,20 M8,10.5 H13");

    /// <summary>Gets the four corners of a frame.</summary>
    public static Geometry ZoomToFit { get; } = IconGeometries.Create("M4,9 V4 H9 M15,4 H20 V9 M20,15 V20 H15 M9,20 H4 V15");

    /// <summary>Gets a gear.</summary>
    public static Geometry Gear { get; } = IconGeometries.Create("M9.59,4.79 L10.81,4.49 L10.95,2.05 L13.05,2.05 L13.19,4.49 L14.41,4.79 L15.39,5.2 L16.47,5.85 L18.29,4.23 L19.77,5.71 L18.15,7.53 L18.8,8.61 L19.21,9.59 L19.51,10.81 L21.95,10.95 L21.95,13.05 L19.51,13.19 L19.21,14.41 L18.8,15.39 L18.15,16.47 L19.77,18.29 L18.29,19.77 L16.47,18.15 L15.39,18.8 L14.41,19.21 L13.19,19.51 L13.05,21.95 L10.95,21.95 L10.81,19.51 L9.59,19.21 L8.61,18.8 L7.53,18.15 L5.71,19.77 L4.23,18.29 L5.85,16.47 L5.2,15.39 L4.79,14.41 L4.49,13.19 L2.05,13.05 L2.05,10.95 L4.49,10.81 L4.79,9.59 L5.2,8.61 L5.85,7.53 L4.23,5.71 L5.71,4.23 L7.53,5.85 L8.61,5.2 Z M15,12 A3,3 0 1 1 14.99,11.9");

    /// <summary>Gets a funnel.</summary>
    public static Geometry Filter { get; } = IconGeometries.Create("M4,5 H20 L14,12 V19 L10,17 V12 Z");

    /// <summary>Gets a funnel crossed out.</summary>
    public static Geometry FilterOff { get; } = IconGeometries.Create("M4,5 H20 L14,12 V19 L10,17 V12 Z M3,3 L21,21");

    /// <summary>Gets three linked dots (share).</summary>
    public static Geometry Share { get; } = IconGeometries.Create("M18,2.5 A2.5,2.5 0 1 1 17.99,2.5 Z M6,9.5 A2.5,2.5 0 1 1 5.99,9.5 Z M18,16.5 A2.5,2.5 0 1 1 17.99,16.5 Z M8.2,10.8 L15.8,6.2 M8.2,13.2 L15.8,17.8");

    /// <summary>Gets an up and a down arrow (sort).</summary>
    public static Geometry Sort { get; } = IconGeometries.Create("M7,4 V20 M3.5,7.5 L7,4 L10.5,7.5 M17,4 V20 M13.5,16.5 L17,20 L20.5,16.5");

    /// <summary>Gets a bulleted list.</summary>
    public static Geometry List { get; } = IconGeometries.Create("M9,6 H20 M9,12 H20 M9,18 H20 M4.5,6 H4.6 M4.5,12 H4.6 M4.5,18 H4.6");

    /// <summary>Gets three sliders (adjust, settings).</summary>
    public static Geometry Adjust { get; } = IconGeometries.Create("M4,6 H7 M11,6 H20 M9,4 A2,2 0 1 1 8.99,4 Z M4,12 H13 M17,12 H20 M15,10 A2,2 0 1 1 14.99,10 Z M4,18 H5 M9,18 H20 M7,16 A2,2 0 1 1 6.99,16 Z");

    /// <summary>Gets a paper clip (attachment).</summary>
    public static Geometry Attachment { get; } = IconGeometries.Create("M15.5,7 L8.5,14 A2,2 0 0 0 11.3,16.8 L18.3,9.8 A4,4 0 0 0 12.6,4.1 L5.6,11.1 A6,6 0 0 0 14.1,19.6 L20,13.7");

    /// <summary>Gets a bookmark.</summary>
    public static Geometry Bookmark { get; } = IconGeometries.Create("M6,3 H18 V21 L12,16 L6,21 Z");

    /// <summary>Gets an arrow turning back (reply).</summary>
    public static Geometry Reply { get; } = IconGeometries.Create("M10,5 L4,11 L10,17 M4,11 H14 A6,6 0 0 1 20,17 V19");

    /// <summary>Gets a double arrow turning back (reply to all).</summary>
    public static Geometry ReplyAll { get; } = IconGeometries.Create("M8,5 L2,11 L8,17 M13,5 L7,11 L13,17 M7,11 H15 A6,6 0 0 1 21,17 V19");

    /// <summary>Gets crop marks.</summary>
    public static Geometry Crop { get; } = IconGeometries.Create("M6,2 V18 H22 M2,6 H18 V22");

    /// <summary>Gets crossing arrows (shuffle).</summary>
    public static Geometry Shuffle { get; } = IconGeometries.Create("M3,7 H7 C12,7 12,17 17,17 H21 M3,17 H7 C9,17 10,15.5 10.8,13.6 M13.2,10.4 C14,8.5 15,7 17,7 H21 M18,4 L21,7 L18,10 M18,14 L21,17 L18,20");

    /// <summary>Gets arrows in a loop (repeat).</summary>
    public static Geometry Repeat { get; } = IconGeometries.Create("M4,11 V9 A3,3 0 0 1 7,6 H19 M16,3 L19,6 L16,9 M20,13 V15 A3,3 0 0 1 17,18 H5 M8,15 L5,18 L8,21");

    /// <summary>Gets a clock with an arrow turning back (history).</summary>
    public static Geometry History { get; } = IconGeometries.Create("M3,12 A9,9 0 1 0 5.6,5.6 M3,4 V8 H7 M12,7 V12 L15,14");
}