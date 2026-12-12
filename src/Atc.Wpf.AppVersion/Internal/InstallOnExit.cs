namespace Atc.Wpf.AppVersion.Internal;

/// <summary>
/// Runs a downloaded installer once, when the application exits (<see cref="Application.Exit"/>, else
/// <see cref="AppDomain.ProcessExit"/>), after checking that the file still has the checksum it was downloaded with.
/// </summary>
/// <remarks>
/// <para>
/// It outlives the update service on purpose: an application that disposes its services before it exits still
/// runs the installer.
/// </para>
/// <para>
/// The exit handlers run while the application's process and files are still alive, so they don't start the
/// installer themselves: they start a small waiter (Windows PowerShell, hidden) that waits for the application's
/// process to end, at most <see cref="WaitLimit"/>, then starts the installer and waits for it. The waiter inherits
/// the handle that holds the installer from the checks on, so the file can't be changed until the installer has
/// run. When the waiter can't start (no PowerShell, or a policy blocks it), the installer starts at once, as it
/// did before.
/// </para>
/// </remarks>
internal sealed class InstallOnExit
{
    /// <summary>
    /// The name of the waiter's environment variable with the application's process id.
    /// </summary>
    internal const string ProcessIdVariable = "ATC_APPVERSION_WAIT_PROCESS_ID";

    /// <summary>
    /// The name of the waiter's environment variable with the seconds it waits for the application at most.
    /// </summary>
    internal const string WaitSecondsVariable = "ATC_APPVERSION_WAIT_SECONDS";

    /// <summary>
    /// The name of the waiter's environment variable with the program it starts: <c>msiexec.exe</c> or the installer.
    /// </summary>
    internal const string InstallerVariable = "ATC_APPVERSION_INSTALLER";

    /// <summary>
    /// The name of the waiter's environment variable with the program's command line arguments, quoted.
    /// </summary>
    internal const string InstallerArgumentsVariable = "ATC_APPVERSION_INSTALLER_ARGUMENTS";

    /// <summary>
    /// The waiter's script. It is the same for every installer: what it starts comes in environment variables, so no
    /// path or argument is ever part of a command PowerShell parses. It uses cmdlets only, which also run in
    /// PowerShell's constrained language mode. <c>Start-Process</c> starts the program as the shell does, as the
    /// installer started before (an <c>.exe</c> that needs administrator rights gets the elevation prompt).
    /// </summary>
    internal const string WaiterScript =
        """
        Wait-Process -Id $env:ATC_APPVERSION_WAIT_PROCESS_ID -Timeout $env:ATC_APPVERSION_WAIT_SECONDS -ErrorAction SilentlyContinue
        if ($env:ATC_APPVERSION_INSTALLER_ARGUMENTS) {
            Start-Process -FilePath $env:ATC_APPVERSION_INSTALLER -ArgumentList $env:ATC_APPVERSION_INSTALLER_ARGUMENTS -Wait
        }
        else {
            Start-Process -FilePath $env:ATC_APPVERSION_INSTALLER -Wait
        }
        """;

    private readonly Lock syncLock = new();
    private readonly AppVersionOptions options;
    private readonly ILogger logger;
    private ScheduledInstaller? scheduled;
    private bool hooked;

    /// <summary>
    /// Initializes a new instance of the <see cref="InstallOnExit"/> class.
    /// </summary>
    /// <param name="options">The options with the installer's arguments and how it starts.</param>
    /// <param name="logger">The logger.</param>
    public InstallOnExit(
        AppVersionOptions options,
        ILogger logger)
    {
        this.options = options;
        this.logger = logger;
    }

    /// <summary>
    /// Gets how long the waiter waits for the application's process to end; after that it starts the installer anyway.
    /// </summary>
    public static TimeSpan WaitLimit { get; } = TimeSpan.FromSeconds(60);

