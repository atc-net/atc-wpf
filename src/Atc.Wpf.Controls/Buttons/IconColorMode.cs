namespace Atc.Wpf.Controls.Buttons;

/// <summary>How an <see cref="IconButton"/> or an <see cref="IconToggleButton"/> colours its icon.</summary>
public enum IconColorMode
{
    /// <summary>Black and white: the icon takes the control's foreground (a toggle's shape tells its state).</summary>
    Monochrome,

    /// <summary>
    /// In colour: a toggle has a colour per state, a button the colour of its kind (from the preset or kind, or the
    /// button's own brushes).
    /// </summary>
    Colored,
}