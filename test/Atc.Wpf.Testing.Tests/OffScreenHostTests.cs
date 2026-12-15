namespace Atc.Wpf.Testing.Tests;

public sealed class OffScreenHostTests
{
    private const string ThemeBackgroundKey = "AtcApps.Brushes.ThemeBackground";

    private static readonly OffScreenHostOptions Plain = new() { IncludeAtcStyles = false };

    [Theory]
    [InlineData("Light", true)]
    [InlineData("Dark", false)]
    public void The_window_has_the_theme_background(
        string baseColor,
        bool isLight)
    {
        // Act
        var (background, themeBackground) = StaRunner.Run(() =>
        {
            using var host = OffScreenHost.Show(new Border(), new OffScreenHostOptions { ThemeBaseColor = baseColor });
            return (((SolidColorBrush)host.Window.Background).Color, ((SolidColorBrush)host.Window.FindResource(ThemeBackgroundKey)).Color);
        });

        // Assert
        background.Should().Be(themeBackground);
        (Brightness(background) > 0.5).Should().Be(isLight);
    }

    [Fact]
    public void Two_threads_show_views_in_other_themes_at_the_same_time()
    {
        // Arrange
        using var bothShown = new Barrier(2);
        Color[] colors = [];

        Color ShowAndWait(string baseColor)
            => StaRunner.Run(() =>
            {
                var view = new Border();
                view.SetResourceReference(Border.BackgroundProperty, ThemeBackgroundKey);
                using var host = OffScreenHost.Show(view, new OffScreenHostOptions { ThemeBaseColor = baseColor });
                bothShown.SignalAndWait(TimeSpan.FromSeconds(30));
                host.Settle();
                return ((SolidColorBrush)view.Background).Color;
            });

        // Act: started from inside one body, the threads share its turn and run at the same time.
        StaRunner.Run(async () =>
        {
            var light = Task.Run(() => ShowAndWait("Light"), TestContext.Current.CancellationToken);
            var dark = Task.Run(() => ShowAndWait("Dark"), TestContext.Current.CancellationToken);
            colors = await Task.WhenAll(light, dark).ConfigureAwait(false);
        });

        // Assert
        Brightness(colors[0]).Should().BeGreaterThan(0.5);
        Brightness(colors[1]).Should().BeLessThan(0.5);
    }

    /// <summary>
    /// Tests on many threads show their views at the same moments, and each host's root follows its window's size:
    /// nothing the roots share across threads may be changed by two of them at once.
    /// </summary>
    [Fact]
    public void Roots_on_many_threads_follow_their_windows_at_the_same_time()
    {
        // Arrange
        const int threads = 12;
        const int roots = 200;
        using var start = new Barrier(threads);

        void MakeRoots()
            => StaRunner.Run(() =>
            {
                var windows = Enumerable.Range(0, roots).Select(_ => new Window()).ToList();
                start.SignalAndWait(TimeSpan.FromSeconds(30));

                foreach (var window in windows)
                {
                    _ = new Atc.Wpf.Testing.Internal.OffScreenRoot(window, width: null, height: null);
                }
            });

        // Act: started from inside one body, the threads share its turn and run at the same time.
        var act = () => StaRunner.Run(async () =>
        {
            var running = Enumerable.Range(0, threads)
                .Select(_ => Task.Run(MakeRoots, TestContext.Current.CancellationToken))
                .ToArray();
            await Task.WhenAll(running).ConfigureAwait(false);
        });

        // Assert
        act.Should().NotThrow();
    }

    [Fact]
    public void The_Atc_control_styles_are_there_unless_left_out()
    {
        // Act
        var (withStyles, withoutStyles) = StaRunner.Run(() =>
        {
            using var styled = OffScreenHost.Show(new Button());
            using var plain = OffScreenHost.Show(new Button(), Plain);
            return (styled.Window.Resources[typeof(Button)] is Style, plain.Window.Resources[typeof(Button)] is Style);
        });

        // Assert
        withStyles.Should().BeTrue();
        withoutStyles.Should().BeFalse();
    }

    [Fact]
    public void The_apps_own_dictionaries_are_merged()
    {
        // Act
        var found = StaRunner.Run(() =>
        {
            using var host = OffScreenHost.Show(
                new Border(),
                new OffScreenHostOptions
                {
                    IncludeAtcStyles = false,
                    ExtraResources = [new Uri("pack://application:,,,/Atc.Wpf.Theming;component/Styles/Icons.xaml", UriKind.Absolute)],
                });
            return host.Window.TryFindResource("AtcApps.Geometry.ThreeDots");
        });

        // Assert
        found.Should().NotBeNull();
    }

