namespace Atc.Wpf.Controls.Buttons;

/// <summary>
/// The line drawings of the built-in icon pairs of <see cref="IconToggleButton"/> (24 × 24, drawn with a 2-unit round
/// stroke; frozen, shared), the colours the presets use in colour mode, and <see cref="Create"/> for your own icons.
/// </summary>
public static class IconToggleIcons
{
    /// <summary>Gets a closed lock: the shackle down into the body.</summary>
    public static Geometry LockClosed { get; } = Create("M5,11 H19 V21 H5 Z M8,11 V7 A4,4 0 0 1 16,7 V11 M12,15 V17");

    /// <summary>Gets an open lock: the shackle swung up and out on the right.</summary>
    public static Geometry LockOpen { get; } = Create("M5,11 H19 V21 H5 Z M8,11 V7 A4,4 0 0 1 15.5,5 M12,15 V17");

    /// <summary>Gets an open eye: the eye's outline and its pupil.</summary>
    public static Geometry EyeOpen { get; } = Create("M2,12 C5,6.5 8.5,5 12,5 C15.5,5 19,6.5 22,12 C19,17.5 15.5,19 12,19 C8.5,19 5,17.5 2,12 Z M12,9 A3,3 0 1 1 11.99,9 Z");

    /// <summary>Gets a closed eye: the closed lid with four lashes.</summary>
    public static Geometry EyeClosed { get; } = Create("M2,10 C5,15.5 8.5,17 12,17 C15.5,17 19,15.5 22,10 M4.5,14 L2.5,16.5 M9,16.6 L8.2,19.5 M15,16.6 L15.8,19.5 M19.5,14 L21.5,16.5");

    /// <summary>Gets a number sign.</summary>
    public static Geometry NumberOn { get; } = Create("M10,4 L8,20 M16,4 L14,20 M4.5,9 H20 M4,15 H19.5");

    /// <summary>Gets a number sign crossed out.</summary>
    public static Geometry NumberOff { get; } = Create("M10,4 L8,20 M16,4 L14,20 M4.5,9 H20 M4,15 H19.5 M3,3 L21,21");

    /// <summary>Gets a name tag.</summary>
    public static Geometry TextOn { get; } = Create("M3,6 H14 L20,12 L14,18 H3 Z M7,12 H12");

    /// <summary>Gets a name tag crossed out.</summary>
    public static Geometry TextOff { get; } = Create("M3,6 H14 L20,12 L14,18 H3 Z M7,12 H12 M3,3 L21,21");

    /// <summary>Gets an upright pin.</summary>
    public static Geometry PinOn { get; } = Create("M9,3 H15 M10,3 V9 L7,13 H17 L14,9 V3 M12,13 V21");

    /// <summary>Gets a star (filled when used for on).</summary>
    public static Geometry StarFilled { get; } = Create("M12,3 L14.7,8.6 L20.6,9.3 L16.2,13.4 L17.4,19.3 L12,16.4 L6.6,19.3 L7.8,13.4 L3.4,9.3 L9.3,8.6 Z");

    /// <summary>Gets a star outline.</summary>
    public static Geometry StarOutline { get; } = Create("M12,3 L14.7,8.6 L20.6,9.3 L16.2,13.4 L17.4,19.3 L12,16.4 L6.6,19.3 L7.8,13.4 L3.4,9.3 L9.3,8.6 Z");

    /// <summary>Gets a speaker with two sound waves.</summary>
    public static Geometry SoundOn { get; } = Create("M4,9 H8 L13,5 V19 L8,15 H4 Z M16,9 A4,4 0 0 1 16,15 M18.5,6.5 A7.5,7.5 0 0 1 18.5,17.5");

    /// <summary>Gets a speaker with a cross (muted).</summary>
    public static Geometry SoundOff { get; } = Create("M4,9 H8 L13,5 V19 L8,15 H4 Z M16,9 L22,15 M22,9 L16,15");

    /// <summary>Gets a power symbol.</summary>
    public static Geometry PowerOn { get; } = Create("M12,3 V12 M7,6.3 A8,8 0 1 0 17,6.3");

    /// <summary>Gets a power symbol crossed out.</summary>
    public static Geometry PowerOff { get; } = Create("M12,3 V12 M7,6.3 A8,8 0 1 0 17,6.3 M3,3 L21,21");

