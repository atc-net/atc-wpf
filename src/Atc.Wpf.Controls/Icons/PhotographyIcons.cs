namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for photography: an aperture, focus, a flash, a lens, a tripod, a film roll, a viewfinder, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class PhotographyIcons
{
    /// <summary>Gets a camera aperture (iris).</summary>
    public static Geometry Aperture { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,7.5 L20.97,12.68 M15.9,9.75 L15.9,20.11 M15.9,14.25 L6.92,19.43 M12,16.5 L3.03,11.32 M8.1,14.25 L8.1,3.89 M8.1,9.75 L17.08,4.57");

    /// <summary>Gets a camera flash turned off.</summary>
    public static Geometry FlashOff { get; } = IconGeometries.Create("M13,2 L5,13 H11 L10,22 L19,10 H13 Z M3,3 L21,21");

    /// <summary>Gets exposure compensation (plus and minus).</summary>
    public static Geometry Exposure { get; } = IconGeometries.Create("M3,3 H21 V21 H3 Z M21,3 L3,21 M6,8 H10 M8,6 V10 M14,16 H18");

    /// <summary>Gets a camera lens seen from the front.</summary>
    public static Geometry Lens { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,7 A5,5 0 1 1 11.99,7 Z M9.5,11 A2.5,2.5 0 0 1 11,9.5");

    /// <summary>Gets a camera on a tripod.</summary>
    public static Geometry Tripod { get; } = IconGeometries.Create("M7,3 H17 V8 H7 Z M12,8 V12 M12,12 L5,21 M12,12 L19,21 M12,12 V21");

    /// <summary>Gets a roll of film.</summary>
    public static Geometry FilmRoll { get; } = IconGeometries.Create("M3,6 H13 V21 H3 Z M6,6 V3 H10 V6 M13,9 H20 L21,11 V18 H13 M16.5,12 V15");

    /// <summary>Gets a self-timer.</summary>
    public static Geometry SelfTimer { get; } = IconGeometries.Create("M12,4 A8,8 0 0 1 12,20 M12,8 V12 L15,14 M8,5.07 L8.5,5.9 M5.07,8 L5.9,8.5 M4,12 H5 M5.07,16 L5.9,15.5 M8,18.93 L8.5,18.1");

    /// <summary>Gets a panorama (wide curved photo).</summary>
    public static Geometry Panorama { get; } = IconGeometries.Create("M2,6 C8,8 16,8 22,6 V18 C16,16 8,16 2,18 Z M5,15 L9,11 L12,14 L15,11 L19,15");

    /// <summary>Gets a portrait scene mode (person in a viewfinder).</summary>
    public static Geometry Portrait { get; } = IconGeometries.Create("M3,7 V3 H7 M17,3 H21 V7 M21,17 V21 H17 M7,21 H3 V17 M12,7 A2.5,2.5 0 1 1 11.99,7 Z M7.5,17 A4.5,4.5 0 0 1 16.5,17");

    /// <summary>Gets a landscape scene mode (mountains in a viewfinder).</summary>
    public static Geometry Landscape { get; } = IconGeometries.Create("M3,7 V3 H7 M17,3 H21 V7 M21,17 V21 H17 M7,21 H3 V17 M6,16 L10,10 L13,14 L15,12 L18,16 Z");

    /// <summary>Gets a macro scene mode (flower in a viewfinder).</summary>
    public static Geometry Macro { get; } = IconGeometries.Create("M3,7 V3 H7 M17,3 H21 V7 M21,17 V21 H17 M7,21 H3 V17 M12,17 V13 M9,7 V10 A3,3 0 0 0 15,10 V7 L13.5,8.5 L12,7 L10.5,8.5 Z M12,15.5 C13,14 14.5,13.5 16,14");

    /// <summary>Gets a night scene mode (moon in a viewfinder).</summary>
    public static Geometry NightMode { get; } = IconGeometries.Create("M3,7 V3 H7 M17,3 H21 V7 M21,17 V21 H17 M7,21 H3 V17 M14,7.5 A5,5 0 1 0 17,14 A4,4 0 0 1 14,7.5 Z");

    /// <summary>Gets burst mode (a series of frames).</summary>
    public static Geometry Burst { get; } = IconGeometries.Create("M10,5 H21 V19 H10 Z M6.5,7 V17 M3,9 V15");

    /// <summary>Gets switching between the front and rear camera.</summary>
    public static Geometry CameraSwitch { get; } = IconGeometries.Create("M3,8 H7 L9,5 H15 L17,8 H21 V19 H3 Z M8.5,13 A3.5,3.5 0 0 1 14.9,11 M15.5,13.5 A3.5,3.5 0 0 1 9.1,15.5 M13,10.5 L15,11 L15.4,9 M11,16 L9,15.5 L8.6,17.5");

    /// <summary>Gets a quadcopter drone.</summary>
    public static Geometry Drone { get; } = IconGeometries.Create("M10,10 H14 V14 H10 Z M10,10 L8,8 M14,10 L16,8 M10,14 L8,16 M14,14 L16,16 M6,3 A3,3 0 1 1 5.99,3 Z M18,3 A3,3 0 1 1 17.99,3 Z M6,15 A3,3 0 1 1 5.99,15 Z M18,15 A3,3 0 1 1 17.99,15 Z");

    /// <summary>Gets an instant photo.</summary>
    public static Geometry Polaroid { get; } = IconGeometries.Create("M4,2 H20 V22 H4 Z M7,5 H17 V15 H7 Z");

    /// <summary>Gets a classic camera with a top dial.</summary>
    public static Geometry CameraRetro { get; } = IconGeometries.Create("M2,8 H22 V20 H2 Z M4,8 V5 H8 V8 M15,8 V5 H20 V8 M2,11 H7 M17,11 H22 M12,10 A4,4 0 1 1 11.99,10 Z");

    /// <summary>Gets a studio light (softbox on a stand).</summary>
    public static Geometry StudioLight { get; } = IconGeometries.Create("M3,3 H21 L17,10 H7 Z M12,10 V21 M7,21 L12,17 L17,21");

    /// <summary>Gets a picture frame hanging on a wall.</summary>
    public static Geometry PhotoFrame { get; } = IconGeometries.Create("M4,8 H20 V21 H4 Z M7.5,11 H16.5 V18 H7.5 Z M8,8 L12,3 L16,8");

    /// <summary>Gets a vignette effect.</summary>
    public static Geometry Vignette { get; } = IconGeometries.Create("M2,4 H22 V20 H2 Z M12,7 A7,5 0 1 1 11.99,7 Z");

    /// <summary>Gets spot metering.</summary>
    public static Geometry MeteringSpot { get; } = IconGeometries.Create("M2,4 H22 V20 H2 Z M12,11 A1,1 0 1 1 11.99,11 Z");

    /// <summary>Gets centre-weighted metering.</summary>
    public static Geometry MeteringCenter { get; } = IconGeometries.Create("M2,4 H22 V20 H2 Z M12,8 A4,4 0 1 1 11.99,8 Z M12,11 A1,1 0 1 1 11.99,11 Z");

    /// <summary>Gets a slideshow (frame with a play button).</summary>
    public static Geometry Slideshow { get; } = IconGeometries.Create("M2,4 H22 V18 H2 Z M10,8 L15,11 L10,14 Z M7,21 H17");

    /// <summary>Gets a stack of photos.</summary>
    public static Geometry PhotoStack { get; } = IconGeometries.Create("M3,9 H21 V21 H3 Z M5.5,5.5 H18.5 M8,2 H16 M3,18 L8,13 L12,17 L15,14 L21,20");

    /// <summary>Gets a live photo: a dot inside a ring and a dashed ring.</summary>
    public static Geometry LivePhoto { get; } = IconGeometries.Create("M12,10 A2,2 0 1 1 11.99,10 Z M12,6.5 A5.5,5.5 0 1 1 11.99,6.5 Z M12,2.8 A9.2,9.2 0 0 1 13.91,3 M16.6,4.03 A9.2,9.2 0 0 1 18.16,5.16 M19.97,7.4 A9.2,9.2 0 0 1 20.75,9.16 M21.2,12 A9.2,9.2 0 0 1 21,13.91 M19.97,16.6 A9.2,9.2 0 0 1 18.84,18.16 M16.6,19.97 A9.2,9.2 0 0 1 14.84,20.75 M12,21.2 A9.2,9.2 0 0 1 10.09,21 M7.4,19.97 A9.2,9.2 0 0 1 5.84,18.84 M4.03,16.6 A9.2,9.2 0 0 1 3.25,14.84 M2.8,12 A9.2,9.2 0 0 1 3,10.09 M4.03,7.4 A9.2,9.2 0 0 1 5.16,5.84 M7.4,4.03 A9.2,9.2 0 0 1 9.16,3.25");

    /// <summary>Gets a stopwatch with a play triangle (time-lapse).</summary>
    public static Geometry Timelapse { get; } = IconGeometries.Create("M12,6 A7.5,7.5 0 1 1 11.99,6 Z M10,2.5 H14 M12,2.5 V6 M10.5,10.5 L15,13.5 L10.5,16.5 Z");

    /// <summary>Gets a half-shaded sun (brightness).</summary>
    public static Geometry Brightness { get; } = IconGeometries.Create("M12,7 A5,5 0 1 1 11.99,7 Z M12,7 V17 M14.5,8 V16 M20,12 H20.1 M17.66,17.66 H17.76 M12,20 H12.1 M6.34,17.66 H6.44 M4,12 H4.1 M6.34,6.34 H6.44 M12,4 H12.1 M17.66,6.34 H17.76");
}