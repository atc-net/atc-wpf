namespace Atc.Wpf.Helpers;

/// <summary>
/// Starts the app when the user signs in to Windows: a value under the user's own <c>Run</c> key
/// (<c>HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run</c>), so it needs no administrator.
/// </summary>
/// <remarks>
/// <para>
/// The value holds the quoted path of the app's program (and for an app started as <c>dotnet app.dll</c>, of the app's
/// assembly too) and the arguments. A registry error is written to the trace and reported as <see langword="false"/>,
/// never thrown: a settings page shows the switch as it is.
/// </para>
/// <para>
/// When the user turns the app off in Task Manager (or in Settings, Apps, Startup), Windows keeps the <c>Run</c> value
/// and marks it off under <c>HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run</c>.
/// <see cref="IsEnabled(string)"/> reads that mark, so the switch shows off; <see cref="Enable(string, string?)"/> removes it, so the app
/// starts again, and <see cref="Disable(string)"/> removes it with the value.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// startWithWindows.IsChecked = ApplicationAutoStart.IsEnabled("MyApp");
/// ...
/// if (startWithWindows.IsChecked == true) ApplicationAutoStart.Enable("MyApp", "--minimized");
/// else ApplicationAutoStart.Disable("MyApp");
/// </code>
/// </example>
public static class ApplicationAutoStart
{
    /// <summary>
    /// The user's <c>Run</c> key, under <see cref="Registry.CurrentUser"/>.
    /// </summary>
    internal const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";

    /// <summary>
    /// Where Windows marks a <c>Run</c> value on or off (Task Manager's Startup apps), under <see cref="Registry.CurrentUser"/>.
    /// </summary>
    internal const string StartupApprovedRunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";

    /// <summary>
    /// Determines whether the app starts when the user signs in: whether the <c>Run</c> key has a value by this name that
    /// the user hasn't turned off in Task Manager.
    /// </summary>
    /// <param name="name">The name of the value, such as the app's name.</param>
    /// <returns><see langword="true"/> when the value is there and not turned off.</returns>
    /// <exception cref="ArgumentException"><paramref name="name"/> is empty.</exception>
    public static bool IsEnabled(string name)
        => IsEnabled(RunKeyPath, name, StartupApprovedRunKeyPath);

    /// <summary>
    /// Makes the app start when the user signs in, with this program and the arguments; a value already there by this
    /// name is replaced, such as one that points to where the app was before it moved, and a Task Manager mark that
    /// turned it off is removed.
    /// </summary>
    /// <remarks>
    /// Call it when the user turns the setting on, not at every start: removing the Task Manager mark undoes the user's
    /// choice there. To keep the path current after the app moves, call it at start-up only while
    /// <see cref="IsEnabled(string)"/> is <see langword="true"/>.
    /// </remarks>
    /// <param name="name">The name of the value, such as the app's name.</param>
    /// <param name="arguments">The command-line arguments to start with, such as <c>--minimized</c>; none when <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when it was written.</returns>
    /// <exception cref="ArgumentException"><paramref name="name"/> is empty.</exception>
    public static bool Enable(
        string name,
        string? arguments = null)
        => Enable(RunKeyPath, name, arguments, StartupApprovedRunKeyPath);

    /// <summary>
    /// Stops the app from starting when the user signs in: removes the value, and a Task Manager mark for it.
    /// </summary>
    /// <param name="name">The name of the value, such as the app's name.</param>
    /// <returns><see langword="true"/> when the value is gone, also when it wasn't there.</returns>
    /// <exception cref="ArgumentException"><paramref name="name"/> is empty.</exception>
    public static bool Disable(string name)
        => Disable(RunKeyPath, name, StartupApprovedRunKeyPath);

    /// <summary>
    /// Gets the command the app is started with when the user signs in.
    /// </summary>
    /// <param name="name">The name of the value.</param>
    /// <returns>
    /// The command, or <see langword="null"/> when there is none. A command the user turned off in Task Manager is
    /// returned too; <see cref="IsEnabled(string)"/> tells whether it runs.
    /// </returns>
    /// <exception cref="ArgumentException"><paramref name="name"/> is empty.</exception>
    public static string? GetCommand(string name)
        => GetCommand(RunKeyPath, name);

