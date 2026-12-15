#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.Selectors;

/// <summary>
/// The keys the multi-select drop-downs (<see cref="MultiSelectComboBox"/>, <see cref="TreeSelectComboBox"/>,
/// <see cref="CascaderComboBox"/> and <see cref="MultiColumnComboBox"/>) share; what Enter and Escape do in the open
/// pop-up is each drop-down's own.
/// </summary>
internal static class MultiSelectDropDownKeys
{
    /// <summary>
    /// Returns whether a key press opens or closes the pop-up: <c>F4</c>, <c>Alt+Down</c> or <c>Alt+Up</c>.
    /// </summary>
    /// <param name="key">The key pressed.</param>
    /// <param name="systemKey">The system key, when <paramref name="key"/> is <see cref="Key.System"/>.</param>
    /// <param name="modifiers">The modifier keys held.</param>
    /// <returns><see langword="true"/> for a key that toggles the pop-up.</returns>
    public static bool IsToggleKey(
        Key key,
        Key systemKey,
        ModifierKeys modifiers)
        => (key == Key.F4 && modifiers == ModifierKeys.None) ||
           (key == Key.System &&
            systemKey is Key.Down or Key.Up &&
            modifiers.HasFlag(ModifierKeys.Alt));

    /// <summary>
    /// Returns whether a key press removes the last chip: <c>Backspace</c> in a closed drop-down in chips mode.
    /// </summary>
    /// <param name="key">The key pressed.</param>
    /// <param name="modifiers">The modifier keys held.</param>
    /// <param name="isDropDownOpen">Whether the pop-up is open.</param>
    /// <param name="displayMode">How the drop-down shows its ticked items.</param>
    /// <returns><see langword="true"/> for a key that removes the last chip.</returns>
    public static bool IsRemoveLastChipKey(
        Key key,
        ModifierKeys modifiers,
        bool isDropDownOpen,
        MultiSelectDisplayMode displayMode)
        => key == Key.Back &&
           modifiers == ModifierKeys.None &&
           !isDropDownOpen &&
           displayMode == MultiSelectDisplayMode.Chips;
}