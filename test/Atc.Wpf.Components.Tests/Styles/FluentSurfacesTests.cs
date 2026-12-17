namespace Atc.Wpf.Components.Tests.Styles;

/// <summary>
/// The Fluent look of the components' surfaces (Styles/Fluent/*.xaml of Atc.Wpf.Components): flyouts on Fluent's
/// flyout surface over Fluent's smoke, toasts as Windows 11 notifications with the kind on their glyph, the dual list
/// selector's lists as Fluent lists, and the splash looks as Fluent cards with Fluent's thin bar.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class FluentSurfacesTests
{
    private const string FlyoutBackground = "AtcApps.Brushes.Fluent.FlyoutBackground";
    private const string SurfaceStroke = "AtcApps.Brushes.Fluent.SurfaceStrokeFlyout";
    private const string FocusVisual = "AtcApps.Styles.Fluent.FocusVisual";

    [StaTheory]
    [InlineData(FlyoutPosition.Right, 8, 0, 0, 8)]
    [InlineData(FlyoutPosition.Left, 0, 8, 8, 0)]
    [InlineData(FlyoutPosition.Top, 0, 0, 8, 8)]
    [InlineData(FlyoutPosition.Bottom, 8, 8, 0, 0)]
    [InlineData(FlyoutPosition.Center, 8, 8, 8, 8)]
    public void A_fluent_flyout_is_a_flyout_surface_rounded_where_it_is_open(
        FlyoutPosition position,
        double topLeft,
        double topRight,
        double bottomRight,
        double bottomLeft)
    {
        var flyouts = new FlyoutHost();
        using var host = FluentHost.Show(new Grid { Width = 800, Height = 500, Children = { flyouts } }, width: 900, height: 600);

        var flyout = Open(host, flyouts, new FlyoutOptions { Position = position });
        var panel = FluentHost.Part<Border>(flyout, "PART_FlyoutPanel");

        Assert.Equal(FluentHost.BrushColor(host, FlyoutBackground), FluentHost.BrushColor(panel.Background));
        Assert.Equal(FluentHost.BrushColor(host, SurfaceStroke), FluentHost.BrushColor(panel.BorderBrush));
        Assert.Equal(new CornerRadius(topLeft, topRight, bottomRight, bottomLeft), panel.CornerRadius);
        Assert.IsType<System.Windows.Media.Effects.DropShadowEffect>(panel.Effect);
    }

    [StaFact]
    public void A_fluent_flyout_keeps_the_corners_an_app_gives_it()
    {
        var flyouts = new FlyoutHost();
        using var host = FluentHost.Show(new Grid { Width = 800, Height = 500, Children = { flyouts } }, width: 900, height: 600);

        var flyout = Open(host, flyouts, new FlyoutOptions { Position = FlyoutPosition.Center, CornerRadius = new CornerRadius(2) });

        Assert.Equal(new CornerRadius(2), FluentHost.Part<Border>(flyout, "PART_FlyoutPanel").CornerRadius);
    }

    [StaFact]
    public void A_fluent_flyout_has_a_semibold_heading_and_subtle_close_and_pin_buttons()
    {
        var flyouts = new FlyoutHost();
        using var host = FluentHost.Show(new Grid { Width = 800, Height = 500, Children = { flyouts } }, width: 900, height: 600);

        var flyout = Open(host, flyouts, new FlyoutOptions { IsLightDismissEnabled = true });
        var header = FluentHost.Part<ContentPresenter>(flyout, "HeaderContent");
        var close = FluentHost.Part<Button>(flyout, "PART_CloseButton");
        var pin = FluentHost.Part<ToggleButton>(flyout, "PART_PinButton");
        var focusVisual = host.Window.FindResource(FocusVisual);

        Assert.Equal(FontWeights.SemiBold, TextElement.GetFontWeight(header));
        Assert.Equal(FluentHost.BrushColor(host, "AtcApps.Brushes.Fluent.TextPrimary"), FluentHost.BrushColor(TextElement.GetForeground(header)));
        Assert.Equal(Visibility.Visible, pin.Visibility);
        Assert.Same(focusVisual, close.FocusVisualStyle);
        Assert.Same(focusVisual, pin.FocusVisualStyle);
        Assert.Equal(Colors.Transparent, FluentHost.BrushColor(close.Background));
    }

    [StaFact]
    public void A_fluent_modal_flyout_lays_fluent_smoke_over_its_host()
    {
        var flyouts = new FlyoutHost();
        using var host = FluentHost.Show(new Grid { Width = 800, Height = 500, Children = { flyouts } }, width: 900, height: 600);

        var flyout = Open(host, flyouts, new FlyoutOptions { ShowOverlay = true });
        var overlay = FluentHost.Part<Border>(flyout, "PART_Overlay");

        Assert.Equal(Visibility.Visible, overlay.Visibility);
        Assert.Equal(FluentHost.BrushColor(host, "AtcApps.Brushes.Fluent.SmokeFill"), FluentHost.BrushColor(overlay.Background));
        Assert.Null(flyouts.Background);
    }

    [StaFact]
    public void A_fluent_flyout_presenter_has_fluent_text_and_dividers()
    {
        var presenter = new FlyoutPresenter { Header = "Settings", Content = "Content", Footer = "Footer", Width = 300, Height = 200 };
        using var host = FluentHost.Show(presenter);

        Assert.Equal(FluentHost.BrushColor(host, "AtcApps.Brushes.Fluent.TextPrimary"), FluentHost.BrushColor(presenter.Foreground));
        Assert.Equal(FluentHost.BrushColor(host, "AtcApps.Brushes.Fluent.DividerStrokeDefault"), FluentHost.BrushColor(presenter.SeparatorBrush));
    }

    [StaTheory]
    [InlineData(ToastNotificationType.Information, "AtcApps.Brushes.AccentBase")]
    [InlineData(ToastNotificationType.Success, "AtcApps.Brushes.Fluent.SystemFillSuccess")]
    [InlineData(ToastNotificationType.Warning, "AtcApps.Brushes.Fluent.SystemFillCaution")]
    [InlineData(ToastNotificationType.Error, "AtcApps.Brushes.Fluent.SystemFillCritical")]
    public void A_fluent_toast_is_a_flyout_surface_with_its_kind_on_the_glyph(
        ToastNotificationType type,
        string glyphBrush)
    {
        var toast = new ToastNotification { Content = new ToastNotificationContent(type, "Saved", "All changes are saved"), Width = 350 };
        using var host = FluentHost.Show(toast);

        var surface = host.Find<Border>("Surface");
        var glyph = FluentHost.Descendant<System.Windows.Shapes.Path>(host.Find<ContentControl>("Icon"));
        var title = FluentHost.Descendant<TextBlock>(surface, "TitleText");

        Assert.Equal(FluentHost.BrushColor(host, FlyoutBackground), FluentHost.BrushColor(surface.Background));
        Assert.Equal(FluentHost.BrushColor(host, SurfaceStroke), FluentHost.BrushColor(surface.BorderBrush));
        Assert.Equal(new CornerRadius(8), surface.CornerRadius);
        Assert.NotNull(glyph);
        Assert.Equal(FluentHost.BrushColor(host, glyphBrush), FluentHost.BrushColor(glyph.Fill));
        Assert.NotNull(title);
        Assert.Equal(FontWeights.SemiBold, title.FontWeight);
        Assert.Equal(FluentHost.BrushColor(host, "AtcApps.Brushes.Fluent.TextPrimary"), FluentHost.BrushColor(toast.Foreground));
    }

    [StaFact]
    public void A_fluent_toast_has_fluent_action_buttons_a_subtle_close_button_and_the_count_on_the_accent()
    {
        var content = new ToastNotificationContent(ToastNotificationType.Warning, "Upload", "Failed")
        {
            Actions = [new ToastNotificationAction("Retry", () => { })],
        };
        var toast = new ToastNotification { Content = content, Width = 350 };
        using var host = FluentHost.Show(toast);
        toast.AddDuplicate();
        host.Settle();

        var focusVisual = host.Window.FindResource(FocusVisual);
        var action = Assert.Single(FluentHost.Descendants<Button>(toast).ToList(), x => x.DataContext is ToastNotificationAction);
        var close = host.Find<Button>("PART_CloseButton");
        var count = host.Find<TextBlock>("PART_DuplicateCount");
        var badge = Assert.IsType<Border>(VisualTreeHelper.GetParent(count));

        Assert.Equal(FluentHost.BrushColor(host, "AtcApps.Brushes.Fluent.ControlFillDefault"), FluentHost.BrushColor(action.Background));
        Assert.Same(focusVisual, action.FocusVisualStyle);
        Assert.Same(focusVisual, close.FocusVisualStyle);
        Assert.Equal(Visibility.Visible, badge.Visibility);
        Assert.Equal(FluentHost.BrushColor(host, "AtcApps.Brushes.AccentBase"), FluentHost.BrushColor(badge.Background));
        Assert.Equal(FluentHost.BrushColor(host, "AtcApps.Brushes.Fluent.TextOnAccentPrimary"), FluentHost.BrushColor(count.Foreground));
    }

    [StaFact]
    public void A_fluent_dual_list_selector_has_fluent_lists_with_the_accent_pill_on_a_picked_row()
    {
        var selector = NewSelector();
        using var host = FluentHost.Show(selector, width: 700, height: 400);

        var list = FluentHost.Part<ListBox>(selector, "PART_AvailableListBox");
        list.SelectedIndex = 0;
        host.Settle();
        var row = (ListBoxItem)list.ItemContainerGenerator.ContainerFromIndex(0);
        var pill = FluentHost.Part<System.Windows.Shapes.Rectangle>(row, "Pill");

        Assert.Equal(FluentHost.BrushColor(host, "AtcApps.Brushes.Fluent.CardBackgroundDefault"), FluentHost.BrushColor(list.Background));
        Assert.Equal(FluentHost.BrushColor(host, "AtcApps.Brushes.Fluent.CardStrokeDefault"), FluentHost.BrushColor(list.BorderBrush));
        Assert.Equal(new CornerRadius(4), Atc.Wpf.Helpers.ControlsHelper.GetCornerRadius(row));
        Assert.Equal(Visibility.Visible, pill.Visibility);
        Assert.Equal(FluentHost.BrushColor(host, "AtcApps.Brushes.AccentBase"), FluentHost.BrushColor(pill.Fill));
        Assert.Equal(FluentHost.BrushColor(host, "AtcApps.Brushes.Fluent.SubtleFillSecondary"), FluentHost.BrushColor(FluentHost.Part<Atc.Wpf.Theming.Decorators.ClipBorder>(row, "Background").Background));
    }

    [StaFact]
    public void A_fluent_dual_list_selector_in_check_box_style_shows_the_pick_on_a_fluent_check_box_only()
    {
        var selector = NewSelector();
        selector.ItemSelectionStyle = DualListItemSelectionStyle.CheckBox;
        using var host = FluentHost.Show(selector, width: 700, height: 400);

        var list = FluentHost.Part<ListBox>(selector, "PART_AvailableListBox");
        list.SelectedIndex = 0;
        host.Settle();
        var row = (ListBoxItem)list.ItemContainerGenerator.ContainerFromIndex(0);
        var check = FluentHost.Descendant<CheckBox>(row, "RowCheckBox");

        Assert.Equal(Visibility.Collapsed, FluentHost.Part<System.Windows.Shapes.Rectangle>(row, "Pill").Visibility);
        Assert.NotNull(check);
        Assert.True(check.IsChecked);
        Assert.Same(host.Window.FindResource(FocusVisual), check.FocusVisualStyle);
        Assert.Equal(new CornerRadius(4), Atc.Wpf.Helpers.CheckBoxHelper.GetCheckCornerRadius(check));
    }

    [StaFact]
    public void A_fluent_dual_list_selector_has_fluent_transfer_buttons_and_keeps_a_locked_row_marked()
    {
        var selector = NewSelector();
        selector.SelectedItems = [new DualListSelectorItem { Identifier = "id", Name = "Id", IsLocked = true }];
        using var host = FluentHost.Show(selector, width: 700, height: 400);

        var move = FluentHost.Part<ImageButton>(selector, "MoveToSelectedButton");
        var selected = FluentHost.Part<ListBox>(selector, "PART_SelectedListBox");
        var lockedRow = (ListBoxItem)selected.ItemContainerGenerator.ContainerFromIndex(0);

        Assert.Same(host.Window.FindResource(FocusVisual), move.FocusVisualStyle);
        Assert.Equal(Visibility.Visible, FluentHost.Descendant<System.Windows.Shapes.Path>(lockedRow, "LockIcon")!.Visibility);
    }

    [StaTheory]
    [InlineData(SplashLook.Card, "Card", "FallbackCard")]
    [InlineData(SplashLook.Side, "SideClip", "SideFallback")]
    [InlineData(SplashLook.Minimal, "Panel", "MinimalFallback")]
    public void A_fluent_splash_is_a_fluent_card_with_fluents_thin_bar(
        SplashLook look,
        string frame,
        string fallback)
    {
        var view = new SplashView
        {
            Style = Progressing.SplashTestKit.LoadLook(look, AtcLook.Fluent),
            Title = "My app",
            Message = "Loading",
            Percent = 40,
        };
        using var host = FluentHost.Show(view, width: 800, height: 500);

        var (stroke, corners) = Frame(FluentHost.Part<FrameworkElement>(view, frame));
        var bar = FluentHost.Part<ProgressBar>(view, "ProgressBar");

        Assert.Equal(FluentHost.BrushColor(host, "AtcApps.Brushes.Fluent.SurfaceStrokeFlyout"), FluentHost.BrushColor(stroke));
        Assert.Equal(new CornerRadius(8), corners);
        Assert.Equal(3, bar.ActualHeight);
        Assert.Equal(FluentHost.BrushColor(host, "AtcApps.Brushes.AccentBase"), FluentHost.BrushColor(bar.Foreground));
        Assert.Equal(255, FluentHost.BrushColor(FluentHost.Part<Border>(view, fallback).Background).A);
    }

    [StaFact]
    public void A_fluent_splash_card_is_opaque_on_fluents_solid_background()
    {
        var view = new SplashView { Style = Progressing.SplashTestKit.LoadLook(SplashLook.Card, AtcLook.Fluent), Title = "My app" };
        using var host = FluentHost.Show(view, width: 800, height: 500);

        var card = FluentHost.Part<Border>(view, "Card");

        Assert.Equal(FluentHost.BrushColor(host, "AtcApps.Brushes.Fluent.SolidBackgroundBase"), FluentHost.BrushColor(card.Background));
        Assert.Equal(255, FluentHost.BrushColor(card.Background).A);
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

    private static (Brush? Stroke, CornerRadius Corners) Frame(
        FrameworkElement element)
        => element switch
        {
            Border border => (border.BorderBrush, border.CornerRadius),
            Atc.Wpf.Theming.Decorators.ClipBorder clip => (clip.BorderBrush, clip.CornerRadius),
            _ => throw new InvalidOperationException($"{element.Name} is not a frame."),
        };

    private static DualListSelector NewSelector()
        => new()
        {
            Width = 600,
            ListMaxHeight = 250,
            AvailableItems = Selectors.DualListSelectorTestHost.CreateItems("A", 5),
        };
}