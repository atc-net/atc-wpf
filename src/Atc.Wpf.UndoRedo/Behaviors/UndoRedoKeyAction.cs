namespace Atc.Wpf.UndoRedo.Behaviors;

/// <summary>
/// What a key press does in <see cref="UndoRedoKeyBindingBehavior"/>.
/// </summary>
internal enum UndoRedoKeyAction
{
    /// <summary>Nothing: the key is left to others.</summary>
    None,

    /// <summary>Undo the last change.</summary>
    Undo,

    /// <summary>Redo the last undone change.</summary>
    Redo,

    /// <summary>Redo every undone change.</summary>
    RedoAll,
}