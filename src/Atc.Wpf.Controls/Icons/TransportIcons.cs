namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for transport: a car, a bus, a truck, a plane, a train, a bicycle, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class TransportIcons
{
    /// <summary>Gets a truck (delivery).</summary>
    public static Geometry Truck { get; } = IconGeometries.Create("M2,5 H14 V16 H2 Z M14,9 H18 L21,12.5 V16 H14 M6,16 A2,2 0 1 1 5.99,16 Z M17,16 A2,2 0 1 1 16.99,16 Z");

    /// <summary>Gets a car.</summary>
    public static Geometry Car { get; } = IconGeometries.Create("M5,11 L7,6 H17 L19,11 M3,11 H21 V17 H3 Z M6,17 V19 M18,17 V19 M6.5,14 H7.5 M16.5,14 H17.5");

    /// <summary>Gets a bus.</summary>
    public static Geometry Bus { get; } = IconGeometries.Create("M5,3 H19 V18 H5 Z M5,7 H19 M5,12 H19 M8,15 H8.1 M16,15 H16.1 M7,18 V21 M17,18 V21");

    /// <summary>Gets an aeroplane (flight).</summary>
    public static Geometry Plane { get; } = IconGeometries.Create("M12,2 C13,2 13.5,3 13.5,4 V9 L21,14 V16 L13.5,13.5 V18 L16,20 V21 L12,20 L8,21 V20 L10.5,18 V13.5 L3,16 V14 L10.5,9 V4 C10.5,3 11,2 12,2 Z");

    /// <summary>Gets a train.</summary>
    public static Geometry Train { get; } = IconGeometries.Create("M6,3 H18 V16 H6 Z M6,10 H18 M9,13 H9.1 M15,13 H15.1 M8,16 L6,21 M16,16 L18,21 M7,19 H17");

    /// <summary>Gets a bicycle.</summary>
    public static Geometry Bicycle { get; } = IconGeometries.Create("M2,16 A3.5,3.5 0 1 1 9,16 A3.5,3.5 0 1 1 2,16 Z M15,16 A3.5,3.5 0 1 1 22,16 A3.5,3.5 0 1 1 15,16 Z M5.5,16 L9,9 H16 M12,16 L9,9 M12,16 L16,9 L18.5,16 M8,7 H10.5 M15,6 H17.5 L16,9");
}