    /// <summary>Gets two joined chain links.</summary>
    public static Geometry LinkOn { get; } = Create("M8.5,12.5 L6.5,14.5 A3.5,3.5 0 0 0 11.5,19.5 L13.5,17.5 M15.5,11.5 L17.5,9.5 A3.5,3.5 0 0 0 12.5,4.5 L10.5,6.5 M10,14 L14,10");

    /// <summary>Gets two chain links broken apart, with the cracks at the break.</summary>
    public static Geometry LinkOff { get; } = Create("M8.5,12.5 L6.5,14.5 A3.5,3.5 0 0 0 11.5,19.5 L13.5,17.5 M15.5,11.5 L17.5,9.5 A3.5,3.5 0 0 0 12.5,4.5 L10.5,6.5 M4,4 L6,6 M18,18 L20,20 M8,3 V5 M3,8 H5");

    /// <summary>Gets a magnet.</summary>
    public static Geometry SnapOn { get; } = Create("M6,4 V12 A6,6 0 0 0 18,12 V4 M10,4 V12 A2,2 0 0 0 14,12 V4 M6,7 H10 M14,7 H18");

    /// <summary>Gets a magnet crossed out.</summary>
    public static Geometry SnapOff { get; } = Create("M6,4 V12 A6,6 0 0 0 18,12 V4 M10,4 V12 A2,2 0 0 0 14,12 V4 M6,7 H10 M14,7 H18 M3,3 L21,21");

    /// <summary>Gets a grid of 3 × 3.</summary>
    public static Geometry GridOn { get; } = Create("M4,4 H20 V20 H4 Z M9.3,4 V20 M14.7,4 V20 M4,9.3 H20 M4,14.7 H20");

    /// <summary>Gets a grid crossed out.</summary>
    public static Geometry GridOff { get; } = Create("M4,4 H20 V20 H4 Z M9.3,4 V20 M14.7,4 V20 M4,9.3 H20 M4,14.7 H20 M3,3 L21,21");

    /// <summary>Gets a chevron pointing down (expanded).</summary>
    public static Geometry ChevronDown { get; } = Create("M6,9 L12,15 L18,9");

    /// <summary>Gets a chevron pointing right (collapsed).</summary>
    public static Geometry ChevronRight { get; } = Create("M9,6 L15,12 L9,18");

    /// <summary>Gets a bell.</summary>
    public static Geometry BellOn { get; } = Create("M6,17 V11 A6,6 0 0 1 18,11 V17 L20,19 H4 Z M10,21 H14");

    /// <summary>Gets a bell crossed out.</summary>
    public static Geometry BellOff { get; } = Create("M6,17 V11 A6,6 0 0 1 18,11 V17 L20,19 H4 Z M10,21 H14 M3,3 L21,21");

    /// <summary>Gets a plug pushed into its socket.</summary>
    public static Geometry PlugIn { get; } = Create("M2,12 H6 M6,8 H11 V16 H6 Z M11,10 H17 M11,14 H17 M17,7 V17 M17,12 H21");

    /// <summary>Gets a plug pulled out of its socket.</summary>
    public static Geometry PlugOut { get; } = Create("M1,12 H3 M3,8 H8 V16 H3 Z M8,10 H11 M8,14 H11 M17,7 V17 M17,12 H21");

    /// <summary>Gets a play triangle.</summary>
    public static Geometry PlayOn { get; } = Create("M8,5 V19 L19,12 Z");

    /// <summary>Gets two pause bars.</summary>
    public static Geometry Pause { get; } = Create("M8,5 V19 M16,5 V19");

    /// <summary>Gets a funnel.</summary>
    public static Geometry FilterOn { get; } = Create("M4,5 H20 L14,12 V19 L10,17 V12 Z");

    /// <summary>Gets a funnel crossed out.</summary>
    public static Geometry FilterOff { get; } = Create("M4,5 H20 L14,12 V19 L10,17 V12 Z M3,3 L21,21");

    /// <summary>Gets a pencil.</summary>
    public static Geometry EditOn { get; } = Create("M4,20 V16 L16,4 L20,8 L8,20 Z M14,6 L18,10");

    /// <summary>Gets a pencil crossed out.</summary>
    public static Geometry EditOff { get; } = Create("M4,20 V16 L16,4 L20,8 L8,20 Z M14,6 L18,10 M3,3 L21,21");

    /// <summary>Gets an arrow down to a line.</summary>
    public static Geometry AutoScrollOn { get; } = Create("M12,4 V16 M7,11 L12,16 L17,11 M5,20 H19");

