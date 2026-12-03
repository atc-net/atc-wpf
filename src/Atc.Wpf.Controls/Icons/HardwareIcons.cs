namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons of computer and electronics hardware: a monitor, memory, batteries, components, a board, tools of measurement, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class HardwareIcons
{
    /// <summary>Gets a computer monitor on a stand.</summary>
    public static Geometry Monitor { get; } = IconGeometries.Create("M3,4 H21 V16 H3 Z M12,16 V20 M8,20 H16");

    /// <summary>Gets a desktop computer tower.</summary>
    public static Geometry DesktopTower { get; } = IconGeometries.Create("M6,2 H18 V22 H6 Z M9,6 H15 M9,9.5 H15 M12,15 A1.5,1.5 0 1 1 11.99,15 Z");

    /// <summary>Gets a server rack with three units.</summary>
    public static Geometry ServerRack { get; } = IconGeometries.Create("M4,2 H20 V22 H4 Z M4,8.67 H20 M4,15.33 H20 M7.5,5.33 H7.6 M7.5,12 H7.6 M7.5,18.67 H7.6 M11.5,5.33 H16.5 M11.5,12 H16.5 M11.5,18.67 H16.5");

    /// <summary>Gets a memory module (RAM).</summary>
    public static Geometry Ram { get; } = IconGeometries.Create("M2,6 H22 V16 H2 Z M5.5,9.5 H8 V12.5 H5.5 Z M10.75,9.5 H13.25 V12.5 H10.75 Z M16,9.5 H18.5 V12.5 H16 Z M5,16 V19 M9,16 V19 M15,16 V19 M19,16 V19");

    /// <summary>Gets a graphics card (GPU) with a fan.</summary>
    public static Geometry Gpu { get; } = IconGeometries.Create("M2,4 V21 M2,6 H21 V17 H2 M11.5,8 A3.5,3.5 0 1 1 11.49,8 Z M6,17 V20 H14 V17");

    /// <summary>Gets a cooling fan.</summary>
    public static Geometry Fan { get; } = IconGeometries.Create("M2,2 H22 V22 H2 Z M12,12 C9.5,9 10,4.5 12.5,4.5 C15,5.5 14,9.5 12,12 Z M12,12 C15.85,11.33 19.5,14.02 18.25,16.18 C16.13,17.85 13.17,14.98 12,12 Z M12,12 C10.65,15.67 6.5,17.48 5.25,15.32 C4.87,12.65 8.83,11.52 12,12 Z");

    /// <summary>Gets a solid-state drive (SSD).</summary>
    public static Geometry Ssd { get; } = IconGeometries.Create("M2,6 H22 V18 H2 Z M6,10 H14 M6,14 H11 M18,10 V14");

    /// <summary>Gets a USB memory stick.</summary>
    public static Geometry UsbStick { get; } = IconGeometries.Create("M7,10 H17 V21 H7 Z M9,10 V3 H15 V10 M12,14 V17");

    /// <summary>Gets a memory card (SD card).</summary>
    public static Geometry SdCard { get; } = IconGeometries.Create("M9,2 H19 V22 H5 V6 Z M10,6 V9 M13,6 V9 M16,6 V9");

    /// <summary>Gets a loudspeaker box.</summary>
    public static Geometry Speaker { get; } = IconGeometries.Create("M5,2 H19 V22 H5 Z M12,11.5 A3.5,3.5 0 1 1 11.99,11.5 Z M12,6.5 H12.1");

    /// <summary>Gets a webcam on a stand.</summary>
    public static Geometry Webcam { get; } = IconGeometries.Create("M12,2 A7,7 0 1 1 11.99,2 Z M12,6.5 A2.5,2.5 0 1 1 11.99,6.5 Z M12,16 V20 M7,21 H17");

    /// <summary>Gets a game controller (gamepad).</summary>
    public static Geometry Gamepad { get; } = IconGeometries.Create("M6,7 H18 A4,4 0 0 1 22,11 V15 A3,3 0 0 1 16.5,16.5 L15,15 H9 L7.5,16.5 A3,3 0 0 1 2,15 V11 A4,4 0 0 1 6,7 Z M5.5,11 H9.5 M7.5,9 V13 M15,10 H15.1 M18,12 H18.1");

    /// <summary>Gets a joystick.</summary>
    public static Geometry Joystick { get; } = IconGeometries.Create("M4,16 H20 V21 H4 Z M12,16 V10 M12,3 A3.5,3.5 0 1 1 11.99,3 Z M16.5,13.5 H18");

    /// <summary>Gets a full battery.</summary>
    public static Geometry Battery { get; } = IconGeometries.Create("M2,7 H19 V17 H2 Z M21,10 V14 M5,11 H15.5 V13 H5 Z");

    /// <summary>Gets a half-full battery.</summary>
    public static Geometry BatteryHalf { get; } = IconGeometries.Create("M2,7 H19 V17 H2 Z M21,10 V14 M5,11 H9.5 V13 H5 Z");

    /// <summary>Gets an almost empty battery.</summary>
    public static Geometry BatteryLow { get; } = IconGeometries.Create("M2,7 H19 V17 H2 Z M21,10 V14 M5,11 V13");

    /// <summary>Gets a battery being charged.</summary>
    public static Geometry BatteryCharging { get; } = IconGeometries.Create("M2,7 H19 V17 H2 Z M21,10 V14 M11.5,9.5 L8.5,12 H12.5 L9.5,14.5");

    /// <summary>Gets a resistor (electronics).</summary>
    public static Geometry Resistor { get; } = IconGeometries.Create("M2,12 H6 L7.5,9 L10.5,15 L13.5,9 L16.5,15 L18,12 H22");

    /// <summary>Gets a capacitor (electronics).</summary>
    public static Geometry Capacitor { get; } = IconGeometries.Create("M2,12 H10 M10,6 V18 M14,6 V18 M14,12 H22");

    /// <summary>Gets a diode (electronics).</summary>
    public static Geometry Diode { get; } = IconGeometries.Create("M2,12 H8 M8,7 L15,12 L8,17 Z M15,7 V17 M15,12 H22");

    /// <summary>Gets a light-emitting diode (LED).</summary>
    public static Geometry Led { get; } = IconGeometries.Create("M8,14 V8 A4,4 0 0 1 16,8 V14 Z M6,14 H18 M10,14 V21 M14,14 V19");

    /// <summary>Gets a transistor (electronics).</summary>
    public static Geometry Transistor { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M3,12 H9 M9,8 V16 M9,10.5 L15,7 V3.5 M9,13.5 L15,17 V20.5 M12.2,17.2 L15,17 L14.1,14.6");

    /// <summary>Gets an inductor coil (electronics).</summary>
    public static Geometry Inductor { get; } = IconGeometries.Create("M2,15 H4 A2,4 0 0 1 8,15 A2,4 0 0 1 12,15 A2,4 0 0 1 16,15 A2,4 0 0 1 20,15 H22");

    /// <summary>Gets a fuse (electronics).</summary>
    public static Geometry Fuse { get; } = IconGeometries.Create("M2,12 H5 M5,9 H19 V15 H5 Z M5,12 H19 M19,12 H22");

    /// <summary>Gets an electrical ground (earth) symbol.</summary>
    public static Geometry Ground { get; } = IconGeometries.Create("M12,3 V12 M5,12 H19 M8,16 H16 M11,20 H13");

    /// <summary>Gets a toggle switch.</summary>
    public static Geometry Switch { get; } = IconGeometries.Create("M4,14 H20 V20 H4 Z M11,14 L14.6,6.2 M15.5,2.5 A2,2 0 1 1 15.49,2.5 Z");

    /// <summary>Gets a push button (tactile switch).</summary>
    public static Geometry PushButton { get; } = IconGeometries.Create("M4,6 H20 V18 H4 Z M12,8.5 A3.5,3.5 0 1 1 11.99,8.5 Z M7,6 V3 M17,6 V3 M7,18 V21 M17,18 V21");

    /// <summary>Gets a potentiometer (variable resistor).</summary>
    public static Geometry Potentiometer { get; } = IconGeometries.Create("M2,15 H5 L6.5,12 L9.5,18 L12.5,12 L15.5,18 L17,15 H22 M12,3 V9 M9.5,6.5 L12,9 L14.5,6.5");

    /// <summary>Gets a relay (coil and switch).</summary>
    public static Geometry Relay { get; } = IconGeometries.Create("M3,7 H9 V17 H3 Z M3,17 L9,7 M11,12 H12 M14,12 H15 M19,21 V17 L15,9 M19,3 V7.5");

    /// <summary>Gets an electric motor (M in a circle).</summary>
    public static Geometry Motor { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M8,16 V8 L12,13 L16,8 V16");

    /// <summary>Gets a servo motor with its horn.</summary>
    public static Geometry Servo { get; } = IconGeometries.Create("M5,10 H19 V20 H5 Z M2,12 H5 M19,12 H22 M9,10 V7 M9,4 A1.5,1.5 0 1 1 8.99,4 Z M10.5,5.5 L18,6");

    /// <summary>Gets a sensor sending out waves.</summary>
    public static Geometry Sensor { get; } = IconGeometries.Create("M3,8 H11 V16 H3 Z M14,9 A4,4 0 0 1 14,15 M17,6 A8,8 0 0 1 17,18");

    /// <summary>Gets a breadboard for prototyping.</summary>
    public static Geometry Breadboard { get; } = IconGeometries.Create("M2,4 H22 V20 H2 Z M2,12 H22 M6,8 H6.1 M10,8 H10.1 M14,8 H14.1 M18,8 H18.1 M6,16 H6.1 M10,16 H10.1 M14,16 H14.1 M18,16 H18.1");

    /// <summary>Gets a microcontroller board.</summary>
    public static Geometry CircuitBoard { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M7,9 H13 V15 H7 Z M17,8 H17.1 M17,12 H17.1 M17,16 H17.1");

    /// <summary>Gets an oscilloscope.</summary>
    public static Geometry Oscilloscope { get; } = IconGeometries.Create("M2,4 H22 V20 H2 Z M5,7 H15 V17 H5 Z M6.5,12 C8,8 9,8 10,12 C11,16 12,16 13.5,12 M18.5,9 H18.6 M18.5,13 H18.6 M18.5,17 H18.6");

    /// <summary>Gets a multimeter.</summary>
    public static Geometry Multimeter { get; } = IconGeometries.Create("M5,2 H19 V22 H5 Z M8,5 H16 V9 H8 Z M12,12 A3.5,3.5 0 1 1 11.99,12 Z M12,15.5 L14,13.5");

    /// <summary>Gets a soldering iron.</summary>
    public static Geometry SolderingIron { get; } = IconGeometries.Create("M2,10 H10 V14 H2 Z M10,11 H14 V13 H10 M14,12 H22", angleDeg: 135);

    /// <summary>Gets a cable with a connector at each end.</summary>
    public static Geometry Cable { get; } = IconGeometries.Create("M3,8 H8 V16 H3 Z M16,8 H21 V16 H16 Z M8,12 C11,6 13,18 16,12");

    /// <summary>Gets a USB plug.</summary>
    public static Geometry UsbPlug { get; } = IconGeometries.Create("M7,3 H17 V10 M7,3 V10 M10,6 H10.1 M14,6 H14.1 M5,10 H19 V17 H5 Z M12,17 V22");

    /// <summary>Gets an HDMI port.</summary>
    public static Geometry HdmiPort { get; } = IconGeometries.Create("M2,8 H22 V13 L19,16 H5 L2,13 Z M6,11 H18");

    /// <summary>Gets an Ethernet (RJ45) port.</summary>
    public static Geometry EthernetPort { get; } = IconGeometries.Create("M3,5 H21 V16 H16 V20 H8 V16 H3 Z M8,9 V11 M12,9 V11 M16,9 V11");

    /// <summary>Gets an antenna mast.</summary>
    public static Geometry Antenna { get; } = IconGeometries.Create("M12,10 V21 M12,10 L6,3 M12,10 L18,3 M12,10 V3 M8,21 H16");

    /// <summary>Gets a transformer (two coils on a core).</summary>
    public static Geometry Transformer { get; } = IconGeometries.Create("M4,2 V5 A3,2 0 0 1 4,9 A3,2 0 0 1 4,13 A3,2 0 0 1 4,17 V22 M20,2 V5 A3,2 0 0 0 20,9 A3,2 0 0 0 20,13 A3,2 0 0 0 20,17 V22 M10,4 V20 M14,4 V20");

    /// <summary>Gets a quartz crystal (electronics).</summary>
    public static Geometry Crystal { get; } = IconGeometries.Create("M2,12 H5.5 M5.5,7 V17 M18.5,7 V17 M18.5,12 H22 M9,6 H15 V18 H9 Z");

    /// <summary>Gets a small LCD display module.</summary>
    public static Geometry Display { get; } = IconGeometries.Create("M2,5 H22 V19 H2 Z M5,8 H19 V16 H5 Z M8,12 H13");

    /// <summary>Gets a seven-segment digit.</summary>
    public static Geometry SevenSegmentDigit { get; } = IconGeometries.Create("M9,3 H15 M9,12 H15 M9,21 H15 M7,5 V10 M17,5 V10 M7,14 V19 M17,14 V19");

    /// <summary>Gets a tablet computer.</summary>
    public static Geometry Tablet { get; } = IconGeometries.Create("M2,5 H22 V19 H2 Z M19,12 H19.1");

    /// <summary>Gets a smartwatch.</summary>
    public static Geometry Smartwatch { get; } = IconGeometries.Create("M7,7 H17 V17 H7 Z M9,7 V3 H15 V7 M9,17 V21 H15 V17 M12,10 V12 H14");

    /// <summary>Gets a 3D printer.</summary>
    public static Geometry Printer3d { get; } = IconGeometries.Create("M3,3 H21 V21 H3 Z M3,7 H21 M10,7 H14 V10 L12,12 L10,10 Z M8,17 H16");

    /// <summary>Gets a solar panel.</summary>
    public static Geometry SolarPanel { get; } = IconGeometries.Create("M5,3 H19 L21,15 H3 Z M4,9 H20 M9.5,3 L9,15 M14.5,3 L15,15 M12,15 V21 M8,21 H16");

    /// <summary>Gets a buzzer (beeper).</summary>
    public static Geometry Buzzer { get; } = IconGeometries.Create("M12,4 A8,8 0 1 1 11.99,4 Z M12,10 A2,2 0 1 1 11.99,10 Z M10,20 V22 M14,20 V22");

    /// <summary>Gets a rotary knob (encoder).</summary>
    public static Geometry RotaryKnob { get; } = IconGeometries.Create("M12,6 A7,7 0 1 1 11.99,6 Z M12,13 L12,8 M12,2 V3 M4.5,5.5 L5.2,6.2 M19.5,5.5 L18.8,6.2");

    /// <summary>Gets an AND logic gate.</summary>
    public static Geometry AndGate { get; } = IconGeometries.Create("M2,9 H7 M2,15 H7 M7,5 H12 A7,7 0 0 1 12,19 H7 Z M19,12 H22");

    /// <summary>Gets an OR logic gate.</summary>
    public static Geometry OrGate { get; } = IconGeometries.Create("M5,5 H9 C14,5 17,8 19.5,12 C17,16 14,19 9,19 H5 C7,15 7,9 5,5 Z M2,9 H6.5 M2,15 H6.5 M19.5,12 H22");

    /// <summary>Gets a NOT logic gate (inverter).</summary>
    public static Geometry NotGate { get; } = IconGeometries.Create("M2,12 H5 M5,5 L15,12 L5,19 Z M18,10 A2,2 0 1 1 17.99,10 Z M20,12 H22");

    /// <summary>Gets a NAND logic gate.</summary>
    public static Geometry NandGate { get; } = IconGeometries.Create("M2,9 H5 M2,15 H5 M5,5 H9 A7,7 0 0 1 9,19 H5 Z M19,10 A2,2 0 1 1 18.99,10 Z");

    /// <summary>Gets a NOR logic gate.</summary>
    public static Geometry NorGate { get; } = IconGeometries.Create("M3,5 H7 C11.5,5 14,8 16,12 C14,16 11.5,19 7,19 H3 C5,15 5,9 3,5 Z M18,10 A2,2 0 1 1 17.99,10 Z M20,12 H22");

    /// <summary>Gets an XOR logic gate.</summary>
    public static Geometry XorGate { get; } = IconGeometries.Create("M7,5 H10 C14.5,5 17,8 19.5,12 C17,16 14.5,19 10,19 H7 C9,15 9,9 7,5 Z M3,5 C5,9 5,15 3,19 M19.5,12 H22");

    /// <summary>Gets a buffer logic gate.</summary>
    public static Geometry BufferGate { get; } = IconGeometries.Create("M2,12 H6 M6,5 L18,12 L6,19 Z M18,12 H22");

    /// <summary>Gets an operational amplifier (op-amp).</summary>
    public static Geometry OpAmp { get; } = IconGeometries.Create("M5,2.5 L21,12 L5,21.5 Z M2,9 H5 M2,15 H5 M7.5,9 H10 M7.5,15 H10 M8.75,13.75 V16.25 M21,12 H22");

    /// <summary>Gets a battery cell (schematic symbol).</summary>
    public static Geometry BatteryCell { get; } = IconGeometries.Create("M2,12 H9 M9,5 V19 M14,8.5 V15.5 M14,12 H22 M4,6.5 H7 M5.5,5 V8");

    /// <summary>Gets a DC voltage source (schematic symbol).</summary>
    public static Geometry VoltageSource { get; } = IconGeometries.Create("M12,5 A7,7 0 1 1 11.99,5 Z M12,2 V5 M12,19 V22 M10,9.5 H14 M12,7.5 V11.5 M10,15 H14");

    /// <summary>Gets an AC voltage source (schematic symbol).</summary>
    public static Geometry AcSource { get; } = IconGeometries.Create("M12,5 A7,7 0 1 1 11.99,5 Z M2,12 H5 M19,12 H22 M8,12 C9,8.5 11,8.5 12,12 C13,15.5 15,15.5 16,12");

    /// <summary>Gets a current source (schematic symbol).</summary>
    public static Geometry CurrentSource { get; } = IconGeometries.Create("M12,5 A7,7 0 1 1 11.99,5 Z M12,2 V5 M12,19 V22 M12,16 V8.5 M9,11 L12,8 L15,11");

    /// <summary>Gets an ammeter (A in a circle).</summary>
    public static Geometry Ammeter { get; } = IconGeometries.Create("M12,5 A7,7 0 1 1 11.99,5 Z M2,12 H5 M19,12 H22 M9,16 L12,8 L15,16 M10.2,13 H13.8");

    /// <summary>Gets a voltmeter (V in a circle).</summary>
    public static Geometry Voltmeter { get; } = IconGeometries.Create("M12,5 A7,7 0 1 1 11.99,5 Z M2,12 H5 M19,12 H22 M9,8 L12,16 L15,8");

    /// <summary>Gets a lamp (schematic symbol).</summary>
    public static Geometry LampSymbol { get; } = IconGeometries.Create("M12,5 A7,7 0 1 1 11.99,5 Z M2,12 H5 M19,12 H22 M7.05,7.05 L16.95,16.95 M16.95,7.05 L7.05,16.95");

    /// <summary>Gets a photodiode (diode with incoming light).</summary>
    public static Geometry Photodiode { get; } = IconGeometries.Create("M2,15 H7 M7,10 L14,15 L7,20 Z M14,10 V20 M14,15 H22 M13,3 L9.5,6.5 M9.5,4 V6.5 H12 M19,3 L15.5,6.5 M15.5,4 V6.5 H18");

    /// <summary>Gets a Zener diode (electronics).</summary>
    public static Geometry Zener { get; } = IconGeometries.Create("M2,12 H8 M8,7 L15,12 L8,17 Z M13,5.5 L15,7 V17 L17,18.5 M15,12 H22");

    /// <summary>Gets a MOSFET transistor (electronics).</summary>
    public static Geometry Mosfet { get; } = IconGeometries.Create("M2,18.5 H6 V5.5 M10,4 V7 M10,10.5 V13.5 M10,17 V20 M10,5.5 H16 V2 M10,18.5 H16 V22 M10,12 H16 V18.5 M13.5,10 L11.5,12 L13.5,14");

    /// <summary>Gets a thermistor (temperature-dependent resistor).</summary>
    public static Geometry Thermistor { get; } = IconGeometries.Create("M2,12 H5 L6.5,9 L9.5,15 L12.5,9 L15.5,15 L17,12 H22 M3,20 H6 L18,4");

    /// <summary>Gets a polarized (electrolytic) capacitor.</summary>
    public static Geometry CapacitorPolarized { get; } = IconGeometries.Create("M2,12 H9 M9,6 V18 M15,6 C13,9 13,15 15,18 M14,12 H22 M3,7 H6 M4.5,5.5 V8.5");

    /// <summary>Gets an open switch (schematic symbol).</summary>
    public static Geometry SwitchOpen { get; } = IconGeometries.Create("M2,15 H5.5 M18.5,15 H22 M7,13.5 A1.5,1.5 0 1 1 6.99,13.5 Z M17,13.5 A1.5,1.5 0 1 1 16.99,13.5 Z M8.3,14 L16.5,7");

    /// <summary>Gets a closed switch (schematic symbol).</summary>
    public static Geometry SwitchClosed { get; } = IconGeometries.Create("M2,15 H5.5 M18.5,15 H22 M7,13.5 A1.5,1.5 0 1 1 6.99,13.5 Z M17,13.5 A1.5,1.5 0 1 1 16.99,13.5 Z M8,12.5 L16,12.5");

    /// <summary>Gets a wire junction (connected wires with a dot).</summary>
    public static Geometry WireJunction { get; } = IconGeometries.Create("M2,12 H22 M12,12 V22 M12,11 A1,1 0 1 1 11.99,11 Z M12,2 V6");

    /// <summary>Gets a wireless module with a PCB antenna.</summary>
    public static Geometry WifiModule { get; } = IconGeometries.Create("M6,2 H18 V22 H6 Z M9,8 V5 H12 V8 H15 V5 M9,11 H15 V19 H9 Z M3,13 H6 M3,17 H6 M18,13 H21 M18,17 H21");

    /// <summary>Gets a pin header (row of pins).</summary>
    public static Geometry PinHeader { get; } = IconGeometries.Create("M3,14 H21 V19 H3 Z M6,14 V5 M10,14 V5 M14,14 V5 M18,14 V5 M6,19 V22 M10,19 V22 M14,19 V22 M18,19 V22");

    /// <summary>Gets a two-wire bus (I2C) with two devices.</summary>
    public static Geometry I2cBus { get; } = IconGeometries.Create("M2,4 H22 M2,9 H22 M6,4 V15 M9,9 V15 M15,4 V15 M18,9 V15 M3,15 H11 V21 H3 Z M13,15 H21 V21 H13 Z");

    /// <summary>Gets an optical encoder wheel.</summary>
    public static Geometry EncoderWheel { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,9.5 A2.5,2.5 0 1 1 11.99,9.5 Z M16.62,13.91 L18.28,14.6 M13.91,16.62 L14.6,18.28 M10.09,16.62 L9.4,18.28 M7.38,13.91 L5.72,14.6 M7.38,10.09 L5.72,9.4 M10.09,7.38 L9.4,5.72 M13.91,7.38 L14.6,5.72 M16.62,10.09 L18.28,9.4");

    /// <summary>Gets a matrix keypad (3 x 4 keys).</summary>
    public static Geometry Keypad { get; } = IconGeometries.Create("M4,2 H20 V22 H4 Z M8,6 H8.1 M12,6 H12.1 M16,6 H16.1 M8,10 H8.1 M12,10 H12.1 M16,10 H16.1 M8,14 H8.1 M12,14 H12.1 M16,14 H16.1 M8,18 H8.1 M12,18 H12.1 M16,18 H16.1");

    /// <summary>Gets a stepper motor (square flange with mounting holes).</summary>
    public static Geometry StepperMotor { get; } = IconGeometries.Create("M3,3 H21 V21 H3 Z M12,7 A5,5 0 1 1 11.99,7 Z M12,12 H12.1 M6.5,6.5 H6.6 M17.5,6.5 H17.6 M6.5,17.5 H6.6 M17.5,17.5 H17.6");

    /// <summary>Gets a solenoid with its plunger.</summary>
    public static Geometry Solenoid { get; } = IconGeometries.Create("M2,7 H13 V17 H2 Z M5.5,7 V17 M9.5,7 V17 M13,10.5 H19 M13,13.5 H19 M19,8 V16");

    /// <summary>Gets a heatsink with cooling fins.</summary>
    public static Geometry Heatsink { get; } = IconGeometries.Create("M3,20 H21 M4,20 V4 M9.33,20 V4 M14.67,20 V4 M20,20 V4");

    /// <summary>Gets a bench power supply.</summary>
    public static Geometry PowerSupply { get; } = IconGeometries.Create("M2,5 H22 V19 H2 Z M5,8 H12 V12 H5 Z M15.5,9 V12 M14,10.5 H17 M7,16 H7.1 M17,16 H17.1");

    /// <summary>Gets a USB-C port.</summary>
    public static Geometry UsbCPort { get; } = IconGeometries.Create("M6,8 H18 A4,4 0 0 1 18,16 H6 A4,4 0 0 1 6,8 Z M9,12 H15");

    /// <summary>Gets an oscilloscope probe.</summary>
    public static Geometry Probe { get; } = IconGeometries.Create("M2,12 H5 M5,9.5 H14 V14.5 H5 Z M14,11 H16 V13 H14 M16,12 H22 M9,14.5 C9,17 7,18 5,17.5", angleDeg: 315);

    /// <summary>Gets a hard drive with a full capacity bar.</summary>
    public static Geometry DiskFull { get; } = IconGeometries.Create("M3,12 L6,5 H18 L21,12 V19 H3 Z M3,12 H21 M6.5,15.5 H17.5");

    /// <summary>Gets a hard drive with a cross (disk error).</summary>
    public static Geometry DiskError { get; } = IconGeometries.Create("M3,11 L6,4 H18 L21,11 V12 M3,11 H21 M3,11 V18 H12 M15.5,15.5 L20.5,20.5 M20.5,15.5 L15.5,20.5");

    /// <summary>Gets a hard drive with a shield (disk protection).</summary>
    public static Geometry DiskGuard { get; } = IconGeometries.Create("M3,11 L6,4 H18 L19.5,7.5 M3,11 H12 M3,11 V18 H11 M18,11 L22,12.5 V15.5 C22,18.5 20,20.5 18,21.5 C16,20.5 14,18.5 14,15.5 V12.5 Z");
}