    /// <summary>
    /// Gets the Windows PowerShell that runs the waiter, by its full path: a bare name would also be looked for in the
    /// application's own folder.
    /// </summary>
    public static string PowerShellPath
        => Path.Combine(Environment.SystemDirectory, "WindowsPowerShell", "v1.0", "powershell.exe");

    /// <summary>
    /// Gets or sets how the default starter starts a process, the waiter and the installer alike; tests replace it.
    /// </summary>
    internal static Action<ProcessStartInfo> StartProcess { get; set; } = DefaultStartProcess;

    /// <summary>
    /// Gets a value indicating whether an installer waits for the application to exit.
    /// </summary>
    public bool IsScheduled
    {
        get
        {
            lock (syncLock)
            {
                return scheduled is not null;
            }
        }
    }

    /// <summary>
    /// Creates how an installer starts: an <c>.msi</c> with <c>msiexec /i</c>, an <c>.exe</c> as it is, with the
    /// arguments after it.
    /// </summary>
    /// <param name="path">The installer.</param>
    /// <param name="arguments">The extra arguments.</param>
    /// <returns>The start info.</returns>
    public static ProcessStartInfo CreateStartInfo(
        string path,
        IEnumerable<string> arguments)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(arguments);

        var isMsi = Path.GetExtension(path).Equals(".msi", StringComparison.OrdinalIgnoreCase);
        var info = new ProcessStartInfo(isMsi ? "msiexec.exe" : path)
        {
            UseShellExecute = true,
            WorkingDirectory = Path.GetDirectoryName(path) ?? string.Empty,
        };

        if (isMsi)
        {
            info.ArgumentList.Add("/i");
            info.ArgumentList.Add(path);
        }

        foreach (var argument in arguments.Where(argument => !string.IsNullOrWhiteSpace(argument)))
        {
            info.ArgumentList.Add(argument.Trim());
        }

