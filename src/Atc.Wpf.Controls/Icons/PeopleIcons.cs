namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons of people: a user, a group, adding a user, a raised hand, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class PeopleIcons
{
    /// <summary>Gets a person (user, account).</summary>
    public static Geometry User { get; } = IconGeometries.Create("M12,4 A4,4 0 1 1 11.99,4 Z M4,21 A8,8 0 0 1 20,21");

    /// <summary>Gets two people (users, group).</summary>
    public static Geometry Users { get; } = IconGeometries.Create("M9,5 A3.5,3.5 0 1 1 8.99,5 Z M2,20 A7,7 0 0 1 16,20 M16,5.3 A3.5,3.5 0 0 1 16,12.2 M18,14 A6,6 0 0 1 22,20");

    /// <summary>Gets a person with a plus (add a user).</summary>
    public static Geometry UserAdd { get; } = IconGeometries.Create("M10,4 A4,4 0 1 1 9.99,4 Z M2,21 A8,8 0 0 1 18,21 M19,6 V12 M16,9 H22");

    /// <summary>Gets a raised hand (stop, raise a hand).</summary>
    public static Geometry Hand { get; } = IconGeometries.Create("M8,13 V5.5 A1.5,1.5 0 0 1 11,5.5 V11 M11,10 V4 A1.5,1.5 0 0 1 14,4 V11 M14,10 V5.5 A1.5,1.5 0 0 1 17,5.5 V12 M17,9.5 A1.5,1.5 0 0 1 20,9.5 V15 A7,7 0 0 1 13,22 H12 A7,7 0 0 1 6,19 L3.5,14.5 A1.5,1.5 0 0 1 6,13 L8,15");

    /// <summary>Gets an ID card.</summary>
    public static Geometry IdCard { get; } = IconGeometries.Create("M2,5 H22 V19 H2 Z M8,8.5 A2,2 0 1 1 7.99,8.5 Z M4.5,16 A3.5,3.5 0 0 1 11.5,16 M14,10 H19 M14,14 H19");

    /// <summary>Gets a person with a minus (remove a user).</summary>
    public static Geometry UserRemove { get; } = IconGeometries.Create("M10,4 A4,4 0 1 1 9.99,4 Z M2,21 A8,8 0 0 1 18,21 M16,9 H22");

    /// <summary>Gets a person with a check mark (verified user).</summary>
    public static Geometry UserCheck { get; } = IconGeometries.Create("M10,4 A4,4 0 1 1 9.99,4 Z M2,21 A8,8 0 0 1 18,21 M16,9 L18,11 L22,7");

    /// <summary>Gets a person with a pencil (edit a user).</summary>
    public static Geometry UserEdit { get; } = IconGeometries.Create("M9,4 A4,4 0 1 1 8.99,4 Z M2,21 A7.5,7.5 0 0 1 12.5,14.2 M13,21 V18 L19,12 L22,15 L16,21 Z");

    /// <summary>Gets a person with a magnifier (find a user).</summary>
    public static Geometry UserSearch { get; } = IconGeometries.Create("M9,4 A4,4 0 1 1 8.99,4 Z M2,21 A7.5,7.5 0 0 1 11,13.6 M17,13 A3,3 0 1 1 16.99,13 Z M19.2,18.2 L22,21");

    /// <summary>Gets a person in a circle (account).</summary>
    public static Geometry UserCircle { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,6.5 A3,3 0 1 1 11.99,6.5 Z M6,18.7 A7,7 0 0 1 18,18.7");

    /// <summary>Gets three people (group, team).</summary>
    public static Geometry Group { get; } = IconGeometries.Create("M12,4 A3,3 0 1 1 11.99,4 Z M6.5,20 A5.5,5.5 0 0 1 17.5,20 M5.5,6.5 A2.5,2.5 0 0 0 5.5,11.5 M2,18 A4.5,4.5 0 0 1 5,13.8 M18.5,6.5 A2.5,2.5 0 0 1 18.5,11.5 M22,18 A4.5,4.5 0 0 0 19,13.8");

    /// <summary>Gets an adult and a child (family).</summary>
    public static Geometry Family { get; } = IconGeometries.Create("M7.5,5 A3,3 0 1 1 7.49,5 Z M2,20 A5.5,5.5 0 0 1 13,20 M18,11.5 A2,2 0 1 1 17.99,11.5 Z M15,20 A3,3 0 0 1 21,20");

    /// <summary>Gets a baby's face with a curl.</summary>
    public static Geometry Baby { get; } = IconGeometries.Create("M12,5 A8,8 0 1 1 11.99,5 Z M12,5 C11,2.5 14.5,2.5 14,4.5 M9.5,12 H9.6 M14.5,12 H14.6 M10,16 A2.5,2.5 0 0 0 14,16");

    /// <summary>Gets a smiling face.</summary>
    public static Geometry FaceSmile { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M9,10 H9.1 M15,10 H15.1 M8.5,14.5 A4,4 0 0 0 15.5,14.5");

    /// <summary>Gets a sad face.</summary>
    public static Geometry FaceSad { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M9,10 H9.1 M15,10 H15.1 M8.5,17 A4,4 0 0 1 15.5,17");

    /// <summary>Gets a neutral face.</summary>
    public static Geometry FaceNeutral { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M9,10 H9.1 M15,10 H15.1 M9,15.5 H15");

    /// <summary>Gets a laughing face.</summary>
    public static Geometry FaceLaugh { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M9,9.5 H9.1 M15,9.5 H15.1 M8,13.5 H16 A4,4 0 0 1 8,13.5 Z");

    /// <summary>Gets a winking face.</summary>
    public static Geometry FaceWink { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M7.5,10 H10.5 M15,10 H15.1 M8.5,14.5 A4,4 0 0 0 15.5,14.5");

    /// <summary>Gets a surprised face.</summary>
    public static Geometry FaceSurprised { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M9,9.5 H9.1 M15,9.5 H15.1 M12,13.5 A2,2 0 1 1 11.99,13.5 Z");

    /// <summary>Gets an angry face.</summary>
    public static Geometry FaceAngry { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M7.5,8 L10.5,9.5 M16.5,8 L13.5,9.5 M9,12 H9.1 M15,12 H15.1 M9,17 A3.5,3.5 0 0 1 15,17");

    /// <summary>Gets a face with sunglasses.</summary>
    public static Geometry FaceCool { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M5,9.5 H19 M7,9.5 V10.5 A2,2 0 0 0 11,10.5 V9.5 M13,9.5 V10.5 A2,2 0 0 0 17,10.5 V9.5 M9,15 A4,4 0 0 0 15,15");

    /// <summary>Gets a face blowing a kiss.</summary>
    public static Geometry FaceKiss { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M9,9.5 H9.1 M15,9.5 H15.1 M11,13 Q14,14 11,15 Q14,16 11,17");

    /// <summary>Gets a sleeping face.</summary>
    public static Geometry FaceSleep { get; } = IconGeometries.Create("M11,5 A8,8 0 1 1 10.99,5 Z M6.5,11.5 A1.75,1.75 0 0 0 10,11.5 M12,11.5 A1.75,1.75 0 0 0 15.5,11.5 M9.5,16 H12.5 M18,2 H22 L18,6 H22");

    /// <summary>Gets a thinking face.</summary>
    public static Geometry FaceThinking { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M7.5,7.5 L10,7 M14,8 H16.5 M9,10.5 H9.1 M15,10.5 H15.1 M9.5,16 L14.5,14.5");

    /// <summary>Gets a face with heart eyes.</summary>
    public static Geometry FaceHeartEyes { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M9,12 L7,10 A1.2,1.2 0 0 1 9,8.4 A1.2,1.2 0 0 1 11,10 Z M15,12 L13,10 A1.2,1.2 0 0 1 15,8.4 A1.2,1.2 0 0 1 17,10 Z M8.5,14.5 A4,4 0 0 0 15.5,14.5");

    /// <summary>Gets a hand pointing up with the index finger.</summary>
    public static Geometry HandPoint { get; } = IconGeometries.Create("M8,13 V4.5 A1.5,1.5 0 0 1 11,4.5 V11 M11,10.5 A1.5,1.5 0 0 1 14,10.5 V12 M14,11 A1.5,1.5 0 0 1 17,11 V12.5 M17,12 A1.5,1.5 0 0 1 20,12 V15 A7,7 0 0 1 13,22 H12 A7,7 0 0 1 6,19 L3.5,14.5 A1.5,1.5 0 0 1 6,13 L8,15");

    /// <summary>Gets a waving hand.</summary>
    public static Geometry HandWave { get; } = IconGeometries.Create("M8,13 V5.5 A1.5,1.5 0 0 1 11,5.5 V11 M11,10 V4 A1.5,1.5 0 0 1 14,4 V11 M14,10 V5.5 A1.5,1.5 0 0 1 17,5.5 V12 M17,9.5 A1.5,1.5 0 0 1 20,9.5 V15 A7,7 0 0 1 13,22 H12 A7,7 0 0 1 6,19 L3.5,14.5 A1.5,1.5 0 0 1 6,13 L8,15", angleDeg: -20);

    /// <summary>Gets an address book (contact).</summary>
    public static Geometry Contact { get; } = IconGeometries.Create("M6,3 H20 V21 H6 Z M3,7 H8 M3,12 H8 M3,17 H8 M13,7.5 A2.5,2.5 0 1 1 12.99,7.5 Z M9.5,17 A3.5,3.5 0 0 1 16.5,17");

    /// <summary>Gets an administrator: a user with a shield.</summary>
    public static Geometry Admin { get; } = IconGeometries.Create("M9,4 A3.5,3.5 0 1 1 8.99,4 Z M2,20 A7,7 0 0 1 11.5,13.5 M17.5,12 L22,14 V17 C22,19.5 20,21 17.5,22 C15,21 13,19.5 13,17 V14 Z");

    /// <summary>Gets a user with a gear (user settings).</summary>
    public static Geometry UserSettings { get; } = IconGeometries.Create("M9,4 A3.5,3.5 0 1 1 8.99,4 Z M2,20 A7,7 0 0 1 11,13.5 M17,14.5 A2.3,2.3 0 1 1 16.99,14.5 Z M17,13.3 L17,11.9 M20.03,15.05 L21.24,14.35 M20.03,18.55 L21.24,19.25 M17,20.3 L17,21.7 M13.97,18.55 L12.76,19.25 M13.97,15.05 L12.76,14.35");

    /// <summary>Gets an operator: a user with a headset.</summary>
    public static Geometry Operator { get; } = IconGeometries.Create("M12,6.3 A3.2,3.2 0 1 1 11.99,6.3 Z M5.5,11 V9.5 A6.5,6.5 0 0 1 18.5,9.5 V11 M18.5,11 V12 A2.5,2.5 0 0 1 16,14.5 H14.5 M4,22 A8,8 0 0 1 9,16.2 M15,16.2 A8,8 0 0 1 20,22");
}