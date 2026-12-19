namespace Atc.Wpf.Components.Tests.Progressing;

[Collection(nameof(ProgressListenerTestGroup))]
public sealed class SplashWindowLookTests(ProgressListenerThread ui)
{
    [Theory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Without_a_size_the_look_gives_it(AtcLook atcLook)
        => ui.Run(() =>
        {
            var splash = SplashTestKit.ShowOffScreen(new SplashOptions { AppLook = atcLook });
            var sized = SplashTestKit.ShowOffScreen(new SplashOptions { AppLook = atcLook, Width = 500, Height = 260 });

            try
            {
                Assert.Equal(450, splash.View.ActualWidth);
                Assert.Equal(240, splash.View.ActualHeight);
                Assert.Equal(500, sized.View.ActualWidth);
                Assert.Equal(260, sized.View.ActualHeight);
            }
            finally
            {
                SplashTestKit.CloseNow(splash);
                SplashTestKit.CloseNow(sized);
            }
        });

    [Theory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Options_reach_the_view_and_win_over_the_look(AtcLook atcLook)
        => ui.Run(() =>
        {
            var picture = new DrawingImage();
            var splash = SplashTestKit.ShowOffScreen(new SplashOptions
            {
                AppLook = atcLook,
                Overline = "RAILNODE",
                Tagline = "Plan your layout",
                Picture = picture,
                Background = Brushes.Navy,
                Foreground = Brushes.White,
                Accent = Brushes.Orange,
                Scrim = Brushes.Transparent,
                TitleFontFamily = new FontFamily("Georgia"),
                Badge = "BETA",
                Footer = "© RailNode",
            });

            try
            {
                var view = splash.View;
                Assert.Equal("RAILNODE", view.Overline);
                Assert.Equal("Plan your layout", view.Tagline);
                Assert.Same(picture, view.Picture);
                Assert.Same(Brushes.Navy, view.Background);
                Assert.Same(Brushes.White, view.Foreground);
                Assert.Same(Brushes.Orange, view.Accent);
                Assert.Same(Brushes.Transparent, view.Scrim);
                Assert.Equal("Georgia", view.TitleFontFamily?.Source);
                Assert.Equal("BETA", view.Badge);
                Assert.Equal("© RailNode", view.Footer);
                Assert.Equal(SystemParameters.HighContrast, view.IsHighContrast);
                Assert.Same(Brushes.Navy, SplashTestKit.Part<Border>(view, "Card").Background);
            }
            finally
            {
                SplashTestKit.CloseNow(splash);
            }
        });

    [Theory]
    [InlineData(SplashLook.Card, "CardRoot", AtcLook.Classic)]
    [InlineData(SplashLook.Hero, "HeroRoot", AtcLook.Classic)]
    [InlineData(SplashLook.Side, "SideRoot", AtcLook.Classic)]
    [InlineData(SplashLook.Minimal, "MinimalRoot", AtcLook.Classic)]
    [InlineData(SplashLook.Card, "CardRoot", AtcLook.Fluent)]
    [InlineData(SplashLook.Hero, "HeroRoot", AtcLook.Fluent)]
    [InlineData(SplashLook.Side, "SideRoot", AtcLook.Fluent)]
    [InlineData(SplashLook.Minimal, "MinimalRoot", AtcLook.Fluent)]
    public void Look_picks_an_Atc_look(
        SplashLook look,
        string root,
        AtcLook atcLook)
        => ui.Run(() =>
        {
            var splash = SplashTestKit.ShowOffScreen(new SplashOptions { AppLook = atcLook, Look = look });

            try
            {
                Assert.NotNull(SplashTestKit.Part<FrameworkElement>(splash.View, root));
            }
            finally
            {
                SplashTestKit.CloseNow(splash);
            }
        });

    [Theory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void LookSource_applies_a_custom_look(AtcLook atcLook)
        => ui.Run(() =>
        {
            var look = SplashTestKit.WriteLook(SplashTestKit.LookDictionary("""
                <Style TargetType="{x:Type progressing:SplashView}">
                    <Setter Property="Width" Value="321" />
                    <Setter Property="Height" Value="123" />
                    <Setter Property="Template">
                        <Setter.Value>
                            <ControlTemplate TargetType="{x:Type progressing:SplashView}">
                                <TextBlock x:Name="CustomMessage" AutomationProperties.AutomationId="SplashMessage" Text="{TemplateBinding Message}" />
                            </ControlTemplate>
                        </Setter.Value>
                    </Setter>
                </Style>
                """));

            try
            {
                SplashProgress.Report("Custom", 10);
                var splash = SplashTestKit.ShowOffScreen(new SplashOptions { AppLook = atcLook, LookSource = look, Look = SplashLook.Card });

                try
                {
                    Assert.Equal(321, splash.View.ActualWidth);
                    Assert.Equal(123, splash.View.ActualHeight);
                    Assert.Equal("Custom", SplashTestKit.Part<TextBlock>(splash.View, "CustomMessage").Text);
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

    [Theory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void A_custom_look_can_base_itself_on_an_Atc_look(AtcLook atcLook)
        => ui.Run(() =>
        {
            var look = SplashTestKit.WriteLook(SplashTestKit.LookDictionary("""
                <ResourceDictionary.MergedDictionaries>
                    <ResourceDictionary Source="pack://application:,,,/Atc.Wpf.Components;component/Progressing/SplashView.xaml" />
                </ResourceDictionary.MergedDictionaries>
                <Style BasedOn="{StaticResource AtcApps.Styles.SplashView.Card}" TargetType="{x:Type progressing:SplashView}">
                    <Setter Property="Accent" Value="#FF776BE7" />
                    <Setter Property="Overline" Value="FAMILY" />
                </Style>
                """));

            try
            {
                var splash = SplashTestKit.ShowOffScreen(new SplashOptions { AppLook = atcLook, LookSource = look, Title = "App" });

                try
                {
                    var accent = Assert.IsType<SolidColorBrush>(SplashTestKit.Part<TextBlock>(splash.View, "TitleText").Foreground);
                    Assert.Equal(Color.FromRgb(0x77, 0x6B, 0xE7), accent.Color);
                    Assert.Equal("FAMILY", SplashTestKit.Part<TextBlock>(splash.View, "OverlineText").Text);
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

    [Theory]
    [InlineData("relative")]
    [InlineData("missing")]
    [InlineData("no splash style")]
    [InlineData("not xaml")]
    public void A_LookSource_that_cannot_be_used_falls_back_with_a_warning(
        string kind)
        => ui.Run(() =>
        {
            var look = kind switch
            {
                "relative" => new Uri("SplashLook.xaml", UriKind.Relative),
                "missing" => new Uri("pack://application:,,,/Atc.Wpf.Components;component/Progressing/NoSuchLook.xaml", UriKind.Absolute),
                "no splash style" => SplashTestKit.WriteLook(SplashTestKit.LookDictionary("""<Style TargetType="{x:Type Button}" />""")),
                _ => SplashTestKit.WriteLook("this is not XAML"),
            };

            using var capture = TraceCapture.Start();

            try
            {
                var splash = SplashTestKit.ShowOffScreen(new SplashOptions { LookSource = look });

                try
                {
                    Assert.NotNull(SplashTestKit.Part<FrameworkElement>(splash.View, "CardRoot"));
                    Assert.Equal(1, capture.Count("SplashWindow: the look"));
                }
                finally
                {
                    SplashTestKit.CloseNow(splash);
                }
            }
            finally
            {
                if (look.IsAbsoluteUri)
                {
                    SplashTestKit.DeleteLook(look);
                }
            }
        });

    [Fact]
    public void A_report_made_before_Show_is_shown_at_once()
        => ui.Run(() =>
        {
            SplashProgress.Report("Early", 30);
            var splash = SplashTestKit.ShowOffScreen(new SplashOptions());

            try
            {
                Assert.Equal("Early", splash.View.Message);
                Assert.Equal(30, splash.View.Percent);
            }
            finally
            {
                SplashTestKit.CloseNow(splash);
            }
        });
}