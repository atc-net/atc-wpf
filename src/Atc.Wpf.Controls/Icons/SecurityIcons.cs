namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for security: shields, a fingerprint, a password, a keyhole, a safe, a camera, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class SecurityIcons
{
    /// <summary>Gets a shield with an exclamation mark.</summary>
    public static Geometry ShieldAlert { get; } = IconGeometries.Create("M12,3 L19,6 V11 C19,16 16,19.5 12,21 C8,19.5 5,16 5,11 V6 Z M12,8 V12 M12,15.5 H12.1");

    /// <summary>Gets a shield struck through.</summary>
    public static Geometry ShieldOff { get; } = IconGeometries.Create("M12,3 L19,6 V11 C19,16 16,19.5 12,21 C8,19.5 5,16 5,11 V6 Z M3,3 L21,21");

    /// <summary>Gets a shield with a lock.</summary>
    public static Geometry ShieldLock { get; } = IconGeometries.Create("M12,3 L19,6 V11 C19,16 16,19.5 12,21 C8,19.5 5,16 5,11 V6 Z M9.5,12 H14.5 V16 H9.5 Z M10.5,12 V10.5 A1.5,1.5 0 0 1 13.5,10.5 V12");

    /// <summary>Gets a shield with a cross.</summary>
    public static Geometry ShieldX { get; } = IconGeometries.Create("M12,3 L19,6 V11 C19,16 16,19.5 12,21 C8,19.5 5,16 5,11 V6 Z M9.5,9.5 L14.5,14.5 M14.5,9.5 L9.5,14.5");

    /// <summary>Gets a fingerprint.</summary>
    public static Geometry Fingerprint { get; } = IconGeometries.Create("M5,16 V11 A7,7 0 0 1 19,11 V14 M8.5,19 V11 A3.5,3.5 0 0 1 15.5,11 V17 M12,11 V21");

    /// <summary>Gets a password field with asterisks.</summary>
    public static Geometry Password { get; } = IconGeometries.Create("M2,7 H22 V17 H2 Z M7,10 V14 M5.3,11 L8.7,13 M5.3,13 L8.7,11 M12,10 V14 M10.3,11 L13.7,13 M10.3,13 L13.7,11 M17,10 V14 M15.3,11 L18.7,13 M15.3,13 L18.7,11");

    /// <summary>Gets a keyhole.</summary>
    public static Geometry Keyhole { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M10.35,12.2 A2.75,2.75 0 1 1 13.65,12.2 L14.5,17 H9.5 Z");

    /// <summary>Gets a safe (vault).</summary>
    public static Geometry Safe { get; } = IconGeometries.Create("M3,4 H21 V19 H3 Z M7,19 V21 M17,19 V21 M11,8 A3.5,3.5 0 1 1 10.99,8 Z M17,9 V14");

    /// <summary>Gets a security camera.</summary>
    public static Geometry Cctv { get; } = IconGeometries.Create("M3,7 L15,4 L17,10 L5,13 Z M10,11.5 L11,15 H16 M16,12 V18");

    /// <summary>Gets an alarm siren.</summary>
    public static Geometry Siren { get; } = IconGeometries.Create("M6,18 V12 A6,6 0 0 1 18,12 V18 M4,18 H20 V21 H4 Z M12,2 V4 M4,5 L5.5,6.5 M20,5 L18.5,6.5");

    /// <summary>Gets a user with a lock.</summary>
    public static Geometry UserLock { get; } = IconGeometries.Create("M10,4 A3.5,3.5 0 1 1 9.99,4 Z M3,20 A7,7 0 0 1 12,13.5 M14,16 H21 V21 H14 Z M15.5,16 V14 A2,2 0 0 1 19.5,14 V16");

    /// <summary>Gets a lock with a check mark.</summary>
    public static Geometry LockCheck { get; } = IconGeometries.Create("M5,11 H19 V21 H5 Z M8,11 V7 A4,4 0 0 1 16,7 V11 M9,16 L11,18 L15,14");

    /// <summary>Gets a firewall (a brick wall with a flame).</summary>
    public static Geometry Firewall { get; } = IconGeometries.Create("M3,13 H21 V21 H3 Z M3,17 H21 M9,13 V17 M15,13 V17 M12,17 V21 M12,11 C9.5,11 8.5,9.5 8.5,8 C8.5,6 10.5,5 11,3 C13.5,4.5 15.5,6 15.5,8 C15.5,9.5 14.5,11 12,11 Z");

    /// <summary>Gets a scan frame.</summary>
    public static Geometry Scan { get; } = IconGeometries.Create("M3,8 V3 H8 M16,3 H21 V8 M21,16 V21 H16 M8,21 H3 V16 M7,12 H17");

    /// <summary>Gets a face in a scan frame.</summary>
    public static Geometry FaceId { get; } = IconGeometries.Create("M3,8 V3 H8 M16,3 H21 V8 M21,16 V21 H16 M8,21 H3 V16 M9,9 V10.5 M15,9 V10.5 M12,9 V13 H11 M9,16 Q12,18 15,16");

    /// <summary>Gets an incognito figure (hat and glasses).</summary>
    public static Geometry Incognito { get; } = IconGeometries.Create("M3,11 H21 M6,11 L8,4 H16 L18,11 M8,13.5 A2.5,2.5 0 1 1 7.99,13.5 Z M16,13.5 A2.5,2.5 0 1 1 15.99,13.5 Z M10.5,16 Q12,15 13.5,16");

    /// <summary>Gets a verified seal with a check mark.</summary>
    public static Geometry Verified { get; } = IconGeometries.Create("M12,2.5 L14.98,4.79 L18.72,5.28 L19.21,9.02 L21.5,12 L19.21,14.98 L18.72,18.72 L14.98,19.21 L12,21.5 L9.02,19.21 L5.28,18.72 L4.79,14.98 L2.5,12 L4.79,9.02 L5.28,5.28 L9.02,4.79 Z M8.5,12 L11,14.5 L15.5,10");

    /// <summary>Gets an access token: three dots in a rounded bar.</summary>
    public static Geometry Token { get; } = IconGeometries.Create("M7,8 H17 A4,4 0 0 1 17,16 H7 A4,4 0 0 1 7,8 Z M8,12 H8.1 M12,12 H12.1 M16,12 H16.1");

    /// <summary>Gets quarantine: a file inside a shield.</summary>
    public static Geometry Quarantine { get; } = IconGeometries.Create("M12,2 L20,5.5 V11 C20,16 16.5,20 12,22 C7.5,20 4,16 4,11 V5.5 Z M8.5,7 H13 L15.5,9.5 V17 H8.5 Z M13,7 V9.5 H15.5");

    /// <summary>Gets an audit: a clipboard with a magnifying glass.</summary>
    public static Geometry Audit { get; } = IconGeometries.Create("M9,4 H5 V21 H11 M15,4 H19 V10 M9,2 H15 V6 H9 Z M16,12.5 A3,3 0 1 1 15.99,12.5 Z M18.2,17.7 L21,20.5");

    /// <summary>Gets a key with a plus (add a key).</summary>
    public static Geometry KeyAdd { get; } = IconGeometries.Create("M7.5,13 A3.5,3.5 0 1 1 7.49,13 Z M10,14 L19,5 M15.5,8.5 L17.5,10.5 M17.5,6.5 L19.5,8.5 M6,3 V9 M3,6 H9");

    /// <summary>Gets motion detected: a moving dot with speed lines and detection waves.</summary>
    public static Geometry Motion { get; } = IconGeometries.Create("M10,9 A3,3 0 1 1 9.99,9 Z M2,9 H4 M2,15 H4 M15.5,7.5 A6.5,6.5 0 0 1 15.5,16.5 M18.5,4.5 A10.5,10.5 0 0 1 18.5,19.5");

    /// <summary>Gets a motion detection zone: a dashed polygon.</summary>
    public static Geometry MotionZone { get; } = IconGeometries.Create("M3.78,8.19 L4,6 L6.13,5.47 M8.93,4.77 L11.07,4.23 M13.87,3.53 L16,3 L17.07,4.92 M17.97,6.54 L19.03,8.46 M19.93,10.08 L21,12 L19.65,13.74 M18.18,15.63 L16.82,17.37 M15.35,19.26 L14,21 L12,20.09 M9.5,18.96 L7.5,18.04 M5,16.91 L3,16 L3.22,13.81 M3.39,12.09 L3.61,9.91");

    /// <summary>Gets a detection zone with a plus (add zone).</summary>
    public static Geometry ZoneAdd { get; } = IconGeometries.Create("M3,6 L14,3 L18,10 L10,17 L3,14 Z M18,15 V21 M15,18 H21");

    /// <summary>Gets a detection zone with a minus (remove zone).</summary>
    public static Geometry ZoneRemove { get; } = IconGeometries.Create("M3,6 L14,3 L18,10 L10,17 L3,14 Z M15,18 H21");

    /// <summary>Gets a detection zone crossed out (ignore zone).</summary>
    public static Geometry ZoneIgnore { get; } = IconGeometries.Create("M4,6 L16,3 L21,12 L14,21 L3,16 Z M3,3 L21,21");

    /// <summary>Gets a detection zone with an eye (watch zone).</summary>
    public static Geometry ZoneWatch { get; } = IconGeometries.Create("M4,6 L16,3 L21,12 L14,21 L3,16 Z M7,12 C9,8.5 15,8.5 17,12 C15,15.5 9,15.5 7,12 Z M12,12 H12.1");

    /// <summary>Gets a security camera with a plus (add camera).</summary>
    public static Geometry CameraAdd { get; } = IconGeometries.Create("M3,7 L15,4 L17,10 L5,13 Z M10,11.5 L11,15 H13 M18,15 V21 M15,18 H21");

    /// <summary>Gets several cameras connected to a hub.</summary>
    public static Geometry CameraHub { get; } = IconGeometries.Create("M3,3 H9 V7 H3 Z M15,3 H21 V7 H15 Z M12,15 A3,3 0 1 1 11.99,15 Z M6,7 V10 L10,15.5 M18,7 V10 L14,15.5 M3,18 H9 M15,18 H21");

    /// <summary>Gets a video frame with a magnifier (video analytics).</summary>
    public static Geometry VideoAnalytics { get; } = IconGeometries.Create("M11,18 H3 V4 H19 V10 M7.5,8 L12,11 L7.5,14 Z M16.5,13 A3.5,3.5 0 1 1 16.49,13 Z M19,19 L21.5,21.5");

    /// <summary>Gets an alarm siren crossed out (false alarm).</summary>
    public static Geometry SirenOff { get; } = IconGeometries.Create("M6,18 V12 A6,6 0 0 1 18,12 V18 M4,18 H20 V21 H4 Z M12,2 V4 M4,5 L5.5,6.5 M20,5 L18.5,6.5 M3,3 L21,21");

    /// <summary>Gets a pan-tilt-zoom (PTZ) control: a lens with four arrows.</summary>
    public static Geometry Ptz { get; } = IconGeometries.Create("M12,8.5 A3.5,3.5 0 1 1 11.99,8.5 Z M9.5,5 L12,2.5 L14.5,5 M9.5,19 L12,21.5 L14.5,19 M5,9.5 L2.5,12 L5,14.5 M19,9.5 L21.5,12 L19,14.5");
}