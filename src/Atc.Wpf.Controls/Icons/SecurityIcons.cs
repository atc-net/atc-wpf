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
}