    /// <summary>Gets an arrow down to a line, crossed out.</summary>
    public static Geometry AutoScrollOff { get; } = Create("M12,4 V16 M7,11 L12,16 L17,11 M5,20 H19 M3,3 L21,21");

    /// <summary>Gets a crescent moon.</summary>
    public static Geometry Moon { get; } = Create("M20,14.5 A8,8 0 1 1 9.5,4 A6.5,6.5 0 0 0 20,14.5 Z");

    /// <summary>Gets a sun with rays.</summary>
    public static Geometry Sun { get; } = Create("M12,8 A4,4 0 1 1 11.99,8 Z M12,2 V4 M12,20 V22 M2,12 H4 M20,12 H22 M4.9,4.9 L6.3,6.3 M17.7,17.7 L19.1,19.1 M4.9,19.1 L6.3,17.7 M17.7,6.3 L19.1,4.9");

    /// <summary>Gets a ruler laid at a slant.</summary>
    public static Geometry MeasureOn { get; } = Create("M3,15 L15,3 L21,9 L9,21 Z M7,11 L9,13 M10,8 L12,10 M13,5 L15,7");

    /// <summary>Gets a slanted ruler crossed out.</summary>
    public static Geometry MeasureOff { get; } = Create("M3,15 L15,3 L21,9 L9,21 Z M7,11 L9,13 M10,8 L12,10 M13,5 L15,7 M3,3 L21,21");

    /// <summary>Gets rulers along the top and left edges.</summary>
    public static Geometry RulersOn { get; } = Create("M3,3 H21 M3,3 V21 M7,3 V6 M11,3 V5 M15,3 V6 M19,3 V5 M3,7 H6 M3,11 H5 M3,15 H6 M3,19 H5");

    /// <summary>Gets edge rulers crossed out.</summary>
    public static Geometry RulersOff { get; } = Create("M3,3 H21 M3,3 V21 M7,3 V6 M11,3 V5 M15,3 V6 M19,3 V5 M3,7 H6 M3,11 H5 M3,15 H6 M3,19 H5 M3,3 L21,21");

    /// <summary>Gets a cube (3D).</summary>
    public static Geometry Cube { get; } = Create("M12,3 L20,7.5 V16.5 L12,21 L4,16.5 V7.5 Z M4,7.5 L12,12 L20,7.5 M12,12 V21");

    /// <summary>Gets a square (2D).</summary>
    public static Geometry Square { get; } = Create("M5,5 H19 V19 H5 Z");

    /// <summary>Gets an arrow pointing right (forward).</summary>
    public static Geometry ArrowRight { get; } = Create("M4,12 H20 M14,6 L20,12 L14,18");

    /// <summary>Gets an arrow pointing left (reverse).</summary>
    public static Geometry ArrowLeft { get; } = Create("M20,12 H4 M10,6 L4,12 L10,18");

    /// <summary>Gets a lamp with light rays.</summary>
    public static Geometry LampOn { get; } = Create("M12,5 A5,5 0 0 1 15,14 V16 H9 V14 A5,5 0 0 1 12,5 Z M10,19 H14 M12,1 V2.5 M3.5,10 H5 M19,10 H20.5 M5.6,3.6 L6.6,4.6 M18.4,3.6 L17.4,4.6");

    /// <summary>Gets a dark lamp.</summary>
    public static Geometry LampOff { get; } = Create("M12,5 A5,5 0 0 1 15,14 V16 H9 V14 A5,5 0 0 1 12,5 Z M10,19 H14");

    /// <summary>Gets two arrows the opposite way (inverted).</summary>
    public static Geometry ArrowsOpposite { get; } = Create("M4,8 H18 M15,5 L18,8 L15,11 M20,16 H6 M9,13 L6,16 L9,19");

    /// <summary>Gets one arrow (normal).</summary>
    public static Geometry ArrowSingle { get; } = Create("M4,12 H18 M15,9 L18,12 L15,15");

    /// <summary>Gets a flask (simulated).</summary>
    public static Geometry Flask { get; } = Create("M9,3 H15 M10,3 V9 L5,19 A1,1 0 0 0 6,21 H18 A1,1 0 0 0 19,19 L14,9 V3 M7.5,15 H16.5");

    /// <summary>Gets a chip (real hardware).</summary>
    public static Geometry Chip { get; } = Create("M6,6 H18 V18 H6 Z M9,3 V6 M15,3 V6 M9,18 V21 M15,18 V21 M3,9 H6 M3,15 H6 M18,9 H21 M18,15 H21");

