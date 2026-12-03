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

    /// <summary>Gets lines with a play triangle (playlist).</summary>
    public static Geometry Playlist { get; } = IconGeometries.Create("M4,6 H17 M4,11 H17 M4,16 H10 M14,14 L20,17.5 L14,21 Z");

    /// <summary>Gets a disc (album).</summary>
    public static Geometry Album { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,10 A2,2 0 1 1 11.99,10 Z M6.5,12 A5.5,5.5 0 0 1 12,6.5");

    /// <summary>Gets bars of different heights (equalizer).</summary>
    public static Geometry Equalizer { get; } = IconGeometries.Create("M4,20 V14 M8,20 V8 M12,20 V11 M16,20 V5 M20,20 V12");

    /// <summary>Gets a speaker with one sound wave (low volume).</summary>
    public static Geometry VolumeLow { get; } = IconGeometries.Create("M4,9 H8 L13,5 V19 L8,15 H4 Z M16,9 A4,4 0 0 1 16,15");

    /// <summary>Gets a speaker with a plus (volume up).</summary>
    public static Geometry VolumeUp { get; } = IconGeometries.Create("M3,9 H7 L12,5 V19 L7,15 H3 Z M15,12 H21 M18,9 V15");

    /// <summary>Gets a speaker with a minus (volume down).</summary>
    public static Geometry VolumeDown { get; } = IconGeometries.Create("M3,9 H7 L12,5 V19 L7,15 H3 Z M15,12 H21");

    /// <summary>Gets a microphone struck through (muted).</summary>
    public static Geometry MicrophoneOff { get; } = IconGeometries.Create("M12,3 A3,3 0 0 1 15,6 V12 A3,3 0 0 1 9,12 V6 A3,3 0 0 1 12,3 Z M5,11 A7,7 0 0 0 19,11 M12,18 V21 M9,21 H15 M3,3 L21,21");

    /// <summary>Gets a camera struck through.</summary>
    public static Geometry CameraOff { get; } = IconGeometries.Create("M3,8 H7 L9,5 H15 L17,8 H21 V19 H3 Z M12,9.5 A3.5,3.5 0 1 1 11.99,9.5 Z M3,3 L21,21");

    /// <summary>Gets a video camera struck through.</summary>
    public static Geometry VideoOff { get; } = IconGeometries.Create("M3,7 H15 V17 H3 Z M15,10.5 L21,7 V17 L15,13.5 M3,3 L21,21");

    /// <summary>Gets a screen with text lines (subtitles).</summary>
    public static Geometry Subtitles { get; } = IconGeometries.Create("M3,5 H21 V19 H3 Z M6,12 H10 M13,12 H18 M6,15.5 H14 M17,15.5 H18");

    /// <summary>Gets a screen with signal waves in the corner (cast to a screen).</summary>
    public static Geometry Cast { get; } = IconGeometries.Create("M3,8 V5 H21 V19 H14 M3,19 H3.1 M3,15 A4,4 0 0 1 7,19 M3,11 A8,8 0 0 1 11,19");

    /// <summary>Gets a small picture inside a screen (picture in picture).</summary>
    public static Geometry PictureInPicture { get; } = IconGeometries.Create("M3,5 H21 V19 H3 Z M12,12 H18 V16 H12 Z");

    /// <summary>Gets stacked pictures (gallery).</summary>
    public static Geometry Gallery { get; } = IconGeometries.Create("M7,3 H21 V16 H7 Z M3,7 V20 H17 M7,13 L11,9 L16,14 M17,7 H17.1");

    /// <summary>Gets a play triangle in a circle.</summary>
    public static Geometry PlayCircle { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M10,8 V16 L16,12 Z");

    /// <summary>Gets pause bars in a circle.</summary>
    public static Geometry PauseCircle { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M10,8 V16 M14,8 V16");

    /// <summary>Gets a microphone head with a sound wave (podcast).</summary>
    public static Geometry Podcast { get; } = IconGeometries.Create("M12,8 A2,2 0 1 1 11.99,8 Z M12,12 V21 M7.5,14.5 A6.36,6.36 0 1 1 16.5,14.5");

    /// <summary>Gets a film clapperboard.</summary>
    public static Geometry Clapperboard { get; } = IconGeometries.Create("M3,10 H21 V20 H3 Z M3,6 H21 V10 H3 Z M8,6 L6,10 M14,6 L12,10 M20,6 L18,10");

    /// <summary>Gets a record button with motion lines (record on motion).</summary>
    public static Geometry MotionRecording { get; } = IconGeometries.Create("M14,5 A7,7 0 1 1 13.99,5 Z M14,9.5 A2.5,2.5 0 1 1 13.99,9.5 Z M2,8.5 H5 M2,12 H4 M2,15.5 H5");

    /// <summary>Gets a gauge with a play triangle (playback speed).</summary>
    public static Geometry PlaybackSpeed { get; } = IconGeometries.Create("M5.07,18 A8,8 0 1 1 18.93,18 M10.5,10 L15,13 L10.5,16 Z");

    /// <summary>Gets a play triangle above event bars (play events only).</summary>
    public static Geometry EventsOnly { get; } = IconGeometries.Create("M8,3 L15,7.5 L8,12 Z M3,21 H21 M5,21 V17 M10,21 V15 M15,21 V18 M19,21 V15");

    /// <summary>Gets a frame with a step forward mark (next frame).</summary>
    public static Geometry FrameForward { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M9,8.5 L14,12 L9,15.5 Z M16.5,8.5 V15.5");

    /// <summary>Gets a frame with a step back mark (previous frame).</summary>
    public static Geometry FrameBack { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M9,8.5 L14,12 L9,15.5 Z M16.5,8.5 V15.5", angleDeg: 180);

    /// <summary>Gets a video camera with broadcast waves (video stream).</summary>
    public static Geometry VideoStream { get; } = IconGeometries.Create("M2,11 H13 V20 H2 Z M13,14 L18,11 V20 L13,17 M16,3.5 A5,5 0 0 1 21,8.5 M16,7 A1.5,1.5 0 0 1 17.5,8.5");

    /// <summary>Gets a large video frame (main stream).</summary>
    public static Geometry MainStream { get; } = IconGeometries.Create("M3,5 H21 V19 H3 Z M10,9 L15,12 L10,15 Z");

    /// <summary>Gets a small video frame inside the outline of a large one (sub stream).</summary>
    public static Geometry SubStream { get; } = IconGeometries.Create("M8,9 H16 V15 H8 Z M3,8 V5 H6 M18,5 H21 V8 M21,16 V19 H18 M6,19 H3 V16");

    /// <summary>Gets a film strip with a gear (codec).</summary>
    public static Geometry Codec { get; } = IconGeometries.Create("M13,19 H3 V4 H19 V9 M7,4 V19 M3,8 H7 M3,12 H7 M3,16 H7 M17,13 A3,3 0 1 1 16.99,13 Z M17,12.8 L17,11 M19.77,14.4 L21.33,13.5 M19.77,17.6 L21.33,18.5 M17,19.2 L17,21 M14.23,17.6 L12.67,18.5 M14.23,14.4 L12.67,13.5");

    /// <summary>Gets a play triangle that has reached the end bar (end of stream).</summary>
    public static Geometry EndOfStream { get; } = IconGeometries.Create("M3,12 H9 M10,7 L17,12 L10,17 Z M20,5 V19");
}