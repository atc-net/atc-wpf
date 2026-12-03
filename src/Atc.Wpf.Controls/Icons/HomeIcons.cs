namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons of the home: furniture, a door, a bath, kitchen appliances, a television, a plant, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class HomeIcons
{
    /// <summary>Gets a bed.</summary>
    public static Geometry Bed { get; } = IconGeometries.Create("M3,6 V20 M3,17 H21 V20 M3,13 H21 V17 M6,13 V11.5 A1.5,1.5 0 0 1 7.5,10 H10 A1.5,1.5 0 0 1 11.5,11.5 V13");

    /// <summary>Gets a sofa.</summary>
    public static Geometry Sofa { get; } = IconGeometries.Create("M5,11 V7 A2,2 0 0 1 7,5 H17 A2,2 0 0 1 19,7 V11 M3,13 A2,2 0 0 1 7,13 V15 H17 V13 A2,2 0 0 1 21,13 V18 H3 Z M5,18 V20 M19,18 V20");

    /// <summary>Gets a chair.</summary>
    public static Geometry Chair { get; } = IconGeometries.Create("M7,3 H17 V12 H7 Z M5,12 H19 M6,12 V21 M18,12 V21");

    /// <summary>Gets a table.</summary>
    public static Geometry Table { get; } = IconGeometries.Create("M3,8 H21 V11 H3 Z M5,11 V20 M19,11 V20");

    /// <summary>Gets a desk with drawers.</summary>
    public static Geometry Desk { get; } = IconGeometries.Create("M3,8 H21 M4,8 V20 M20,8 V20 M14,8 V16 H20 M14,12 H20 M16.5,10 H17.5 M16.5,14 H17.5");

    /// <summary>Gets a closed door.</summary>
    public static Geometry Door { get; } = IconGeometries.Create("M6,21 V3 H18 V21 M3,21 H21 M15,12 H15.1");

    /// <summary>Gets an open door.</summary>
    public static Geometry DoorOpen { get; } = IconGeometries.Create("M3,21 H21 M6,21 V3 H18 V21 M6,3 L13,5 V19.5 L6,21 M11,12 H11.1");

    /// <summary>Gets a house window with a sill.</summary>
    public static Geometry HouseWindow { get; } = IconGeometries.Create("M5,4 H19 V18 H5 Z M12,4 V18 M5,11 H19 M3,21 H21");

    /// <summary>Gets a bathtub.</summary>
    public static Geometry Bathtub { get; } = IconGeometries.Create("M3,12 H21 V15 A4,4 0 0 1 17,19 H7 A4,4 0 0 1 3,15 Z M7,19 L6,21 M17,19 L18,21 M5,12 V5.5 A2.5,2.5 0 0 1 10,5.5 V6.5");

    /// <summary>Gets a shower.</summary>
    public static Geometry Shower { get; } = IconGeometries.Create("M5,21 V6 A3,3 0 0 1 8,3 H13 V5 M8,10 A5,5 0 0 1 18,10 Z M10,13.5 L9.5,15 M13,13.5 V15 M16,13.5 L16.5,15 M9,18 L8.5,19.5 M13,18 V19.5 M17,18 L17.5,19.5");

    /// <summary>Gets a toilet.</summary>
    public static Geometry Toilet { get; } = IconGeometries.Create("M5,3 H10 V11 M5,3 V11 M3,11 H21 C21,15 18,17 14,17 L15,21 H8 L8.5,16.5 C5,15.5 3,14 3,11 Z");

    /// <summary>Gets a sink with a tap.</summary>
    public static Geometry Sink { get; } = IconGeometries.Create("M3,12 H21 V13 A6,6 0 0 1 15,19 H9 A6,6 0 0 1 3,13 Z M10,12 V6 A3,3 0 0 1 16,6 V8");

    /// <summary>Gets a fridge.</summary>
    public static Geometry Fridge { get; } = IconGeometries.Create("M7,2 H17 A1,1 0 0 1 18,3 V21 A1,1 0 0 1 17,22 H7 A1,1 0 0 1 6,21 V3 A1,1 0 0 1 7,2 Z M6,9 H18 M9,5 V6.5 M9,12 V15");

    /// <summary>Gets a washing machine.</summary>
    public static Geometry WashingMachine { get; } = IconGeometries.Create("M5,2 H19 A1,1 0 0 1 20,3 V21 A1,1 0 0 1 19,22 H5 A1,1 0 0 1 4,21 V3 A1,1 0 0 1 5,2 Z M4,6.5 H20 M12,9 A5,5 0 1 1 11.99,9 Z M7,4.2 H7.1 M10,4.2 H10.1");

    /// <summary>Gets a stove (cooktop).</summary>
    public static Geometry Stove { get; } = IconGeometries.Create("M3,3 H21 V21 H3 Z M8,5.5 A2.5,2.5 0 1 1 7.99,5.5 Z M16,5.5 A2.5,2.5 0 1 1 15.99,5.5 Z M8,13.5 A2.5,2.5 0 1 1 7.99,13.5 Z M16,13.5 A2.5,2.5 0 1 1 15.99,13.5 Z");

    /// <summary>Gets an oven.</summary>
    public static Geometry Oven { get; } = IconGeometries.Create("M3,3 H21 V21 H3 Z M3,7.5 H21 M7,11 H17 V17 H7 Z M6.5,5.2 H6.6 M10,5.2 H10.1 M13.5,5.2 H13.6");

    /// <summary>Gets a microwave oven.</summary>
    public static Geometry Microwave { get; } = IconGeometries.Create("M2,5 H22 V19 H2 Z M5,8 H15 V16 H5 Z M18,5 V19 M20,9 H20.1 M20,12 H20.1");

    /// <summary>Gets a kettle.</summary>
    public static Geometry Kettle { get; } = IconGeometries.Create("M5,20 H17 L16,10 C16,7 14,6 11,6 C8,6 6,7 6,10 Z M16,9 H18 A2,2 0 0 1 20,11 V14 A2,2 0 0 1 18,16 H16.5 M6,12 L3,9 M11,6 V4 M9.5,4 H12.5");

    /// <summary>Gets a television with an aerial.</summary>
    public static Geometry Television { get; } = IconGeometries.Create("M3,6 H21 V18 H3 Z M8,21 H16 M9,2 L12,6 L15,2");

    /// <summary>Gets a lamp with a shade.</summary>
    public static Geometry FloorLamp { get; } = IconGeometries.Create("M8,3 H16 L19,10 H5 Z M12,10 V20 M8,21 H16");

    /// <summary>Gets a ceiling light.</summary>
    public static Geometry CeilingLight { get; } = IconGeometries.Create("M12,2 V7 M5,13 A7,6 0 0 1 19,13 Z M10,16 A2,2 0 0 0 14,16");

    /// <summary>Gets a ceiling fan.</summary>
    public static Geometry CeilingFan { get; } = IconGeometries.Create("M12,2 V8 M10,8 H14 V11 H10 Z M10,9.5 H3 Q2.5,11.5 5,11.5 H10 M14,9.5 H21 Q21.5,11.5 19,11.5 H14 M12,11 V14 M10.5,14 A1.5,1.5 0 0 0 13.5,14 Z");

    /// <summary>Gets a radiator.</summary>
    public static Geometry Radiator { get; } = IconGeometries.Create("M3.5,6.5 A1.75,1.75 0 0 1 7,6.5 V17.5 A1.75,1.75 0 0 1 3.5,17.5 Z M10.25,6.5 A1.75,1.75 0 0 1 13.75,6.5 V17.5 A1.75,1.75 0 0 1 10.25,17.5 Z M17,6.5 A1.75,1.75 0 0 1 20.5,6.5 V17.5 A1.75,1.75 0 0 1 17,17.5 Z M7,8 H10.25 M13.75,8 H17 M7,16 H10.25 M13.75,16 H17 M5.25,19.5 V21 M18.75,19.5 V21");

    /// <summary>Gets a wall power socket.</summary>
    public static Geometry Socket { get; } = IconGeometries.Create("M6,3 H18 A3,3 0 0 1 21,6 V18 A3,3 0 0 1 18,21 H6 A3,3 0 0 1 3,18 V6 A3,3 0 0 1 6,3 Z M12,6.5 A5.5,5.5 0 1 1 11.99,6.5 Z M9.5,12 H9.6 M14.5,12 H14.6");

    /// <summary>Gets a tap (faucet).</summary>
    public static Geometry Faucet { get; } = IconGeometries.Create("M3,9 H14 A5,5 0 0 1 19,14 V16 H15 V14 A1,1 0 0 0 14,13 H3 Z M9,9 V5 M6,5 H12 M17,19.5 V20.5");

    /// <summary>Gets a broom.</summary>
    public static Geometry Broom { get; } = IconGeometries.Create("M12,2 V11 M8,11 H16 L18,19 H6 Z M10,14 V19 M14,14 V19", angleDeg: 30);

    /// <summary>Gets a pot plant.</summary>
    public static Geometry Plant { get; } = IconGeometries.Create("M7,14 H17 L15.5,21 H8.5 Z M12,14 V8 M12,10 C12,7 9.5,5 6,5 C6,8.5 8.5,10 12,10 M12,8 C12,5 14.5,3 18,3 C18,6.5 15.5,8 12,8");

    /// <summary>Gets a mirror on a stand.</summary>
    public static Geometry Mirror { get; } = IconGeometries.Create("M12,2 A6,8 0 1 1 11.99,2 Z M12,18 V21 M8,21 H16 M9,9 L11.5,6.5 M9.5,12.5 L14,8");

    /// <summary>Gets a wardrobe (closet).</summary>
    public static Geometry Closet { get; } = IconGeometries.Create("M4,2 H20 V20 H4 Z M12,2 V20 M10,10 V12 M14,10 V12 M6,20 V22 M18,20 V22");

    /// <summary>Gets a staircase.</summary>
    public static Geometry Stairs { get; } = IconGeometries.Create("M3,20 H7 V15 H12 V10 H17 V5 H21");

    /// <summary>Gets a T-shirt (clothes).</summary>
    public static Geometry Clothes { get; } = IconGeometries.Create("M8,3 L3,7 L5.5,11 L7,10 V21 H17 V10 L18.5,11 L21,7 L16,3 C15,5 13.8,6 12,6 C10.2,6 9,5 8,3 Z");

    /// <summary>Gets a clothes hanger.</summary>
    public static Geometry Hanger { get; } = IconGeometries.Create("M10,5 A2,2 0 1 1 12,7 V9 L21,17 H3 L12,9");

    /// <summary>Gets a clothes iron.</summary>
    public static Geometry Iron { get; } = IconGeometries.Create("M3,18 H21 V16 C21,11 18,9 13,9 H8 C5,9 3,12 3,18 Z M9,9 L8,6 H17 C18,6 18.5,7 18.5,8 V10");

    /// <summary>Gets a fireplace.</summary>
    public static Geometry Fireplace { get; } = IconGeometries.Create("M3,4 H21 V7 H3 Z M5,7 V21 M19,7 V21 M3,21 H21 M8,21 V13 A4,4 0 0 1 16,13 V21");

    /// <summary>Gets a wall segment in plan view with hatching.</summary>
    public static Geometry Wall { get; } = IconGeometries.Create("M2,7 H22 V17 H2 Z M3,12 L8,7 M6,17 L16,7 M14,17 L22,9 M20,17 L22,15");

    /// <summary>Gets a square pillar in plan view with a cross.</summary>
    public static Geometry Pillar { get; } = IconGeometries.Create("M5,5 H19 V19 H5 Z M5,5 L19,19 M19,5 L5,19");

    /// <summary>Gets a room outline in plan view with a door gap and swing.</summary>
    public static Geometry FloorPlan { get; } = IconGeometries.Create("M10,21 H3 V3 H21 V21 H17 M3,12 H9 M17,21 V14 M17,14 A7,7 0 0 0 10,21");

    /// <summary>Gets a walkway between two dashed edges with an arrow.</summary>
    public static Geometry Walkway { get; } = IconGeometries.Create("M2,4 H5 M9.5,4 H14.5 M19,4 H22 M2,20 H5 M9.5,20 H14.5 M19,20 H22 M5,12 H19 M15,8 L19,12 L15,16");
}