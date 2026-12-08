// ReSharper disable IdentifierTypo
namespace Atc.Wpf.WindowsNative.User32;

internal static class NativeMethods
{
    [DllImport("user32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.UserDirectories)]
    internal static extern bool SetWindowPlacement(
        nint hWnd,
        [In] ref WINDOWPLACEMENT lpwndpl);

    [DllImport("user32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.UserDirectories)]
    internal static extern bool GetWindowPlacement(
        nint hWnd,
        out WINDOWPLACEMENT lpwndpl);

    [DllImport("user32.dll", SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.UserDirectories)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool AddClipboardFormatListener(nint hwnd);

    [DllImport("user32.dll", SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.UserDirectories)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool RemoveClipboardFormatListener(nint hwnd);

    [DllImport("user32.dll", SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.UserDirectories)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool RegisterHotKey(
        nint hWnd,
        int id,
        uint fsModifiers,
        uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.UserDirectories)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool UnregisterHotKey(
        nint hWnd,
        int id);

    /// <summary>
    /// <c>MAPVK_VK_TO_CHAR</c>: a virtual-key code to the unshifted character on the user's keyboard layout.
    /// </summary>
    internal const uint MapVirtualKeyToChar = 2;

    [DllImport("user32.dll", EntryPoint = "MapVirtualKeyW", ExactSpelling = true)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static extern uint MapVirtualKey(
        uint uCode,
        uint uMapType);
}