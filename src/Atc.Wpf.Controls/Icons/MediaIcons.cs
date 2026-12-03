namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for media: play, pause, stop, record, sound, a camera, a picture, film, music, a microphone, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class MediaIcons
{
    /// <summary>Gets a play triangle.</summary>
    public static Geometry Play { get; } = IconGeometries.Create("M8,5 V19 L19,12 Z");

    /// <summary>Gets two pause bars.</summary>
    public static Geometry Pause { get; } = IconGeometries.Create("M8,5 V19 M16,5 V19");

    /// <summary>Gets a square.</summary>
    public static Geometry Stop { get; } = IconGeometries.Create("M6,6 H18 V18 H6 Z");

    /// <summary>Gets a round dot (filled when used for recording).</summary>
    public static Geometry Record { get; } = IconGeometries.Create("M12,5 A7,7 0 1 1 11.99,5 Z");

    /// <summary>Gets a round dot outline.</summary>
    public static Geometry RecordOff { get; } = IconGeometries.Create("M12,5 A7,7 0 1 1 11.99,5 Z");

    /// <summary>Gets a speaker with two sound waves.</summary>
    public static Geometry SoundOn { get; } = IconGeometries.Create("M4,9 H8 L13,5 V19 L8,15 H4 Z M16,9 A4,4 0 0 1 16,15 M18.5,6.5 A7.5,7.5 0 0 1 18.5,17.5");

    /// <summary>Gets a speaker with a cross (muted).</summary>
    public static Geometry SoundOff { get; } = IconGeometries.Create("M4,9 H8 L13,5 V19 L8,15 H4 Z M16,9 L22,15 M22,9 L16,15");

    /// <summary>Gets a camera.</summary>
    public static Geometry Camera { get; } = IconGeometries.Create("M3,8 H7 L9,5 H15 L17,8 H21 V19 H3 Z M12,9.5 A3.5,3.5 0 1 1 11.99,9.5 Z");

    /// <summary>Gets a picture (mountains and a sun).</summary>
    public static Geometry Image { get; } = IconGeometries.Create("M3,5 H21 V19 H3 Z M3,16 L8,11 L13,16 M11,14 L15,10 L21,16 M17,6.5 A1.5,1.5 0 1 1 16.99,6.5 Z");

    /// <summary>Gets a film strip.</summary>
    public static Geometry Film { get; } = IconGeometries.Create("M4,3 H20 V21 H4 Z M8,3 V21 M16,3 V21 M4,8 H8 M4,12 H8 M4,16 H8 M16,8 H20 M16,12 H20 M16,16 H20");

    /// <summary>Gets two music notes.</summary>
    public static Geometry Music { get; } = IconGeometries.Create("M9,18 V5 L20,3 V16 M6,15 A3,3 0 1 1 5.99,15 Z M17,13 A3,3 0 1 1 16.99,13 Z");

    /// <summary>Gets headphones.</summary>
    public static Geometry Headphones { get; } = IconGeometries.Create("M4,17 V12 A8,8 0 0 1 20,12 V17 M4,14 H7 V20 H4 Z M17,14 H20 V20 H17 Z");

    /// <summary>Gets eject.</summary>
    public static Geometry Eject { get; } = IconGeometries.Create("M12,5 L19,13 H5 Z M5,18 H19");

    /// <summary>Gets a microphone.</summary>
    public static Geometry Microphone { get; } = IconGeometries.Create("M12,3 A3,3 0 0 1 15,6 V12 A3,3 0 0 1 9,12 V6 A3,3 0 0 1 12,3 Z M5,11 A7,7 0 0 0 19,11 M12,18 V21 M9,21 H15");

    /// <summary>Gets fast forward.</summary>
    public static Geometry FastForward { get; } = IconGeometries.Create("M4,6 V18 L12,12 Z M12,6 V18 L20,12 Z");

    /// <summary>Gets rewind.</summary>
    public static Geometry Rewind { get; } = IconGeometries.Create("M4,6 V18 L12,12 Z M12,6 V18 L20,12 Z", angleDeg: 180);

    /// <summary>Gets skip to the next.</summary>
    public static Geometry SkipNext { get; } = IconGeometries.Create("M6,5 V19 L16,12 Z M18,5 V19");

    /// <summary>Gets skip to the previous.</summary>
    public static Geometry SkipPrevious { get; } = IconGeometries.Create("M6,5 V19 L16,12 Z M18,5 V19", angleDeg: 180);

    /// <summary>Gets a video camera.</summary>
    public static Geometry Video { get; } = IconGeometries.Create("M3,7 H15 V17 H3 Z M15,10.5 L21,7 V17 L15,13.5");

    /// <summary>Gets a radio.</summary>
    public static Geometry Radio { get; } = IconGeometries.Create("M4,9 H20 V20 H4 Z M4,9 L17,4 M15,12 A2.5,2.5 0 1 1 14.99,12 Z M7,13 H10 M7,16 H10");
}