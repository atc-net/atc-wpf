namespace Atc.Wpf.Components.Tests.Progressing;

[Collection(nameof(ProgressListenerTestGroup))]
public sealed class SplashWindowTests(ProgressListenerThread ui)
{
    private const string ThemeBackground = "AtcApps.Brushes.ThemeBackground";

    [Fact]
    public void The_message_and_the_bar_show_what_SplashProgress_reports()
        => ui.Run(() =>
        {
            var splash = ShowOffScreen(new SplashOptions());

            try
            {
                SplashProgress.Report("Loading settings", 10);

                Assert.Equal("Loading settings", Part<TextBlock>(splash, "MessageText").Text);
                Assert.Equal(10, Part<ProgressBar>(splash, "ProgressBar").Value);
                Assert.False(Part<ProgressBar>(splash, "ProgressBar").IsIndeterminate);

                SplashProgress.Report("Connecting");

                Assert.Equal("Connecting", Part<TextBlock>(splash, "MessageText").Text);
                Assert.Equal(10, Part<ProgressBar>(splash, "ProgressBar").Value);
            }
            finally
            {
                CloseNow(splash);
            }
        });

    [Fact]
    public void A_report_from_another_thread_reaches_the_splash_on_its_UI_thread()
    {
        SplashWindow? splash = null;
        ui.Run(() => splash = ShowOffScreen(new SplashOptions()));

        try
        {
            SplashProgress.Report("From a worker", 40);

            ui.Run(() =>
            {
                Assert.Equal("From a worker", Part<TextBlock>(splash!, "MessageText").Text);
                Assert.Equal(40, Part<ProgressBar>(splash, "ProgressBar").Value);
            });
        }
        finally
        {
            ui.Run(() => CloseNow(splash!));
        }
    }

    [Fact]
    public void Without_ShowPercent_the_bar_moves_and_does_not_show_the_percent()
        => ui.Run(() =>
        {
            SplashProgress.Report("Start", 0);
            var splash = ShowOffScreen(new SplashOptions { ShowPercent = false });

            try
            {
                SplashProgress.Report("Halfway", 50);

                Assert.True(Part<ProgressBar>(splash, "ProgressBar").IsIndeterminate);
                Assert.Equal(0, Part<ProgressBar>(splash, "ProgressBar").Value);
                Assert.Equal("Halfway", Part<TextBlock>(splash, "MessageText").Text);
            }
            finally
            {
                CloseNow(splash);
            }
        });

    [Fact]
    public void The_title_version_logo_size_and_topmost_are_shown_as_given()
        => ui.Run(() =>
        {
            var logo = new DrawingImage(new GeometryDrawing(Brushes.Red, pen: null, new RectangleGeometry(new Rect(0, 0, 10, 10))));
            var splash = new SplashWindow(new SplashOptions
            {
                Title = "My app",
                Version = new Version(1, 8, 0, 0),
                Logo = logo,
                Width = 500,
                Height = 260,
                Topmost = true,
            });

            Assert.Equal("My app", splash.Title);
            Assert.Equal("My app", Part<TextBlock>(splash, "TitleText").Text);
            Assert.Equal("My app", System.Windows.Automation.AutomationProperties.GetName(splash));
            Assert.Equal("SplashWindow", System.Windows.Automation.AutomationProperties.GetAutomationId(splash));
            Assert.Equal($"{Atc.Wpf.Resources.Word.Version} 1.8.0", Part<TextBlock>(splash, "VersionText").Text);
            Assert.Equal(Visibility.Visible, Part<TextBlock>(splash, "VersionText").Visibility);
            Assert.Same(logo, Part<Image>(splash, "LogoImage").Source);
            Assert.Equal(Visibility.Visible, Part<Image>(splash, "LogoImage").Visibility);
            Assert.Equal(500, splash.View.Width);
            Assert.Equal(260, splash.View.Height);
            Assert.True(splash.Topmost);
            Assert.False(splash.ShowInTaskbar);
            Assert.Null(splash.Owner);
            CloseNow(splash);

            Assert.EndsWith(" 1.8.0.3", VersionLine(new SplashOptions { Version = new Version(1, 8, 0, 3) }), StringComparison.Ordinal);
            Assert.EndsWith(" 2.1", VersionLine(new SplashOptions { Version = new Version(2, 1) }), StringComparison.Ordinal);
            Assert.Equal("1.8.0-beta.2", VersionLine(new SplashOptions { Version = new Version(1, 8), VersionText = "1.8.0-beta.2" }));

            var plain = new SplashWindow(new SplashOptions { Title = "Plain" });
            Assert.Equal(Visibility.Collapsed, Part<TextBlock>(plain, "VersionText").Visibility);
            Assert.Equal(Visibility.Collapsed, Part<Image>(plain, "LogoImage").Visibility);
            Assert.False(plain.Topmost);
            CloseNow(plain);
        });

    [Fact]
    public void The_card_uses_the_theme_brushes_and_follows_a_theme_change()
        => ui.Run(() =>
        {
            var light = LoadTheme("Light.Blue");
            var dark = LoadTheme("Dark.Blue");
            var splash = ShowOffScreen(new SplashOptions());

            try
            {
                splash.Resources.MergedDictionaries.Add(light);

                Assert.Same(light[ThemeBackground], Part<Border>(splash, "Card").Background);
                Assert.Same(light["AtcApps.Brushes.AccentBase"], Part<TextBlock>(splash, "TitleText").Foreground);
                Assert.Same(light["AtcApps.Brushes.AccentBase"], Part<ProgressBar>(splash, "ProgressBar").Foreground);

                splash.Resources.MergedDictionaries.Remove(light);
                splash.Resources.MergedDictionaries.Add(dark);

                Assert.Same(dark[ThemeBackground], Part<Border>(splash, "Card").Background);
                Assert.NotEqual(
                    ((SolidColorBrush)light[ThemeBackground]).Color,
                    ((SolidColorBrush)Part<Border>(splash, "Card").Background).Color);
            }
            finally
            {
                CloseNow(splash);
            }
        });

