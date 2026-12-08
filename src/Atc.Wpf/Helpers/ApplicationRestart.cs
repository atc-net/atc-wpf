namespace Atc.Wpf.Helpers;

/// <summary>
/// Asks Windows to start the app again when it crashes or hangs (Windows Error Reporting's
/// <c>RegisterApplicationRestart</c>), so an app that runs unattended comes back without anyone at the screen.
/// </summary>
/// <remarks>
/// Windows starts it again only once it has run for 60 seconds, so an app that crashes at start-up is not started over
/// and over. Pair it with <c>UnhandledExceptionOptions.ShowReportOnCrash = false</c> in Atc.Wpf.Components, so no
/// message box waits for a click first.
/// </remarks>
public static class ApplicationRestart
{
    /// <summary>
    /// Registers the app to be started again by Windows.
    /// </summary>
    /// <param name="arguments">The command-line arguments to start it with (not the program); none when <see langword="null"/>.</param>
    /// <param name="exclusions">The reasons not to start it again for.</param>
    /// <returns><see langword="true"/> when Windows registered it.</returns>
    /// <exception cref="ArgumentException">The arguments are longer than Windows keeps (1023 characters).</exception>
    public static bool Register(
        string? arguments = null,
        ApplicationRestartExclusions exclusions = ApplicationRestartExclusions.None)
    {
        if (arguments is not null &&
            arguments.Length >= WindowsNative.Kernel32.NativeMethods.RestartMaxCommandLine)
        {
            throw new ArgumentException(
                $"Windows keeps at most {WindowsNative.Kernel32.NativeMethods.RestartMaxCommandLine - 1} characters of arguments.",
                nameof(arguments));
        }

        return WindowsNative.Kernel32.NativeMethods.RegisterApplicationRestart(arguments, (int)exclusions) == 0;
    }

    /// <summary>
    /// Stops Windows from starting the app again, such as before it closes on purpose with an error code.
    /// </summary>
    /// <returns><see langword="true"/> when Windows removed the registration.</returns>
    public static bool Unregister()
        => WindowsNative.Kernel32.NativeMethods.UnregisterApplicationRestart() == 0;
}