    [Fact]
    public void Settle_lets_a_bound_list_fill_and_follow_its_items()
    {
        // Act
        var (before, after) = StaRunner.Run(() =>
        {
            var items = new ObservableCollection<string> { "One", "Two", "Three" };
            var list = new ListBox { DataContext = items };
            list.SetBinding(ItemsControl.ItemsSourceProperty, new Binding());
            using var host = OffScreenHost.Show(list, Plain);
            var shown = Containers(list);

            items.Add("Four");
            host.Settle();
            return (shown, Containers(list));
        });

        // Assert
        before.Should().Be(3);
        after.Should().Be(4);
    }

    [Fact]
    public void Find_finds_a_part_by_its_name_or_automation_id()
    {
        // Act
        var (byName, byAutomationId, missing) = StaRunner.Run(() =>
        {
            var view = (FrameworkElement)XamlReader.Parse(
                """
                <StackPanel xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
                    <TextBox x:Name="NameBox" />
                    <Button AutomationProperties.AutomationId="SaveButton" Content="Save" />
                </StackPanel>
                """);
            using var host = OffScreenHost.Show(view, Plain);
            return (host.Find<TextBox>("NameBox"), host.Find<Button>("SaveButton").Content, host.TryFind<Button>("Missing"));
        });

        // Assert
        byName.Should().NotBeNull();
        byAutomationId.Should().Be("Save");
        missing.Should().BeNull();
    }

    [Fact]
    public void Find_finds_a_part_that_is_not_shown()
    {
        // Act
        var found = StaRunner.Run(() =>
        {
            var hidden = new TextBlock { Text = "On the second tab" };
            AutomationProperties.SetAutomationId(hidden, "SecondTabText");
            var tabs = new TabControl();
            tabs.Items.Add(new TabItem { Header = "First", Content = new TextBlock { Text = "On the first tab" } });
            tabs.Items.Add(new TabItem { Header = "Second", Content = hidden });
            using var host = OffScreenHost.Show(tabs, Plain);
            return host.Find<TextBlock>("SecondTabText").Text;
        });

        // Assert
        found.Should().Be("On the second tab");
    }

    [Fact]
    public void Find_says_what_was_not_found()
    {
        // Act
        var act = () => StaRunner.Run(() =>
        {
            using var host = OffScreenHost.Show(new Border(), Plain);
            return host.Find<Button>("Nowhere");
        });

        // Assert
        act.Should().Throw<InvalidOperationException>().WithMessage("*Button*Nowhere*");
    }

    [Fact]
    public void AutomationIds_lists_what_UI_Automation_sees_in_the_view_or_a_part()
    {
        // Act
        var (all, inList) = StaRunner.Run(() =>
        {
            var save = new Button { Content = "Save" };
            AutomationProperties.SetAutomationId(save, "Save");
            var list = new ListBox { ItemsSource = new[] { "One", "Two" } };
            AutomationProperties.SetAutomationId(list, "Items");
            var panel = new StackPanel();
            panel.Children.Add(save);
            panel.Children.Add(list);
            using var host = OffScreenHost.Show(panel, Plain);
            return (host.AutomationIds(), host.AutomationIds(list));
        });

        // Assert
        all.Should().ContainInOrder("Save", "Items");
        inList.Should().Contain("Items").And.NotContain("Save");
    }

    [Fact]
    public void AutomationPeers_include_the_items_of_a_list()
    {
        // Act
        var names = StaRunner.Run(() =>
        {
            var list = new ListBox { ItemsSource = new[] { "One", "Two" } };
            using var host = OffScreenHost.Show(list, Plain);
            return host.AutomationPeers(list).Select(x => x.GetName()).ToList();
        });

        // Assert
        names.Should().Contain(["One", "Two"]);
    }

    [Fact]
    public void A_picture_has_the_view_size_and_what_it_shows()
    {
        // Act
        var (width, height, center) = StaRunner.Run(() =>
        {
            using var host = OffScreenHost.Show(
                new Border { Background = Brushes.Red },
                new OffScreenHostOptions { IncludeAtcStyles = false, Width = 200, Height = 100 });
            var picture = host.Picture();
            return (picture.PixelWidth, picture.PixelHeight, Pixel(picture, 100, 50));
        });

        // Assert
        width.Should().Be(200);
        height.Should().Be(100);
        center.Should().Be(Colors.Red);
    }

