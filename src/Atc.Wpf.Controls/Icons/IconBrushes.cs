namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// The colours of the icons in colour mode (<see cref="Atc.Wpf.Controls.Buttons.IconColorMode.Colored"/>); frozen.
/// </summary>
public static class IconBrushes
{
    /// <summary>Gets the colour of a locked lock.</summary>
    public static Brush Locked { get; } = IconGeometries.CreateBrush(0xD9, 0x77, 0x06);

    /// <summary>Gets the colour of an open lock.</summary>
    public static Brush Unlocked { get; } = IconGeometries.CreateBrush(0x16, 0xA3, 0x4A);

    /// <summary>Gets the colour of a favorite, the sun, a lamp.</summary>
    public static Brush Amber { get; } = IconGeometries.CreateBrush(0xEA, 0xB3, 0x08);

    /// <summary>Gets the colour of power on, a connection made, go.</summary>
    public static Brush Good { get; } = IconGeometries.CreateBrush(0x16, 0xA3, 0x4A);

    /// <summary>Gets the colour of a connection lost, stop, recording, live.</summary>
    public static Brush Bad { get; } = IconGeometries.CreateBrush(0xDC, 0x26, 0x26);

    /// <summary>Gets the colour of anything on (shown).</summary>
    public static Brush On { get; } = IconGeometries.CreateBrush(0x25, 0x63, 0xEB);

    /// <summary>Gets the colour of anything off (hidden).</summary>
    public static Brush Off { get; } = IconGeometries.CreateBrush(0x9C, 0xA3, 0xAF);
}