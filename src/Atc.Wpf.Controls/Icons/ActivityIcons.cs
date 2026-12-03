namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for sport, games, music and hobbies: a football, dice, a puzzle piece, a guitar, a kite, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class ActivityIcons
{
    /// <summary>Gets a football (soccer ball).</summary>
    public static Geometry Football { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,8.5 L15.3,10.9 L14.1,14.8 H9.9 L8.7,10.9 Z M12,8.5 V3 M15.3,10.9 L20.6,9.2 M14.1,14.8 L17.3,19.3 M9.9,14.8 L6.7,19.3 M8.7,10.9 L3.4,9.2");

    /// <summary>Gets a basketball.</summary>
    public static Geometry Basketball { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,3 V21 M3,12 H21 M5.6,5.7 A9,9 0 0 1 5.6,18.3 M18.4,5.7 A9,9 0 0 0 18.4,18.3");

    /// <summary>Gets a tennis racket.</summary>
    public static Geometry Tennis { get; } = IconGeometries.Create("M12,2 A5,6 0 1 1 11.99,2 Z M12,14 V22 M7.3,6 H16.7 M7.3,10 H16.7 M10,2.5 V13.5 M14,2.5 V13.5", angleDeg: 45);

    /// <summary>Gets a baseball bat and ball.</summary>
    public static Geometry Baseball { get; } = IconGeometries.Create("M16.6,4.6 A2,2 0 0 1 19.4,7.4 L8.7,16.7 L7.3,15.3 Z M8,16 L4.5,19.5 M3.5,18.5 L5.5,20.5 M7,4 A2.5,2.5 0 1 1 6.99,4 Z");

    /// <summary>Gets a volleyball.</summary>
    public static Geometry Volleyball { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,12 A9,9 0 0 1 12,3 M12,12 A9,9 0 0 1 19.8,16.5 M12,12 A9,9 0 0 1 4.2,16.5");

    /// <summary>Gets a golf flag in the hole.</summary>
    public static Geometry Golf { get; } = IconGeometries.Create("M9,19.5 V3 L17,6.5 L9,10 M4,19.5 A8,2 0 0 0 20,19.5 A8,2 0 0 0 4,19.5 Z");

    /// <summary>Gets a bowling pin and ball.</summary>
    public static Geometry Bowling { get; } = IconGeometries.Create("M7,3 C9,3 9.5,5.5 8.2,8 C11,11 11,16 9,21 H5 C3,16 3,11 5.8,8 C4.5,5.5 5,3 7,3 Z M17.5,13 A4,4 0 1 1 17.49,13 Z M16.5,15.5 H16.6 M18.8,15.2 H18.9");

    /// <summary>Gets a dumbbell (weight training).</summary>
    public static Geometry Dumbbell { get; } = IconGeometries.Create("M8,12 H16 M8,6 V18 M16,6 V18 M5,9 V15 M19,9 V15 M3,12 H5 M19,12 H21");

    /// <summary>Gets a person running.</summary>
    public static Geometry Running { get; } = IconGeometries.Create("M15,3 A2,2 0 1 1 14.99,3 Z M14,8.5 L11,14 L14,16.5 L13,21 M11,14 L9,17.5 H5 M7,10 L10,8 L14,8.5 L16,11.5 H19");

    /// <summary>Gets a person swimming.</summary>
    public static Geometry Swimming { get; } = IconGeometries.Create("M17,7 A2,2 0 1 1 16.99,7 Z M3,14 L8,9 L13,13 M3,18 Q5,16 7,18 Q9,20 11,18 Q13,16 15,18 Q17,20 19,18 Q20,17 21,17");

    /// <summary>Gets a skier going downhill.</summary>
    public static Geometry Skiing { get; } = IconGeometries.Create("M15,2.5 A2,2 0 1 1 14.99,2.5 Z M14,8 L10,12 L14,15 L11,18.3 M13,9 L18,11 L16,19 M3,16 L19,20 Q21,20.5 21,19");

    /// <summary>Gets a skateboard.</summary>
    public static Geometry Skateboard { get; } = IconGeometries.Create("M3,9 Q3.5,12 6,12 H18 Q20.5,12 21,9 M8,15 A2,2 0 1 1 7.99,15 Z M16,15 A2,2 0 1 1 15.99,15 Z");

    /// <summary>Gets a puzzle piece.</summary>
    public static Geometry Puzzle { get; } = IconGeometries.Create("M4,7 H8.5 A2.5,2.5 0 1 1 12.5,7 H17 V11.5 A2.5,2.5 0 1 1 17,15.5 V20 H4 Z");

    /// <summary>Gets a dice showing five.</summary>
    public static Geometry Dice { get; } = IconGeometries.Create("M6,4 H18 A2,2 0 0 1 20,6 V18 A2,2 0 0 1 18,20 H6 A2,2 0 0 1 4,18 V6 A2,2 0 0 1 6,4 Z M8.5,8.5 H8.6 M15.5,8.5 H15.6 M12,12 H12.1 M8.5,15.5 H8.6 M15.5,15.5 H15.6");

    /// <summary>Gets two playing cards.</summary>
    public static Geometry PlayingCards { get; } = IconGeometries.Create("M10,5 H18 A1,1 0 0 1 19,6 V20 A1,1 0 0 1 18,21 H10 A1,1 0 0 1 9,20 V6 A1,1 0 0 1 10,5 Z M9,6.6 L4.5,7.8 L8,20.8 L9,20.5 M14,10 L16.5,13.5 L14,17 L11.5,13.5 Z");

    /// <summary>Gets a chess pawn.</summary>
    public static Geometry Chess { get; } = IconGeometries.Create("M12,3.5 A2.5,2.5 0 1 1 11.99,3.5 Z M9,10.5 H15 M10.5,10.5 C10.5,14 9,16.5 8,20 M13.5,10.5 C13.5,14 15,16.5 16,20 M6,20 H18");

    /// <summary>Gets a kite with its tail.</summary>
    public static Geometry Kite { get; } = IconGeometries.Create("M14,3 L19,8 L14,15 L9,8 Z M9,8 H19 M14,3 V15 M14,15 Q12,17 10,16.5 Q8,16 7,18.5 Q6,21 4,21");

    /// <summary>Gets a balloon on a string.</summary>
    public static Geometry Balloon { get; } = IconGeometries.Create("M12,3 C16.5,3 18,6.5 18,9 C18,13 14.5,16 12,16 C9.5,16 6,13 6,9 C6,6.5 7.5,3 12,3 Z M12,16 L11,18 H13 Z M12,18 C10,19.5 14,20.5 12,22");

    /// <summary>Gets a party popper.</summary>
    public static Geometry Party { get; } = IconGeometries.Create("M3,21 L7.5,9.5 L14.5,16.5 Z M12,8 L13,4 M16,12 L20,11 M15,9 L19,5 M9,4 H9.1 M20,15 H20.1 M17,2.5 H17.1");

    /// <summary>Gets falling confetti.</summary>
    public static Geometry Confetti { get; } = IconGeometries.Create("M4,4 L6,6 M11,3 L10,6 M17,3 L19,5 M7,10 Q8,12 6,13 M14,9 H16 M19,11 L20,14 M5,17 L7,18 M11,15 L12,18 M16,17 L18,19 M9,21 H9.1 M20,20 H20.1");

    /// <summary>Gets a firework bursting.</summary>
    public static Geometry Fireworks { get; } = IconGeometries.Create("M12,2 V5 M5,9 H8 M16,9 H19 M7,4 L9,6 M15,12 L17,14 M7,14 L9,12 M15,6 L17,4 M12,13 V22");

    /// <summary>Gets a painter's palette.</summary>
    public static Geometry Palette { get; } = IconGeometries.Create("M12,3 A9,9 0 0 0 12,21 C13.5,21 14,20 14,19 C14,17.5 13,17 13,16 C13,15 14,14.5 15,14.5 H17 A4,4 0 0 0 21,10.5 C21,6.3 17,3 12,3 Z M7.5,10.5 H7.6 M10,7 H10.1 M14.5,7 H14.6 M8,14.5 H8.1");

    /// <summary>Gets an acoustic guitar.</summary>
    public static Geometry Guitar { get; } = IconGeometries.Create("M9.4,14 A4,4 0 1 0 14.6,14 A3,3 0 1 0 9.4,14 Z M12,9.5 V3 M10.5,3 H13.5 M12,15.5 A1.5,1.5 0 1 1 11.99,15.5 Z", angleDeg: 45);

    /// <summary>Gets a drum with sticks.</summary>
    public static Geometry Drum { get; } = IconGeometries.Create("M4,10 A8,2.5 0 1 0 20,10 A8,2.5 0 1 0 4,10 Z M4,10 V18 A8,2.5 0 0 0 20,18 V10 M10,8 L6,3 M14,8 L18,3");

    /// <summary>Gets piano keys.</summary>
    public static Geometry Piano { get; } = IconGeometries.Create("M3,5 H21 V19 H3 Z M6.5,5 V12 H8.5 V5 M11,5 V12 H13 V5 M15.5,5 V12 H17.5 V5 M7.5,12 V19 M12,12 V19 M16.5,12 V19");

    /// <summary>Gets a trumpet.</summary>
    public static Geometry Trumpet { get; } = IconGeometries.Create("M3,10.5 V13.5 M3,12 H15 L21,7 V17 L15,12 M7,12 V7 M10,12 V7 M13,12 V7 M5,12 V16 H14 V12");

    /// <summary>Gets a violin.</summary>
    public static Geometry Violin { get; } = IconGeometries.Create("M12,9 C14.5,9 15.5,10 15.5,11.5 C15.5,12.5 14.5,13 14.5,14 C14.5,15 16,15.5 16,17.5 C16,20 14,21 12,21 C10,21 8,20 8,17.5 C8,15.5 9.5,15 9.5,14 C9.5,13 8.5,12.5 8.5,11.5 C8.5,10 9.5,9 12,9 Z M12,9 V4 M12,2 A1.2,1.2 0 1 1 11.99,2 Z M12,15 V19");

    /// <summary>Gets two theatre masks (comedy and tragedy).</summary>
    public static Geometry TheaterMasks { get; } = IconGeometries.Create("M3,7 Q8,5.5 13,7 V13 A5,5 0 0 1 3,13 Z M6,10.5 H6.1 M10,10.5 H10.1 M6,14 Q8,16 10,14 M13,4.5 Q17,3 21,4.5 V10 A5,5 0 0 1 15.5,15 M16.5,7.5 H16.6 M19,7.5 H19.1 M16,12 Q17.5,10.5 19,12");

    /// <summary>Gets a campfire on crossed logs.</summary>
    public static Geometry Campfire { get; } = IconGeometries.Create("M4,20 L20,16 M4,16 L20,20 M12,14 C9,14 8,12 8.5,10 C9,8 11,7 11,4 C13.5,5.5 16,8 15.5,11 C15.2,13 14,14 12,14 Z");

    /// <summary>Gets a fishing rod with a hook.</summary>
    public static Geometry Fishing { get; } = IconGeometries.Create("M3,21 L17,3 M17,3 V17 A2,2 0 0 1 13,17 V16 M6,15.5 L8,17");

    /// <summary>Gets an award rosette with ribbons.</summary>
    public static Geometry Award { get; } = IconGeometries.Create("M12,3 A5.5,5.5 0 1 1 11.99,3 Z M12,6 A2.5,2.5 0 1 1 11.99,6 Z M9,13.2 L8,21 L12,19 L16,21 L15,13.2");

    /// <summary>Gets a stopwatch.</summary>
    public static Geometry Stopwatch { get; } = IconGeometries.Create("M12,6 A7.5,7.5 0 1 1 11.99,6 Z M10,2.5 H14 M12,2.5 V6 M18,6.5 L19.5,8 M12,13.5 V9.5");

    /// <summary>Gets a sports whistle.</summary>
    public static Geometry Whistle { get; } = IconGeometries.Create("M9,8 H21 V12 H14.7 A6,6 0 1 1 9,8 Z M9,12 A2,2 0 1 1 8.99,12 Z");

    /// <summary>Gets a person sitting in a yoga pose.</summary>
    public static Geometry Yoga { get; } = IconGeometries.Create("M12,2.5 A2,2 0 1 1 11.99,2.5 Z M12,8.5 V13 M12,9.5 L8.5,11.5 L6,15.5 M12,9.5 L15.5,11.5 L18,15.5 M4,17.5 Q12,13 20,17.5 Q12,22 4,17.5 Z");

    /// <summary>Gets a winners' podium.</summary>
    public static Geometry Podium { get; } = IconGeometries.Create("M3,21 H21 M4,21 V15 H9 M9,21 V10 H15 V21 M15,13 H20 V21 M12,13 V17");
}