    /// <summary>
    /// A window can't be bigger than the screen allows; the view is laid out at its own size all the same.
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void A_view_taller_than_the_screen_comes_out_whole(
        bool hasAHeightOfItsOwn)
    {
        // Arrange
        var tall = (int)SystemParameters.MaximumWindowTrackHeight + 600;

        // Act
        var (viewHeight, pictureHeight, top, bottom) = StaRunner.Run(() =>
        {
            var view = new DockPanel { Width = 60, Background = Brushes.Red };
            var bottomStrip = new Border { Height = 100, Background = Brushes.Blue };
            DockPanel.SetDock(bottomStrip, Dock.Bottom);
            view.Children.Add(bottomStrip);
            view.Children.Add(new Border { MinHeight = tall - 100 });

            if (hasAHeightOfItsOwn)
            {
                view.Height = tall;
            }

            using var host = OffScreenHost.Show(view, Plain);
            var picture = host.Picture();
            return (host.View.ActualHeight, picture.PixelHeight, Pixel(picture, 30, 10), Pixel(picture, 30, picture.PixelHeight - 10));
        });

        // Assert
        viewHeight.Should().BeApproximately(tall, 1);
        pictureHeight.Should().BeInRange(tall, tall + 1);
        top.Should().Be(Colors.Red);
        bottom.Should().Be(Colors.Blue);
    }

    [Fact]
    public void The_view_follows_a_window_the_test_resizes()
    {
        // Act
        var (width, height) = StaRunner.Run(() =>
        {
            using var host = OffScreenHost.Show(new Border(), new OffScreenHostOptions { IncludeAtcStyles = false, Width = 200, Height = 100 });
            host.Window.Width = 320;
            host.Window.Height = 80;
            host.Settle();
            return (host.View.ActualWidth, host.View.ActualHeight);
        });

        // Assert
        width.Should().Be(320);
        height.Should().Be(80);
    }

    [Fact]
    public void A_size_asked_for_larger_than_the_screen_is_the_views_size()
    {
        // Arrange
        var wide = (int)SystemParameters.MaximumWindowTrackWidth + 400;

        // Act
        var (viewWidth, pictureWidth, right) = StaRunner.Run(() =>
        {
            var view = new Border { Background = Brushes.Red };
            using var host = OffScreenHost.Show(view, new OffScreenHostOptions { IncludeAtcStyles = false, Width = wide, Height = 50 });
            var picture = host.Picture();
            return (host.View.ActualWidth, picture.PixelWidth, Pixel(picture, picture.PixelWidth - 5, 25));
        });

        // Assert
        viewWidth.Should().BeApproximately(wide, 1);
        pictureWidth.Should().BeInRange(wide, wide + 1);
        right.Should().Be(Colors.Red);
    }

    /// <summary>
    /// A drawing's canvas in a small scroll viewer: its picture at its own full size, the part out of sight too.
    /// </summary>
    [Fact]
    public void A_picture_of_a_part_has_the_parts_own_size_and_all_it_shows()
    {
        // Act
        var (width, height, corner, farAway, file) = StaRunner.Run(() =>
        {
            var canvas = new Canvas { Width = 1500, Height = 800, Background = Brushes.Red };
            var mark = new Border { Width = 50, Height = 50, Background = Brushes.Blue };
            Canvas.SetLeft(mark, 1400);
            Canvas.SetTop(mark, 700);
            canvas.Children.Add(mark);
            var view = new ScrollViewer
            {
                Width = 200,
                Height = 100,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                Content = canvas,
            };

            using var host = OffScreenHost.Show(view, Plain);
            var picture = host.Picture(canvas);
            var path = Path.Combine(Path.GetTempPath(), "atc-wpf-testing-" + Guid.NewGuid().ToString("N") + ".png");
            host.SavePicture(path, canvas);
            return (picture.PixelWidth, picture.PixelHeight, Pixel(picture, 10, 10), Pixel(picture, 1420, 720), path);
        });

        try
        {
            // Assert
            width.Should().Be(1500);
            height.Should().Be(800);
            corner.Should().Be(Colors.Red);
            farAway.Should().Be(Colors.Blue);
            using var stream = File.OpenRead(file);
            new PngBitmapDecoder(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad).Frames[0].PixelWidth.Should().Be(1500);
        }
        finally
        {
            File.Delete(file);
        }
    }

    [Fact]
    public void A_picture_of_something_outside_the_view_is_refused()
    {
        // Act
        var refused = StaRunner.Run(() =>
        {
            using var host = OffScreenHost.Show(new Border(), Plain);

            try
            {
                host.Picture(new Border());
                return false;
            }
            catch (ArgumentException)
            {
                return true;
            }
        });

        // Assert
        refused.Should().BeTrue();
    }

    [Fact]
    public void A_picture_shows_the_theme_background_where_the_view_has_none()
    {
        // Act
        var (corner, themeBackground) = StaRunner.Run(() =>
        {
            using var host = OffScreenHost.Show(new Border { Width = 40, Height = 20 }, new OffScreenHostOptions { IncludeAtcStyles = false });
            return (Pixel(host.Picture(), 1, 1), ((SolidColorBrush)host.Window.Background).Color);
        });

        // Assert
        corner.Should().Be(themeBackground);
    }

