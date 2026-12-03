namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons of places and buildings: an apartment, a hospital, a school, a factory, a store, a castle, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class PlaceIcons
{
    /// <summary>Gets an apartment building.</summary>
    public static Geometry Apartment { get; } = IconGeometries.Create("M5,21 V3 H19 V21 M3,21 H21 M10.5,21 V18 H13.5 V21 M8.5,7.5 H8.6 M12,7.5 H12.1 M15.5,7.5 H15.6 M8.5,11 H8.6 M12,11 H12.1 M15.5,11 H15.6 M8.5,14.5 H8.6 M12,14.5 H12.1 M15.5,14.5 H15.6");

    /// <summary>Gets a hospital.</summary>
    public static Geometry Hospital { get; } = IconGeometries.Create("M3,21 V10 H21 V21 M8,10 V3 H16 V10 M12,4.5 V8.5 M10,6.5 H14 M10,21 V16 H14 V21 M2,21 H22 M6,14 H6.1 M18,14 H18.1");

    /// <summary>Gets a school with a flag.</summary>
    public static Geometry School { get; } = IconGeometries.Create("M2,21 H22 M4,21 V12 L12,7 L20,12 V21 M12,7 V2 H16 V4.5 H12 M10,21 V17 A2,2 0 0 1 14,17 V21 M7.5,15 H7.6 M16.5,15 H16.6");

    /// <summary>Gets a factory.</summary>
    public static Geometry Factory { get; } = IconGeometries.Create("M2,21 H22 M3,21 V10 L8,13 V10 L13,13 V10 L17,12.4 V4 H20 V21 M6,17 H8 M11,17 H13");

    /// <summary>Gets a store with an awning.</summary>
    public static Geometry Store { get; } = IconGeometries.Create("M3,10 L4.5,4 H19.5 L21,10 M3,10 A2.25,2.25 0 0 0 7.5,10 A2.25,2.25 0 0 0 12,10 A2.25,2.25 0 0 0 16.5,10 A2.25,2.25 0 0 0 21,10 M4.5,13 V21 H19.5 V13 M10,21 V16 H14 V21");

    /// <summary>Gets a castle.</summary>
    public static Geometry Castle { get; } = IconGeometries.Create("M3,21 V4 H6 V7 H9.5 V4 H14.5 V7 H18 V4 H21 V21 Z M10,21 V16.5 A2,2 0 0 1 14,16.5 V21 M7,12 H7.1 M17,12 H17.1");

    /// <summary>Gets a camping tent.</summary>
    public static Geometry Tent { get; } = IconGeometries.Create("M2,20 L12,4 L22,20 Z M9,20 L12,14 L15,20");

    /// <summary>Gets a lighthouse.</summary>
    public static Geometry Lighthouse { get; } = IconGeometries.Create("M9,21 L10,10 H14 L15,21 M9.5,15.5 H14.5 M10,10 V7 H14 V10 M9,7 H15 L12,3.5 Z M6,21 H18 M17,7 L20.5,5.5 M17,9.5 L20.5,11 M7,7 L3.5,5.5 M7,9.5 L3.5,11");

    /// <summary>Gets a stadium.</summary>
    public static Geometry Stadium { get; } = IconGeometries.Create("M3,20 V11 C8,8.5 16,8.5 21,11 V20 Z M3,15.5 C8,13 16,13 21,15.5 M7,9.4 V3 L10.5,4.5 L7,6 M17,9.4 V3 L20.5,4.5 L17,6");

    /// <summary>Gets a hotel (a bed).</summary>
    public static Geometry Hotel { get; } = IconGeometries.Create("M3,6 V19 M3,15 H21 V19 M21,15 V12.5 A2.5,2.5 0 0 0 18.5,10 H11 V15 M7,10 A1.5,1.5 0 1 1 6.99,10 Z");

    /// <summary>Gets a restaurant (a fork and a knife).</summary>
    public static Geometry Restaurant { get; } = IconGeometries.Create("M5.5,3 V8 C5.5,9.5 6.5,10.5 8,10.5 C9.5,10.5 10.5,9.5 10.5,8 V3 M8,3 V21 M17,21 V3 C19.5,4.5 20,8 20,13 H17");

    /// <summary>Gets a parking sign.</summary>
    public static Geometry Parking { get; } = IconGeometries.Create("M4,4 H20 V20 H4 Z M10,17 V7 H13.5 A3,3 0 0 1 13.5,13 H10");

    /// <summary>Gets a fuel station pump.</summary>
    public static Geometry FuelStation { get; } = IconGeometries.Create("M4,21 V4 H13 V21 M2,21 H15 M4,10 H13 M13,9 H15 A2,2 0 0 1 17,11 V16 A1.5,1.5 0 0 0 20,16 V8 L17.5,5.5");

    /// <summary>Gets an airport control tower.</summary>
    public static Geometry Airport { get; } = IconGeometries.Create("M10,21 V11 H14 V21 M7,6 H17 L15.5,11 H8.5 Z M12,6 V3 M6,21 H18");

    /// <summary>Gets a harbor crane loading a container.</summary>
    public static Geometry Harbor { get; } = IconGeometries.Create("M5,18 V6 M9,18 V6 M3,6 H21 M17,6 V10 M15,10.5 H19 V14 H15 Z M2,20.5 Q4.5,18.9 7,20.5 Q9.5,22.1 12,20.5 Q14.5,18.9 17,20.5 Q19.5,22.1 22,20.5");

    /// <summary>Gets a park (a tree and a bench).</summary>
    public static Geometry Park { get; } = IconGeometries.Create("M7,4 A4,4 0 1 1 6.99,4 Z M7,12 V21 M11,12 H21 M11,16 H21 M12.5,16 V20.5 M19.5,16 V20.5");

    /// <summary>Gets a fountain.</summary>
    public static Geometry Fountain { get; } = IconGeometries.Create("M3,15 H21 V16 A4,4 0 0 1 17,20 H7 A4,4 0 0 1 3,16 Z M12,15 V4 M12,6 C9,4 5.5,6 5.5,11 M12,6 C15,4 18.5,6 18.5,11");

    /// <summary>Gets a Ferris wheel.</summary>
    public static Geometry FerrisWheel { get; } = IconGeometries.Create("M12,3 A7,7 0 1 1 11.99,3 Z M19,10 L5,10 M15.5,16.06 L8.5,3.94 M8.5,16.06 L15.5,3.94 M8,21 L12,10 L16,21 M5,21 H19");

    /// <summary>Gets a warehouse with boxes.</summary>
    public static Geometry Warehouse { get; } = IconGeometries.Create("M3,21 V9 L12,4 L21,9 V21 M2,21 H22 M7,21 V16 H12 V21 M12,21 V16 H17 V21 M9.5,16 V12 H14.5 V16");

    /// <summary>Gets a garage with a roller door.</summary>
    public static Geometry Garage { get; } = IconGeometries.Create("M3,21 V9 L12,4 L21,9 V21 M2,21 H22 M7,21 V12 H17 V21 M7,15 H17 M7,18 H17");

    /// <summary>Gets a library (books on a shelf).</summary>
    public static Geometry Library { get; } = IconGeometries.Create("M3,4 H7 V20 H3 Z M7,7 H11 V20 H7 Z M12.32,5.82 L15.8,4.89 L19.68,19.38 L16.2,20.31 Z M2,21.5 H22");

    /// <summary>Gets a city skyline.</summary>
    public static Geometry City { get; } = IconGeometries.Create("M2,21 H22 M3,21 V11 H8 V21 M8,21 V4 H14 V21 M14,21 V9 H20 V21 M11,8 H11.1 M11,12 H11.1 M11,16 H11.1 M17,13 H17.1 M17,17 H17.1 M5.5,15 H5.6");
}