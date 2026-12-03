namespace Atc.Wpf.Controls.Buttons;

/// <summary>The background and frame of an <see cref="IconButton"/> or an <see cref="IconToggleButton"/>.</summary>
public enum IconButtonAppearance
{
    /// <summary>No background or frame until the pointer is over it, for toolbars.</summary>
    Ghost,

    /// <summary>A light grey background.</summary>
    Subtle,

    /// <summary>A frame, no background.</summary>
    Outlined,

    /// <summary>The accent colour as background, with a light icon and label: the main action of a view.</summary>
    Filled,
}