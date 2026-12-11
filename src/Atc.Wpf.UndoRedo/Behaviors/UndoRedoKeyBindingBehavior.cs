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
/// use the history view or <see cref="IUndoRedoService.UndoAll"/>. The keys are handled in code, so list them on the
/// keyboard shortcuts sheet with <c>KeyboardShortcuts.Entries</c> when the app has one.
/// </remarks>
public sealed partial class UndoRedoKeyBindingBehavior : Behavior<UIElement>
{
    /// <summary>
    /// Gets or sets the undo/redo service that the keyboard shortcuts operate on; when <see langword="null"/>, shortcuts are ignored.
    /// </summary>
    [DependencyProperty]
    private IUndoRedoService? undoRedoService;

    /// <inheritdoc />
    protected override void OnAttached()
    {
        base.OnAttached();
        AssociatedObject.PreviewKeyDown += OnPreviewKeyDown;
    }

    /// <inheritdoc />
    protected override void OnDetaching()
    {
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