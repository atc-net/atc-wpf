namespace Atc.Wpf.AppVersion.Internal;

/// <summary>
/// Runs a downloaded installer once, when the application exits (<see cref="Application.Exit"/>, else
/// <see cref="AppDomain.ProcessExit"/>), after checking that the file still has the checksum it was downloaded with.
/// </summary>
/// <remarks>
/// It outlives the update service on purpose: an application that disposes its services before it exits still
/// runs the installer.
/// </remarks>
internal sealed class InstallOnExit
{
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
    /// Gets or sets how the default starter starts a process; tests replace it.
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
            // Held open, readable by others but not writable or deletable, from the checks until the installer starts.
            using var held = new FileStream(installer.Path, FileMode.Open, FileAccess.Read, FileShare.Read);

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

            if (options.StartInstaller is { } startInstaller)
            {
                startInstaller(installer.Path);
            }
            else
            {
                StartProcess(CreateStartInfo(installer.Path, options.InstallerArguments));
            }

            logger.LogInstallerStarted(installer.Path);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogInstallerNotStarted(ex, installer.Path, ex.Message);
            return false;
        }
    }

    private static void DefaultStartProcess(ProcessStartInfo info)
    {
        using var process = Process.Start(info);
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