        return info;
    }

    /// <summary>
    /// Creates how the waiter starts: Windows PowerShell, hidden, with the <see cref="WaiterScript"/> encoded
    /// (<c>-EncodedCommand</c>), and the process to wait for and the installer to start in environment variables.
    /// </summary>
    /// <param name="powerShellPath">The full path of <c>powershell.exe</c>.</param>
    /// <param name="processId">The id of the process to wait for: the application's.</param>
    /// <param name="installer">How the installer starts (<see cref="CreateStartInfo"/>).</param>
    /// <param name="waitLimit">How long to wait for the process to end at most.</param>
    /// <returns>
    /// The start info. It does not use the shell (<see cref="ProcessStartInfo.UseShellExecute"/> is
    /// <see langword="false"/>), so the waiter inherits the inheritable handle that holds the installer.
    /// </returns>
    public static ProcessStartInfo CreateWaiterStartInfo(
        string powerShellPath,
        int processId,
        ProcessStartInfo installer,
        TimeSpan waitLimit)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(powerShellPath);
        ArgumentNullException.ThrowIfNull(installer);

        var info = new ProcessStartInfo(powerShellPath)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            WorkingDirectory = GetWaiterWorkingDirectory(installer.WorkingDirectory),
        };

        info.ArgumentList.Add("-NoProfile");
        info.ArgumentList.Add("-NonInteractive");

        // No -ExecutionPolicy: the script runs inline, and its two cmdlets load under any policy, Restricted included.
        info.ArgumentList.Add("-WindowStyle");
        info.ArgumentList.Add("Hidden");
        info.ArgumentList.Add("-EncodedCommand");
        info.ArgumentList.Add(Convert.ToBase64String(Encoding.Unicode.GetBytes(WaiterScript)));

        info.Environment[ProcessIdVariable] = processId.ToString(CultureInfo.InvariantCulture);
        info.Environment[WaitSecondsVariable] = ((int)System.Math.Ceiling(waitLimit.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
        info.Environment[InstallerVariable] = installer.FileName;

        var arguments = JoinArguments(installer.ArgumentList);
        if (arguments.Length > 0)
        {
            info.Environment[InstallerArgumentsVariable] = arguments;
        }
        else
        {
            info.Environment.Remove(InstallerArgumentsVariable);
        }

        return info;
    }

    /// <summary>
    /// Writes arguments as one command line, quoted the way Windows programs (and <c>msiexec</c>) read them back:
    /// an argument with a space or a quote in quotes, its quotes and the backslashes before them escaped.
    /// </summary>
    /// <param name="arguments">The arguments.</param>
    /// <returns>The command line.</returns>
    public static string JoinArguments(IEnumerable<string> arguments)
    {
        ArgumentNullException.ThrowIfNull(arguments);

        var builder = new StringBuilder();

        foreach (var argument in arguments)
        {
            if (builder.Length > 0)
            {
                builder.Append(' ');
            }

            AppendArgument(builder, argument);
        }

        return builder.ToString();
    }

    /// <summary>
    /// Runs an installer when the application exits, instead of any installer scheduled before.
    /// </summary>
    /// <param name="path">The installer.</param>
    /// <param name="sha256">The checksum it was downloaded with.</param>
    public void Schedule(
        string path,
        byte[] sha256)
    {
        lock (syncLock)
        {
            scheduled = new ScheduledInstaller(path, sha256);
        }

        Hook();
    }

    /// <summary>
    /// Runs no installer when the application exits.
    /// </summary>
    public void Cancel()
    {
        lock (syncLock)
        {
            scheduled = null;
        }
    }

    /// <summary>
    /// Runs the scheduled installer now, once.
    /// </summary>
    /// <returns><see langword="true"/> when it was started.</returns>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "The installer starts while the application exits; a failure is logged and must not stop the exit.")]
    public bool Run()
    {
        ScheduledInstaller? installer;

        lock (syncLock)
        {
            installer = scheduled;
            scheduled = null;
        }

        if (installer is null)
        {
            return false;
        }

        try
        {
            // Held open, readable by others but not writable or deletable, from the checks until the installer has
            // run: the handle is inheritable, so the waiter that starts the installer holds it on after this process
            // has ended, until the installer ends.
            var startInstaller = options.StartInstaller;
            using var held = new FileStream(
                installer.Path,
                FileMode.Open,
                FileAccess.Read,
                startInstaller is null ? FileShare.Read | FileShare.Inheritable : FileShare.Read);

            if (!CryptographicOperations.FixedTimeEquals(SHA256.HashData(held), installer.Sha256))
            {
                logger.LogInstallerNotStarted(exception: null, installer.Path, "the file changed after it was downloaded");
                return false;
            }

            if (InstallerSignatureVerifier.IsRequired(options.TrustedSignerThumbprints) &&
                InstallerSignatureVerifier.Verify(installer.Path, options.TrustedSignerThumbprints) is { } reason)
            {
                logger.LogInstallerNotStarted(exception: null, installer.Path, reason);
                return false;
            }

            if (startInstaller is not null)
            {
                startInstaller(installer.Path);
                logger.LogInstallerStarted(installer.Path);
            }
            else
            {
                StartAfterExit(installer.Path);
            }

            return true;
        }
        catch (Exception ex)
        {
            logger.LogInstallerNotStarted(ex, installer.Path, ex.Message);
            return false;
        }
    }

    /// <summary>
    /// Starts the waiter, which starts the installer once the application has ended; when the waiter can't start
    /// (none is given, or starting it fails, e.g. because a policy blocks PowerShell), starts the installer at once.
    /// </summary>
    /// <param name="waiter">How the waiter starts; <see langword="null"/> when there is none.</param>
    /// <param name="installer">How the installer starts.</param>
    /// <param name="start">Starts a process.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="path">The installer's path, for the log.</param>
    /// <returns><see langword="true"/> when the waiter started; <see langword="false"/> when the installer started at once.</returns>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Any failure to start the waiter falls back to starting the installer at once.")]
    internal static bool StartWithWaiter(
        ProcessStartInfo? waiter,
        ProcessStartInfo installer,
        Action<ProcessStartInfo> start,
        ILogger logger,
        string path)
    {
        ArgumentNullException.ThrowIfNull(installer);
        ArgumentNullException.ThrowIfNull(start);
        ArgumentNullException.ThrowIfNull(logger);

        if (waiter is not null)
        {
            try
            {
                start(waiter);
                return true;
            }
            catch (Exception ex)
            {
                logger.LogInstallerWaiterNotStarted(ex, path, ex.Message);
            }
        }
        else
        {
            logger.LogInstallerWaiterNotStarted(exception: null, path, "Windows PowerShell was not found");
        }

        start(installer);
        return false;
    }

    private static void DefaultStartProcess(ProcessStartInfo info)
    {
        using var process = Process.Start(info);
    }

    /// <summary>
    /// Starts the waiter that starts the installer once this process has ended; else the installer at once.
    /// </summary>
    /// <param name="path">The checked installer, held open by an inheritable handle.</param>
    private void StartAfterExit(string path)
    {
        var installerStartInfo = CreateStartInfo(path, options.InstallerArguments);
        var waiterStartInfo = File.Exists(PowerShellPath)
            ? CreateWaiterStartInfo(PowerShellPath, Environment.ProcessId, installerStartInfo, WaitLimit)
            : null;

        if (StartWithWaiter(waiterStartInfo, installerStartInfo, StartProcess, logger, path))
        {
            logger.LogInstallerWaiterStarted(path, (int)WaitLimit.TotalSeconds);
        }
        else
        {
            logger.LogInstallerStarted(path);
        }
    }

    /// <summary>
    /// Gets the waiter's working directory, which the installer starts in: the installer's folder, as before, unless
    /// its name has a <c>[</c> or <c>]</c>, which Windows PowerShell's <c>Start-Process</c> reads as a wildcard in
    /// the current location; then the system folder. Never the application's folder, which the update replaces.
    /// </summary>
    /// <param name="installerFolder">The installer's folder.</param>
    /// <returns>The working directory.</returns>
    private static string GetWaiterWorkingDirectory(string installerFolder)
        => !string.IsNullOrWhiteSpace(installerFolder) &&
           installerFolder.IndexOfAny(['[', ']']) < 0 &&
           Directory.Exists(installerFolder)
            ? installerFolder
            : Environment.SystemDirectory;

    private static void AppendArgument(
        StringBuilder builder,
        string argument)
    {
        if (argument.Length > 0 &&
            !argument.Any(c => char.IsWhiteSpace(c) || c == '"'))
        {
            builder.Append(argument);
            return;
        }

        builder.Append('"');
        var backslashes = 0;

        foreach (var c in argument)
        {
            if (c == '\\')
            {
                backslashes++;
                continue;
            }

            // Backslashes before a quote are doubled and the quote escaped; others are taken as they are.
            builder.Append('\\', c == '"' ? (backslashes * 2) + 1 : backslashes);
            builder.Append(c);
            backslashes = 0;
        }

        // Backslashes before the closing quote are doubled, so it stays a closing quote.
        builder.Append('\\', backslashes * 2);
        builder.Append('"');
    }

    private void Hook()
    {
        lock (syncLock)
        {
            if (hooked)
            {
                return;
            }

            hooked = true;
        }

        AppDomain.CurrentDomain.ProcessExit += OnProcessExit;

        var application = Application.Current;
        if (application is null)
        {
            return;
        }

        if (application.Dispatcher.CheckAccess())
        {
            application.Exit += OnApplicationExit;
        }
        else
        {
            _ = application.Dispatcher.BeginInvoke(() => application.Exit += OnApplicationExit);
        }
    }

    private void OnApplicationExit(
        object? sender,
        ExitEventArgs e)
        => Run();

    private void OnProcessExit(
        object? sender,
        EventArgs e)
        => Run();

    private sealed record ScheduledInstaller(
        string Path,
        byte[] Sha256);
}