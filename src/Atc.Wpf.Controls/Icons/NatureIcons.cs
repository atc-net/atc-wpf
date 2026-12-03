namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons of nature: trees, flowers, a cactus, mountains, waves, a drop, a shell, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class NatureIcons
{
    /// <summary>Gets a leafy tree.</summary>
    public static Geometry Tree { get; } = IconGeometries.Create("M8,16 A4,4 0 0 1 5.5,9 A6.5,6.5 0 0 1 18.5,9 A4,4 0 0 1 16,16 Z M12,22 V11.5 M12,15 L9.5,12.5");

    /// <summary>Gets a pine tree.</summary>
    public static Geometry PineTree { get; } = IconGeometries.Create("M12,2 L6,10 H9 L5,16 H19 L15,10 H18 Z M12,16 V22");

    /// <summary>Gets a palm tree.</summary>
    public static Geometry PalmTree { get; } = IconGeometries.Create("M13,21 C13,17 12.5,13 11,9 M11,9 C8.5,6.5 5,6.5 3,9 M11,9 C13.5,6.5 17.5,6.5 20,9.5 M11,9 C9.5,5.5 7,3.5 4,3.5 M11,9 C13,5 16,3 19,3.5 M8,21 H18");

    /// <summary>Gets a flower.</summary>
    public static Geometry Flower { get; } = IconGeometries.Create("M9,5 A3,3 0 0 1 15,5 A3,3 0 0 1 15,11 A3,3 0 0 1 9,11 A3,3 0 0 1 9,5 Z M12,7.4 A0.6,0.6 0 1 1 11.99,7.4 Z M12,14 V21 M12,19 C12,16.5 14,15 17,15 C17,17.5 15,19 12,19 Z");

    /// <summary>Gets a tulip.</summary>
    public static Geometry Tulip { get; } = IconGeometries.Create("M7,4 L9.5,6.5 L12,3 L14.5,6.5 L17,4 V9 A5,5 0 0 1 7,9 Z M12,14 V21 M12,21 C9,21 6.5,19 6,16 C9,16 11.5,18 12,21");

    /// <summary>Gets a sunflower.</summary>
    public static Geometry Sunflower { get; } = IconGeometries.Create("M12,2 L13.3,4.51 L15.82,3.24 L15.4,6.03 L18.18,6.49 L16.2,8.5 L18.18,10.51 L15.4,10.97 L15.82,13.76 L13.3,12.49 L12,15 L10.7,12.49 L8.18,13.76 L8.6,10.97 L5.82,10.51 L7.8,8.5 L5.82,6.49 L8.6,6.03 L8.18,3.24 L10.7,4.51 Z M12,6.5 A2,2 0 1 1 11.99,6.5 Z M12,15 V22 M12,19 L15,17");

    /// <summary>Gets a cactus.</summary>
    public static Geometry Cactus { get; } = IconGeometries.Create("M10,21 V15 H8 A3,3 0 0 1 5,12 V9 A1.5,1.5 0 0 1 8,9 V12 H10 V5 A2,2 0 0 1 14,5 V10 H16 V7 A1.5,1.5 0 0 1 19,7 V10 A3,3 0 0 1 16,13 H14 V21 M6,21 H18");

    /// <summary>Gets a seedling.</summary>
    public static Geometry Seedling { get; } = IconGeometries.Create("M12,21 V12 M12,12 C12,8.5 9.5,6 5,6 C5,10 8,12 12,12 Z M12,14 C12,10.5 14.5,8 19,8 C19,12 16,14 12,14 Z M7,21 H17");

    /// <summary>Gets a clover.</summary>
    public static Geometry Clover { get; } = IconGeometries.Create("M12,3.5 A3,3 0 1 1 11.99,3.5 Z M7.5,9 A3,3 0 1 1 7.49,9 Z M16.5,9 A3,3 0 1 1 16.49,9 Z M12,12 C12,16 13,19 15.5,21.5");

    /// <summary>Gets a mountain.</summary>
    public static Geometry Mountain { get; } = IconGeometries.Create("M2,20 L9,7 L13,14 L16,10 L22,20 Z M6.85,11 L8.5,12.5 L11.29,11");

    /// <summary>Gets a volcano.</summary>
    public static Geometry Volcano { get; } = IconGeometries.Create("M3,21 L8.5,10 H15.5 L21,21 Z M10,6.5 L9,3.5 M12,6.5 V2.5 M14,6.5 L15,3.5 M8.5,10 C10,12.5 11,13 12,15 C13,13 14,12.5 15.5,10");

    /// <summary>Gets water waves.</summary>
    public static Geometry Waves { get; } = IconGeometries.Create("M2,7 Q4.5,4 7,7 Q9.5,10 12,7 Q14.5,4 17,7 Q19.5,10 22,7 M2,12 Q4.5,9 7,12 Q9.5,15 12,12 Q14.5,9 17,12 Q19.5,15 22,12 M2,17 Q4.5,14 7,17 Q9.5,20 12,17 Q14.5,14 17,17 Q19.5,20 22,17");

    /// <summary>Gets a water droplet.</summary>
    public static Geometry Droplet { get; } = IconGeometries.Create("M12,3 C12,3 6,9.5 6,14 A6,6 0 0 0 18,14 C18,9.5 12,3 12,3 Z");

    /// <summary>Gets a seashell.</summary>
    public static Geometry Shell { get; } = IconGeometries.Create("M12,20 L4,10.5 A8,8 0 0 1 20,10.5 Z M12,20 L7.41,3.95 M12,20 L12,2.5 M12,20 L16.59,3.95 M9.5,20 H14.5");

    /// <summary>Gets a rock.</summary>
    public static Geometry Rock { get; } = IconGeometries.Create("M3,19 L5.5,11 L11,6.5 L17,8.5 L21,14.5 L19.5,19 Z M11,6.5 L13,12 L19.5,19 M13,12 L5.5,11");

    /// <summary>Gets an island with a palm tree.</summary>
    public static Geometry Island { get; } = IconGeometries.Create("M5,18 A8,3.5 0 0 1 19,18 M12,15 C12,12.5 11.5,10 10,7.5 M10,7.5 C8,5.5 5,5.5 3.5,7.5 M10,7.5 C12,5.5 15.5,5.5 17,8 M10,7.5 C9.5,5 7.5,3 5,3 M10,7.5 C11.5,4.5 14,3 16.5,3.5 M2,21 Q4.5,19.4 7,21 Q9.5,22.6 12,21 Q14.5,19.4 17,21 Q19.5,22.6 22,21");

    /// <summary>Gets sparkles.</summary>
    public static Geometry Sparkles { get; } = IconGeometries.Create("M10,3 Q10,10 17,10 Q10,10 10,17 Q10,10 3,10 Q10,10 10,3 Z M18,14 Q18,17 21,17 Q18,17 18,20 Q18,17 15,17 Q18,17 18,14 Z");

    /// <summary>Gets a wooden log.</summary>
    public static Geometry Log { get; } = IconGeometries.Create("M17,7 H6 A3,5 0 0 0 6,17 H17 M14,12 A3,5 0 1 1 20,12 A3,5 0 1 1 14,12 Z M17,12 H17.1");

    /// <summary>Gets footprints.</summary>
    public static Geometry Footprints { get; } = IconGeometries.Create("M5.5,8 A2.5,4 0 1 1 10.5,8 A2.5,4 0 1 1 5.5,8 Z M8,13.9 A1.6,1.6 0 1 1 7.99,13.9 Z M13.5,11 A2.5,4 0 1 1 18.5,11 A2.5,4 0 1 1 13.5,11 Z M16,16.9 A1.6,1.6 0 1 1 15.99,16.9 Z");

    /// <summary>Gets a bouquet of flowers.</summary>
    public static Geometry Bouquet { get; } = IconGeometries.Create("M7,5.3 A2.2,2.2 0 1 1 6.99,5.3 Z M12,2.3 A2.2,2.2 0 1 1 11.99,2.3 Z M17,5.3 A2.2,2.2 0 1 1 16.99,5.3 Z M5,11 H19 L12,22 Z M8,9.7 L9,11 M12,6.7 V11 M16,9.7 L15,11");

    /// <summary>Gets a herb sprig.</summary>
    public static Geometry Herb { get; } = IconGeometries.Create("M12,22 V4 M12,9 C9.5,9 7,7.5 7,5 C9.5,5 12,6.5 12,9 M12,9 C14.5,9 17,7.5 17,5 C14.5,5 12,6.5 12,9 M12,16 C9.5,16 7,14.5 7,12 C9.5,12 12,13.5 12,16 M12,16 C14.5,16 17,14.5 17,12 C14.5,12 12,13.5 12,16");

    /// <summary>Gets a forest of pine trees.</summary>
    public static Geometry Forest { get; } = IconGeometries.Create("M8,4 L3,12 H5.5 L2.5,17 H13.5 L10.5,12 H13 Z M8,17 V21 M16,7 L12.5,12.5 M14,15 H21.5 L18.5,10.5 H20.5 L16,4.5 M18,17 V21 M16,15 V21");

    /// <summary>Gets grass.</summary>
    public static Geometry Grass { get; } = IconGeometries.Create("M3,21 C4,17 4,13 3,9 M7,21 C7,16 8,12 11,8 M12,21 C12,16 12,10 13,4 M17,21 C16.5,16 17,12 20,8 M21,21 C20.5,18 20.5,15 21.5,12");

    /// <summary>Gets an ear of wheat.</summary>
    public static Geometry Wheat { get; } = IconGeometries.Create("M12,22 V5 M12,17 C10,17 8.5,15.5 8.5,13.5 C10.5,13.5 12,15 12,17 M12,17 C14,17 15.5,15.5 15.5,13.5 C13.5,13.5 12,15 12,17 M12,12.5 C10,12.5 8.5,11 8.5,9 C10.5,9 12,10.5 12,12.5 M12,12.5 C14,12.5 15.5,11 15.5,9 C13.5,9 12,10.5 12,12.5 M12,8 C10.5,8 10.5,4 12,2.5 C13.5,4 13.5,8 12,8");
}