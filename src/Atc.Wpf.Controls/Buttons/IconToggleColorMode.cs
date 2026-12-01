namespace Atc.Wpf.Controls.Buttons;

/// <summary>How an <see cref="IconToggleButton"/> colours its icon.</summary>
public enum IconToggleColorMode
{
    /// <summary>Black and white: the icon takes the control's foreground in both states; its shape tells the state.</summary>
    Monochrome,

    /// <summary>Each state has a colour of its own (from the preset, or the button's own brushes).</summary>
    Colored,
}