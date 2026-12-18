namespace Atc.Wpf.Controls.Tests.Styles;

/// <summary>
/// The Fluent look of Atc's own buttons (Styles/Fluent/*.xaml of Atc.Wpf.Controls): Fluent's button frame, the accent
/// where the Classic look has the accent or a checked state, in every theme, in high contrast and when disabled.
/// </summary>
public sealed class FluentButtonTests
{
    [StaFact]
    public void A_fluent_icon_button_is_a_32_pixel_square_with_the_fluent_corners_and_focus_visual()
    {
        var sut = new IconButton { Kind = IconButtonKind.Save, ShowLabel = false };
        using var host = Show(sut);

        Assert.Equal(32, sut.ActualWidth, 1);
        Assert.Equal(32, sut.ActualHeight, 1);
        Assert.Equal(new CornerRadius(4), Part<Border>(sut, "Root").CornerRadius);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(sut.Foreground));
        Assert.Same(host.Window.FindResource("AtcApps.Styles.Fluent.FocusVisual"), sut.FocusVisualStyle);
    }

    [StaFact]
    public void An_outlined_fluent_icon_button_has_the_fluent_button_frame()
    {
        var sut = new IconButton { Kind = IconButtonKind.Save, Appearance = IconButtonAppearance.Outlined };
        using var host = Show(sut);

        var root = Part<Border>(sut, "Root");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), BrushColor(root.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrokeDefault"), BrushColor(root.BorderBrush));
        var elevation = Part<Border>(sut, "ElevationBorder");
        Assert.Equal(Visibility.Visible, elevation.Visibility);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrokeSecondary"), BrushColor(elevation.BorderBrush));
    }

    [StaFact]
    public void A_filled_fluent_icon_button_is_the_accent_with_text_on_accent()
    {
        var sut = new IconButton { Kind = IconButtonKind.Save, Appearance = IconButtonAppearance.Filled };
        using var host = Show(sut);

        var root = Part<Border>(sut, "Root");
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(root.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrokeOnAccentDefault"), BrushColor(root.BorderBrush));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrokeOnAccentSecondary"), BrushColor(Part<Border>(sut, "ElevationBorder").BorderBrush));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextOnAccentPrimary"), BrushColor(sut.Foreground));
    }

    [StaFact]
    public void A_disabled_fluent_icon_button_has_the_fluent_disabled_fill_and_text()
    {
        var sut = new IconButton { Kind = IconButtonKind.Save, Appearance = IconButtonAppearance.Outlined, IsEnabled = false };
        using var host = Show(sut);

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDisabled"), BrushColor(Part<Border>(sut, "Root").Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextDisabled"), BrushColor(sut.Foreground));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextDisabled"), BrushColor(sut.ActualIconBrush));
    }

    [StaFact]
    public void A_fluent_icon_toggle_button_that_is_on_and_highlighted_is_the_accent_with_text_on_accent()
    {
        var sut = new IconToggleButton { HighlightWhenOn = true, IsChecked = true };
        using var host = Show(sut);

        var root = Part<Border>(sut, "Root");
        Assert.Equal(new CornerRadius(4), root.CornerRadius);
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(root.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrokeOnAccentDefault"), BrushColor(root.BorderBrush));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextOnAccentPrimary"), BrushColor(sut.Foreground));
    }

    [StaFact]
    public void A_fluent_icon_toggle_button_that_is_on_and_highlighted_in_colour_mode_keeps_its_coloured_icon_off_the_accent()
    {
        var sut = new IconToggleButton
        {
            Kind = IconToggleKind.Visibility,
            ColorMode = IconColorMode.Colored,
            HighlightWhenOn = true,
            IsChecked = true,
        };
        using var host = Show(sut);

        var root = Part<Border>(sut, "Root");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SubtleFillSecondary"), BrushColor(root.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(root.BorderBrush));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(sut.Foreground));
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_icon_button()
    {
        var sut = new IconButton { Kind = IconButtonKind.Save, Appearance = IconButtonAppearance.Outlined };
        using var host = Show(sut);
        var root = Part<Border>(sut, "Root");
        var light = BrushColor(root.Background);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(root.Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(sut.Foreground));
    }

    [StaFact]
    public void Fluent_icon_buttons_keep_their_frame_icon_and_checked_state_in_high_contrast()
    {
        var outlined = new IconButton { Kind = IconButtonKind.Save, Appearance = IconButtonAppearance.Outlined };
        var filled = new IconButton { Kind = IconButtonKind.Save, Appearance = IconButtonAppearance.Filled };
        var disabled = new IconButton { Kind = IconButtonKind.Save, Appearance = IconButtonAppearance.Outlined, IsEnabled = false };
        var on = new IconToggleButton { HighlightWhenOn = true, IsChecked = true };
        var colouredOn = new IconToggleButton { ColorMode = IconColorMode.Colored, HighlightWhenOn = true, IsChecked = true };
        using var host = Show(new StackPanel { Children = { outlined, filled, disabled, on, colouredOn } });
        FluentHost.UseHighContrast(host);

        var filledFill = Part<Border>(filled, "Root").Background;
        var onFill = Part<Border>(on, "Root").Background;
        FluentHost.AssertVisible(
            host,
            ("outlined frame", Part<Border>(outlined, "Root").BorderBrush, null),
            ("outlined icon", outlined.ActualIconBrush, null),
            ("filled fill", filledFill, null),
            ("filled icon", filled.ActualIconBrush, filledFill),
            ("disabled frame", Part<Border>(disabled, "Root").BorderBrush, null),
            ("disabled icon", disabled.ActualIconBrush, null),
            ("checked fill", onFill, null),
            ("checked icon", on.ActualIconBrush, onFill),
            ("coloured checked frame", Part<Border>(colouredOn, "Root").BorderBrush, null),
            ("coloured checked label", colouredOn.Foreground, null));
    }

    [StaFact]
    public void A_fluent_split_button_has_the_fluent_button_frame_and_a_rounded_flyout_with_a_shadow_layer_of_its_own()
    {
        var sut = new SplitButton { Content = "Save", DropdownContent = new TextBlock { Text = "More" } };
        using var host = Show(sut);

        Assert.Equal(32, sut.ActualHeight, 1);
        var frame = Part<ClipBorder>(sut, "OuterBorder");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), BrushColor(frame.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrokeDefault"), BrushColor(frame.BorderBrush));
        Assert.Equal(new CornerRadius(4), frame.CornerRadius);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(sut.Foreground));
        Assert.Same(host.Window.FindResource("AtcApps.Styles.Fluent.FocusVisual"), sut.FocusVisualStyle);

        var popup = Part<Popup>(sut, "PART_Popup");
        Assert.Equal(PopupCornerPreference.Default, Atc.Wpf.Theming.Helpers.PopupCornerHelper.GetPreference(popup));
        var surface = Part<ClipBorder>(sut, "PopupBorder");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.FlyoutBackground"), BrushColor(surface.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SurfaceStrokeFlyout"), BrushColor(surface.BorderBrush));
        Assert.Equal(new CornerRadius(8), surface.CornerRadius);
        Assert.Null(surface.Effect);
    }

    [StaFact]
    public void A_disabled_fluent_split_button_has_the_fluent_disabled_fill_and_text()
    {
        var sut = new SplitButton { Content = "Save", IsEnabled = false };
        using var host = Show(sut);

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDisabled"), BrushColor(Part<ClipBorder>(sut, "OuterBorder").Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextDisabled"), BrushColor(sut.Foreground));
        Assert.Equal(1, sut.Opacity);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_split_button()
    {
        var sut = new SplitButton { Content = "Save" };
        using var host = Show(sut);
        var frame = Part<ClipBorder>(sut, "OuterBorder");
        var light = BrushColor(frame.Background);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(frame.Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), dark);
    }

    [StaFact]
    public void A_fluent_split_button_keeps_its_frame_divider_and_arrow_in_high_contrast()
    {
        var sut = new SplitButton { Content = "Save" };
        var disabled = new SplitButton { Content = "Save", IsEnabled = false };
        using var host = Show(new StackPanel { Children = { sut, disabled } });
        FluentHost.UseHighContrast(host);

        FluentHost.AssertVisible(
            host,
            ("frame", Part<ClipBorder>(sut, "OuterBorder").BorderBrush, null),
            ("divider", Part<Border>(sut, "Divider").Background, null),
            ("arrow", Part<System.Windows.Shapes.Path>(sut, "ArrowPath").Stroke, null),
            ("disabled frame", Part<ClipBorder>(disabled, "OuterBorder").BorderBrush, null),
            ("disabled arrow", Part<System.Windows.Shapes.Path>(disabled, "ArrowPath").Stroke, null));
    }

    [StaFact]
    public void A_fluent_image_button_has_the_fluent_button_frame()
    {
        var sut = new ImageButton { Content = "Open" };
        using var host = Show(sut);

        Assert.Equal(32, sut.ActualHeight, 1);
        var frame = Part<ClipBorder>(sut, "Border");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), BrushColor(frame.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrokeDefault"), BrushColor(frame.BorderBrush));
        Assert.Equal(new CornerRadius(4), frame.CornerRadius);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrokeSecondary"), BrushColor(Part<ClipBorder>(sut, "ElevationBorder").BorderBrush));
        Assert.Same(host.Window.FindResource("AtcApps.Styles.Fluent.FocusVisual"), sut.FocusVisualStyle);
    }

    [StaTheory]
    [InlineData("AtcApps.Styles.ImageButton.Small", 24)]
    [InlineData("AtcApps.Styles.ImageButton.Large", 40)]
    [InlineData("ImageButtonPrimary.Small", 24)]
    [InlineData("ImageButtonDanger.Outline.Large", 40)]
    public void The_small_and_large_fluent_image_buttons_have_the_fluent_heights(
        string styleKey,
        double minHeight)
    {
        var sut = new ImageButton { Content = "Open" };
        using var host = Show(sut);

        sut.Style = (Style)host.Window.FindResource(styleKey);
        host.Settle();

        Assert.Equal(minHeight, sut.MinHeight);
        Assert.Equal(new CornerRadius(4), Part<ClipBorder>(sut, "Border").CornerRadius);
    }

    [StaFact]
    public void A_primary_fluent_image_button_keeps_its_bootstrap_colors_on_the_fluent_frame()
    {
        var sut = new ImageButton { Content = "Open" };
        using var host = Show(sut);

        sut.Style = (Style)host.Window.FindResource("ImageButtonPrimary");
        host.Settle();

        var frame = Part<ClipBorder>(sut, "Border");
        Assert.Equal(BrushColor((Brush)host.Window.FindResource("AtcApps.Brushes.Bootstrap.Blue500")), BrushColor(frame.Background));
        Assert.Equal(32, sut.ActualHeight, 1);
    }

    [StaFact]
    public void A_default_fluent_image_button_is_the_accent_with_text_on_accent()
    {
        var sut = new ImageButton { Content = "Open", IsDefault = true };
        using var host = Show(sut);

        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(Part<ClipBorder>(sut, "Border").Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextOnAccentPrimary"), BrushColor(sut.Foreground));
    }

    [StaFact]
    public void A_disabled_fluent_image_button_has_the_fluent_disabled_fill_and_text()
    {
        var sut = new ImageButton { Content = "Open", IsEnabled = false };
        using var host = Show(sut);

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDisabled"), BrushColor(Part<ClipBorder>(sut, "Border").Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextDisabled"), BrushColor(Part<ContentControl>(sut, "PART_ContentPresenter").Foreground));
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_image_button()
    {
        var sut = new ImageButton { Content = "Open" };
        using var host = Show(sut);
        var frame = Part<ClipBorder>(sut, "Border");
        var light = BrushColor(frame.Background);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(frame.Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), dark);
    }

    [StaFact]
    public void A_fluent_image_button_keeps_its_frame_and_text_in_high_contrast()
    {
        var sut = new ImageButton { Content = "Open" };
        var isDefault = new ImageButton { Content = "Open", IsDefault = true };
        var disabled = new ImageButton { Content = "Open", IsEnabled = false };
        using var host = Show(new StackPanel { Children = { sut, isDefault, disabled } });
        FluentHost.UseHighContrast(host);

        var defaultFill = Part<ClipBorder>(isDefault, "Border").Background;
        FluentHost.AssertVisible(
            host,
            ("frame", Part<ClipBorder>(sut, "Border").BorderBrush, null),
            ("text", sut.Foreground, null),
            ("default fill", defaultFill, null),
            ("default text", isDefault.Foreground, defaultFill),
            ("disabled frame", Part<ClipBorder>(disabled, "Border").BorderBrush, null),
            ("disabled text", Part<ContentControl>(disabled, "PART_ContentPresenter").Foreground, null));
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