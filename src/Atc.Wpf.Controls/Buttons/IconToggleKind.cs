namespace Atc.Wpf.Controls.Buttons;

/// <summary>
/// The built-in icon pairs (and default labels) of an <see cref="IconToggleButton"/>. Each is an
/// <see cref="IconTogglePreset"/> in <see cref="IconTogglePresets"/>; for other pairs set
/// <see cref="IconToggleButton.Preset"/> or the button's own icons.
/// </summary>
public enum IconToggleKind
{
    /// <summary>No built-in pair: the icons and labels given by the consumer (<see cref="IconToggleButton.CheckedIcon"/>, …).</summary>
    Custom,

    /// <summary>A closed lock when on (locked), an open lock when off (unlocked).</summary>
    Lock,

    /// <summary>An open eye when on (visible), a closed eye when off (hidden).</summary>
    Visibility,

    /// <summary>A number sign when on (numbers shown), crossed out when off.</summary>
    Number,

    /// <summary>A name tag when on (labels shown), crossed out when off.</summary>
    Text,

    /// <summary>An upright pin when on (pinned), a tilted one when off (unpinned).</summary>
    Pin,

    /// <summary>A filled star when on (a favorite), an outlined one when off.</summary>
    Favorite,

    /// <summary>A speaker with sound waves when on, a speaker with a cross when off (muted).</summary>
    Sound,

    /// <summary>A power symbol when on, crossed out when off.</summary>
    Power,

    /// <summary>Two joined chain links when on (linked), the links broken apart when off.</summary>
    Link,

    /// <summary>A magnet when on (snapping), crossed out when off.</summary>
    Snap,

    /// <summary>A grid when on (grid shown), crossed out when off.</summary>
    Grid,

    /// <summary>A chevron pointing down when on (expanded), pointing right when off (collapsed).</summary>
    Expand,

    /// <summary>A bell when on (notifications on), crossed out when off.</summary>
    Notification,

    /// <summary>A plug in its socket when on (connected), pulled out when off (disconnected).</summary>
    Connection,

    /// <summary>A play triangle when on (playing), pause bars when off (paused).</summary>
    Play,

    /// <summary>A funnel when on (filtered), crossed out when off.</summary>
    Filter,

    /// <summary>A pencil when on (editing), crossed out when off (read-only).</summary>
    Edit,

    /// <summary>An arrow down to a line when on (scrolls to the newest), crossed out when off.</summary>
    AutoScroll,

    /// <summary>A moon when on (dark theme), a sun when off (light theme).</summary>
    Theme,

    /// <summary>A sun when on (day), a moon when off (night).</summary>
    DayNight,

    /// <summary>A ruler when on (measuring), crossed out when off.</summary>
    Measure,

    /// <summary>Rulers along the edges when on (rulers shown), crossed out when off.</summary>
    Ruler,

    /// <summary>A cube when on (3D view), a square when off (2D view).</summary>
    ViewMode,

    /// <summary>An arrow right when on (forward), an arrow left when off (reverse).</summary>
    Direction,

    /// <summary>A lamp with rays when on (lights on), a dark lamp when off.</summary>
    Light,

    /// <summary>Two opposite arrows when on (inverted), one arrow when off (normal).</summary>
    Invert,

    /// <summary>A flask when on (simulated), a chip when off (real hardware).</summary>
    Simulator,

    /// <summary>A dot sending waves when on (live), a plain dot when off (offline).</summary>
    Live,

    /// <summary>A crosshair when on (following), crossed out when off (free view).</summary>
    Follow,

    /// <summary>A filled dot when on (recording), a hollow one when off.</summary>
    Record,

    /// <summary>A clock face when on (analog), a digital display when off (digital).</summary>
    Clock,

    /// <summary>Two chevrons pointing left when on (side panel expanded), right when off (collapsed); mirrored right to left.</summary>
    SidePanel,

    /// <summary>Arrows pointing out when on (all expanded), in when off (all collapsed).</summary>
    ExpandAll,

    /// <summary>A regular expression sign when on, struck through when off.</summary>
    Regex,

    /// <summary>Wrapped lines when on, struck through when off.</summary>
    Wrap,

    /// <summary>A microphone when on, struck through when off (muted).</summary>
    Microphone,

    /// <summary>A camera when on, struck through when off.</summary>
    Camera,

    /// <summary>A video camera when on, struck through when off.</summary>
    Video,

    /// <summary>A Wi-Fi signal when on, struck through when off.</summary>
    Wifi,

    /// <summary>A Bluetooth sign when on, struck through when off.</summary>
    Bluetooth,

    /// <summary>A cloud when on (synchronized), struck through when off.</summary>
    Cloud,

    /// <summary>A filled bookmark when on, an outline when off.</summary>
    Bookmark,

    /// <summary>A filled heart when on, an outline when off.</summary>
    Like,

    /// <summary>A check in a circle when on (done), an empty circle when off.</summary>
    Done,

    /// <summary>An arrow up when on (ascending), down when off (descending).</summary>
    SortDirection,

    /// <summary>A dot in a circle when on (online), an empty circle when off.</summary>
    Online,

    /// <summary>A shield when on (protected), struck through when off.</summary>
    Protection,
}