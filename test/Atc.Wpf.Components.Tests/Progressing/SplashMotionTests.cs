namespace Atc.Wpf.Components.Tests.Progressing;

[Collection(nameof(ProgressListenerTestGroup))]
public sealed class SplashMotionTests(ProgressListenerThread ui)
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    [Fact]
    public void Motion_is_off_on_the_apps_UI_thread()
        => ui.Run(() =>
        {
            using var animations = AnimationsAllowed(allowed: true);
            var splash = SplashTestKit.ShowOffScreen(new SplashOptions { FadeInDuration = TimeSpan.FromSeconds(1), AnimatePicture = true });

            try
            {
                Assert.False(splash.View.IsMotionEnabled);
                Assert.Equal(1d, splash.Opacity);
            }
            finally
            {
                SplashTestKit.CloseNow(splash);
            }
        });

    [Fact]
    public async Task Motion_is_off_when_Windows_shows_no_animations()
    {
        using var animations = AnimationsAllowed(allowed: false);
        var handle = ui.Run(() => Show(new SplashOptions { FadeInDuration = TimeSpan.FromSeconds(1) }));

        try
        {
            Assert.False(OnSplash(handle, x => x.View.IsMotionEnabled));
            Assert.Equal(1d, OnSplash(handle, x => x.Opacity));
        }
        finally
        {
            await CloseAndWait(handle);
        }
    }

    [Fact]
    public async Task On_its_own_thread_it_fades_in()
    {
        using var animations = AnimationsAllowed(allowed: true);
        var handle = ui.Run(() => Show(new SplashOptions { FadeInDuration = TimeSpan.FromMilliseconds(500) }));

        try
        {
            Assert.True(OnSplash(handle, x => x.View.IsMotionEnabled));

            var seen = Watch(handle, x => x.Opacity, until: x => Near(x, 1));
            Assert.Contains(seen, x => x < 0.99);
        }
        finally
        {
            await CloseAndWait(handle);
        }
    }

    [Fact]
    public async Task The_bar_glides_on_its_own_thread()
    {
        using var animations = AnimationsAllowed(allowed: true);
        var handle = ui.Run(() => Show());

        try
        {
            SplashProgress.Report("Step 1", 10);
            _ = Watch(handle, x => x.View.Percent, until: x => Near(x, 10));

            SplashProgress.Report("Step 2", 80);
            var seen = Watch(handle, x => x.View.Percent, until: x => Near(x, 80));

            Assert.Contains(seen, x => x is > 10.01 and < 79.99);
        }
        finally
        {
            await CloseAndWait(handle);
        }
    }

    [Fact]
    public async Task A_report_that_goes_back_jumps()
    {
        using var animations = AnimationsAllowed(allowed: true);
        var handle = ui.Run(() => Show());

        try
        {
            SplashProgress.Report("Step 1", 80);
            _ = Watch(handle, x => x.View.Percent, until: x => Near(x, 80));

            SplashProgress.Report("Back again", 30);
            var seen = Watch(handle, x => x.View.Percent, until: x => Near(x, 30));

            Assert.DoesNotContain(seen, x => x is > 30.01 and < 79.99);
        }
        finally
        {
            await CloseAndWait(handle);
        }
    }

    [Fact]
    public async Task Without_SmoothProgress_the_bar_jumps()
    {
        using var animations = AnimationsAllowed(allowed: true);
        var handle = ui.Run(() => Show(new SplashOptions { SmoothProgress = false }));

        try
        {
            SplashProgress.Report("Step 1", 10);
            _ = Watch(handle, x => x.View.Percent, until: x => Near(x, 10));

            SplashProgress.Report("Step 2", 80);
            var seen = Watch(handle, x => x.View.Percent, until: x => Near(x, 80));

            Assert.DoesNotContain(seen, x => x is > 10.01 and < 79.99);
        }
        finally
        {
            await CloseAndWait(handle);
        }
    }

    [Fact]
    public async Task The_picture_drifts_only_with_motion()
    {
        using var animations = AnimationsAllowed(allowed: true);
        var options = ui.Run(() => new SplashOptions { Look = SplashLook.Hero, Picture = Picture(), AnimatePicture = true });

        ui.Run(() =>
        {
            var splash = SplashTestKit.ShowOffScreen(options);

            try
            {
                DispatcherPump.For(TimeSpan.FromMilliseconds(300));
                Assert.Equal(1d, PictureScale(splash));
            }
            finally
            {
                SplashTestKit.CloseNow(splash);
            }
        });

        var handle = ui.Run(() => Show(options));

        try
        {
            Assert.True(SpinWait.SpinUntil(() => OnSplash(handle, PictureScale) > 1.0001, Timeout));
        }
        finally
        {
            await CloseAndWait(handle);
        }
    }

    [Theory]
    [InlineData(SplashLook.Hero, AtcLook.Classic)]
    [InlineData(SplashLook.Card, AtcLook.Fluent)]
    public async Task The_bar_sweeps_while_the_percent_is_unknown_only_with_motion(
        SplashLook look,
        AtcLook atcLook)
    {
        using var animations = AnimationsAllowed(allowed: true);
        var options = new SplashOptions { AppLook = atcLook, Look = look, ShowPercent = false };

        ui.Run(() =>
        {
            using var bindings = BindingTraceCapture.Start();
            var splash = SplashTestKit.ShowOffScreen(options);

            try
            {
                Assert.Equal(Visibility.Collapsed, Highlight(splash).Visibility);
                bindings.ThrowIfAny();
            }
            finally
            {
                SplashTestKit.CloseNow(splash);
            }
        });

        var handle = ui.Run(() => Show(options));

        try
        {
            Assert.True(SpinWait.SpinUntil(() => OnSplash(handle, x => Highlight(x).Visibility) == Visibility.Visible, Timeout));
        }
        finally
        {
            await CloseAndWait(handle);
        }
    }

    [Fact]
    public void MinimumDisplayTime_keeps_it_in_front_until_its_time_is_up_on_the_apps_UI_thread()
        => ui.Run(() =>
        {
            var splash = SplashTestKit.ShowOffScreen(new SplashOptions
            {
                MinimumDisplayTime = TimeSpan.FromMilliseconds(800),
                FadeOutDuration = TimeSpan.Zero,
                Topmost = false,
            });

            try
            {
                splash.Close();

                Assert.True(splash.IsVisible);
                Assert.True(splash.Topmost);
                Assert.True(DispatcherPump.Until(() => !splash.IsVisible, Timeout));
            }
            finally
            {
                SplashTestKit.CloseNow(splash);
            }
        });

    [Fact]
    public async Task MinimumDisplayTime_keeps_it_in_front_until_its_time_is_up_on_its_own_thread()
    {
        var handle = ui.Run(() => Show(new SplashOptions
        {
            MinimumDisplayTime = TimeSpan.FromMilliseconds(800),
            FadeOutDuration = TimeSpan.Zero,
            Topmost = false,
        }));

        try
        {
            handle.Close();

            Assert.True(OnSplash(handle, x => x.IsVisible && x.Topmost));
            await WaitClosed(handle);
        }
        finally
        {
            await CloseAndWait(handle);
        }
    }

    [Fact]
    public async Task MinimumDisplayTime_does_not_hold_a_shutdown()
    {
        SplashHandle? handle = null;
        var appThread = new Thread(() =>
        {
            var dispatcher = Dispatcher.CurrentDispatcher;
            handle = Show(new SplashOptions { MinimumDisplayTime = TimeSpan.FromSeconds(30) });
            handle.Close();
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
    public async Task Dispose_after_Close_lets_the_close_finish_as_asked()
    {
        // The pattern of using var splash = ...; ... splash.Close(); at the end of the start-up.
        var handle = ui.Run(() => Show(new SplashOptions
        {
            MinimumDisplayTime = TimeSpan.FromMilliseconds(800),
            FadeOutDuration = TimeSpan.Zero,
        }));

        handle.Close();
        handle.Dispose();

        await Task.Delay(300, TestContext.Current.CancellationToken);
        Assert.False(handle.IsClosed);

        await WaitClosed(handle);
        Assert.True(handle.IsClosed);
    }

    [Fact]
    public async Task Dispose_without_Close_closes_it_at_once()
    {
        var handle = ui.Run(() => Show(new SplashOptions { MinimumDisplayTime = TimeSpan.FromSeconds(30) }));

        handle.Dispose();

        await WaitClosed(handle);
        Assert.True(handle.IsClosed);
    }

    [Fact]
    public void A_negative_minimum_time_or_fade_in_is_refused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SplashWindow.ShowOnOwnThread(new SplashOptions { MinimumDisplayTime = TimeSpan.FromMilliseconds(-1) }));
        Assert.Throws<ArgumentOutOfRangeException>(() => SplashWindow.ShowOnOwnThread(new SplashOptions { FadeInDuration = TimeSpan.FromMilliseconds(-1) }));
        Assert.Throws<ArgumentOutOfRangeException>(() => SplashWindow.ValidateOptions(new SplashOptions { MinimumDisplayTime = TimeSpan.FromMilliseconds(-1) }));
    }

    private static IDisposable AnimationsAllowed(bool allowed)
    {
        var before = SplashWindow.AnimationsAllowed;
        SplashWindow.AnimationsAllowed = () => allowed;
        return new Restore(() => SplashWindow.AnimationsAllowed = before);
    }

    private static SplashHandle Show(SplashOptions? options = null)
        => SplashWindow.ShowOnOwnThread(
            options ?? new SplashOptions(),
            () => null,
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

    /// <summary>
    /// The values seen on the splash until one meets the condition (or the time is up).
    /// </summary>
    private static List<double> Watch(
        SplashHandle handle,
        Func<SplashWindow, double> read,
        Func<double, bool> until)
    {
        var seen = new List<double>();
        _ = SpinWait.SpinUntil(
            () =>
            {
                var value = OnSplash(handle, read);
                seen.Add(value);
                return until(value);
            },
            Timeout);

        Assert.True(until(seen[^1]), $"The value ended at {seen[^1]}.");
        return seen;
    }

    private static DrawingImage Picture()
    {
        var picture = new DrawingImage(new GeometryDrawing(Brushes.SteelBlue, pen: null, new RectangleGeometry(new Rect(0, 0, 16, 9))));
        picture.Freeze();
        return picture;
    }

    private static double PictureScale(SplashWindow splash)
        => ((ScaleTransform)SplashTestKit.Part<Image>(splash.View, "PictureImage").RenderTransform).ScaleX;

    private static Border Highlight(SplashWindow splash)
    {
        var bar = SplashTestKit.Part<ProgressBar>(splash.View, "ProgressBar");
        _ = bar.ApplyTemplate();
        return (Border)bar.Template.FindName("Highlight", bar);
    }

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

    private sealed class Restore(Action restore) : IDisposable
    {
        public void Dispose()
            => restore();
    }
}