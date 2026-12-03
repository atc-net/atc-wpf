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
}