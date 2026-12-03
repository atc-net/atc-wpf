namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons of touch and pointer gestures: tap, double tap, long press, swipes, pinch, drag, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class GestureIcons
{
    /// <summary>Gets a finger tapping.</summary>
    public static Geometry Tap { get; } = IconGeometries.Create("M8,15 V8.5 A1.5,1.5 0 0 1 11,8.5 V12.5 M11,12 A1.5,1.5 0 0 1 14,12 V13.5 M14,12.5 A1.5,1.5 0 0 1 17,12.5 V14 M17,13.5 A1.5,1.5 0 0 1 20,13.5 V16 A6,6 0 0 1 14,22 H12.5 A6,6 0 0 1 7.2,19 L4.8,15.4 A1.5,1.5 0 0 1 7.2,13.8 L8,15 M9.5,2.5 V4 M5.5,4.5 L6.5,5.5 M13.5,4.5 L12.5,5.5");

    /// <summary>Gets a finger tapping twice: two rings over the fingertip.</summary>
    public static Geometry DoubleTap { get; } = IconGeometries.Create("M8,15 V8.5 A1.5,1.5 0 0 1 11,8.5 V12.5 M11,12 A1.5,1.5 0 0 1 14,12 V13.5 M14,12.5 A1.5,1.5 0 0 1 17,12.5 V14 M17,13.5 A1.5,1.5 0 0 1 20,13.5 V16 A6,6 0 0 1 14,22 H12.5 A6,6 0 0 1 7.2,19 L4.8,15.4 A1.5,1.5 0 0 1 7.2,13.8 L8,15 M6.04,6.5 A4,4 0 0 1 12.96,6.5 M4.18,4.77 A6.5,6.5 0 0 1 14.82,4.77");

    /// <summary>Gets a finger touching with a ripple.</summary>
    public static Geometry Touch { get; } = IconGeometries.Create("M8,15 V8.5 A1.5,1.5 0 0 1 11,8.5 V12.5 M11,12 A1.5,1.5 0 0 1 14,12 V13.5 M14,12.5 A1.5,1.5 0 0 1 17,12.5 V14 M17,13.5 A1.5,1.5 0 0 1 20,13.5 V16 A6,6 0 0 1 14,22 H12.5 A6,6 0 0 1 7.2,19 L4.8,15.4 A1.5,1.5 0 0 1 7.2,13.8 L8,15 M5.27,6.96 A4.5,4.5 0 0 1 13.73,6.96");

    /// <summary>Gets a finger pressing and holding (a clock beside the fingertip).</summary>
    public static Geometry LongPress { get; } = IconGeometries.Create("M8,15 V8.5 A1.5,1.5 0 0 1 11,8.5 V12.5 M11,12 A1.5,1.5 0 0 1 14,12 V13.5 M14,12.5 A1.5,1.5 0 0 1 17,12.5 V14 M17,13.5 A1.5,1.5 0 0 1 20,13.5 V16 A6,6 0 0 1 14,22 H12.5 A6,6 0 0 1 7.2,19 L4.8,15.4 A1.5,1.5 0 0 1 7.2,13.8 L8,15 M17.5,2.3 A3.2,3.2 0 1 1 17.49,2.3 Z M17.5,4 V5.5 H18.8");

    /// <summary>Gets a finger swiping left.</summary>
    public static Geometry SwipeLeft { get; } = IconGeometries.Create("M8,15 V9.5 A1.5,1.5 0 0 1 11,9.5 V12.5 M11,12 A1.5,1.5 0 0 1 14,12 V13.5 M14,12.5 A1.5,1.5 0 0 1 17,12.5 V14 M17,13.5 A1.5,1.5 0 0 1 20,13.5 V16 A6,6 0 0 1 14,22 H12.5 A6,6 0 0 1 7.2,19 L4.8,15.4 A1.5,1.5 0 0 1 7.2,13.8 L8,15 M17,4 H4 M6.5,2 L4,4 L6.5,6");

    /// <summary>Gets a finger swiping right.</summary>
    public static Geometry SwipeRight { get; } = IconGeometries.Create("M8,15 V9.5 A1.5,1.5 0 0 1 11,9.5 V12.5 M11,12 A1.5,1.5 0 0 1 14,12 V13.5 M14,12.5 A1.5,1.5 0 0 1 17,12.5 V14 M17,13.5 A1.5,1.5 0 0 1 20,13.5 V16 A6,6 0 0 1 14,22 H12.5 A6,6 0 0 1 7.2,19 L4.8,15.4 A1.5,1.5 0 0 1 7.2,13.8 L8,15 M4,4 H17 M14.5,2 L17,4 L14.5,6");

    /// <summary>Gets a finger swiping up.</summary>
    public static Geometry SwipeUp { get; } = IconGeometries.Create("M9.5,15 V8.5 A1.5,1.5 0 0 1 12.5,8.5 V12.5 M12.5,12 A1.5,1.5 0 0 1 15.5,12 V13.5 M15.5,12.5 A1.5,1.5 0 0 1 18.5,12.5 V14 M18.5,13.5 A1.5,1.5 0 0 1 21.5,13.5 V16 A6,6 0 0 1 15.5,22 H14 A6,6 0 0 1 8.7,19 L6.3,15.4 A1.5,1.5 0 0 1 8.7,13.8 L9.5,15 M4,13 V3 M2,5.5 L4,3 L6,5.5");

    /// <summary>Gets a finger swiping down.</summary>
    public static Geometry SwipeDown { get; } = IconGeometries.Create("M9.5,15 V8.5 A1.5,1.5 0 0 1 12.5,8.5 V12.5 M12.5,12 A1.5,1.5 0 0 1 15.5,12 V13.5 M15.5,12.5 A1.5,1.5 0 0 1 18.5,12.5 V14 M18.5,13.5 A1.5,1.5 0 0 1 21.5,13.5 V16 A6,6 0 0 1 15.5,22 H14 A6,6 0 0 1 8.7,19 L6.3,15.4 A1.5,1.5 0 0 1 8.7,13.8 L9.5,15 M4,3 V13 M2,10.5 L4,13 L6,10.5");

    /// <summary>Gets two touch points pinching together (zoom out).</summary>
    public static Geometry Pinch { get; } = IconGeometries.Create("M5.5,16.5 A2,2 0 1 1 5.49,16.5 Z M18.5,3.5 A2,2 0 1 1 18.49,3.5 Z M8,16 L10.5,13.5 M10.5,16.5 V13.5 H7.5 M16,8 L13.5,10.5 M13.5,7.5 V10.5 H16.5");

    /// <summary>Gets two touch points spreading apart (zoom in).</summary>
    public static Geometry Spread { get; } = IconGeometries.Create("M9.5,12.5 A2,2 0 1 1 9.49,12.5 Z M14.5,7.5 A2,2 0 1 1 14.49,7.5 Z M7.5,16.5 L3.5,20.5 M3.5,16.5 V20.5 H7.5 M16.5,7.5 L20.5,3.5 M16.5,3.5 H20.5 V7.5");

    /// <summary>Gets two touch points turning around a circle (rotate).</summary>
    public static Geometry Rotate { get; } = IconGeometries.Create("M6,10 A2,2 0 1 1 5.99,10 Z M18,10 A2,2 0 1 1 17.99,10 Z M5.87,6.86 A8,8 0 0 1 17.14,5.87 M17,2.8 L17.1,6 L14,6.6 M18.13,17.14 A8,8 0 0 1 6.86,18.13 M7,21.2 L6.9,18 L10,17.4");

    /// <summary>Gets a finger scrolling up and down.</summary>
    public static Geometry Scroll { get; } = IconGeometries.Create("M9.5,15 V8.5 A1.5,1.5 0 0 1 12.5,8.5 V12.5 M12.5,12 A1.5,1.5 0 0 1 15.5,12 V13.5 M15.5,12.5 A1.5,1.5 0 0 1 18.5,12.5 V14 M18.5,13.5 A1.5,1.5 0 0 1 21.5,13.5 V16 A6,6 0 0 1 15.5,22 H14 A6,6 0 0 1 8.7,19 L6.3,15.4 A1.5,1.5 0 0 1 8.7,13.8 L9.5,15 M4,2.5 V12.5 M2,4.5 L4,2.5 L6,4.5 M2,10.5 L4,12.5 L6,10.5");

    /// <summary>Gets a finger dragging along a dotted trail.</summary>
    public static Geometry Drag { get; } = IconGeometries.Create("M8,15 V8.5 A1.5,1.5 0 0 1 11,8.5 V12.5 M11,12 A1.5,1.5 0 0 1 14,12 V13.5 M14,12.5 A1.5,1.5 0 0 1 17,12.5 V14 M17,13.5 A1.5,1.5 0 0 1 20,13.5 V16 A6,6 0 0 1 14,22 H12.5 A6,6 0 0 1 7.2,19 L4.8,15.4 A1.5,1.5 0 0 1 7.2,13.8 L8,15 M3,3 H3.1 M6,3 H6.1 M14,3 H17 V6 M17,3 L13,7");

    /// <summary>Gets an arrow pointer clicking, with rays.</summary>
    public static Geometry PointerClick { get; } = IconGeometries.Create("M9,9 V21 L12,18 L14.5,22 L16.5,21 L14,17 H18.5 Z M9,2 V4.5 M2,9 H4.5 M4,4 L5.8,5.8 M14,4 L12.2,5.8");

    /// <summary>Gets a closed hand grabbing.</summary>
    public static Geometry HandGrab { get; } = IconGeometries.Create("M6,13 V10.5 A1.5,1.5 0 0 1 9,10.5 V12 M9,11.5 V8.5 A1.5,1.5 0 0 1 12,8.5 V12 M12,11 V8.5 A1.5,1.5 0 0 1 15,8.5 V12 M15,11 V9.5 A1.5,1.5 0 0 1 18,9.5 V15 A7,7 0 0 1 11,22 H10.5 A6,6 0 0 1 5,18.5 L3.6,15 A1.5,1.5 0 0 1 6,13.5 L7,15");
}