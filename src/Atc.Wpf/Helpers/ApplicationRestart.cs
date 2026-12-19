namespace Atc.Wpf.Helpers;

/// <summary>
/// Starts the app again: Windows does it after a crash or a hang once the app is registered (Windows Error Reporting's
/// <c>RegisterApplicationRestart</c>), so an app that runs unattended comes back without anyone at the screen; and the
/// app does it itself with <see cref="RestartAfterExit()"/>, such as when it is stuck in a broken state.
/// </summary>
/// <remarks>
/// Windows starts it again only once it has run for 60 seconds, so an app that crashes at start-up is not started over
/// and over. Pair it with <c>UnhandledExceptionOptions.ShowReportOnCrash = false</c> in Atc.Wpf.Components, so no
/// message box waits for a click first.
/// </remarks>
public static class ApplicationRestart
{
    private static ProcessStartInfo? requestedStart;
    private static int restartStarted;

    /// <summary>
    /// Gets or sets how the new process is started; tests replace it.
    /// </summary>
    internal static Action<ProcessStartInfo> StartProcess { get; set; }
        = static startInfo => Process.Start(startInfo)?.Dispose();

    /// <summary>
    /// Gets a value indicating whether <see cref="RestartAfterExit(int, IReadOnlyList{string}?)"/> has asked for the
    /// app to be started again as it exits.
    /// </summary>
    public static bool IsRestartRequested
        => Volatile.Read(ref requestedStart) is not null;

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

    /// <summary>
    /// Shuts the app down and starts it again, with the arguments it was started with, as the last step of its exit.
    /// </summary>
    /// <remarks>
    /// <para>
    /// It fits <c>UiErrorStormLimit</c>'s callback in Atc.Wpf.Components as it is:
    /// <c>new UiErrorStormLimit(5, TimeSpan.FromMinutes(1), ApplicationRestart.RestartAfterExit)</c>.
    /// </para>
    /// <para>See <see cref="RestartAfterExit(int, IReadOnlyList{string}?)"/>.</para>
    /// </remarks>
    /// <exception cref="InvalidOperationException">The process has no <see cref="Application"/>.</exception>
    public static void RestartAfterExit()
        => RestartAfterExit(exitCode: 0, arguments: null);

    /// <summary>
    /// Shuts the app down with an exit code and starts it again as the last step of its exit: after the app's
    /// <see cref="Application.Exit"/> handlers have run and its dispatcher has shut down, so what the old process let go
    /// of on its way out (a camera, a file, a port) is free before the new one starts.
    /// </summary>
    /// <param name="exitCode">The exit code of the process that ends.</param>
    /// <param name="arguments">
    /// The command-line arguments of the new process (not the program); <see langword="null"/> for the ones this one was
    /// started with.
    /// </param>
    /// <remarks>
    /// The same program is started: <see cref="Environment.ProcessPath"/>, and for an app started as
    /// <c>dotnet app.dll</c> the same <c>dotnet</c> with the app's assembly. A second call before the exit changes
    /// nothing. From another thread, the shutdown is handed to the application's thread.
    /// <para>
    /// An <see cref="Application.Exit"/> handler that ends the process itself (<c>TerminateProcess</c> or
    /// <see cref="Environment.Exit"/>, for a native teardown that can hang) never reaches the dispatcher's shutdown: it
    /// calls <see cref="StartRequestedRestart"/> last, just before it ends the process.
    /// </para>
    /// </remarks>
    /// <exception cref="InvalidOperationException">The process has no <see cref="Application"/>.</exception>
    public static void RestartAfterExit(
        int exitCode,
        IReadOnlyList<string>? arguments = null)
    {
        var application = Application.Current
            ?? throw new InvalidOperationException("RestartAfterExit needs the app's Application, which this process doesn't have.");

        var startInfo = CreateStartInfo(
            Environment.ProcessPath ?? throw new InvalidOperationException("The path of the app's program isn't known."),
            Environment.GetCommandLineArgs(),
            arguments);

        if (Interlocked.CompareExchange(ref requestedStart, startInfo, comparand: null) is not null)
        {
            return;
        }

        if (application.Dispatcher.CheckAccess())
        {
            ShutDownAndRestart(application, exitCode);
        }
        else
        {
            _ = application.Dispatcher.BeginInvoke(() => ShutDownAndRestart(application, exitCode));
        }
    }

    /// <summary>
    /// Starts the app again now, when <see cref="RestartAfterExit(int, IReadOnlyList{string}?)"/> asked for it, and
    /// only once: the start at the end of the exit then does nothing. For an <see cref="Application.Exit"/> handler
    /// that ends the process itself, which never reaches that start: call it last, after what the app lets go of.
    /// </summary>
    /// <remarks>
    /// A start that fails (the program moved or deleted by an update, access denied) is written to the trace and
    /// answered with <see langword="false"/>, so the exit goes on; it is not tried again.
    /// </remarks>
    /// <returns><see langword="true"/> when this call started it.</returns>
    public static bool StartRequestedRestart()
    {
        if (Volatile.Read(ref requestedStart) is not { } startInfo ||
            Interlocked.Exchange(ref restartStarted, 1) == 1)
        {
            return false;
        }

        try
        {
            StartProcess(startInfo);
            return true;
        }
        catch (Exception ex) when (ex is Win32Exception or InvalidOperationException)
        {
            Trace.TraceWarning($"{nameof(ApplicationRestart)}: '{startInfo.FileName}' could not be started again. {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Makes the start of the same program again.
    /// </summary>
    /// <param name="processPath">The program that runs now.</param>
    /// <param name="commandLineArgs">This process's command line, the program or the app's assembly first.</param>
    /// <param name="arguments">The arguments to start with, or <see langword="null"/> for this process's own.</param>
    /// <returns>The start.</returns>
    internal static ProcessStartInfo CreateStartInfo(
        string processPath,
        IReadOnlyList<string> commandLineArgs,
        IReadOnlyList<string>? arguments)
    {
        var startInfo = new ProcessStartInfo(processPath)
        {
            UseShellExecute = false,
            WorkingDirectory = Environment.CurrentDirectory,
        };

        // Started as "dotnet app.dll", the program is dotnet and the app's assembly its first argument.
        if (string.Equals(Path.GetFileNameWithoutExtension(processPath), "dotnet", StringComparison.OrdinalIgnoreCase) &&
            commandLineArgs.Count > 0)
        {
            startInfo.ArgumentList.Add(commandLineArgs[0]);
        }

        foreach (var argument in arguments ?? commandLineArgs.Skip(1).ToList())
        {
            startInfo.ArgumentList.Add(argument);
        }

        return startInfo;
    }

    private static void ShutDownAndRestart(
        Application application,
        int exitCode)
    {
        // The dispatcher shuts down after the Exit handlers have run: the last of the app's own exit. An Exit handler
        // may have started it already.
        application.Dispatcher.ShutdownFinished += (_, _) => StartRequestedRestart();
        application.Shutdown(exitCode);
    }
}