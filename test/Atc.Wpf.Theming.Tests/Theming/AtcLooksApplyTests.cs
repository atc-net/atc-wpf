namespace Atc.Wpf.Theming.Tests.Theming;

/// <summary>
/// <see cref="AtcLooks.Apply"/> switches an app's look while it runs: the Atc style dictionaries of the other look are
/// replaced in their places, the theme and accent stay, and the views that follow the look swap their own dictionaries.
/// Nothing else changes. The application is the process's, so the app tests run in processes of their own.
/// </summary>
public sealed class AtcLooksApplyTests
{
    private const string ControlsComponent = "pack://application:,,,/Atc.Wpf.Controls;component/";
    private const string ClassicToggles = ControlsComponent + "Buttons/IconToggleButton.xaml";
    private const string FluentToggles = ControlsComponent + "Styles/Fluent/IconToggleButton.xaml";
    private const string ThemesFolder = "pack://application:,,,/Atc.Wpf.Theming;component/Styles/Themes/";
    private const string Bootstrap = "pack://application:,,,/Atc.Wpf.Theming;component/Styles/Bootstrap.xaml";
    private const string DialogStyleKey = "AtcApps.Styles.NiceDialogBox";

    private static readonly IReadOnlyList<Uri> Classic = AtcLooks.GetStyleDictionaries(AtcLook.Classic);
    private static readonly IReadOnlyList<Uri> Fluent = AtcLooks.GetStyleDictionaries(AtcLook.Fluent);

    /// <summary>
    /// The accent (Blue or Green), the background (Light or Dark) and a Fluent brush of the theme.
    /// </summary>
    private static readonly string[] ThemeBrushKeys =
    [
        "AtcApps.Brushes.Accent",
        "AtcApps.Brushes.ThemeBackground",
        "AtcApps.Brushes.Fluent.ControlFillDefault",
    ];

