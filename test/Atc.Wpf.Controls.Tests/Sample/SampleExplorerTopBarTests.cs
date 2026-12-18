namespace Atc.Wpf.Controls.Tests.Sample;

/// <summary>
/// The explorer's top bar above the sample: the "Right to left" check box shows its whole text in either look, and
/// the "Fluent look" check box follows a look the app switches to in code.
/// </summary>
public sealed class SampleExplorerTopBarTests
{
    private const string TreeViewStyleKey = "AtcApps.Styles.TreeView";
    private const string TreeViewItemStyleKey = "AtcApps.Styles.TreeViewItem";

    /// <summary>
    /// The check box keeps the whole of "Right to left", in the Classic and the Fluent look: in a window as wide as
    /// <see cref="SampleMainWindow"/> opens (1600) and wider, beside a sample list of the default width or the widest
    /// (800), and in a maximized window of a 1920 pixel screen at 150 % (1280) beside the narrowest list (350). The place
    /// the top bar gives it is at least as wide as the check box with its whole text, and nothing in the top bar reaches
    /// past the right edge of the sample area.
    /// </summary>
    [StaTheory]
    [InlineData(AtcLook.Classic, 1600, 500)]
    [InlineData(AtcLook.Fluent, 1600, 500)]
    [InlineData(AtcLook.Classic, 1600, 800)]
    [InlineData(AtcLook.Fluent, 1600, 800)]
    [InlineData(AtcLook.Classic, 1280, 350)]
    [InlineData(AtcLook.Fluent, 1280, 350)]
    [InlineData(AtcLook.Classic, 1920, 500)]
    [InlineData(AtcLook.Fluent, 1920, 500)]
    public void The_right_to_left_check_box_shows_its_whole_text(
        AtcLook look,
        double windowWidth,
        double navigationWidth)
    {
        // Arrange
        var explorer = new SampleExplorer { NavigationWidth = navigationWidth };

        // Act
        using var host = OffScreenHost.Show(
            explorer,
            new OffScreenHostOptions { Look = look, Width = windowWidth, Height = 1000 });

        // Assert
        var checkBox = explorer.RightToLeftCheckBox;
        var text = Assert.Single(VisualDescendants(checkBox).OfType<TextBlock>(), x => x.Text == "Right to left");
        var slot = LayoutInformation.GetLayoutSlot(checkBox);
        var clip = LayoutInformation.GetLayoutClip(text);
        var area = (FrameworkElement)VisualTreeHelper.GetParent(explorer.SampleViewer);
        var areaWidth = LayoutInformation.GetLayoutSlot(area).Width - area.Margin.Left - area.Margin.Right;
        FrameworkElement[] topBar =
        [
            explorer.RightToLeftCheckBox,
            explorer.LanguageSelector,
            explorer.ThemeAndAccentSelectors,
            explorer.FluentLookCheckBox,
        ];
        var bounds = topBar.ToDictionary(x => x, x => x.TransformToAncestor(area).TransformBounds(new Rect(x.RenderSize)));
        var layout = string.Join(", ", topBar.Select(x => $"{x.Name} {bounds[x].Left:0.#}-{bounds[x].Right:0.#}"));
        var shown = text.ActualWidth;

        checkBox.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        var needed = checkBox.DesiredSize.Width;

        var clipped = clip is null ? string.Empty : $", clipped to {clip.Bounds.Width:0.#}";
        var where = $"{look}, window {windowWidth}, sample list {navigationWidth}, sample area {areaWidth:0.#}: {layout}";
        Assert.True(
            slot.Width + 0.5 >= needed && clip is null,
            $"{where}. The check box has {slot.Width:0.#} of the {needed:0.#} it needs for its whole text (the text is {shown:0.#} wide{clipped}).");
        Assert.True(
            topBar.All(x => bounds[x].Left >= -0.5 && bounds[x].Right <= areaWidth + 0.5),
            $"{where}. A part of the top bar reaches past the sample area.");
    }

