namespace Atc.Wpf.Components.Tests.Progressing;

[Collection(nameof(ProgressListenerTestGroup))]
public sealed class SplashOwnThreadTests(ProgressListenerThread ui)
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    [Fact]
    public async Task It_runs_on_a_thread_of_its_own()
    {
        var handle = ui.Run(() => Show());

        try
        {
            var thread = handle.Dispatcher!.Thread;
            Assert.NotEqual(ui.Dispatcher.Thread, thread);
            Assert.True(thread.IsBackground);
            Assert.Equal(ApartmentState.STA, thread.GetApartmentState());
            Assert.True(OnSplash(handle, x => x.IsVisible));
        }
        finally
        {
            await CloseAndWait(handle);
        }
    }

    [Fact]
    public async Task A_report_reaches_it_while_the_reporting_thread_is_blocked()
    {
        var handle = ui.Run(() => Show());

        try
        {
            ui.Run(() =>
            {
                SplashProgress.Report("Building the main window", 55);

                // The UI thread is busy from here on: the splash must get the report without it.
                Assert.True(SpinWait.SpinUntil(() => OnSplash(handle, x => x.View.Message) == "Building the main window", Timeout));
                Assert.True(SpinWait.SpinUntil(() => Near(OnSplash(handle, x => x.View.Percent), 55), Timeout));
            });
        }
        finally
        {
            await CloseAndWait(handle);
        }
    }

    [Fact]
    public async Task Reports_from_a_worker_and_direct_listener_writes_arrive_once_and_in_order()
    {
        ui.Run(() => SplashProgress.Report("Start", 0));
        var handle = ui.Run(() => Show());
        var seen = new ConcurrentQueue<string>();

        try
        {
            Assert.True(SpinWait.SpinUntil(() => OnSplash(handle, x => x.View.Message) == "Start", Timeout));
            _ = OnSplash(handle, x =>
            {
                System.ComponentModel.DependencyPropertyDescriptor
                    .FromProperty(SplashView.MessageProperty, typeof(SplashView))
                    .AddValueChanged(x.View, (_, _) => seen.Enqueue(x.View.Message ?? string.Empty));
                return true;
            });

            SplashProgress.Report("A", 10);
            SplashProgress.Report("B", 20);
            ui.Run(() => MessageListener.Instance.Message = "C");
            SplashProgress.Report("D", 40);

            // A report of the text the listener already holds changes nothing there; the same text written again
            // later is still a change of its own.
            ui.Run(() => MessageListener.Instance.Message = "E");
            SplashProgress.Report("E");
            ui.Run(() => MessageListener.Instance.Message = "F");
            ui.Run(() => MessageListener.Instance.Message = "E");

            Assert.True(SpinWait.SpinUntil(() => seen.Count >= 7, Timeout));

            // Let the listeners' late writes of the reports come through: they must not show again.
            ui.Run(() => DispatcherPump.Until(() => false, TimeSpan.FromMilliseconds(200)));
            Assert.True(SpinWait.SpinUntil(() => Near(OnSplash(handle, x => x.View.Percent), 40), Timeout));
            Assert.Equal(["A", "B", "C", "D", "E", "F", "E"], seen.ToArray());
        }
        finally
        {
            await CloseAndWait(handle);
        }
    }

    [Fact]
    public async Task A_report_made_before_it_is_shown_is_shown_at_once()
    {
        var handle = ui.Run(() =>
        {
            SplashProgress.Report("Early", 30);
            return Show();
        });

        try
        {
            Assert.True(SpinWait.SpinUntil(() => OnSplash(handle, x => x.View.Message) == "Early", Timeout));
            Assert.Equal(30, OnSplash(handle, x => x.View.Percent));
        }
        finally
        {
            await CloseAndWait(handle);
        }
    }

    [Fact]
    public async Task Close_from_another_thread_ends_its_thread()
    {
        var handle = ui.Run(() => Show());
        var thread = handle.Dispatcher!.Thread;

        await Task.Run(handle.Close, TestContext.Current.CancellationToken);
        await WaitClosed(handle);
        Assert.True(handle.IsClosed);
        Assert.True(thread.Join(Timeout));

        // Nothing happens after it is closed.
        handle.Close();
        handle.Hide();
        handle.Show();
        handle.Dispose();
    }

    [Fact]
    public async Task Close_right_after_it_is_asked_for_does_not_hang()
    {
        var handle = ui.Run(() =>
        {
            var shown = Show();
            shown.Close();
            return shown;
        });

        await WaitClosed(handle);
        Assert.True(handle.IsClosed);
    }

    [Fact]
    public async Task Hidden_and_shown_again_it_shows_the_last_report()
    {
        var handle = ui.Run(() => Show());

        try
        {
            ui.Run(() => SplashProgress.Report("Step 3", 30));
            handle.Hide();
            Assert.True(SpinWait.SpinUntil(() => !OnSplash(handle, x => x.IsVisible), Timeout));

            ui.Run(() => SplashProgress.Report("Step 4 while a set-up dialog was open", 40));
            handle.Show();

            Assert.True(SpinWait.SpinUntil(() => OnSplash(handle, x => x.IsVisible), Timeout));
            Assert.True(SpinWait.SpinUntil(() => OnSplash(handle, x => x.View.Message) == "Step 4 while a set-up dialog was open", Timeout));
            Assert.Equal(40, OnSplash(handle, x => x.View.Percent));
        }
        finally
        {
            await CloseAndWait(handle);
        }
    }

    [Fact]
    public async Task The_app_thread_shutting_down_closes_it_at_once()
    {
        SplashHandle? handle = null;
        var appThread = new Thread(() =>
        {
            var dispatcher = Dispatcher.CurrentDispatcher;
            handle = Show();
            dispatcher.InvokeShutdown();
        });

        appThread.SetApartmentState(ApartmentState.STA);
        appThread.Start();
        Assert.True(appThread.Join(Timeout));

        Assert.NotNull(handle);
        await WaitClosed(handle);
        Assert.True(handle.IsClosed);
    }

    [Fact]
    public async Task Pictures_and_brushes_are_frozen_copies_and_the_apps_are_left_alone()
    {
        SolidColorBrush? brush = null;
        DrawingImage? picture = null;
        var handle = ui.Run(() =>
        {
            brush = new SolidColorBrush(Colors.Teal);
            picture = new DrawingImage(new GeometryDrawing(Brushes.Green, pen: null, new RectangleGeometry(new Rect(0, 0, 16, 9))));
            return Show(new SplashOptions { Look = SplashLook.Hero, Background = brush, Picture = picture });
        });

        try
        {
            ui.Run(() =>
            {
                Assert.False(brush!.IsFrozen);
                Assert.False(picture!.IsFrozen);
            });

            Assert.True(OnSplash(handle, x => x.View.Background is SolidColorBrush { IsFrozen: true } copy && copy.Color == Colors.Teal));
            Assert.True(OnSplash(handle, x => x.View.Picture is { IsFrozen: true }));
        }
        finally
        {
            await CloseAndWait(handle);
        }
    }

    [Fact]
    public async Task A_picture_that_cannot_be_frozen_is_left_out_with_a_warning()
    {
        using var capture = TraceCapture.Start();
        var handle = ui.Run(() =>
        {
            var unfreezable = new DrawingImage(new GeometryDrawing(new VisualBrush(new Border()), pen: null, new RectangleGeometry(new Rect(0, 0, 10, 10))));
            Assert.False(unfreezable.CanFreeze);
            return Show(new SplashOptions { Look = SplashLook.Hero, Picture = unfreezable });
        });

        try
        {
            Assert.True(OnSplash(handle, x => x.View.Picture is null));
            Assert.Equal(1, capture.Count("SplashWindow: the Picture can't be frozen"));
        }
        finally
        {
            await CloseAndWait(handle);
        }
    }

    [Fact]
    public async Task The_app_theme_reaches_the_splash_and_is_followed()
    {
        var first = Color.FromRgb(0x10, 0x20, 0x30);
        var second = Color.FromRgb(0x30, 0x20, 0x10);
        var theme = ui.Run(() => Theme(first));
        var handle = ui.Run(() => Show(themeSource: () => theme));

        try
        {
            Assert.True(SpinWait.SpinUntil(() => CardBackground(handle) == first, Timeout));

            // The bar has Atc's look without the app's styles: its background is the theme's.
            Assert.Equal(first, OnSplash(handle, x => (SplashTestKit.Part<ProgressBar>(x.View, "ProgressBar").Background as SolidColorBrush)?.Color));

            // As the app's ThemeChanged does it: on the app's UI thread.
            ui.Run(() =>
            {
                theme = Theme(second);
                handle.FollowTheme();
            });

            Assert.True(SpinWait.SpinUntil(() => CardBackground(handle) == second, Timeout));
        }
        finally
        {
            await CloseAndWait(handle);
        }
    }

    [Fact]
    public async Task The_app_theme_reaches_a_fluent_splash_and_is_followed()
    {
        const string fluentBackground = "AtcApps.Brushes.Fluent.SolidBackgroundBase";
        var first = Color.FromRgb(0x10, 0x20, 0x30);
        var second = Color.FromRgb(0x30, 0x20, 0x10);
        var theme = ui.Run(() => new ResourceDictionary { [fluentBackground] = new SolidColorBrush(first) });
        var handle = ui.Run(() => Show(new SplashOptions { AppLook = AtcLook.Fluent }, () => theme));

        try
        {
            Assert.True(SpinWait.SpinUntil(() => CardBackground(handle) == first, Timeout));

            ui.Run(() =>
            {
                theme = new ResourceDictionary { [fluentBackground] = new SolidColorBrush(second) };
                handle.FollowTheme();
            });

            Assert.True(SpinWait.SpinUntil(() => CardBackground(handle) == second, Timeout));
        }
        finally
        {
            await CloseAndWait(handle);
        }
    }

    [Fact]
    public async Task A_theme_that_cannot_be_read_leaves_the_looks_own_colours()
    {
        using var capture = TraceCapture.Start();
        var handle = ui.Run(() => Show(themeSource: () => throw new InvalidOperationException("No theme")));

        try
        {
            Assert.True(OnSplash(handle, x => x.IsVisible));
            Assert.Equal(1, capture.Count("SplashWindow: the app's theme can't be read"));
        }
        finally
        {
            await CloseAndWait(handle);
        }
    }

    [Fact]
    public async Task A_splash_that_cannot_start_gives_a_handle_that_does_nothing()
    {
        using var capture = TraceCapture.Start();
        var handle = ui.Run(() => SplashWindow.ShowOnOwnThread(
            new SplashOptions(),
            () => null,
            _ => throw new InvalidOperationException("No splash")));

        await WaitClosed(handle);
        Assert.True(handle.IsClosed);
        handle.Close();
        handle.Hide();
        handle.Show();
        handle.Dispose();
        Assert.Equal(1, capture.Count("SplashWindow: the splash on its own thread could not be shown"));
    }

    [Fact]
    public void The_theme_snapshot_holds_frozen_copies_of_brushes_and_colours()
    {
        var merged = new ResourceDictionary { ["Brush"] = new SolidColorBrush(Colors.Red) };
        var own = new SolidColorBrush(Colors.Blue);
        var theme = new ResourceDictionary { ["Brush"] = own, ["Color"] = Colors.Green, ["Number"] = 5d };
        theme.MergedDictionaries.Add(merged);

        var entries = SplashThemeSnapshot.Take(theme).ToDictionary(x => x.Key, x => x.Value);

        var brush = Assert.IsType<SolidColorBrush>(entries["Brush"]);
        Assert.Equal(Colors.Blue, brush.Color);
        Assert.True(brush.IsFrozen);
        Assert.False(own.IsFrozen);
        Assert.Equal(Colors.Green, entries["Color"]);
        Assert.False(entries.ContainsKey("Number"));
        Assert.Empty(SplashThemeSnapshot.Take(theme: null));
    }

    private static SplashHandle Show(
        SplashOptions? options = null,
        Func<ResourceDictionary?>? themeSource = null)
        => SplashWindow.ShowOnOwnThread(
            options ?? new SplashOptions(),
            themeSource ?? (() => null),
            x => new SplashWindow(x, ownThread: true)
            {
                WindowStartupLocation = WindowStartupLocation.Manual,
                Left = -20000,
                Top = -20000,
                ShowActivated = false,
            });

    private static T OnSplash<T>(
        SplashHandle handle,
        Func<SplashWindow, T> read)
        => handle.Dispatcher!.Invoke(() => read(handle.Window!), DispatcherPriority.Background, CancellationToken.None, Timeout);

    private static Color? CardBackground(SplashHandle handle)
        => OnSplash(handle, x => (SplashTestKit.Part<Border>(x.View, "Card").Background as SolidColorBrush)?.Color);

    private static ResourceDictionary Theme(Color background)
        => new() { [SplashTestKit.ThemeBackground] = new SolidColorBrush(background) };

    private static Task CloseAndWait(SplashHandle handle)
    {
        handle.Dispose();
        return WaitClosed(handle);
    }

    private static Task WaitClosed(SplashHandle handle)
        => handle.Closed.WaitAsync(Timeout, TestContext.Current.CancellationToken);

    private static bool Near(
        double actual,
        double expected)
        => System.Math.Abs(actual - expected) < 0.001;
}