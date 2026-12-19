namespace Atc.Wpf.Theming.Tests.Styles;

/// <summary>
/// A menu item made in code can be styled before it is in a menu (an app-wide implicit style applies as soon as it is
/// made). The themed MenuItem style must not log a binding error for that.
/// </summary>
public sealed class MenuItemStyleTests
{
    [StaTheory]
    [InlineData("Light.Blue")]
    [InlineData("Dark.Blue")]
    public void ContextMenuMadeInCode_OpenedAndClosed_LogsNoBindingErrors(
        string theme)
    {
        var resources = CreateMenuResources(theme);
        var target = new Border { Width = 100, Height = 50, Background = Brushes.Transparent };
        var window = ThemedWindow.Show(resources, target);

        try
        {
            using var capture = BindingTraceCapture.Start();

            // An implicit style in the app's resources styles a menu item in its constructor, before it is in a
            // menu and before any other property is set; the test gives the items the style the same way.
            var itemStyle = (Style)resources[typeof(MenuItem)];
            var contextMenu = new ContextMenu();
            contextMenu.Items.Add(new MenuItem { Style = itemStyle, Header = "One" });
            contextMenu.Items.Add(new Separator());
            contextMenu.Items.Add(new MenuItem { Style = itemStyle, Header = "Two" });
            target.ContextMenu = contextMenu;
            ThemedWindow.Pump();

            contextMenu.PlacementTarget = target;
            contextMenu.IsOpen = true;
            ThemedWindow.Pump();

            var first = (MenuItem)contextMenu.Items[0];
            Assert.True(first.IsLoaded);
            Assert.Equal(HorizontalAlignment.Left, first.HorizontalContentAlignment);
            Assert.Equal(VerticalAlignment.Center, first.VerticalContentAlignment);

            contextMenu.IsOpen = false;
            ThemedWindow.Pump();

            // Menus built in code are often rebuilt while closed, just before they open again.
            contextMenu.Items.Clear();
            contextMenu.Items.Add(new MenuItem { Style = itemStyle, Header = "Three" });
            ThemedWindow.Pump();
            contextMenu.IsOpen = true;
            ThemedWindow.Pump();
            contextMenu.IsOpen = false;
            ThemedWindow.Pump();

            AssertNoMenuBindingErrors(capture);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void MenuItemMadeInCode_StyledBeforeItHasAMenu_LogsNoBindingErrors()
    {
        var resources = CreateMenuResources("Light.Blue");
        var window = ThemedWindow.Show(resources, new Border());

        try
        {
            using var capture = BindingTraceCapture.Start();

            // Style first, as an app-wide implicit style is applied: setting another property first makes WPF apply
            // its own MenuItem theme style, which has the same ancestor binding (and error) as Atc's style had.
            var item = new MenuItem { Style = (Style)resources["AtcApps.Styles.MenuItem"], Header = "One" };
            var host = new StackPanel { Children = { item } };
            ((Border)window.Content).Child = host;
            ThemedWindow.Pump();

            AssertNoMenuBindingErrors(capture);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void MenuItemInAMenu_HasLeftAndCenteredContent_UnlessItSetsItsOwn()
    {
        var resources = CreateMenuResources("Light.Blue");
        var item = new MenuItem { Header = "File" };
        var ownItem = new MenuItem
        {
            Header = "Edit",
            HorizontalContentAlignment = HorizontalAlignment.Right,
            VerticalContentAlignment = VerticalAlignment.Bottom,
        };
        var menu = new Menu();
        menu.Items.Add(item);
        menu.Items.Add(ownItem);
        var window = ThemedWindow.Show(resources, menu);

        try
        {
            Assert.Equal(HorizontalAlignment.Left, item.HorizontalContentAlignment);
            Assert.Equal(VerticalAlignment.Center, item.VerticalContentAlignment);
            Assert.Equal(HorizontalAlignment.Right, ownItem.HorizontalContentAlignment);
            Assert.Equal(VerticalAlignment.Bottom, ownItem.VerticalContentAlignment);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ContextMenuItems_ShareTheirIconAndGestureColumns()
    {
        var resources = CreateMenuResources("Light.Blue");
        var target = new Border { Width = 100, Height = 50, Background = Brushes.Transparent };
        var window = ThemedWindow.Show(resources, target);

        try
        {
            var itemStyle = (Style)resources[typeof(MenuItem)];
            var plain = new MenuItem { Style = itemStyle, Header = "One" };
            var withGesture = new MenuItem { Style = itemStyle, Header = "Two", InputGestureText = "Ctrl+Shift+Alt+F12" };
            var withChild = new MenuItem { Style = itemStyle, Header = "Three" };
            withChild.Items.Add(new MenuItem { Style = itemStyle, Header = "Child" });
            var contextMenu = new ContextMenu { Items = { plain, withGesture, withChild } };
            target.ContextMenu = contextMenu;
            contextMenu.PlacementTarget = target;
            contextMenu.IsOpen = true;
            ThemedWindow.Pump();

            // A submenu item and a submenu header each have their own template; both keep the icon column's minimum
            // and share the icon and gesture columns with the other items of the menu.
            Assert.Equal(MenuItemRole.SubmenuItem, plain.Role);
            Assert.Equal(MenuItemRole.SubmenuHeader, withChild.Role);
            var grids = new[] { plain, withGesture, withChild }
                .Select(x => (Grid)((Border)x.Template.FindName("templateRoot", x)).Child)
                .ToList();
            Assert.All(grids, x => Assert.Equal(6, x.ColumnDefinitions.Count));
            Assert.All(grids, x => Assert.Equal(22, x.ColumnDefinitions[0].MinWidth));
            Assert.All(grids, x => Assert.Equal("MenuItemIconColumnGroup", x.ColumnDefinitions[0].SharedSizeGroup));
            Assert.All(grids, x => Assert.Equal("MenuItemIGTColumnGroup", x.ColumnDefinitions[4].SharedSizeGroup));
            Assert.All(grids, x => Assert.Equal(grids[1].ColumnDefinitions[4].ActualWidth, x.ColumnDefinitions[4].ActualWidth, precision: 6));
            Assert.True(grids[1].ColumnDefinitions[4].ActualWidth > 0);
            Assert.All(grids, x => Assert.True(x.ColumnDefinitions[0].ActualWidth >= 22));

            contextMenu.IsOpen = false;
            ThemedWindow.Pump();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// A disabled item is greyed with the theme's disabled brush, so it reads in Dark and in high contrast too.
    /// </summary>
    [StaTheory]
    [InlineData("Light.Blue")]
    [InlineData("Dark.Blue")]
    public void DisabledMenuItem_UsesTheThemesDisabledBrush(string theme)
    {
        var resources = CreateMenuResources(theme);
        var item = new MenuItem { Header = "File", IsEnabled = false };
        var menu = new Menu { Items = { item } };
        var window = ThemedWindow.Show(resources, menu);

        try
        {
            var root = (Border)item.Template.FindName("templateRoot", item);
            var expected = (SolidColorBrush)resources["AtcApps.Brushes.SystemControlDisabledBaseMediumLow"];
            Assert.Equal(expected.Color, ((SolidColorBrush)TextElement.GetForeground(root)).Color);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void ContextMenuMadeInCode_InTheFluentLook_OpenedAndClosed_LogsNoBindingErrors(
        string baseColor)
    {
        var target = new Border { Width = 100, Height = 50, Background = Brushes.Transparent };
        using var host = ShowFluent(target, baseColor);
        using var capture = BindingTraceCapture.Start();

        var itemStyle = (Style)host.Window.FindResource(typeof(MenuItem));
        var contextMenu = new ContextMenu();
        contextMenu.Items.Add(new MenuItem { Style = itemStyle, Header = "One" });
        contextMenu.Items.Add(new Separator());
        contextMenu.Items.Add(new MenuItem { Style = itemStyle, Header = "Two", IsCheckable = true });
        target.ContextMenu = contextMenu;
        host.Settle();

        contextMenu.PlacementTarget = target;
        contextMenu.IsOpen = true;
        host.Settle();

        var first = (MenuItem)contextMenu.Items[0];
        Assert.True(first.IsLoaded);
        Assert.Equal(HorizontalAlignment.Left, first.HorizontalContentAlignment);
        Assert.Equal(VerticalAlignment.Center, first.VerticalContentAlignment);

        contextMenu.IsOpen = false;
        host.Settle();

        contextMenu.Items.Clear();
        contextMenu.Items.Add(new MenuItem { Style = itemStyle, Header = "Three" });
        host.Settle();
        contextMenu.IsOpen = true;
        host.Settle();
        contextMenu.IsOpen = false;
        host.Settle();

        AssertNoMenuBindingErrors(capture);
    }

    [StaFact]
    public void MenuItemMadeInCode_InTheFluentLook_StyledBeforeItHasAMenu_LogsNoBindingErrors()
    {
        var border = new Border();
        using var host = ShowFluent(border, "Light");
        using var capture = BindingTraceCapture.Start();

        var item = new MenuItem { Style = (Style)host.Window.FindResource("AtcApps.Styles.MenuItem"), Header = "One" };
        border.Child = new StackPanel { Children = { item } };
        host.Settle();

        AssertNoMenuBindingErrors(capture);
    }

    [StaFact]
    public void MenuItemInAMenu_InTheFluentLook_HasLeftAndCenteredContent_UnlessItSetsItsOwn()
    {
        var item = new MenuItem { Header = "File" };
        var ownItem = new MenuItem
        {
            Header = "Edit",
            HorizontalContentAlignment = HorizontalAlignment.Right,
            VerticalContentAlignment = VerticalAlignment.Bottom,
        };
        using var host = ShowFluent(new Menu { Items = { item, ownItem } }, "Light");

        Assert.Equal(HorizontalAlignment.Left, item.HorizontalContentAlignment);
        Assert.Equal(VerticalAlignment.Center, item.VerticalContentAlignment);
        Assert.Equal(HorizontalAlignment.Right, ownItem.HorizontalContentAlignment);
        Assert.Equal(VerticalAlignment.Bottom, ownItem.VerticalContentAlignment);
    }

    [StaFact]
    public void ContextMenuItems_InTheFluentLook_ShareTheirIconAndGestureColumns()
    {
        var target = new Border { Width = 100, Height = 50, Background = Brushes.Transparent };
        using var host = ShowFluent(target, "Light");
        var itemStyle = (Style)host.Window.FindResource(typeof(MenuItem));
        var plain = new MenuItem { Style = itemStyle, Header = "One" };
        var withGesture = new MenuItem { Style = itemStyle, Header = "Two", InputGestureText = "Ctrl+Shift+Alt+F12" };
        var withChild = new MenuItem { Style = itemStyle, Header = "Three" };
        withChild.Items.Add(new MenuItem { Style = itemStyle, Header = "Child" });
        var checkable = new MenuItem { Style = itemStyle, Header = "Four", IsCheckable = true };
        var contextMenu = new ContextMenu { Items = { plain, withGesture, withChild, checkable } };
        target.ContextMenu = contextMenu;
        contextMenu.PlacementTarget = target;
        contextMenu.IsOpen = true;
        host.Settle();

        try
        {
            // Fluent indents every item of a menu when one has an icon or a check mark, and lines up the gestures.
            Assert.Equal(MenuItemRole.SubmenuItem, plain.Role);
            Assert.Equal(MenuItemRole.SubmenuHeader, withChild.Role);
            var grids = new[] { plain, withGesture, withChild, checkable }
                .Select(x => (Grid)((Border)x.Template.FindName("templateRoot", x)).Child)
                .ToList();
            Assert.All(grids, x => Assert.Equal(6, x.ColumnDefinitions.Count));
            Assert.All(grids, x => Assert.Equal("MenuItemIconColumnGroup", x.ColumnDefinitions[0].SharedSizeGroup));
            Assert.All(grids, x => Assert.Equal("MenuItemIGTColumnGroup", x.ColumnDefinitions[4].SharedSizeGroup));
            Assert.All(grids, x => Assert.Equal(grids[1].ColumnDefinitions[4].ActualWidth, x.ColumnDefinitions[4].ActualWidth, precision: 6));
            Assert.True(grids[1].ColumnDefinitions[4].ActualWidth > 0);
            Assert.All(grids, x => Assert.Equal(grids[3].ColumnDefinitions[0].ActualWidth, x.ColumnDefinitions[0].ActualWidth, precision: 6));
            Assert.True(grids[3].ColumnDefinitions[0].ActualWidth > 0);
        }
        finally
        {
            contextMenu.IsOpen = false;
            host.Settle();
        }
    }

    /// <summary>
    /// In the Fluent look a disabled item is greyed with Fluent's disabled text, which high contrast makes the gray
    /// text color.
    /// </summary>
    [StaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    public void DisabledMenuItem_InTheFluentLook_UsesFluentsDisabledText(
        string baseColor)
    {
        var item = new MenuItem { Header = "File", IsEnabled = false };
        using var host = ShowFluent(new Menu { Items = { item } }, baseColor);

        var root = (Border)item.Template.FindName("templateRoot", item);
        var expected = (Color)host.Window.FindResource("AtcApps.Colors.Fluent.TextDisabled");
        Assert.Equal(expected, ((SolidColorBrush)TextElement.GetForeground(root)).Color);
    }

    /// <summary>
    /// Fixed colours ignore Dark and the high-contrast palette.
    /// </summary>
    [Theory]
    [InlineData("src/Atc.Wpf.Theming/Styles/BaseControls/Menu.xaml")]
    [InlineData("src/Atc.Wpf.Theming/Styles/BaseControls/Expander.xaml")]
    [InlineData("src/Atc.Wpf.Theming/Styles/Fluent/BaseControls/Menu.xaml")]
    [InlineData("src/Atc.Wpf.Theming/Styles/Fluent/BaseControls/ContextMenu.xaml")]
    [InlineData("src/Atc.Wpf.Theming/Styles/Fluent/BaseControls/ToolTip.xaml")]
    [InlineData("src/Atc.Wpf.Theming/Styles/Fluent/BaseControls/ToolBar.xaml")]
    [InlineData("src/Atc.Wpf.Theming/Styles/Fluent/BaseControls/ToolBarTray.xaml")]
    [InlineData("src/Atc.Wpf.Theming/Styles/Fluent/BaseControls/StatusBar.xaml")]
    public void Style_UsesThemeBrushesInsteadOfFixedColors(string path)
    {
        var xaml = File.ReadAllText(RepositoryRoot.Combine(path));

        // The old brush keys stay defined for apps that look them up; no template uses them.
        xaml = Regex.Replace(
            xaml,
            "<SolidColorBrush x:Key=\"(Menu\\.Static\\.Separator|Menu\\.Disabled\\.Foreground|MenuItem\\.Highlight\\.Disabled\\.Background|MenuItem\\.Highlight\\.Disabled\\.Border)\" Color=\"#[0-9A-F]{8}\" />",
            string.Empty,
            RegexOptions.ExplicitCapture,
            TimeSpan.FromSeconds(1));
        Assert.DoesNotContain("Menu.Static.Separator}", xaml, StringComparison.Ordinal);
        Assert.DoesNotContain("Menu.Disabled.Foreground}", xaml, StringComparison.Ordinal);

        Assert.DoesNotMatch(
            new Regex("Color=\"#|(Stroke|Fill|Foreground|Background|BorderBrush)=\"(Black|White|#)", RegexOptions.ExplicitCapture, TimeSpan.FromSeconds(1)),
            xaml);
    }

    /// <summary>
    /// The trace source is shared by the whole process, so only the menu's own errors count: a test running at the
    /// same time may write its own.
    /// </summary>
    private static void AssertNoMenuBindingErrors(BindingTraceCapture capture)
    {
        var errors = capture.Events
            .Where(e => e.Message.Contains("MenuItem", StringComparison.Ordinal) ||
                        e.Message.Contains("ContextMenu", StringComparison.Ordinal) ||
                        e.Message.Contains("Separator", StringComparison.Ordinal))
            .Select(e => $"{e.Id}: {e.Message}")
            .ToList();

        Assert.True(errors.Count == 0, "The menu styles wrote binding errors:" + Environment.NewLine + string.Join(Environment.NewLine, errors));
    }

    private static ResourceDictionary CreateMenuResources(string theme)
    {
        var resources = ThemedWindow.CreateResources(theme);
        resources.MergedDictionaries.Add(Load("Styles/BaseControls/ContextMenu.xaml"));
        resources.MergedDictionaries.Add(Load("Styles/BaseControls/Menu.xaml"));

        // The implicit styles that Controls.xaml adds (Controls.xaml itself is left out, see ThemedWindow).
        resources.Add(typeof(ContextMenu), new Style(typeof(ContextMenu), (Style)resources["AtcApps.Styles.ContextMenu"]));
        resources.Add(typeof(Menu), new Style(typeof(Menu), (Style)resources["AtcApps.Styles.Menu"]));
        resources.Add(typeof(MenuItem), new Style(typeof(MenuItem), (Style)resources["AtcApps.Styles.MenuItem"]));
        return resources;
    }

    private static OffScreenHost ShowFluent(
        FrameworkElement view,
        string baseColor)
        => OffScreenHost.Show(
            view,
            new OffScreenHostOptions
            {
                Look = AtcLook.Fluent,
                ThemeBaseColor = baseColor,
                Width = 400,
                Height = 300,
            });

    private static ResourceDictionary Load(string path)
        => new()
        {
            Source = new Uri($"pack://application:,,,/Atc.Wpf.Theming;component/{path}", UriKind.Absolute),
        };
}