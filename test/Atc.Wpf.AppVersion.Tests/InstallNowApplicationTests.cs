namespace Atc.Wpf.AppVersion.Tests;

/// <summary>
/// "Install now" ends the application: these tests make an <see cref="Application"/>, so each runs in a process of
/// its own.
/// </summary>
public sealed class InstallNowApplicationTests
{
    [Fact]
    public Task InstallNow_ClosesTheMainWindow_AndEndsAnApplicationThatShutsDownExplicitly()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_InstallNow_ClosesTheMainWindow_AndEndsAnApplicationThatShutsDownExplicitly));

    [Fact]
    public Task InstallNow_AMainWindowThatStaysOpen_KeepsTheApplicationRunning()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_InstallNow_AMainWindowThatStaysOpen_KeepsTheApplicationRunning));

    [Fact]
    public void Inside_InstallNow_ClosesTheMainWindow_AndEndsAnApplicationThatShutsDownExplicitly()
    {
        ProcessOfItsOwn.SkipUnlessInside();
        using var exited = new ManualResetEventSlim();

        // Arrange: a tray app (OnExplicitShutdown, as OffScreenApplication makes it) with a second window open.
        var mainWindowClosed = OffScreenApplication.Run(() =>
        {
            var application = Application.Current;
            application.Exit += (_, _) => exited.Set();
            var other = CreateWindow();
            other.Show();
            var window = CreateWindow();
            var closed = false;
            window.Closed += (_, _) => closed = true;
            application.MainWindow = window;
            window.Show();

            // Act
            ApplicationUpdateService.CloseApplication();
            return closed;
        });

        // Assert
        mainWindowClosed.Should().BeTrue();
        exited.Wait(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken).Should().BeTrue("the application ends once its main window has closed");
    }

    [Fact]
    public void Inside_InstallNow_AMainWindowThatStaysOpen_KeepsTheApplicationRunning()
    {
        ProcessOfItsOwn.SkipUnlessInside();
        using var exited = new ManualResetEventSlim();

        // Arrange: the main window asks about unsaved work, and the user stays.
        var stillOpen = OffScreenApplication.Run(() =>
        {
            var application = Application.Current;
            application.Exit += (_, _) => exited.Set();
            var window = CreateWindow();
            window.Closing += (_, e) => e.Cancel = true;
            application.MainWindow = window;
            window.Show();

            // Act
            ApplicationUpdateService.CloseApplication();
            return window.IsVisible;
        });

        // Assert
        stillOpen.Should().BeTrue();
        exited.Wait(TimeSpan.FromSeconds(1), TestContext.Current.CancellationToken).Should().BeFalse("the user chose to keep the application open");
    }

    [Fact]
    public Task InstallNow_KeptOpen_ALaterCloseOfTheMainWindowLeavesTheApplicationRunning()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_InstallNow_KeptOpen_ALaterCloseOfTheMainWindowLeavesTheApplicationRunning));

    [Fact]
    public void Inside_InstallNow_KeptOpen_ALaterCloseOfTheMainWindowLeavesTheApplicationRunning()
    {
        ProcessOfItsOwn.SkipUnlessInside();
        using var exited = new ManualResetEventSlim();

        // Arrange: a tray app (OnExplicitShutdown) whose main window asks about unsaved work once, and the user stays.
        var closedLater = OffScreenApplication.Run(() =>
        {
            var application = Application.Current;
            application.Exit += (_, _) => exited.Set();
            var window = CreateWindow();
            var asked = false;
            window.Closing += (_, e) =>
            {
                e.Cancel = !asked;
                asked = true;
            };
            application.MainWindow = window;
            window.Show();
            ApplicationUpdateService.CloseApplication();

            // Act: the user closes the window later, to the tray; that is not "Install now".
            var closed = false;
            window.Closed += (_, _) => closed = true;
            window.Close();
            return closed;
        });

        // Assert
        closedLater.Should().BeTrue();
        exited.Wait(TimeSpan.FromSeconds(1), TestContext.Current.CancellationToken).Should().BeFalse("the close the user kept back is not ended by a later close");
    }

    private static Window CreateWindow()
        => new()
        {
            Left = -10000,
            Top = -10000,
            Width = 200,
            Height = 100,
            ShowInTaskbar = false,
            ShowActivated = false,
            WindowStyle = WindowStyle.None,
        };
}