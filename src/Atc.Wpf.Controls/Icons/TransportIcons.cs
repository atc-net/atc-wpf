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

    /// <summary>Gets a ship.</summary>
    public static Geometry Ship { get; } = IconGeometries.Create("M2,14 H22 L19,20 H5 Z M6,14 V10 H17 V14 M10,10 V5 H13 V10");

    /// <summary>Gets a sailing boat.</summary>
    public static Geometry Sailboat { get; } = IconGeometries.Create("M12,3 V16 M13.5,4 L20,13.5 H13.5 Z M10.5,6 V13.5 H5.5 Z M3,16 H21 L18,20 H6 Z");

    /// <summary>Gets a helicopter.</summary>
    public static Geometry Helicopter { get; } = IconGeometries.Create("M3,4 H17 M10,4 V7 M6,7 H13 C15.5,7 17,9 17,11 C17,13 15.5,15 13,15 H9 C7,15 6,13.5 6,12 Z M17,10.5 H21 M21,8 V12 M8,15 V18 M14,15 V18 M5,18 H17");

    /// <summary>Gets a motorcycle.</summary>
    public static Geometry Motorcycle { get; } = IconGeometries.Create("M2.5,16 A3,3 0 1 1 8.5,16 A3,3 0 1 1 2.5,16 Z M15.5,16 A3,3 0 1 1 21.5,16 A3,3 0 1 1 15.5,16 Z M5.5,16 L9,11 H14 L18.5,16 M14,11 L13,7 H16 M9,11 L7,8 H4 M10,16 H14 L14,11");

    /// <summary>Gets a kick scooter.</summary>
    public static Geometry Kickscooter { get; } = IconGeometries.Create("M3,18 A2,2 0 1 1 7,18 A2,2 0 1 1 3,18 Z M17,18 A2,2 0 1 1 21,18 A2,2 0 1 1 17,18 Z M7,18 H17 M19,18 L16,4 M13,4 H18");

    /// <summary>Gets a tractor.</summary>
    public static Geometry Tractor { get; } = IconGeometries.Create("M2.5,16 A4.5,4.5 0 1 1 11.5,16 A4.5,4.5 0 1 1 2.5,16 Z M16,18 A2.5,2.5 0 1 1 21,18 A2.5,2.5 0 1 1 16,18 Z M4,11.5 V4 H11 L12,11 H20 V15.5 M11.5,16 H16 M16,11 V7");

    /// <summary>Gets an ambulance.</summary>
    public static Geometry Ambulance { get; } = IconGeometries.Create("M2,5 H14 V16 H2 Z M14,9 H18 L21,12.5 V16 H14 M6,16 A2,2 0 1 1 5.99,16 Z M17,16 A2,2 0 1 1 16.99,16 Z M8,7.5 V13.5 M5,10.5 H11");

    /// <summary>Gets a fire engine with a ladder.</summary>
    public static Geometry FireTruck { get; } = IconGeometries.Create("M2,11 H21 V17 H2 Z M15,11 V7 H18.5 L21,11 M3,5 H13 M3,8 H13 M6,5 V8 M10,5 V8 M6,17 A2,2 0 1 1 5.99,17 Z M17,17 A2,2 0 1 1 16.99,17 Z");

    /// <summary>Gets a taxi.</summary>
    public static Geometry Taxi { get; } = IconGeometries.Create("M5,11 L7,6 H17 L19,11 M3,11 H21 V17 H3 Z M6,17 V19 M18,17 V19 M6.5,14 H7.5 M16.5,14 H17.5 M10,6 V3.5 H14 V6");

    /// <summary>Gets a tram.</summary>
    public static Geometry Tram { get; } = IconGeometries.Create("M6,7 H18 V18 H6 Z M6,12 H18 M9,15 H9.1 M15,15 H15.1 M9,3 H15 M12,3 L10,7 M8,18 L6,21 M16,18 L18,21");

    /// <summary>Gets a steering wheel.</summary>
    public static Geometry SteeringWheel { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,9.5 A2.5,2.5 0 1 1 11.99,9.5 Z M3,12 H9.5 M14.5,12 H21 M12,14.5 V21");

    /// <summary>Gets a car with a lightning bolt (electric car).</summary>
    public static Geometry ElectricCar { get; } = IconGeometries.Create("M5,14 L7,10 H17 L19,14 M3,14 H21 V19 H3 Z M6,19 V21 M18,19 V21 M13,2 L10.5,5 H13.5 L11,8");

    /// <summary>Gets a charging station.</summary>
    public static Geometry ChargingStation { get; } = IconGeometries.Create("M4,21 V4 H13 V21 M2,21 H15 M13,9 H15.5 A1.5,1.5 0 0 1 17,10.5 V15 A1.5,1.5 0 0 0 20,15 V7 L18,5 M9.5,7 L7,11.5 H10 L7.5,16");

    /// <summary>Gets a caravan (trailer).</summary>
    public static Geometry Caravan { get; } = IconGeometries.Create("M2,6 H16 C18,6 19,7.5 19,10 V16 H2 Z M5,9 H9 V12 H5 Z M13,9 H16 V16 M8,16 A2,2 0 1 1 7.99,16 Z M19,15 H22");

    /// <summary>Gets a forklift.</summary>
    public static Geometry Forklift { get; } = IconGeometries.Create("M3,11 H12 V17 H3 Z M5,11 V5 H10 L12,11 M15,3 V19 H21 M12,14 H15 M6,17 A2,2 0 1 1 5.99,17 Z");
}