    [Fact]
    public void Without_the_Atc_theme_the_card_is_still_opaque()
        => ui.Run(() =>
        {
            var splash = ShowOffScreen(new SplashOptions());

            try
            {
                Assert.Null(splash.TryFindResource(ThemeBackground));
                Assert.Null(Part<Border>(splash, "Card").Background);

                var fallback = Assert.IsType<SolidColorBrush>(Part<Border>(splash, "FallbackCard").Background, exactMatch: false);
                Assert.Equal(255, fallback.Color.A);
            }
            finally
            {
                CloseNow(splash);
            }
        });

    [Fact]
    public void Without_a_fade_Close_closes_at_once()
        => ui.Run(() =>
        {
            var splash = ShowOffScreen(new SplashOptions { FadeOutDuration = TimeSpan.Zero });
            var closed = 0;
            splash.Closed += (_, _) => closed++;

            splash.Close();

            Assert.Equal(1, closed);
            Assert.False(splash.IsVisible);
        });

    [Fact]
    public void A_splash_that_was_never_shown_closes_at_once()
        => ui.Run(() =>
        {
            var splash = new SplashWindow(new SplashOptions());
            var closed = 0;
            splash.Closed += (_, _) => closed++;

            splash.Close();

            Assert.Equal(1, closed);
        });

    [Fact]
    public void Close_fades_out_first_and_closes_once()
    {
        if (!SystemParameters.ClientAreaAnimation)
        {
            Assert.Skip("Windows is set to show no animations, so the splash closes without a fade.");
        }

        ui.Run(() =>
        {
            var splash = ShowOffScreen(new SplashOptions { FadeOutDuration = TimeSpan.FromMilliseconds(100) });
            var closed = 0;
            splash.Closed += (_, _) => closed++;

            splash.Close();

            Assert.True(splash.IsVisible);
            Assert.Equal(0, closed);

            // A second close while it fades changes nothing.
            splash.Close();
            DispatcherPump.Until(() => closed > 0, TimeSpan.FromSeconds(5));
            DispatcherPump.Until(() => false, TimeSpan.FromMilliseconds(150));

            Assert.Equal(1, closed);
            Assert.False(splash.IsVisible);
        });
    }

    [Fact]
    public void Hidden_and_shown_again_it_shows_the_last_report()
        => ui.Run(() =>
        {
            var splash = ShowOffScreen(new SplashOptions());

            try
            {
                SplashProgress.Report("Step 3", 30);
                splash.Hide();

                SplashProgress.Report("Step 4 while a set-up dialog was open", 40);
                splash.Show();

                Assert.True(splash.IsVisible);
                Assert.Equal("Step 4 while a set-up dialog was open", Part<TextBlock>(splash, "MessageText").Text);
                Assert.Equal(40, Part<ProgressBar>(splash, "ProgressBar").Value);
            }
            finally
            {
                CloseNow(splash);
            }
        });

    [Fact]
    public void A_size_that_is_not_positive_or_a_negative_fade_is_refused()
        => ui.Run(() =>
        {
            Assert.Throws<ArgumentNullException>(() => new SplashWindow(null!));
            Assert.Throws<ArgumentOutOfRangeException>(() => new SplashWindow(new SplashOptions { Width = 0 }));
            Assert.Throws<ArgumentOutOfRangeException>(() => new SplashWindow(new SplashOptions { Height = double.NegativeInfinity }));
            Assert.Throws<ArgumentOutOfRangeException>(() => new SplashWindow(new SplashOptions { Width = double.PositiveInfinity }));
            Assert.Throws<ArgumentOutOfRangeException>(() => new SplashWindow(new SplashOptions { FadeOutDuration = TimeSpan.FromMilliseconds(-1) }));
        });

    private static T Part<T>(
        SplashWindow splash,
        string name)
        where T : class
        => SplashTestKit.Part<T>(splash.View, name);

    private static string? VersionLine(SplashOptions options)
    {
        var splash = new SplashWindow(options);
        var text = Part<TextBlock>(splash, "VersionText").Text;
        CloseNow(splash);
        return text;
    }

    private static SplashWindow ShowOffScreen(SplashOptions options)
    {
        var splash = new SplashWindow(options)
        {
            WindowStartupLocation = WindowStartupLocation.Manual,
            Left = -20000,
            Top = -20000,
            ShowActivated = false,
        };

        splash.Show();
        return splash;
    }

    /// <summary>
    /// A hidden splash closes without a fade.
    /// </summary>
    private static void CloseNow(SplashWindow splash)
    {
        splash.Hide();
        splash.Close();
    }

    private static ResourceDictionary LoadTheme(string theme)
    {
        // The theme dictionary uses the StaticResource markup type from Atc.Wpf, and pack://application
        // URIs need the Application type initialized (not an instance).
        _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);

        var resources = new ResourceDictionary();
        resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("pack://application:,,,/Atc.Wpf.Theming;component/Styles/Bootstrap.xaml", UriKind.Absolute) });
        resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri($"pack://application:,,,/Atc.Wpf.Theming;component/Styles/Themes/{theme}.xaml", UriKind.Absolute) });
        return resources;
    }
}