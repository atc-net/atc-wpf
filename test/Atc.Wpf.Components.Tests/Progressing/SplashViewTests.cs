namespace Atc.Wpf.Components.Tests.Progressing;

[Collection(nameof(ProgressListenerTestGroup))]
public sealed class SplashViewTests(ProgressListenerThread ui)
{
    [Fact]
    public void Card_is_the_default_look_and_450_by_240()
        => ui.Run(() =>
        {
            var view = new SplashView();
            var window = SplashTestKit.ShowOffScreen(view);

            try
            {
                Assert.Equal(450, view.Width);
                Assert.Equal(240, view.ActualHeight);
                Assert.Equal(450, SplashTestKit.Part<Border>(view, "Card").ActualWidth);
            }
            finally
            {
                window.Close();
            }
        });

    [Theory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Card_without_the_theme_is_opaque_and_has_no_binding_errors(
        AtcLook atcLook)
        => ui.Run(() =>
        {
            using var capture = BindingTraceCapture.Start();
            var view = new SplashView { Style = CardLook(atcLook), Title = "My app", Message = "Loading", Percent = 20 };
            var window = SplashTestKit.ShowOffScreen(view);

            try
            {
                Assert.Null(SplashTestKit.Part<Border>(view, "Card").Background);

                var fallback = Assert.IsType<SolidColorBrush>(SplashTestKit.Part<Border>(view, "FallbackCard").Background, exactMatch: false);
                Assert.Equal(255, fallback.Color.A);
                capture.ThrowIfAny();
            }
            finally
            {
                window.Close();
            }
        });

    [Fact]
    public void Card_uses_the_theme_brushes()
        => ui.Run(() =>
        {
            var light = SplashTestKit.LoadTheme("Light.Blue");
            var view = new SplashView { Title = "My app" };
            var window = SplashTestKit.ShowOffScreen(view, light);

            try
            {
                Assert.Same(light[SplashTestKit.ThemeBackground], SplashTestKit.Part<Border>(view, "Card").Background);
                Assert.Same(light[SplashTestKit.Accent], SplashTestKit.Part<TextBlock>(view, "TitleText").Foreground);
                Assert.Same(light[SplashTestKit.Accent], SplashTestKit.Part<ProgressBar>(view, "ProgressBar").Foreground);
            }
            finally
            {
                window.Close();
            }
        });

    [Theory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Texts_and_a_logo_that_are_not_set_take_no_room(AtcLook atcLook)
        => ui.Run(() =>
        {
            var view = new SplashView { Style = CardLook(atcLook) };
            var window = SplashTestKit.ShowOffScreen(view);

            try
            {
                foreach (var part in new[] { "LogoImage", "OverlineText", "TitleText", "TaglineText", "VersionText" })
                {
                    Assert.Equal(Visibility.Collapsed, SplashTestKit.Part<FrameworkElement>(view, part).Visibility);
                }

                view.Logo = new DrawingImage();
                view.Overline = "RAILNODE";
                view.Title = "My app";
                view.Tagline = "Plan your layout";
                view.VersionText = "Version 1.2.0";

                foreach (var part in new[] { "LogoImage", "OverlineText", "TitleText", "TaglineText", "VersionText" })
                {
                    Assert.Equal(Visibility.Visible, SplashTestKit.Part<FrameworkElement>(view, part).Visibility);
                }

                view.Tagline = string.Empty;
                Assert.Equal(Visibility.Collapsed, SplashTestKit.Part<FrameworkElement>(view, "TaglineText").Visibility);
            }
            finally
            {
                window.Close();
            }
        });

    [Theory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Values_set_on_the_view_win_over_the_look(AtcLook atcLook)
        => ui.Run(() =>
        {
            var light = SplashTestKit.LoadTheme("Light.Blue");
            var view = new SplashView
            {
                Style = CardLook(atcLook),
                Title = "My app",
                Background = Brushes.DarkSlateBlue,
                Accent = Brushes.Orange,
                TitleFontFamily = new FontFamily("Georgia"),
            };
            var window = SplashTestKit.ShowOffScreen(view, light);

            try
            {
                Assert.Same(Brushes.DarkSlateBlue, SplashTestKit.Part<Border>(view, "Card").Background);
                Assert.Same(Brushes.Orange, SplashTestKit.Part<TextBlock>(view, "TitleText").Foreground);
                Assert.Same(Brushes.Orange, SplashTestKit.Part<ProgressBar>(view, "ProgressBar").Foreground);
                Assert.Equal("Georgia", SplashTestKit.Part<TextBlock>(view, "TitleText").FontFamily.Source);
            }
            finally
            {
                window.Close();
            }
        });

    [Theory]
    [InlineData(SplashLook.Card, AtcLook.Classic)]
    [InlineData(SplashLook.Hero, AtcLook.Classic)]
    [InlineData(SplashLook.Side, AtcLook.Classic)]
    [InlineData(SplashLook.Minimal, AtcLook.Classic)]
    [InlineData(SplashLook.Card, AtcLook.Fluent)]
    [InlineData(SplashLook.Hero, AtcLook.Fluent)]
    [InlineData(SplashLook.Side, AtcLook.Fluent)]
    [InlineData(SplashLook.Minimal, AtcLook.Fluent)]
    public void Every_look_carries_the_automation_ids(
        SplashLook look,
        AtcLook atcLook)
        => ui.Run(() =>
        {
            var view = new SplashView { Style = SplashTestKit.LoadLook(look, atcLook), Message = "Loading" };
            var window = SplashTestKit.ShowOffScreen(view);

            try
            {
                var message = Assert.IsType<TextBlock>(SplashTestKit.FindByAutomationId(view, "SplashMessage"), exactMatch: false);
                Assert.Equal("Loading", message.Text);
                Assert.IsType<ProgressBar>(SplashTestKit.FindByAutomationId(view, "SplashProgress"), exactMatch: false);
            }
            finally
            {
                window.Close();
            }
        });

    [Theory]
    [InlineData(SplashLook.Card, AtcLook.Classic)]
    [InlineData(SplashLook.Hero, AtcLook.Classic)]
    [InlineData(SplashLook.Side, AtcLook.Classic)]
    [InlineData(SplashLook.Minimal, AtcLook.Classic)]
    [InlineData(SplashLook.Card, AtcLook.Fluent)]
    [InlineData(SplashLook.Hero, AtcLook.Fluent)]
    [InlineData(SplashLook.Side, AtcLook.Fluent)]
    [InlineData(SplashLook.Minimal, AtcLook.Fluent)]
    public void A_long_title_and_message_are_trimmed(
        SplashLook look,
        AtcLook atcLook)
        => ui.Run(() =>
        {
            var longText = new string('W', 400);
            var view = new SplashView { Style = SplashTestKit.LoadLook(look, atcLook), Title = longText, Message = longText };
            var window = SplashTestKit.ShowOffScreen(view);

            try
            {
                var message = Assert.IsType<TextBlock>(SplashTestKit.FindByAutomationId(view, "SplashMessage"), exactMatch: false);
                Assert.Equal(TextTrimming.CharacterEllipsis, message.TextTrimming);
                Assert.True(message.ActualWidth <= view.ActualWidth);
                Assert.True(view.ActualWidth <= view.Width);
            }
            finally
            {
                window.Close();
            }
        });

    [Fact]
    public void Percent_is_clamped_and_PercentText_follows_the_culture()
        => ui.Run(() =>
        {
            var culture = CultureInfo.CurrentCulture;

            try
            {
                var view = new SplashView { Percent = 150 };
                Assert.Equal(100, view.Percent);

                view.Percent = -3;
                Assert.Equal(0, view.Percent);

                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
                view.Percent = 42;
                Assert.Equal("42%", view.PercentText);

                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("da-DK");
                view.Percent = 43;
                Assert.Matches(@"^43\s%$", view.PercentText);

                view.IsIndeterminate = true;
                Assert.Equal(string.Empty, view.PercentText);
            }
            finally
            {
                CultureInfo.CurrentCulture = culture;
            }
        });

    [Fact]
    public void Hero_without_the_theme_is_dark_with_light_text_and_its_own_size()
        => ui.Run(() =>
        {
            using var capture = BindingTraceCapture.Start();
            var view = new SplashView { Style = SplashTestKit.LoadLook(SplashLook.Hero), Title = "My app", Message = "Loading" };
            var window = SplashTestKit.ShowOffScreen(view);

            try
            {
                Assert.Equal(640, view.ActualWidth);
                Assert.Equal(360, view.ActualHeight);

                var background = Assert.IsType<LinearGradientBrush>(SplashTestKit.Part<Border>(view, "BackgroundLayer").Background);
                Assert.True(Luminance(background.GradientStops[^1].Color) < 0.2);

                var title = Assert.IsType<SolidColorBrush>(SplashTestKit.Part<TextBlock>(view, "TitleText").Foreground, exactMatch: false);
                Assert.True(Luminance(title.Color) > 0.8);
                capture.ThrowIfAny();
            }
            finally
            {
                window.Close();
            }
        });

    [Fact]
    public void Hero_shows_the_picture_under_its_scrim()
        => ui.Run(() =>
        {
            var view = new SplashView { Style = SplashTestKit.LoadLook(SplashLook.Hero) };
            var window = SplashTestKit.ShowOffScreen(view);

            try
            {
                Assert.Equal(Visibility.Collapsed, SplashTestKit.Part<Image>(view, "PictureImage").Visibility);
                Assert.IsType<LinearGradientBrush>(SplashTestKit.Part<Border>(view, "ScrimLayer").Background);

                var picture = new DrawingImage(new GeometryDrawing(Brushes.Green, pen: null, new RectangleGeometry(new Rect(0, 0, 16, 9))));
                view.Picture = picture;
                view.Scrim = Brushes.Transparent;

                var image = SplashTestKit.Part<Image>(view, "PictureImage");
                Assert.Equal(Visibility.Visible, image.Visibility);
                Assert.Same(picture, image.Source);
                Assert.Equal(Stretch.UniformToFill, image.Stretch);
                Assert.Same(Brushes.Transparent, SplashTestKit.Part<Border>(view, "ScrimLayer").Background);
            }
            finally
            {
                window.Close();
            }
        });

    [Theory]
    [InlineData(SplashLook.Card, AtcLook.Classic)]
    [InlineData(SplashLook.Hero, AtcLook.Classic)]
    [InlineData(SplashLook.Side, AtcLook.Classic)]
    [InlineData(SplashLook.Minimal, AtcLook.Classic)]
    [InlineData(SplashLook.Card, AtcLook.Fluent)]
    [InlineData(SplashLook.Hero, AtcLook.Fluent)]
    [InlineData(SplashLook.Side, AtcLook.Fluent)]
    [InlineData(SplashLook.Minimal, AtcLook.Fluent)]
    public void Every_look_is_opaque_without_the_theme_and_has_no_binding_errors(
        SplashLook look,
        AtcLook atcLook)
        => ui.Run(() =>
        {
            using var capture = BindingTraceCapture.Start();
            var view = new SplashView
            {
                Style = SplashTestKit.LoadLook(look, atcLook),
                Title = "My app",
                Overline = "FAMILY",
                Tagline = "Tagline",
                VersionText = "Version 1.0",
                Message = "Loading",
                Badge = "BETA",
                Footer = "Footer",
                Logo = new DrawingImage(),
                Picture = new DrawingImage(),
            };
            var window = SplashTestKit.ShowOffScreen(view);

            try
            {
                var root = (Panel)VisualTreeHelper.GetChild(view, 0);
                var bottom = Assert.IsType<Border>(root.Children[0], exactMatch: false);
                var fill = Assert.IsType<SolidColorBrush>(bottom.Background, exactMatch: false);
                Assert.Equal(255, fill.Color.A);
                capture.ThrowIfAny();
            }
            finally
            {
                window.Close();
            }
        });

    [Theory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Card_grows_to_show_every_line(AtcLook atcLook)
        => ui.Run(() =>
        {
            var view = new SplashView
            {
                Style = CardLook(atcLook),
                Logo = new DrawingImage(new GeometryDrawing(Brushes.Gray, pen: null, new RectangleGeometry(new Rect(0, 0, 64, 64)))),
                Overline = "FAMILY",
                Title = "My app",
                Tagline = "Tagline",
                VersionText = "Version 1.0",
                Message = "Loading",
                Footer = "Footer",
            };
            var window = SplashTestKit.ShowOffScreen(view);

            try
            {
                Assert.True(view.ActualHeight > 240);

                foreach (var part in new[] { "VersionText", "FooterText" })
                {
                    var text = SplashTestKit.Part<TextBlock>(view, part);
                    var bottom = text.TranslatePoint(new Point(0, text.ActualHeight), view).Y;
                    Assert.True(text.ActualHeight > 0, part);
                    Assert.True(bottom <= view.ActualHeight, part);
                }
            }
            finally
            {
                window.Close();
            }
        });

    [Theory]
    [InlineData(SplashLook.Side, 640, 320, AtcLook.Classic)]
    [InlineData(SplashLook.Minimal, 360, 140, AtcLook.Classic)]
    [InlineData(SplashLook.Side, 640, 320, AtcLook.Fluent)]
    [InlineData(SplashLook.Minimal, 360, 140, AtcLook.Fluent)]
    public void Side_and_Minimal_have_their_sizes(
        SplashLook look,
        double width,
        double height,
        AtcLook atcLook)
        => ui.Run(() =>
        {
            var view = new SplashView { Style = SplashTestKit.LoadLook(look, atcLook), Title = "My app" };
            var window = SplashTestKit.ShowOffScreen(view);

            try
            {
                Assert.Equal(width, view.ActualWidth);
                Assert.Equal(height, view.ActualHeight);
            }
            finally
            {
                window.Close();
            }
        });

    [Theory]
    [InlineData(SplashLook.Card, AtcLook.Classic)]
    [InlineData(SplashLook.Hero, AtcLook.Classic)]
    [InlineData(SplashLook.Side, AtcLook.Classic)]
    [InlineData(SplashLook.Card, AtcLook.Fluent)]
    [InlineData(SplashLook.Hero, AtcLook.Fluent)]
    [InlineData(SplashLook.Side, AtcLook.Fluent)]
    public void Badge_and_footer_show_when_set(
        SplashLook look,
        AtcLook atcLook)
        => ui.Run(() =>
        {
            var view = new SplashView { Style = SplashTestKit.LoadLook(look, atcLook), Title = "My app" };
            var window = SplashTestKit.ShowOffScreen(view);

            try
            {
                Assert.Equal(Visibility.Collapsed, SplashTestKit.Part<FrameworkElement>(view, "BadgeArea").Visibility);
                Assert.Equal(Visibility.Collapsed, SplashTestKit.Part<FrameworkElement>(view, "FooterText").Visibility);

                view.Badge = "BETA";
                view.Footer = "(c) 2026 Atc";

                Assert.Equal(Visibility.Visible, SplashTestKit.Part<FrameworkElement>(view, "BadgeArea").Visibility);
                Assert.Equal("BETA", SplashTestKit.Part<TextBlock>(view, "BadgeText").Text);
                Assert.Equal("(c) 2026 Atc", SplashTestKit.Part<TextBlock>(view, "FooterText").Text);
                Assert.Equal(Visibility.Visible, SplashTestKit.Part<FrameworkElement>(view, "FooterText").Visibility);
            }
            finally
            {
                window.Close();
            }
        });

    [Theory]
    [InlineData(SplashLook.Card, AtcLook.Classic)]
    [InlineData(SplashLook.Hero, AtcLook.Classic)]
    [InlineData(SplashLook.Side, AtcLook.Classic)]
    [InlineData(SplashLook.Minimal, AtcLook.Classic)]
    [InlineData(SplashLook.Card, AtcLook.Fluent)]
    [InlineData(SplashLook.Hero, AtcLook.Fluent)]
    [InlineData(SplashLook.Side, AtcLook.Fluent)]
    [InlineData(SplashLook.Minimal, AtcLook.Fluent)]
    public void High_contrast_drops_the_picture_and_uses_system_colours(
        SplashLook look,
        AtcLook atcLook)
        => ui.Run(() =>
        {
            var light = SplashTestKit.LoadTheme("Light.Blue");
            var view = new SplashView
            {
                Style = SplashTestKit.LoadLook(look, atcLook),
                Title = "My app",
                Message = "Loading",
                Picture = new DrawingImage(new GeometryDrawing(Brushes.Green, pen: null, new RectangleGeometry(new Rect(0, 0, 16, 9)))),
            };
            var window = SplashTestKit.ShowOffScreen(view, light);

            try
            {
                view.IsHighContrast = true;

                if (view.Template.FindName("PictureImage", view) is Image picture)
                {
                    Assert.Equal(Visibility.Collapsed, picture.Visibility);
                }

                if (view.Template.FindName("ScrimLayer", view) is Border scrim)
                {
                    Assert.Equal(Visibility.Collapsed, scrim.Visibility);
                }

                Assert.Equal(SystemColors.WindowTextColor, Color(SplashTestKit.Part<TextBlock>(view, "TitleText").Foreground));
                Assert.Equal(SystemColors.WindowTextColor, Color(SplashTestKit.Part<TextBlock>(view, "MessageText").Foreground));
                Assert.Equal(SystemColors.HighlightColor, Color(SplashTestKit.Part<ProgressBar>(view, "ProgressBar").Foreground));

                view.IsHighContrast = false;
                Assert.Same(light[SplashTestKit.Accent], SplashTestKit.Part<ProgressBar>(view, "ProgressBar").Foreground);
            }
            finally
            {
                window.Close();
            }
        });

    /// <summary>
    /// The Card look of <paramref name="atcLook"/>: Classic's is the view's own default look (no style), Fluent's comes
    /// from the Fluent looks.
    /// </summary>
    private static Style? CardLook(AtcLook atcLook)
        => atcLook == AtcLook.Fluent ? SplashTestKit.LoadLook(SplashLook.Card, AtcLook.Fluent) : null;

    private static Color Color(Brush brush)
        => Assert.IsType<SolidColorBrush>(brush, exactMatch: false).Color;

    private static double Luminance(Color color)
        => ((0.2126 * color.R) + (0.7152 * color.G) + (0.0722 * color.B)) / 255d;
}