namespace Atc.Wpf.AppVersion.Tests;

/// <summary>
/// The downloaded installer starts from a small waiter process once the application has ended, and stays locked
/// against changes from the checks until it has run.
/// </summary>
public sealed class InstallerWaiterTests
{
    private const string FolderVariable = "ATC_WPF_APPVERSION_TESTS_WAITER_FOLDER";
    private const string InstallerName = "App Installer.msi";
    private const string StartedName = "installer-started.txt";
    private const string ReleaseName = "installer-may-end.txt";
    private const string WaiterIdName = "waiter-id.txt";

    private static readonly string PowerShellPath = Path.Combine(Environment.SystemDirectory, "WindowsPowerShell", "v1.0", "powershell.exe");

    [Fact]
    public async Task Run_StartsTheInstallerOnceTheApplicationHasEnded_AndKeepsItLockedUntilItHasRun()
    {
        // Arrange: a folder with a space, ' and $ in its name, as a user's folder can have.
        var root = Path.Combine(Path.GetTempPath(), "Atc.Wpf.AppVersion.Tests", Guid.NewGuid().ToString("N"));
        var folder = Path.Combine(root, "My 'App' $HOME");
        Directory.CreateDirectory(folder);
        var installer = Path.Combine(folder, InstallerName);
        await File.WriteAllBytesAsync(installer, FakeDownloadProvider.CreateContent(4096), TestContext.Current.CancellationToken);
        Process? waiter = null;

        try
        {
            // Act: the application schedules the installer and ends.
            using var application = ProcessOfItsOwn.Start(
                nameof(Inside_Run_StartsTheInstallerOnceTheApplicationHasEnded_AndKeepsItLockedUntilItHasRun),
                new Dictionary<string, string>(StringComparer.Ordinal) { [FolderVariable] = folder });

            await application.WaitForExitAsync(TimeSpan.FromMinutes(2));

            if (application.Process.ExitCode != 0)
            {
                await File.WriteAllTextAsync(Path.Combine(folder, ReleaseName), "end", TestContext.Current.CancellationToken);
                await application.AssertSucceededAsync(TimeSpan.FromMinutes(1));
            }

            waiter = Process.GetProcessById(int.Parse(await File.ReadAllTextAsync(Path.Combine(folder, WaiterIdName), TestContext.Current.CancellationToken), CultureInfo.InvariantCulture));

            // Assert: the installer starts after the application has ended, and can't be changed while it runs.
            await WaitUntilAsync(() => File.Exists(Path.Combine(folder, StartedName)), "the installer starts once the application has ended");
            waiter.HasExited.Should().BeFalse("the waiter waits for the installer");

            var write = () => new FileStream(installer, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite).Dispose();
            write.Should().Throw<IOException>("the waiter holds the installer from the checks until it has run");
            var delete = () => File.Delete(installer);
            delete.Should().Throw<IOException>();
            (await File.ReadAllBytesAsync(installer, TestContext.Current.CancellationToken)).Should().HaveCount(4096, "others can still read it");

            // The installer ends, then the waiter, and the file is free again.
            await File.WriteAllTextAsync(Path.Combine(folder, ReleaseName), "end", TestContext.Current.CancellationToken);
            await WaitUntilAsync(() => waiter.HasExited, "the waiter ends with the installer");
            await WaitUntilWritableAsync(installer);

            await application.AssertSucceededAsync(TimeSpan.FromMinutes(1));
        }
        finally
        {
            await File.WriteAllTextAsync(Path.Combine(folder, ReleaseName), "end", TestContext.Current.CancellationToken);

            if (waiter is { HasExited: false })
            {
                waiter.Kill(entireProcessTree: true);
            }

            waiter?.Dispose();
            TryDeleteFolder(root);
        }
    }

    [Fact]
    public async Task Inside_Run_StartsTheInstallerOnceTheApplicationHasEnded_AndKeepsItLockedUntilItHasRun()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        // Arrange
        var folder = Environment.GetEnvironmentVariable(FolderVariable)!;
        var installer = Path.Combine(folder, InstallerName);
        var options = new AppVersionOptions();
        options.InstallerArguments.Add("/passive");
        var installOnExit = new InstallOnExit(options, NullLogger.Instance);
        installOnExit.Schedule(installer, InstallerDownloader.ComputeSha256(installer));
        var startedInThisProcess = new List<string>();

