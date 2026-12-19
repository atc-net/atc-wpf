namespace Atc.Wpf.UndoRedo.Tests;

/// <summary>
/// <see cref="Atc.Wpf.UndoRedo.Behaviors.UndoRedoKeyBindingBehavior"/> maps the keys most editors use: Ctrl+Z undoes,
/// Ctrl+Y and Ctrl+Shift+Z redo, Ctrl+Shift+Y redoes everything. Only those exact modifiers count, so AltGr (which
/// Windows reports as Ctrl+Alt) never undoes while a user types a character such as {, @ or €.
/// </summary>
public sealed class UndoRedoKeyBindingBehaviorTests
{
    [Theory]
    [InlineData(Key.Z, ModifierKeys.Control, "Undo")]
    [InlineData(Key.Y, ModifierKeys.Control, "Redo")]
    [InlineData(Key.Z, ModifierKeys.Control | ModifierKeys.Shift, "Redo")]
    [InlineData(Key.Y, ModifierKeys.Control | ModifierKeys.Shift, "RedoAll")]
    [InlineData(Key.Z, ModifierKeys.None, "None")]
    [InlineData(Key.Z, ModifierKeys.Shift, "None")]
    [InlineData(Key.Z, ModifierKeys.Control | ModifierKeys.Alt, "None")]
    [InlineData(Key.Y, ModifierKeys.Control | ModifierKeys.Alt, "None")]
    [InlineData(Key.Z, ModifierKeys.Control | ModifierKeys.Alt | ModifierKeys.Shift, "None")]
    [InlineData(Key.Z, ModifierKeys.Control | ModifierKeys.Windows, "None")]
    [InlineData(Key.X, ModifierKeys.Control, "None")]
    public void GetAction_MapsOnlyTheExactShortcuts(
        Key key,
        ModifierKeys modifiers,
        string expected)
        => Assert.Equal(
            expected,
            Atc.Wpf.UndoRedo.Behaviors.UndoRedoKeyBindingBehavior.GetAction(key, modifiers).ToString());
}