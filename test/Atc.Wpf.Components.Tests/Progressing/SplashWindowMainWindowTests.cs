namespace Atc.Wpf.Components.Tests.Progressing;

/// <summary>
/// The splash inside an <see cref="Application"/>. There is one per process, for good, and it can't be made in this
/// test run without changing every other test, so each check runs in a process of its own.
/// </summary>
public sealed class SplashWindowMainWindowTests
{
    private const string InsideVariable = "ATC_WPF_TESTS_SPLASH_IN_APPLICATION";
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    private static readonly Uri[] AtcStyles =
    [
        new("pack://application:,,,/Atc.Wpf.Theming;component/Styles/Default.xaml", UriKind.Absolute),
        new("pack://application:,,,/Atc.Wpf.Controls;component/Styles/Controls.xaml", UriKind.Absolute),
        new("pack://application:,,,/Atc.Wpf.Components;component/Styles/Controls.xaml", UriKind.Absolute),
    ];

    [Fact]
    public Task The_splash_never_becomes_the_app_s_main_window()
        => RunInProcessOfItsOwn(nameof(Inside_an_application_the_splash_is_not_the_main_window_and_closing_it_keeps_the_app));

    [Fact]
    public Task On_its_own_thread_inside_an_Atc_app_it_takes_the_app_s_theme()
        => RunInProcessOfItsOwn(nameof(Inside_an_Atc_app_the_splash_on_its_own_thread_takes_and_follows_the_theme));

    [Fact]
    public Task Inside_a_fluent_Atc_app_the_splash_has_the_fluent_look()
        => RunInProcessOfItsOwn(nameof(Inside_a_fluent_Atc_app_the_splash_on_either_thread_has_the_fluent_look));

    [Fact]
    public void Inside_an_application_the_splash_is_not_the_main_window_and_closing_it_keeps_the_app()
        => RunInApplication(application =>
        {
            var splash = new SplashWindow(new SplashOptions { FadeOutDuration = TimeSpan.Zero });
            Assert.Null(application.MainWindow);

            var mainWindow = new Window();
            Assert.Same(mainWindow, application.MainWindow);

            splash.Close();

            Assert.Same(mainWindow, application.MainWindow);
            Assert.Same(mainWindow, Assert.Single(application.Windows.OfType<Window>()));
            Assert.False(application.Dispatcher.HasShutdownStarted);
        });

    [Fact]
    public void Inside_an_Atc_app_the_splash_on_its_own_thread_takes_and_follows_the_theme()
        => RunInApplication(application =>
        {
            foreach (var source in AtcStyles)
            {
                application.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = source });
            }

            Atc.Wpf.Theming.Helpers.ThemeManagerHelper.SetThemeAndAccent(application, "Dark.Blue");
            using var capture = TraceCapture.Start();

            var handle = SplashWindow.ShowOnOwnThread(new SplashOptions { Title = "Atc app", FadeOutDuration = TimeSpan.Zero });

            Assert.False(handle.IsClosed);
            Assert.Null(application.MainWindow);
            Assert.Empty(application.Windows);
            Assert.True(SpinWait.SpinUntil(() => CardBackground(handle) == ThemeBackground(application), Timeout));
            Assert.Equal(ThemeBackground(application), OnSplash(handle, x => (SplashTestKit.Part<ProgressBar>(x.View, "ProgressBar").Background as SolidColorBrush)?.Color));

            Atc.Wpf.Theming.Helpers.ThemeManagerHelper.SetThemeAndAccent(application, "Light.Blue");
            Assert.True(SpinWait.SpinUntil(() => CardBackground(handle) == ThemeBackground(application), Timeout));

            SplashProgress.Report("Building the main window", 80);
            Assert.True(SpinWait.SpinUntil(() => OnSplash(handle, x => x.View.Message) == "Building the main window", Timeout));

            handle.Close();
            Assert.True(SpinWait.SpinUntil(() => handle.IsClosed, Timeout));
            Assert.Equal(0, capture.Count("SplashWindow:"));
        });

    [Fact]
    public void Inside_a_fluent_Atc_app_the_splash_on_either_thread_has_the_fluent_look()
        => RunInApplication(application =>
        {
            foreach (var source in AtcLooks.GetStyleDictionaries(AtcLook.Fluent))
            {
                application.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = source });
            }

            Atc.Wpf.Theming.Helpers.ThemeManagerHelper.SetThemeAndAccent(application, "Dark.Blue");
            using var capture = TraceCapture.Start();

            var onAppThread = new SplashWindow(new SplashOptions { Title = "Atc app", FadeOutDuration = TimeSpan.Zero })
            {
                WindowStartupLocation = WindowStartupLocation.Manual,
                Left = -20000,
                Top = -20000,
                ShowActivated = false,
            };
            onAppThread.Show();
            onAppThread.UpdateLayout();
            Assert.Equal(3, SplashTestKit.Part<ProgressBar>(onAppThread.View, "ProgressBar").ActualHeight);
            Assert.Equal(FluentBackground(application), (SplashTestKit.Part<Border>(onAppThread.View, "Card").Background as SolidColorBrush)?.Color);

            // The app-thread splash stays open until the end: closing the app's last window starts its shutdown,
            // and then no window shows.
            var handle = SplashWindow.ShowOnOwnThread(new SplashOptions { Title = "Atc app", FadeOutDuration = TimeSpan.Zero });

            Assert.True(SpinWait.SpinUntil(() => CardBackground(handle) == FluentBackground(application), Timeout));
            SpinWait.SpinUntil(() => OnSplash(handle, x => System.Math.Abs(SplashTestKit.Part<ProgressBar>(x.View, "ProgressBar").ActualHeight - 3)) < 0.01, Timeout);
            Assert.Equal(3, OnSplash(handle, x => SplashTestKit.Part<ProgressBar>(x.View, "ProgressBar").ActualHeight), 2);
            Assert.Equal(new CornerRadius(8), OnSplash(handle, x => SplashTestKit.Part<Border>(x.View, "Card").CornerRadius));
            Assert.Contains("Segoe UI Variable", OnSplash(handle, x => x.View.FontFamily.Source), StringComparison.Ordinal);

            Atc.Wpf.Theming.Helpers.ThemeManagerHelper.SetThemeAndAccent(application, "Light.Blue");
            Assert.True(SpinWait.SpinUntil(() => CardBackground(handle) == FluentBackground(application), Timeout));

            handle.Close();
            Assert.True(SpinWait.SpinUntil(() => handle.IsClosed, Timeout));
            onAppThread.Close();
            Assert.Equal(0, capture.Count("SplashWindow:"));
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
        start.ArgumentList.Add(typeof(SplashWindowMainWindowTests).Assembly.Location);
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
                test(new Application { ShutdownMode = ShutdownMode.OnLastWindowClose });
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

    private static T OnSplash<T>(
        SplashHandle handle,
        Func<SplashWindow, T> read)
        => handle.Dispatcher!.Invoke(() => read(handle.Window!), DispatcherPriority.Background, CancellationToken.None, Timeout);

    private static Color? CardBackground(SplashHandle handle)
        => OnSplash(handle, x => (SplashTestKit.Part<Border>(x.View, "Card").Background as SolidColorBrush)?.Color);

    private static Color ThemeBackground(Application application)
        => ((SolidColorBrush)application.FindResource(SplashTestKit.ThemeBackground)).Color;

    private static Color FluentBackground(Application application)
        => ((SolidColorBrush)application.FindResource("AtcApps.Brushes.Fluent.SolidBackgroundBase")).Color;
}