        // The waiter runs a harmless installer: it notes that it started, and runs until the test lets it end.
        InstallOnExit.StartProcess = info =>
        {
            if (!info.Environment.ContainsKey("ATC_APPVERSION_INSTALLER"))
            {
                startedInThisProcess.Add(info.FileName);
                return;
            }

            info.Environment["ATC_APPVERSION_INSTALLER"] = PowerShellPath;
            info.Environment["ATC_APPVERSION_INSTALLER_ARGUMENTS"] = "-NoProfile -NonInteractive -WindowStyle Hidden -EncodedCommand " + Encode(
                $$"""
                Set-Content -LiteralPath {{Quote(Path.Combine(folder, StartedName))}} -Value started
                $deadline = (Get-Date).AddSeconds(90)
                while (-not (Test-Path -LiteralPath {{Quote(Path.Combine(folder, ReleaseName))}}) -and (Get-Date) -lt $deadline) { Start-Sleep -Milliseconds 100 }
                """);

            using var waiter = Process.Start(info)!;
            File.WriteAllText(Path.Combine(folder, WaiterIdName), waiter.Id.ToString(CultureInfo.InvariantCulture));
        };

        // Act
        var run = installOnExit.Run();

        // Assert
        run.Should().BeTrue();
        startedInThisProcess.Should().BeEmpty("the installer must not start while the application is still running");
        File.Exists(Path.Combine(folder, WaiterIdName)).Should().BeTrue("a waiter starts the installer");
        await Task.Delay(TimeSpan.FromSeconds(2), TestContext.Current.CancellationToken);
        File.Exists(Path.Combine(folder, StartedName)).Should().BeFalse("the waiter waits for the application to end");
    }

    /// <summary>
    /// Arguments as Windows programs read them back (CommandLineToArgvW), with spaces, ' and $ in paths.
    /// </summary>
    [Theory]
    [InlineData(@"C:\Temp\My App\App.msi")]
    [InlineData(@"C:\Users\O'Brien\$Updates\App 1.0.msi")]
    [InlineData(@"C:\Users\Me\AppData\Local\Temp\Atc.Wpf.AppVersion\App\2.0.0\App.msi")]
    [InlineData(@"C:\it's $(Get-Process) ${env:TEMP}\App.msi")]
    [InlineData(@"C:\a [b] c\App.msi")]
    [InlineData(@"C:\ends with a separator\")]
    [InlineData("say \"hi\"")]
    [InlineData("")]
    public void JoinArguments_IsReadBackAsTheSameArguments(string path)
    {
        // Arrange
        string[] arguments = ["/i", path, "/passive", "PROPERTY=a b"];

        // Act
        var commandLine = InstallOnExit.JoinArguments(arguments);

        // Assert
        SplitCommandLine(commandLine).Should().Equal(arguments);
    }

    [Fact]
    public void CreateWaiterStartInfo_RunsHiddenPowerShell_WithTheScriptEncoded_AndTheInstallerInTheEnvironment()
    {
        // Arrange
        var folder = Path.Combine(Path.GetTempPath(), "Atc.Wpf.AppVersion.Tests", Guid.NewGuid().ToString("N"), "My 'App' $HOME");
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, "App 1.0.msi");
        var installer = InstallOnExit.CreateStartInfo(path, ["/passive", " ", "/norestart"]);

        try
        {
            // Act
            var waiter = InstallOnExit.CreateWaiterStartInfo(PowerShellPath, 4242, installer, TimeSpan.FromSeconds(60));

            // Assert
            waiter.FileName.Should().Be(PowerShellPath);
            waiter.UseShellExecute.Should().BeFalse("the waiter inherits the handle that holds the installer");
            waiter.CreateNoWindow.Should().BeTrue();
            waiter.WorkingDirectory.Should().Be(folder);
            waiter.ArgumentList.Should().Equal(
                "-NoProfile",
                "-NonInteractive",
                "-WindowStyle",
                "Hidden",
                "-EncodedCommand",
                Encode(InstallOnExit.WaiterScript));
            Encoding.Unicode.GetString(Convert.FromBase64String(waiter.ArgumentList[^1])).Should().Be(InstallOnExit.WaiterScript);
            waiter.Environment[InstallOnExit.ProcessIdVariable].Should().Be("4242");
            waiter.Environment[InstallOnExit.WaitSecondsVariable].Should().Be("60");
            waiter.Environment[InstallOnExit.InstallerVariable].Should().Be("msiexec.exe");
            waiter.Environment[InstallOnExit.InstallerArgumentsVariable].Should().Be($"/i \"{path}\" /passive /norestart");
            SplitCommandLine(waiter.Environment[InstallOnExit.InstallerArgumentsVariable]!).Should().Equal("/i", path, "/passive", "/norestart");
        }
        finally
        {
            TryDeleteFolder(Path.GetDirectoryName(folder)!);
        }
    }

    [Fact]
    public void CreateWaiterStartInfo_AnExeWithoutArguments_GetsNoArguments_AndAFolderWithBracketsIsNotTheWorkingDirectory()
    {
        // Arrange: Start-Process in Windows PowerShell reads [ and ] in the current location as a wildcard.
        var folder = Path.Combine(Path.GetTempPath(), "Atc.Wpf.AppVersion.Tests", Guid.NewGuid().ToString("N"), "Setup [2.0]");
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, "Setup.exe");

        try
        {
            // Act
            var waiter = InstallOnExit.CreateWaiterStartInfo(PowerShellPath, 4242, InstallOnExit.CreateStartInfo(path, []), TimeSpan.FromSeconds(60));

            // Assert
            waiter.Environment[InstallOnExit.InstallerVariable].Should().Be(path);
            waiter.Environment.ContainsKey(InstallOnExit.InstallerArgumentsVariable).Should().BeFalse();
            waiter.WorkingDirectory.Should().Be(Environment.SystemDirectory);
        }
        finally
        {
            TryDeleteFolder(Path.GetDirectoryName(folder)!);
        }
    }

    /// <summary>
    /// The real Wait-Process: the installer starts after the time limit when the application is still running, and at
    /// once when it has already ended. Only Start-Process is replaced, so nothing is installed.
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task TheWaiterScript_StartsTheInstallerAfterTheTimeLimit_OrWhenTheApplicationHasAlreadyEnded(
        bool applicationStillRunning)
    {
        // Arrange
        var root = Path.Combine(Path.GetTempPath(), "Atc.Wpf.AppVersion.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        var output = Path.Combine(root, "recorded.txt");
        int processId;

        if (applicationStillRunning)
        {
            processId = Environment.ProcessId;
        }
        else
        {
            using var ended = Process.Start(new ProcessStartInfo(PowerShellPath, "-NoProfile -NonInteractive -Command exit") { UseShellExecute = false, CreateNoWindow = true })!;
            await ended.WaitForExitAsync(TestContext.Current.CancellationToken);
            processId = ended.Id;
        }

        var installer = InstallOnExit.CreateStartInfo(Path.Combine(root, "App.msi"), ["/passive"]);
        var waiter = InstallOnExit.CreateWaiterStartInfo(PowerShellPath, processId, installer, TimeSpan.FromSeconds(1));
        waiter.ArgumentList[^1] = Encode(
            """
            function Start-Process {
                [CmdletBinding()]
                param([string] $FilePath, [string[]] $ArgumentList, [switch] $Wait)
                Add-Content -LiteralPath $env:ATC_WPF_APPVERSION_TESTS_RECORDED -Encoding UTF8 -Value ("FilePath=" + $FilePath)
            }

            """ + InstallOnExit.WaiterScript);
        waiter.Environment["ATC_WPF_APPVERSION_TESTS_RECORDED"] = output;

        try
        {
            // Act
            var stopwatch = Stopwatch.StartNew();

            using (var process = Process.Start(waiter)!)
            {
                await process.WaitForExitAsync(TestContext.Current.CancellationToken).WaitAsync(TimeSpan.FromSeconds(60), TestContext.Current.CancellationToken);
                process.ExitCode.Should().Be(0);
            }

            // Assert
            File.Exists(output).Should().BeTrue("the installer starts also when the wait for the application ends without it");
            (await File.ReadAllLinesAsync(output, TestContext.Current.CancellationToken)).Should().Equal("FilePath=msiexec.exe");

            if (applicationStillRunning)
            {
                stopwatch.Elapsed.Should().BeGreaterThanOrEqualTo(TimeSpan.FromSeconds(1), "it waited for the application first");
            }
        }
        finally
        {
            TryDeleteFolder(root);
        }
    }

    /// <summary>
    /// The script runs in the real Windows PowerShell; Wait-Process and Start-Process are replaced by functions that
    /// write down what they were given, so nothing is installed.
    /// </summary>
    [Theory]
    [InlineData(@"My 'App' $HOME\App 1.0.msi", new[] { "/passive" })]
    [InlineData(@"it's $(Get-Date) [1]\App.msi", new[] { "/passive", "INSTALLDIR=C:\\Program Files\\My App" })]
    [InlineData(@"Setup 'x' $y\Setup.exe", new string[0])]
    public async Task TheWaiterScript_GivesPowerShellTheInstallerAndItsArgumentsUnchanged(
        string relativePath,
        string[] arguments)
    {
        // Arrange
        ArgumentNullException.ThrowIfNull(arguments);
        var root = Path.Combine(Path.GetTempPath(), "Atc.Wpf.AppVersion.Tests", Guid.NewGuid().ToString("N"));
        var path = Path.Combine(root, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var output = Path.Combine(root, "recorded.txt");
        var installer = InstallOnExit.CreateStartInfo(path, arguments);
        var waiter = InstallOnExit.CreateWaiterStartInfo(PowerShellPath, Environment.ProcessId, installer, InstallOnExit.WaitLimit);
        waiter.ArgumentList[^1] = Encode(
            """
            function Wait-Process {
                [CmdletBinding()]
                param([int[]] $Id, [int] $Timeout)
                Add-Content -LiteralPath $env:ATC_WPF_APPVERSION_TESTS_RECORDED -Encoding UTF8 -Value ("Id=" + ($Id -join ','))
                Add-Content -LiteralPath $env:ATC_WPF_APPVERSION_TESTS_RECORDED -Encoding UTF8 -Value ("Timeout=" + $Timeout)
            }
            function Start-Process {
                [CmdletBinding()]
                param([string] $FilePath, [string[]] $ArgumentList, [switch] $Wait)
                Add-Content -LiteralPath $env:ATC_WPF_APPVERSION_TESTS_RECORDED -Encoding UTF8 -Value ("FilePath=" + $FilePath)
                Add-Content -LiteralPath $env:ATC_WPF_APPVERSION_TESTS_RECORDED -Encoding UTF8 -Value ("ArgumentCount=" + $ArgumentList.Count)
                Add-Content -LiteralPath $env:ATC_WPF_APPVERSION_TESTS_RECORDED -Encoding UTF8 -Value ("ArgumentList=" + ($ArgumentList -join '|'))
                Add-Content -LiteralPath $env:ATC_WPF_APPVERSION_TESTS_RECORDED -Encoding UTF8 -Value ("Wait=" + $Wait.IsPresent)
            }

            """ + InstallOnExit.WaiterScript);
        waiter.Environment["ATC_WPF_APPVERSION_TESTS_RECORDED"] = output;

        try
        {
            // Act
            using (var process = Process.Start(waiter)!)
            {
                await process.WaitForExitAsync(TestContext.Current.CancellationToken).WaitAsync(TimeSpan.FromSeconds(60), TestContext.Current.CancellationToken);
                process.ExitCode.Should().Be(0);
            }

            // Assert
            var recorded = (await File.ReadAllLinesAsync(output, TestContext.Current.CancellationToken))
                .Select(line => line.Split('=', 2))
                .ToDictionary(parts => parts[0], parts => parts[1], StringComparer.Ordinal);

            recorded["Id"].Should().Be(Environment.ProcessId.ToString(CultureInfo.InvariantCulture));
            recorded["Timeout"].Should().Be("60");
            recorded["Wait"].Should().Be("True", "the waiter holds the installer until it has run");
            recorded["FilePath"].Should().Be(installer.FileName);

            if (arguments.Length == 0)
            {
                recorded["ArgumentCount"].Should().Be("0");
            }
            else
            {
                recorded["ArgumentCount"].Should().Be("1", "the arguments go to Start-Process as one command line, quoted");
                string[] expected = ["/i", path, .. arguments];
                SplitCommandLine(recorded["ArgumentList"]).Should().Equal(expected);
            }
        }
        finally
        {
            TryDeleteFolder(root);
        }
    }

    [Fact]
    public void StartWithWaiter_TheWaiterStarts_TheInstallerIsLeftToIt()
    {
        // Arrange
        var started = new List<string>();
        var logger = new RecordingLogger();

        // Act
        var waited = InstallOnExit.StartWithWaiter(
            new ProcessStartInfo("powershell.exe"),
            new ProcessStartInfo("msiexec.exe"),
            info => started.Add(info.FileName),
            logger,
            @"C:\Temp\App.msi");

        // Assert
        waited.Should().BeTrue();
        started.Should().Equal("powershell.exe");
        logger.Entries.Should().BeEmpty();
    }

    /// <summary>
    /// AppLocker or WDAC blocking PowerShell makes the start fail; without PowerShell there is no waiter.
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void StartWithWaiter_AWaiterThatCannotStart_StartsTheInstallerAtOnce(
        bool hasWaiter)
    {
        // Arrange
        var started = new List<string>();
        var logger = new RecordingLogger();

        // Act
        var waited = InstallOnExit.StartWithWaiter(
            hasWaiter ? new ProcessStartInfo("powershell.exe") : null,
            new ProcessStartInfo("msiexec.exe"),
            info =>
            {
                if (info.FileName == "powershell.exe")
                {
                    throw new System.ComponentModel.Win32Exception(1260, "This program is blocked by group policy.");
                }

                started.Add(info.FileName);
            },
            logger,
            @"C:\Temp\App.msi");

        // Assert
        waited.Should().BeFalse();
        started.Should().Equal("msiexec.exe");
        logger.Entries.Should().ContainSingle(e => e.Level == Microsoft.Extensions.Logging.LogLevel.Warning)
            .Which.Message.Should().Contain(@"C:\Temp\App.msi");
    }

    private static string[] SplitCommandLine(string arguments)
    {
        // A program name first, as CommandLineToArgvW reads the first argument by other rules.
        var argv = NativeMethods.CommandLineToArgvW("program.exe " + arguments, out var count);
        if (argv == nint.Zero)
        {
            throw new System.ComponentModel.Win32Exception();
        }

        try
        {
            return Enumerable.Range(1, count - 1)
                .Select(i => System.Runtime.InteropServices.Marshal.PtrToStringUni(System.Runtime.InteropServices.Marshal.ReadIntPtr(argv, i * nint.Size))!)
                .ToArray();
        }
        finally
        {
            NativeMethods.LocalFree(argv);
        }
    }

    /// <summary>
    /// Waits until the file can be opened for writing. Right after the waiter has let it go another program, such as
    /// a virus scanner, can open a just-closed installer for a moment; who holds it is written to the test's output.
    /// </summary>
    private static async Task WaitUntilWritableAsync(string path)
    {
        var stopwatch = Stopwatch.StartNew();
        var holders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        while (true)
        {
            try
            {
                await new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite).DisposeAsync().ConfigureAwait(false);
                TestContext.Current.TestOutputHelper?.WriteLine($"Writable after {stopwatch.ElapsedMilliseconds} ms; held meanwhile by: {string.Join(", ", holders)}");
                return;
            }
            catch (IOException) when (stopwatch.Elapsed < TimeSpan.FromSeconds(10))
            {
                holders.UnionWith(NativeMethods.GetHolders(path));
                await Task.Delay(50, TestContext.Current.CancellationToken).ConfigureAwait(false);
            }
            catch (IOException ex)
            {
                throw new IOException($"The installer is still in use {stopwatch.Elapsed} after the waiter ended, by: {string.Join(", ", holders)}", ex);
            }
        }
    }

    private static string Quote(string text)
        => "'" + text.Replace("'", "''", StringComparison.Ordinal) + "'";

    private static string Encode(string script)
        => Convert.ToBase64String(Encoding.Unicode.GetBytes(script));

    private static async Task WaitUntilAsync(
        Func<bool> condition,
        string because)
    {
        var deadline = DateTime.UtcNow.AddSeconds(60);

        while (!condition())
        {
            if (DateTime.UtcNow > deadline)
            {
                throw new TimeoutException("Not in time: " + because);
            }

            await Task.Delay(50, TestContext.Current.CancellationToken).ConfigureAwait(false);
        }
    }

    private static void TryDeleteFolder(string folder)
    {
        try
        {
            Directory.Delete(folder, recursive: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A file still closing stays in the temporary folder.
        }
    }

    private static class NativeMethods
    {
        [System.Runtime.InteropServices.DllImport("shell32.dll", ExactSpelling = true, CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
        [System.Runtime.InteropServices.DefaultDllImportSearchPaths(System.Runtime.InteropServices.DllImportSearchPath.System32)]
        public static extern nint CommandLineToArgvW(
            string lpCmdLine,
            out int pNumArgs);

        private const int ErrorMoreData = 234;

        /// <summary>
        /// Gets the programs that have the file open, as Windows' Restart Manager sees them: "name (pid)".
        /// </summary>
        public static IReadOnlyList<string> GetHolders(string path)
        {
            if (RmStartSession(out var session, 0, Guid.NewGuid().ToString("N")) != 0)
            {
                return [];
            }

            try
            {
                if (RmRegisterResources(session, 1, [path], 0, null, 0, null) != 0)
                {
                    return [];
                }

                uint count = 0;
                var result = RmGetList(session, out var needed, ref count, null, out _);

                if (result != ErrorMoreData || needed == 0)
                {
                    return [];
                }

                var infos = new RmProcessInfo[needed];
                count = needed;

                return RmGetList(session, out _, ref count, infos, out _) == 0
                    ? [.. infos.Take((int)count).Select(info => $"{info.AppName} ({info.Process.ProcessId})")]
                    : [];
            }
            finally
            {
                _ = RmEndSession(session);
            }
        }

        [System.Runtime.InteropServices.DllImport("rstrtmgr.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        [System.Runtime.InteropServices.DefaultDllImportSearchPaths(System.Runtime.InteropServices.DllImportSearchPath.System32)]
        private static extern int RmStartSession(
            out uint pSessionHandle,
            int dwSessionFlags,
            string strSessionKey);

        [System.Runtime.InteropServices.DllImport("rstrtmgr.dll")]
        [System.Runtime.InteropServices.DefaultDllImportSearchPaths(System.Runtime.InteropServices.DllImportSearchPath.System32)]
        private static extern int RmEndSession(uint pSessionHandle);

        [System.Runtime.InteropServices.DllImport("rstrtmgr.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        [System.Runtime.InteropServices.DefaultDllImportSearchPaths(System.Runtime.InteropServices.DllImportSearchPath.System32)]
        private static extern int RmRegisterResources(
            uint pSessionHandle,
            uint nFiles,
            string[] rgsFilenames,
            uint nApplications,
            RmUniqueProcess[]? rgApplications,
            uint nServices,
            string[]? rgsServiceNames);

        [System.Runtime.InteropServices.DllImport("rstrtmgr.dll")]
        [System.Runtime.InteropServices.DefaultDllImportSearchPaths(System.Runtime.InteropServices.DllImportSearchPath.System32)]
        private static extern int RmGetList(
            uint dwSessionHandle,
            out uint pnProcInfoNeeded,
            ref uint pnProcInfo,
            [System.Runtime.InteropServices.In, System.Runtime.InteropServices.Out] RmProcessInfo[]? rgAffectedApps,
            out uint lpdwRebootReasons);

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        private struct RmUniqueProcess
        {
            public int ProcessId;
            public System.Runtime.InteropServices.ComTypes.FILETIME ProcessStartTime;
        }

        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential, CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private struct RmProcessInfo
        {
            public RmUniqueProcess Process;

            [System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValTStr, SizeConst = 256)]
            public string AppName;

            [System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.ByValTStr, SizeConst = 64)]
            public string ServiceShortName;

            public int ApplicationType;
            public uint AppStatus;
            public uint TSSessionId;

            [System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)]
            public bool Restartable;
        }

        [System.Runtime.InteropServices.DllImport("kernel32.dll", ExactSpelling = true)]
        [System.Runtime.InteropServices.DefaultDllImportSearchPaths(System.Runtime.InteropServices.DllImportSearchPath.System32)]
        public static extern nint LocalFree(nint hMem);
    }
}