namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons of things: a lock, a pin, a star, a bell, a lamp, a clock, a calendar, a book, a key, a laptop, a trophy, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class ObjectIcons
{
    /// <summary>Gets a closed lock: the shackle down into the body.</summary>
    public static Geometry LockClosed { get; } = IconGeometries.Create("M5,11 H19 V21 H5 Z M8,11 V7 A4,4 0 0 1 16,7 V11 M12,15 V17");

    /// <summary>Gets an open lock: the shackle swung up and out on the right.</summary>
    public static Geometry LockOpen { get; } = IconGeometries.Create("M5,11 H19 V21 H5 Z M8,11 V7 A4,4 0 0 1 15.5,5 M12,15 V17");

    /// <summary>Gets an upright pin.</summary>
    public static Geometry Pin { get; } = IconGeometries.Create("M9,3 H15 M10,3 V9 L7,13 H17 L14,9 V3 M12,13 V21");

    /// <summary>Gets a pin tilted over (pulled out).</summary>
    public static Geometry PinOff { get; } = IconGeometries.Create("M9,3 H15 M10,3 V9 L7,13 H17 L14,9 V3 M12,13 V21", angleDeg: 45);

    /// <summary>Gets a star (filled when used for on).</summary>
    public static Geometry StarFilled { get; } = IconGeometries.Create("M12,3 L14.7,8.6 L20.6,9.3 L16.2,13.4 L17.4,19.3 L12,16.4 L6.6,19.3 L7.8,13.4 L3.4,9.3 L9.3,8.6 Z");

    /// <summary>Gets a star outline.</summary>
    public static Geometry StarOutline { get; } = IconGeometries.Create("M12,3 L14.7,8.6 L20.6,9.3 L16.2,13.4 L17.4,19.3 L12,16.4 L6.6,19.3 L7.8,13.4 L3.4,9.3 L9.3,8.6 Z");

    /// <summary>Gets a bell.</summary>
    public static Geometry Bell { get; } = IconGeometries.Create("M6,17 V11 A6,6 0 0 1 18,11 V17 L20,19 H4 Z M10,21 H14");

    /// <summary>Gets a bell crossed out.</summary>
    public static Geometry BellOff { get; } = IconGeometries.Create("M6,17 V11 A6,6 0 0 1 18,11 V17 L20,19 H4 Z M10,21 H14 M3,3 L21,21");

    /// <summary>Gets a lamp with light rays.</summary>
    public static Geometry Lamp { get; } = IconGeometries.Create("M12,5 A5,5 0 0 1 15,14 V16 H9 V14 A5,5 0 0 1 12,5 Z M10,19 H14 M12,1 V2.5 M3.5,10 H5 M19,10 H20.5 M5.6,3.6 L6.6,4.6 M18.4,3.6 L17.4,4.6");

    /// <summary>Gets a dark lamp.</summary>
    public static Geometry LampOff { get; } = IconGeometries.Create("M12,5 A5,5 0 0 1 15,14 V16 H9 V14 A5,5 0 0 1 12,5 Z M10,19 H14");

    /// <summary>Gets a flask (simulated).</summary>
    public static Geometry Flask { get; } = IconGeometries.Create("M9,3 H15 M10,3 V9 L5,19 A1,1 0 0 0 6,21 H18 A1,1 0 0 0 19,19 L14,9 V3 M7.5,15 H16.5");

    /// <summary>Gets a chip (real hardware).</summary>
    public static Geometry Chip { get; } = IconGeometries.Create("M6,6 H18 V18 H6 Z M9,3 V6 M15,3 V6 M9,18 V21 M15,18 V21 M3,9 H6 M3,15 H6 M18,9 H21 M18,15 H21");

    /// <summary>Gets a cube (3D).</summary>
    public static Geometry Cube { get; } = IconGeometries.Create("M12,3 L20,7.5 V16.5 L12,21 L4,16.5 V7.5 Z M4,7.5 L12,12 L20,7.5 M12,12 V21");

    /// <summary>Gets a square (2D).</summary>
    public static Geometry Square { get; } = IconGeometries.Create("M5,5 H19 V19 H5 Z");

    /// <summary>Gets a clock face with hands.</summary>
    public static Geometry ClockAnalog { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,7 V12 L15,14");

    /// <summary>Gets a digital display.</summary>
    public static Geometry ClockDigital { get; } = IconGeometries.Create("M3,7 H21 V17 H3 Z M7,10 V14 M10,10 V14 M13,10 H16 V12 H13 V14 H16");

    /// <summary>Gets a window (user interface).</summary>
    public static Geometry Window { get; } = IconGeometries.Create("M3,5 H21 V19 H3 Z M3,9 H21 M6,7 H6.1 M8.5,7 H8.6");

    /// <summary>Gets a calendar.</summary>
    public static Geometry Calendar { get; } = IconGeometries.Create("M4,6 H20 V20 H4 Z M4,10 H20 M8,4 V8 M16,4 V8");

    /// <summary>Gets an open book.</summary>
    public static Geometry Book { get; } = IconGeometries.Create("M12,6 C10,4.5 7,4 3,4.5 V19 C7,18.5 10,19 12,20.5 C14,19 17,18.5 21,19 V4.5 C17,4 14,4.5 12,6 Z M12,6 V20.5");

    /// <summary>Gets a briefcase.</summary>
    public static Geometry Briefcase { get; } = IconGeometries.Create("M3,8 H21 V20 H3 Z M9,8 V5 H15 V8 M3,13 H21");

    /// <summary>Gets a gift.</summary>
    public static Geometry Gift { get; } = IconGeometries.Create("M3,8 H21 V12 H3 Z M5,12 V21 H19 V12 M12,8 V21 M12,8 C10,4 6,4 7.5,6.5 C8.5,8 12,8 12,8 M12,8 C14,4 18,4 16.5,6.5 C15.5,8 12,8 12,8");

    /// <summary>Gets a wrench (tools, maintenance).</summary>
    public static Geometry Wrench { get; } = IconGeometries.Create("M17.29,3.17 L16.52,6.07 L17.93,7.48 L20.83,6.71 A5,5 0 1 1 17.29,3.17 Z M12.46,11.54 L4,20");

    /// <summary>Gets a key.</summary>
    public static Geometry Key { get; } = IconGeometries.Create("M7.5,12.5 A4,4 0 1 1 7.49,12.5 Z M10.3,13.7 L20,4 M16,8 L18.5,10.5 M18.5,5.5 L21,8");

    /// <summary>Gets a keyboard.</summary>
    public static Geometry Keyboard { get; } = IconGeometries.Create("M2,6 H22 V18 H2 Z M6,10 H6.1 M10,10 H10.1 M14,10 H14.1 M18,10 H18.1 M8,14 H16");

    /// <summary>Gets a mobile phone.</summary>
    public static Geometry Phone { get; } = IconGeometries.Create("M7,2 H17 V22 H7 Z M11,18 H13");

    /// <summary>Gets a credit card.</summary>
    public static Geometry CreditCard { get; } = IconGeometries.Create("M2,5 H22 V19 H2 Z M2,9 H22 M6,15 H10");

    /// <summary>Gets a barcode.</summary>
    public static Geometry Barcode { get; } = IconGeometries.Create("M3,5 V19 M6,5 V19 M10,5 V19 M14,5 V19 M17,5 V19 M21,5 V19");

    /// <summary>Gets a QR code.</summary>
    public static Geometry QrCode { get; } = IconGeometries.Create("M3,3 H10 V10 H3 Z M14,3 H21 V10 H14 Z M3,14 H10 V21 H3 Z M14,14 H17 M20,14 V17 M14,18 V21 M17,21 H21 M17,17 H17.1");

    /// <summary>Gets a certificate with a seal.</summary>
    public static Geometry Certificate { get; } = IconGeometries.Create("M15,15 H21 V3 H3 V15 H9 M7,7 H17 M7,10 H13 M12,12 A3,3 0 1 1 11.99,12 Z M10,17.5 V22 L12,20.5 L14,22 V17.5");

    /// <summary>Gets a laptop.</summary>
    public static Geometry Laptop { get; } = IconGeometries.Create("M5,5 H19 V15 H5 Z M2,19 H22");

    /// <summary>Gets a computer mouse.</summary>
    public static Geometry Mouse { get; } = IconGeometries.Create("M12,3 A6,6 0 0 1 18,9 V15 A6,6 0 0 1 6,15 V9 A6,6 0 0 1 12,3 Z M12,7 V10");

    /// <summary>Gets a hard drive.</summary>
    public static Geometry HardDrive { get; } = IconGeometries.Create("M3,13 L6,5 H18 L21,13 V19 H3 Z M3,13 H21 M7,16 H7.1 M11,16 H11.1");

    /// <summary>Gets a calculator.</summary>
    public static Geometry Calculator { get; } = IconGeometries.Create("M5,2 H19 V22 H5 Z M8,6 H16 V9 H8 Z M8,13 H8.1 M12,13 H12.1 M16,13 H16.1 M8,17 H8.1 M12,17 H12.1 M16,17 H16.1");

    /// <summary>Gets a wallet.</summary>
    public static Geometry Wallet { get; } = IconGeometries.Create("M3,7 H20 V19 H3 Z M3,7 L15,3 L16,7 M15,11 H20 V15 H15 Z");

    /// <summary>Gets a shopping cart.</summary>
    public static Geometry ShoppingCart { get; } = IconGeometries.Create("M2,3 H5 L8,15 H19 L21,7 H6 M9,18 A1.5,1.5 0 1 1 8.99,18 Z M18,18 A1.5,1.5 0 1 1 17.99,18 Z");

    /// <summary>Gets a ticket.</summary>
    public static Geometry Ticket { get; } = IconGeometries.Create("M3,7 H21 V10 A2,2 0 0 0 21,14 V17 H3 V14 A2,2 0 0 0 3,10 Z M14,7 V9 M14,11 V13 M14,15 V17");

    /// <summary>Gets a trophy (winner).</summary>
    public static Geometry Trophy { get; } = IconGeometries.Create("M7,4 H17 V10 A5,5 0 0 1 7,10 Z M7,6 H4 V8 A3,3 0 0 0 7,11 M17,6 H20 V8 A3,3 0 0 1 17,11 M12,15 V19 M8,20 H16");

    /// <summary>Gets a medal.</summary>
    public static Geometry Medal { get; } = IconGeometries.Create("M7,3 L10,10.5 M17,3 L14,10.5 M12,10 A5,5 0 1 1 11.99,10 Z M12,13 V17");

    /// <summary>Gets a crown.</summary>
    public static Geometry Crown { get; } = IconGeometries.Create("M3,8 L7,12 L12,5 L17,12 L21,8 L19,18 H5 Z");

    /// <summary>Gets a robot (automation, bot).</summary>
    public static Geometry Robot { get; } = IconGeometries.Create("M5,8 H19 V19 H5 Z M12,4 V8 M12,4 H12.1 M9,12.5 H9.1 M15,12.5 H15.1 M9.5,16 H14.5 M3,12 V15 M21,12 V15");

    /// <summary>Gets a hammer (build, tools).</summary>
    public static Geometry Hammer { get; } = IconGeometries.Create("M6,3 H16 L19,5.5 L16,8 H6 Z M11,8 V22", angleDeg: 315);

    /// <summary>Gets an umbrella.</summary>
    public static Geometry Umbrella { get; } = IconGeometries.Create("M3,12 A9,9 0 0 1 21,12 Z M12,12 V18 A2,2 0 0 1 8,18");

    /// <summary>Gets a building (company, office).</summary>
    public static Geometry Building { get; } = IconGeometries.Create("M5,21 V3 H15 V21 M15,9 H19 V21 M3,21 H21 M8,7 H8.1 M12,7 H12.1 M8,11 H8.1 M12,11 H12.1 M8,15 H8.1 M12,15 H12.1");

    /// <summary>Gets an archive box.</summary>
    public static Geometry Archive { get; } = IconGeometries.Create("M3,4 H21 V8 H3 Z M5,8 V20 H19 V8 M10,12 H14");

    /// <summary>Gets a diamond (premium, value).</summary>
    public static Geometry Diamond { get; } = IconGeometries.Create("M6,4 H18 L22,9 L12,21 L2,9 Z M2,9 H22 M8.5,9 L12,21 L15.5,9");

    /// <summary>Gets an anchor.</summary>
    public static Geometry Anchor { get; } = IconGeometries.Create("M12,3 A2,2 0 1 1 11.99,3 Z M12,7 V21 M8,11 H16 M4,13 A8,8 0 0 0 20,13");

    /// <summary>Gets a terminal (console, command line).</summary>
    public static Geometry Terminal { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M7,9 L10,12 L7,15 M12,15 H17");

    /// <summary>Gets a filing cabinet with two drawers.</summary>
    public static Geometry FileCabinet { get; } = IconGeometries.Create("M5,2 H19 V22 H5 Z M5,12 H19 M10,7 H14 M10,17 H14");

    /// <summary>Gets a traffic cone (under construction).</summary>
    public static Geometry Construction { get; } = IconGeometries.Create("M3,20 H21 M6,20 L10,3 H14 L18,20 M8.6,9 H15.4 M7.4,14 H16.6");

    /// <summary>Gets a calendar with an arrow leaving it (start date).</summary>
    public static Geometry DateFrom { get; } = IconGeometries.Create("M3,6 H15 V19 H3 Z M3,10 H15 M6.5,4 V8 M11.5,4 V8 M13,15 H22 M19,12 L22,15 L19,18");

    /// <summary>Gets an arrow into a calendar (end date).</summary>
    public static Geometry DateTo { get; } = IconGeometries.Create("M9,6 H21 V19 H9 Z M9,10 H21 M12.5,4 V8 M17.5,4 V8 M2,15 H11 M8,12 L11,15 L8,18");

    /// <summary>Gets a clock with an arc arrow over it (time span).</summary>
    public static Geometry TimeSpan { get; } = IconGeometries.Create("M12,7.5 A6,6 0 1 1 11.99,7.5 Z M12,10.5 V13.5 L14,15 M3.39,9.49 A9.5,9.5 0 0 1 20.23,8.75 M17.33,7.97 L20.23,8.75 L21,5.85");
}