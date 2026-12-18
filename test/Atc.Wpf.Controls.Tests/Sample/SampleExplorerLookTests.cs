namespace Atc.Wpf.Controls.Tests.Sample;

/// <summary>
/// The "Fluent look" check box of the sample shell: it shows the app's look when the explorer loads, and switches the
/// app between the Classic and the Fluent look while it runs. The application is the process's, so these tests run in
/// processes of their own.
/// </summary>
public sealed class SampleExplorerLookTests
{
    private const string TreeViewStyleKey = "AtcApps.Styles.TreeView";
    private const string TreeViewItemStyleKey = "AtcApps.Styles.TreeViewItem";

    [Fact]
    public Task The_fluent_look_check_box_shows_the_apps_look_when_the_explorer_loads()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_the_fluent_look_check_box_shows_the_apps_look_when_the_explorer_loads));

    [Fact]
    public void Inside_the_fluent_look_check_box_shows_the_apps_look_when_the_explorer_loads()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        var (inClassic, inFluent, isEnabled) = StaRunner.Run(() =>
        {
            // Arrange
            var application = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            SampleApplicationRules.MergeStyleDictionaries(application.Resources, AtcLook.Classic);

            // Act
            var classicExplorer = Load(new SampleExplorer());

            application.Resources.MergedDictionaries.Clear();
            SampleApplicationRules.MergeStyleDictionaries(application.Resources, AtcLook.Fluent);
            var fluentExplorer = Load(new SampleExplorer());

            return (
                classicExplorer.FluentLookCheckBox.IsChecked,
                fluentExplorer.FluentLookCheckBox.IsChecked,
                fluentExplorer.FluentLookCheckBox.IsEnabled);
        });

        // Assert
        Assert.False(inClassic);
        Assert.True(inFluent);
        Assert.True(isEnabled);
    }

    [Fact]
    public Task Ticking_the_fluent_look_check_box_switches_the_app_and_unticking_switches_it_back()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_ticking_the_fluent_look_check_box_switches_the_app_and_unticking_switches_it_back));

    [Fact]
    public void Inside_ticking_the_fluent_look_check_box_switches_the_app_and_unticking_switches_it_back()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        StaRunner.Run(() =>
        {
            // Arrange
            var application = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            SampleApplicationRules.MergeStyleDictionaries(application.Resources, AtcLook.Classic);
            var explorer = new SampleExplorer();
            explorer.Categories.Add(new SampleCategory { Key = "Wpf", Header = "Wpf", TreeType = typeof(LettersTreeView) });
            Load(explorer);

            // Ticked as a user or a UI test does it, through UI Automation's Toggle.
            var checkBox = explorer.FluentLookCheckBox;
            var toggle = Assert.IsAssignableFrom<IToggleProvider>(
                UIElementAutomationPeer.CreatePeerForElement(checkBox).GetPattern(PatternInterface.Toggle));
            Assert.False(checkBox.IsChecked);

            // Act
            toggle.Toggle();

            // Assert
            Assert.True(checkBox.IsChecked);
            Assert.Equal(AtcLooks.GetStyleDictionaries(AtcLook.Fluent), MergedSources(application));
            Assert.Equal(AtcLook.Fluent, AtcLooks.GetLook(application.Resources));
            AssertTreesStyledByTheApp(application, explorer);

            // Act: and back.
            toggle.Toggle();

            // Assert
            Assert.False(checkBox.IsChecked);
            Assert.Equal(AtcLooks.GetStyleDictionaries(AtcLook.Classic), MergedSources(application));
            Assert.Equal(AtcLook.Classic, AtcLooks.GetLook(application.Resources));
            AssertTreesStyledByTheApp(application, explorer);
        });
    }

    /// <summary>
    /// A real explorer in a shown window: the check box switches the window it is in, is drawn again by the switch it
    /// makes in its own Checked handler, and stays checked and enabled; no binding errors.
    /// </summary>
    [Fact]
    public Task Ticking_the_check_box_of_a_shown_explorer_draws_its_window_in_the_fluent_look_and_back()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_ticking_the_check_box_of_a_shown_explorer_draws_its_window_in_the_fluent_look_and_back));

    [Fact]
    public void Inside_ticking_the_check_box_of_a_shown_explorer_draws_its_window_in_the_fluent_look_and_back()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        StaRunner.Run(() =>
        {
            // Arrange
            using var capture = BindingTraceCapture.Start();
            var application = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            SampleApplicationRules.MergeStyleDictionaries(application.Resources, AtcLook.Classic);
            var explorer = new SampleExplorer();
            explorer.Categories.Add(new SampleCategory { Key = "Wpf", Header = "Wpf", TreeType = typeof(LettersTreeView) });
            var window = ShowOffScreen(explorer);

            try
            {
                var checkBox = explorer.FluentLookCheckBox;
                var toggle = Assert.IsAssignableFrom<IToggleProvider>(
                    UIElementAutomationPeer.CreatePeerForElement(checkBox).GetPattern(PatternInterface.Toggle));
                Assert.False(checkBox.IsChecked);
                Assert.True(checkBox.IsEnabled);
                Assert.Same(ImplicitTemplate(application, typeof(CheckBox)), checkBox.Template);
                capture.ThrowIfAny();

                // Act
                toggle.Toggle();
                Settle(window);

                // Assert
                Assert.Equal(AtcLook.Fluent, AtcLooks.GetLook(application.Resources));
                Assert.True(checkBox.IsChecked);
                Assert.True(checkBox.IsEnabled);
                Assert.Same(ImplicitTemplate(application, typeof(CheckBox)), checkBox.Template);
                Assert.Equal(AtcLook.Fluent, AtcLooks.FindLook(checkBox));
                AssertTreesStyledByTheApp(application, explorer);
                capture.ThrowIfAny();

                // Act: and back.
                toggle.Toggle();
                Settle(window);

                // Assert
                Assert.Equal(AtcLook.Classic, AtcLooks.GetLook(application.Resources));
                Assert.False(checkBox.IsChecked);
                Assert.True(checkBox.IsEnabled);
                Assert.Same(ImplicitTemplate(application, typeof(CheckBox)), checkBox.Template);
                Assert.Equal(AtcLook.Classic, AtcLooks.FindLook(checkBox));
                AssertTreesStyledByTheApp(application, explorer);
                capture.ThrowIfAny();
            }
            finally
            {
                window.Close();
            }
        });
    }

    /// <summary>
    /// The category tabs' texts after a look switch and then a theme switch, as the owner of an app switches them: each
    /// text has the color the tab's current template gives it and stays readable on the theme's background, also when
    /// the app started dark and is switched to light after the look switch, and after switching back.
    /// </summary>
    [Fact]
    public Task The_category_tab_texts_follow_the_look_and_then_the_theme()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_the_category_tab_texts_follow_the_look_and_then_the_theme));

    [Fact]
    public void Inside_the_category_tab_texts_follow_the_look_and_then_the_theme()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        StaRunner.Run(() =>
        {
            // Arrange: a Classic app in the Dark theme.
            using var capture = BindingTraceCapture.Start();
            var application = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            SampleApplicationRules.MergeStyleDictionaries(application.Resources, AtcLook.Classic);
            Atc.Wpf.Theming.Helpers.ThemeManagerHelper.SetThemeAndAccent(application, "Dark.Blue");
            var explorer = new SampleExplorer();
            explorer.Categories.Add(new SampleCategory { Key = "Wpf", Header = "Wpf", TreeType = typeof(LettersTreeView) });
            explorer.Categories.Add(new SampleCategory { Key = "Wpf.Controls", Header = "Wpf.Controls", TreeType = typeof(LettersTreeView) });
            explorer.Categories.Add(new SampleCategory { Key = "Wpf.Components", Header = "Wpf.Components", TreeType = typeof(LettersTreeView) });
            var window = ShowOffScreen(explorer);
            window.SetResourceReference(Control.BackgroundProperty, "AtcApps.Brushes.ThemeBackground");

            try
            {
                var toggle = Assert.IsAssignableFrom<IToggleProvider>(
                    UIElementAutomationPeer.CreatePeerForElement(explorer.FluentLookCheckBox).GetPattern(PatternInterface.Toggle));
                var lines = new List<string>();

                void Check(string step)
                {
                    Settle(window);
                    var background = ((SolidColorBrush)application.FindResource("AtcApps.Brushes.ThemeBackground")).Color;

                    foreach (var tab in explorer.CategoryTabControl.Items.OfType<TabItem>())
                    {
                        var header = (Panel)tab.Header;
                        var text = header.Children.OfType<TextBlock>().First();
                        var contentSite = (FrameworkElement)tab.Template.FindName("ContentSite", tab);
                        var source = BindingOperations.GetBindingExpression(header, TextElement.ForegroundProperty)?.ResolvedSource;

                        if (!ReferenceEquals(source, contentSite))
                        {
                            lines.Add($"{step}, {text.Text}: the text's color comes from {(source is null ? "nothing" : "an element that is not the tab's ContentSite")}");
                        }

                        var color = ((SolidColorBrush)text.Foreground).Color;
                        var templateColor = ((SolidColorBrush)TextElement.GetForeground(contentSite)).Color;
                        if (color != templateColor)
                        {
                            lines.Add($"{step}, {text.Text}: {color} where the tab's template gives {templateColor}");
                        }

                        // A tab that is not selected: 3 is the least for text that is meant to be read (the Classic
                        // look's gray has 4.2 in the Dark theme). A selected tab has the accent color in the Classic look.
                        var contrast = ContrastRatio(Over(background, color), background);
                        if (!tab.IsSelected && contrast < 3)
                        {
                            lines.Add($"{step}, {text.Text}: {color} on {background} has a contrast of {contrast:0.0}");
                        }
                    }
                }

                // Act and assert
                Check("Classic, Dark");
                toggle.Toggle();
                Check("Fluent, Dark");
                Atc.Wpf.Theming.Helpers.ThemeManagerHelper.SetThemeAndAccent(application, "Light.Blue");
                Check("Fluent, then Light");
                Atc.Wpf.Theming.Helpers.ThemeManagerHelper.SetThemeAndAccent(application, "Dark.Blue");
                Check("Fluent, then Dark");
                toggle.Toggle();
                Check("Classic again, Dark");
                Atc.Wpf.Theming.Helpers.ThemeManagerHelper.SetThemeAndAccent(application, "Light.Blue");
                Check("Classic again, then Light");

                Assert.True(lines.Count == 0, string.Join(Environment.NewLine, lines));
                capture.ThrowIfAny();
            }
            finally
            {
                window.Close();
            }
        });
    }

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
            Width = 1400,
            Height = 900,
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

    /// <summary>
    /// Raises Loaded as WPF does when the explorer is shown; without a parent it finds the application's resources.
    /// </summary>
    private static SampleExplorer Load(SampleExplorer explorer)
    {
        explorer.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
        return explorer;
    }

    /// <summary>
    /// <paramref name="color"/>, which may be see-through, as it shows on <paramref name="background"/>.
    /// </summary>
    private static Color Over(
        Color background,
        Color color)
    {
        var alpha = color.A / 255d;
        return Color.FromRgb(
            (byte)System.Math.Round((color.R * alpha) + (background.R * (1 - alpha))),
            (byte)System.Math.Round((color.G * alpha) + (background.G * (1 - alpha))),
            (byte)System.Math.Round((color.B * alpha) + (background.B * (1 - alpha))));
    }

    private static double ContrastRatio(
        Color a,
        Color b)
    {
        var lighter = System.Math.Max(RelativeLuminance(a), RelativeLuminance(b));
        var darker = System.Math.Min(RelativeLuminance(a), RelativeLuminance(b));
        return (lighter + 0.05) / (darker + 0.05);
    }

    private static double RelativeLuminance(Color color)
        => (0.2126 * Linear(color.R)) +
           (0.7152 * Linear(color.G)) +
           (0.0722 * Linear(color.B));

    private static double Linear(byte channel)
    {
        var value = channel / 255d;
        return value <= 0.03928
            ? value / 12.92
            : System.Math.Pow((value + 0.055) / 1.055, 2.4);
    }

    private static List<Uri?> MergedSources(Application application)
        => application.Resources.MergedDictionaries.Select(x => x.Source).ToList();

    /// <summary>
    /// The sample trees and their items have the tree styles of the app's look in force now.
    /// </summary>
    private static void AssertTreesStyledByTheApp(
        Application application,
        SampleExplorer explorer)
    {
        Assert.Same(application.FindResource(TreeViewStyleKey), Assert.Single(explorer.SampleTreeViews).Style);

        var itemStyle = application.FindResource(TreeViewItemStyleKey);
        Assert.Same(itemStyle, Assert.IsType<Style>(explorer.TreePanel.Resources[typeof(TreeViewItem)]).BasedOn);
        Assert.Same(itemStyle, Assert.IsType<Style>(explorer.TreePanel.Resources[typeof(SampleTreeViewItem)]).BasedOn);
    }

    private sealed class LettersTreeView : TreeView
    {
        public LettersTreeView()
        {
            var category = new TreeViewItem { Header = "Letters" };
            category.Items.Add(new SampleTreeViewItem { Header = "Alpha", SamplePath = "A.AlphaView" });
            Items.Add(category);
        }
    }
}