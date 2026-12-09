namespace Atc.Wpf.Hotkeys;

/// <summary>
/// The keyboard shortcuts of an element that are not key bindings (see <see cref="KeyboardShortcuts.GetEntries"/>).
/// </summary>
public sealed class KeyboardShortcutEntryCollection : FreezableCollection<KeyboardShortcutEntry>
{
    /// <inheritdoc />
    protected override Freezable CreateInstanceCore()
        => new KeyboardShortcutEntryCollection();
}