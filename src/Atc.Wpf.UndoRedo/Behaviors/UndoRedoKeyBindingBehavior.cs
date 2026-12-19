namespace Atc.Wpf.UndoRedo.Behaviors;

/// <summary>
/// An attached behavior that maps standard keyboard shortcuts to
/// <see cref="IUndoRedoService"/> operations on any <see cref="UIElement"/>.
/// </summary>
/// <remarks>
/// <list type="table">
///   <listheader><term>Shortcut</term><description>Action</description></listheader>
///   <item><term>Ctrl+Z</term><description>Undo</description></item>
///   <item><term>Ctrl+Y</term><description>Redo</description></item>
///   <item><term>Ctrl+Shift+Z</term><description>Redo (as in most editors)</description></item>
///   <item><term>Ctrl+Shift+Y</term><description>Redo All</description></item>
/// </list>
/// Only these exact modifiers count: AltGr (Ctrl+Alt) and the Windows key leave the key alone. Undo All has no key;
/// use the history view or <see cref="IUndoRedoService.UndoAll"/>.
/// <para>
/// While attached, the behaviour lists these keys on the keyboard shortcuts sheet (<see cref="KeyboardShortcuts.GetEntries"/>
/// of the element it is attached to), described in the app's language and again after a language switch. They are
/// <see cref="KeyboardShortcutEntry.IsFallback">fallback</see> entries: a key binding, an entry or a hotkey of the app
/// with the same keys is listed instead, and two behaviours in one window list the keys once.
/// </para>
/// </remarks>
public sealed partial class UndoRedoKeyBindingBehavior : Behavior<UIElement>
{
    /// <summary>
    /// Gets or sets the undo/redo service that the keyboard shortcuts operate on; when <see langword="null"/>, shortcuts are ignored.
    /// </summary>
    [DependencyProperty]
    private IUndoRedoService? undoRedoService;

    /// <summary>
    /// The keys listed on the keyboard shortcuts sheet while the behaviour is attached.
    /// </summary>
    private static readonly (Key Key, ModifierKeys Modifiers)[] ListedKeys =
    [
        (Key.Z, ModifierKeys.Control),
        (Key.Y, ModifierKeys.Control),
        (Key.Z, ModifierKeys.Control | ModifierKeys.Shift),
        (Key.Y, ModifierKeys.Control | ModifierKeys.Shift),
    ];

    private KeyboardShortcutEntry[] shortcutEntries = [];

    /// <inheritdoc />
    protected override void OnAttached()
    {
        base.OnAttached();
        AssociatedObject.PreviewKeyDown += OnPreviewKeyDown;
        AddShortcutEntries();
        CultureManager.UiCultureChanged += OnUiCultureChanged;
    }

    /// <inheritdoc />
    protected override void OnDetaching()
    {
        CultureManager.UiCultureChanged -= OnUiCultureChanged;
        RemoveShortcutEntries();
        AssociatedObject.PreviewKeyDown -= OnPreviewKeyDown;
        base.OnDetaching();
    }

    private void OnPreviewKeyDown(
        object sender,
        KeyEventArgs e)
    {
        if (UndoRedoService is not { } service)
        {
            return;
        }

        if (e.OriginalSource is TextBoxBase)
        {
            // A focused text editor owns Ctrl+Z / Ctrl+Y for its own edits.
            return;
        }

        switch (GetAction(e.Key, e.KeyboardDevice.Modifiers))
        {
            case UndoRedoKeyAction.Undo:
                service.Undo();
                e.Handled = true;
                break;
            case UndoRedoKeyAction.Redo:
                service.Redo();
                e.Handled = true;
                break;
            case UndoRedoKeyAction.RedoAll:
                service.RedoAll();
                e.Handled = true;
                break;
        }
    }

    /// <summary>
    /// What an action is called on the keyboard shortcuts sheet, in the app's language.
    /// </summary>
    internal static string? Describe(UndoRedoKeyAction action)
        => action switch
        {
            UndoRedoKeyAction.Undo => Miscellaneous.Undo,
            UndoRedoKeyAction.Redo => Miscellaneous.Redo,
            UndoRedoKeyAction.RedoAll => Miscellaneous.RedoAll,
            _ => null,
        };

    private void AddShortcutEntries()
    {
        var entries = KeyboardShortcuts.GetEntries(AssociatedObject);
        if (entries.IsFrozen)
        {
            return;
        }

        shortcutEntries = ListedKeys
            .Select(x => new KeyboardShortcutEntry
            {
                Key = x.Key,
                Modifiers = x.Modifiers,
                Description = Describe(GetAction(x.Key, x.Modifiers)),
                IsFallback = true,
            })
            .ToArray();

        foreach (var entry in shortcutEntries)
        {
            entries.Add(entry);
        }
    }

    private void RemoveShortcutEntries()
    {
        if (AssociatedObject.GetValue(KeyboardShortcuts.EntriesProperty) is KeyboardShortcutEntryCollection { IsFrozen: false } entries)
        {
            foreach (var entry in shortcutEntries)
            {
                entries.Remove(entry);
            }
        }

        shortcutEntries = [];
    }

    private void OnUiCultureChanged(
        object? sender,
        UiCultureEventArgs e)
    {
        foreach (var entry in shortcutEntries)
        {
            entry.Description = Describe(GetAction(entry.Key, entry.Modifiers));
        }
    }

    /// <summary>
    /// The action for a key pressed with the given modifier keys. Only Ctrl, or Ctrl+Shift, count: AltGr, which Windows
    /// reports as Ctrl+Alt, types characters and must never undo.
    /// </summary>
    internal static UndoRedoKeyAction GetAction(
        Key key,
        ModifierKeys modifiers)
        => (key, modifiers) switch
        {
            (Key.Z, ModifierKeys.Control) => UndoRedoKeyAction.Undo,
            (Key.Z, ModifierKeys.Control | ModifierKeys.Shift) => UndoRedoKeyAction.Redo,
            (Key.Y, ModifierKeys.Control) => UndoRedoKeyAction.Redo,
            (Key.Y, ModifierKeys.Control | ModifierKeys.Shift) => UndoRedoKeyAction.RedoAll,
            _ => UndoRedoKeyAction.None,
        };
}