    [Fact]
    public void Applying_a_look_to_no_application_throws()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => AtcLooks.Apply(null!, AtcLook.Fluent));

        Assert.Equal("application", exception.ParamName);
    }

    [Fact]
    public Task Apply_switches_the_style_dictionaries_and_keeps_the_theme()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_apply_switches_the_style_dictionaries_and_keeps_the_theme));

    [Fact]
    public void Inside_apply_switches_the_style_dictionaries_and_keeps_the_theme()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        StaRunner.Run(() =>
        {
            // Arrange: the Classic look in Dark.Green. The app merges a dictionary of its own first, and the
            // Components dictionary inside another dictionary of its own, by a relative source.
            var application = CreateApplication();
            var ownFirst = new ResourceDictionary { ["Own.First"] = "first" };
            var ownLast = new ResourceDictionary { MergedDictionaries = { Merging(Relative(Classic[2])) } };
            var merged = application.Resources.MergedDictionaries;
            merged.Add(ownFirst);
            merged.Add(Merging(Classic[0]));
            merged.Add(Merging(Classic[1]));
            merged.Add(ownLast);
            ThemeManagerHelper.SetThemeAndAccent(application, "Dark.Green");

            var darkGreen = Merging(new Uri(ThemesFolder + "Dark.Green.xaml", UriKind.Absolute));
            var lightBlue = Merging(new Uri(ThemesFolder + "Light.Blue.xaml", UriKind.Absolute));
            Assert.Equal("Dark.Green", ThemeManager.Current.DetectTheme(application)?.Name);
            Assert.NotEqual(BrushColor(lightBlue, "AtcApps.Brushes.Accent"), BrushColor(darkGreen, "AtcApps.Brushes.Accent"));
            Assert.NotEqual(BrushColor(lightBlue, "AtcApps.Brushes.ThemeBackground"), BrushColor(darkGreen, "AtcApps.Brushes.ThemeBackground"));

            // Act
            AtcLooks.Apply(application, AtcLook.Fluent);

            // Assert: the Fluent dictionaries in the places of the Classic ones, the app's own where they were.
            Assert.Same(ownFirst, merged[0]);
            Assert.Equal(Fluent[0], merged[1].Source);
            Assert.Equal(Fluent[1], merged[2].Source);
            Assert.Same(ownLast, merged[3]);
            Assert.Equal(Fluent[2], Assert.Single(ownLast.MergedDictionaries).Source);
            Assert.Equal(AtcLook.Fluent, AtcLooks.GetLook(application.Resources));
            Assert.Equal(AtcLook.Fluent, AtcLooks.FindLook(new Border()));
            Assert.Equal(14d, application.FindResource("AtcApps.Font.Size.Content"));
            AssertTheme(application, "Dark.Green", darkGreen);

            // Act: and back.
            AtcLooks.Apply(application, AtcLook.Classic);

            // Assert
            Assert.Same(ownFirst, merged[0]);
            Assert.Equal(Classic[0], merged[1].Source);
            Assert.Equal(Classic[1], merged[2].Source);
            Assert.Same(ownLast, merged[3]);
            Assert.Equal(Classic[2], Assert.Single(ownLast.MergedDictionaries).Source);
            Assert.Equal(AtcLook.Classic, AtcLooks.GetLook(application.Resources));
            Assert.Equal(AtcLook.Classic, AtcLooks.FindLook(new Border()));
            Assert.Equal(12d, application.FindResource("AtcApps.Font.Size.Content"));
            AssertTheme(application, "Dark.Green", darkGreen);
        });
    }

    /// <summary>
    /// A shown window follows a switch: its controls are drawn with the templates of the new look, in the theme in use,
    /// without binding errors; and with the old ones again after a switch back.
    /// </summary>
    [Fact]
    public Task Apply_draws_a_shown_window_in_the_new_look_and_keeps_the_theme()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_apply_draws_a_shown_window_in_the_new_look_and_keeps_the_theme));

    [Fact]
    public void Inside_apply_draws_a_shown_window_in_the_new_look_and_keeps_the_theme()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        StaRunner.Run(() =>
        {
            // Arrange: the Classic look in Dark.Green, and a window off the screen with a button and a check box.
            using var capture = BindingTraceCapture.Start();
            var application = CreateApplication();

            foreach (var source in Classic)
            {
                application.Resources.MergedDictionaries.Add(Merging(source));
            }

            ThemeManagerHelper.SetThemeAndAccent(application, "Dark.Green");
            var darkGreen = Merging(new Uri(ThemesFolder + "Dark.Green.xaml", UriKind.Absolute));
            var button = new Button { Content = "Button" };
            var checkBox = new CheckBox { Content = "Check box", IsChecked = true };
            var window = ShowOffScreen(new StackPanel { Children = { button, checkBox } });

            try
            {
                Assert.Null(TemplatePart(button, "ElevationBorder"));
                Assert.Equal(new CornerRadius(3), Assert.IsType<ClipBorder>(TemplatePart(button, "Border")).CornerRadius);

                // Act
                AtcLooks.Apply(application, AtcLook.Fluent);
                Settle(window);

                // Assert: the Fluent templates, drawn in Dark.Green.
                Assert.NotNull(TemplatePart(button, "ElevationBorder"));
                Assert.Equal(
                    application.FindResource("AtcApps.Fluent.CornerRadius.Control"),
                    Assert.IsType<ClipBorder>(TemplatePart(button, "Border")).CornerRadius);
                Assert.Same(ImplicitTemplate(application, typeof(Button)), button.Template);
                Assert.Same(ImplicitTemplate(application, typeof(CheckBox)), checkBox.Template);
                Assert.NotNull(TemplatePart(checkBox, "RootBorder"));
                Assert.Equal(BrushColor(darkGreen, "AtcApps.Brushes.Fluent.ControlFillDefault"), BrushColor(button.Background));
                AssertTheme(application, "Dark.Green", darkGreen);
                capture.ThrowIfAny();

                // Act: and back.
                AtcLooks.Apply(application, AtcLook.Classic);
                Settle(window);

                // Assert
                Assert.Null(TemplatePart(button, "ElevationBorder"));
                Assert.Equal(new CornerRadius(3), Assert.IsType<ClipBorder>(TemplatePart(button, "Border")).CornerRadius);
                Assert.Same(ImplicitTemplate(application, typeof(Button)), button.Template);
                Assert.Same(ImplicitTemplate(application, typeof(CheckBox)), checkBox.Template);
                AssertTheme(application, "Dark.Green", darkGreen);
                capture.ThrowIfAny();
            }
            finally
            {
                window.Close();
            }
        });
    }

    /// <summary>
    /// A theme ThemeManager sets is merged beside Atc's dictionaries and stays. A theme merged inside Atc's dictionary
    /// itself goes with it, as the new dictionary brings the default theme: the theme found before is applied again.
    /// </summary>
    [Fact]
    public Task Apply_brings_back_a_theme_merged_inside_a_replaced_dictionary()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_apply_brings_back_a_theme_merged_inside_a_replaced_dictionary));

    [Fact]
    public void Inside_apply_brings_back_a_theme_merged_inside_a_replaced_dictionary()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        StaRunner.Run(() =>
        {
            // Arrange
            var application = CreateApplication();
            var classic = Merging(Classic[0]);
            var darkGreen = Merging(new Uri(ThemesFolder + "Dark.Green.xaml", UriKind.Absolute));
            classic.MergedDictionaries.Add(darkGreen);
            application.Resources.MergedDictionaries.Add(classic);
            Assert.Equal("Dark.Green", ThemeManager.Current.DetectTheme(application)?.Name);

            // Act
            AtcLooks.Apply(application, AtcLook.Fluent);

            // Assert
            Assert.Equal(Fluent[0], application.Resources.MergedDictionaries[0].Source);
            AssertTheme(application, "Dark.Green", darkGreen);
        });
    }

    /// <summary>
    /// An app in the look already keeps the very dictionaries it has, also those merged into Atc's: the Controls and
    /// Components dictionaries of the Fluent look merge their package's Classic dictionary.
    /// </summary>
    [Fact]
    public Task Apply_to_the_current_look_changes_nothing()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_apply_to_the_current_look_changes_nothing));

    [Fact]
    public void Inside_apply_to_the_current_look_changes_nothing()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        StaRunner.Run(() =>
        {
            // Arrange
            var application = CreateApplication();
            var merged = application.Resources.MergedDictionaries;
            merged.Add(new ResourceDictionary { ["Own"] = "own" });

            foreach (var source in Fluent)
            {
                merged.Add(Merging(source));
            }

            var top = merged.ToArray();
            var inControls = merged[2].MergedDictionaries.ToArray();
            var inComponents = merged[3].MergedDictionaries.ToArray();
            var themeChanges = 0;
            ThemeManager.Current.ThemeChanged += (_, _) => themeChanges++;

            // Act
            AtcLooks.Apply(application, AtcLook.Fluent);

            // Assert
            AssertSameDictionaries(top, merged);
            AssertSameDictionaries(inControls, merged[2].MergedDictionaries);
            AssertSameDictionaries(inComponents, merged[3].MergedDictionaries);
            Assert.Equal(0, themeChanges);
        });
    }

    /// <summary>
    /// A loaded view that follows the look swaps its own merged file; an Atc style dictionary the app does not merge
    /// stays unmerged.
    /// </summary>
    [Fact]
    public Task Apply_makes_a_loaded_view_that_follows_the_look_swap_its_own_file()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_apply_makes_a_loaded_view_that_follows_the_look_swap_its_own_file));

    [Fact]
    public void Inside_apply_makes_a_loaded_view_that_follows_the_look_swap_its_own_file()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        StaRunner.Run(() =>
        {
            // Arrange: the app merges only the Theming dictionary; the view, without a parent, finds the app's look.
            var application = CreateApplication();
            application.Resources.MergedDictionaries.Add(Merging(Classic[0]));
            var view = new UserControl();
            view.Resources.MergedDictionaries.Add(Merging(new Uri(ClassicToggles, UriKind.Absolute)));
            AtcLooks.SetFollowLook(view, true);
            view.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
            Assert.Equal(new Uri(ClassicToggles, UriKind.Absolute), Assert.Single(view.Resources.MergedDictionaries).Source);

            // Act
            AtcLooks.Apply(application, AtcLook.Fluent);

            // Assert
            Assert.Equal(new Uri(FluentToggles, UriKind.Absolute), Assert.Single(view.Resources.MergedDictionaries).Source);
            Assert.Equal(Fluent[0], Assert.Single(application.Resources.MergedDictionaries).Source);

            // Act: and back.
            AtcLooks.Apply(application, AtcLook.Classic);

            // Assert
            Assert.Equal(new Uri(ClassicToggles, UriKind.Absolute), Assert.Single(view.Resources.MergedDictionaries).Source);
            Assert.Equal(Classic[0], Assert.Single(application.Resources.MergedDictionaries).Source);
        });
    }

    /// <summary>
    /// An app with none of Atc's style dictionaries, Atc's Bootstrap colours among its own, is left as it is.
    /// </summary>
    [Fact]
    public Task Apply_leaves_an_app_with_no_atc_style_dictionaries_as_it_is()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_apply_leaves_an_app_with_no_atc_style_dictionaries_as_it_is));

    [Fact]
    public void Inside_apply_leaves_an_app_with_no_atc_style_dictionaries_as_it_is()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        StaRunner.Run(() =>
        {
            // Arrange
            var application = CreateApplication();
            var nested = Merging(new Uri(Bootstrap, UriKind.Absolute));
            var outer = new ResourceDictionary { MergedDictionaries = { nested } };
            var merged = application.Resources.MergedDictionaries;
            merged.Add(new ResourceDictionary { ["Own"] = "own" });
            merged.Add(outer);
            var top = merged.ToArray();

            // Act
            AtcLooks.Apply(application, AtcLook.Fluent);

            // Assert
            AssertSameDictionaries(top, merged);
            Assert.Same(nested, Assert.Single(outer.MergedDictionaries));
            Assert.Equal(AtcLook.Classic, AtcLooks.GetLook(application.Resources));
        });
    }

    [Fact]
    public Task Apply_from_another_thread_throws()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_apply_from_another_thread_throws));

    [Fact]
    public void Inside_apply_from_another_thread_throws()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        StaRunner.Run(() =>
        {
            // Arrange
            var application = CreateApplication();
            var classic = Merging(Classic[0]);
            application.Resources.MergedDictionaries.Add(classic);

            // Act
            Exception? exception = null;
            var other = new Thread(() => exception = Record.Exception(() => AtcLooks.Apply(application, AtcLook.Fluent)));
            other.Start();
            other.Join();

            // Assert
            Assert.IsType<InvalidOperationException>(exception);
            Assert.Same(classic, Assert.Single(application.Resources.MergedDictionaries));
        });
    }

    /// <summary>
    /// An open dialog box derived from NiceDialogBox that took the Fluent dialog style follows a switch through its
    /// resource reference, to Classic and back; one made in the Classic look keeps it. A plain NiceDialogBox follows
    /// through its implicit style.
    /// </summary>
    [Fact]
    public Task Apply_an_open_derived_dialog_box_follows_through_its_resource_reference()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_apply_an_open_derived_dialog_box_follows_through_its_resource_reference));

    [Fact]
    public void Inside_apply_an_open_derived_dialog_box_follows_through_its_resource_reference()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        StaRunner.Run(() =>
        {
            // Arrange: Dark, where the Fluent dialog background differs from the Classic one.
            var application = CreateApplication();
            application.Resources.MergedDictionaries.Add(Merging(Fluent[0]));
            ThemeManagerHelper.SetThemeAndAccent(application, "Dark.Blue");
            var fluentBackground = ThemeColor(application, "AtcApps.Colors.Fluent.SolidBackgroundQuarternary");
            var classicBackground = ThemeColor(application, "AtcApps.Colors.ThemeBackground");
            Assert.NotEqual(fluentBackground, classicBackground);

            var dialog = Initialize(new OwnDialogBox());
            var plain = Initialize(new NiceDialogBox());
            var fluentStyle = application.FindResource(DialogStyleKey);
            Assert.Same(fluentStyle, dialog.Style);
            Assert.Equal(fluentBackground, BrushColor(dialog.Background));
            Assert.Equal(fluentBackground, BrushColor(plain.Background));

            // Act
            AtcLooks.Apply(application, AtcLook.Classic);

            // Assert
            Assert.NotSame(fluentStyle, dialog.Style);
            Assert.Equal(classicBackground, BrushColor(dialog.Background));
            Assert.Equal(classicBackground, BrushColor(plain.Background));

            var madeInClassic = Initialize(new OwnDialogBox());

            // Act: and back.
            AtcLooks.Apply(application, AtcLook.Fluent);

            // Assert
            Assert.Same(application.FindResource(DialogStyleKey), dialog.Style);
            Assert.Equal(fluentBackground, BrushColor(dialog.Background));
            Assert.Equal(fluentBackground, BrushColor(plain.Background));
            Assert.Null(madeInClassic.Style);
            Assert.Equal(classicBackground, BrushColor(madeInClassic.Background));
        });
    }

    /// <summary>
    /// A stretched dialog footer in a shown window shares its width only in the Fluent look: Apply measures it anew,
    /// to the Fluent look and back.
    /// </summary>
    [Fact]
    public Task Apply_measures_a_shown_dialog_footer_anew()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_apply_measures_a_shown_dialog_footer_anew));

    [Fact]
    public void Inside_apply_measures_a_shown_dialog_footer_anew()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        StaRunner.Run(() =>
        {
            // Arrange: the Classic look, and a footer stretched by the app with buttons of their own sizes.
            var application = CreateApplication();

            foreach (var source in Classic)
            {
                application.Resources.MergedDictionaries.Add(Merging(source));
            }

            ThemeManagerHelper.SetThemeAndAccent(application, "Light.Blue");
            var first = new Button { Content = "OK" };
            var second = new Button { Content = "Close without saving the changes" };
            var footer = new DialogFooter
            {
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                Items = { first, second },
            };
            var window = ShowOffScreen(footer);

            try
            {
                var classicWidths = (first.ActualWidth, second.ActualWidth);
                Assert.True(second.ActualWidth > first.ActualWidth + 20, $"{classicWidths}");

                // Act
                AtcLooks.Apply(application, AtcLook.Fluent);
                Settle(window);

                // Assert: equal shares of the width.
                Assert.Equal(first.ActualWidth, second.ActualWidth, 1);

                // Act: and back.
                AtcLooks.Apply(application, AtcLook.Classic);
                Settle(window);

                // Assert
                Assert.Equal(classicWidths, (first.ActualWidth, second.ActualWidth));
            }
            finally
            {
                window.Close();
            }
        });
    }

    private static Application CreateApplication()
        => new() { ShutdownMode = ShutdownMode.OnExplicitShutdown };

    private static ResourceDictionary Merging(Uri source)
        => new() { Source = source };

    /// <summary>
    /// The source as an app writes it in XAML, without <c>pack://application:,,,</c>.
    /// </summary>
    private static Uri Relative(Uri source)
        => new(source.OriginalString["pack://application:,,,".Length..], UriKind.Relative);

    /// <summary>
    /// Shows <paramref name="content"/> in a window of the application, off the screen and never activated.
    /// </summary>
    private static Window ShowOffScreen(UIElement content)
    {
        var window = new Window
        {
            WindowStartupLocation = WindowStartupLocation.Manual,
            Left = -10000,
            Top = -10000,
            Width = 400,
            Height = 300,
            ShowActivated = false,
            ShowInTaskbar = false,
            WindowStyle = WindowStyle.None,
            Content = content,
        };

        window.Show();
        Settle(window);
        return window;
    }

    private static void Settle(Window window)
    {
        window.UpdateLayout();
        DispatcherPump.Idle();
        window.UpdateLayout();
    }

    private static object? TemplatePart(
        Control control,
        string name)
        => control.Template?.FindName(name, control);

    /// <summary>
    /// The template the implicit style for <paramref name="type"/> in force now gives, from it or a style it is based on.
    /// </summary>
    private static ControlTemplate? ImplicitTemplate(
        Application application,
        Type type)
    {
        for (var style = application.FindResource(type) as Style; style is not null; style = style.BasedOn)
        {
            if (style.Setters.OfType<Setter>().FirstOrDefault(x => x.Property == Control.TemplateProperty)?.Value is ControlTemplate template)
            {
                return template;
            }
        }

        return null;
    }

    private static T Initialize<T>(T element)
        where T : FrameworkElement
    {
        element.BeginInit();
        element.EndInit();
        return element;
    }

    private static void AssertTheme(
        Application application,
        string themeName,
        ResourceDictionary theme)
    {
        Assert.Equal(themeName, ThemeManager.Current.DetectTheme(application)?.Name);

        foreach (var key in ThemeBrushKeys)
        {
            Assert.Equal(BrushColor(theme, key), BrushColor(application.FindResource(key) as Brush));
        }
    }

    private static void AssertSameDictionaries(
        IReadOnlyList<ResourceDictionary> expected,
        IList<ResourceDictionary> actual)
    {
        Assert.Equal(expected.Count, actual.Count);

        for (var i = 0; i < expected.Count; i++)
        {
            Assert.Same(expected[i], actual[i]);
        }
    }

    private static Color ThemeColor(
        Application application,
        string key)
        => Assert.IsType<Color>(application.FindResource(key));

    private static Color BrushColor(
        ResourceDictionary resources,
        string key)
        => BrushColor(resources[key] as Brush);

    private static Color BrushColor(Brush? brush)
        => Assert.IsType<SolidColorBrush>(brush, exactMatch: false).Color;

    /// <summary>
    /// An app's own dialog box: a class derived from <see cref="NiceDialogBox"/>.
    /// </summary>
    private sealed class OwnDialogBox : NiceDialogBox;
}