namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for a model railway: track pieces, turnouts, rolling stock, signals, scenery and buildings, controls, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class ModelTrainIcons
{
    /// <summary>Gets a straight piece of track seen from above (layout plan).</summary>
    public static Geometry TrackStraight { get; } = IconGeometries.Create("M2,9 H22 M2,15 H22 M5,6 V18 M12,6 V18 M19,6 V18");

    /// <summary>Gets a curved piece of track seen from above (layout plan).</summary>
    public static Geometry TrackCurve { get; } = IconGeometries.Create("M2,10 A12,12 0 0 1 14,22 M2,4 A18,18 0 0 1 20,22 M5.56,13.19 L9.68,2.99 M8.72,15.28 L16.5,7.5 M10.81,18.44 L21.01,14.32");

    /// <summary>Gets a diagonal piece of track seen from above (layout plan).</summary>
    public static Geometry TrackDiagonal { get; } = IconGeometries.Create("M5,9 H19 M5,15 H19 M7,6 V18 M12,6 V18 M17,6 V18", angleDeg: 45);

    /// <summary>Gets a left-hand turnout (points, layout plan).</summary>
    public static Geometry TurnoutLeft { get; } = IconGeometries.Create("M2,16 H22 M6,16 Q14,16 21,7");

    /// <summary>Gets a right-hand turnout (points, layout plan).</summary>
    public static Geometry TurnoutRight { get; } = IconGeometries.Create("M2,8 H22 M6,8 Q14,8 21,17");

    /// <summary>Gets a three-way turnout (layout plan).</summary>
    public static Geometry ThreeWayTurnout { get; } = IconGeometries.Create("M2,12 H22 M6,12 Q14,12 21,4 M6,12 Q14,12 21,20");

    /// <summary>Gets a diamond crossing (layout plan).</summary>
    public static Geometry Crossing { get; } = IconGeometries.Create("M2,12 H22 M4,5 L20,19");

    /// <summary>Gets a double slip (layout plan).</summary>
    public static Geometry DoubleSlip { get; } = IconGeometries.Create("M2,12 H22 M3,4 L21,20 M6,6.67 Q12,12 18,12 M6,12 Q12,12 18,17.33");

    /// <summary>Gets a buffer stop at the end of a track.</summary>
    public static Geometry BufferStop { get; } = IconGeometries.Create("M2,20 H22 M12,8 H16 V14 H12 Z M8,11 H12 M8,9 V13 M14,14 V20 M16,12 L21,20");

    /// <summary>Gets the end of a track (layout plan).</summary>
    public static Geometry TrackEnd { get; } = IconGeometries.Create("M2,12 H16 M16,6 V18 M20,8 V16");

    /// <summary>Gets a turntable (layout plan).</summary>
    public static Geometry Turntable { get; } = IconGeometries.Create("M12,5 A7,7 0 1 1 11.99,5 Z M7,10 H17 M7,14 H17 M2,12 H5 M19,12 H22 M12,2 V5 M4.93,4.93 L7.05,7.05");

    /// <summary>Gets a transfer table (traverser, layout plan).</summary>
    public static Geometry TransferTable { get; } = IconGeometries.Create("M7,3 H17 V21 H7 Z M2,6 H7 M2,12 H7 M2,18 H7 M17,6 H22 M17,12 H22 M17,18 H22 M9,10 H15 V14 H9 Z");

    /// <summary>Gets a track isolator (section break).</summary>
    public static Geometry Isolator { get; } = IconGeometries.Create("M2,12 H9 M15,12 H22 M9,7 V17 M15,7 V17");

    /// <summary>Gets a track feeder (power connection).</summary>
    public static Geometry Feeder { get; } = IconGeometries.Create("M2,5 H22 M12,5 V11 M6,11 H18 V20 H6 Z M12,13.5 V17.5 M10,15.5 H14");

    /// <summary>Gets a rail on sleepers (side view).</summary>
    public static Geometry Sleepers { get; } = IconGeometries.Create("M2,8 H22 M3,11 H7 V15 H3 Z M10,11 H14 V15 H10 Z M17,11 H21 V15 H17 Z M2,19 H22");

    /// <summary>Gets a steam locomotive.</summary>
    public static Geometry SteamLocomotive { get; } = IconGeometries.Create("M3,16 V10 H14 V5 H21 V16 Z M5,10 V6 H8 V10 M16,7.5 H19 M7,18 H17 M7,16 A2,2 0 1 1 6.99,16 Z M17,16 A2,2 0 1 1 16.99,16 Z");

    /// <summary>Gets a diesel locomotive.</summary>
    public static Geometry DieselLocomotive { get; } = IconGeometries.Create("M3,16 V7 H18 L21,10 V16 Z M16,7 V10 H21 M7,10 V13 M10,10 V13 M13,10 V13 M7,16 A2,2 0 1 1 6.99,16 Z M17,16 A2,2 0 1 1 16.99,16 Z");

    /// <summary>Gets an electric locomotive with a pantograph.</summary>
    public static Geometry ElectricLocomotive { get; } = IconGeometries.Create("M3,16 V8 H21 V16 Z M12,8 L9,5.5 L12,3 M9,3 H15 M6,11 H8 M16,11 H18 M7,16 A2,2 0 1 1 6.99,16 Z M17,16 A2,2 0 1 1 16.99,16 Z");

    /// <summary>Gets a railcar (multiple unit).</summary>
    public static Geometry Railcar { get; } = IconGeometries.Create("M2,16 V10 Q2,7 5,7 H19 Q22,7 22,10 V16 Z M2,10 H22 M8,10 V16 M16,10 V16 M7,16 A2,2 0 1 1 6.99,16 Z M17,16 A2,2 0 1 1 16.99,16 Z");

    /// <summary>Gets a passenger coach.</summary>
    public static Geometry PassengerCar { get; } = IconGeometries.Create("M2,7 H22 V16 H2 Z M5,10 H9 V12 H5 Z M15,10 H19 V12 H15 Z M12,10 V16 M7,16 A2,2 0 1 1 6.99,16 Z M17,16 A2,2 0 1 1 16.99,16 Z");

    /// <summary>Gets a covered freight wagon (boxcar).</summary>
    public static Geometry FreightWagon { get; } = IconGeometries.Create("M3,6 H21 V16 H3 Z M10,6 V16 M14,6 V16 M7,16 A2,2 0 1 1 6.99,16 Z M17,16 A2,2 0 1 1 16.99,16 Z");

    /// <summary>Gets a tank wagon.</summary>
    public static Geometry TankWagon { get; } = IconGeometries.Create("M7,6 H17 A4,4 0 0 1 17,14 H7 A4,4 0 0 1 7,6 Z M11,6 V4 H13 V6 M3,16 H21 M7,16 A2,2 0 1 1 6.99,16 Z M17,16 A2,2 0 1 1 16.99,16 Z");

    /// <summary>Gets a flat wagon.</summary>
    public static Geometry FlatWagon { get; } = IconGeometries.Create("M2,13 H22 V16 H2 Z M4,13 V8 M20,13 V8 M7,16 A2,2 0 1 1 6.99,16 Z M17,16 A2,2 0 1 1 16.99,16 Z");

    /// <summary>Gets a hopper wagon.</summary>
    public static Geometry Hopper { get; } = IconGeometries.Create("M3,6 H21 L18,15 H6 Z M3,16 H21 M9,6 V12 M15,6 V12 M7,16 A2,2 0 1 1 6.99,16 Z M17,16 A2,2 0 1 1 16.99,16 Z");

    /// <summary>Gets a caboose (brake van).</summary>
    public static Geometry Caboose { get; } = IconGeometries.Create("M3,9 H21 V16 H3 Z M9,9 V5 H15 V9 M7,12 H8 M16,12 H17 M7,16 A2,2 0 1 1 6.99,16 Z M17,16 A2,2 0 1 1 16.99,16 Z");

    /// <summary>Gets a container wagon.</summary>
    public static Geometry ContainerWagon { get; } = IconGeometries.Create("M3,6 H21 V13 H3 Z M7.5,8.5 V10.5 M12,8.5 V10.5 M16.5,8.5 V10.5 M2,16 H22 M7,16 A2,2 0 1 1 6.99,16 Z M17,16 A2,2 0 1 1 16.99,16 Z");

    /// <summary>Gets a main signal with two lamps.</summary>
    public static Geometry SignalMain { get; } = IconGeometries.Create("M8,2 H16 V15 H8 Z M12,4.5 A1,1 0 1 1 11.99,4.5 Z M12,10 A1,1 0 1 1 11.99,10 Z M12,15 V21 M9,21 H15");

    /// <summary>Gets a distant signal.</summary>
    public static Geometry SignalDistant { get; } = IconGeometries.Create("M12,2 A6,6 0 1 1 11.99,2 Z M9.5,8 H9.6 M14.5,8 H14.6 M12,14 V21 M9,21 H15");

    /// <summary>Gets a shunting signal (dwarf signal).</summary>
    public static Geometry SignalShunting { get; } = IconGeometries.Create("M3,21 H21 M7,21 V14 A5,5 0 0 1 17,14 V21 M10,17.5 H10.1 M14,13.5 H14.1");

    /// <summary>Gets a semaphore signal showing stop.</summary>
    public static Geometry Semaphore { get; } = IconGeometries.Create("M6,3 V21 M3,21 H9 M6,5 H21 V9 H6 M17,5 V9");

    /// <summary>Gets a semaphore signal showing clear (arm raised).</summary>
    public static Geometry SemaphoreClear { get; } = IconGeometries.Create("M6,3 V21 M3,21 H9 M3.17,9.17 L10.95,1.39 L13.78,4.22 L6,12 M8.12,4.22 L10.95,7.05");

    /// <summary>Gets a level crossing sign (crossbuck).</summary>
    public static Geometry LevelCrossing { get; } = IconGeometries.Create("M4,4 L20,14 M4,14 L20,4 M12,9 V21 M9,21 H15");

    /// <summary>Gets a level crossing barrier.</summary>
    public static Geometry Barrier { get; } = IconGeometries.Create("M5,7 V21 M2,21 H8 M5,8 H21 V12 H5 M10,8 L12,12 M15,8 L17,12");

    /// <summary>Gets a traffic light.</summary>
    public static Geometry TrafficLight { get; } = IconGeometries.Create("M7,2 H17 V19 H7 Z M12,4 A1.5,1.5 0 1 1 11.99,4 Z M12,9 A1.5,1.5 0 1 1 11.99,9 Z M12,14 A1.5,1.5 0 1 1 11.99,14 Z M12,19 V22");

    /// <summary>Gets a railway station building.</summary>
    public static Geometry Station { get; } = IconGeometries.Create("M2,21 H22 M4,21 V10 M20,21 V10 M2,10 L6,5 H18 L22,10 Z M12,11.5 A2,2 0 1 1 11.99,11.5 Z M10,21 V18.5 H14 V21");

    /// <summary>Gets a station platform with a canopy.</summary>
    public static Geometry Platform { get; } = IconGeometries.Create("M2,7 L12,4 L22,7 Z M6,7 V14 M18,7 V14 M2,14 H22 V19 H2 Z");

    /// <summary>Gets an engine shed.</summary>
    public static Geometry EngineShed { get; } = IconGeometries.Create("M2,9 L12,3 L22,9 M4,8 V21 M20,8 V21 M7,21 V12 H17 V21 M12,12 V21");

    /// <summary>Gets a railway water tower.</summary>
    public static Geometry WaterTower { get; } = IconGeometries.Create("M6,3 H18 V10 H6 Z M8,10 L6,21 M16,10 L18,21 M7,15.5 H17 M18,6 H21 V11");

    /// <summary>Gets a signal box.</summary>
    public static Geometry SignalBox { get; } = IconGeometries.Create("M2,8 L12,3 L22,8 Z M4,8 V21 H20 V8 M4,14 H20 M7,10.5 H17 M10,21 V17 H14 V21");

    /// <summary>Gets a factory with a chimney.</summary>
    public static Geometry Factory { get; } = IconGeometries.Create("M2,21 V11 L7,8 V11 L12,8 V11 H16 V3 H20 V21 Z M6,15.5 H6.1 M10,15.5 H10.1 M14,15.5 H14.1");

    /// <summary>Gets a row of houses.</summary>
    public static Geometry Houses { get; } = IconGeometries.Create("M2,21 V11 L7,6 L12,11 V21 M12,13 L17,8 L22,13 V21 M2,21 H22 M7,14 H7.1 M17,16 H17.1 M6,21 V18 H8 V21");

    /// <summary>Gets a barn.</summary>
    public static Geometry Barn { get; } = IconGeometries.Create("M3,21 V11 L6,6 L12,3 L18,6 L21,11 V21 Z M8,21 V14 H16 V21 M8,14 L16,21 M16,14 L8,21");

    /// <summary>Gets a windmill.</summary>
    public static Geometry Windmill { get; } = IconGeometries.Create("M9,21 L10.5,10 H13.5 L15,21 M12,9 L5,2 M12,9 L19,2 M12,9 L5,16 M12,9 L19,16 M7,21 H17");

    /// <summary>Gets a truss bridge.</summary>
    public static Geometry Bridge { get; } = IconGeometries.Create("M2,16 H22 M4,16 V9 H20 V16 M4,16 L8,9 L12,16 L16,9 L20,16 M6,16 V21 M18,16 V21");

    /// <summary>Gets a viaduct with arches.</summary>
    public static Geometry Viaduct { get; } = IconGeometries.Create("M2,5 H22 M2,9 H22 M2,9 V21 M22,9 V21 M6,21 V15 A3,3 0 0 1 12,15 V21 M12,21 V15 A3,3 0 0 1 18,15 V21");

    /// <summary>Gets a tunnel portal.</summary>
    public static Geometry Tunnel { get; } = IconGeometries.Create("M2,21 C3,10 7,4 12,4 C17,4 21,10 22,21 M7,21 V15 A5,5 0 0 1 17,15 V21 M2,21 H7 M17,21 H22");

    /// <summary>Gets a mountain.</summary>
    public static Geometry Mountain { get; } = IconGeometries.Create("M2,20 L9,6 L13,13 L16,9 L22,20 Z M6.5,11 L9,12.5 L11,10");

    /// <summary>Gets rolling hills.</summary>
    public static Geometry Hill { get; } = IconGeometries.Create("M2,20 H22 M2,17 C5,9 11,9 14,14 C16,11 20,11 22,15");

    /// <summary>Gets a deciduous tree.</summary>
    public static Geometry DeciduousTree { get; } = IconGeometries.Create("M12,3 A6.5,6.5 0 1 1 11.99,3 Z M12,13 V21 M12,16 L15,13 M9,21 H15");

    /// <summary>Gets a pine tree (conifer).</summary>
    public static Geometry PineTree { get; } = IconGeometries.Create("M12,2 L7,8 H10 L5,14 H8 L4,18 H20 L16,14 H19 L14,8 H17 Z M12,18 V22");

    /// <summary>Gets a bush (shrub).</summary>
    public static Geometry Bush { get; } = IconGeometries.Create("M5,18 C2,18 2,13 5,13 C5,9 10,7 12,10 C14,7 19,9 19,13 C22,13 22,18 19,18 Z M2,21 H22");

    /// <summary>Gets a pond (lake).</summary>
    public static Geometry Pond { get; } = IconGeometries.Create("M3,12 C3,5 21,6 21,12 C21,18 3,19 3,12 Z M8,12 Q10,10 12,12 Q14,14 16,12");

    /// <summary>Gets a river (layout plan).</summary>
    public static Geometry River { get; } = IconGeometries.Create("M5,2 C2,8 12,14 8,22 M14,2 C11,8 21,14 17,22");

    /// <summary>Gets a straight road piece seen from above (layout plan).</summary>
    public static Geometry RoadPiece { get; } = IconGeometries.Create("M2,5 H22 M2,19 H22 M3,12 H6 M10.5,12 H13.5 M18,12 H21");

    /// <summary>Gets a fence.</summary>
    public static Geometry Fence { get; } = IconGeometries.Create("M3,21 V7 L5,5 L7,7 V21 M10,21 V7 L12,5 L14,7 V21 M17,21 V7 L19,5 L21,7 V21 M7,10 H10 M14,10 H17 M7,16 H10 M14,16 H17");

    /// <summary>Gets a lamp post (lantern).</summary>
    public static Geometry LampPost { get; } = IconGeometries.Create("M9,21 H15 M12,21 V10 M9,3 H15 L14,8 H10 Z M10,10 H14 M12,3 V2");

    /// <summary>Gets an overhead line (catenary).</summary>
    public static Geometry Catenary { get; } = IconGeometries.Create("M4,21 V3 M20,21 V3 M4,5 Q12,11 20,5 M4,13 H20 M8,7.25 V13 M12,8 V13 M16,7.25 V13");

    /// <summary>Gets a crane.</summary>
    public static Geometry Crane { get; } = IconGeometries.Create("M7,21 V4 M4,21 H10 M3,6 H21 M7,3 L3,6 M7,3 L21,6 M18,6 V12 M16,12 H20 M18,12 V15 Q18,17 16,16.5");

    /// <summary>Gets a bench.</summary>
    public static Geometry Bench { get; } = IconGeometries.Create("M4,5 H20 V10 H4 Z M2,14 H22 M5,10 V20 M19,10 V20");

    /// <summary>Gets a throttle (speed control knob).</summary>
    public static Geometry Throttle { get; } = IconGeometries.Create("M12,8 A6,6 0 1 1 11.99,8 Z M12,14 L15,10 M4.01,11.09 L2.6,10.58 M7.12,7.04 L6.26,5.81 M12,5.5 L12,4 M16.88,7.04 L17.74,5.81 M19.99,11.09 L21.4,10.58");

    /// <summary>Gets a decoder (locomotive electronics).</summary>
    public static Geometry Decoder { get; } = IconGeometries.Create("M2,8 H13 V16 H2 Z M5,11 H10 V13 H5 Z M13,10 H17 M13,14 H17 M17,8 H22 V16 H17 Z");

    /// <summary>Gets two wagons coupled.</summary>
    public static Geometry Coupling { get; } = IconGeometries.Create("M2,7 H8 V17 H2 M22,7 H16 V17 H22 M8,12 H16");

    /// <summary>Gets two wagons uncoupled.</summary>
    public static Geometry Uncoupling { get; } = IconGeometries.Create("M2,7 H6 V17 H2 M22,7 H18 V17 H22 M6,12 H8 M16,12 H18 M10,12 H14");

    /// <summary>Gets headlights.</summary>
    public static Geometry Headlights { get; } = IconGeometries.Create("M10,6 A6,6 0 0 0 10,18 Z M13,7 H21 M13,12 H21 M13,17 H21");

    /// <summary>Gets a horn.</summary>
    public static Geometry Horn { get; } = IconGeometries.Create("M3,8 V16 M3,10 H9 C13,10 16,8 19,5 V19 C16,16 13,14 9,14 H3");

    /// <summary>Gets smoke from a chimney.</summary>
    public static Geometry Smoke { get; } = IconGeometries.Create("M6,15 H12 M7,15 V21 M11,15 V21 M10,8 A2.5,2.5 0 1 1 9.99,8 Z M15.5,4 A2,2 0 1 1 15.49,4 Z M19.5,2.25 A1.25,1.25 0 1 1 19.49,2.25 Z");

    /// <summary>Gets the driving direction of a locomotive.</summary>
    public static Geometry Direction { get; } = IconGeometries.Create("M3,12 V4 H16 L19,7 V12 Z M3,18 H21 M17,14 L21,18 L17,22");

    /// <summary>Gets an emergency stop button.</summary>
    public static Geometry EmergencyStop { get; } = IconGeometries.Create("M5,11 A7,7 0 0 1 19,11 Z M9,11 V15 M15,11 V15 M4,15 H20 V20 H4 Z");
}