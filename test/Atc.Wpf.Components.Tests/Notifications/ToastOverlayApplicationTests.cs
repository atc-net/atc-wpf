namespace Atc.Wpf.Components.Tests.Notifications;

/// <summary>
/// The desktop toast overlay inside an <see cref="Application"/>: it never becomes the app's main window, it is not
/// owned by the main window (an owned window is hidden while its owner is minimized) and it closes with the main
/// window. There is one <see cref="Application"/> per process, for good, so each check runs in a process of its own.
/// </summary>
public sealed class ToastOverlayApplicationTests
{
    private const string InsideVariable = "ATC_WPF_TESTS_TOAST_OVERLAY_IN_APPLICATION";

    [Fact]
    public Task The_desktop_overlay_is_not_the_main_window_nor_owned_and_closes_with_the_main_window()
        => RunInProcessOfItsOwn(nameof(Inside_an_application_the_desktop_overlay_is_not_the_main_window_nor_owned_and_closes_with_the_main_window));

    [Fact]
    public void Inside_an_application_the_desktop_overlay_is_not_the_main_window_nor_owned_and_closes_with_the_main_window()
        => RunInApplication(application =>
        {
            var manager = new ToastNotificationManager(application.Dispatcher);

            // A tray app: the first toast comes before any window.
            manager.Show(useDesktop: true, new UserControl(), expirationTime: TimeSpan.MaxValue);
            var overlay = ToastNotificationManager.OverlayWindow;
            Assert.NotNull(overlay);
            Assert.True(overlay.IsVisible);
            Assert.Null(application.MainWindow);
            Assert.Null(DialogService.GetOwnerWindow());

            var mainWindow = new Window
            {
                Width = 200,
                Height = 200,
                Left = -10000,
                Top = -10000,
                WindowStartupLocation = WindowStartupLocation.Manual,
                ShowActivated = false,
                ShowInTaskbar = false,
            };
            Assert.Same(mainWindow, application.MainWindow);
            mainWindow.Show();

            manager.Show(useDesktop: true, new UserControl(), expirationTime: TimeSpan.MaxValue);
            Assert.Same(overlay, ToastNotificationManager.OverlayWindow);
            Assert.Null(overlay.Owner);

            mainWindow.WindowState = WindowState.Minimized;
            Assert.True(overlay.IsVisible);

            mainWindow.Close();

            Assert.Null(ToastNotificationManager.OverlayWindow);
            Assert.False(overlay.IsVisible);
        });

    private static async Task RunInProcessOfItsOwn(string insideTest)
    {
        var start = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        start.ArgumentList.Add(typeof(ToastOverlayApplicationTests).Assembly.Location);
        start.ArgumentList.Add("--filter-method");
        start.ArgumentList.Add("*" + insideTest);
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

            Assert.True(
                process.ExitCode == 0,
                $"The test run with an application ended with {process.ExitCode}:{Environment.NewLine}{texts[0]}{texts[1]}");
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw;
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "The failure is handed to the test's thread.")]
    private static void RunInApplication(Action<Application> test)
    {
        if (!string.Equals(Environment.GetEnvironmentVariable(InsideVariable), "1", StringComparison.Ordinal))
        {
            Assert.Skip("Runs in a process of its own, started by the test that names it.");
        }

        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                test(new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown });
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