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
    public static Geometry TurnoutLeft { get; } = IconGeometries.Create("M2,16 H22 M6,16 Q11,16 21,6");

    /// <summary>Gets a right-hand turnout (points, layout plan).</summary>
    public static Geometry TurnoutRight { get; } = IconGeometries.Create("M2,8 H22 M6,8 Q11,8 21,18");

    /// <summary>Gets a three-way turnout (layout plan).</summary>
    public static Geometry ThreeWayTurnout { get; } = IconGeometries.Create("M2,12 H22 M6,12 Q14,12 21,4 M6,12 Q14,12 21,20");

    /// <summary>Gets a diamond crossing (layout plan).</summary>
    public static Geometry Crossing { get; } = IconGeometries.Create("M2,12 H22 M4,5 L20,19");

    /// <summary>Gets a double slip (layout plan).</summary>
    public static Geometry DoubleSlip { get; } = IconGeometries.Create("M2,12 H22 M2,6 L22,18 M2,6 C6,8.4 9,8 12,8 C15,8 18,12 22,12 M2,12 C6,12 9,16 12,16 C15,16 18,15.6 22,18");

    /// <summary>Gets a buffer stop at the end of a track.</summary>
    public static Geometry BufferStop { get; } = IconGeometries.Create("M2,20 H22 M10,20 V9 H14 L20,20 M5,11 H10 M5,9 V13");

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
    public static Geometry Catenary { get; } = IconGeometries.Create("M4,20 V3 M4,5 H17 M14,5 V10 M8,10 H22 M2,20 H22 M9,20 V22 M15,20 V22 M21,20 V22");

    /// <summary>Gets a crane.</summary>
    public static Geometry Crane { get; } = IconGeometries.Create("M7,21 V4 M4,21 H10 M3,6 H21 M7,3 L3,6 M7,3 L21,6 M18,6 V12 M16,12 H20 M18,12 V15 Q18,17 16,16.5");

    /// <summary>Gets a bench.</summary>
    public static Geometry Bench { get; } = IconGeometries.Create("M4,5 H20 V10 H4 Z M2,14 H22 M5,10 V20 M19,10 V20");

    /// <summary>Gets a throttle (speed control knob).</summary>
    public static Geometry Throttle { get; } = IconGeometries.Create("M12,8 A6,6 0 1 1 11.99,8 Z M12,14 L15,10 M4.01,11.09 L2.6,10.58 M7.12,7.04 L6.26,5.81 M12,5.5 L12,4 M16.88,7.04 L17.74,5.81 M19.99,11.09 L21.4,10.58");

    /// <summary>Gets a decoder (locomotive electronics).</summary>
    public static Geometry Decoder { get; } = IconGeometries.Create("M2,6 H14 V18 H2 Z M5,9 H11 V15 H5 Z M14,8 C17,8 17,5 21,5 M14,12 H21 M14,16 C17,16 17,19 21,19");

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
    public static Geometry Direction { get; } = IconGeometries.Create("M2,14 V6 H12 L16,10 V14 Z M11,6 V10 H16 M5,9 V11 M8,9 V11 M5,14 A1.5,1.5 0 1 1 4.99,14 Z M13,14 A1.5,1.5 0 1 1 12.99,14 Z M2,18.5 H16 M18.5,7 L22,10.5 L18.5,14");

    /// <summary>Gets an emergency stop button.</summary>
    public static Geometry EmergencyStop { get; } = IconGeometries.Create("M5,11 A7,7 0 0 1 19,11 Z M9,11 V15 M15,11 V15 M4,15 H20 V20 H4 Z");

    /// <summary>Gets a digital command station (control unit with a display and a knob).</summary>
    public static Geometry CommandStation { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M6,7 H11 V11 H6 Z M6.5,16 H6.6 M10,16 H10.1 M16,9.5 A2.5,2.5 0 1 1 15.99,9.5 Z M16,12 V10.5");

    /// <summary>Gets a booster (track power amplifier).</summary>
    public static Geometry Booster { get; } = IconGeometries.Create("M3,5 H21 V17 H3 Z M14.1,7.5 L9,11 H15 L9.9,14.5 M7,17 V21 M17,17 V21");

    /// <summary>Gets track power on (rails with a lightning bolt).</summary>
    public static Geometry TrackPower { get; } = IconGeometries.Create("M2,16 H22 M2,21 H22 M5,16 V21 M19,16 V21 M14.45,2 L8.5,7.5 H15.5 L9.55,13");

    /// <summary>Gets track power off.</summary>
    public static Geometry TrackPowerOff { get; } = IconGeometries.Create("M2,16 H22 M2,21 H22 M5,16 V21 M19,16 V21 M14.45,2 L8.5,7.5 H15.5 L9.55,13 M3,3 L21,21");

    /// <summary>Gets a short circuit between the two rails.</summary>
    public static Geometry ShortCircuit { get; } = IconGeometries.Create("M2,4 H22 M2,20 H22 M14,4 L8,12 H16 L10,20");

    /// <summary>Gets a current overload (meter needle past the limit).</summary>
    public static Geometry Overload { get; } = IconGeometries.Create("M3,18 A9,9 0 0 1 21,18 M12,18 L19,12 M12,18 H12.1 M3,21 H21 M9.26,9 L6.2,12 H9.8 L6.74,15");

    /// <summary>Gets an overheated booster (box with a thermometer).</summary>
    public static Geometry OverTemperature { get; } = IconGeometries.Create("M2,9 H13 V20 H2 Z M8.9,11.5 L5.5,14.5 H9.5 L6.1,17.5 M16,15 V5 A2,2 0 0 1 20,5 V15 A3,3 0 1 1 16,15 Z");

    /// <summary>Gets a programming track (short track with a pen).</summary>
    public static Geometry ProgrammingTrack { get; } = IconGeometries.Create("M2,16 H22 M2,21 H22 M6,16 V21 M12,16 V21 M18,16 V21 M17,2 L20,5 L12,13 H9 V10 Z");

    /// <summary>Gets reading a decoder configuration variable (CV).</summary>
    public static Geometry CvRead { get; } = IconGeometries.Create("M3,7 H13 V17 H3 Z M6,4 V7 M10,4 V7 M6,17 V20 M10,17 V20 M15,12 H21 M18,9 L21,12 L18,15");

    /// <summary>Gets writing a decoder configuration variable (CV).</summary>
    public static Geometry CvWrite { get; } = IconGeometries.Create("M3,7 H13 V17 H3 Z M6,4 V7 M10,4 V7 M6,17 V20 M10,17 V20 M22,12 H16 M19,9 L16,12 L19,15");

    /// <summary>Gets an occupancy sensor (track with a feedback contact).</summary>
    public static Geometry OccupancySensor { get; } = IconGeometries.Create("M2,15 H22 M2,21 H22 M5,15 V21 M19,15 V21 M12,18 H12.1 M9.03,10.32 A4,4 0 0 1 14.97,10.32 M6.05,7.65 A8,8 0 0 1 17.95,7.65");

    /// <summary>Gets a block section (track diagram).</summary>
    public static Geometry Block { get; } = IconGeometries.Create("M2,12 H5 M19,12 H22 M5,5 H19 V19 H5 Z");

    /// <summary>Gets a free block section.</summary>
    public static Geometry BlockFree { get; } = IconGeometries.Create("M2,12 H5 M19,12 H22 M5,5 H19 V19 H5 Z M8.5,12 L11,14.5 L15.5,9.5");

    /// <summary>Gets an occupied block section (a train in the block).</summary>
    public static Geometry BlockOccupied { get; } = IconGeometries.Create("M2,12 H5 M19,12 H22 M5,5 H19 V19 H5 Z M8,8.5 H16 V13.5 H8 Z M10,16 H10.1 M14,16 H14.1");

    /// <summary>Gets a reserved block section.</summary>
    public static Geometry BlockReserved { get; } = IconGeometries.Create("M2,12 H5 M19,12 H22 M5,5 H19 V19 H5 Z M9,11 H15 V15.5 H9 Z M10.5,11 V9.5 A1.5,1.5 0 0 1 13.5,9.5 V11");

    /// <summary>Gets a train route (track path from a start to an end).</summary>
    public static Geometry Route { get; } = IconGeometries.Create("M4.5,14.5 A2.5,2.5 0 1 1 4.49,14.5 Z M7,17 H22 M10,17 L15,7 H21 M18,4 L21,7 L18,10");

    /// <summary>Gets a locked route (interlocked).</summary>
    public static Geometry RouteLocked { get; } = IconGeometries.Create("M4.5,10.5 A2.5,2.5 0 1 1 4.49,10.5 Z M7,13 H11 M8.5,13 L12.5,5 H20 M17.5,2.5 L20,5 L17.5,7.5 M14,16.5 H20 V21 H14 Z M15.5,16.5 V15 A1.5,1.5 0 0 1 18.5,15 V16.5");

    /// <summary>Gets an interlocking lever frame.</summary>
    public static Geometry Interlocking { get; } = IconGeometries.Create("M2,18 H22 M4,21 H20 M6,18 V6 M4.5,6 H7.5 M11,18 V6 M9.5,6 H12.5 M16,18 L19.5,7 M18,6.5 L21,7.5");

    /// <summary>Gets a switchboard (track diagram panel with buttons).</summary>
    public static Geometry Switchboard { get; } = IconGeometries.Create("M2,4 H22 V20 H2 Z M5,11 H19 M9,11 L12.5,7.5 H19 M7,16 H7.1 M12,16 H12.1 M17,16 H17.1");

    /// <summary>Gets a feedback module (occupancy reporting bus module with LEDs).</summary>
    public static Geometry FeedbackModule { get; } = IconGeometries.Create("M3,4 H21 V16 H3 Z M7.5,8.5 H7.6 M12,8.5 H12.1 M16.5,8.5 H16.6 M7,12.5 H17 M6,16 V20 M10,16 V20 M14,16 V20 M18,16 V20");

    /// <summary>Gets a switch decoder (turnout decoder).</summary>
    public static Geometry SwitchDecoder { get; } = IconGeometries.Create("M3,3 H21 V16 H3 Z M6,12.5 H18 M8.5,12.5 Q12.5,12.5 16,7 M6,16 V20 M10,16 V20 M14,16 V20 M18,16 V20");

    /// <summary>Gets RailCom (a locomotive reporting back over the rails).</summary>
    public static Geometry RailCom { get; } = IconGeometries.Create("M2,14 V6 H11 L14,9 V14 Z M5,13 A2,2 0 1 1 4.99,13 Z M11,13 A2,2 0 1 1 10.99,13 Z M2,19.5 H22 M15.87,9.99 A3.5,3.5 0 0 1 15.87,14.01 M18.73,7.98 A7,7 0 0 1 18.73,16.02");

    /// <summary>Gets a transponder tag (identifies a locomotive).</summary>
    public static Geometry Transponder { get; } = IconGeometries.Create("M4,12 H20 V21 H4 Z M7,15 H11 V18 H7 Z M9,7.5 A4,4 0 0 1 15,7.5 M6,4.5 A8,8 0 0 1 18,4.5");

    /// <summary>Gets a fast clock (model time).</summary>
    public static Geometry FastClock { get; } = IconGeometries.Create("M14,4.5 A7.5,7.5 0 1 1 13.99,4.5 Z M14,8 V12 L16.5,14 M2,8 H4.5 M2,12 H4 M2,16 H4.5");

    /// <summary>Gets a timetable.</summary>
    public static Geometry Timetable { get; } = IconGeometries.Create("M3,15 V6 Q3,3 6,3 H9 Q12,3 12,6 V15 Z M5,6 H10 V9 H5 Z M5.5,12.5 H5.6 M9.5,12.5 H9.6 M4.5,20 L6,15 M10.5,20 L9,15 M15,4 H21 M15,9.33 H21 M15,14.67 H21 M15,20 H21");

    /// <summary>Gets a shuttle train (back and forth).</summary>
    public static Geometry Shuttle { get; } = IconGeometries.Create("M4,10 V6 Q4,3 7,3 H17 Q20,3 20,6 V10 Z M4,6.5 H20 M8,9.5 A1.5,1.5 0 1 1 7.99,9.5 Z M16,9.5 A1.5,1.5 0 1 1 15.99,9.5 Z M3,18 H21 M6,15 L3,18 L6,21 M18,15 L21,18 L18,21");

    /// <summary>Gets a train in automatic operation.</summary>
    public static Geometry AutoTrain { get; } = IconGeometries.Create("M2,17 V5 H19 L22,8 V17 Z M8.5,14.5 L12,8 L15.5,14.5 M9.8,12.2 H14.2 M7,16 A2,2 0 1 1 6.99,16 Z M17,16 A2,2 0 1 1 16.99,16 Z");

    /// <summary>Gets a ghost train (occupancy without a known train).</summary>
    public static Geometry GhostTrain { get; } = IconGeometries.Create("M6,18 V9 A6,6 0 0 1 18,9 V18 L16,16.5 L14,18 L12,16.5 L10,18 L8,16.5 Z M10,9.5 H10.1 M14,9.5 H14.1 M2,21 H22");

    /// <summary>Gets a train number board.</summary>
    public static Geometry TrainNumber { get; } = IconGeometries.Create("M9,2 V9 M14,2 V9 M6.5,4 H16.5 M6.5,7 H16.5 M3,18 V12 H15 L19,16 V18 Z M14,12 V16 H19 M6,14.5 V15.5 M9,14.5 V15.5 M6.5,18 A1.5,1.5 0 1 1 6.49,18 Z M15.5,18 A1.5,1.5 0 1 1 15.49,18 Z");

    /// <summary>Gets taking over a locomotive from another throttle.</summary>
    public static Geometry Takeover { get; } = IconGeometries.Create("M13,3 H20 V21 H13 Z M16.5,6 A2,2 0 1 1 16.49,6 Z M15.5,13.5 H15.6 M18,13.5 H18.1 M15.5,17 H15.6 M18,17 H18.1 M3,18 V14 Q3,10 7,10 H10 M8,7.5 L10.5,10 L8,12.5");

    /// <summary>Gets a locomotive in use (reserved by a throttle).</summary>
    public static Geometry LocoInUse { get; } = IconGeometries.Create("M2,11 V4 H12 L15,7 V11 Z M5.5,10 A1.5,1.5 0 1 1 5.49,10 Z M11.5,10 A1.5,1.5 0 1 1 11.49,10 Z M15,16.5 H21 V21.5 H15 Z M16.5,16.5 V15 A1.5,1.5 0 0 1 19.5,15 V16.5");

    /// <summary>Gets a handheld throttle (wireless controller).</summary>
    public static Geometry HandheldThrottle { get; } = IconGeometries.Create("M7,2 H17 Q19,2 19,4 V20 Q19,22 17,22 H7 Q5,22 5,20 V4 Q5,2 7,2 Z M12,5 A3,3 0 1 1 11.99,5 Z M9,15 H9.1 M12,15 H12.1 M15,15 H15.1 M9,18.5 H9.1 M12,18.5 H12.1 M15,18.5 H15.1");

    /// <summary>Gets a layout simulator (train on a screen).</summary>
    public static Geometry Simulator { get; } = IconGeometries.Create("M2,3 H22 V17 H2 Z M12,17 V20 M8,21 H16 M5,13.5 H19 M6,11 V7 H15 L17,9 V11 Z");

    /// <summary>Gets commissioning (clipboard with a track diagram).</summary>
    public static Geometry Commissioning { get; } = IconGeometries.Create("M9,4 H5 V21 H19 V4 H15 M9,2 H15 V6 H9 Z M8,16.5 H16 M9.5,16.5 Q13,16.5 16,10.5 M8,11 H11");

    /// <summary>Gets wiring between two terminal blocks.</summary>
    public static Geometry Wiring { get; } = IconGeometries.Create("M2,4 H7 V20 H2 Z M17,4 H22 V20 H17 Z M4.5,8 H4.6 M4.5,16 H4.6 M19.5,8 H19.6 M19.5,16 H19.6 M7,8 C12,8 12,16 17,16 M7,16 C12,16 12,8 17,8");

    /// <summary>Gets a bill of materials (parts list with a turnout).</summary>
    public static Geometry BillOfMaterials { get; } = IconGeometries.Create("M4,2 H20 V22 H4 Z M7,9 H17 M9,9 Q12.5,9 16,5.5 M7,13.5 H17 M7,17.5 H13");

    /// <summary>Gets a raised pantograph touching the overhead wire.</summary>
    public static Geometry Pantograph { get; } = IconGeometries.Create("M2,3 H22 M2,21 H22 M7,21 V19 H17 V21 M10,19 L16,12 L10,6 M5,6 H15");

    /// <summary>Gets a lowered pantograph, folded away from the overhead wire.</summary>
    public static Geometry PantographDown { get; } = IconGeometries.Create("M2,3 H22 M2,21 H22 M7,21 V19 H17 V21 M9,17 L19,15 L9,13 M4,13 H14");

    /// <summary>Gets a locomotive bell hanging in its yoke.</summary>
    public static Geometry Bell { get; } = IconGeometries.Create("M12,4 C9.5,4 8.5,6 8.5,9 C8.5,12 8,14 6,15 H18 C16,14 15.5,12 15.5,9 C15.5,6 14.5,4 12,4 Z M12,18.5 H12.1 M8,10 H5 V21 M16,10 H19 V21 M3,21 H21");

    /// <summary>Gets a steam whistle on its pipe, blowing.</summary>
    public static Geometry Whistle { get; } = IconGeometries.Create("M9,3 H15 V10 H9 Z M10,12.5 H14 M12,12.5 V21 M8,21 H16 M12,17 H17 M5,3 Q3,5.5 5,8 Q7,10.5 5,13 M19,3 Q21,5.5 19,8 Q17,10.5 19,13");

    /// <summary>Gets a sand box dropping sand in front of a wheel onto the rail.</summary>
    public static Geometry Sander { get; } = IconGeometries.Create("M3,3 H11 V7 L9,9 H5 L3,7 Z M7,9 V12 L10,15 M10,18 H10.1 M7.5,19 H7.6 M16,9 A5,5 0 1 1 15.99,9 Z M2,21 H22");

    /// <summary>Gets an air pump (compressor) blowing air.</summary>
    public static Geometry AirPump { get; } = IconGeometries.Create("M4,10 H11 V21 H4 Z M7.5,10 V4 M4,4 H11 M11,17 H14 C16,17 16,12 18,12 M19.5,8.5 L21,7 M20,12 H22 M19.5,15.5 L21,17");

    /// <summary>Gets a water pump with a drop at its outlet.</summary>
    public static Geometry WaterPump { get; } = IconGeometries.Create("M9,7 A6,6 0 1 1 8.99,7 Z M9,11.5 A1.5,1.5 0 1 1 8.99,11.5 Z M9,7 H18 V9 M18,12.5 L20.3,16 A2.6,2.6 0 1 1 15.7,16 Z");

    /// <summary>Gets cylinder drain cocks blowing steam.</summary>
    public static Geometry DrainValve { get; } = IconGeometries.Create("M6,3 H18 V10 H6 Z M9,10 V13 M15,10 V13 M8,16 Q5,17 6,19 Q7,21 3,21.5 M16,16 Q19,17 18,19 Q17,21 21,21.5 M12,16 Q10.5,18 12,19.5 Q13.5,21 12,22");

    /// <summary>Gets a safety valve blowing off steam.</summary>
    public static Geometry SteamBlowOff { get; } = IconGeometries.Create("M2,21 H22 M10,21 V14 M14,21 V14 M8,14 H16 M12,11 V3 M9,11 L6,5 M15,11 L18,5");

    /// <summary>Gets a throttle lever notching up.</summary>
    public static Geometry NotchUp { get; } = IconGeometries.Create("M18,20 V5 M15,8 L18,5 L21,8 M10,20 V10 M10,4.5 A2.5,2.5 0 1 1 9.99,4.5 Z M6,20 H14 M3,8 H5 M3,12 H5 M3,16 H5");

    /// <summary>Gets a throttle lever notching down.</summary>
    public static Geometry NotchDown { get; } = IconGeometries.Create("M18,4 V19 M15,16 L18,19 L21,16 M10,20 V10 M10,4.5 A2.5,2.5 0 1 1 9.99,4.5 Z M6,20 H14 M3,8 H5 M3,12 H5 M3,16 H5");

    /// <summary>Gets a small centre-cab shunting locomotive.</summary>
    public static Geometry Shunter { get; } = IconGeometries.Create("M2,16 V11 H7 V6 H17 V11 H22 V16 Z M10,8.5 H14 M6,16 A2,2 0 1 1 5.99,16 Z M18,16 A2,2 0 1 1 17.99,16 Z");

    /// <summary>Gets shunting mode: a shunting locomotive moving back and forth slowly.</summary>
    public static Geometry ShuntingMode { get; } = IconGeometries.Create("M3,12 V8 H7 V4 H17 V8 H21 V12 Z M3,18 H21 M6,15 L3,18 L6,21 M18,15 L21,18 L18,21");

    /// <summary>Gets acceleration and braking delay (momentum): a speed ramp.</summary>
    public static Geometry Momentum { get; } = IconGeometries.Create("M2,19 H6 C12,19 12,5 18,5 H22");

    /// <summary>Gets acceleration and braking delay switched off.</summary>
    public static Geometry MomentumOff { get; } = IconGeometries.Create("M2,19 H6 C12,19 12,5 18,5 H22 M3,3 L21,21");

    /// <summary>Gets a brake shoe pressing on a wheel, with sound.</summary>
    public static Geometry BrakeSound { get; } = IconGeometries.Create("M8,7 A5,5 0 1 1 7.99,7 Z M8,12 H8.1 M13.73,7.98 A7,7 0 0 1 13.73,16.02 M17,9 A4,4 0 0 1 17,15 M20,6.5 A7.5,7.5 0 0 1 20,17.5 M2,20 H14");

    /// <summary>Gets a handbrake wheel on its post.</summary>
    public static Geometry Handbrake { get; } = IconGeometries.Create("M12,3 A6,6 0 1 1 11.99,3 Z M6,9 H18 M12,3 V21 M8,21 H16");

    /// <summary>Gets two couplers knocking together, with sound.</summary>
    public static Geometry CouplerSound { get; } = IconGeometries.Create("M2,10 H8 V20 H2 M22,10 H16 V20 H22 M8,15 H16 M12,3 V7 M8,4 L9.5,7 M16,4 L14.5,7");

    /// <summary>Gets two buffers knocking together, with sound.</summary>
    public static Geometry BufferSound { get; } = IconGeometries.Create("M2,15 H10 M10,10 V20 M2,12 H5 V18 H2 M22,15 H14 M14,10 V20 M22,12 H19 V18 H22 M12,3 V6.5 M8,4 L9.5,7 M16,4 L14.5,7");

    /// <summary>Gets a lamp lit inside a locomotive cab.</summary>
    public static Geometry CabLight { get; } = IconGeometries.Create("M4,21 V9 L8,4 H16 L20,9 V21 Z M12,4 V7 M9,10 A3,3 0 0 1 15,10 Z M12,13.5 V16 M8.5,13 L7,15 M15.5,13 L17,15");

    /// <summary>Gets a passenger coach with its interior lights on.</summary>
    public static Geometry InteriorLight { get; } = IconGeometries.Create("M2,9 H22 V18 H2 Z M5,12 H8 V15 H5 Z M10.5,12 H13.5 V15 H10.5 Z M16,12 H19 V15 H16 Z M7,6 L6,4 M12,6 V3.5 M17,6 L18,4");

    /// <summary>Gets the two tail lamps on the end of a vehicle.</summary>
    public static Geometry MarkerLights { get; } = IconGeometries.Create("M4,3 H20 V17 H4 Z M8,11 A1.5,1.5 0 1 1 7.99,11 Z M16,11 A1.5,1.5 0 1 1 15.99,11 Z M2,20 H22");

    /// <summary>Gets dimmed headlights (low beam).</summary>
    public static Geometry LowBeam { get; } = IconGeometries.Create("M10,6 A6,6 0 0 0 10,18 Z M13,7 L20,9.5 M13,12 L20,14.5 M13,17 L20,19.5");

    /// <summary>Gets a lamp lighting a number plate.</summary>
    public static Geometry NumberPlateLight { get; } = IconGeometries.Create("M8,6.5 A4,4 0 0 1 16,6.5 Z M8,9 L7,10.5 M12,9 V10.5 M16,9 L17,10.5 M3,13 H21 V21 H3 Z M7.5,17 H16.5");

    /// <summary>Gets a loudspeaker on a post making an announcement.</summary>
    public static Geometry StationAnnouncement { get; } = IconGeometries.Create("M3,6 H6 L12,3 V13 L6,10 H3 Z M5,10 V21 M2,21 H8 M15,6 A3,3 0 0 1 15,10 M18,3.5 A6,6 0 0 1 18,12.5");

    /// <summary>Gets a train radio (walkie-talkie) sending.</summary>
    public static Geometry CabRadio { get; } = IconGeometries.Create("M6,8 H14 V21 H6 Z M12,8 V3 M8.5,12 H11.5 M8.5,15 H11.5 M17,5 A4,4 0 0 1 17,11 M20,3 A7,7 0 0 1 20,13");

    /// <summary>Gets sliding doors opening (door sound).</summary>
    public static Geometry DoorSound { get; } = IconGeometries.Create("M3,8 H9 V21 H3 Z M15,8 H21 V21 H15 Z M10,4 H4 M6,2 L4,4 L6,6 M14,4 H20 M18,2 L20,4 L18,6");

    /// <summary>Gets a wheel squealing in a curve.</summary>
    public static Geometry CurveSqueal { get; } = IconGeometries.Create("M2,11 A11,11 0 0 1 13,22 M2,17 A5,5 0 0 1 7,22 M12,8 L14,4 L16,8 L18,4 L20,8 L22,4");

    /// <summary>Gets a wheel clattering over a rail joint.</summary>
    public static Geometry RailJoint { get; } = IconGeometries.Create("M8,5 A5,5 0 1 1 7.99,5 Z M8,10 H8.1 M2,17 H12 M16,17 H22 M14,13.5 V11 M17.5,14 L19.5,12 M19.5,17 H21");

    /// <summary>Gets a coal shovel with coal.</summary>
    public static Geometry ShovelCoal { get; } = IconGeometries.Create("M18.57,2.44 L21.64,5.01 M20.11,3.72 L14.64,10.23 M11.58,7.66 L17.71,12.81 L13.21,18.17 L7.08,13.03 Z M3,21 L5,18 L7,21 Z M8,21 L10,17.5 L12,21 Z");

    /// <summary>Gets a crane hook lifting and lowering.</summary>
    public static Geometry CraneLift { get; } = IconGeometries.Create("M9,2 V11 M9,11 V15 A3,3 0 0 1 3,15 M7,11 H11 M18,4 V20 M15,7 L18,4 L21,7 M15,17 L18,20 L21,17");

    /// <summary>Gets a function key (F).</summary>
    public static Geometry Function { get; } = IconGeometries.Create("M6,3 H18 A3,3 0 0 1 21,6 V18 A3,3 0 0 1 18,21 H6 A3,3 0 0 1 3,18 V6 A3,3 0 0 1 6,3 Z M10,8 V16 M10,8 H15 M10,12 H14");

    /// <summary>Gets a function key (F) switched off.</summary>
    public static Geometry FunctionOff { get; } = IconGeometries.Create("M6,3 H18 A3,3 0 0 1 21,6 V18 A3,3 0 0 1 18,21 H6 A3,3 0 0 1 3,18 V6 A3,3 0 0 1 6,3 Z M10,8 V16 M10,8 H15 M10,12 H14 M3,3 L21,21");

    /// <summary>Gets two locomotives coupled together (double heading).</summary>
    public static Geometry DoubleTraction { get; } = IconGeometries.Create("M2,15 V8 H8.5 L10.5,10 V15 Z M13.5,15 V8 H20 L22,10 V15 Z M10.5,12.5 H13.5 M2,19 H22");

    /// <summary>Gets a locomotive with its engine sound on.</summary>
    public static Geometry EngineSound { get; } = IconGeometries.Create("M2,16 V8 H10 L13,11 V16 Z M10,8 V11 H13 M5,16.25 A1.75,1.75 0 1 1 4.99,16.25 Z M10,16.25 A1.75,1.75 0 1 1 9.99,16.25 Z M16,9 A4,4 0 0 1 16,15 M19,6 A7.5,7.5 0 0 1 19,18");

    /// <summary>Gets a locomotive with its sound muted.</summary>
    public static Geometry SoundOff { get; } = IconGeometries.Create("M2,16 V8 H10 L13,11 V16 Z M10,8 V11 H13 M5,16.25 A1.75,1.75 0 1 1 4.99,16.25 Z M10,16.25 A1.75,1.75 0 1 1 9.99,16.25 Z M16,9 L21,14 M21,9 L16,14");

    /// <summary>Gets a high-speed train with a streamlined nose.</summary>
    public static Geometry HighSpeedTrain { get; } = IconGeometries.Create("M2,15 V8 H12 C16,8 20,10 22,15 Z M5,11 H11 M14,10.5 L17,12.5 M6,16 A1.5,1.5 0 1 1 5.99,16 Z M17,16 A1.5,1.5 0 1 1 16.99,16 Z");

    /// <summary>Gets a train: a locomotive pulling two cars.</summary>
    public static Geometry TrainSet { get; } = IconGeometries.Create("M2,9 H7 V15 H2 Z M9,9 H14 V15 H9 Z M16,9 H20 L22,12 V15 H16 Z M2,18 H22");

    /// <summary>Gets a two-deck car carrier wagon.</summary>
    public static Geometry CarCarrier { get; } = IconGeometries.Create("M2,10 H22 M2,16 H22 M3,10 V16 M21,10 V16 M7,10 V8 H9 L10.5,5 H13.5 L15,8 H17 V10 M7,16 A2,2 0 1 1 6.99,16 Z M17,16 A2,2 0 1 1 16.99,16 Z");

    /// <summary>Gets a locomotive tender loaded with coal.</summary>
    public static Geometry Tender { get; } = IconGeometries.Create("M3,9 H21 V16 H3 Z M4,9 L7,5.5 L10,7 L13,4.5 L17,6 L20,9 M7,16 A2,2 0 1 1 6.99,16 Z M17,16 A2,2 0 1 1 16.99,16 Z");

    /// <summary>Gets a colour-light main signal showing stop (Hp0).</summary>
    public static Geometry SignalStop { get; } = IconGeometries.Create("M8,2 H16 V16 H8 Z M12,16 V21 M9,21 H15 M12,4.25 A1.25,1.25 0 1 1 11.99,4.25 Z M12,5.5 H12.01 M3.5,5.5 H5.5 M18.5,5.5 H20.5 M12,12 H12.01");

    /// <summary>Gets a colour-light main signal showing proceed (Hp1).</summary>
    public static Geometry SignalGo { get; } = IconGeometries.Create("M8,2 H16 V16 H8 Z M12,16 V21 M9,21 H15 M12,5.5 H12.01 M12,10.75 A1.25,1.25 0 1 1 11.99,10.75 Z M12,12 H12.01 M3.5,12 H5.5 M18.5,12 H20.5");

    /// <summary>Gets a colour-light main signal showing proceed at reduced speed (Hp2).</summary>
    public static Geometry SignalSlow { get; } = IconGeometries.Create("M8,2 H16 V16 H8 Z M12,16 V21 M9,21 H15 M12,4.25 A1.25,1.25 0 1 1 11.99,4.25 Z M12,5.5 H12.01 M3.5,5.5 H5.5 M18.5,5.5 H20.5 M12,10.75 A1.25,1.25 0 1 1 11.99,10.75 Z M12,12 H12.01 M3.5,12 H5.5 M18.5,12 H20.5");

    /// <summary>Gets a colour-light signal that is switched off (dark).</summary>
    public static Geometry SignalDark { get; } = IconGeometries.Create("M8,2 H16 V16 H8 Z M12,16 V21 M9,21 H15 M12,3.75 A1.75,1.75 0 1 1 11.99,3.75 Z M12,10.25 A1.75,1.75 0 1 1 11.99,10.25 Z");

    /// <summary>Gets a colour-light distant signal showing expect stop (Vr0).</summary>
    public static Geometry SignalDistantStop { get; } = IconGeometries.Create("M5,3 H19 V15 H5 Z M12,15 V21 M9,21 H15 M9,10.25 A1.25,1.25 0 1 1 8.99,10.25 Z M9,11.5 H9.01 M15,5.25 A1.25,1.25 0 1 1 14.99,5.25 Z M15,6.5 H15.01");

    /// <summary>Gets a colour-light distant signal showing expect proceed (Vr1).</summary>
    public static Geometry SignalDistantGo { get; } = IconGeometries.Create("M5,3 H19 V15 H5 Z M12,15 V21 M9,21 H15 M9,5.25 A1.25,1.25 0 1 1 8.99,5.25 Z M9,6.5 H9.01 M15,10.25 A1.25,1.25 0 1 1 14.99,10.25 Z M15,11.5 H15.01");

    /// <summary>Gets a colour-light distant signal showing expect reduced speed (Vr2).</summary>
    public static Geometry SignalDistantSlow { get; } = IconGeometries.Create("M5,3 H19 V15 H5 Z M12,15 V21 M9,21 H15 M9,5.25 A1.25,1.25 0 1 1 8.99,5.25 Z M9,6.5 H9.01 M15,5.25 A1.25,1.25 0 1 1 14.99,5.25 Z M15,6.5 H15.01");

    /// <summary>Gets a dwarf shunting signal showing stop (Sh0).</summary>
    public static Geometry SignalShuntStop { get; } = IconGeometries.Create("M5,8 H19 V16 H5 Z M12,16 V20 M5,20 H19 M9,11 A1,1 0 1 1 8.99,11 Z M15,11 A1,1 0 1 1 14.99,11 Z");

    /// <summary>Gets a dwarf shunting signal showing shunting allowed (Sh1).</summary>
    public static Geometry SignalShuntGo { get; } = IconGeometries.Create("M5,8 H19 V16 H5 Z M12,16 V20 M5,20 H19 M9,12.5 A1,1 0 1 1 8.99,12.5 Z M15,9.5 A1,1 0 1 1 14.99,9.5 Z");

    /// <summary>Gets a combined (Ks) signal with a speed indicator.</summary>
    public static Geometry SignalKs { get; } = IconGeometries.Create("M8,9 H16 V18 H8 Z M12,18 V21 M9,21 H15 M8,2 H16 L12,7 Z M12,12.25 A1.25,1.25 0 1 1 11.99,12.25 Z M12,13.5 H12.01 M3.5,13.5 H5.5 M18.5,13.5 H20.5");

    /// <summary>Gets a speed indicator board.</summary>
    public static Geometry SpeedIndicator { get; } = IconGeometries.Create("M5,3 H19 L12,15 Z M12,15 V21 M9,21 H15 M11,6.5 H13 L11.5,10");

    /// <summary>Gets a piece of flexible track.</summary>
    public static Geometry TrackFlex { get; } = IconGeometries.Create("M2,9 C8,3 16,15 22,9 M2,15 C8,9 16,21 22,15 M5.81,4.77 V15.77 M12,6.5 V17.5 M18.19,8.23 V19.23");

    /// <summary>Gets a curved turnout to the left.</summary>
    public static Geometry TurnoutCurvedLeft { get; } = IconGeometries.Create("M2,20 Q14,20 22,14 M2,20 Q10,20 12,3");

    /// <summary>Gets a curved turnout to the right.</summary>
    public static Geometry TurnoutCurvedRight { get; } = IconGeometries.Create("M2,4 Q14,4 22,10 M2,4 Q10,4 12,21");

    /// <summary>Gets a wye (Y) turnout.</summary>
    public static Geometry TurnoutWye { get; } = IconGeometries.Create("M2,12 H6 Q14,12 21,5 M6,12 Q14,12 21,19");

    /// <summary>Gets a single slip switch.</summary>
    public static Geometry SingleSlip { get; } = IconGeometries.Create("M2,12 H22 M2,6 L22,18 M2,6 C6,8.4 9,8 12,8 C15,8 18,12 22,12");

    /// <summary>Gets a right-angle (90 degree) track crossing.</summary>
    public static Geometry CrossingSquare { get; } = IconGeometries.Create("M2,9 H22 M2,15 H22 M9,2 V22 M15,2 V22");

    /// <summary>Gets a rerailer track piece.</summary>
    public static Geometry Rerailer { get; } = IconGeometries.Create("M2,20 H22 M3,20 L8,15 H16 L21,20 M12,4.5 A3.5,3.5 0 1 1 11.99,4.5 Z M7,11.5 H17");

    /// <summary>Gets a contact track (switching track).</summary>
    public static Geometry ContactTrack { get; } = IconGeometries.Create("M2,19 H22 M6,16 V22 M18,16 V22 M3,10 H8 L15,5 M16,10 H21");

    /// <summary>Gets an uncoupler track with a magnet between the rails.</summary>
    public static Geometry UncouplerTrack { get; } = IconGeometries.Create("M2,5 H22 M2,19 H22 M8,8 V12 A4,4 0 0 0 16,12 V8 M8,8 H10 M14,8 H16");

    /// <summary>Gets a track adapter between two track systems.</summary>
    public static Geometry TrackAdapter { get; } = IconGeometries.Create("M2,7 H9 L12,9 H22 M2,17 H9 L12,15 H22 M5,4 V20 M16,6 V18 M20,6 V18");

    /// <summary>Gets a track on an incline (gradient).</summary>
    public static Geometry Incline { get; } = IconGeometries.Create("M2,19 H6 L18,7 H22 M6,19 H18 V7");

    /// <summary>Gets a track helix (spiral between levels).</summary>
    public static Geometry Helix { get; } = IconGeometries.Create("M4,20 A8,2.5 0 0 0 20,17 A8,2.5 0 0 0 4,14 A8,2.5 0 0 0 20,11 A8,2.5 0 0 0 4,8 A8,2.5 0 0 0 20,5");

    /// <summary>Gets a fiddle yard (hidden storage sidings).</summary>
    public static Geometry FiddleYard { get; } = IconGeometries.Create("M2,12 H6 M6,12 Q8,12 10,7 M6,12 Q8,12 10,17 M10,4 H22 V20 H10 Z M10,7 H19 M10,12 H19 M10,17 H19");

    /// <summary>Gets a train lift (track elevator).</summary>
    public static Geometry TrainLift { get; } = IconGeometries.Create("M4,2 V22 M20,2 V22 M7,17 H17 V20 H7 Z M12,3 V13 M9.5,5.5 L12,3 L14.5,5.5 M9.5,10.5 L12,13 L14.5,10.5");

    /// <summary>Gets a siding with a buffer stop.</summary>
    public static Geometry Siding { get; } = IconGeometries.Create("M2,18 H22 M5,18 Q10,18 13,11 H18 M19,8 V14");

    /// <summary>Gets a passing loop.</summary>
    public static Geometry PassingLoop { get; } = IconGeometries.Create("M2,16 H22 M4,16 C7,16 7,8 10,8 H14 C17,8 17,16 20,16");

    /// <summary>Gets a power section (district) of track.</summary>
    public static Geometry PowerSection { get; } = IconGeometries.Create("M2,19 H22 M4,16 V22 M20,16 V22 M13,3 L9,10 H15 L11,16");

    /// <summary>Gets a track section with the power cut off.</summary>
    public static Geometry PowerSectionOff { get; } = IconGeometries.Create("M2,19 H22 M4,16 V22 M20,16 V22 M13,3 L9,10 H15 L11,16 M3,3 L21,21");

    /// <summary>Gets a layout baseboard (table top with legs).</summary>
    public static Geometry Baseboard { get; } = IconGeometries.Create("M2,9 H22 V12 H2 Z M4,12 V21 M20,12 V21 M4,17 H20 M5,5 H19 M8,3.5 V6.5 M12,3.5 V6.5 M16,3.5 V6.5");

    /// <summary>Gets a railway embankment.</summary>
    public static Geometry Embankment { get; } = IconGeometries.Create("M2,20 L8,13 H16 L22,20 M2,20 H22 M7,10 H17");

    /// <summary>Gets a railway cutting.</summary>
    public static Geometry Cutting { get; } = IconGeometries.Create("M2,5 H5 L9,18 H15 L19,5 H22 M10,14.5 H14");

    /// <summary>Gets a station clock on a post.</summary>
    public static Geometry StationClock { get; } = IconGeometries.Create("M12,3 A6,6 0 1 1 11.99,3 Z M12,6 V9 L14,10.5 M12,15 V21 M9,21 H15");

    /// <summary>Gets a station name sign.</summary>
    public static Geometry StationSign { get; } = IconGeometries.Create("M2,4 H22 V14 H2 Z M6,7.5 H18 M8,10.5 H16 M7,14 V21 M17,14 V21");

    /// <summary>Gets a track bed with ballast.</summary>
    public static Geometry Ballast { get; } = IconGeometries.Create("M2,20 L7,14 H17 L22,20 Z M5,11 H19 M8,11 V9 M16,11 V9 M9,17.5 H9.1 M12,16.5 H12.1 M15,17.5 H15.1");

    /// <summary>Gets a platform canopy.</summary>
    public static Geometry PlatformRoof { get; } = IconGeometries.Create("M2,4 L12,7 L22,4 V7 L12,10 L2,7 Z M12,10 V17 M2,17 H22 V21 H2 Z");

    /// <summary>Gets a footbridge over the tracks.</summary>
    public static Geometry Footbridge { get; } = IconGeometries.Create("M2,21 L7,11 H17 L22,21 M7,7 H17 M7,7 V11 M10.33,7 V11 M13.67,7 V11 M17,7 V11");

    /// <summary>Gets a road overpass over the tracks.</summary>
    public static Geometry Overpass { get; } = IconGeometries.Create("M2,6 H22 V10 H2 Z M5,10 V21 M19,10 V21 M8,17 H16 M10,15 V19 M14,15 V19");

    /// <summary>Gets a buffer stop with a lamp.</summary>
    public static Geometry BufferStopLit { get; } = IconGeometries.Create("M2,20 H22 M10,20 V11 H14 L20,20 M5,13 H10 M5,11 V15 M12,7 A1,1 0 1 1 11.99,7 Z M12,9 V11 M7.5,5 L9,6 M16.5,5 L15,6 M12,2.5 V4");

    /// <summary>Gets a locomotive with an arrow pointing forward (driving direction forward).</summary>
    public static Geometry DirectionForward { get; } = IconGeometries.Create("M3,13 V5 H16 L21,10 V13 Z M15,5 V10 H21 M7,8 V10 M10,8 V10 M6.5,11.5 A1.5,1.5 0 1 1 6.49,11.5 Z M17.5,11.5 A1.5,1.5 0 1 1 17.49,11.5 Z M3,19 H21 M18,16 L21,19 L18,22");

    /// <summary>Gets a locomotive with an arrow pointing backward (driving direction reverse).</summary>
    public static Geometry DirectionReverse { get; } = IconGeometries.Create("M3,13 V5 H16 L21,10 V13 Z M15,5 V10 H21 M7,8 V10 M10,8 V10 M6.5,11.5 A1.5,1.5 0 1 1 6.49,11.5 Z M17.5,11.5 A1.5,1.5 0 1 1 17.49,11.5 Z M21,19 H3 M6,16 L3,19 L6,22");

    /// <summary>Gets a locomotive with a two-way arrow (change the driving direction).</summary>
    public static Geometry DirectionToggle { get; } = IconGeometries.Create("M3,13 V5 H16 L21,10 V13 Z M15,5 V10 H21 M7,8 V10 M10,8 V10 M6.5,11.5 A1.5,1.5 0 1 1 6.49,11.5 Z M17.5,11.5 A1.5,1.5 0 1 1 17.49,11.5 Z M3,19 H21 M6,16 L3,19 L6,22 M18,16 L21,19 L18,22");

    /// <summary>Gets a semaphore signal with two arms raised (proceed at reduced speed, Hp2).</summary>
    public static Geometry SemaphoreSlow { get; } = IconGeometries.Create("M6,3 V21 M3,21 H9 M4.5,10.5 L12.5,2.5 L14.5,4.5 L6.5,12.5 Z M4.5,18.5 L12.5,10.5 L14.5,12.5 L6.5,20.5 Z");

    /// <summary>Gets a semaphore distant signal with its round disc facing the driver (expect stop, Vr0).</summary>
    public static Geometry SemaphoreDistant { get; } = IconGeometries.Create("M6,3 V21 M3,21 H9 M6,8.5 H8.5 M14.5,2.5 A6,6 0 1 1 14.49,2.5 Z M14.5,6 A2.5,2.5 0 1 1 14.49,6 Z");

    /// <summary>Gets a main signal showing stop with shunting allowed (Hp0 with Sh1).</summary>
    public static Geometry SignalStopShuntGo { get; } = IconGeometries.Create("M7,2 H17 V17 H7 Z M12,17 V21 M9,21 H15 M12,4.25 A1.25,1.25 0 1 1 11.99,4.25 Z M12,5.5 H12.01 M3,5.5 H4.5 M19.5,5.5 H21 M10,14.5 H10.01 M14,11 H14.01");

    /// <summary>Gets a main signal showing two stop lamps side by side (Hp00).</summary>
    public static Geometry SignalDoubleStop { get; } = IconGeometries.Create("M6,2 H18 V16 H6 Z M12,16 V21 M9,21 H15 M9.5,4.25 A1.25,1.25 0 1 1 9.49,4.25 Z M9.5,5.5 H9.51 M14.5,4.25 A1.25,1.25 0 1 1 14.49,4.25 Z M14.5,5.5 H14.51 M2,5.5 H3.5 M20.5,5.5 H22 M12,12 H12.01");

    /// <summary>Gets a shunting stop board on a post (Ra11).</summary>
    public static Geometry ShuntStopBoard { get; } = IconGeometries.Create("M3,3 H21 V14 H3 Z M7,6.5 L9.5,11 L12,7.5 L14.5,11 L17,6.5 M12,14 V21 M9,21 H15");

    /// <summary>Gets a fouling point marker beside two converging tracks (Ra12).</summary>
    public static Geometry FoulingPoint { get; } = IconGeometries.Create("M2,20 H22 M2,11 C8,11 12,20 18,20 M17,2 H21 V14 H17 Z M17,6 H21 M17,10 H21");

    /// <summary>Gets a main signal switched off.</summary>
    public static Geometry SignalOff { get; } = IconGeometries.Create("M8,2 H16 V15 H8 Z M12,4.5 A1,1 0 1 1 11.99,4.5 Z M12,10 A1,1 0 1 1 11.99,10 Z M12,15 V21 M9,21 H15 M3,3 L21,21");

    /// <summary>Gets the overhead line switched off.</summary>
    public static Geometry CatenaryOff { get; } = IconGeometries.Create("M4,20 V3 M4,5 H17 M14,5 V10 M8,10 H22 M2,20 H22 M9,20 V22 M15,20 V22 M21,20 V22 M3,3 L21,21");

    /// <summary>Gets scenery hidden (a tree struck through).</summary>
    public static Geometry SceneryOff { get; } = IconGeometries.Create("M12,3 A6.5,6.5 0 1 1 11.99,3 Z M12,13 V21 M12,16 L15,13 M9,21 H15 M3,3 L21,21");

    /// <summary>Gets commissioning ended or not available.</summary>
    public static Geometry CommissioningOff { get; } = IconGeometries.Create("M9,4 H5 V21 H19 V4 H15 M9,2 H15 V6 H9 Z M8,16.5 H16 M9.5,16.5 Q13,16.5 16,10.5 M8,11 H11 M3,3 L21,21");

    /// <summary>Gets a turnout set to the straight route (layout plan).</summary>
    public static Geometry TurnoutStraight { get; } = IconGeometries.Create("M2,16 H22 M6,16 L6.62,15.96 L7.27,15.86 L7.96,15.68 M11.08,14.24 L11.95,13.7 L12.86,13.08 L13.8,12.4 M17.93,8.94 L18.92,8.02 L19.95,7.04 L21,6");

    /// <summary>Gets a turnout set to the diverging route (layout plan).</summary>
    public static Geometry TurnoutDiverging { get; } = IconGeometries.Create("M2,16 H6 M11,16 H14 M18.5,16 H22 M6,16 Q11,16 21,6");

    /// <summary>Gets a sharp (tight radius) curve of track seen from above (layout plan).</summary>
    public static Geometry TrackCurveSharp { get; } = IconGeometries.Create("M2,5 H9 A10,10 0 0 1 19,15 V22 M2,11 H9 A4,4 0 0 1 13,15 V22 M5,3 V13 M10.77,13.23 L17.13,6.87 M11,18 H21");

    /// <summary>Gets add a piece of track.</summary>
    public static Geometry TrackAdd { get; } = IconGeometries.Create("M2,6 H15 M2,12 H15 M4,3 V15 M8.5,3 V15 M13,3 V15 M18,14 V22 M14,18 H22");

    /// <summary>Gets remove a piece of track.</summary>
    public static Geometry TrackRemove { get; } = IconGeometries.Create("M2,6 H15 M2,12 H15 M4,3 V15 M8.5,3 V15 M13,3 V15 M14,18 H22");

    /// <summary>Gets connect track ends automatically (two track ends drawn together).</summary>
    public static Geometry TracksAutoConnect { get; } = IconGeometries.Create("M2,13 H8 M2,19 H8 M5,11 V21 M16,13 H22 M16,19 H22 M19,11 V21 M3,6 H10 M8,3.5 L10.5,6 L8,8.5 M21,6 H14 M16,3.5 L13.5,6 L16,8.5");

    /// <summary>Gets a track layout designer (a curved track piece with a pencil).</summary>
    public static Geometry TrackDesign { get; } = IconGeometries.Create("M2,10 A12,12 0 0 1 14,22 M2,16 A6,6 0 0 1 8,22 M5.46,20 L14.12,15 M4,18.54 L9,9.88 M19,2 L22,5 L16,11 H13 V8 Z");
}