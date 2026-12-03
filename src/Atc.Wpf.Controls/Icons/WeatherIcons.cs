namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons of the sky and the weather: the sun, the moon, rain, snow, wind, temperature, fire, a leaf. Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class WeatherIcons
{
    /// <summary>Gets a sun with rays.</summary>
    public static Geometry Sun { get; } = IconGeometries.Create("M12,8 A4,4 0 1 1 11.99,8 Z M12,2 V4 M12,20 V22 M2,12 H4 M20,12 H22 M4.9,4.9 L6.3,6.3 M17.7,17.7 L19.1,19.1 M4.9,19.1 L6.3,17.7 M17.7,6.3 L19.1,4.9");

    /// <summary>Gets a crescent moon.</summary>
    public static Geometry Moon { get; } = IconGeometries.Create("M20,14.5 A8,8 0 1 1 9.5,4 A6.5,6.5 0 0 0 20,14.5 Z");

    /// <summary>Gets a cloud with rain.</summary>
    public static Geometry Rain { get; } = IconGeometries.Create("M7,15 A4,4 0 0 1 6.5,7 A5,5 0 0 1 16,6.5 A4,4 0 0 1 17,15 Z M8,18 L7,21 M12,18 L11,21 M16,18 L15,21");

    /// <summary>Gets a snowflake (snow, frost).</summary>
    public static Geometry Snowflake { get; } = IconGeometries.Create("M12,2 V22 M3.34,7 L20.66,17 M3.34,17 L20.66,7 M14.50,3.00 L12.00,5.50 L9.50,3.00 M21.04,9.67 L17.63,8.75 L18.54,5.33 M18.54,18.67 L17.63,15.25 L21.04,14.33 M9.50,21.00 L12.00,18.50 L14.50,21.00 M2.96,14.33 L6.37,15.25 L5.46,18.67 M5.46,5.33 L6.37,8.75 L2.96,9.67");

    /// <summary>Gets wind.</summary>
    public static Geometry Wind { get; } = IconGeometries.Create("M3,8 H13 A2.5,2.5 0 1 0 10.5,5.5 M3,12 H18 A2.5,2.5 0 1 1 15.5,14.5 M3,16 H11 A2.5,2.5 0 1 1 8.5,18.5");

    /// <summary>Gets a thermometer (temperature).</summary>
    public static Geometry Thermometer { get; } = IconGeometries.Create("M10,14 V5 A2,2 0 0 1 14,5 V14 A4,4 0 1 1 10,14 Z M12,9 V17");

    /// <summary>Gets a flame (fire, heat).</summary>
    public static Geometry Fire { get; } = IconGeometries.Create("M12,22 A7,7 0 0 1 5,15 C5,10 9,8 9,3 C13,5 15,8 15,11 C16,10 16.5,9 16.5,8 C18.5,10 19,12.5 19,15 A7,7 0 0 1 12,22 Z");

    /// <summary>Gets a leaf (eco, nature).</summary>
    public static Geometry Leaf { get; } = IconGeometries.Create("M5,19 C5,10 11,4 20,4 C20,13 14,19 5,19 Z M3,21 L13,11");
}