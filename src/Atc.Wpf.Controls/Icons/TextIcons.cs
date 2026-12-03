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

    /// <summary>Gets a letter H with a small 1 (heading).</summary>
    public static Geometry Heading { get; } = IconGeometries.Create("M4,5 V19 M13,5 V19 M4,12 H13 M17,11 L19.5,9 V19");

    /// <summary>Gets a numbered list.</summary>
    public static Geometry ListNumbers { get; } = IconGeometries.Create("M10,6 H20 M10,12 H20 M10,18 H20 M4,5 L5.5,4 V9 M4,14.5 A1.5,1.5 0 1 1 6.6,15.5 L4,19 H7");

    /// <summary>Gets a list with ticks (checklist).</summary>
    public static Geometry ListChecks { get; } = IconGeometries.Create("M11,7 H20 M11,17 H20 M3,7 L5,9 L8,5 M3,17 L5,19 L8,15");

    /// <summary>Gets quotation marks (quote).</summary>
    public static Geometry Quote { get; } = IconGeometries.Create("M4,11 H9 V17 H4 Z M4,11 C4,8 5.5,6.5 8,6 M14,11 H19 V17 H14 Z M14,11 C14,8 15.5,6.5 18,6");

    /// <summary>Gets angle brackets with a slash (code).</summary>
    public static Geometry Code { get; } = IconGeometries.Create("M8,7 L3,12 L8,17 M16,7 L21,12 L16,17 M14,5 L10,19");

    /// <summary>Gets angle brackets in a box (code block).</summary>
    public static Geometry CodeBlock { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M9,9 L6,12 L9,15 M15,9 L18,12 L15,15 M13,8 L11,16");

    /// <summary>Gets lines with an arrow pointing right (increase indent).</summary>
    public static Geometry IndentIncrease { get; } = IconGeometries.Create("M4,5 H20 M11,10 H20 M11,14 H20 M4,19 H20 M4,9 L7,12 L4,15");

    /// <summary>Gets lines with an arrow pointing left (decrease indent).</summary>
    public static Geometry IndentDecrease { get; } = IconGeometries.Create("M4,5 H20 M11,10 H20 M11,14 H20 M4,19 H20 M7,9 L4,12 L7,15");

    /// <summary>Gets a letter x with a raised 2 (superscript).</summary>
    public static Geometry Superscript { get; } = IconGeometries.Create("M4,8 L12,18 M12,8 L4,18 M16,5.5 A1.8,1.8 0 1 1 19.2,6.7 L16,10.5 H20");

    /// <summary>Gets a letter x with a lowered 2 (subscript).</summary>
    public static Geometry Subscript { get; } = IconGeometries.Create("M4,6 L12,16 M12,6 L4,16 M16,15 A1.8,1.8 0 1 1 19.2,16.2 L16,20 H20");

    /// <summary>Gets a highlighter pen (highlight).</summary>
    public static Geometry Highlight { get; } = IconGeometries.Create("M13,3 L21,11 L14,18 L6,10 Z M6,10 L4,16 L8,20 L14,18 M3,21 H9");

    /// <summary>Gets a letter A over a colour bar (text colour).</summary>
    public static Geometry TextColor { get; } = IconGeometries.Create("M6,16 L12,3 L18,16 M8.5,11 H15.5 M4,20 H20");

    /// <summary>Gets a letter T with a cross (clear formatting).</summary>
    public static Geometry ClearFormatting { get; } = IconGeometries.Create("M4,5 H16 M10,5 L7,19 M14,14 L19,19 M19,14 L14,19");

    /// <summary>Gets lines with an up and down arrow (line spacing).</summary>
    public static Geometry LineSpacing { get; } = IconGeometries.Create("M11,6 H21 M11,12 H21 M11,18 H21 M6,4 V20 M3,7 L6,4 L9,7 M3,17 L6,20 L9,17");

    /// <summary>Gets text in two columns.</summary>
    public static Geometry Columns { get; } = IconGeometries.Create("M3,5 H10 M3,9 H10 M3,13 H10 M3,17 H10 M14,5 H21 M14,9 H21 M14,13 H21 M14,17 H21");

    /// <summary>Gets a letter A with a tick (spell check).</summary>
    public static Geometry SpellCheck { get; } = IconGeometries.Create("M4,15 L8,4 L12,15 M5.5,11 H10.5 M11,18 L14,21 L21,13");

    /// <summary>Gets lines of equal length (justify).</summary>
    public static Geometry Justify { get; } = IconGeometries.Create("M4,6 H20 M4,10 H20 M4,14 H20 M4,18 H20");

    /// <summary>Gets an upper and a lower case letter A (change case).</summary>
    public static Geometry ChangeCase { get; } = IconGeometries.Create("M3,18 L7.5,6 L12,18 M4.8,13.5 H10.2 M17.5,12.5 A2.75,2.75 0 1 1 17.49,12.5 Z M20.25,12.5 V18");

    /// <summary>Gets a large and a small letter T (text size).</summary>
    public static Geometry TextSize { get; } = IconGeometries.Create("M3,7 V5 H13 V7 M8,5 V19 M6,19 H10 M14,12 V11 H21 V12 M17.5,11 V19 M16,19 H19");

    /// <summary>Gets the reading width: text lines above a two-way arrow.</summary>
    public static Geometry ReadingWidth { get; } = IconGeometries.Create("M6,4 H18 M6,8 H18 M6,12 H18 M3,18 H21 M6,15 L3,18 L6,21 M18,15 L21,18 L18,21");

    /// <summary>Gets a word count: text lines with tally marks.</summary>
    public static Geometry WordCount { get; } = IconGeometries.Create("M3,4 H21 M3,9 H21 M3,14 H8 M13,13 V21 M16,13 V21 M19,13 V21 M11,19.5 L21,14.5");

    /// <summary>Gets a character encoding: a letter A with arrows both ways.</summary>
    public static Geometry Encoding { get; } = IconGeometries.Create("M2,19 L6.5,5 L11,19 M3.6,14 H9.4 M14,8 H21 M18,5 L21,8 L18,11 M21,16 H14 M17,13 L14,16 L17,19");

    /// <summary>Gets a footnote: text with a raised 1 and a note below a short rule.</summary>
    public static Geometry Footnote { get; } = IconGeometries.Create("M3,5 H14 M3,10 H14 M17.5,5.5 L19.5,4 V10 M3,15 H8 M3,19 H18");

    /// <summary>Gets a horizontal rule between two text blocks.</summary>
    public static Geometry HorizontalRule { get; } = IconGeometries.Create("M6,3 H18 M6,7 H14 M2,12 H22 M6,17 H18 M6,21 H14");
}