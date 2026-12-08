namespace Atc.Wpf.Hotkeys;

/// <summary>
/// A keyboard shortcut to show on a keyboard shortcuts sheet.
/// </summary>
/// <param name="Keys">The keys, named in the user's language, such as "Strg+1".</param>
/// <param name="Description">What the shortcut does.</param>
/// <param name="Group">The group it is listed under, or <see langword="null"/>.</param>
public sealed record KeyboardShortcut(
    string Keys,
    string Description,
    string? Group);