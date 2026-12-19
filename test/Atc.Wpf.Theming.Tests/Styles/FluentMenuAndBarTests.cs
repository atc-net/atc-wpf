namespace Atc.Wpf.Theming.Tests.Styles;

/// <summary>
/// The menus, bars and tips of the Fluent look: a context menu, a submenu and a tooltip are Fluent's rounded flyout
/// surface with a shadow layer of their own and ask Windows for nothing, a menu item is 32 high with a rounded
/// highlight inset in its flyout, a submenu's chevron points to the end (to the left, right to left), a tool bar is a
/// rounded card with subtle buttons and the accent when checked, a status bar is a layer with a divider on top, and
/// all of them follow a theme switch and show in high contrast.
/// </summary>
public sealed class FluentMenuAndBarTests
{
    [StaFact]
    public void An_open_fluent_context_menu_is_a_rounded_flyout_with_a_shadow_layer_of_its_own()
    {
        var target = Target();
        using var host = Show(target);
        var separator = new Separator();
        var contextMenu = new ContextMenu { Items = { new MenuItem { Header = "One" }, separator, new MenuItem { Header = "Two" } } };
        Open(host, target, contextMenu);

        try
        {
            Assert.Equal(PopupCornerPreference.Default, PopupCornerHelper.GetPreference(contextMenu));
            Assert.False(contextMenu.HasDropShadow);
            AssertFlyout(host, Part<ClipBorder>(contextMenu, "Border"));
            AssertOnlyTheShadowLayer(contextMenu);

            var line = Part<Border>(separator, "Line");
            Assert.Equal(Color(host, "AtcApps.Colors.Fluent.DividerStrokeDefault"), BrushColor(line.Background));
            Assert.Equal(1, line.ActualHeight, 1);
        }
        finally
        {
            Close(host, contextMenu);
        }
    }

    [StaFact]
    public void The_context_menu_of_a_fluent_text_box_is_the_fluent_flyout()
    {
        var textBox = new TextBox { Text = "Text", Width = 200 };
        using var host = Show(textBox);
        var contextMenu = Assert.IsType<ContextMenu>(textBox.ContextMenu);
        Open(host, textBox, contextMenu);

        try
        {
            Assert.Equal(3, contextMenu.Items.Count);
            AssertFlyout(host, Part<ClipBorder>(contextMenu, "Border"));
        }
        finally
        {
            Close(host, contextMenu);
        }
    }

    [StaFact]
    public void An_open_fluent_submenu_is_a_rounded_flyout_with_a_shadow_layer_of_its_own()
    {
        var child = new MenuItem { Header = "More", Items = { new MenuItem { Header = "Deeper" } } };
        var file = new MenuItem { Header = "File", Items = { child, new MenuItem { Header = "Other" } } };
        var menu = new Menu { Items = { file } };
        using var host = Show(menu);
        file.IsSubmenuOpen = true;
        host.Settle();
        child.IsSubmenuOpen = true;
        host.Settle();

        try
        {
            Assert.Equal(MenuItemRole.TopLevelHeader, file.Role);
            Assert.Equal(MenuItemRole.SubmenuHeader, child.Role);

            foreach (var header in new[] { file, child })
            {
                var popup = Part<Popup>(header, "PART_Popup");
                Assert.True(popup.IsOpen);
                Assert.Equal(PopupCornerPreference.Default, PopupCornerHelper.GetPreference(popup));
                AssertFlyout(host, Part<ClipBorder>(header, "SubMenuBorder"));
                AssertOnlyTheShadowLayer(popup.Child);
            }
        }
        finally
        {
            child.IsSubmenuOpen = false;
            file.IsSubmenuOpen = false;
            host.Settle();
        }
    }

