namespace Atc.Wpf.Theming.Controls;

/// <summary>
/// Icons for dialog box buttons, for <see cref="DialogFooter"/>.ButtonIcon: outlines in a 24 × 24 box in the style
/// of the built-in icons of <c>Atc.Wpf.Controls</c>, drawn with a 2-unit round stroke in the button's text color.
/// </summary>
/// <example>
/// <code language="xml">
/// &lt;Button atc:DialogFooter.ButtonIcon="{x:Static atc:DialogButtonIcons.Ok}" Content="OK" /&gt;
/// </code>
/// </example>
public static class DialogButtonIcons
{
    /// <summary>Gets the icon of an OK button: a check mark.</summary>
    public static Geometry Ok { get; } = Create("M5,12 L10,17 L19,7");

    /// <summary>Gets the icon of a Yes button: a check mark.</summary>
    public static Geometry Yes { get; } = Ok;

    /// <summary>Gets the icon of a No button: a cross.</summary>
    public static Geometry No { get; } = Create("M6,6 L18,18 M18,6 L6,18");

    /// <summary>Gets the icon of a Cancel button: a crossed-out circle.</summary>
    public static Geometry Cancel { get; } = Create("M12,3 A9,9 0 1 1 11.99,3 Z M5.64,5.64 L18.36,18.36");

    /// <summary>Gets the icon of a Close button: a cross.</summary>
    public static Geometry Close { get; } = No;

    /// <summary>Gets the icon of an Apply button: a check mark in a circle.</summary>
    public static Geometry Apply { get; } = Create("M12,3 A9,9 0 1 1 11.99,3 Z M8,12 L11,15 L16,9");

    /// <summary>Gets the icon of a Save button: a floppy disk.</summary>
    public static Geometry Save { get; } = Create("M4,4 H16 L20,8 V20 H4 Z M8,4 V9 H15 V4 M8,20 V14 H16 V20");

    /// <summary>Gets the icon of a Delete button: a trash can.</summary>
    public static Geometry Delete { get; } = Create("M4,7 H20 M9,7 V4 H15 V7 M6,7 L7,20 H17 L18,7 M10,11 V17 M14,11 V17");

    /// <summary>Gets the icon of a Retry, Refresh or Check again button: a circular arrow.</summary>
    public static Geometry Retry { get; } = Create("M20,12 A8,8 0 1 1 17.66,6.34 M18,2 V6.5 H13.5");

    /// <summary>Gets the icon of a Download button: an arrow down to a line.</summary>
    public static Geometry Download { get; } = Create("M12,4 V15 M7,10 L12,15 L17,10 M5,20 H19");

    /// <summary>Gets the icon of a Copy button: two sheets.</summary>
    public static Geometry Copy { get; } = Create("M8,8 H20 V20 H8 Z M16,8 V4 H4 V16 H8");

    /// <summary>Gets the icon of a Help button: a question mark in a circle.</summary>
    public static Geometry Help { get; } = Create("M21,12 A9,9 0 1 1 20.99,11.9 M9.5,9.5 A2.5,2.5 0 1 1 13,11.8 C12.4,12.1 12,12.6 12,13.5 M12,17 V17.01");

    private static Geometry Create(string pathData)
    {
        var geometry = Geometry.Parse(pathData);
        geometry.Freeze();
        return geometry;
    }
}