    /// <summary>
    /// The app's look switched in code after the explorer has loaded (<see cref="AtcLooks.Apply"/>, as a settings page
    /// or a test does it): the "Fluent look" check box shows the new look and the sample trees take its tree styles,
    /// without switching the look again; no binding errors.
    /// </summary>
    [Fact]
    public Task The_fluent_look_check_box_follows_a_look_the_app_switches_to_in_code()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_the_fluent_look_check_box_follows_a_look_the_app_switches_to_in_code));

    [Fact]
    public void Inside_the_fluent_look_check_box_follows_a_look_the_app_switches_to_in_code()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        StaRunner.Run(() =>
        {
            // Arrange: a Classic app, the explorer shown with the app's styles.
            using var capture = BindingTraceCapture.Start();
            var application = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            SampleApplicationRules.MergeStyleDictionaries(application.Resources, AtcLook.Classic);
            var explorer = new SampleExplorer();
            explorer.Categories.Add(new SampleCategory { Key = "Wpf", Header = "Wpf", TreeType = typeof(LettersTreeView) });
            using var host = OffScreenHost.Show(
                explorer,
                new OffScreenHostOptions { IncludeAtcStyles = false, Width = 1600, Height = 1000 });
            var checkBox = explorer.FluentLookCheckBox;
            Assert.False(checkBox.IsChecked);
            Assert.True(checkBox.IsEnabled);

            // Act
            AtcLooks.Apply(application, AtcLook.Fluent);
            host.Settle();

            // Assert
            Assert.Equal(AtcLook.Fluent, AtcLooks.GetLook(application.Resources));
            Assert.True(checkBox.IsChecked);
            Assert.True(checkBox.IsEnabled);
            AssertTreesStyledByTheApp(application, explorer);
            capture.ThrowIfAny();

            // Act: and back.
            AtcLooks.Apply(application, AtcLook.Classic);
            host.Settle();

            // Assert
            Assert.Equal(AtcLook.Classic, AtcLooks.GetLook(application.Resources));
            Assert.False(checkBox.IsChecked);
            AssertTreesStyledByTheApp(application, explorer);
            capture.ThrowIfAny();
        });
    }

    /// <summary>
    /// A look the user picks with the check box after one switched in code: the check box still switches the app, and
    /// the app keeps the look it was switched to.
    /// </summary>
    [Fact]
    public Task The_fluent_look_check_box_still_switches_the_app_after_a_switch_in_code()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_the_fluent_look_check_box_still_switches_the_app_after_a_switch_in_code));

    [Fact]
    public void Inside_the_fluent_look_check_box_still_switches_the_app_after_a_switch_in_code()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        StaRunner.Run(() =>
        {
            // Arrange: a Classic app switched to Fluent in code while the explorer is shown.
            var application = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            SampleApplicationRules.MergeStyleDictionaries(application.Resources, AtcLook.Classic);
            var explorer = new SampleExplorer();
            explorer.Categories.Add(new SampleCategory { Key = "Wpf", Header = "Wpf", TreeType = typeof(LettersTreeView) });
            using var host = OffScreenHost.Show(
                explorer,
                new OffScreenHostOptions { IncludeAtcStyles = false, Width = 1600, Height = 1000 });
            AtcLooks.Apply(application, AtcLook.Fluent);
            host.Settle();
            var toggle = Assert.IsAssignableFrom<IToggleProvider>(
                UIElementAutomationPeer.CreatePeerForElement(explorer.FluentLookCheckBox).GetPattern(PatternInterface.Toggle));

            // Act: unticked as a user or a UI test does it.
            toggle.Toggle();
            host.Settle();

            // Assert
            Assert.False(explorer.FluentLookCheckBox.IsChecked);
            Assert.Equal(AtcLook.Classic, AtcLooks.GetLook(application.Resources));
            AssertTreesStyledByTheApp(application, explorer);
        });
    }

    private static IEnumerable<DependencyObject> VisualDescendants(
        DependencyObject parent)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            yield return child;

            foreach (var descendant in VisualDescendants(child))
            {
                yield return descendant;
            }
        }
    }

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