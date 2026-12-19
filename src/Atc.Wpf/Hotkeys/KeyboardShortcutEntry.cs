namespace Atc.Wpf.Hotkeys;

/// <summary>
/// A keyboard shortcut that is not a key binding, for the keyboard shortcuts sheet: a key a control handles itself
/// (a grid's Enter), a key handled in code (Escape in a player), or a mouse gesture written as text. Listed with
/// <see cref="KeyboardShortcuts.GetEntries"/>.
/// </summary>
/// <example>
/// <code language="xml">
/// &lt;DataGrid&gt;
///     &lt;atc:KeyboardShortcuts.Entries&gt;
///         &lt;atc:KeyboardShortcutEntry Key="Enter" Description="Open the recording" Group="Recordings" /&gt;
///         &lt;atc:KeyboardShortcutEntry KeysText="Ctrl+Wheel" Description="Zoom the timeline" /&gt;
///     &lt;/atc:KeyboardShortcuts.Entries&gt;
/// &lt;/DataGrid&gt;
/// </code>
/// </example>
public sealed class KeyboardShortcutEntry : Freezable
{
    /// <summary>
    /// The key, named in the user's language on the sheet.
    /// </summary>
    public static readonly DependencyProperty KeyProperty = DependencyProperty.Register(
        nameof(Key),
        typeof(Key),
        typeof(KeyboardShortcutEntry),
        new PropertyMetadata(Key.None));

    /// <summary>
    /// The modifier keys held with <see cref="Key"/>.
    /// </summary>
    public static readonly DependencyProperty ModifiersProperty = DependencyProperty.Register(
        nameof(Modifiers),
        typeof(ModifierKeys),
        typeof(KeyboardShortcutEntry),
        new PropertyMetadata(ModifierKeys.None));

    /// <summary>
    /// The last key of a range that starts at <see cref="Key"/>, such as <see cref="System.Windows.Input.Key.D9"/>
    /// for Ctrl+1 to Ctrl+9.
    /// </summary>
    public static readonly DependencyProperty RangeEndKeyProperty = DependencyProperty.Register(
        nameof(RangeEndKey),
        typeof(Key),
        typeof(KeyboardShortcutEntry),
        new PropertyMetadata(Key.None));

    /// <summary>
    /// The keys as text, shown as given, for what is not a key: a mouse gesture such as "Ctrl+Wheel".
    /// </summary>
    public static readonly DependencyProperty KeysTextProperty = DependencyProperty.Register(
        nameof(KeysText),
        typeof(string),
        typeof(KeyboardShortcutEntry),
        new PropertyMetadata(defaultValue: null));

    /// <summary>
    /// What the shortcut does. An entry without one is not listed.
    /// </summary>
    public static readonly DependencyProperty DescriptionProperty = DependencyProperty.Register(
        nameof(Description),
        typeof(string),
        typeof(KeyboardShortcutEntry),
        new PropertyMetadata(defaultValue: null));

    /// <summary>
    /// The group the shortcut is listed under, such as "Recordings".
    /// </summary>
    public static readonly DependencyProperty GroupProperty = DependencyProperty.Register(
        nameof(Group),
        typeof(string),
        typeof(KeyboardShortcutEntry),
        new PropertyMetadata(defaultValue: null));

    /// <summary>
    /// Whether the entry gives way to the app's own: it is listed only when no other shortcut on the sheet has the
    /// same keys.
    /// </summary>
    public static readonly DependencyProperty IsFallbackProperty = DependencyProperty.Register(
        nameof(IsFallback),
        typeof(bool),
        typeof(KeyboardShortcutEntry),
        new PropertyMetadata(BooleanBoxes.FalseBox));

    /// <summary>
    /// Gets or sets the key, named in the user's language on the sheet.
    /// </summary>
    public Key Key
    {
        get => (Key)GetValue(KeyProperty);
        set => SetValue(KeyProperty, value);
    }

    /// <summary>
    /// Gets or sets the modifier keys held with <see cref="Key"/>.
    /// </summary>
    public ModifierKeys Modifiers
    {
        get => (ModifierKeys)GetValue(ModifiersProperty);
        set => SetValue(ModifiersProperty, value);
    }

    /// <summary>
    /// Gets or sets the last key of a range that starts at <see cref="Key"/>; <see cref="Key.None"/> for one key.
    /// </summary>
    public Key RangeEndKey
    {
        get => (Key)GetValue(RangeEndKeyProperty);
        set => SetValue(RangeEndKeyProperty, value);
    }

    /// <summary>
    /// Gets or sets the keys as text, shown as given; it wins over <see cref="Key"/>.
    /// </summary>
    public string? KeysText
    {
        get => (string?)GetValue(KeysTextProperty);
        set => SetValue(KeysTextProperty, value);
    }

    /// <summary>
    /// Gets or sets what the shortcut does.
    /// </summary>
    public string? Description
    {
        get => (string?)GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    /// <summary>
    /// Gets or sets the group the shortcut is listed under.
    /// </summary>
    public string? Group
    {
        get => (string?)GetValue(GroupProperty);
        set => SetValue(GroupProperty, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the entry gives way to the app's own: it is listed only when no other
    /// shortcut on the sheet (a key binding, an entry that is not a fallback, a hotkey) has the same keys. A library
    /// lists the keys its own code handles this way, such as the undo and redo keys of a behaviour, and an app that
    /// lists those keys itself, with its own text or group, is not shown them twice.
    /// </summary>
    public bool IsFallback
    {
        get => (bool)GetValue(IsFallbackProperty);
        set => SetValue(IsFallbackProperty, BooleanBoxes.Box(value));
    }

    /// <inheritdoc />
    protected override Freezable CreateInstanceCore()
        => new KeyboardShortcutEntry();
}