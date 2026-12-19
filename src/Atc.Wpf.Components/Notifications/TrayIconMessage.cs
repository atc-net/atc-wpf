namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// A user action on a <see cref="TrayIcon"/> with the shell's anchor point in screen pixels: where the mouse is, or the
/// icon's upper-left corner when the action came from the keyboard.
/// </summary>
/// <param name="Action">The action.</param>
/// <param name="X">The anchor's horizontal screen coordinate, in pixels.</param>
/// <param name="Y">The anchor's vertical screen coordinate, in pixels.</param>
[StructLayout(LayoutKind.Auto)]
internal readonly record struct TrayIconMessage(
    TrayIconAction Action,
    int X,
    int Y);