    [Fact]
    public void SavePicture_writes_a_png_and_makes_its_folder()
    {
        // Arrange
        var folder = Path.Combine(Path.GetTempPath(), "atc-wpf-testing-" + Guid.NewGuid().ToString("N"));
        var file = Path.Combine(folder, "pictures", "view.png");

        try
        {
            // Act
            StaRunner.Run(() =>
            {
                using var host = OffScreenHost.Show(new Border { Width = 64, Height = 32 }, Plain);
                host.SavePicture(file);
            });

            // Assert
            using var stream = File.OpenRead(file);
            var frame = new PngBitmapDecoder(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad).Frames[0];
            frame.PixelWidth.Should().Be(64);
            frame.PixelHeight.Should().Be(32);
        }
        finally
        {
            if (Directory.Exists(folder))
            {
                Directory.Delete(folder, recursive: true);
            }
        }
    }

    [Fact]
    public void The_window_sizes_itself_to_the_view_without_a_size()
    {
        // Act
        var (width, height, sizeToContent) = StaRunner.Run(() =>
        {
            using var host = OffScreenHost.Show(new Border { Width = 123, Height = 45 }, Plain);
            return (host.View.ActualWidth, host.View.ActualHeight, host.Window.SizeToContent);
        });

        // Assert
        width.Should().Be(123);
        height.Should().Be(45);
        sizeToContent.Should().Be(SizeToContent.WidthAndHeight);
    }

    [Fact]
    public void The_culture_formats_the_views_numbers_and_the_threads()
    {
        // Act
        var (text, threadCulture, language) = StaRunner.Run(() =>
        {
            var view = new TextBlock { DataContext = 1234.5 };
            view.SetBinding(TextBlock.TextProperty, new Binding { StringFormat = "N1" });
            using var host = OffScreenHost.Show(view, new OffScreenHostOptions { IncludeAtcStyles = false, Culture = CultureInfo.GetCultureInfo("da-DK") });
            return (view.Text, CultureInfo.CurrentCulture.Name, host.Window.Language.IetfLanguageTag);
        });

        // Assert
        text.Should().Be("1.234,5");
        threadCulture.Should().Be("da-DK");
        language.Should().BeEquivalentTo("da-DK");
    }

    [Fact]
    public void The_view_flows_as_asked()
    {
        // Act
        var flowDirection = StaRunner.Run(() =>
        {
            using var host = OffScreenHost.Show(new Border(), new OffScreenHostOptions { IncludeAtcStyles = false, FlowDirection = FlowDirection.RightToLeft });
            return host.View.FlowDirection;
        });

        // Assert
        flowDirection.Should().Be(FlowDirection.RightToLeft);
    }

    [Fact]
    public void Show_asks_for_an_STA_thread()
    {
        // Arrange
        var view = StaRunner.Run(() => new Border());

        // Act
        var act = () => Task.Run(() => OffScreenHost.Show(view, Plain), TestContext.Current.CancellationToken).GetAwaiter().GetResult();

        // Assert
        act.Should().Throw<InvalidOperationException>().WithMessage("*STA*");
    }

    [Fact]
    public void Only_a_light_or_dark_theme_is_shown()
    {
        // Act
        var act = () => StaRunner.Run(() => OffScreenHost.Show(new Border(), new OffScreenHostOptions { ThemeBaseColor = "Purple" }));

        // Assert
        act.Should().Throw<ArgumentException>().WithMessage("*Light or Dark*");
    }

    [Fact]
    public void Dispose_closes_the_window_once()
    {
        // Act
        var isVisible = StaRunner.Run(() =>
        {
            var host = OffScreenHost.Show(new Border(), Plain);
            host.Dispose();
            host.Dispose();
            return host.Window.IsVisible;
        });

        // Assert
        isVisible.Should().BeFalse();
    }

    private static int Containers(ItemsControl list)
        => Enumerable
            .Range(0, list.Items.Count)
            .Count(i => list.ItemContainerGenerator.ContainerFromIndex(i) is not null);

    private static double Brightness(Color color)
        => ((0.299 * color.R) + (0.587 * color.G) + (0.114 * color.B)) / 255;

    private static Color Pixel(
        BitmapSource picture,
        int x,
        int y)
    {
        var pixel = new byte[4];
        picture.CopyPixels(new Int32Rect(x, y, 1, 1), pixel, 4, 0);
        return Color.FromArgb(pixel[3], pixel[2], pixel[1], pixel[0]);
    }
}