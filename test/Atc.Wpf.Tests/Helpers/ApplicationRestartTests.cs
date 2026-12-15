namespace Atc.Wpf.Tests.Helpers;

/// <summary>
/// ApplicationRestart registers the app with Windows to be started again, and refuses arguments Windows can't keep; it
/// also starts the app again itself, as the last step of its exit.
/// </summary>
public sealed class ApplicationRestartTests
{
    [Fact]
    public void Register_and_Unregister_go_through_Windows()
    {
        try
        {
            Assert.True(ApplicationRestart.Register("--restarted", ApplicationRestartExclusions.Update | ApplicationRestartExclusions.Reboot));
        }
        finally
        {
            Assert.True(ApplicationRestart.Unregister());
        }
    }

    [Fact]
    public void Register_refuses_arguments_longer_than_Windows_keeps()
        => Assert.Throws<ArgumentException>(() => ApplicationRestart.Register(new string('x', 1024)));

    [Fact]
    public void The_restart_starts_the_same_program_with_its_own_arguments_or_the_ones_given()
    {
        // Act
        var same = ApplicationRestart.CreateStartInfo(@"C:\Apps\Wall.exe", [@"C:\Apps\Wall.dll", "--kiosk", "a b"], arguments: null);
        var given = ApplicationRestart.CreateStartInfo(@"C:\Apps\Wall.exe", [@"C:\Apps\Wall.dll", "--kiosk"], ["--restarted"]);
        var none = ApplicationRestart.CreateStartInfo(@"C:\Apps\Wall.exe", [@"C:\Apps\Wall.dll", "--kiosk"], []);

        // Assert
        Assert.Equal(@"C:\Apps\Wall.exe", same.FileName);
        Assert.Equal(["--kiosk", "a b"], same.ArgumentList);
        Assert.Equal(["--restarted"], given.ArgumentList);
        Assert.Empty(none.ArgumentList);
        Assert.False(same.UseShellExecute);
    }

    [Fact]
    public void An_app_started_as_dotnet_app_dll_is_started_again_the_same_way()
    {
        // Act
        var startInfo = ApplicationRestart.CreateStartInfo(@"C:\Program Files\dotnet\dotnet.exe", [@"C:\Apps\Wall.dll", "--kiosk"], arguments: null);

        // Assert
        Assert.Equal(@"C:\Program Files\dotnet\dotnet.exe", startInfo.FileName);
        Assert.Equal([@"C:\Apps\Wall.dll", "--kiosk"], startInfo.ArgumentList);
    }

    [Fact]
    public void RestartAfterExit_without_an_application_says_so()
    {
        Assert.SkipWhen(Application.Current is not null, "An Application exists in this test host.");

        var refused = Assert.Throws<InvalidOperationException>(ApplicationRestart.RestartAfterExit);

        Assert.Contains("Application", refused.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void StartRequestedRestart_without_a_request_starts_nothing()
    {
        // Act
        var started = ApplicationRestart.StartRequestedRestart();

        // Assert
        started.Should().BeFalse();
        ApplicationRestart.IsRestartRequested.Should().BeFalse();
    }

    [Fact]
    public Task In_an_app_an_exit_handler_that_ends_the_process_itself_starts_the_restart_once()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_in_an_app_an_exit_handler_that_ends_the_process_itself_starts_the_restart_once));

    /// <summary>
    /// An Exit handler that ends the process itself (TerminateProcess or Environment.Exit, for a native teardown that
    /// can hang) never reaches the dispatcher's shutdown: it starts the requested restart itself, last.
    /// </summary>
    [StaFact]
    public void Inside_in_an_app_an_exit_handler_that_ends_the_process_itself_starts_the_restart_once()
    {
        // Arrange
        ProcessOfItsOwn.SkipUnlessInside();
        var order = new List<string>();
        ApplicationRestart.StartProcess = _ => order.Add("start");

        var application = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        application.Exit += (_, _) =>
        {
            order.Add($"exit, requested: {ApplicationRestart.IsRestartRequested}");
            order.Add($"started: {ApplicationRestart.StartRequestedRestart()}");
            order.Add($"again: {ApplicationRestart.StartRequestedRestart()}");
        };
        application.Startup += (_, _) => ApplicationRestart.RestartAfterExit();

        // Act
        application.Run();

        // Assert
        Assert.Equal(["exit, requested: True", "start", "started: True", "again: False"], order);
    }

    [Fact]
    public Task In_an_app_a_start_that_fails_in_an_exit_handler_lets_the_exit_go_on()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_in_an_app_a_start_that_fails_in_an_exit_handler_lets_the_exit_go_on));

    /// <summary>
    /// The program moved by an update, or access denied: the handler's own end of the process must still run.
    /// </summary>
    [StaFact]
    public void Inside_in_an_app_a_start_that_fails_in_an_exit_handler_lets_the_exit_go_on()
    {
        // Arrange
        ProcessOfItsOwn.SkipUnlessInside();
        var attempts = 0;
        ApplicationRestart.StartProcess = _ =>
        {
            attempts++;
            throw new Win32Exception(2, "The system cannot find the file specified.");
        };

        bool? started = null;
        var application = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        application.Exit += (_, _) => started = ApplicationRestart.StartRequestedRestart();
        application.Startup += (_, _) => ApplicationRestart.RestartAfterExit(5);

        // Act
        var exitCode = application.Run();

        // Assert
        Assert.False(started);
        Assert.Equal(1, attempts);
        Assert.Equal(5, exitCode);
    }

    [Fact]
    public Task In_an_app_a_start_that_fails_at_the_end_of_the_exit_lets_the_exit_go_on()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_in_an_app_a_start_that_fails_at_the_end_of_the_exit_lets_the_exit_go_on));

    [StaFact]
    public void Inside_in_an_app_a_start_that_fails_at_the_end_of_the_exit_lets_the_exit_go_on()
    {
        // Arrange
        ProcessOfItsOwn.SkipUnlessInside();
        var attempts = 0;
        ApplicationRestart.StartProcess = _ =>
        {
            attempts++;
            throw new InvalidOperationException("No file name.");
        };

        var application = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        application.Startup += (_, _) => ApplicationRestart.RestartAfterExit(6);

        // Act
        var exitCode = application.Run();

        // Assert
        Assert.Equal(1, attempts);
        Assert.Equal(6, exitCode);
    }

    [Fact]
    public Task In_an_app_the_restart_starts_after_the_exit_handlers_with_the_exit_code()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_in_an_app_the_restart_starts_after_the_exit_handlers_with_the_exit_code));

    /// <summary>
    /// The app's Exit handlers let go of what it holds (a camera, a file); only then may the new process start.
    /// </summary>
    [StaFact]
    public void Inside_in_an_app_the_restart_starts_after_the_exit_handlers_with_the_exit_code()
    {
        // Arrange
        ProcessOfItsOwn.SkipUnlessInside();
        var order = new List<string>();
        ProcessStartInfo? started = null;
        ApplicationRestart.StartProcess = startInfo =>
        {
            order.Add("start");
            started = startInfo;
        };

        var application = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
        application.Exit += (_, _) => order.Add("exit");
        application.Startup += (_, _) =>
        {
            ApplicationRestart.RestartAfterExit(3, ["--restarted"]);
            ApplicationRestart.RestartAfterExit(4, ["--twice"]);
        };

        // Act
        var exitCode = application.Run();

        // Assert
        Assert.Equal(["exit", "start"], order);
        Assert.Equal(3, exitCode);
        Assert.Equal(Environment.ProcessPath, started!.FileName);
        Assert.Equal("--restarted", started.ArgumentList[^1]);
    }
}