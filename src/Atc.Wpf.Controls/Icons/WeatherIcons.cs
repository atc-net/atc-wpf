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

    /// <summary>Gets an overcast sky with two clouds.</summary>
    public static Geometry Cloudy { get; } = IconGeometries.Create("M6.15,18.75 A3.4,3.4 0 0 1 5.72,11.95 A4.25,4.25 0 0 1 13.8,11.52 A3.4,3.4 0 0 1 14.65,18.75 Z M10.4,6.3 A4.5,4.5 0 0 1 18.5,8 A3.5,3.5 0 0 1 20,15");

    /// <summary>Gets a sun behind a cloud.</summary>
    public static Geometry CloudSun { get; } = IconGeometries.Create("M5.2,10.5 A3.5,3.5 0 1 1 11.3,7.2 M2.8,8 L1.3,8 M4.32,4.32 L3.26,3.26 M8,2.8 L8,1.3 M11.68,4.32 L12.74,3.26 M4.32,11.68 L3.26,12.74 M11.2,18 A3.2,3.2 0 0 1 10.8,11.6 A4,4 0 0 1 18.4,11.2 A3.2,3.2 0 0 1 19.2,18 Z");

    /// <summary>Gets a moon behind a cloud.</summary>
    public static Geometry CloudMoon { get; } = IconGeometries.Create("M11.50,8.20 A4.80,4.80 0 1 1 5.20,1.90 A3.90,3.90 0 0 0 11.50,8.20 Z M11.2,18 A3.2,3.2 0 0 1 10.8,11.6 A4,4 0 0 1 18.4,11.2 A3.2,3.2 0 0 1 19.2,18 Z");

    /// <summary>Gets a cloud with snow.</summary>
    public static Geometry CloudSnow { get; } = IconGeometries.Create("M7,15 A4,4 0 0 1 6.5,7 A5,5 0 0 1 16,6.5 A4,4 0 0 1 17,15 Z M8,18.5 H8.1 M12,18.5 H12.1 M16,18.5 H16.1 M10,21.5 H10.1 M14,21.5 H14.1");

    /// <summary>Gets a cloud with lightning.</summary>
    public static Geometry Thunderstorm { get; } = IconGeometries.Create("M7,15 A4,4 0 0 1 6.5,7 A5,5 0 0 1 16,6.5 A4,4 0 0 1 17,15 Z M13,16 L10.5,19 H13.5 L11,22");

    /// <summary>Gets a cloud with drizzle.</summary>
    public static Geometry Drizzle { get; } = IconGeometries.Create("M7,15 A4,4 0 0 1 6.5,7 A5,5 0 0 1 16,6.5 A4,4 0 0 1 17,15 Z M8,18 V18.6 M12,18 V18.6 M16,18 V18.6 M10,21 V21.6 M14,21 V21.6");

    /// <summary>Gets a cloud with hail.</summary>
    public static Geometry Hail { get; } = IconGeometries.Create("M7,15 A4,4 0 0 1 6.5,7 A5,5 0 0 1 16,6.5 A4,4 0 0 1 17,15 Z M8,18.3 A1.2,1.2 0 1 1 7.99,18.3 Z M12,19.3 A1.2,1.2 0 1 1 11.99,19.3 Z M16,18.3 A1.2,1.2 0 1 1 15.99,18.3 Z");

    /// <summary>Gets a cloud with sleet (rain and snow).</summary>
    public static Geometry Sleet { get; } = IconGeometries.Create("M7,15 A4,4 0 0 1 6.5,7 A5,5 0 0 1 16,6.5 A4,4 0 0 1 17,15 Z M8,18 L7,21 M12,18.5 H12.1 M11,21.5 H11.1 M16,18 L15,21");

    /// <summary>Gets fog.</summary>
    public static Geometry Fog { get; } = IconGeometries.Create("M4,12 A4,4 0 0 1 8,8 A5,5 0 0 1 17.5,8 A3,3 0 0 1 20,12 M3,16 H21 M6,20 H18");

    /// <summary>Gets a tornado.</summary>
    public static Geometry Tornado { get; } = IconGeometries.Create("M3,4 H21 M5,8 H18 M7.5,12 H16.5 M9,16 H14 M11,20 H12.5");

    /// <summary>Gets a hurricane.</summary>
    public static Geometry Hurricane { get; } = IconGeometries.Create("M12,9.5 A2.5,2.5 0 1 1 11.99,9.5 Z M12,9.5 C12,5.5 15,3 19.5,3 M12,14.5 C12,18.5 9,21 4.5,21");

    /// <summary>Gets a sunrise.</summary>
    public static Geometry Sunrise { get; } = IconGeometries.Create("M2,19 H22 M7,19 A5,5 0 0 1 17,19 M6.11,15.6 L4.81,14.85 M17.89,15.6 L19.19,14.85 M12,3 V10.5 M9,6 L12,3 L15,6");

    /// <summary>Gets a sunset.</summary>
    public static Geometry Sunset { get; } = IconGeometries.Create("M2,19 H22 M7,19 A5,5 0 0 1 17,19 M6.11,15.6 L4.81,14.85 M17.89,15.6 L19.19,14.85 M12,3 V10.5 M9,7.5 L12,10.5 L15,7.5");

    /// <summary>Gets a rainbow.</summary>
    public static Geometry Rainbow { get; } = IconGeometries.Create("M2.5,18 A9.5,9.5 0 0 1 21.5,18 M6,18 A6,6 0 0 1 18,18 M9.5,18 A2.5,2.5 0 0 1 14.5,18");

    /// <summary>Gets a snowman.</summary>
    public static Geometry Snowman { get; } = IconGeometries.Create("M12,5 A3,3 0 1 1 11.99,5 Z M12,11 A5,5 0 1 1 11.99,11 Z M9,5 H15 M10.5,5 V2.5 H13.5 V5 M7.5,13.5 L3.5,10.5 M16.5,13.5 L20.5,10.5 M12,14.5 H12.1 M12,17.5 H12.1");

    /// <summary>Gets a full moon.</summary>
    public static Geometry MoonFull { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M9,7.5 A1.5,1.5 0 1 1 8.99,7.5 Z M15,12 A2,2 0 1 1 14.99,12 Z M9.5,16 H9.6");

    /// <summary>Gets a half moon.</summary>
    public static Geometry MoonHalf { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,3 V21");

    /// <summary>Gets a crescent moon with stars.</summary>
    public static Geometry MoonStars { get; } = IconGeometries.Create("M14.50,13.10 A6.40,6.40 0 1 1 6.10,4.70 A5.20,5.20 0 0 0 14.50,13.10 Z M18,3 V7 M16,5 H20 M20,9.5 V12.5 M18.5,11 H21.5");

    /// <summary>Gets humidity (a droplet with a percent sign).</summary>
    public static Geometry Humidity { get; } = IconGeometries.Create("M12,3 C12,3 5.5,10 5.5,14.5 A6.5,6.5 0 0 0 18.5,14.5 C18.5,10 12,3 12,3 Z M10,17.5 L14,12.5 M10,12.5 H10.1 M14,17.5 H14.1");

    /// <summary>Gets a windsock.</summary>
    public static Geometry Windsock { get; } = IconGeometries.Create("M4,22 V3 M4,5 L20,7 V11 L4,13 M10,5.75 V12.25 M15,6.4 V11.6");
}