    [StaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_fluent_tooltip_has_small_round_corners_and_fluents_tooltip_colors(
        bool keyedStyle)
    {
        var target = Target();
        using var host = Show(target);
        var toolTip = new ToolTip { Content = "Tip" };

        if (keyedStyle)
        {
            // As the validation tooltip of every Label control takes it.
            toolTip.SetResourceReference(FrameworkElement.StyleProperty, "AtcApps.Styles.ToolTip");
        }

        Open(host, target, toolTip);

        try
        {
            Assert.Equal(PopupCornerPreference.Default, PopupCornerHelper.GetPreference(toolTip));
            Assert.False(toolTip.HasDropShadow);
            var border = Part<Border>(toolTip, "Border");
            Assert.Equal(new CornerRadius(4), border.CornerRadius);
            Assert.Equal(Color(host, "AtcApps.Colors.Fluent.FlyoutBackground"), BrushColor(border.Background));
            Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SurfaceStrokeFlyout"), BrushColor(border.BorderBrush));
            Assert.Equal(new Thickness(1), border.BorderThickness);
            Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(toolTip.Foreground));
            AssertOnlyTheShadowLayer(toolTip);
        }
        finally
        {
            Close(host, toolTip);
        }
    }

    [StaFact]
    public void A_fluent_menu_item_is_32_high_with_a_rounded_highlight_inset_in_its_flyout()
    {
        var target = Target();
        using var host = Show(target);
        var item = new MenuItem { Header = "One" };
        var other = new MenuItem { Header = "Two" };
        var contextMenu = new ContextMenu { Items = { item, other } };
        Open(host, target, contextMenu);

        try
        {
            var root = Part<Border>(item, "templateRoot");
            Assert.Equal(32, root.ActualHeight, 1);
            Assert.Equal(new Thickness(4, 1, 4, 1), root.Margin);
            Assert.Equal(new CornerRadius(4), root.CornerRadius);
            Assert.Equal(0, BrushColor(root.Background).A);

            Highlight(item);
            host.Settle();

            Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SubtleFillSecondary"), BrushColor(root.Background));
            Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrokeDefault"), BrushColor(root.BorderBrush));
            Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(TextElement.GetForeground(root)));
            Assert.Equal(0, BrushColor(Part<Border>(other, "templateRoot").Background).A);
        }
        finally
        {
            Close(host, contextMenu);
        }
    }

    [StaFact]
    public void A_checked_fluent_menu_item_shows_a_drawn_check_mark_in_the_shared_icon_column()
    {
        var target = Target();
        using var host = Show(target);
        var checkedItem = new MenuItem { Header = "On", IsCheckable = true, IsChecked = true };
        var uncheckedItem = new MenuItem { Header = "Off", IsCheckable = true };
        var plain = new MenuItem { Header = "Plain" };
        var contextMenu = new ContextMenu { Items = { checkedItem, uncheckedItem, plain } };
        Open(host, target, contextMenu);

        try
        {
            var glyph = Part<System.Windows.Shapes.Path>(checkedItem, "Glyph");
            Assert.True(glyph.IsVisible);
            Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(glyph.Stroke));
            Assert.Equal(FlowDirection.LeftToRight, glyph.FlowDirection);
            Assert.False(Part<System.Windows.Shapes.Path>(uncheckedItem, "Glyph").IsVisible);

            // The header of every item starts at the same place, after the check mark's column.
            var headers = new[] { checkedItem, uncheckedItem, plain }
                .Select(x => Bounds(Part<ContentPresenter>(x, "menuHeaderContainer"), contextMenu).Left)
                .ToList();
            Assert.All(headers, x => Assert.Equal(headers[0], x, 1));
            Assert.True(headers[0] > Bounds(glyph, contextMenu).Right, $"The header starts at {headers[0]}, the check mark ends at {Bounds(glyph, contextMenu).Right}");
        }
        finally
        {
            Close(host, contextMenu);
        }
    }

    [StaFact]
    public void A_fluent_menu_bar_is_see_through_with_32_high_items_and_a_rounded_highlight()
    {
        var file = new MenuItem { Header = "File", Items = { new MenuItem { Header = "Open" } } };
        var edit = new MenuItem { Header = "Edit" };
        var menu = new Menu { Items = { file, edit } };
        using var host = Show(menu);

        Assert.Equal(0, BrushColor(menu.Background).A);
        Assert.Equal(40, menu.ActualHeight, 1);

        foreach (var item in new[] { file, edit })
        {
            var root = Part<Border>(item, "templateRoot");
            Assert.Equal(32, root.ActualHeight, 1);
            Assert.Equal(new CornerRadius(4), root.CornerRadius);
            Assert.Equal(new Thickness(10, 0, 10, 0), item.Padding);
            Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(item.Foreground));
            Assert.Equal(0, BrushColor(root.Background).A);
        }

        Highlight(edit);
        host.Settle();

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SubtleFillSecondary"), BrushColor(Part<Border>(edit, "templateRoot").Background));
    }

    [StaTheory]
    [InlineData(FlowDirection.LeftToRight)]
    [InlineData(FlowDirection.RightToLeft)]
    public void The_submenu_chevron_of_a_fluent_menu_item_is_a_line_pointing_to_the_end(
        FlowDirection flowDirection)
    {
        var child = new MenuItem { Header = "More", Items = { new MenuItem { Header = "Deeper" } } };
        var file = new MenuItem { Header = "File", Items = { child } };
        var menu = new Menu { FlowDirection = flowDirection, Items = { file } };
        using var host = Show(menu);
        file.IsSubmenuOpen = true;
        host.Settle();

        try
        {
            Assert.Equal(MenuItemRole.SubmenuHeader, child.Role);
            var chevron = Part<System.Windows.Shapes.Path>(child, "RightArrow");

            // Fluent's chevron is a drawn line, not Classic's filled triangle.
            Assert.Null(chevron.Fill);
            Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), BrushColor(chevron.Stroke));

            var (back, tip) = Chevron(chevron);

            if (flowDirection == FlowDirection.LeftToRight)
            {
                Assert.True(tip.X > back.X + 2, $"The chevron points to the right: {back} to {tip}");
            }
            else
            {
                Assert.True(tip.X < back.X - 2, $"The chevron points to the left: {back} to {tip}");
            }
        }
        finally
        {
            file.IsSubmenuOpen = false;
            host.Settle();
        }
    }

    [StaFact]
    public void A_fluent_tool_bar_is_a_rounded_card_with_subtle_buttons_and_the_accent_when_checked()
    {
        var button = new Button { Content = "Tool" };
        var separator = new Separator();
        var check = new CheckBox { Content = "On", IsChecked = true };
        var off = new Button { Content = "Off", IsEnabled = false };
        var toolBar = new ToolBar { Items = { button, separator, check, off } };
        var tray = new ToolBarTray { ToolBars = { toolBar } };
        using var host = Show(tray);

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.LayerFillDefault"), BrushColor(tray.Background));
        var card = Part<Border>(toolBar, "Border");
        Assert.Equal(new CornerRadius(4), card.CornerRadius);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardBackgroundDefault"), BrushColor(card.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardStrokeDefault"), BrushColor(card.BorderBrush));

        var buttonBorder = Part<Border>(button, "Border");
        Assert.Equal(new CornerRadius(4), buttonBorder.CornerRadius);
        Assert.Equal(0, BrushColor(buttonBorder.Background).A);
        Assert.Equal(32, button.ActualHeight, 1);
        Assert.Same(host.Window.FindResource("AtcApps.Styles.Fluent.FocusVisual"), button.FocusVisualStyle);

        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(Part<Border>(check, "Border").Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextOnAccentPrimary"), BrushColor(TextElement.GetForeground(Part<ContentPresenter>(check, "ContentPresenter"))));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextDisabled"), BrushColor(TextElement.GetForeground(Part<ContentPresenter>(off, "ContentPresenter"))));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.DividerStrokeDefault"), BrushColor(Part<Border>(separator, "Line").Background));
    }

    [StaFact]
    public void A_fluent_tool_bar_that_fits_shows_no_overflow_button()
    {
        var toolBar = new ToolBar { Items = { new Button { Content = "Tool" } } };
        using var host = Show(new ToolBarTray { ToolBars = { toolBar } });

        Assert.False(toolBar.HasOverflowItems);
        Assert.Equal(Visibility.Collapsed, Part<ToggleButton>(toolBar, "OverflowButton").Visibility);
        Assert.NotNull(Part<ToolBarOverflowPanel>(toolBar, "PART_ToolBarOverflowPanel"));
    }

    [StaFact]
    public void The_items_that_do_not_fit_a_fluent_tool_bar_go_to_a_rounded_flyout()
    {
        var toolBar = new ToolBar { Width = 120 };

        for (var i = 1; i <= 6; i++)
        {
            toolBar.Items.Add(new Button { Content = "Tool " + i.ToString(CultureInfo.InvariantCulture) });
        }

        using var host = Show(new ToolBarTray { ToolBars = { toolBar } });

        Assert.True(toolBar.HasOverflowItems);
        var overflowButton = Part<ToggleButton>(toolBar, "OverflowButton");
        Assert.True(overflowButton.IsVisible);

        overflowButton.IsChecked = true;
        host.Settle();

        try
        {
            Assert.True(toolBar.IsOverflowOpen);
            var popup = Part<Popup>(toolBar, "OverflowPopup");
            Assert.True(popup.IsOpen);
            Assert.Equal(PopupCornerPreference.Default, PopupCornerHelper.GetPreference(popup));
            AssertFlyout(host, Part<ClipBorder>(toolBar, "OverflowBorder"));
            Assert.NotEmpty(Part<ToolBarOverflowPanel>(toolBar, "PART_ToolBarOverflowPanel").Children);
        }
        finally
        {
            toolBar.IsOverflowOpen = false;
            host.Settle();
        }
    }

    [StaFact]
    public void A_fluent_status_bar_is_a_layer_with_a_divider_on_top()
    {
        var ready = new StatusBarItem { Content = "Ready" };
        var separator = new Separator();
        var off = new StatusBarItem { Content = "Off", IsEnabled = false };
        var statusBar = new StatusBar { Width = 300, Items = { ready, separator, off } };
        using var host = Show(statusBar);

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.LayerFillDefault"), BrushColor(statusBar.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.DividerStrokeDefault"), BrushColor(statusBar.BorderBrush));
        Assert.Equal(new Thickness(0, 1, 0, 0), statusBar.BorderThickness);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(statusBar.Foreground));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextDisabled"), BrushColor(off.Foreground));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.DividerStrokeDefault"), BrushColor(Part<Border>(separator, "Line").Background));
    }

    [StaFact]
    public void In_high_contrast_the_fluent_menus_and_bars_show_their_parts()
    {
        var open = new MenuItem { Header = "Open" };
        var file = new MenuItem { Header = "File", Items = { open } };
        var disabledBarItem = new MenuItem { Header = "Disabled", IsEnabled = false };
        var menu = new Menu { Items = { file, disabledBarItem } };
        var check = new CheckBox { Content = "On", IsChecked = true };
        var offButton = new Button { Content = "Off", IsEnabled = false };
        var toolSeparator = new Separator();
        var toolBar = new ToolBar { Items = { new Button { Content = "Tool" }, toolSeparator, check, offButton } };
        var offItem = new StatusBarItem { Content = "Off", IsEnabled = false };
        var statusBar = new StatusBar { Width = 300, Items = { new StatusBarItem { Content = "Ready" }, offItem } };
        var target = Target();
        var panel = new StackPanel { Children = { menu, new ToolBarTray { ToolBars = { toolBar } }, statusBar, target } };
        using var host = Show(panel);
        UseHighContrast(host);

        file.IsSubmenuOpen = true;
        host.Settle();
        Highlight(open);
        var toolTip = new ToolTip { Content = "Tip" };
        Open(host, target, toolTip);

        try
        {
            var window = Color(host, "AtcApps.Colors.ThemeBackground");
            var drawn = new (string What, Brush Brush)[]
            {
                ("disabled menu bar item", TextElement.GetForeground(Part<Border>(disabledBarItem, "templateRoot"))),
                ("submenu frame", Part<ClipBorder>(file, "SubMenuBorder").BorderBrush),
                ("highlighted menu item outline", Part<Border>(open, "templateRoot").BorderBrush),
                ("tool bar frame", Part<Border>(toolBar, "Border").BorderBrush),
                ("checked tool bar toggle", Part<Border>(check, "Border").Background),
                ("disabled tool bar button", TextElement.GetForeground(Part<ContentPresenter>(offButton, "ContentPresenter"))),
                ("tool bar separator", Part<Border>(toolSeparator, "Line").Background),
                ("status bar divider", statusBar.BorderBrush),
                ("disabled status bar item", offItem.Foreground),
                ("tooltip frame", Part<Border>(toolTip, "Border").BorderBrush),
            };

            var invisible = drawn
                .Where(x => x.Brush is not SolidColorBrush { Color: var color } ||
                            color.A == 0 ||
                            SameColor(color, window))
                .Select(x => x.What)
                .ToList();
            Assert.True(invisible.Count == 0, "Drawn in the window color: " + string.Join(", ", invisible));
        }
        finally
        {
            Close(host, toolTip);
            file.IsSubmenuOpen = false;
            host.Settle();
        }
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_menu()
    {
        var file = new MenuItem { Header = "File" };
        using var host = Show(new Menu { Items = { file } });
        var light = BrushColor(file.Foreground);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(file.Foreground);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), dark);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_context_menu()
    {
        var target = Target();
        using var host = Show(target);
        var contextMenu = new ContextMenu { Items = { new MenuItem { Header = "One" } } };
        Open(host, target, contextMenu);

        try
        {
            var light = BrushColor(Part<ClipBorder>(contextMenu, "Border").Background);

            FluentGallery.UseTheme(host, "Dark");

            var dark = BrushColor(Part<ClipBorder>(contextMenu, "Border").Background);
            Assert.NotEqual(light, dark);
            Assert.Equal(Color(host, "AtcApps.Colors.Fluent.FlyoutBackground"), dark);
        }
        finally
        {
            Close(host, contextMenu);
        }
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_tooltip()
    {
        var target = Target();
        using var host = Show(target);
        var toolTip = new ToolTip { Content = "Tip" };
        Open(host, target, toolTip);

        try
        {
            var light = BrushColor(Part<Border>(toolTip, "Border").Background);

            FluentGallery.UseTheme(host, "Dark");

            var dark = BrushColor(Part<Border>(toolTip, "Border").Background);
            Assert.NotEqual(light, dark);
            Assert.Equal(Color(host, "AtcApps.Colors.Fluent.FlyoutBackground"), dark);
        }
        finally
        {
            Close(host, toolTip);
        }
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_tool_bar()
    {
        var toolBar = new ToolBar { Items = { new Button { Content = "Tool" } } };
        using var host = Show(new ToolBarTray { ToolBars = { toolBar } });
        var light = BrushColor(Part<Border>(toolBar, "Border").Background);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(Part<Border>(toolBar, "Border").Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardBackgroundDefault"), dark);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_tool_bar_tray()
    {
        var tray = new ToolBarTray { ToolBars = { new ToolBar { Items = { new Button { Content = "Tool" } } } } };
        using var host = Show(tray);
        var light = BrushColor(tray.Background);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(tray.Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.LayerFillDefault"), dark);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_status_bar()
    {
        var statusBar = new StatusBar { Width = 300, Items = { new StatusBarItem { Content = "Ready" } } };
        using var host = Show(statusBar);
        var light = BrushColor(statusBar.Background);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(statusBar.Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.LayerFillDefault"), dark);
    }

    private static Border Target()
        => new() { Width = 100, Height = 50, Background = Brushes.Transparent };

    private static void Open(
        OffScreenHost host,
        FrameworkElement target,
        ContextMenu contextMenu)
    {
        target.ContextMenu = contextMenu;
        contextMenu.PlacementTarget = target;
        contextMenu.IsOpen = true;
        host.Settle();
        Assert.True(contextMenu.IsOpen);
    }

    private static void Open(
        OffScreenHost host,
        FrameworkElement target,
        ToolTip toolTip)
    {
        target.ToolTip = toolTip;
        toolTip.PlacementTarget = target;
        toolTip.IsOpen = true;
        host.Settle();
        Assert.True(toolTip.IsOpen);
    }

    private static void Close(
        OffScreenHost host,
        ContextMenu contextMenu)
    {
        contextMenu.IsOpen = false;
        host.Settle();
    }

    private static void Close(
        OffScreenHost host,
        ToolTip toolTip)
    {
        toolTip.IsOpen = false;
        host.Settle();
    }

    /// <summary>
    /// Highlights a menu item as the mouse or the keyboard does; the setter is protected.
    /// </summary>
    private static void Highlight(MenuItem item)
        => typeof(MenuItem)
            .GetProperty(nameof(MenuItem.IsHighlighted))!
            .SetValue(item, value: true);

    private static void AssertFlyout(
        OffScreenHost host,
        ClipBorder surface)
    {
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.FlyoutBackground"), BrushColor(surface.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SurfaceStrokeFlyout"), BrushColor(surface.BorderBrush));
        Assert.Equal(new Thickness(1), surface.BorderThickness);
        Assert.Equal(new CornerRadius(8), surface.CornerRadius);
    }

    /// <summary>
    /// The pop-up draws one shadow, on the <c>FlyoutShadow</c> layer behind its surface: no WPF system shadow, and no
    /// effect on the surface or its items, which would take their text through the effect.
    /// </summary>
    private static void AssertOnlyTheShadowLayer(DependencyObject root)
    {
        var elements = Descendants(root).Prepend(root).ToList();
        var shadows = elements
            .Where(element => (element is UIElement { Effect: System.Windows.Media.Effects.DropShadowEffect } &&
                               element is not FrameworkElement { Name: "FlyoutShadow" }) ||
                              string.Equals(element.GetType().Name, "SystemDropShadowChrome", StringComparison.Ordinal))
            .Select(element => element.GetType().Name)
            .ToList();

        Assert.True(shadows.Count == 0, "Another drop shadow in the pop-up: " + string.Join(", ", shadows));
        Assert.Single(elements, element => element is Border { Name: "FlyoutShadow", Effect: System.Windows.Media.Effects.DropShadowEffect });
    }

    /// <summary>
    /// The back and the tip of a chevron on the screen: a pop-up is a window of its own, and Windows mirrors the whole
    /// window of a right-to-left pop-up, which no transform inside its visual tree shows.
    /// </summary>
    private static (Point Back, Point Tip) Chevron(
        System.Windows.Shapes.Path path)
    {
        var bounds = path.Data.Bounds;
        return (
            path.PointToScreen(new Point(bounds.Left, bounds.Top + (bounds.Height / 2))),
            path.PointToScreen(new Point(bounds.Right, bounds.Top + (bounds.Height / 2))));
    }

    private static Rect Bounds(
        FrameworkElement element,
        Visual ancestor)
        => element.TransformToAncestor(ancestor).TransformBounds(new Rect(element.RenderSize));

    private static IEnumerable<DependencyObject> Descendants(
        DependencyObject parent)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            yield return child;

            foreach (var descendant in Descendants(child))
            {
                yield return descendant;
            }
        }
    }

    private static OffScreenHost Show(FrameworkElement view)
    {
        // At the top left, so each control has its own size instead of the window's.
        view.HorizontalAlignment = HorizontalAlignment.Left;
        view.VerticalAlignment = VerticalAlignment.Top;

        return OffScreenHost.Show(
            view,
            new OffScreenHostOptions
            {
                Look = AtcLook.Fluent,
                Width = 400,
                Height = 600,
            });
    }

    private static void UseHighContrast(OffScreenHost host)
    {
        var theme = RuntimeThemeGenerator.Current.GenerateRuntimeLibraryTheme(
            "Light",
            Colors.Orange,
            isHighContrast: true,
            new AtcAppsLibraryThemeProvider(registerAtThemeManager: false));
        host.Window.Resources.MergedDictionaries.Add(theme!.Resources);
        host.Settle();
    }

    private static T Part<T>(
        Control control,
        string name)
        where T : class
    {
        control.ApplyTemplate();
        return Assert.IsType<T>(control.Template.FindName(name, control), exactMatch: false);
    }

    private static Color Color(
        OffScreenHost host,
        string key)
        => (Color)host.Window.FindResource(key);

    private static Color BrushColor(Brush? brush)
        => Assert.IsType<SolidColorBrush>(brush, exactMatch: false).Color;

    private static bool SameColor(
        Color color,
        Color other)
        => color.R == other.R && color.G == other.G && color.B == other.B;
}