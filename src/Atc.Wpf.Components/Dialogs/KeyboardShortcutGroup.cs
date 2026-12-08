namespace Atc.Wpf.Components.Dialogs;

/// <summary>
/// A group of keyboard shortcuts as <see cref="KeyboardShortcutsView"/> shows it.
/// </summary>
/// <param name="Header">The group's name, or <see langword="null"/> for the shortcuts without a group.</param>
/// <param name="Shortcuts">The shortcuts, in order.</param>
internal sealed record KeyboardShortcutGroup(
    string? Header,
    IReadOnlyList<KeyboardShortcut> Shortcuts);