namespace Atc.Wpf.Components.Tests.Progressing;

/// <summary>
/// The splash and <see cref="Application.MainWindow"/>. It needs an <see cref="Application"/>, which can't be made
/// in this test run without changing every other test (there is one per process, for good), so the check runs in a
/// process of its own.
/// </summary>
public sealed class SplashWindowMainWindowTests
{
    private const string InsideVariable = "ATC_WPF_TESTS_SPLASH_IN_APPLICATION";

    [Fact]
    public async Task The_splash_never_becomes_the_app_s_main_window()
    {
        var start = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        start.ArgumentList.Add(typeof(SplashWindowMainWindowTests).Assembly.Location);
        start.ArgumentList.Add("--filter-method");
        start.ArgumentList.Add("*" + nameof(Inside_an_application_the_splash_is_not_the_main_window_and_closing_it_keeps_the_app));
        start.Environment[InsideVariable] = "1";

        using var process = Process.Start(start)!;
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromMinutes(2));

        try
        {
            var reading = Task.WhenAll(
                process.StandardOutput.ReadToEndAsync(timeout.Token),
                process.StandardError.ReadToEndAsync(timeout.Token));
            await process.WaitForExitAsync(timeout.Token);
            var texts = await reading;
            var output = texts[0];
            var error = texts[1];

            Assert.True(
                process.ExitCode == 0,
                $"The test run with an application ended with {process.ExitCode}:{Environment.NewLine}{output}{error}");
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw;
        }
    }

    [Fact]
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "The failure is handed to the test's thread.")]
    public void Inside_an_application_the_splash_is_not_the_main_window_and_closing_it_keeps_the_app()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable(InsideVariable), "1", StringComparison.Ordinal))
        {
            Assert.Skip($"Runs in a process of its own, started by {nameof(The_splash_never_becomes_the_app_s_main_window)}.");
        }

        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                var application = new Application { ShutdownMode = ShutdownMode.OnLastWindowClose };

                var splash = new SplashWindow(new SplashOptions { FadeOutDuration = TimeSpan.Zero });
                Assert.Null(application.MainWindow);

                var mainWindow = new Window();
                Assert.Same(mainWindow, application.MainWindow);

                splash.Close();

                Assert.Same(mainWindow, application.MainWindow);
                Assert.Same(mainWindow, Assert.Single(application.Windows.OfType<Window>()));
                Assert.False(application.Dispatcher.HasShutdownStarted);
            }
            catch (Exception ex)
            {
                failure = ex;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();

        Assert.True(thread.Join(TimeSpan.FromMinutes(1)), "The application thread did not end.");

        if (failure is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw(failure);
        }
    }
}