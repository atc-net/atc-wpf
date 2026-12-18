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