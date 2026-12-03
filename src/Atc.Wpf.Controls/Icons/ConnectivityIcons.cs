namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for connections: a plug, a link, a broadcast, a server, power, the cloud, Wi-Fi. Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class ConnectivityIcons
{
    /// <summary>Gets a plug pushed into its socket.</summary>
    public static Geometry PlugIn { get; } = IconGeometries.Create("M2,12 H6 M6,8 H11 V16 H6 Z M11,10 H17 M11,14 H17 M17,7 V17 M17,12 H21");

    /// <summary>Gets a plug pulled out of its socket.</summary>
    public static Geometry PlugOut { get; } = IconGeometries.Create("M1,12 H3 M3,8 H8 V16 H3 Z M8,10 H11 M8,14 H11 M17,7 V17 M17,12 H21");

    /// <summary>Gets two joined chain links.</summary>
    public static Geometry Link { get; } = IconGeometries.Create("M8.5,12.5 L6.5,14.5 A3.5,3.5 0 0 0 11.5,19.5 L13.5,17.5 M15.5,11.5 L17.5,9.5 A3.5,3.5 0 0 0 12.5,4.5 L10.5,6.5 M10,14 L14,10");

    /// <summary>Gets two chain links broken apart, with the cracks at the break.</summary>
    public static Geometry LinkOff { get; } = IconGeometries.Create("M8.5,12.5 L6.5,14.5 A3.5,3.5 0 0 0 11.5,19.5 L13.5,17.5 M15.5,11.5 L17.5,9.5 A3.5,3.5 0 0 0 12.5,4.5 L10.5,6.5 M4,4 L6,6 M18,18 L20,20 M8,3 V5 M3,8 H5");

    /// <summary>Gets a dot sending waves (live).</summary>
    public static Geometry Broadcast { get; } = IconGeometries.Create("M12,11 A1,1 0 1 1 11.99,11 Z M8.5,7.5 A5,5 0 0 0 8.5,14.5 M15.5,7.5 A5,5 0 0 1 15.5,14.5 M5.5,4.5 A9,9 0 0 0 5.5,17.5 M18.5,4.5 A9,9 0 0 1 18.5,17.5");

    /// <summary>Gets a dot without waves (offline).</summary>
    public static Geometry BroadcastOff { get; } = IconGeometries.Create("M12,11 A2,2 0 1 1 11.99,11 Z");

    /// <summary>Gets two server units (service).</summary>
    public static Geometry Server { get; } = IconGeometries.Create("M4,4 H20 V10 H4 Z M4,14 H20 V20 H4 Z M7,7 H7.1 M7,17 H7.1");

    /// <summary>Gets a power symbol.</summary>
    public static Geometry Power { get; } = IconGeometries.Create("M12,3 V12 M7,6.3 A8,8 0 1 0 17,6.3");

    /// <summary>Gets a power symbol crossed out.</summary>
    public static Geometry PowerOff { get; } = IconGeometries.Create("M12,3 V12 M7,6.3 A8,8 0 1 0 17,6.3 M3,3 L21,21");

    /// <summary>Gets a cloud.</summary>
    public static Geometry Cloud { get; } = IconGeometries.Create("M7,19 A5,5 0 0 1 6.5,9 A6,6 0 0 1 17.5,9.5 A4.75,4.75 0 0 1 17.5,19 Z");

    /// <summary>Gets a cloud with an arrow down.</summary>
    public static Geometry CloudDownload { get; } = IconGeometries.Create("M8,17 H6.5 A4.5,4.5 0 0 1 6,8 A6,6 0 0 1 17,8.5 A4,4 0 0 1 18,16.5 H16 M12,11 V21 M9,18 L12,21 L15,18");

    /// <summary>Gets a cloud with an arrow up.</summary>
    public static Geometry CloudUpload { get; } = IconGeometries.Create("M8,17 H6.5 A4.5,4.5 0 0 1 6,8 A6,6 0 0 1 17,8.5 A4,4 0 0 1 18,16.5 H16 M12,21 V11 M9,14 L12,11 L15,14");

    /// <summary>Gets Wi-Fi waves.</summary>
    public static Geometry Wifi { get; } = IconGeometries.Create("M12,19 H12.1 M8.5,15.5 A5,5 0 0 1 15.5,15.5 M5,12 A10,10 0 0 1 19,12 M1.5,8.5 A15,15 0 0 1 22.5,8.5");

    /// <summary>Gets a feed (RSS).</summary>
    public static Geometry Rss { get; } = IconGeometries.Create("M5,19 H5.1 M5,11 A8,8 0 0 1 13,19 M5,4 A15,15 0 0 1 20,19");
}