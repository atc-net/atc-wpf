namespace Atc.Wpf.Components.Tests.Styles;

/// <summary>
/// The Fluent surfaces of Atc.Wpf.Components follow a theme switch, stay visible in a generated high-contrast theme
/// and mirror right to left.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class FluentSurfacesThemeTests
{
    [StaFact]
    public void A_theme_switch_restyles_a_fluent_flyout()
    {
        var flyouts = new FlyoutHost();
        using var host = FluentHost.Show(new Grid { Width = 800, Height = 500, Children = { flyouts } }, width: 900, height: 600);
        var panel = FluentHost.Part<Border>(Open(host, flyouts, new FlyoutOptions()), "PART_FlyoutPanel");
        var light = FluentHost.BrushColor(panel.Background);

        FluentHost.UseTheme(host, "Dark");

        Assert.Equal(FluentHost.BrushColor(host, "AtcApps.Brushes.Fluent.FlyoutBackground"), FluentHost.BrushColor(panel.Background));
        Assert.NotEqual(light, FluentHost.BrushColor(panel.Background));
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_toast()
    {
        var toast = new ToastNotification { Content = new ToastNotificationContent(ToastNotificationType.Success, "Saved", "All changes are saved"), Width = 350 };
        using var host = FluentHost.Show(toast);
        var surface = host.Find<Border>("Surface");
        var light = FluentHost.BrushColor(surface.Background);

        FluentHost.UseTheme(host, "Dark");

        Assert.Equal(FluentHost.BrushColor(host, "AtcApps.Brushes.Fluent.FlyoutBackground"), FluentHost.BrushColor(surface.Background));
        Assert.NotEqual(light, FluentHost.BrushColor(surface.Background));
        Assert.Equal(FluentHost.BrushColor(host, "AtcApps.Brushes.Fluent.TextPrimary"), FluentHost.BrushColor(toast.Foreground));
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_dual_list_selector()
    {
        var selector = NewSelector();
        using var host = FluentHost.Show(selector, width: 700, height: 400);
        var list = FluentHost.Part<ListBox>(selector, "PART_AvailableListBox");
        var light = FluentHost.BrushColor(list.Background);

        FluentHost.UseTheme(host, "Dark");

        Assert.Equal(FluentHost.BrushColor(host, "AtcApps.Brushes.Fluent.CardBackgroundDefault"), FluentHost.BrushColor(list.Background));
        Assert.NotEqual(light, FluentHost.BrushColor(list.Background));
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_splash()
    {
        var view = new SplashView { Style = Progressing.SplashTestKit.LoadLook(SplashLook.Card, AtcLook.Fluent), Title = "My app" };
        using var host = FluentHost.Show(view, width: 800, height: 500);
        var card = FluentHost.Part<Border>(view, "Card");
        var light = FluentHost.BrushColor(card.Background);

        FluentHost.UseTheme(host, "Dark");

        Assert.Equal(FluentHost.BrushColor(host, "AtcApps.Brushes.Fluent.SolidBackgroundBase"), FluentHost.BrushColor(card.Background));
        Assert.NotEqual(light, FluentHost.BrushColor(card.Background));
    }

    [StaFact]
    public void A_fluent_flyout_frame_stays_visible_in_high_contrast()
    {
        var flyouts = new FlyoutHost();
        using var host = FluentHost.Show(new Grid { Width = 800, Height = 500, Children = { flyouts } }, width: 900, height: 600);
        var flyout = Open(host, flyouts, new FlyoutOptions { Position = FlyoutPosition.Center });

        FluentHost.UseHighContrast(host);

        var panel = FluentHost.Part<Border>(flyout, "PART_FlyoutPanel");
        var header = FluentHost.Part<ContentPresenter>(flyout, "HeaderContent");
        var close = FluentHost.Part<Button>(flyout, "PART_CloseButton");
        FluentHost.AssertVisible(
            ("frame", panel.BorderBrush, panel.Background),
            ("heading", TextElement.GetForeground(header), panel.Background),
            ("close", close.Foreground, panel.Background));
    }

    [StaTheory]
    [InlineData(ToastNotificationType.Information)]
    [InlineData(ToastNotificationType.Success)]
    [InlineData(ToastNotificationType.Warning)]
    [InlineData(ToastNotificationType.Error)]
    public void A_fluent_toast_glyph_and_frame_stay_visible_in_high_contrast(
        ToastNotificationType type)
    {
        var toast = new ToastNotification { Content = new ToastNotificationContent(type, "Saved", "All changes are saved"), Width = 350 };
        using var host = FluentHost.Show(toast);

        FluentHost.UseHighContrast(host);

        var surface = host.Find<Border>("Surface");
        var glyph = FluentHost.Descendant<System.Windows.Shapes.Path>(host.Find<ContentControl>("Icon"))!;

        // The mark is cut out of the glyph, so it shows the surface: the glyph on the surface is the mark on the glyph.
        FluentHost.AssertVisible(
            ("frame", surface.BorderBrush, surface.Background),
            ("glyph", glyph.Fill, surface.Background),
            ("text", toast.Foreground, surface.Background));
    }

    [StaFact]
    public void A_fluent_dual_list_selection_stays_visible_in_high_contrast()
    {
        var selector = NewSelector();
        using var host = FluentHost.Show(selector, width: 700, height: 400);
        var list = FluentHost.Part<ListBox>(selector, "PART_AvailableListBox");
        list.SelectedIndex = 0;

        FluentHost.UseHighContrast(host);

        var row = (ListBoxItem)list.ItemContainerGenerator.ContainerFromIndex(0);
        var pill = FluentHost.Part<System.Windows.Shapes.Rectangle>(row, "Pill");
        var outline = FluentHost.Part<Atc.Wpf.Theming.Decorators.ClipBorder>(row, "Border");
        FluentHost.AssertVisible(
            ("list frame", list.BorderBrush, list.Background),
            ("selection pill", pill.Fill, list.Background),
            ("selection outline", outline.BorderBrush, list.Background));
    }

    [StaTheory]
    [InlineData(SplashLook.Card, "Card")]
    [InlineData(SplashLook.Minimal, "Panel")]
    public void A_fluent_splash_card_stays_visible_in_high_contrast(
        SplashLook look,
        string frame)
    {
        var view = new SplashView
        {
            Style = Progressing.SplashTestKit.LoadLook(look, AtcLook.Fluent),
            Title = "My app",
            Message = "Loading",
            Percent = 40,
        };
        using var host = FluentHost.Show(view, width: 800, height: 500);

        FluentHost.UseHighContrast(host);

        var card = FluentHost.Part<Border>(view, frame);
        var bar = FluentHost.Part<ProgressBar>(view, "ProgressBar");
        FluentHost.AssertVisible(
            ("frame", card.BorderBrush, card.Background),
            ("message", FluentHost.Part<TextBlock>(view, "MessageText").Foreground, card.Background),
            ("bar", bar.Foreground, card.Background));
    }

    [StaFact]
    public void A_fluent_docked_flyout_and_its_close_button_mirror_right_to_left()
    {
        var flyouts = new FlyoutHost();
        using var host = FluentHost.Show(new Grid { Width = 800, Height = 500, Children = { flyouts } }, flowDirection: FlowDirection.RightToLeft, width: 900, height: 600);
        var flyout = Open(host, flyouts, new FlyoutOptions { Position = FlyoutPosition.Right });

        var panel = FluentHost.Part<Border>(flyout, "PART_FlyoutPanel");
        var header = FluentHost.Part<Border>(flyout, "HeaderBorder");
        var close = FluentHost.Part<Button>(flyout, "PART_CloseButton");

        Assert.True(FluentHost.ScreenCenterX(panel) < FluentHost.ScreenCenterX(flyouts), "The flyout docked at the end is not on the left.");
        Assert.True(FluentHost.ScreenCenterX(close) < FluentHost.ScreenCenterX(header), "The close button is not on the left of the heading.");
        Assert.Equal(new CornerRadius(8, 0, 0, 8), panel.CornerRadius);
    }

    [StaFact]
    public void A_fluent_toast_close_button_mirrors_right_to_left()
    {
        var toast = new ToastNotification { Content = new ToastNotificationContent(ToastNotificationType.Information, "Saved", "All changes are saved"), Width = 350 };
        using var host = FluentHost.Show(toast, flowDirection: FlowDirection.RightToLeft);

        var close = host.Find<Button>("PART_CloseButton");
        var icon = host.Find<ContentControl>("Icon");

        Assert.True(FluentHost.ScreenCenterX(close) < FluentHost.ScreenCenterX(toast), "The close button is not on the left.");
        Assert.True(FluentHost.ScreenCenterX(icon) > FluentHost.ScreenCenterX(toast), "The glyph is not on the right.");
    }

    [StaFact]
    public void A_fluent_dual_list_selector_and_its_arrows_mirror_right_to_left()
    {
        var selector = NewSelector();
        using var host = FluentHost.Show(selector, flowDirection: FlowDirection.RightToLeft, width: 700, height: 400);

        var available = FluentHost.Part<FrameworkElement>(selector, "AvailablePanel");
        var selected = FluentHost.Part<FrameworkElement>(selector, "SelectedPanel");
        var move = FluentHost.Part<ImageButton>(selector, "MoveToSelectedButton");
        var arrow = FluentHost.Descendant<FrameworkElement>(move, "PART_SvgImage") ?? move;

        Assert.True(FluentHost.ScreenCenterX(available) > FluentHost.ScreenCenterX(selected), "The available list is not on the right.");
        Assert.True(FluentHost.IsDrawnMirrored(arrow), "The arrow to the selected list does not point left.");
    }

    private static Flyout Open(
        OffScreenHost host,
        FlyoutHost flyouts,
        FlyoutOptions options)
    {
        options.AnimationDuration = 0;
        _ = new FlyoutService(flyouts).ShowAsync("Settings", new TextBlock { Text = "Content", Margin = new Thickness(16) }, options);
        host.Settle();
        return Assert.IsType<Flyout>(flyouts.Items[^1]);
    }

    private static DualListSelector NewSelector()
        => new()
        {
            Width = 600,
            ListMaxHeight = 250,
            AvailableItems = Selectors.DualListSelectorTestHost.CreateItems("A", 5),
        };
}