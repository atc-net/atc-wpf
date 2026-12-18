namespace Atc.Wpf.Controls.Tests.Sample;

[Collection(nameof(PackResourceTestGroup))]
public sealed class SampleExplorerTests : WpfTestBase
{
    [Fact]
    public void SampleExplorerIds_NameTabsAndTrees()
    {
        Assert.Equal("TabWpfUI", SampleExplorerIds.Tab("WpfUI"));
        Assert.Equal("StvSamplesWpfUI", SampleExplorerIds.Tree("WpfUI"));
        Assert.Equal("TbSampleFilter", SampleExplorerIds.FilterTextBox);
        Assert.Equal("SamplesTabControl", SampleExplorerIds.TabControl);
        Assert.Equal("SampleRightToLeft", SampleExplorerIds.RightToLeftCheckBox);
        Assert.Equal("SampleFluentLook", SampleExplorerIds.FluentLookCheckBox);
        Assert.Equal("RailWpfUI", SampleExplorerIds.RailCategory("WpfUI"));
        Assert.Equal("SampleNavigationToggle", SampleExplorerIds.NavigationToggle);
        Assert.Equal("SampleNavigationPanel", SampleExplorerIds.NavigationPanel);
        Assert.Equal("SampleNavigationSplitter", SampleExplorerIds.NavigationSplitter);
        Assert.Equal("SampleNavigationRail", SampleExplorerIds.NavigationRail);
        Assert.Equal("SampleRailToggle", SampleExplorerIds.RailToggle);
        Assert.Equal("SampleRailFilter", SampleExplorerIds.RailFilterButton);
        Assert.Equal("SampleExpandAll", SampleExplorerIds.ExpandAllToggle);
    }