    /// <summary>
    /// Makes the command that starts this program with the arguments.
    /// </summary>
    /// <param name="processPath">The program that runs now.</param>
    /// <param name="commandLineArgs">This process's command line, the program or the app's assembly first.</param>
    /// <param name="arguments">The arguments, or <see langword="null"/>.</param>
    /// <returns>The command.</returns>
    internal static string CreateCommand(
        string processPath,
        IReadOnlyList<string> commandLineArgs,
        string? arguments)
    {
        var command = new StringBuilder();
        command.Append('"').Append(processPath).Append('"');

        if (string.Equals(Path.GetFileNameWithoutExtension(processPath), "dotnet", StringComparison.OrdinalIgnoreCase) &&
            commandLineArgs.Count > 0)
        {
            command.Append(" \"").Append(commandLineArgs[0]).Append('"');
        }

        if (!string.IsNullOrWhiteSpace(arguments))
        {
            command.Append(' ').Append(arguments);
        }

        return command.ToString();
    }

    internal static bool IsEnabled(
        string keyPath,
        string name,
        string? approvedKeyPath = null)
        => GetCommand(keyPath, name) is not null &&
           (approvedKeyPath is null || !IsTurnedOff(approvedKeyPath, name));

    /// <summary>
    /// Determines whether Windows marks the value off: a binary value whose first byte is odd (<c>03</c> and a time when
    /// turned off in Task Manager, <c>02</c> when turned on again).
    /// </summary>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A registry failure is reported as the answer, not thrown at a settings page.")]
    internal static bool IsTurnedOff(
        string approvedKeyPath,
        string name)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(approvedKeyPath, writable: false);
            return key?.GetValue(name) is byte[] { Length: > 0 } mark &&
                   (mark[0] & 0x01) != 0;
        }
        catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException or IOException)
        {
            Trace.TraceWarning($"{nameof(ApplicationAutoStart)}: the startup mark of '{name}' could not be read. {ex.Message}");
            return false;
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A registry failure is reported as the answer, not thrown at a settings page.")]
    private static bool RemoveMark(
        string approvedKeyPath,
        string name)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(approvedKeyPath, writable: true);
            key?.DeleteValue(name, throwOnMissingValue: false);
            return true;
        }
        catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException or IOException)
        {
            Trace.TraceWarning($"{nameof(ApplicationAutoStart)}: the startup mark of '{name}' could not be removed. {ex.Message}");
            return false;
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A registry failure is reported as the answer, not thrown at a settings page.")]
    internal static string? GetCommand(
        string keyPath,
        string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(keyPath, writable: false);
            return key?.GetValue(name) as string;
        }
        catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException or IOException)
        {
            Trace.TraceWarning($"{nameof(ApplicationAutoStart)}: '{name}' could not be read. {ex.Message}");
            return null;
        }
    }

    internal static bool Enable(
        string keyPath,
        string name,
        string? arguments,
        string? approvedKeyPath = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        var processPath = Environment.ProcessPath;
        if (processPath is null)
        {
            Trace.TraceWarning($"{nameof(ApplicationAutoStart)}: '{name}' was not written; the path of the app's program isn't known.");
            return false;
        }

        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(keyPath, writable: true);
            key.SetValue(name, CreateCommand(processPath, Environment.GetCommandLineArgs(), arguments), RegistryValueKind.String);
        }
        catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException or IOException)
        {
            Trace.TraceWarning($"{nameof(ApplicationAutoStart)}: '{name}' could not be written. {ex.Message}");
            return false;
        }

        // No mark means on: a Task Manager mark that turned the app off would keep it from starting
        return approvedKeyPath is null || RemoveMark(approvedKeyPath, name);
    }

    internal static bool Disable(
        string keyPath,
        string name,
        string? approvedKeyPath = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(keyPath, writable: true);
            key?.DeleteValue(name, throwOnMissingValue: false);
        }
        catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException or IOException)
        {
            Trace.TraceWarning($"{nameof(ApplicationAutoStart)}: '{name}' could not be removed. {ex.Message}");
            return false;
        }

        return approvedKeyPath is null || RemoveMark(approvedKeyPath, name);
    }
}