namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons of symbols and keys: @, &amp;, ∞, ©, math signs, check boxes, keyboard keys, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class SymbolIcons
{
    /// <summary>Gets an at sign (@).</summary>
    public static Geometry At { get; } = IconGeometries.Create("M12,8.5 A3.5,3.5 0 1 1 11.99,8.5 Z M15.5,9 V13.5 A2.5,2.5 0 0 0 20.5,13 V12 A8.5,8.5 0 1 0 17,19");

    /// <summary>Gets an ampersand (&amp;).</summary>
    public static Geometry Ampersand { get; } = IconGeometries.Create("M20,21 L9.5,10 A3,3 0 1 1 14,9.5 L7,14.5 A3.5,3.5 0 0 0 11.5,20.5 C14.5,19.5 17,17 18.5,13");

    /// <summary>Gets an infinity sign.</summary>
    public static Geometry Infinity { get; } = IconGeometries.Create("M12,12 C9,8 4,8 4,12 C4,16 9,16 12,12 C15,8 20,8 20,12 C20,16 15,16 12,12 Z");

    /// <summary>Gets an asterisk (*).</summary>
    public static Geometry Asterisk { get; } = IconGeometries.Create("M12,4 V20 M5.07,8 L18.93,16 M5.07,16 L18.93,8");

    /// <summary>Gets a copyright sign (©).</summary>
    public static Geometry Copyright { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M15,9.5 A4,4 0 1 0 15,14.5");

    /// <summary>Gets a registered trademark sign (®).</summary>
    public static Geometry Registered { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M9.5,17 V7 H13 A2.75,2.75 0 0 1 13,12.5 H9.5 M12.5,12.5 L15.5,17");

    /// <summary>Gets a trademark sign (TM).</summary>
    public static Geometry Trademark { get; } = IconGeometries.Create("M3,7 H11 M7,7 V17 M13,17 V7 L16.5,12 L20,7 V17");

    /// <summary>Gets a recycling sign (three chasing arrows).</summary>
    public static Geometry Recycle { get; } = IconGeometries.Create("M5.2,15.5 L9.45,8 M6.08,8.93 L9.45,8 L10.38,11.37 M13.7,6.5 L17.95,14 M18.88,10.63 L17.95,14 L14.58,13.07 M17.1,18.5 H8.6 M11.07,15.97 L8.6,18.5 L11.07,21.03");

    /// <summary>Gets a plus-minus sign (±).</summary>
    public static Geometry PlusMinus { get; } = IconGeometries.Create("M12,4 V14 M7,9 H17 M7,19 H17");

    /// <summary>Gets an equals sign.</summary>
    public static Geometry EqualsSign { get; } = IconGeometries.Create("M5,9 H19 M5,15 H19");

    /// <summary>Gets a not-equal sign.</summary>
    public static Geometry NotEqual { get; } = IconGeometries.Create("M5,9 H19 M5,15 H19 M16,4 L8,20");

    /// <summary>Gets an approximately-equal sign (≈).</summary>
    public static Geometry Approximately { get; } = IconGeometries.Create("M4,10 Q8,6 12,10 Q16,14 20,10 M4,16 Q8,12 12,16 Q16,20 20,16");

    /// <summary>Gets a division sign (÷).</summary>
    public static Geometry Division { get; } = IconGeometries.Create("M5,12 H19 M12,6.5 H12.1 M12,17.5 H12.1");

    /// <summary>Gets degrees Celsius (°C).</summary>
    public static Geometry Celsius { get; } = IconGeometries.Create("M7,4.5 A2.5,2.5 0 1 1 6.99,4.5 Z M20,9 A5,5 0 1 0 20,17");

    /// <summary>Gets degrees Fahrenheit (°F).</summary>
    public static Geometry Fahrenheit { get; } = IconGeometries.Create("M7,4.5 A2.5,2.5 0 1 1 6.99,4.5 Z M14,19 V7 H20 M14,13 H19");

    /// <summary>Gets an ohm sign (Ω).</summary>
    public static Geometry Ohm { get; } = IconGeometries.Create("M4,20 H9 V17.5 A7,7 0 1 1 15,17.5 V20 H20");

    /// <summary>Gets a pilcrow (¶, paragraph mark).</summary>
    public static Geometry Pilcrow { get; } = IconGeometries.Create("M19,4 H10 A4,4 0 0 0 10,12 H13 M13,4 V20 M17,4 V20");

    /// <summary>Gets a section sign (§).</summary>
    public static Geometry Section { get; } = IconGeometries.Create("M15.5,6.5 A3.5,2.5 0 1 0 12,9 A3.5,3 0 1 0 12,15 A3.5,3 0 1 0 12,9 M12,15 A3.5,2.5 0 1 1 8.5,17.5");

    /// <summary>Gets an exclamation mark.</summary>
    public static Geometry Exclamation { get; } = IconGeometries.Create("M12,4 V15 M12,19.5 H12.1");

    /// <summary>Gets a male sign (♂).</summary>
    public static Geometry Male { get; } = IconGeometries.Create("M10,8.5 A5.5,5.5 0 1 1 9.99,8.5 Z M13.9,10.1 L20,4 M15,4 H20 V9");

    /// <summary>Gets a female sign (♀).</summary>
    public static Geometry Female { get; } = IconGeometries.Create("M12,3.5 A5.5,5.5 0 1 1 11.99,3.5 Z M12,14.5 V21 M9,18 H15");

    /// <summary>Gets an accessibility sign (a figure in a circle).</summary>
    public static Geometry Accessibility { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,7 H12.1 M7.5,9.5 L12,10.5 L16.5,9.5 M12,10.5 V13.5 L9.5,18 M12,13.5 L14.5,18");

    /// <summary>Gets an empty check box.</summary>
    public static Geometry Checkbox { get; } = IconGeometries.Create("M7,4 H17 A3,3 0 0 1 20,7 V17 A3,3 0 0 1 17,20 H7 A3,3 0 0 1 4,17 V7 A3,3 0 0 1 7,4 Z");

    /// <summary>Gets a checked check box.</summary>
    public static Geometry CheckboxChecked { get; } = IconGeometries.Create("M7,4 H17 A3,3 0 0 1 20,7 V17 A3,3 0 0 1 17,20 H7 A3,3 0 0 1 4,17 V7 A3,3 0 0 1 7,4 Z M8,12 L11,15 L16,9");

    /// <summary>Gets an empty radio button.</summary>
    public static Geometry RadioButton { get; } = IconGeometries.Create("M12,3.5 A8.5,8.5 0 1 1 11.99,3.5 Z");

    /// <summary>Gets a selected radio button.</summary>
    public static Geometry RadioButtonChecked { get; } = IconGeometries.Create("M12,3.5 A8.5,8.5 0 1 1 11.99,3.5 Z M12,9 A3,3 0 1 1 11.99,9 Z");

    /// <summary>Gets a command key sign (⌘).</summary>
    public static Geometry Command { get; } = IconGeometries.Create("M9,9 V6.5 A2.5,2.5 0 1 0 6.5,9 H17.5 A2.5,2.5 0 1 0 15,6.5 V17.5 A2.5,2.5 0 1 0 17.5,15 H6.5 A2.5,2.5 0 1 0 9,17.5 Z");

    /// <summary>Gets an option key sign (⌥).</summary>
    public static Geometry Option { get; } = IconGeometries.Create("M3,6 H8 L16,18 H21 M14,6 H21");

    /// <summary>Gets a shift key sign (⇧).</summary>
    public static Geometry Shift { get; } = IconGeometries.Create("M12,3 L21,12 H16 V20 H8 V12 H3 Z");

    /// <summary>Gets a caps lock key sign.</summary>
    public static Geometry CapsLock { get; } = IconGeometries.Create("M12,3 L21,11 H16 V15 H8 V11 H3 Z M8,20 H16");

    /// <summary>Gets an enter key sign (⏎).</summary>
    public static Geometry Enter { get; } = IconGeometries.Create("M20,5 V13 H5 M9,9 L5,13 L9,17");

    /// <summary>Gets a tab key sign (⇥).</summary>
    public static Geometry Tab { get; } = IconGeometries.Create("M3,12 H17 M13,8 L17,12 L13,16 M20,6 V18");

    /// <summary>Gets a backspace key sign (⌫).</summary>
    public static Geometry Backspace { get; } = IconGeometries.Create("M8,5 H21 V19 H8 L2,12 Z M11,9 L17,15 M17,9 L11,15");

    /// <summary>Gets a forward delete key sign (⌦).</summary>
    public static Geometry Delete { get; } = IconGeometries.Create("M16,5 H3 V19 H16 L22,12 Z M7,9 L13,15 M13,9 L7,15");

    /// <summary>Gets a space key sign (␣).</summary>
    public static Geometry Space { get; } = IconGeometries.Create("M4,10 V15 H20 V10");

    /// <summary>Gets an escape key sign (⎋).</summary>
    public static Geometry Escape { get; } = IconGeometries.Create("M14,4.25 A8,8 0 1 1 4.25,14 M4,4 L11,11 M4,4 H9 M4,4 V9");

    /// <summary>Gets a hash sign (#).</summary>
    public static Geometry Hash { get; } = IconGeometries.Create("M10,3 L8,21 M16,3 L14,21 M4,8.5 H20 M4,15.5 H20");
}