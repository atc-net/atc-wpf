namespace Atc.Wpf.Controls.Tests.Styles;

/// <summary>
/// The Fluent look of Atc's navigation, layout, selector and progress controls (Styles/Fluent/*.xaml of
/// Atc.Wpf.Controls): WinUI's navigation view, card expander, selection cards, tabs and smoke layers, in every theme, in
/// high contrast and right to left.
/// </summary>
public sealed class FluentNavigationAndProgressTests
{
    [StaFact]
    public void A_fluent_navigation_item_is_36_high_with_rounded_corners_on_the_window_colored_pane()
    {
        var (view, home, _, _) = CreateNavigationView();
        using var host = Show(view);

        Assert.Equal(36, home.ActualHeight, 1);
        Assert.Equal(new Thickness(4, 2, 4, 2), home.Margin);
        Assert.Equal(new CornerRadius(4), Part<Border>(home, "PART_Border").CornerRadius);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(home.Foreground));

        var pane = Part<Border>(view, "PART_Pane");
        Assert.Equal(Color(host, "AtcApps.Colors.ThemeBackground"), BrushColor(pane.Background));
        Assert.Equal(255, BrushColor(pane.Background).A);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.DividerStrokeDefault"), BrushColor(pane.BorderBrush));
    }

    [StaFact]
    public void A_selected_fluent_navigation_item_has_the_subtle_fill_and_an_accent_pill_on_its_leading_edge()
    {
        var (view, home, _, _) = CreateNavigationView();
        view.SelectedItem = home;
        using var host = Show(view);

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SubtleFillSecondary"), BrushColor(Part<Border>(home, "PART_Border").Background));

        var pill = Part<Border>(home, "PART_SelectionIndicator");
        Assert.True(pill.IsVisible);
        Assert.Equal(3, pill.ActualWidth, 1);
        Assert.Equal(16, pill.ActualHeight, 1);
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(pill.Background));

        var item = Bounds(host, home);
        var bounds = Bounds(host, pill);
        Assert.True(bounds.Left - item.Left < 4, $"The pill at {bounds} is not on the leading edge of {item}");
        Assert.Equal(item.Top + (item.Height / 2), bounds.Top + (bounds.Height / 2), 1);
    }

    [StaFact]
    public void The_pill_of_a_fluent_navigation_item_is_on_the_right_right_to_left()
    {
        var (view, home, _, _) = CreateNavigationView();
        view.SelectedItem = home;
        using var host = FluentHost.Show(view, flowDirection: FlowDirection.RightToLeft);

        var item = Bounds(host, home);
        var bounds = Bounds(host, Part<Border>(home, "PART_SelectionIndicator"));
        Assert.True(item.Right - bounds.Right < 4, $"The pill at {bounds} is not on the right edge of {item}, right to left");
    }

    [StaFact]
    public void A_fluent_navigation_item_has_the_subtle_fills_under_the_mouse_and_while_pressed_and_the_fluent_focus_visual()
    {
        var (view, home, _, _) = CreateNavigationView();
        using var host = Show(view);

        Assert.Equal("AtcApps.Brushes.Fluent.SubtleFillSecondary", TriggerResource(home, UIElement.IsMouseOverProperty, "PART_Border", Border.BackgroundProperty));
        Assert.Equal("AtcApps.Brushes.Fluent.SubtleFillTertiary", TriggerResource(home, ButtonBase.IsPressedProperty, "PART_Border", Border.BackgroundProperty));
        Assert.Same(host.Window.FindResource("AtcApps.Styles.Fluent.FocusVisual"), home.FocusVisualStyle);
    }

    [StaFact]
    public void A_disabled_fluent_navigation_item_has_the_disabled_text_instead_of_a_faded_look()
    {
        var (view, _, _, disabled) = CreateNavigationView();
        using var host = Show(view);

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextDisabled"), BrushColor(disabled.Foreground));
        Assert.Equal(1, disabled.Opacity);
    }

    [StaFact]
    public void The_expand_chevron_of_a_fluent_navigation_item_is_at_its_end_and_turns_when_it_opens()
    {
        var (view, _, devices, _) = CreateNavigationView();
        using var host = Show(view);
        var chevron = Part<System.Windows.Shapes.Path>(devices, "PART_Chevron");
        var closed = Angle(chevron);

        Assert.True(chevron.IsVisible);
        Assert.True(Middle(Bounds(host, chevron)) > Middle(Bounds(host, devices)), "The chevron is not at the end of the item");

        devices.IsExpanded = true;
        host.Settle();

        Assert.NotEqual(closed, Angle(chevron));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(chevron.Stroke));
    }

    [StaFact]
    public void The_expand_chevron_of_a_fluent_navigation_item_is_on_the_left_right_to_left()
    {
        var (view, _, devices, _) = CreateNavigationView();
        using var host = FluentHost.Show(view, flowDirection: FlowDirection.RightToLeft);

        var chevron = Part<System.Windows.Shapes.Path>(devices, "PART_Chevron");
        Assert.True(Middle(Bounds(host, chevron)) < Middle(Bounds(host, devices)), "The chevron is not at the left end of the item, right to left");
    }

    [StaFact]
    public void The_pane_buttons_of_a_fluent_navigation_view_are_subtle_buttons_with_the_fluent_focus_visual()
    {
        var (view, _, _, _) = CreateNavigationView();
        using var host = Show(view);

        var button = Part<ToggleButton>(view, "PART_PaneToggleButton");
        var frame = Part<Border>(button, "PART_Border");
        Assert.Equal(0, BrushColor(frame.Background).A);
        Assert.Equal(new CornerRadius(4), frame.CornerRadius);
        Assert.Equal("AtcApps.Brushes.Fluent.SubtleFillSecondary", TriggerResource(button, UIElement.IsMouseOverProperty, "PART_Border", Border.BackgroundProperty));
        Assert.Equal("AtcApps.Brushes.Fluent.SubtleFillTertiary", TriggerResource(button, ButtonBase.IsPressedProperty, "PART_Border", Border.BackgroundProperty));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(button.Foreground));
        Assert.Same(host.Window.FindResource("AtcApps.Styles.Fluent.FocusVisual"), button.FocusVisualStyle);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_navigation_view()
    {
        var (view, home, _, _) = CreateNavigationView();
        view.SelectedItem = home;
        using var host = Show(view);
        var frame = Part<Border>(home, "PART_Border");
        var light = BrushColor(frame.Background);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(frame.Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SubtleFillSecondary"), dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(home.Foreground));
        Assert.Equal(Color(host, "AtcApps.Colors.ThemeBackground"), BrushColor(Part<Border>(view, "PART_Pane").Background));
    }

    [StaFact]
    public void The_selection_pill_and_text_of_a_fluent_navigation_view_stay_visible_in_high_contrast()
    {
        var (view, home, _, _) = CreateNavigationView();
        view.SelectedItem = home;
        using var host = Show(view);
        FluentHost.UseHighContrast(host);

        var pane = Part<Border>(view, "PART_Pane").Background;
        FluentHost.AssertVisible(
            host,
            ("pill", Part<Border>(home, "PART_SelectionIndicator").Background, pane),
            ("text", home.Foreground, pane),
            ("pane edge", Part<Border>(view, "PART_Pane").BorderBrush, pane));
    }

    [StaFact]
    public void The_selection_pill_of_a_disabled_fluent_navigation_item_stays_visible_in_high_contrast()
    {
        var (view, home, _, _) = CreateNavigationView();
        view.SelectedItem = home;
        using var host = Show(view);
        home.IsEnabled = false;
        FluentHost.UseHighContrast(host);

        var pill = Part<Border>(home, "PART_SelectionIndicator");
        Assert.True(pill.IsVisible);
        FluentHost.AssertVisible(
            host,
            ("disabled pill", pill.Background, Part<Border>(view, "PART_Pane").Background));
    }

    [StaFact]
    public void A_fluent_group_box_expander_is_a_card_with_a_divider_under_its_header()
    {
        var sut = new GroupBoxExpander { Header = "Group", Content = "Body", Width = 240 };
        using var host = Show(sut);

        var card = Part<Border>(sut, "CardBorder");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardBackgroundDefault"), BrushColor(card.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardStrokeDefault"), BrushColor(card.BorderBrush));
        Assert.Equal(new Thickness(1), card.BorderThickness);
        Assert.Equal(new CornerRadius(4), card.CornerRadius);
        Assert.Null(Part<Border>(sut, "HeaderBorder").Background);

        var content = Part<Border>(sut, "ContentBorder");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.DividerStrokeDefault"), BrushColor(content.BorderBrush));
        Assert.Equal(new Thickness(0, 1, 0, 0), content.BorderThickness);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(TextElement.GetForeground(Part<ContentPresenter>(sut, "HeaderContent"))));
    }

    [StaFact]
    public void The_chevron_of_a_fluent_group_box_expander_turns_when_it_folds_and_has_the_fluent_focus_visual()
    {
        var sut = new GroupBoxExpander { Header = "Group", Content = "Body", Width = 240 };
        using var host = Show(sut);
        var toggle = Part<ToggleButton>(sut, "ExpanderToggleButton");
        var chevron = Part<System.Windows.Shapes.Path>(toggle, "arrow");
        var open = Angle(chevron);

        sut.IsExpanded = false;
        host.Settle();

        Assert.NotEqual(open, Angle(chevron));
        Assert.Equal(0, BrushColor(GroupBoxExpanderHelper.GetToggleCircleFill(sut)).A);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SubtleFillSecondary"), BrushColor(GroupBoxExpanderHelper.GetToggleCircleFillMouseOver(sut)));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(chevron.Stroke));
        Assert.Same(host.Window.FindResource("AtcApps.Styles.Fluent.FocusVisual"), toggle.FocusVisualStyle);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_group_box_expander()
    {
        var sut = new GroupBoxExpander { Header = "Group", Content = "Body", Width = 240 };
        using var host = Show(sut);
        var card = Part<Border>(sut, "CardBorder");
        var light = BrushColor(card.Background);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(card.Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardBackgroundDefault"), dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(TextElement.GetForeground(Part<ContentPresenter>(sut, "HeaderContent"))));
    }

    [StaFact]
    public void The_frame_of_a_fluent_group_box_expander_stays_visible_in_high_contrast()
    {
        var sut = new GroupBoxExpander { Header = "Group", Content = "Body", Width = 240 };
        using var host = Show(sut);
        FluentHost.UseHighContrast(host);

        var card = Part<Border>(sut, "CardBorder");
        FluentHost.AssertVisible(
            host,
            ("frame", card.BorderBrush, card.Background),
            ("header text", TextElement.GetForeground(Part<ContentPresenter>(sut, "HeaderContent")), card.Background),
            ("divider", Part<Border>(sut, "ContentBorder").BorderBrush, card.Background));
    }

    [StaFact]
    public void A_fluent_card_selector_shows_fluent_cards_and_a_two_pixel_accent_frame_on_the_selected_one()
    {
        var (sut, items) = CreateCardSelector();
        using var host = Show(sut);

        var selected = Container(sut, items[0]);
        var other = Container(sut, items[1]);
        var card = Part<Card>(selected, "PART_Card");
        var cardBorder = Part<Border>(card, "CardBorder");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardBackgroundDefault"), BrushColor(cardBorder.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardStrokeDefault"), BrushColor(cardBorder.BorderBrush));
        Assert.Equal(new CornerRadius(8), cardBorder.CornerRadius);

        var frame = Part<Border>(selected, "PART_Frame");
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(frame.BorderBrush));
        Assert.Equal(new Thickness(2), frame.BorderThickness);
        Assert.Equal(new CornerRadius(8), frame.CornerRadius);
        Assert.Equal(0, BrushColor(Part<Border>(other, "PART_Frame").BorderBrush).A);
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(Part<System.Windows.Shapes.Ellipse>(selected, "PART_IndicatorCircle").Fill));
    }

    [StaFact]
    public void A_fluent_selection_card_has_the_secondary_control_fill_under_the_mouse_and_the_fluent_focus_visual()
    {
        var (sut, items) = CreateCardSelector();
        using var host = Show(sut);
        var container = Container(sut, items[1]);

        Assert.Equal("AtcApps.Brushes.Fluent.ControlFillSecondary", TriggerResource(container, UIElement.IsMouseOverProperty, "PART_Card", Control.BackgroundProperty));
        Assert.Same(host.Window.FindResource("AtcApps.Styles.Fluent.FocusVisual"), container.FocusVisualStyle);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_card_selector()
    {
        var (sut, items) = CreateCardSelector();
        using var host = Show(sut);
        var cardBorder = Part<Border>(Part<Card>(Container(sut, items[0]), "PART_Card"), "CardBorder");
        var light = BrushColor(cardBorder.BorderBrush);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(cardBorder.BorderBrush);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardStrokeDefault"), dark);
    }

    [StaFact]
    public void The_selection_of_a_fluent_card_selector_stays_visible_in_high_contrast()
    {
        var (sut, items) = CreateCardSelector();
        using var host = Show(sut);
        FluentHost.UseHighContrast(host);

        var selected = Container(sut, items[0]);
        var card = Part<Border>(Part<Card>(selected, "PART_Card"), "CardBorder");
        var circle = Part<System.Windows.Shapes.Ellipse>(selected, "PART_IndicatorCircle").Fill;
        FluentHost.AssertVisible(
            host,
            ("selection frame", Part<Border>(selected, "PART_Frame").BorderBrush, card.Background),
            ("check circle", circle, card.Background),
            ("check mark", Part<System.Windows.Shapes.Path>(selected, "PART_CheckMark").Stroke, circle));
    }

    [StaFact]
    public void The_selection_frame_of_a_disabled_fluent_card_selector_stays_visible_in_high_contrast()
    {
        var (sut, items) = CreateCardSelector();
        sut.IsEnabled = false;
        using var host = Show(sut);
        FluentHost.UseHighContrast(host);

        var selected = Container(sut, items[0]);
        var card = Part<Border>(Part<Card>(selected, "PART_Card"), "CardBorder");
        FluentHost.AssertVisible(
            host,
            ("disabled selection frame", Part<Border>(selected, "PART_Frame").BorderBrush, card.Background),
            ("disabled check mark", Part<System.Windows.Shapes.Path>(selected, "PART_CheckMark").Stroke, card.Background));
    }

    [StaFact]
    public void The_active_pane_of_a_fluent_dock_region_has_the_primary_text_and_an_accent_pill_on_a_card()
    {
        var (panel, bottom, _) = Atc.Wpf.Controls.Tests.Layouts.DockPanelProPaneTests.CreatePanel();
        using var host = ShowPanel(panel);

        var region = Part<Border>(bottom, "RegionBorder");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardStrokeDefault"), BrushColor(region.BorderBrush));
        Assert.Equal(new Thickness(1), region.BorderThickness);
        Assert.Equal(new CornerRadius(4), region.CornerRadius);
        Assert.Null(Part<Border>(bottom, "HeaderBorder").Background);

        var tabs = Descendants<TabItem>(bottom).ToList();
        Assert.Equal(3, tabs.Count);
        var active = tabs.Single(x => x.IsSelected);
        var other = tabs.First(x => !x.IsSelected);
        Assert.Same(bottom.ActivePane, active.Content);

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(active.Foreground));
        var pill = Part<Border>(active, "SelectionPill");
        Assert.True(pill.IsVisible);
        var tab = Bounds(host, active);
        var drawn = Bounds(host, pill);
        Assert.True(drawn.Width >= 15 && drawn.Height >= 2.5 && tab.Contains(drawn), $"The pill at {drawn} is not drawn under the tab at {tab}");

        // The tab panel arranges a tab without its margin; a tab clipped by that would cut the pill off.
        var inTab = pill.TransformToAncestor(active).TransformBounds(new Rect(pill.RenderSize));
        var clip = VisualTreeHelper.GetClip(active)?.Bounds;
        Assert.True(clip is null || clip.Value.Contains(inTab), $"The tab is clipped to {clip}, which cuts the pill at {inTab} off");
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(pill.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), BrushColor(other.Foreground));
        Assert.False(Part<Border>(other, "SelectionPill").IsVisible);
        Assert.Equal("AtcApps.Brushes.Fluent.SubtleFillSecondary", TriggerResource(other, UIElement.IsMouseOverProperty, string.Empty, Control.BackgroundProperty));
    }

    [StaFact]
    public void A_fluent_dock_panel_shows_a_focused_splitter_in_the_strong_fill_of_fluent_splitters()
    {
        var (panel, _, _) = Atc.Wpf.Controls.Tests.Layouts.DockPanelProPaneTests.CreatePanel();
        using var host = ShowPanel(panel);

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongFillDefault"), BrushColor(panel.SplitterBackground));
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_dock_panel()
    {
        var (panel, bottom, _) = Atc.Wpf.Controls.Tests.Layouts.DockPanelProPaneTests.CreatePanel();
        using var host = ShowPanel(panel);
        var active = Descendants<TabItem>(bottom).Single(x => x.IsSelected);
        var light = BrushColor(active.Foreground);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(active.Foreground);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardStrokeDefault"), BrushColor(Part<Border>(bottom, "RegionBorder").BorderBrush));
    }

    [StaFact]
    public void The_active_pane_of_a_fluent_dock_panel_stays_visible_in_high_contrast()
    {
        var (panel, bottom, _) = Atc.Wpf.Controls.Tests.Layouts.DockPanelProPaneTests.CreatePanel();
        using var host = ShowPanel(panel);
        FluentHost.UseHighContrast(host);

        var region = Part<Border>(bottom, "RegionBorder");
        var active = Descendants<TabItem>(bottom).Single(x => x.IsSelected);
        FluentHost.AssertVisible(
            host,
            ("region frame", region.BorderBrush, region.Background),
            ("active pill", Part<Border>(active, "SelectionPill").Background, region.Background),
            ("active text", active.Foreground, region.Background));
    }

    [StaFact]
    public void A_busy_fluent_overlay_dims_with_the_smoke_fill_and_shows_a_flyout_card_with_a_thin_accent_bar()
    {
        var sut = CreateBusyOverlay();
        using var host = Show(sut);

        var overlay = Part<System.Windows.Shapes.Rectangle>(sut, "overlay");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SmokeFill"), BrushColor(overlay.Fill));
        Assert.Equal(1, overlay.Opacity);

        var card = Part<Border>(sut, "BusyCard");
        Assert.True(card.IsVisible);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.FlyoutBackground"), BrushColor(card.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SurfaceStrokeFlyout"), BrushColor(card.BorderBrush));
        Assert.Equal(new CornerRadius(8), card.CornerRadius);

        var bar = Part<ProgressBar>(sut, "BusyProgressBar");
        Assert.True(bar.IsIndeterminate);
        Assert.Equal(3, bar.ActualHeight, 1);
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(bar.Foreground));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDefault"), BrushColor(bar.Background));
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_busy_overlay()
    {
        var sut = CreateBusyOverlay();
        using var host = Show(sut);
        var card = Part<Border>(sut, "BusyCard");
        var light = BrushColor(card.Background);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(card.Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.FlyoutBackground"), dark);
    }

    [StaTheory]
    [InlineData(SkeletonAnimationType.Shimmer)]
    [InlineData(SkeletonAnimationType.Pulse)]
    [InlineData(SkeletonAnimationType.None)]
    public void A_fluent_skeleton_element_has_the_subtle_alt_fill_with_the_fluent_corners(
        SkeletonAnimationType animation)
    {
        var sut = new SkeletonElement { AnimationType = animation, Shape = SkeletonShape.Rounded, Width = 120 };
        using var host = Show(sut);

        var root = Part<Border>(sut, "PART_Root");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlAltFillTertiary"), BrushColor(root.Background));
        Assert.Equal(new CornerRadius(4), root.CornerRadius);
    }

    [StaFact]
    public void The_placeholders_of_a_loading_fluent_skeleton_have_the_subtle_alt_fill()
    {
        var element = new SkeletonElement { AnimationType = SkeletonAnimationType.None, Width = 120 };
        var sut = new Skeleton { IsLoading = true, Content = "Loaded", LoadingContent = element };
        using var host = Show(sut);

        Assert.True(element.IsVisible);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlAltFillTertiary"), BrushColor(Part<Border>(element, "PART_Root").Background));
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_skeleton_element()
    {
        var sut = new SkeletonElement { AnimationType = SkeletonAnimationType.None, Width = 120 };
        using var host = Show(sut);
        var root = Part<Border>(sut, "PART_Root");
        var light = BrushColor(root.Background);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(root.Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlAltFillTertiary"), dark);
    }

    [StaFact]
    public void A_fluent_overlay_dims_with_the_smoke_fill_and_shows_its_content_in_the_primary_text()
    {
        var sut = CreateOverlay();
        using var host = Show(sut);

        var dimming = Part<System.Windows.Shapes.Rectangle>(sut, "PART_DimmingRect");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SmokeFill"), BrushColor(dimming.Fill));
        Assert.Equal(1, dimming.Opacity);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(TextElement.GetForeground(Part<ContentPresenter>(sut, "PART_OverlayContentPresenter"))));
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_overlay()
    {
        var sut = CreateOverlay();
        using var host = Show(sut);
        var presenter = Part<ContentPresenter>(sut, "PART_OverlayContentPresenter");
        var light = BrushColor(TextElement.GetForeground(presenter));

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(TextElement.GetForeground(presenter));
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), dark);
    }

    /// <summary>
    /// The loading indicator keeps its Classic style in the Fluent look: it draws only in the accent, as Fluent's
    /// progress ring does.
    /// </summary>
    [StaFact]
    public void A_loading_indicator_is_drawn_in_the_accent_in_the_fluent_look()
    {
        var sut = new LoadingIndicator { Width = 40, Height = 40 };
        using var host = Show(sut);

        Assert.Equal(Color(host, "AtcApps.Colors.Accent"), BrushColor(sut.Foreground));
    }

    private static (NavigationView View, NavigationViewItem Home, NavigationViewItem Devices, NavigationViewItem Disabled) CreateNavigationView()
    {
        var home = new NavigationViewItem { Content = "Home" };
        var devices = new NavigationViewItem { Content = "Devices" };
        devices.MenuItems.Add(new NavigationViewItem { Content = "Cameras" });
        var disabled = new NavigationViewItem { Content = "Disabled", IsEnabled = false };
        var view = new NavigationView { Width = 360, Height = 320 };
        view.MenuItems.Add(home);
        view.MenuItems.Add(devices);
        view.MenuItems.Add(disabled);
        return (view, home, devices, disabled);
    }

    private static (CardSelector Sut, System.Collections.ObjectModel.ObservableCollection<Atc.Wpf.Controls.Tests.Selectors.CardSelectorTests.Plan> Items) CreateCardSelector()
    {
        var items = Atc.Wpf.Controls.Tests.Selectors.CardSelectorTests.Plans();
        var sut = new CardSelector
        {
            KeyMemberPath = nameof(Atc.Wpf.Controls.Tests.Selectors.CardSelectorTests.Plan.Id),
            ItemsSource = items,
            CardWidth = 120,
            CardHeight = 80,
            Width = 460,
            SelectedKeys = ["basic"],
        };
        return (sut, items);
    }

    private static BusyOverlay CreateBusyOverlay()
        => new()
        {
            IsBusy = true,
            DisplayAfter = TimeSpan.Zero,
            Content = new TextBlock { Text = "Content" },
            Width = 320,
            Height = 200,
        };

    private static Overlay CreateOverlay()
        => new()
        {
            IsActive = true,
            FadeInDuration = TimeSpan.Zero,
            Content = new TextBlock { Text = "Content" },
            OverlayContent = new TextBlock { Text = "Over the content" },
            Width = 320,
            Height = 200,
        };

    private static OffScreenHost ShowPanel(DockPanelPro panel)
    {
        panel.Width = 640;
        panel.Height = 420;
        return Show(panel);
    }

    private static CardSelectorItem Container(
        CardSelector sut,
        object item)
        => Assert.IsType<CardSelectorItem>(sut.ItemContainerGenerator.ContainerFromItem(item));

    /// <summary>
    /// The resource key a trigger of the control's template sets on its part <paramref name="target"/> (the control
    /// itself when empty), for the state <paramref name="property"/> = true.
    /// </summary>
    private static object? TriggerResource(
        Control control,
        DependencyProperty property,
        string target,
        DependencyProperty setterProperty)
    {
        control.ApplyTemplate();
        var setter = control.Template.Triggers
            .OfType<Trigger>()
            .Where(x => x.Property == property && x.Value is true or "True")
            .SelectMany(x => x.Setters.OfType<Setter>())
            .Single(x => (x.TargetName ?? string.Empty) == target && x.Property == setterProperty);

        return setter.Value is DynamicResourceExtension resource
            ? resource.ResourceKey
            : setter.Value;
    }

    private static double Angle(UIElement element)
        => element.RenderTransform is RotateTransform rotate ? rotate.Angle : 0;

    private static double Middle(Rect bounds)
        => bounds.Left + (bounds.Width / 2);

    private static Rect Bounds(
        OffScreenHost host,
        FrameworkElement element)
        => element.TransformToAncestor(host.Window).TransformBounds(new Rect(element.RenderSize));

    private static IEnumerable<T> Descendants<T>(DependencyObject root)
        where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T found)
            {
                yield return found;
            }

            foreach (var inner in Descendants<T>(child))
            {
                yield return inner;
            }
        }
    }

    private static OffScreenHost Show(FrameworkElement view)
        => FluentHost.Show(view);

    private static T Part<T>(
        Control control,
        string name)
        where T : class
        => FluentHost.Part<T>(control, name);

    private static Color Color(
        OffScreenHost host,
        string key)
        => FluentHost.Color(host, key);

    private static Color BrushColor(Brush? brush)
        => FluentHost.BrushColor(brush);
}