    [StaFact]
    public void BuildCategories_CreatesATabAndATreePerCategory_InOrder()
    {
        var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)), ("WpfUI", typeof(BetaTreeView)));

        sut.BuildCategories();

        Assert.Equal(2, sut.SampleTreeViews.Count);
        Assert.IsType<AlphaTreeView>(sut.SampleTreeViews[0]);
        Assert.IsType<BetaTreeView>(sut.SampleTreeViews[1]);
        Assert.Equal(
            ["StvSamplesWpf", "StvSamplesWpfUI"],
            sut.SampleTreeViews.Select(AutomationProperties.GetAutomationId).ToArray());
        Assert.Equal(
            ["TabWpf", "TabWpfUI"],
            sut.CategoryTabs.Select(AutomationProperties.GetAutomationId).ToArray());
    }

    [StaFact]
    public void BuildCategories_TreeTypeNotATreeView_Throws()
    {
        var sut = CreateExplorer(("WpfUI", typeof(NotATree)));

        var exception = Assert.Throws<InvalidOperationException>(sut.BuildCategories);

        Assert.Contains("WpfUI", exception.Message, StringComparison.Ordinal);
        Assert.Contains(nameof(NotATree), exception.Message, StringComparison.Ordinal);
    }

    [StaFact]
    public void BuildCategories_DuplicateKey_Throws()
    {
        var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)), ("Wpf", typeof(BetaTreeView)));

        var exception = Assert.Throws<InvalidOperationException>(sut.BuildCategories);

        Assert.Contains("Wpf", exception.Message, StringComparison.Ordinal);
    }

    [StaFact]
    public void SelectingASample_SendsSampleItemMessage_AndSelectsItsTab()
    {
        var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)), ("WpfUI", typeof(BetaTreeView)));
        SampleItemMessage? sent = null;
        sut.SendSampleItemMessage = message => sent = message;
        sut.BuildCategories();

        var item = sut.SampleTreeViews[1].Items.OfType<TreeViewItem>().First().Items.OfType<SampleTreeViewItem>().First();
        item.IsSelected = true;

        Assert.NotNull(sent);
        Assert.Equal("Beta", sent.Header);
        Assert.Equal("B.BetaView", sent.SampleItemPath);
        Assert.True(sut.CategoryTabs[1].IsSelected);
    }

    [StaFact]
    public void SelectingATab_ShowsOnlyItsTree()
    {
        var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)), ("WpfUI", typeof(BetaTreeView)));
        sut.BuildCategories();

        sut.CategoryTabs[1].IsSelected = true;

        Assert.Equal(Visibility.Collapsed, sut.SampleTreeViews[0].Visibility);
        Assert.Equal(Visibility.Visible, sut.SampleTreeViews[1].Visibility);
    }

    [StaFact]
    public void FilterText_SetsTheTabBadgesToTheMatchCount()
    {
        var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)), ("WpfUI", typeof(BetaTreeView)));
        sut.BuildCategories();

        sut.FilterTextBox.Text = "Alpha";

        Assert.Equal(1, sut.CategoryBadges[0].BadgeContent);
        Assert.Null(sut.CategoryBadges[1].BadgeContent);
        Assert.Equal(Visibility.Collapsed, sut.SampleTreeViews[1].Items.OfType<TreeViewItem>().First().Visibility);

        sut.FilterTextBox.Text = string.Empty;

        Assert.Null(sut.CategoryBadges[0].BadgeContent);
    }

    [StaFact]
    public void FilterText_DeselectsTheTab_AndShowsAllTrees()
    {
        var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)), ("WpfUI", typeof(BetaTreeView)));
        sut.BuildCategories();
        sut.CategoryTabs[1].IsSelected = true;

        sut.FilterTextBox.Text = "Alpha";

        Assert.False(sut.CategoryTabs[1].IsSelected);
        Assert.Equal(Visibility.Visible, sut.SampleTreeViews[0].Visibility);
        Assert.Equal(Visibility.Visible, sut.SampleTreeViews[1].Visibility);
    }

    [StaFact]
    public void CategoryItemStyle_DoesNotReachHostedSamplePages()
    {
        var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)));

        sut.BuildCategories();

        Assert.False(sut.Resources.Contains(typeof(TreeViewItem)));
        Assert.True(sut.TreePanel.Resources.Contains(typeof(TreeViewItem)));
        Assert.True(sut.TreePanel.Resources.Contains(typeof(SampleTreeViewItem)));
    }

    [StaFact]
    public void BuildCategories_BasesTheItemStylesOnTheAtcStyleFoundThen()
    {
        var baseStyle = new Style(typeof(TreeViewItem));
        var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)));
        sut.Resources["AtcApps.Styles.TreeViewItem"] = baseStyle;

        sut.BuildCategories();

        Assert.Same(baseStyle, ((Style)sut.TreePanel.Resources[typeof(TreeViewItem)]).BasedOn);
        Assert.Same(baseStyle, ((Style)sut.TreePanel.Resources[typeof(SampleTreeViewItem)]).BasedOn);
    }

    /// <summary>
    /// The selectors reserve an (empty) validation row under their drop-downs; without hiding it the drop-downs sit
    /// above the middle of the row and the vertically centred "Right to left" check box looks lower.
    /// </summary>
    [StaFact]
    public void HeaderSelectors_HideTheirValidationArea_SoTheyLineUpWithTheRightToLeftCheckBox()
    {
        var sut = new SampleExplorer();

        Assert.True(sut.LanguageSelector.HideAreas.HasFlag(Atc.Wpf.Forms.LabelControlHideAreasType.Validation));
        Assert.True(sut.ThemeAndAccentSelectors.HideAreas.HasFlag(Atc.Wpf.Forms.LabelControlHideAreasType.Validation));
        Assert.Equal(VerticalAlignment.Center, sut.RightToLeftCheckBox.VerticalAlignment);
        Assert.Equal(VerticalAlignment.Center, sut.LanguageSelector.VerticalAlignment);
        Assert.Equal(VerticalAlignment.Center, sut.ThemeAndAccentSelectors.VerticalAlignment);
        Assert.Equal(VerticalAlignment.Center, sut.FluentLookCheckBox.VerticalAlignment);
    }

    [StaFact]
    public void TheFluentLookCheckBox_StandsBesideTheThemeSelectors_WithItsAutomationId()
    {
        var sut = new SampleExplorer();

        Assert.Equal(SampleExplorerIds.FluentLookCheckBox, AutomationProperties.GetAutomationId(sut.FluentLookCheckBox));
        Assert.Equal("Fluent look", sut.FluentLookCheckBox.Content);
        var topBar = Assert.IsAssignableFrom<Panel>(sut.ThemeAndAccentSelectors.Parent);
        Assert.Same(topBar, sut.FluentLookCheckBox.Parent);
        Assert.Equal(topBar.Children.IndexOf(sut.ThemeAndAccentSelectors) + 1, topBar.Children.IndexOf(sut.FluentLookCheckBox));
    }

    /// <summary>
    /// The check box switches the application's look; without an application on its thread there is none to switch.
    /// </summary>
    [StaFact]
    public void WithoutAnApplication_TheFluentLookCheckBox_IsDisabled()
    {
        Assert.SkipWhen(Application.Current is not null, "An Application exists in this test host.");

        var sut = new SampleExplorer();
        sut.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));

        Assert.False(sut.FluentLookCheckBox.IsEnabled);
        Assert.False(sut.FluentLookCheckBox.IsChecked);
    }

    [StaFact]
    public void StatusText_IsShownInTheStatusBar()
    {
        var sut = new SampleExplorer { StatusText = "Offline sample data" };

        Assert.Equal("Offline sample data", sut.StatusTextBlock.Text);
    }

    [StaFact]
    public void TheSampleList_IsExpanded_AtItsWidth_ByDefault()
    {
        var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)));

        Assert.True(sut.IsNavigationExpanded);
        Assert.Equal(500, sut.NavigationColumnWidth);
        Assert.Equal(Visibility.Visible, sut.NavigationHost.Visibility);
        Assert.Equal(Visibility.Collapsed, sut.NavigationRail.Visibility);
    }

    [StaFact]
    public void Collapsing_ShowsTheRail_AndHidesTheList_AndExpandingBringsItBackAtItsWidth()
    {
        var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)));
        sut.NavigationWidth = 420;

        sut.ToggleNavigation();

        Assert.False(sut.IsNavigationExpanded);
        Assert.Equal(SampleExplorer.RailWidth, sut.NavigationColumnWidth);
        Assert.Equal(Visibility.Visible, sut.NavigationRail.Visibility);
        Assert.Equal(Visibility.Collapsed, sut.NavigationHost.Visibility);

        sut.ToggleNavigation();

        Assert.True(sut.IsNavigationExpanded);
        Assert.Equal(420, sut.NavigationColumnWidth);
        Assert.Equal(Visibility.Collapsed, sut.NavigationRail.Visibility);
    }

    [StaFact]
    public void BothToggles_FollowTheState_AndSetIt()
    {
        var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)));

        sut.IsNavigationExpanded = false;

        Assert.False(sut.NavigationToggle.IsOn);
        Assert.False(sut.RailToggle.IsOn);
        sut.RailToggle.IsOn = true;
        Assert.True(sut.IsNavigationExpanded);
    }

    [StaFact]
    public void TheRail_HasAButtonPerCategory_ThatShowsWhichIsSelected()
    {
        var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)), ("WpfUI", typeof(BetaTreeView)));
        sut.BuildCategories();

        Assert.Equal(
            ["RailWpf", "RailWpfUI"],
            sut.RailCategories.Select(AutomationProperties.GetAutomationId).ToArray());

        sut.CategoryTabs[1].IsSelected = true;

        Assert.False(sut.RailCategories[0].IsChecked);
        Assert.True(sut.RailCategories[1].IsChecked);
    }

    [StaFact]
    public void ARailCategory_SelectsItsTab_AndOpensTheListOverTheSample_AndASecondClickClosesIt()
    {
        var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)), ("WpfUI", typeof(BetaTreeView)));
        sut.BuildCategories();
        sut.IsNavigationExpanded = false;

        Click(sut.RailCategories[1]);

        Assert.True(sut.IsNavigationPeekOpen);
        Assert.True(sut.CategoryTabs[1].IsSelected);
        Assert.True(sut.RailCategories[1].IsChecked);
        Assert.Equal(Visibility.Visible, sut.NavigationHost.Visibility);
        Assert.Equal(1, Grid.GetColumn(sut.NavigationHost));
        Assert.Equal(2, Grid.GetColumnSpan(sut.NavigationHost));
        Assert.Equal(sut.NavigationWidth, sut.NavigationHost.Width);
        Assert.Equal(SampleExplorer.RailWidth, sut.NavigationColumnWidth);

        Click(sut.RailCategories[1]);

        Assert.False(sut.IsNavigationPeekOpen);
        Assert.Equal(Visibility.Collapsed, sut.NavigationHost.Visibility);
        Assert.True(sut.RailCategories[1].IsChecked);
    }

    [StaFact]
    public void Expanding_WhileTheListIsOpenOverTheSample_DocksIt()
    {
        var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)));
        sut.BuildCategories();
        sut.IsNavigationExpanded = false;
        sut.OpenNavigationPeek();

        sut.NavigationToggle.IsOn = true;

        Assert.False(sut.IsNavigationPeekOpen);
        Assert.Equal(0, Grid.GetColumn(sut.NavigationHost));
        Assert.Equal(1, Grid.GetColumnSpan(sut.NavigationHost));
        Assert.True(double.IsNaN(sut.NavigationHost.Width));
    }

    [StaFact]
    public void TheListOpensOverTheSample_OnlyWhenCollapsed()
    {
        var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)));

        sut.OpenNavigationPeek();

        Assert.False(sut.IsNavigationPeekOpen);
    }

    [StaTheory]
    [InlineData(200, false, 500)]
    [InlineData(349, false, 500)]
    [InlineData(350, true, 350)]
    [InlineData(620, true, 620)]
    [InlineData(2000, true, 800)]
    public void DraggingTheSplitter_BelowTheMinimumCollapses_OtherwiseSetsTheWidth(
        double draggedTo,
        bool isExpanded,
        double width)
    {
        var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)));

        sut.ApplySplitterWidth(draggedTo);

        Assert.Equal(isExpanded, sut.IsNavigationExpanded);
        Assert.Equal(width, sut.NavigationWidth);
        Assert.Equal(isExpanded ? width : SampleExplorer.RailWidth, sut.NavigationColumnWidth);
    }

    [StaFact]
    public void DraggingTheRailWide_ExpandsTheList()
    {
        var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)));
        sut.IsNavigationExpanded = false;

        sut.ApplySplitterWidth(450);

        Assert.True(sut.IsNavigationExpanded);
        Assert.Equal(450, sut.NavigationColumnWidth);
    }

    [StaFact]
    public void TheLayout_IsRememberedInTheSettingsFile_AndReadBack()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"SampleExplorer-{Guid.NewGuid():N}");
        var path = Path.Combine(directory, "layout.json");

        try
        {
            var first = CreateExplorer(("Wpf", typeof(AlphaTreeView)));
            first.LayoutSettingsPath = path;
            first.LoadNavigationLayout();
            first.ApplySplitterWidth(640);
            first.IsNavigationExpanded = false;

            Assert.True(File.Exists(path));

            var second = CreateExplorer(("Wpf", typeof(AlphaTreeView)));
            second.LayoutSettingsPath = path;
            second.LoadNavigationLayout();

            Assert.False(second.IsNavigationExpanded);
            Assert.Equal(640, second.NavigationWidth);
            Assert.Equal(SampleExplorer.RailWidth, second.NavigationColumnWidth);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [StaFact]
    public void ABrokenOrMissingSettingsFile_LeavesTheDefaultLayout()
    {
        var path = Path.Combine(Path.GetTempPath(), $"SampleExplorer-{Guid.NewGuid():N}.json");

        try
        {
            File.WriteAllText(path, "{ not json");
            var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)));
            sut.LayoutSettingsPath = path;

            sut.LoadNavigationLayout();

            Assert.True(sut.IsNavigationExpanded);
            Assert.Equal(500, sut.NavigationWidth);
            Assert.Null(SampleExplorerLayout.Load(path + ".missing"));
            Assert.Null(SampleExplorerLayout.Load(path: null));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [StaFact]
    public void ARememberedWidthOutOfRange_IsClamped()
    {
        var path = Path.Combine(Path.GetTempPath(), $"SampleExplorer-{Guid.NewGuid():N}.json");

        try
        {
            SampleExplorerLayout.Save(path, new SampleExplorerLayout(IsNavigationExpanded: true, NavigationWidth: 5000));
            var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)));
            sut.LayoutSettingsPath = path;

            sut.LoadNavigationLayout();

            Assert.Equal(SampleExplorer.MaximumNavigationWidth, sut.NavigationWidth);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [StaFact]
    public void TheExpandAllToggle_CollapsesAndExpandsEveryTree()
    {
        var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)), ("WpfUI", typeof(BetaTreeView)));
        sut.BuildCategories();
        var categories = sut.SampleTreeViews.SelectMany(x => x.Items.OfType<TreeViewItem>()).ToList();

        Assert.True(sut.ExpandAllToggle.IsOn);
        Assert.Equal(IconToggleKind.ExpandAll, sut.ExpandAllToggle.Kind);

        sut.ExpandAllToggle.IsOn = false;
        Click(sut.ExpandAllToggle);

        Assert.All(categories, x => Assert.False(x.IsExpanded));

        sut.ExpandAllToggle.IsOn = true;
        Click(sut.ExpandAllToggle);

        Assert.All(categories, x => Assert.True(x.IsExpanded));
    }

    [StaFact]
    public void TheSampleListToggles_UseTheSidePanelPair()
    {
        var sut = CreateExplorer(("Wpf", typeof(AlphaTreeView)));

        Assert.Equal(IconToggleKind.SidePanel, sut.NavigationToggle.Kind);
        Assert.Equal(IconToggleKind.SidePanel, sut.RailToggle.Kind);
        Assert.Same(NavigationIcons.ChevronsLeft, sut.NavigationToggle.ActualIcon);
        sut.IsNavigationExpanded = false;
        Assert.Same(NavigationIcons.ChevronsRight, sut.RailToggle.ActualIcon);
    }

    /// <summary>
    /// The trees' own scroll viewers took the mouse wheel, so only dragging the scroll bar scrolled the sample list.
    /// </summary>
    [StaFact]
    public void TheMouseWheel_OverATree_ScrollsTheListTheTreesAreStackedIn()
    {
        var tree = new LongTreeView();
        var panel = new StackPanel();
        panel.Children.Add(tree);
        var scrollViewer = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = panel };
        panel.PreviewMouseWheel += (_, e) => SampleExplorer.ScrollWithMouseWheel(scrollViewer, e);
        var window = new Window
        {
            Content = scrollViewer,
            Width = 400,
            Height = 300,
            Left = -10000,
            Top = -10000,
            WindowStyle = WindowStyle.None,
            ShowInTaskbar = false,
            ShowActivated = false,
        };

        try
        {
            window.Show();
            ((TreeViewItem)tree.Items[0]!).IsExpanded = true;
            window.UpdateLayout();
            var wheel = new MouseWheelEventArgs(Mouse.PrimaryDevice, Environment.TickCount, -120)
            {
                RoutedEvent = UIElement.PreviewMouseWheelEvent,
            };

            ((TreeViewItem)tree.Items[0]!).RaiseEvent(wheel);
            window.UpdateLayout();

            Assert.True(wheel.Handled);
            Assert.True(scrollViewer.VerticalOffset > 0, $"offset {scrollViewer.VerticalOffset}, scrollable {scrollViewer.ScrollableHeight}");
        }
        finally
        {
            window.Close();
        }
    }

    private static void Click(ToggleButton button)
        => button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, button));

    private static SampleExplorer CreateExplorer(
        params (string Key, Type TreeType)[] categories)
    {
        var explorer = new SampleExplorer();

        foreach (var (key, treeType) in categories)
        {
            explorer.Categories.Add(new SampleCategory { Key = key, Header = key, TreeType = treeType });
        }

        return explorer;
    }

    private sealed class AlphaTreeView : TreeView
    {
        public AlphaTreeView()
        {
            var category = new TreeViewItem { Header = "Letters" };
            category.Items.Add(new SampleTreeViewItem { Header = "Alpha", SamplePath = "A.AlphaView" });
            Items.Add(category);
        }
    }

    private sealed class BetaTreeView : TreeView
    {
        public BetaTreeView()
        {
            var category = new TreeViewItem { Header = "Letters" };
            category.Items.Add(new SampleTreeViewItem { Header = "Beta", SamplePath = "B.BetaView" });
            Items.Add(category);
        }
    }

    private sealed class LongTreeView : TreeView
    {
        public LongTreeView()
        {
            var category = new TreeViewItem { Header = "Many" };

            for (var i = 0; i < 80; i++)
            {
                category.Items.Add(new SampleTreeViewItem { Header = $"Sample {i}", SamplePath = $"M.Sample{i}View" });
            }

            Items.Add(category);
        }
    }

    private sealed class NotATree : Control;
}