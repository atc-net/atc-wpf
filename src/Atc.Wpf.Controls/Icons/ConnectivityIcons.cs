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

    /// <summary>Gets the Bluetooth symbol.</summary>
    public static Geometry Bluetooth { get; } = IconGeometries.Create("M7,7 L17,17 L12,21 V3 L17,7 L7,17");

    /// <summary>Gets the Bluetooth symbol struck through.</summary>
    public static Geometry BluetoothOff { get; } = IconGeometries.Create("M7,7 L17,17 L12,21 V3 L17,7 L7,17 M3,3 L21,21");

    /// <summary>Gets the USB symbol.</summary>
    public static Geometry Usb { get; } = IconGeometries.Create("M12,5 V17 M10,6 L12,3 L14,6 Z M12,15 L7,12 V9 M7,6 A1.5,1.5 0 1 1 6.99,6 Z M12,13 L17,10 V8 M15.5,5 H18.5 V8 H15.5 Z M12,17 A2,2 0 1 1 11.99,17 Z");

    /// <summary>Gets a network port (Ethernet).</summary>
    public static Geometry Ethernet { get; } = IconGeometries.Create("M3,5 H21 V17 H16 V20 H8 V17 H3 Z M7,9 V11 M10,9 V11 M14,9 V11 M17,9 V11");

    /// <summary>Gets a router with antennas.</summary>
    public static Geometry Router { get; } = IconGeometries.Create("M3,13 H21 V19 H3 Z M7,16 H7.1 M11,16 H11.1 M15,16 H18 M7,13 L5,5 M17,13 L19,5");

    /// <summary>Gets a modem with status lights.</summary>
    public static Geometry Modem { get; } = IconGeometries.Create("M3,9 H21 V17 H3 Z M7,13 H7.1 M10.5,13 H10.6 M14,13 H14.1 M17,13 H18 M6,17 V19 M18,17 V19");

    /// <summary>Gets a Wi-Fi signal struck through.</summary>
    public static Geometry WifiOff { get; } = IconGeometries.Create("M12,19 H12.1 M8.5,15.5 A5,5 0 0 1 15.5,15.5 M5,12 A10,10 0 0 1 19,12 M1.5,8.5 A15,15 0 0 1 22.5,8.5 M3,3 L21,21");

    /// <summary>Gets a cloud struck through (offline).</summary>
    public static Geometry CloudOff { get; } = IconGeometries.Create("M7,19 A5,5 0 0 1 6.5,9 A6,6 0 0 1 17.5,9.5 A4.75,4.75 0 0 1 17.5,19 Z M3,3 L21,21");

    /// <summary>Gets contactless waves (NFC).</summary>
    public static Geometry Nfc { get; } = IconGeometries.Create("M6,9 A4,4 0 0 1 6,15 M10,6.5 A7,7 0 0 1 10,17.5 M14,4 A10,10 0 0 1 14,20");

    /// <summary>Gets a SIM card.</summary>
    public static Geometry SimCard { get; } = IconGeometries.Create("M6,3 H14 L19,8 V21 H6 Z M9,11 H16 V18 H9 Z M12.5,11 V18");

    /// <summary>Gets three linked nodes (network).</summary>
    public static Geometry Network { get; } = IconGeometries.Create("M12,2.5 A2.5,2.5 0 1 1 11.99,2.5 Z M5,15.5 A2.5,2.5 0 1 1 4.99,15.5 Z M19,15.5 A2.5,2.5 0 1 1 18.99,15.5 Z M10.8,7.2 L6.2,15.8 M13.2,7.2 L17.8,15.8 M7.5,18 H16.5");

    /// <summary>Gets arrows up and down (data transfer).</summary>
    public static Geometry Transfer { get; } = IconGeometries.Create("M8,20 V4 M4,8 L8,4 L12,8 M16,4 V20 M12,16 L16,20 L20,16");

    /// <summary>Gets a phone sending a Wi-Fi signal (hotspot).</summary>
    public static Geometry Hotspot { get; } = IconGeometries.Create("M8,11 H16 V21 H8 Z M11,18.5 H13 M8.5,7.5 A5,5 0 0 1 15.5,7.5 M5.5,4.5 A9,9 0 0 1 18.5,4.5");

    /// <summary>Gets network-attached storage: a drive on a network line.</summary>
    public static Geometry Nas { get; } = IconGeometries.Create("M3,9 L6,2 H18 L21,9 V13 H3 Z M3,9 H21 M7,11 H7.1 M12,13 V17 M10,17 H14 V21 H10 Z M3,19 H10 M14,19 H21");

    /// <summary>Gets inbound traffic: an arrow into a node.</summary>
    public static Geometry Inbound { get; } = IconGeometries.Create("M17.5,8 A4,4 0 1 1 17.49,8 Z M2,12 H11 M8,8.5 L11.5,12 L8,15.5");

    /// <summary>Gets outbound traffic: an arrow out of a node.</summary>
    public static Geometry Outbound { get; } = IconGeometries.Create("M6.5,8 A4,4 0 1 1 6.49,8 Z M13,12 H21.5 M18,8.5 L21.5,12 L18,15.5");

    /// <summary>Gets a server crossed out.</summary>
    public static Geometry ServerOff { get; } = IconGeometries.Create("M4,4 H20 V10 H4 Z M4,14 H20 V20 H4 Z M7,7 H7.1 M7,17 H7.1 M3,3 L21,21");

    /// <summary>Gets a radar sweep (discover devices).</summary>
    public static Geometry Discover { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,12 L18.36,5.64 M12,6.5 A5.5,5.5 0 1 0 17.5,12 M15,15.5 H15.1");

    /// <summary>Gets two nodes with a pulse between them (test connection).</summary>
    public static Geometry Ping { get; } = IconGeometries.Create("M4,10 A2,2 0 1 1 3.99,10 Z M20,10 A2,2 0 1 1 19.99,10 Z M6,12 H8 L10,7 L14,17 L16,12 H18");

    /// <summary>Gets no signal strength (four empty bars).</summary>
    public static Geometry SignalStrengthNone { get; } = IconGeometries.Create("M3.5,20 H5.5 M8.5,20 H10.5 M13.5,20 H15.5 M18.5,20 H20.5");

    /// <summary>Gets low signal strength (one of four bars).</summary>
    public static Geometry SignalStrengthLow { get; } = IconGeometries.Create("M4,15 H5 V20 H4 Z M8.5,20 H10.5 M13.5,20 H15.5 M18.5,20 H20.5");

    /// <summary>Gets medium signal strength (two of four bars).</summary>
    public static Geometry SignalStrengthMedium { get; } = IconGeometries.Create("M4,15 H5 V20 H4 Z M9,11 H10 V20 H9 Z M13.5,20 H15.5 M18.5,20 H20.5");

    /// <summary>Gets high signal strength (three of four bars).</summary>
    public static Geometry SignalStrengthHigh { get; } = IconGeometries.Create("M4,15 H5 V20 H4 Z M9,11 H10 V20 H9 Z M14,7 H15 V20 H14 Z M18.5,20 H20.5");

    /// <summary>Gets full signal strength (all four bars).</summary>
    public static Geometry SignalStrengthFull { get; } = IconGeometries.Create("M4,15 H5 V20 H4 Z M9,11 H10 V20 H9 Z M14,7 H15 V20 H14 Z M19,3 H20 V20 H19 Z");
}