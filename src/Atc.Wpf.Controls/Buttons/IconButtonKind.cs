namespace Atc.Wpf.Controls.Buttons;

/// <summary>
/// The built-in action icons (and default, translated labels) of an <see cref="IconButton"/>; for another icon set
/// <see cref="IconButton.Icon"/> and <see cref="IconButton.Label"/>.
/// </summary>
public enum IconButtonKind
{
    /// <summary>No built-in icon: the icon and label given by the consumer (<see cref="IconButton.Icon"/>, <see cref="IconButton.Label"/>).</summary>
    Custom,

    /// <summary>A plus: add an item.</summary>
    Add,

    /// <summary>A minus: remove an item.</summary>
    Remove,

    /// <summary>A waste bin: delete.</summary>
    Delete,

    /// <summary>A pencil: edit.</summary>
    Edit,

    /// <summary>A floppy disk: save.</summary>
    Save,

    /// <summary>A folder: open.</summary>
    Open,

    /// <summary>A cross: close.</summary>
    Close,

    /// <summary>A circular arrow: refresh.</summary>
    Refresh,

    /// <summary>Two sheets: copy.</summary>
    Copy,

    /// <summary>Scissors: cut.</summary>
    Cut,

    /// <summary>A clipboard: paste.</summary>
    Paste,

    /// <summary>An arrow turning back: undo; mirrored right to left.</summary>
    Undo,

    /// <summary>An arrow turning forward: redo; mirrored right to left.</summary>
    Redo,

    /// <summary>A magnifying glass: search.</summary>
    Search,

    /// <summary>A funnel: filter.</summary>
    Filter,

    /// <summary>An eraser: clear.</summary>
    Clear,

    /// <summary>A check mark: apply.</summary>
    Apply,

    /// <summary>A gear: settings.</summary>
    Settings,

    /// <summary>An i in a circle: information.</summary>
    Info,

    /// <summary>A question mark in a circle: help.</summary>
    Help,

    /// <summary>A printer: print.</summary>
    Print,

    /// <summary>An arrow out of a box: export.</summary>
    Export,

    /// <summary>An arrow into a box: import.</summary>
    Import,

    /// <summary>An arrow down to a line: download.</summary>
    Download,

    /// <summary>An arrow up to a line: upload.</summary>
    Upload,

    /// <summary>An arrow left: back; mirrored right to left.</summary>
    Back,

    /// <summary>An arrow right: forward; mirrored right to left.</summary>
    Forward,

    /// <summary>An arrow up: move up.</summary>
    MoveUp,

    /// <summary>An arrow down: move down.</summary>
    MoveDown,

    /// <summary>A magnifying glass with a plus: zoom in.</summary>
    ZoomIn,

    /// <summary>A magnifying glass with a minus: zoom out.</summary>
    ZoomOut,

    /// <summary>Four corners: zoom to fit.</summary>
    ZoomToFit,

    /// <summary>A house: home.</summary>
    Home,

    /// <summary>Three lines: a menu.</summary>
    Menu,

    /// <summary>Three dots: more.</summary>
    More,

    /// <summary>A play triangle: play.</summary>
    Play,

    /// <summary>Two bars: pause.</summary>
    Pause,

    /// <summary>A square: stop.</summary>
    Stop,

    /// <summary>A share sign: share.</summary>
    Share,

    /// <summary>A paper clip: attach.</summary>
    Attach,

    /// <summary>A paper plane: send.</summary>
    Send,

    /// <summary>An arrow turning back: reply.</summary>
    Reply,

    /// <summary>A bookmark: bookmark.</summary>
    Bookmark,

    /// <summary>Sort arrows: sort.</summary>
    Sort,

    /// <summary>Two sheets with a plus: duplicate.</summary>
    Duplicate,

    /// <summary>A file with a plus: new.</summary>
    New,

    /// <summary>Two arrows in a circle: synchronize.</summary>
    Sync,

    /// <summary>An arrow into a door: sign in.</summary>
    SignIn,

    /// <summary>An arrow out of a door: sign out.</summary>
    SignOut,

    /// <summary>A box with an arrow out: open the link.</summary>
    OpenLink,

    /// <summary>Arrows pointing out: full screen.</summary>
    Fullscreen,

    /// <summary>Corners pointing in: leave full screen.</summary>
    ExitFullscreen,

    /// <summary>An arrow turning left: rotate left.</summary>
    RotateLeft,

    /// <summary>An arrow turning right: rotate right.</summary>
    RotateRight,

    /// <summary>An archive box: archive.</summary>
    Archive,

    /// <summary>A clock turning back: history.</summary>
    History,

    /// <summary>A play sign in a circle: run.</summary>
    Run,

    /// <summary>A bug: debug.</summary>
    Debug,

    /// <summary>A ringing phone: call.</summary>
    Call,

    /// <summary>An envelope: send an email.</summary>
    Email,

    /// <summary>A scan frame: scan.</summary>
    Scan,

    /// <summary>A camera: take a screenshot.</summary>
    Screenshot,

    /// <summary>A flag: flag.</summary>
    Flag,

    /// <summary>A closed lock: lock.</summary>
    Lock,

    /// <summary>An open lock: unlock.</summary>
    Unlock,

    /// <summary>A dashed rectangle: select.</summary>
    Select,

    /// <summary>Shapes in a frame: group.</summary>
    Group,

    /// <summary>Shapes taken out of a frame: ungroup.</summary>
    Ungroup,

    /// <summary>A broom: clean up.</summary>
    Clean,
}