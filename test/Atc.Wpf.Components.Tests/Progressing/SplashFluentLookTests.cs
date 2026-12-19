namespace Atc.Wpf.Components.Tests.Progressing;

/// <summary>
/// A splash shown by an app in the Fluent look has the Fluent looks of Atc.Wpf.Components (Styles/Fluent/SplashView.xaml):
/// on the app's thread, and on a thread of its own, where it loads the Fluent pieces it needs itself.
/// </summary>
[Collection(nameof(ProgressListenerTestGroup))]
public sealed class SplashFluentLookTests(ProgressListenerThread ui)
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    [Theory]
    [InlineData(SplashLook.Card)]
    [InlineData(SplashLook.Side)]
    [InlineData(SplashLook.Minimal)]
    public void A_splash_of_a_fluent_app_has_the_fluent_look(SplashLook look)
        => ui.Run(() =>
        {
            var splash = SplashTestKit.ShowOffScreen(new SplashOptions { Look = look, AppLook = AtcLook.Fluent, Title = "My app" });

            try
            {
                Assert.Equal(3, SplashTestKit.Part<ProgressBar>(splash.View, "ProgressBar").ActualHeight);
            }
            finally
            {
                SplashTestKit.CloseNow(splash);
            }
        });

    [Fact]
    public void A_splash_of_a_classic_app_keeps_the_classic_look()
        => ui.Run(() =>
        {
            var splash = SplashTestKit.ShowOffScreen(new SplashOptions { AppLook = AtcLook.Classic, Title = "My app" });

            try
            {
                Assert.Equal(6, SplashTestKit.Part<ProgressBar>(splash.View, "ProgressBar").ActualHeight);
            }
            finally
            {
                SplashTestKit.CloseNow(splash);
            }
        });

    [Fact]
    public void The_hero_look_of_a_fluent_app_is_the_hero_look()
        => ui.Run(() =>
        {
            var splash = SplashTestKit.ShowOffScreen(new SplashOptions { Look = SplashLook.Hero, AppLook = AtcLook.Fluent, Title = "My app" });

            try
            {
                Assert.NotNull(SplashTestKit.Part<Grid>(splash.View, "HeroRoot"));
            }
            finally
            {
                SplashTestKit.CloseNow(splash);
            }
        });

    [Fact]
    public void A_look_of_the_app_s_own_wins_over_the_fluent_look()
        => ui.Run(() =>
        {
            var look = SplashTestKit.WriteLook(SplashTestKit.LookDictionary(
                """
                <Style TargetType="{x:Type progressing:SplashView}">
                    <Setter Property="Template">
                        <Setter.Value>
                            <ControlTemplate TargetType="{x:Type progressing:SplashView}">
                                <Border x:Name="OwnRoot" Width="200" Height="100" Background="White" />
                            </ControlTemplate>
                        </Setter.Value>
                    </Setter>
                </Style>
                """));

            try
            {
                var splash = SplashTestKit.ShowOffScreen(new SplashOptions { LookSource = look, AppLook = AtcLook.Fluent });

                try
                {
                    Assert.NotNull(SplashTestKit.Part<Border>(splash.View, "OwnRoot"));
                }
                finally
                {
                    SplashTestKit.CloseNow(splash);
                }
            }
            finally
            {
                SplashTestKit.DeleteLook(look);
            }
        });

    [Fact]
    public async Task On_its_own_thread_the_splash_of_a_fluent_app_has_the_fluent_look_and_fonts()
    {
        var theme = ui.Run(() => SplashTestKit.LoadTheme("Light.Blue"));
        var expected = ui.Run(() => ((SolidColorBrush)theme["AtcApps.Brushes.Fluent.SolidBackgroundBase"]).Color);
        var handle = ui.Run(() => Show(new SplashOptions { AppLook = AtcLook.Fluent, Title = "My app" }, () => theme));

        try
        {
            Assert.True(SpinWait.SpinUntil(() => OnSplash(handle, x => (SplashTestKit.Part<Border>(x.View, "Card").Background as SolidColorBrush)?.Color) == expected, Timeout));
            SpinWait.SpinUntil(() => OnSplash(handle, x => System.Math.Abs(SplashTestKit.Part<ProgressBar>(x.View, "ProgressBar").ActualHeight - 3)) < 0.01, Timeout);
            Assert.Equal(3, OnSplash(handle, x => SplashTestKit.Part<ProgressBar>(x.View, "ProgressBar").ActualHeight), 2);
            Assert.Equal(new CornerRadius(8), OnSplash(handle, x => SplashTestKit.Part<Border>(x.View, "Card").CornerRadius));
            Assert.Contains("Segoe UI Variable", OnSplash(handle, x => x.View.FontFamily.Source), StringComparison.Ordinal);
        }
        finally
        {
            handle.Dispose();
            await handle.Closed.WaitAsync(Timeout, TestContext.Current.CancellationToken);
        }
    }

    [Fact]
    public async Task On_its_own_thread_the_splash_of_a_classic_app_keeps_the_classic_bar()
    {
        var handle = ui.Run(() => Show(new SplashOptions { AppLook = AtcLook.Classic, Title = "My app" }, () => null));

        try
        {
            SpinWait.SpinUntil(() => OnSplash(handle, x => System.Math.Abs(SplashTestKit.Part<ProgressBar>(x.View, "ProgressBar").ActualHeight - 6)) < 0.01, Timeout);
            Assert.Equal(6, OnSplash(handle, x => SplashTestKit.Part<ProgressBar>(x.View, "ProgressBar").ActualHeight), 2);
            Assert.DoesNotContain("Segoe UI Variable", OnSplash(handle, x => x.View.FontFamily.Source), StringComparison.Ordinal);
        }
        finally
        {
            handle.Dispose();
            await handle.Closed.WaitAsync(Timeout, TestContext.Current.CancellationToken);
        }
    }

    private static SplashHandle Show(
        SplashOptions options,
        Func<ResourceDictionary?> themeSource)
        => SplashWindow.ShowOnOwnThread(
            options,
            themeSource,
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
}