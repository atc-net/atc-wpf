// ReSharper disable IdentifierTypo
namespace Atc.Wpf.WindowsNative.Kernel32;

internal static class NativeMethods
{
    /// <summary>The longest locale name, with its terminating null.</summary>
    internal const int LocaleNameMaxLength = 85;

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static extern int GetUserDefaultLocaleName(
        [Out] char[] lpLocaleName,
        int cchLocaleName);

    /// <summary>Gets the language of Windows' display for the user (a LANGID), not the language Windows was installed in.</summary>
    [DllImport("kernel32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static extern ushort GetUserDefaultUILanguage();

    /// <summary>The longest command line Windows keeps for a restart, with its terminating null.</summary>
    internal const int RestartMaxCommandLine = 1024;

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static extern int RegisterApplicationRestart(
        string? pwzCommandline,
        int dwFlags);

    [DllImport("kernel32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    internal static extern int UnregisterApplicationRestart();
}