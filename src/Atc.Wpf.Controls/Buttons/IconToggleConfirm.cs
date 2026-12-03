namespace Atc.Wpf.Controls.Buttons;

/// <summary>Which change of an <see cref="IconToggleButton"/> must be confirmed with a second click.</summary>
public enum IconToggleConfirm
{
    /// <summary>Every click toggles at once.</summary>
    Never,

    /// <summary>Turning on must be confirmed.</summary>
    TurningOn,

    /// <summary>Turning off must be confirmed (e.g. switching the power off).</summary>
    TurningOff,

    /// <summary>Both changes must be confirmed.</summary>
    Always,
}