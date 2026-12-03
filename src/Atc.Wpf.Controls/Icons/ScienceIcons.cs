namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for science: an atom, a molecule, DNA, a microscope, a telescope, a rocket, a planet, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class ScienceIcons
{
    /// <summary>Gets an atom with electron orbits.</summary>
    public static Geometry Atom { get; } = IconGeometries.Create("M3,12 A9,3.5 0 1 1 21,12 A9,3.5 0 1 1 3,12 Z M7.5,4.21 A9,3.5 60 1 1 16.5,19.79 A9,3.5 60 1 1 7.5,4.21 Z M16.5,4.21 A9,3.5 120 1 1 7.5,19.79 A9,3.5 120 1 1 16.5,4.21 Z M12,12 H12.1");

    /// <summary>Gets a molecule (atoms joined by bonds).</summary>
    public static Geometry Molecule { get; } = IconGeometries.Create("M12,10 A3,3 0 1 1 11.99,10 Z M12,3.5 A2,2 0 1 1 11.99,3.5 Z M12,10 L12,7.5 M18.5,14.75 A2,2 0 1 1 18.49,14.75 Z M14.6,14.5 L16.76,15.75 M5.5,14.75 A2,2 0 1 1 5.49,14.75 Z M9.4,14.5 L7.24,15.75");

    /// <summary>Gets a DNA double helix.</summary>
    public static Geometry Dna { get; } = IconGeometries.Create("M7,2 C7,7 17,7 17,12 C17,17 7,17 7,22 M17,2 C17,7 7,7 7,12 C7,17 17,17 17,22 M9.5,12 H14.5 M10,3.5 H14 M10,20.5 H14");

    /// <summary>Gets a microscope.</summary>
    public static Geometry Microscope { get; } = IconGeometries.Create("M8,4.5 L11,3 L15,11 L12,12.5 Z M13.5,11.8 L14.5,14 M5,21 H19 M8,18 H14 M15,8 A6,6 0 0 1 14,20");

    /// <summary>Gets a telescope on a tripod.</summary>
    public static Geometry Telescope { get; } = IconGeometries.Create("M5.2,8.92 L17.89,3 L19.8,7.08 L7.11,13 Z M3.83,10.37 L6.1,9.31 L7.37,12.03 L5.1,13.09 Z M12,11 L7,21 M12,11 L17,21 M12,11 V21");

    /// <summary>Gets a test tube.</summary>
    public static Geometry TestTube { get; } = IconGeometries.Create("M9,3 H15 M10,3 V18 A2,2 0 0 0 14,18 V3 M10,12 H14", angleDeg: 30);

    /// <summary>Gets a laboratory beaker.</summary>
    public static Geometry Beaker { get; } = IconGeometries.Create("M4,3 H20 M6,3 V19 A2,2 0 0 0 8,21 H16 A2,2 0 0 0 18,19 V3 M6,13 H18");

    /// <summary>Gets a rocket.</summary>
    public static Geometry Rocket { get; } = IconGeometries.Create("M12,2 C16,5 17,10 15,16 H9 C7,10 8,5 12,2 Z M8.5,12 L5,16 V19 L9,16.5 M15.5,12 L19,16 V19 L15,16.5 M12,8 H12.1 M10.5,19 L12,22 L13.5,19");

    /// <summary>Gets a satellite with solar panels.</summary>
    public static Geometry Satellite { get; } = IconGeometries.Create("M9,9 H15 V15 H9 Z M7,12 H9 M15,12 H17 M2,8 H7 V16 H2 Z M17,8 H22 V16 H17 Z", angleDeg: 315);

    /// <summary>Gets a ringed planet.</summary>
    public static Geometry Planet { get; } = IconGeometries.Create("M12,5.5 A6.5,6.5 0 1 1 11.99,5.5 Z M16.69,7.49 A10.5,3.2 -20 1 1 5.52,11.55");

    /// <summary>Gets a comet with its tail.</summary>
    public static Geometry Comet { get; } = IconGeometries.Create("M7.5,13 A3.5,3.5 0 1 1 7.49,13 Z M10.5,14.5 L21,4 M11,18 L16,13 M6,13.5 L11,8.5");

    /// <summary>Gets a spiral galaxy.</summary>
    public static Geometry Galaxy { get; } = IconGeometries.Create("M15,12 C15.06,12.18 15.32,12.66 15.38,13.05 C15.44,13.44 15.45,13.88 15.37,14.31 C15.28,14.74 15.12,15.21 14.86,15.63 C14.61,16.05 14.27,16.48 13.85,16.82 C13.44,17.17 12.93,17.49 12.37,17.7 C11.82,17.91 11.18,18.05 10.54,18.08 C9.9,18.1 9.19,18.03 8.53,17.84 C7.86,17.64 7.16,17.33 6.55,16.91 C5.94,16.48 5.33,15.93 4.85,15.3 C4.37,14.66 3.93,13.9 3.66,13.1 C3.38,12.3 3.19,11.38 3.17,10.48 C3.15,9.58 3.47,8.15 3.54,7.69 M9,12 C8.94,11.82 8.68,11.34 8.62,10.95 C8.56,10.56 8.55,10.12 8.63,9.69 C8.72,9.26 8.88,8.79 9.14,8.37 C9.39,7.95 9.73,7.52 10.15,7.18 C10.56,6.83 11.07,6.51 11.63,6.3 C12.18,6.09 12.82,5.95 13.46,5.92 C14.1,5.9 14.81,5.97 15.47,6.16 C16.14,6.36 16.84,6.67 17.45,7.09 C18.06,7.52 18.67,8.07 19.15,8.7 C19.63,9.34 20.07,10.1 20.34,10.9 C20.62,11.7 20.81,12.62 20.83,13.52 C20.85,14.42 20.53,15.85 20.46,16.31 M12,12 H12.1");

    /// <summary>Gets a swinging pendulum.</summary>
    public static Geometry Pendulum { get; } = IconGeometries.Create("M6,3 H18 M12,3 L15.7,14.6 M16.5,14.5 A2.5,2.5 0 1 1 16.49,14.5 Z M5.5,17 A14,14 0 0 0 9,19.5");

    /// <summary>Gets a prism splitting light.</summary>
    public static Geometry Prism { get; } = IconGeometries.Create("M12,5 L19,18 H5 Z M2,15 L8.5,12 M15.5,11.5 L22,8 M16.5,13.5 L22,13 M17.5,15.5 L22,17.5");

    /// <summary>Gets a formula, f(x).</summary>
    public static Geometry Formula { get; } = IconGeometries.Create("M10.5,3.5 A3,3 0 0 0 6.5,6 V20 M4,10.5 H9.5 M14,8 C12.5,10.5 12.5,15.5 14,18 M20,8 C21.5,10.5 21.5,15.5 20,18 M15.5,11 L18.5,15 M18.5,11 L15.5,15");

    /// <summary>Gets the Greek letter sigma (a sum).</summary>
    public static Geometry Sigma { get; } = IconGeometries.Create("M18,4 H6 L13,12 L6,20 H18");

    /// <summary>Gets the Greek letter pi.</summary>
    public static Geometry Pi { get; } = IconGeometries.Create("M4,6 H20 M9,6 C9,12 8,17 6,19 M15,6 V17 A2,2 0 0 0 18.5,18.5");

    /// <summary>Gets the radiation warning sign.</summary>
    public static Geometry Radiation { get; } = IconGeometries.Create("M10,8.54 L7.25,3.77 A9.5,9.5 0 0 1 16.75,3.77 L14,8.54 A4,4 0 0 0 10,8.54 Z M16,12 L21.5,12 A9.5,9.5 0 0 1 16.75,20.23 L14,15.46 A4,4 0 0 0 16,12 Z M10,15.46 L7.25,20.23 A9.5,9.5 0 0 1 2.5,12 L8,12 A4,4 0 0 0 10,15.46 Z M12,12 H12.1");

    /// <summary>Gets a Petri dish with colonies.</summary>
    public static Geometry PetriDish { get; } = IconGeometries.Create("M2,10 A10,4 0 1 1 22,10 A10,4 0 1 1 2,10 Z M2,10 V14 A10,4 0 0 0 22,14 V10 M9,10 H9.1 M14,9 H14.1");

    /// <summary>Gets a Bunsen burner with a flame.</summary>
    public static Geometry BunsenBurner { get; } = IconGeometries.Create("M5,21 H19 M7,21 L9,18 H15 L17,21 M10,18 V11 H14 V18 M14,15 H18 M12,9 C10,7.5 10.5,4.5 12,2 C13.5,4.5 14,7.5 12,9 Z");

    /// <summary>Gets a round-bottom flask.</summary>
    public static Geometry RoundFlask { get; } = IconGeometries.Create("M9.5,3 H14.5 M10.5,3 V8.5 A7,7 0 1 0 13.5,8.5 V3 M6,15 H18");

    /// <summary>Gets a constellation of stars.</summary>
    public static Geometry Constellation { get; } = IconGeometries.Create("M4,15.5 A1.5,1.5 0 1 1 3.99,15.5 Z M9,9.5 A1.5,1.5 0 1 1 8.99,9.5 Z M14.5,12.5 A1.5,1.5 0 1 1 14.49,12.5 Z M19.5,3 A1.5,1.5 0 1 1 19.49,3 Z M18.5,18.5 A1.5,1.5 0 1 1 18.49,18.5 Z M5.92,14.7 L7.08,13.3 M11.63,12.44 L11.87,12.56 M15.9,11.35 L18.1,7.15 M16.16,16.5 L16.84,17.5");

    /// <summary>Gets an integral sign.</summary>
    public static Geometry Integral { get; } = IconGeometries.Create("M16,3.5 A2.5,2.5 0 0 0 12,5.5 V18.5 A2.5,2.5 0 0 1 8,20.5");

    /// <summary>Gets a square-root sign.</summary>
    public static Geometry SquareRoot { get; } = IconGeometries.Create("M3,13 H5 L9,20 L14,4 H21");
}