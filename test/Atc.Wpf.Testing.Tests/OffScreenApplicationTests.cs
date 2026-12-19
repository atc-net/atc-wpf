namespace Atc.Wpf.Testing.Tests;

/// <summary>
/// An app's own window, built with what is in <see cref="Application.Resources"/>, on the one thread that holds the
/// process's <see cref="Application"/>: each check that makes it runs in a process of its own.
/// </summary>
public sealed class OffScreenApplicationTests
{
    private const string ThemeBackgroundKey = "AtcApps.Brushes.ThemeBackground";

    [Fact]
    public Task An_apps_own_window_is_built_with_the_applications_resources_off_screen()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_an_apps_own_window_is_built_with_the_applications_resources_off_screen));

    [Fact]
    public Task Failures_come_back_to_the_test_and_tests_take_turns()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_failures_come_back_to_the_test_and_tests_take_turns));

    [Fact]
    public Task An_Application_made_on_another_thread_is_named()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_an_Application_made_on_another_thread_is_named));

    [Fact]
    public Task A_test_that_shut_the_application_down_is_named_to_the_next()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_a_test_that_shut_the_application_down_is_named_to_the_next));

    [Fact]
    public Task A_hosted_window_is_never_the_main_window()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_a_hosted_window_is_never_the_main_window));

    [Fact]
    public Task A_tests_culture_and_the_work_it_left_stay_with_that_test()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_a_tests_culture_and_the_work_it_left_stay_with_that_test));

    [Fact]
    public Task Work_that_never_lets_the_queue_empty_ends_the_wait_and_keeps_the_culture()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_work_that_never_lets_the_queue_empty_ends_the_wait_and_keeps_the_culture));

    [Fact]
    public Task A_body_that_never_ends_is_named_and_every_later_test_fails_at_once()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_a_body_that_never_ends_is_named_and_every_later_test_fails_at_once));

    [Fact]
    public Task Work_a_body_left_that_never_ends_is_named_and_every_later_test_fails_at_once()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_work_a_body_left_that_never_ends_is_named_and_every_later_test_fails_at_once));

    [Fact]
    public void ShowWindow_off_the_applications_thread_is_refused()
    {
        var refused = StaRunner.Run(() => Record.Exception(() => OffScreenHost.ShowWindow(() => new Window())));

        Assert.IsType<InvalidOperationException>(refused);
        Assert.Contains("OffScreenApplication.Run", refused.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Inside_an_apps_own_window_is_built_with_the_applications_resources_off_screen()
    {
        ProcessOfItsOwn.SkipUnlessInside();
        OffScreenApplication.Configure(CreateApplication);

        var first = OffScreenApplication.Run(() =>
        {
            using var host = OffScreenHost.ShowWindow(CreateWindow);
            var list = host.Find<ListBox>("List");
            return (
                host.Window.IsLoaded,
                HasTemplate: list.Template is not null,
                HasItems: list.ItemContainerGenerator.ContainerFromIndex(1) is not null,
                Background: ((SolidColorBrush)host.Window.Background).Color,
                host.Window.Left,
                ThemeBackground: ((SolidColorBrush)host.Window.FindResource(ThemeBackgroundKey)).Color);
        });

        // A second window once the first is closed, in the dark theme: the thread lives on, the theme is swapped.
        var second = OffScreenApplication.Run(() =>
        {
            var dictionaries = Application.Current.Resources.MergedDictionaries.Count;
            using var host = OffScreenHost.ShowWindow(CreateWindow, new OffScreenHostOptions { ThemeBaseColor = "Dark" });
            return (
                host.Window.IsLoaded,
                ThemeBackground: ((SolidColorBrush)host.Window.FindResource(ThemeBackgroundKey)).Color,
                SameDictionaries: Application.Current.Resources.MergedDictionaries.Count == dictionaries);
        });

        // A view shown the usual way on another thread beside it keeps its own window's theme.
        var beside = StaRunner.Run(() =>
        {
            var list = new ListBox { ItemsSource = new[] { "a", "b" } };
            using var host = OffScreenHost.Show(list, new OffScreenHostOptions { ThemeBaseColor = "Dark" });
            return (host.Window.IsLoaded, HasTemplate: list.Template is not null, Background: ((SolidColorBrush)host.Window.Background).Color);
        });

        // Without Atc's styles on its window, a view's list takes its style from the application's theme.
        var plain = StaRunner.Run(() =>
        {
            var list = new ListBox { ItemsSource = new[] { "a", "b" } };
            using var host = OffScreenHost.Show(list, new OffScreenHostOptions { IncludeAtcStyles = false });
            return (host.Window.IsLoaded, HasTemplate: list.Template is not null, HasItems: list.ItemContainerGenerator.ContainerFromIndex(1) is not null);
        });

        Assert.True(first.IsLoaded);
        Assert.True(first.HasTemplate);
        Assert.True(first.HasItems);
        Assert.Equal(Colors.Orange, first.Background);
        Assert.True(first.Left <= -10000, $"The window is at {first.Left}");
        Assert.True(Brightness(first.ThemeBackground) > 0.5);
        Assert.True(second.IsLoaded);
        Assert.True(Brightness(second.ThemeBackground) < 0.5);
        Assert.True(second.SameDictionaries);
        Assert.True(beside.IsLoaded);
        Assert.True(beside.HasTemplate);
        Assert.True(Brightness(beside.Background) < 0.5);
        Assert.True(plain.IsLoaded);
        Assert.True(plain.HasTemplate);
        Assert.True(plain.HasItems);
    }

    [Fact]
    public void Inside_failures_come_back_to_the_test_and_tests_take_turns()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        var failure = Assert.Throws<FormatException>(() => OffScreenApplication.Run(() => throw new FormatException("In the body")));
        Assert.Contains(nameof(Inside_failures_come_back_to_the_test_and_tests_take_turns), failure.StackTrace, StringComparison.Ordinal);

        // Work the body posted that fails later fails the body's run, not the test run.
        var posted = Assert.Throws<InvalidOperationException>(() => OffScreenApplication.Run(() =>
        {
            _ = Dispatcher.CurrentDispatcher.BeginInvoke(() => throw new InvalidOperationException("Posted"));
            DispatcherPump.Idle();
        }));
        Assert.Equal("Posted", posted.Message);
        Assert.Equal(2, OffScreenApplication.Run(() => 1 + 1));

        var inside = 0;
        var most = 0;

        void TakeATurn()
            => OffScreenApplication.Run(() =>
            {
                var now = Interlocked.Increment(ref inside);
                most = System.Math.Max(most, now);
                DispatcherPump.For(TimeSpan.FromMilliseconds(150));
                Interlocked.Decrement(ref inside);
            });

        // A view test on a thread of its own takes turns with them too.
        void TakeAViewTurn()
            => StaRunner.Run(() =>
            {
                var now = Interlocked.Increment(ref inside);
                most = System.Math.Max(most, now);
                DispatcherPump.For(TimeSpan.FromMilliseconds(150));
                Interlocked.Decrement(ref inside);
            });

        var threads = Enumerable.Range(0, 3).Select(_ => new Thread(TakeATurn))
            .Concat(Enumerable.Range(0, 2).Select(_ => new Thread(TakeAViewTurn)))
            .ToList();
        threads.ForEach(x => x.Start());
        threads.ForEach(x => x.Join());

        Assert.Equal(1, most);

        // A view test started from inside an application test shares its turn instead of waiting for it.
        Assert.Equal(3, OffScreenApplication.Run(() => StaRunner.Run(() => 3)));
        Assert.Throws<InvalidOperationException>(() => OffScreenApplication.Configure(() => new Application()));
    }

    [Fact]
    public void Inside_a_tests_culture_and_the_work_it_left_stay_with_that_test()
    {
        ProcessOfItsOwn.SkipUnlessInside();
        var before = OffScreenApplication.Run(() => (CultureInfo.CurrentCulture.Name, CultureInfo.CurrentUICulture.Name));

        // A window shown in German: the culture is the test's own, also when its host is left open.
        var during = OffScreenApplication.Run(() =>
        {
            _ = OffScreenHost.ShowWindow(
                () => new Window { Width = 200, Height = 100 },
                new OffScreenHostOptions { Culture = new CultureInfo("de-DE"), UiCulture = new CultureInfo("de-DE") });
            return CultureInfo.CurrentCulture.Name;
        });
        var after = OffScreenApplication.Run(() => (CultureInfo.CurrentCulture.Name, CultureInfo.CurrentUICulture.Name));

        // Work a test left queued that fails, without waiting for it, fails that test and not the next.
        var left = Assert.Throws<InvalidOperationException>(() => OffScreenApplication.Run(() =>
        {
            _ = Dispatcher.CurrentDispatcher.BeginInvoke(
                new Action(() => throw new InvalidOperationException("Left behind")),
                DispatcherPriority.Background);
        }));
        var next = Record.Exception(() => OffScreenApplication.Run(() => DispatcherPump.Idle()));
        var nextAgain = Record.Exception(() => OffScreenApplication.Run(() => DispatcherPump.Idle()));

        Assert.Equal("de-DE", during);
        Assert.Equal(before, after);
        Assert.Equal("Left behind", left.Message);
        Assert.Null(next);
        Assert.Null(nextAgain);
    }

    [Fact]
    public void Inside_work_that_never_lets_the_queue_empty_ends_the_wait_and_keeps_the_culture()
    {
        ProcessOfItsOwn.SkipUnlessInside();
        var before = OffScreenApplication.Run(() => CultureInfo.CurrentCulture.Name);
        var running = true;

        // Work that queues itself again at a priority above the wait's, as an endless animation does.
        void Again()
        {
            if (running)
            {
                _ = Dispatcher.CurrentDispatcher.BeginInvoke(new Action(Again), DispatcherPriority.Normal);
            }
        }

        var endless = Record.Exception(() => OffScreenApplication.Run(() =>
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("de-DE");
            Again();
        }));
        var after = OffScreenApplication.Run(() =>
        {
            running = false;
            return CultureInfo.CurrentCulture.Name;
        });

        Assert.Null(endless);
        Assert.Equal(before, after);
    }

    /// <summary>
    /// The application's thread is one for the whole run and can't be left behind: a body that hangs on it fails by its
    /// own name after the body time limit, the turn goes back so the view tests go on, and every later application test
    /// (one that waited for its turn meanwhile, one that comes later) fails at once and names the body that hangs.
    /// </summary>
    [Fact]
    public void Inside_a_body_that_never_ends_is_named_and_every_later_test_fails_at_once()
    {
        ProcessOfItsOwn.SkipUnlessInside();
        StaRunner.BodyTimeLimit = TimeSpan.FromSeconds(1);
        using var entered = new ManualResetEventSlim();
        using var never = new ManualResetEventSlim();
        Exception? waiting = null;
        Dispatcher? applicationDispatcher = null;

        void HangInTheApplication()
            => OffScreenApplication.Run(() =>
            {
                applicationDispatcher = Dispatcher.CurrentDispatcher;
                entered.Set();
                never.Wait(TimeSpan.FromSeconds(30));
            });

        void WaitForTheTurn()
        {
            entered.Wait(TimeSpan.FromSeconds(30));
            waiting = Record.Exception(() => OffScreenApplication.Run(() => 1));
        }

        var waiter = new Thread(WaitForTheTurn);
        waiter.Start();
        var stuck = Record.Exception(HangInTheApplication);
        var joined = waiter.Join(TimeSpan.FromSeconds(30));
        var viewTest = StaRunner.Run(() => 42);
        var stopwatch = Stopwatch.StartNew();
        var later = Record.Exception(() => OffScreenApplication.Run(() => 2));
        var laterTook = stopwatch.Elapsed;

        // Once the body lets go, the application's dispatcher shuts down: the work queued behind it never runs.
        never.Set();
        var shutDown = SpinWait.SpinUntil(() => applicationDispatcher!.HasShutdownFinished, TimeSpan.FromSeconds(10));

        var timeout = Assert.IsType<TimeoutException>(stuck);
        Assert.Contains(nameof(HangInTheApplication), timeout.Message, StringComparison.Ordinal);
        Assert.Contains(nameof(StaRunner.BodyTimeLimit), timeout.Message, StringComparison.Ordinal);
        Assert.True(joined);
        var refusedWhileWaiting = Assert.IsType<InvalidOperationException>(waiting);
        Assert.Contains(nameof(HangInTheApplication), refusedWhileWaiting.Message, StringComparison.Ordinal);
        Assert.Equal(42, viewTest);
        var refused = Assert.IsType<InvalidOperationException>(later);
        Assert.Contains(nameof(HangInTheApplication), refused.Message, StringComparison.Ordinal);
        Assert.Contains("stuck", refused.Message, StringComparison.Ordinal);
        Assert.True(laterTook < TimeSpan.FromSeconds(5), $"The later test waited {laterTook}");
        Assert.True(shutDown);
    }

    /// <summary>
    /// Work a body left queued that hangs holds the application's thread too: the body's run fails by the body's name
    /// once the limit has passed, instead of every later test waiting for good.
    /// </summary>
    [Fact]
    public void Inside_work_a_body_left_that_never_ends_is_named_and_every_later_test_fails_at_once()
    {
        ProcessOfItsOwn.SkipUnlessInside();
        StaRunner.BodyTimeLimit = TimeSpan.FromSeconds(1);
        using var never = new ManualResetEventSlim();

        void LeaveWorkThatHangs()
            => OffScreenApplication.Run(() =>
            {
                _ = Dispatcher.CurrentDispatcher.BeginInvoke(
                    new Action(() => never.Wait(TimeSpan.FromSeconds(30))),
                    DispatcherPriority.Normal);
            });

        var stuck = Record.Exception(LeaveWorkThatHangs);
        var viewTest = StaRunner.Run(() => 42);
        var later = Record.Exception(() => OffScreenApplication.Run(() => 2));
        never.Set();

        var timeout = Assert.IsType<TimeoutException>(stuck);
        Assert.Contains(nameof(LeaveWorkThatHangs), timeout.Message, StringComparison.Ordinal);
        Assert.Equal(42, viewTest);
        var refused = Assert.IsType<InvalidOperationException>(later);
        Assert.Contains(nameof(LeaveWorkThatHangs), refused.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Inside_an_Application_made_on_another_thread_is_named()
    {
        ProcessOfItsOwn.SkipUnlessInside();
        StaRunner.Run(() => _ = new Application());

        var refused = Assert.Throws<InvalidOperationException>(() => OffScreenApplication.Run(() => { }));

        Assert.Contains("already has an Application", refused.Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// A main window whose view model shuts the app down when the window closes, as MainWindowViewModelBase.OnClosing
    /// does: the host closes it at the end of the test, and the process can't make another Application.
    /// </summary>
    [Fact]
    public void Inside_a_test_that_shut_the_application_down_is_named_to_the_next()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        OffScreenApplication.Run(() =>
        {
            using var host = OffScreenHost.ShowWindow(() =>
            {
                var window = new Window();
                window.Closing += (_, _) => Application.Current.Shutdown();
                return window;
            });
        });

        var refused = Assert.Throws<InvalidOperationException>(() => OffScreenApplication.Run(() => { }));

        Assert.Contains("shut the off-screen application down", refused.Message, StringComparison.Ordinal);
        Assert.Contains("OnClosing", refused.Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// WPF makes the first window made on the application's thread its main window, and an app's main window view model
    /// shuts the app down when its main window closes: the kit's own hidden window is the main window instead, so a
    /// test that closes the app's window leaves the application to the next test.
    /// </summary>
    [Fact]
    public void Inside_a_hosted_window_is_never_the_main_window()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        var (isHostedMain, mainIsVisible, mainExists) = OffScreenApplication.Run(() =>
        {
            using var host = OffScreenHost.ShowWindow(() =>
            {
                var window = new Window();
                window.Closing += (_, _) =>
                {
                    if (ReferenceEquals(Application.Current.MainWindow, window))
                    {
                        Application.Current.Shutdown();
                    }
                };
                return window;
            });

            return (
                ReferenceEquals(Application.Current.MainWindow, host.Window),
                Application.Current.MainWindow?.IsVisible,
                Application.Current.MainWindow is not null);
        });

        var next = OffScreenApplication.Run(() => Application.Current.MainWindow is { IsVisible: false });

        Assert.False(isHostedMain);
        Assert.True(mainExists);
        Assert.False(mainIsVisible);
        Assert.True(next);
    }

    private static Application CreateApplication()
    {
        var application = new Application();
        application.Resources["AppBrush"] = new SolidColorBrush(Colors.Orange);
        application.Resources["AppItems"] = new[] { "a", "b" };
        return application;
    }

    /// <summary>
    /// The app's window, as XAML that needs the application's resources while it is built.
    /// </summary>
    private static Window CreateWindow()
        => (Window)XamlReader.Parse(
            """
            <Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                    Title="App" Width="300" Height="200" WindowStartupLocation="CenterScreen"
                    Background="{StaticResource AppBrush}">
                <ListBox x:Name="List" ItemsSource="{StaticResource AppItems}">
                    <ListBox.Style>
                        <Style TargetType="ListBox" BasedOn="{StaticResource {x:Type ListBox}}" />
                    </ListBox.Style>
                </ListBox>
            </Window>
            """);

    private static double Brightness(Color color)
        => ((0.299 * color.R) + (0.587 * color.G) + (0.114 * color.B)) / 255;
}