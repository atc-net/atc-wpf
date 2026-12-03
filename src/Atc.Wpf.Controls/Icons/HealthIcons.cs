namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for health and care: a heartbeat, a capsule, a syringe, a stethoscope, a first aid kit, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class HealthIcons
{
    /// <summary>Gets a heartbeat (pulse line).</summary>
    public static Geometry Heartbeat { get; } = IconGeometries.Create("M2,12 H7 L9,7 L12,17 L14,10 L15.5,12 H22");

    /// <summary>Gets a heart with a pulse line.</summary>
    public static Geometry HeartPulse { get; } = IconGeometries.Create("M12,20 L4.5,12.5 A4.5,4.5 0 0 1 12,6.5 A4.5,4.5 0 0 1 19.5,12.5 Z M3,12 H8 L10,9 L12,15 L14,12 H21");

    /// <summary>Gets an awareness ribbon.</summary>
    public static Geometry AwarenessRibbon { get; } = IconGeometries.Create("M8,21 L14.5,11 C16,8.5 16,6.5 15.5,5 C15,3.5 13.5,3 12,3 C10.5,3 9,3.5 8.5,5 C8,6.5 8,8.5 9.5,11 L16,21");

    /// <summary>Gets a capsule (medicine).</summary>
    public static Geometry Capsule { get; } = IconGeometries.Create("M8,8.5 H16 A3.5,3.5 0 0 1 16,15.5 H8 A3.5,3.5 0 0 1 8,8.5 Z M12,8.5 V15.5", angleDeg: 45);

    /// <summary>Gets a pill bottle.</summary>
    public static Geometry Pills { get; } = IconGeometries.Create("M7,3 H17 V7 H7 Z M8,7 V20 A1,1 0 0 0 9,21 H15 A1,1 0 0 0 16,20 V7 M12,11 V17 M9,14 H15");

    /// <summary>Gets a syringe.</summary>
    public static Geometry Syringe { get; } = IconGeometries.Create("M9,6 H15 V16 H9 Z M7,6 H17 M12,6 V2 M9.5,2 H14.5 M12,16 V21 M9,10 H11 M9,13 H11", angleDeg: 45);

    /// <summary>Gets a stethoscope.</summary>
    public static Geometry Stethoscope { get; } = IconGeometries.Create("M5,3 H7 M13,3 H15 M6,3 V8 A4,4 0 0 0 14,8 V3 M10,12 V15 A4,4 0 0 0 18,15 V13 M18,9 A2,2 0 1 1 17.99,9 Z");

    /// <summary>Gets an adhesive bandage.</summary>
    public static Geometry Bandage { get; } = IconGeometries.Create("M6,8 H18 A4,4 0 0 1 18,16 H6 A4,4 0 0 1 6,8 Z M9.5,8 V16 M14.5,8 V16 M11,11 H11.1 M13,13 H13.1", angleDeg: 315);

    /// <summary>Gets a first aid kit.</summary>
    public static Geometry FirstAid { get; } = IconGeometries.Create("M3,7 H21 V20 H3 Z M9,7 V5 A1,1 0 0 1 10,4 H14 A1,1 0 0 1 15,5 V7 M12,10.5 V16.5 M9,13.5 H15");

    /// <summary>Gets a medical cross.</summary>
    public static Geometry MedicalCross { get; } = IconGeometries.Create("M9,3 H15 V9 H21 V15 H15 V21 H9 V15 H3 V9 H9 Z");

    /// <summary>Gets a tooth.</summary>
    public static Geometry Tooth { get; } = IconGeometries.Create("M7,3 C4.5,3 3.5,5.5 4,8 C4.5,11 6,12 6.5,15 L7.5,20 C7.8,21.5 9.5,21.5 10,20 L11,16 C11.3,15 12.7,15 13,16 L14,20 C14.5,21.5 16.2,21.5 16.5,20 L17.5,15 C18,12 19.5,11 20,8 C20.5,5.5 19.5,3 17,3 C15,3 14,4.5 12,4.5 C10,4.5 9,3 7,3 Z");

    /// <summary>Gets a wheelchair (accessibility).</summary>
    public static Geometry Wheelchair { get; } = IconGeometries.Create("M10,2.5 A1.5,1.5 0 1 1 9.99,2.5 Z M10,7 V13 H15 L17,19 H19.5 M10,10 H14 M6.5,12.5 A5,5 0 1 0 14.8,17.3");

    /// <summary>Gets a virus.</summary>
    public static Geometry Virus { get; } = IconGeometries.Create("M12,7 A5,5 0 1 1 11.99,7 Z M12,7 V4 M12,17 V20 M7,12 H4 M17,12 H20 M8.5,8.5 L6.3,6.3 M15.5,15.5 L17.7,17.7 M8.5,15.5 L6.3,17.7 M15.5,8.5 L17.7,6.3 M10.5,4 H13.5 M10.5,20 H13.5 M4,10.5 V13.5 M20,10.5 V13.5 M5.2,7.4 L7.4,5.2 M16.6,18.8 L18.8,16.6 M5.2,16.6 L7.4,18.8 M16.6,5.2 L18.8,7.4");

    /// <summary>Gets a face mask.</summary>
    public static Geometry Mask { get; } = IconGeometries.Create("M6,8 Q12,6 18,8 V14 Q12,18 6,14 Z M6,9 Q3,9 3,11.5 Q3,14 6,13 M18,9 Q21,9 21,11.5 Q21,14 18,13 M9,11 H15 M9,14 H15");

    /// <summary>Gets a drop of blood.</summary>
    public static Geometry BloodDrop { get; } = IconGeometries.Create("M12,3 C12,3 6,10 6,14.5 A6,6 0 0 0 18,14.5 C18,10 12,3 12,3 Z M12,11.5 V17.5 M9,14.5 H15");

    /// <summary>Gets a pair of lungs.</summary>
    public static Geometry Lungs { get; } = IconGeometries.Create("M12,3 V12 M12,9 L9.5,11 M12,9 L14.5,11 M9,7 C6,7 4,11 4,16 C4,19 5,20 7,20 C8.5,20 9.5,19 9.5,17 V9 M15,7 C18,7 20,11 20,16 C20,19 19,20 17,20 C15.5,20 14.5,19 14.5,17 V9");

    /// <summary>Gets a brain.</summary>
    public static Geometry Brain { get; } = IconGeometries.Create("M12,4 C10,3 8,3.5 7.5,5.5 C5.5,5.5 4,7 4.5,9.5 C3,10.5 3,13 4.5,14 C4,16.5 5.5,18.5 8,18.5 C8.5,20 10.5,20.5 12,19.5 Z M12,4 C14,3 16,3.5 16.5,5.5 C18.5,5.5 20,7 19.5,9.5 C21,10.5 21,13 19.5,14 C20,16.5 18.5,18.5 16,18.5 C15.5,20 13.5,20.5 12,19.5 M8,9 Q9.5,9.5 9.5,11 M8,14.5 Q9.5,14 10,15.5 M16,9 Q14.5,9.5 14.5,11 M16,14.5 Q14.5,14 14,15.5");

    /// <summary>Gets an ear.</summary>
    public static Geometry Ear { get; } = IconGeometries.Create("M7,9 A5.5,5.5 0 0 1 18,9 C18,12 15,13 14.5,16 C14,19 12.5,21 10,21 C8.5,21 7.5,20 7,19 M10,9.5 A2.5,2.5 0 0 1 15,9.5 C15,11 13.5,12 12.5,12.5");

    /// <summary>Gets a crutch.</summary>
    public static Geometry Crutch { get; } = IconGeometries.Create("M8,3 H16 M9,3 L12,16 M15,3 L12,16 V21 M10.5,10 H13.5 M10.5,21 H13.5");

    /// <summary>Gets a bathroom scale (weighing).</summary>
    public static Geometry Scale { get; } = IconGeometries.Create("M6,4 H18 A2,2 0 0 1 20,6 V18 A2,2 0 0 1 18,20 H6 A2,2 0 0 1 4,18 V6 A2,2 0 0 1 6,4 Z M8,11 A4,4 0 0 1 16,11 Z M12,11 L13.5,8.5");

    /// <summary>Gets sleep (Zzz).</summary>
    public static Geometry Sleep { get; } = IconGeometries.Create("M3,11 H11 L3,20 H11 M14,4 H20 L14,10 H20");

    /// <summary>Gets a person walking.</summary>
    public static Geometry Walking { get; } = IconGeometries.Create("M13,2 A2,2 0 1 1 12.99,2 Z M12.5,7.5 L11,14 L9,18 L8,21 M11,14 L14,17 L15,21 M12,9 L9,11 L8,14 M12,9 L15,11 L17,12");
}