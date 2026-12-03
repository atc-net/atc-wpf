namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons of animals: a cat, a dog, a paw, a fish, a bird, a butterfly, a bee, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class AnimalIcons
{
    /// <summary>Gets a cat's head.</summary>
    public static Geometry Cat { get; } = IconGeometries.Create("M4,9 L5,3 L9.5,6.5 C11,6 13,6 14.5,6.5 L19,3 L20,9 C21,10.5 21,12 21,13 C21,17.5 17,20.5 12,20.5 C7,20.5 3,17.5 3,13 C3,12 3,10.5 4,9 Z M9,12 H9.1 M15,12 H15.1 M11,15 H13 L12,16 Z");

    /// <summary>Gets a dog's head with floppy ears.</summary>
    public static Geometry Dog { get; } = IconGeometries.Create("M7,6 H17 C19,6 19,8 19,10 V14 C19,18 16,20.5 12,20.5 C8,20.5 5,18 5,14 V10 C5,8 5,6 7,6 Z M7,6 C4,5 2,7 3,11 C3.5,13 5,13 5,11 M17,6 C20,5 22,7 21,11 C20.5,13 19,13 19,11 M9.5,11 H9.6 M14.5,11 H14.6 M11,15 H13 L12,16.5 Z");

    /// <summary>Gets a paw print.</summary>
    public static Geometry Paw { get; } = IconGeometries.Create("M12,12 C15,12 18,15.5 18,18 C18,20 16.5,21 15,21 C13.5,21 13,20 12,20 C11,20 10.5,21 9,21 C7.5,21 6,20 6,18 C6,15.5 9,12 12,12 Z M5,8.8 A1.7,1.7 0 1 1 4.99,8.8 Z M9,4.3 A1.7,1.7 0 1 1 8.99,4.3 Z M15,4.3 A1.7,1.7 0 1 1 14.99,4.3 Z M19,8.8 A1.7,1.7 0 1 1 18.99,8.8 Z");

    /// <summary>Gets a fish.</summary>
    public static Geometry Fish { get; } = IconGeometries.Create("M2.5,12 C5,7 12,6 17,12 C12,18 5,17 2.5,12 Z M17,12 L21.5,7.5 V16.5 Z M7,11 H7.1");

    /// <summary>Gets a small bird.</summary>
    public static Geometry Bird { get; } = IconGeometries.Create("M7,18 C4,15 5,10 9,8.5 C9.5,5.5 11.5,4 14,4 C16,4 17.5,5.5 18,7 L21,8 L18,9 C18,14 15,18 10,18 Z M7,18 L3,21 M9,11.5 C11,14 14,14 16,12 M14.5,6.8 H14.6");

    /// <summary>Gets a butterfly.</summary>
    public static Geometry Butterfly { get; } = IconGeometries.Create("M12,7 V18 M12,7 L10,3.5 M12,7 L14,3.5 M12,10 C9,5 4,4 3.5,7 C3,10 6,12 12,12 C8,12 5,14 6,17 C7,20 10,18 12,15 M12,10 C15,5 20,4 20.5,7 C21,10 18,12 12,12 C16,12 19,14 18,17 C17,20 14,18 12,15");

    /// <summary>Gets a bee.</summary>
    public static Geometry Bee { get; } = IconGeometries.Create("M5,14 C5,10.5 8,9 12,9 C16,9 19,10.5 19,14 C19,17.5 16,19 12,19 C8,19 5,17.5 5,14 Z M10,9.2 V18.8 M14,9.2 V18.8 M10,9.2 C7,7 7,3 9.5,3 C11.5,3 12,6 12,9 C12,6 12.5,3 14.5,3 C17,3 17,7 14,9.2 M19,14 H21");

    /// <summary>Gets a ladybird.</summary>
    public static Geometry Ladybug { get; } = IconGeometries.Create("M12,6 A7.5,7.5 0 1 1 11.99,6 Z M8.5,7.2 A3.5,3 0 0 1 15.5,7.2 M12,6 V21 M8.5,11.5 H8.6 M15.5,11.5 H15.6 M8.5,16 H8.6 M15.5,16 H15.6 M10,4.6 L8.5,2.5 M14,4.6 L15.5,2.5");

    /// <summary>Gets a spider.</summary>
    public static Geometry Spider { get; } = IconGeometries.Create("M12,9.5 A3.5,4.5 0 1 1 11.99,9.5 Z M12,5.5 A2,2 0 1 1 11.99,5.5 Z M9,11 L6,7 L5,3 M8.6,13 L4,11 L2.5,8 M8.6,15 L4,16 L2.5,19 M9,17 L6,20 L5,22 M15,11 L18,7 L19,3 M15.4,13 L20,11 L21.5,8 M15.4,15 L20,16 L21.5,19 M15,17 L18,20 L19,22");

    /// <summary>Gets a snail.</summary>
    public static Geometry Snail { get; } = IconGeometries.Create("M14,5.5 A6,6 0 1 1 13.99,5.5 Z M14,11.5 A1.5,1.5 0 0 1 17,11.5 A3,3 0 0 1 11,11.5 M21,19.5 H7 C5,19.5 4,18 4,16 V12 M4,12 L2.5,8.5 M4,12 L5.5,8.5");

    /// <summary>Gets a turtle.</summary>
    public static Geometry Turtle { get; } = IconGeometries.Create("M4,15 A8,7.5 0 0 1 20,15 Z M8,15 L9.5,10.5 H14.5 L16,15 M6.5,15 V18 M17.5,15 V18 M19.5,12.5 C19.5,10.5 22,10 22,12.5 C22,14 21,15 20,15 M4,15 L2.5,16.5");

    /// <summary>Gets a rabbit's head.</summary>
    public static Geometry Rabbit { get; } = IconGeometries.Create("M12,10 A5.5,5.5 0 1 1 11.99,10 Z M9.5,10.6 C8,8 7.5,3 9,2.5 C10.5,2 11,7 11,10.1 M14.5,10.6 C16,8 16.5,3 15,2.5 C13.5,2 13,7 13,10.1 M10,14.5 H10.1 M14,14.5 H14.1 M11.2,17.5 H12.8");

    /// <summary>Gets a mouse's head (animal).</summary>
    public static Geometry Mouse { get; } = IconGeometries.Create("M12,7.5 A6.5,6.5 0 1 1 11.99,7.5 Z M5.5,4.2 A3.3,3.3 0 1 1 5.49,4.2 Z M18.5,4.2 A3.3,3.3 0 1 1 18.49,4.2 Z M10,13 H10.1 M14,13 H14.1 M12,17 H12.1");

    /// <summary>Gets an owl.</summary>
    public static Geometry Owl { get; } = IconGeometries.Create("M6,20 C4,16 4,10 5,4 L9,7 H15 L19,4 C20,10 20,16 18,20 Z M9,8.5 A2.5,2.5 0 1 1 8.99,8.5 Z M15,8.5 A2.5,2.5 0 1 1 14.99,8.5 Z M11,14 L12,16 L13,14");

    /// <summary>Gets a duck.</summary>
    public static Geometry Duck { get; } = IconGeometries.Create("M10,3.5 A3.5,3.5 0 1 1 9.99,3.5 Z M6.5,7 L3,8 L6.7,8.6 M8,10.5 C4,11 3,13 3.5,15 C4.5,19 8,20 12,20 C17,20 21,18 21,13 C19,15 16,15 14,13 C13.5,11.5 13,10.5 12.6,9.5 M9.5,14.5 C11,16 13,16 14.5,15");

    /// <summary>Gets a pig's head.</summary>
    public static Geometry Pig { get; } = IconGeometries.Create("M12,5 A8,8 0 1 1 11.99,5 Z M8.5,15 A3.5,2.5 0 1 1 15.5,15 A3.5,2.5 0 1 1 8.5,15 Z M10.5,15 H10.6 M13.5,15 H13.6 M9,10.5 H9.1 M15,10.5 H15.1 M5.5,8.5 L4,3.5 L9,5.5 M18.5,8.5 L20,3.5 L15,5.5");

    /// <summary>Gets a cow's head.</summary>
    public static Geometry Cow { get; } = IconGeometries.Create("M8,6 H16 L17,13 H7 Z M7,13 C4.5,13 4.5,20.5 8,20.5 H16 C19.5,20.5 19.5,13 17,13 Z M9.5,16.5 H9.6 M14.5,16.5 H14.6 M10,9 H10.1 M14,9 H14.1 M8,6 C6,6 5,4.5 5,3 M16,6 C18,6 19,4.5 19,3 M7.6,8 L3,9 L7.3,10.5 M16.4,8 L21,9 L16.7,10.5");

    /// <summary>Gets a sheep.</summary>
    public static Geometry Sheep { get; } = IconGeometries.Create("M8,16 C5.5,16.5 4.5,14 6,12.5 C4.5,10 7,7.5 9.5,8.5 C10.5,6.5 14,6 15.5,8 C18,7 20.5,9 19.5,11.5 C21,13.5 19.5,16.5 17,16 C16,17.5 9.5,17.5 8,16 Z M6.5,10.5 C4.5,9 2.5,10 2.5,12 C2.5,14 4,15 5.5,14.5 M9.5,17 V21 M15.5,17 V21");

    /// <summary>Gets a whale with a spout.</summary>
    public static Geometry Whale { get; } = IconGeometries.Create("M3,12 H17 C17,8 18.5,6 21,5.5 C20,7 20,9 19.5,11 V13 C19.5,17 16,20 11,20 C6,20 3,17 3,12 Z M8,9 C8,7 7,5.5 5.5,5 M8,9 C8,7 9,5.5 10.5,5 M7,15 H7.1");

    /// <summary>Gets an octopus.</summary>
    public static Geometry Octopus { get; } = IconGeometries.Create("M6,13 V9 A6,6 0 0 1 18,9 V13 Z M6,13 C6,16 5,18 3,19 M9.5,13 C9.5,17 9,19 8,21 M14.5,13 C14.5,17 15,19 16,21 M18,13 C18,16 19,18 21,19 M9.5,9 H9.6 M14.5,9 H14.6");

    /// <summary>Gets a crab.</summary>
    public static Geometry Crab { get; } = IconGeometries.Create("M5,14 C5,10.5 8,9.5 12,9.5 C16,9.5 19,10.5 19,14 C19,16.5 16,18 12,18 C8,18 5,16.5 5,14 Z M6.5,10.5 L4,7 L3,3.5 M4,7 L6.5,4 M17.5,10.5 L20,7 L21,3.5 M20,7 L17.5,4 M5.5,15.5 L2.5,17 M7,17 L5,20 M18.5,15.5 L21.5,17 M17,17 L19,20 M10,9.5 V7.5 M14,9.5 V7.5");

    /// <summary>Gets a snake.</summary>
    public static Geometry Snake { get; } = IconGeometries.Create("M3,20 H15 A2.5,2.5 0 0 0 15,15 H9 A2.5,2.5 0 0 1 9,10 H17 M17,7.5 C20,7.5 21,9 21,10 C21,11 20,12.5 17,12.5 Z");

    /// <summary>Gets a frog's head.</summary>
    public static Geometry Frog { get; } = IconGeometries.Create("M6,9 A3,3 0 1 1 11,7.5 H13 A3,3 0 1 1 18,9 C20.5,10.5 21,13 21,15 C21,18.5 17,20 12,20 C7,20 3,18.5 3,15 C3,13 3.5,10.5 6,9 Z M8.4,6.5 H8.5 M15.6,6.5 H15.7 M8,15 C10,17 14,17 16,15");

    /// <summary>Gets a fox's head.</summary>
    public static Geometry Fox { get; } = IconGeometries.Create("M3,4 L9,8 H15 L21,4 L20,11 L12,20 L4,11 Z M9,12 H9.1 M15,12 H15.1 M12,17 H12.1");

    /// <summary>Gets a bear's head.</summary>
    public static Geometry Bear { get; } = IconGeometries.Create("M12,5.5 A7.5,7.5 0 1 1 11.99,5.5 Z M6,3.5 A2.5,2.5 0 1 1 5.99,3.5 Z M18,3.5 A2.5,2.5 0 1 1 17.99,3.5 Z M9,15.5 A3,2.5 0 1 1 15,15.5 A3,2.5 0 1 1 9,15.5 Z M12,15 H12.1 M9,10.5 H9.1 M15,10.5 H15.1");

    /// <summary>Gets a penguin.</summary>
    public static Geometry Penguin { get; } = IconGeometries.Create("M12,3 C16,3 18,7 18,12 C18,17 17,21 12,21 C7,21 6,17 6,12 C6,7 8,3 12,3 Z M12,10 C14.5,10 15,12 15,14.5 C15,17 14,19 12,19 C10,19 9,17 9,14.5 C9,12 9.5,10 12,10 Z M10,6.5 H10.1 M14,6.5 H14.1 M11,8 L12,9 L13,8 M6,11 L3.5,15 M18,11 L20.5,15");

    /// <summary>Gets a feather.</summary>
    public static Geometry Feather { get; } = IconGeometries.Create("M20,4 C11,4 6,10 6,18 C14,18 20,13 20,4 Z M4,20 L15,9");

    /// <summary>Gets a bone.</summary>
    public static Geometry Bone { get; } = IconGeometries.Create("M7,10 H17 A2.25,2.25 0 1 1 19.5,12 A2.25,2.25 0 1 1 17,14 H7 A2.25,2.25 0 1 1 4.5,12 A2.25,2.25 0 1 1 7,10 Z", angleDeg: -45);

    /// <summary>Gets an elephant.</summary>
    public static Geometry Elephant { get; } = IconGeometries.Create("M2.5,19 C4.5,19 5,18 5,16.5 V11 C5,8 7,6 10,6 H15 C18,6 20,8 20,11 V19 H17 V16 H11 V19 H8 V14 M11,8 C11,10.5 12,12 14,12 M8,9.5 H8.1");

    /// <summary>Gets a horse's head.</summary>
    public static Geometry Horse { get; } = IconGeometries.Create("M18,21 C18,17 17,15 15,13.5 L8.5,16.5 C7,17 5.5,16 5,15 L4.5,14 C4,13 4.3,12 5,11.3 L10,6 L10.5,2.5 L13,5 C17,5.5 20,9 20,14 V21 M11,9 H11.1");
}