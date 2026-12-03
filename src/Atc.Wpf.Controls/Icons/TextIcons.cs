namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for text: bold, italic, underline, strikethrough, a regular expression, wrapping. Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class TextIcons
{
    /// <summary>Gets a bold B.</summary>
    public static Geometry Bold { get; } = IconGeometries.Create("M7,4 H13 A4,4 0 0 1 13,12 H7 Z M7,12 H14 A4,4 0 0 1 14,20 H7 Z");

    /// <summary>Gets an italic I.</summary>
    public static Geometry Italic { get; } = IconGeometries.Create("M10,4 H18 M6,20 H14 M14,4 L10,20");

    /// <summary>Gets an underlined U.</summary>
    public static Geometry Underline { get; } = IconGeometries.Create("M7,4 V11 A5,5 0 0 0 17,11 V4 M5,21 H19");

    /// <summary>Gets a struck-through S.</summary>
    public static Geometry Strikethrough { get; } = IconGeometries.Create("M4,12 H20 M16.5,7 C16,5 14,4 12,4 C9,4 7.5,5.5 7.5,7.5 C7.5,9 8.5,10 10,11 M14.5,14 C15.8,15 16.5,16 16.5,17 C16.5,19 14.5,20 12,20 C9.5,20 7.5,19 7,17");

    /// <summary>Gets a dot and a star, as in the regular expression .* (pattern matching on).</summary>
    public static Geometry Regex { get; } = IconGeometries.Create("M6,19 V19.1 M15,5 V13 M11.5,7 L18.5,11 M18.5,7 L11.5,11");

    /// <summary>Gets a dot and a star, crossed out (pattern matching off).</summary>
    public static Geometry RegexOff { get; } = IconGeometries.Create("M6,19 V19.1 M15,5 V13 M11.5,7 L18.5,11 M18.5,7 L11.5,11 M3,3 L21,21");

    /// <summary>Gets lines with one wrapping back (long lines wrapped).</summary>
    public static Geometry Wrap { get; } = IconGeometries.Create("M4,6 H20 M4,12 H17 A3,3 0 0 1 17,18 H12 M14,16 L12,18 L14,20 M4,18 H8");

    /// <summary>Gets long lines running on (not wrapped).</summary>
    public static Geometry WrapOff { get; } = IconGeometries.Create("M4,6 H20 M4,12 H20 M4,18 H14 M17,15 L20,18 L17,21");

    /// <summary>Gets lines aligned to the left.</summary>
    public static Geometry AlignLeft { get; } = IconGeometries.Create("M4,6 H20 M4,10 H14 M4,14 H20 M4,18 H14");

    /// <summary>Gets centred lines.</summary>
    public static Geometry AlignCenter { get; } = IconGeometries.Create("M4,6 H20 M7,10 H17 M4,14 H20 M7,18 H17");

    /// <summary>Gets lines aligned to the right.</summary>
    public static Geometry AlignRight { get; } = IconGeometries.Create("M4,6 H20 M10,10 H20 M4,14 H20 M10,18 H20");

    /// <summary>Gets a letter A (font).</summary>
    public static Geometry Font { get; } = IconGeometries.Create("M5,20 L12,4 L19,20 M8,14 H16");
}