    /// <summary>Gets a dot sending waves (live).</summary>
    public static Geometry Broadcast { get; } = Create("M12,11 A1,1 0 1 1 11.99,11 Z M8.5,7.5 A5,5 0 0 0 8.5,14.5 M15.5,7.5 A5,5 0 0 1 15.5,14.5 M5.5,4.5 A9,9 0 0 0 5.5,17.5 M18.5,4.5 A9,9 0 0 1 18.5,17.5");

    /// <summary>Gets a dot without waves (offline).</summary>
    public static Geometry BroadcastOff { get; } = Create("M12,11 A2,2 0 1 1 11.99,11 Z");

    /// <summary>Gets a crosshair (following).</summary>
    public static Geometry CrosshairOn { get; } = Create("M12,7 A5,5 0 1 1 11.99,7 Z M12,2 V6 M12,18 V22 M2,12 H6 M18,12 H22");

    /// <summary>Gets a crosshair crossed out.</summary>
    public static Geometry CrosshairOff { get; } = Create("M12,7 A5,5 0 1 1 11.99,7 Z M12,2 V6 M12,18 V22 M2,12 H6 M18,12 H22 M3,3 L21,21");

    /// <summary>Gets a round dot (filled when used for recording).</summary>
    public static Geometry Dot { get; } = Create("M12,5 A7,7 0 1 1 11.99,5 Z");

    /// <summary>Gets a round dot outline.</summary>
    public static Geometry DotOutline { get; } = Create("M12,5 A7,7 0 1 1 11.99,5 Z");

    /// <summary>Gets a clock face with hands.</summary>
    public static Geometry ClockAnalog { get; } = Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,7 V12 L15,14");

    /// <summary>Gets a digital display.</summary>
    public static Geometry ClockDigital { get; } = Create("M3,7 H21 V17 H3 Z M7,10 V14 M10,10 V14 M13,10 H16 V12 H13 V14 H16");

    /// <summary>Gets a pin tilted over (pulled out).</summary>
    public static Geometry PinOff { get; } = Create("M9,3 H15 M10,3 V9 L7,13 H17 L14,9 V3 M12,13 V21", angleDeg: 45);

    /// <summary>Gets the colour of a locked lock.</summary>
    public static Brush LockedBrush { get; } = CreateBrush(0xD9, 0x77, 0x06);

    /// <summary>Gets the colour of an open lock.</summary>
    public static Brush UnlockedBrush { get; } = CreateBrush(0x16, 0xA3, 0x4A);

    /// <summary>Gets the colour of a favorite, the sun, a lamp.</summary>
    public static Brush AmberBrush { get; } = CreateBrush(0xEA, 0xB3, 0x08);

    /// <summary>Gets the colour of power on, a connection made, go.</summary>
    public static Brush GoodBrush { get; } = CreateBrush(0x16, 0xA3, 0x4A);

    /// <summary>Gets the colour of a connection lost, stop, recording, live.</summary>
    public static Brush BadBrush { get; } = CreateBrush(0xDC, 0x26, 0x26);

    /// <summary>Gets the colour of anything on (shown).</summary>
    public static Brush OnBrush { get; } = CreateBrush(0x25, 0x63, 0xEB);

    /// <summary>Gets the colour of anything off (hidden).</summary>
    public static Brush OffBrush { get; } = CreateBrush(0x9C, 0xA3, 0xAF);

    /// <summary>Creates a frozen icon from path data in a 24 × 24 box (drawn with a 2-unit round stroke), optionally turned.</summary>
    /// <param name="pathData">The path data, e.g. <c>M4,12 H20</c>.</param>
    /// <param name="angleDeg">How far to turn it about the middle of the box, clockwise, in degrees.</param>
    /// <returns>The icon.</returns>
    public static Geometry Create(
        string pathData,
        double angleDeg = 0)
    {
        var geometry = Geometry.Parse(pathData);
        if (angleDeg != 0)
        {
            geometry = geometry.Clone();
            geometry.Transform = new RotateTransform(angleDeg, 12, 12);
        }

        geometry.Freeze();
        return geometry;
    }

    /// <summary>Creates a frozen brush of a colour.</summary>
    /// <param name="red">The red part.</param>
    /// <param name="green">The green part.</param>
    /// <param name="blue">The blue part.</param>
    /// <returns>The brush.</returns>
    public static Brush CreateBrush(
        byte red,
        byte green,
        byte blue)
    {
        var brush = new SolidColorBrush(Color.FromRgb(red, green, blue));
        brush.Freeze();
        return brush;
    }
}