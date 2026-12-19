namespace Atc.Wpf.Controls.Tests.Styles;

/// <summary>
/// The Fluent look of Atc's data display controls (Styles/Fluent/*.xaml of Atc.Wpf.Controls): WinUI's InfoBar, card,
/// flyout, selector bar, info badge, breadcrumb bar and pips, in every theme, in high contrast and right to left.
/// </summary>
public sealed class FluentDataDisplayTests
{
    [StaTheory]
    [InlineData(AlertSeverity.Info, "AtcApps.Colors.Fluent.SystemFillAttentionBackground", "AtcApps.Colors.AccentBase", "AtcApps.Colors.Fluent.TextOnAccentPrimary")]
    [InlineData(AlertSeverity.Success, "AtcApps.Colors.Fluent.SystemFillSuccessBackground", "AtcApps.Colors.Fluent.SystemFillSuccess", "AtcApps.Colors.Fluent.SolidBackgroundBase")]
    [InlineData(AlertSeverity.Warning, "AtcApps.Colors.Fluent.SystemFillCautionBackground", "AtcApps.Colors.Fluent.SystemFillCaution", "AtcApps.Colors.Fluent.SolidBackgroundBase")]
    [InlineData(AlertSeverity.Error, "AtcApps.Colors.Fluent.SystemFillCriticalBackground", "AtcApps.Colors.Fluent.SystemFillCritical", "AtcApps.Colors.Fluent.SolidBackgroundBase")]
    public void A_fluent_alert_is_an_info_bar_with_the_background_and_glyph_of_its_severity(
        AlertSeverity severity,
        string backgroundKey,
        string glyphKey,
        string markKey)
    {
        var sut = new Alert { Severity = severity, Content = "Message" };
        using var host = Show(sut);

        var frame = Part<Border>(sut, "PART_Border");
        Assert.Equal(Color(host, backgroundKey), BrushColor(frame.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardStrokeDefault"), BrushColor(frame.BorderBrush));
        Assert.Equal(new Thickness(1), frame.BorderThickness);
        Assert.Equal(new CornerRadius(4), frame.CornerRadius);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(sut.Foreground));

        var circle = Part<System.Windows.Shapes.Ellipse>(sut, "SeverityCircle");
        Assert.Equal(16, circle.ActualWidth, 1);
        Assert.Equal(Color(host, glyphKey), BrushColor(circle.Fill));
        Assert.Equal(Color(host, markKey), BrushColor(Part<System.Windows.Shapes.Path>(sut, "SeverityGlyph").Stroke));
    }

    [StaFact]
    public void The_glyph_of_a_fluent_alert_follows_its_severity()
    {
        var shapes = new List<string>();

        foreach (var severity in Enum.GetValues<AlertSeverity>())
        {
            var sut = new Alert { Severity = severity, Content = "Message" };
            using var host = Show(sut);

            shapes.Add(Part<System.Windows.Shapes.Path>(sut, "SeverityGlyph").Data.ToString(CultureInfo.InvariantCulture));
        }

        Assert.Equal(shapes.Count, shapes.Distinct(StringComparer.Ordinal).Count());
    }

    /// <summary>
    /// A Text alert has no fill and no frame, so the glyph alone tells the severities apart.
    /// </summary>
    [StaFact]
    public void The_glyphs_of_fluent_text_alerts_have_the_color_of_their_severity()
    {
        var alerts = Enum.GetValues<AlertSeverity>()
            .Select(x => new Alert { Severity = x, Variant = AlertVariant.Text, Content = "Message" })
            .ToList();
        var panel = new StackPanel();
        alerts.ForEach(x => panel.Children.Add(x));
        using var host = Show(panel);

        var circles = alerts
            .Select(x => BrushColor(Part<System.Windows.Shapes.Ellipse>(x, "SeverityCircle").Fill))
            .ToList();

        Assert.Equal(
            [
                Color(host, "AtcApps.Colors.AccentBase"),
                Color(host, "AtcApps.Colors.Fluent.SystemFillSuccess"),
                Color(host, "AtcApps.Colors.Fluent.SystemFillCaution"),
                Color(host, "AtcApps.Colors.Fluent.SystemFillCritical"),
            ],
            circles);
        Assert.Equal(4, circles.Distinct().Count());
    }

    [StaFact]
    public void The_marks_of_a_fluent_alert_stand_out_from_their_circles_in_the_dark_theme()
    {
        var alerts = Enum.GetValues<AlertSeverity>()
            .Select(x => new Alert { Severity = x, Content = "Message" })
            .ToList();
        var panel = new StackPanel();
        alerts.ForEach(x => panel.Children.Add(x));
        using var host = Show(panel);
        FluentHost.UseTheme(host, "Dark");

        foreach (var alert in alerts)
        {
            var circle = BrushColor(Part<System.Windows.Shapes.Ellipse>(alert, "SeverityCircle").Fill);
            var mark = BrushColor(Part<System.Windows.Shapes.Path>(alert, "SeverityGlyph").Stroke);
            Assert.True(Luminance(circle) - Luminance(mark) is > 0.4 or < -0.4, $"{alert.Severity}: the mark {mark} on {circle}");
        }
    }

    [StaFact]
    public void A_dismissible_fluent_alert_has_a_subtle_close_button_with_the_fluent_focus_visual()
    {
        var sut = new Alert { Content = "Message", IsDismissible = true };
        using var host = Show(sut);

        var button = Part<Button>(sut, "PART_CloseButton");
        var root = FindNamed<Border>(button, "Root");
        Assert.Equal(new CornerRadius(4), root.CornerRadius);
        Assert.Equal(0, BrushColor(root.Background).A);
        Assert.Same(host.Window.FindResource("AtcApps.Styles.Fluent.FocusVisual"), button.FocusVisualStyle);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_alert()
    {
        var sut = new Alert { Severity = AlertSeverity.Success, Content = "Message" };
        using var host = Show(sut);
        var frame = Part<Border>(sut, "PART_Border");
        var light = BrushColor(frame.Background);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(frame.Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SystemFillSuccessBackground"), dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(sut.Foreground));
    }

    [StaFact]
    public void A_fluent_alert_keeps_its_frame_glyph_and_text_in_high_contrast()
    {
        var alerts = Enum.GetValues<AlertSeverity>()
            .Select(x => new Alert { Severity = x, Content = "Message" })
            .ToList();
        var panel = new StackPanel();
        alerts.ForEach(x => panel.Children.Add(x));
        using var host = Show(panel);
        FluentHost.UseHighContrast(host);

        foreach (var alert in alerts)
        {
            var frame = Part<Border>(alert, "PART_Border");
            var circle = Part<System.Windows.Shapes.Ellipse>(alert, "SeverityCircle").Fill;
            FluentHost.AssertVisible(
                host,
                ($"{alert.Severity} frame", frame.BorderBrush, frame.Background),
                ($"{alert.Severity} circle", circle, frame.Background),
                ($"{alert.Severity} glyph", Part<System.Windows.Shapes.Path>(alert, "SeverityGlyph").Stroke, circle),
                ($"{alert.Severity} text", alert.Foreground, frame.Background));
        }
    }

    [StaFact]
    public void A_fluent_card_has_the_card_fill_and_stroke_with_the_overlay_corners_and_a_plain_header()
    {
        var sut = new Card { Header = "Header", Content = "Content", Width = 200 };
        using var host = Show(sut);

        var frame = Part<Border>(sut, "CardBorder");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardBackgroundDefault"), BrushColor(frame.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardStrokeDefault"), BrushColor(frame.BorderBrush));
        Assert.Equal(new Thickness(1), frame.BorderThickness);
        Assert.Equal(new CornerRadius(8), frame.CornerRadius);
        Assert.Null(Part<Border>(sut, "HeaderBorder").Background);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(TextElement.GetForeground(Part<ContentPresenter>(sut, "HeaderContent"))));
        Assert.Equal(6, Assert.IsType<DropShadowEffect>(sut.Effect).BlurRadius);
    }

    /// <summary>
    /// The card fill is see-through (70 % white in the light theme): without an opaque base under it the shadow shows
    /// through and greys the card, and a second shadow on the frame darkens it more.
    /// </summary>
    [StaFact]
    public void A_fluent_card_draws_one_shadow_under_an_opaque_base()
    {
        var sut = new Card { Header = "Header", Content = "Content", Width = 200 };
        using var host = Show(sut);

        var surface = Part<Border>(sut, "CardSurface");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SolidBackgroundBase"), BrushColor(surface.Background));
        Assert.Equal(255, BrushColor(surface.Background).A);
        Assert.Equal(new CornerRadius(8), surface.CornerRadius);
        Assert.Null(Part<Border>(sut, "CardBorder").Effect);
        Assert.IsType<DropShadowEffect>(sut.Effect);
    }

    [StaFact]
    public void An_expandable_fluent_card_has_a_subtle_chevron_toggle_with_the_fluent_focus_visual()
    {
        var sut = new Card { Header = "Header", Content = "Content", IsExpandable = true, Width = 200 };
        using var host = Show(sut);

        var toggle = Part<ToggleButton>(sut, "ExpanderToggleButton");
        Assert.Equal(0, BrushColor(CardHelper.GetToggleCircleFill(sut)).A);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SubtleFillSecondary"), BrushColor(CardHelper.GetToggleCircleFillMouseOver(sut)));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(CardHelper.GetToggleArrowStroke(sut)));
        Assert.Same(host.Window.FindResource("AtcApps.Styles.Fluent.FocusVisual"), toggle.FocusVisualStyle);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_card()
    {
        var sut = new Card { Header = "Header", Content = "Content", Width = 200 };
        using var host = Show(sut);
        var frame = Part<Border>(sut, "CardBorder");
        var light = BrushColor(frame.BorderBrush);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(frame.BorderBrush);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardStrokeDefault"), dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(TextElement.GetForeground(Part<ContentPresenter>(sut, "HeaderContent"))));
    }

    [StaFact]
    public void A_fluent_popover_is_a_rounded_flyout_with_a_shadow_layer_of_its_own()
    {
        var sut = new Popover { Anchor = new Button { Content = "Open" }, PopoverContent = new TextBlock { Text = "Content" } };
        using var host = Show(sut);

        var popup = Part<Popup>(sut, "PART_Popup");
        Assert.Equal(PopupCornerPreference.Default, Atc.Wpf.Theming.Helpers.PopupCornerHelper.GetPreference(popup));
        var surface = Part<ClipBorder>(sut, "PopoverBorder");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.FlyoutBackground"), BrushColor(surface.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SurfaceStrokeFlyout"), BrushColor(surface.BorderBrush));
        Assert.Equal(new CornerRadius(8), surface.CornerRadius);
        Assert.Null(surface.Effect);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_popover()
    {
        var sut = new Popover { Anchor = new Button { Content = "Open" }, PopoverContent = new TextBlock { Text = "Content" } };
        using var host = Show(sut);
        var surface = Part<ClipBorder>(sut, "PopoverBorder");
        var light = BrushColor(surface.Background);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(surface.Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.FlyoutBackground"), dark);
    }

    [StaFact]
    public void A_fluent_chip_is_a_pill_with_the_control_fill_and_the_fluent_focus_visual()
    {
        var sut = new Chip { Content = "Chip" };
        using var host = Show(sut);

        var frame = Part<Border>(sut, "PART_Border");
        Assert.Equal(new CornerRadius(16), frame.CornerRadius);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), BrushColor(frame.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrokeDefault"), BrushColor(frame.BorderBrush));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillSecondary"), BrushColor(sut.HoverBackground));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(sut.Foreground));
        Assert.Same(host.Window.FindResource("AtcApps.Styles.Fluent.FocusVisual"), sut.FocusVisualStyle);
    }

    [StaFact]
    public void A_selected_fluent_chip_is_the_accent_with_text_on_accent()
    {
        var sut = new Chip { Content = "Chip", Variant = ChipVariant.Filter, IsSelected = true };
        using var host = Show(sut);

        var frame = Part<Border>(sut, "PART_Border");
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(frame.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextOnAccentPrimary"), BrushColor(sut.Foreground));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextOnAccentPrimary"), BrushColor(Part<System.Windows.Shapes.Path>(sut, "PART_Checkmark").Stroke));
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_chip()
    {
        var sut = new Chip { Content = "Chip" };
        using var host = Show(sut);
        var frame = Part<Border>(sut, "PART_Border");
        var light = BrushColor(frame.Background);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(frame.Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), dark);
    }

    [StaFact]
    public void A_fluent_chip_keeps_its_frame_and_selection_in_high_contrast()
    {
        var chip = new Chip { Content = "Chip" };
        var selected = new Chip { Content = "Selected", IsSelected = true };
        var disabled = new Chip { Content = "Disabled", IsEnabled = false };
        using var host = Show(new StackPanel { Children = { chip, selected, disabled } });
        FluentHost.UseHighContrast(host);

        var selectedFill = Part<Border>(selected, "PART_Border").Background;
        FluentHost.AssertVisible(
            host,
            ("frame", Part<Border>(chip, "PART_Border").BorderBrush, null),
            ("text", chip.Foreground, Part<Border>(chip, "PART_Border").Background),
            ("selected fill", selectedFill, null),
            ("selected text", selected.Foreground, selectedFill),
            ("disabled frame", Part<Border>(disabled, "PART_Border").BorderBrush, null),
            ("disabled text", disabled.Foreground, null));
    }

    [StaFact]
    public void A_fluent_segmented_row_is_a_track_with_a_raised_selected_segment_and_an_accent_pill()
    {
        var sut = CreateSegmented();
        using var host = Show(sut);

        var track = Part<Border>(sut, "PART_Border");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlAltFillSecondary"), BrushColor(track.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrokeDefault"), BrushColor(track.BorderBrush));
        Assert.Equal(new Thickness(1), track.BorderThickness);
        Assert.Equal(new CornerRadius(4), track.CornerRadius);

        var selected = Part<Border>(sut.Items[1], "PART_Border");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), BrushColor(selected.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrokeDefault"), BrushColor(selected.BorderBrush));
        Assert.Equal(new CornerRadius(4), selected.CornerRadius);

        var pill = Part<Border>(sut.Items[1], "SelectionPill");
        Assert.Equal(Visibility.Visible, pill.Visibility);
        Assert.Equal(16, pill.ActualWidth, 1);
        Assert.Equal(3, pill.ActualHeight, 1);
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(pill.Background));
        var item = sut.Items[1].TransformToAncestor(host.Window).TransformBounds(new Rect(sut.Items[1].RenderSize));
        var bounds = pill.TransformToAncestor(host.Window).TransformBounds(new Rect(pill.RenderSize));
        Assert.Equal(item.Left + (item.Width / 2), bounds.Left + (bounds.Width / 2), 1);
        Assert.True(item.Bottom - bounds.Bottom < 4, $"The pill ends {item.Bottom - bounds.Bottom} above the segment's bottom");

        Assert.Equal(Visibility.Collapsed, Part<Border>(sut.Items[0], "SelectionPill").Visibility);
        Assert.Equal(0, BrushColor(Part<Border>(sut.Items[0], "PART_Border").Background).A);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SubtleFillSecondary"), BrushColor(sut.HoverBackground));
        Assert.Same(host.Window.FindResource("AtcApps.Styles.Fluent.FocusVisual"), sut.Items[0].FocusVisualStyle);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_segmented_row()
    {
        var sut = CreateSegmented();
        using var host = Show(sut);
        var track = Part<Border>(sut, "PART_Border");
        var light = BrushColor(track.Background);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(track.Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlAltFillSecondary"), dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), BrushColor(Part<Border>(sut.Items[1], "PART_Border").Background));
    }

    [StaFact]
    public void A_fluent_segmented_row_keeps_its_selection_in_high_contrast()
    {
        var sut = CreateSegmented();
        using var host = Show(sut);
        FluentHost.UseHighContrast(host);

        var track = Part<Border>(sut, "PART_Border");
        var selected = Part<Border>(sut.Items[1], "PART_Border");
        FluentHost.AssertVisible(
            host,
            ("track frame", track.BorderBrush, track.Background),
            ("selected frame", selected.BorderBrush, track.Background),
            ("selection pill", Part<Border>(sut.Items[1], "SelectionPill").Background, selected.Background),
            ("selected text", sut.Items[1].Foreground, selected.Background),
            ("text", sut.Items[0].Foreground, track.Background));
    }

    [StaFact]
    public void A_fluent_stepper_draws_done_and_active_steps_as_accent_circles_and_pending_steps_as_rings()
    {
        var sut = CreateStepper();
        using var host = Show(sut);

        var done = Step(sut, 0);
        var active = Step(sut, 1);
        var pending = Step(sut, 2);
        var accent = Color(host, "AtcApps.Colors.AccentBase");
        var onAccent = Color(host, "AtcApps.Colors.Fluent.TextOnAccentPrimary");

        Assert.Equal(accent, BrushColor(StepPart<Border>(done, "PART_Indicator").Background));
        Assert.Equal(onAccent, BrushColor(StepPart<TextBlock>(done, "PART_IndicatorText").Foreground));
        Assert.Equal(accent, BrushColor(StepPart<Border>(active, "PART_Indicator").Background));
        Assert.Equal(onAccent, BrushColor(StepPart<TextBlock>(active, "PART_IndicatorText").Foreground));

        var ring = StepPart<Border>(pending, "PART_Indicator");
        Assert.Equal(0, BrushColor(ring.Background).A);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDefault"), BrushColor(ring.BorderBrush));
        Assert.Equal(new Thickness(1), ring.BorderThickness);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), BrushColor(StepPart<TextBlock>(pending, "PART_IndicatorText").Foreground));

        Assert.Equal(accent, BrushColor(StepPart<System.Windows.Shapes.Line>(done, "PART_Connector").Stroke));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.DividerStrokeDefault"), BrushColor(StepPart<System.Windows.Shapes.Line>(active, "PART_Connector").Stroke));

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(StepPart<TextBlock>(active, "StepTitle").Foreground));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), BrushColor(StepPart<TextBlock>(done, "StepTitle").Foreground));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), BrushColor(StepPart<TextBlock>(pending, "StepTitle").Foreground));
        Assert.Equal(1, StepPart<FrameworkElement>(pending, "StepRoot").Opacity);
        Assert.Same(host.Window.FindResource("AtcApps.Styles.Fluent.FocusVisual"), active.FocusVisualStyle);
    }

    [StaFact]
    public void A_fluent_stepper_draws_a_step_in_error_in_the_critical_color()
    {
        var sut = CreateStepper();
        sut.Items[2].Status = StepperStepStatus.Error;
        using var host = Show(sut);

        var error = Step(sut, 2);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SystemFillCritical"), BrushColor(StepPart<Border>(error, "PART_Indicator").Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SolidBackgroundBase"), BrushColor(StepPart<TextBlock>(error, "PART_IndicatorText").Foreground));
    }

    [StaFact]
    public void A_disabled_fluent_stepper_draws_its_steps_in_the_disabled_colors()
    {
        var sut = CreateStepper();
        sut.IsEnabled = false;
        using var host = Show(sut);

        var done = Step(sut, 0);
        var pending = Step(sut, 2);
        var circle = StepPart<Border>(done, "PART_Indicator");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.AccentDisabled"), BrushColor(circle.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDisabled"), BrushColor(circle.BorderBrush));
        Assert.Equal(new Thickness(1), circle.BorderThickness);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextOnAccentDisabled"), BrushColor(StepPart<TextBlock>(done, "PART_IndicatorText").Foreground));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextDisabled"), BrushColor(StepPart<TextBlock>(done, "StepTitle").Foreground));

        var ring = StepPart<Border>(pending, "PART_Indicator");
        Assert.Equal(0, BrushColor(ring.Background).A);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDisabled"), BrushColor(ring.BorderBrush));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextDisabled"), BrushColor(StepPart<TextBlock>(pending, "PART_IndicatorText").Foreground));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextDisabled"), BrushColor(StepPart<TextBlock>(pending, "StepTitle").Foreground));
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_stepper()
    {
        var sut = CreateStepper();
        using var host = Show(sut);
        var ring = StepPart<Border>(Step(sut, 2), "PART_Indicator");
        var light = BrushColor(ring.BorderBrush);

        FluentHost.UseTheme(host, "Dark");

        ring = StepPart<Border>(Step(sut, 2), "PART_Indicator");
        var dark = BrushColor(ring.BorderBrush);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDefault"), dark);
    }

    [StaFact]
    public void A_fluent_stepper_keeps_its_states_visible_in_high_contrast()
    {
        var sut = CreateStepper();
        using var host = Show(sut);
        FluentHost.UseHighContrast(host);

        var done = Step(sut, 0);
        var active = Step(sut, 1);
        var pending = Step(sut, 2);
        var doneFill = StepPart<Border>(done, "PART_Indicator").Background;
        var activeFill = StepPart<Border>(active, "PART_Indicator").Background;
        FluentHost.AssertVisible(
            host,
            ("done circle", doneFill, null),
            ("done mark", StepPart<TextBlock>(done, "PART_IndicatorText").Foreground, doneFill),
            ("active circle", activeFill, null),
            ("active number", StepPart<TextBlock>(active, "PART_IndicatorText").Foreground, activeFill),
            ("pending ring", StepPart<Border>(pending, "PART_Indicator").BorderBrush, null),
            ("pending number", StepPart<TextBlock>(pending, "PART_IndicatorText").Foreground, null),
            ("done line", StepPart<System.Windows.Shapes.Line>(done, "PART_Connector").Stroke, null),
            ("pending title", StepPart<TextBlock>(pending, "StepTitle").Foreground, null),
            ("active title", StepPart<TextBlock>(active, "StepTitle").Foreground, null));
    }

    [StaFact]
    public void A_disabled_fluent_stepper_keeps_its_steps_visible_in_high_contrast()
    {
        var sut = CreateStepper();
        sut.IsEnabled = false;
        using var host = Show(sut);
        FluentHost.UseHighContrast(host);

        var done = Step(sut, 0);
        var pending = Step(sut, 2);
        var doneCircle = StepPart<Border>(done, "PART_Indicator");
        FluentHost.AssertVisible(
            host,
            ("disabled done ring", doneCircle.BorderBrush, null),
            ("disabled done mark", StepPart<TextBlock>(done, "PART_IndicatorText").Foreground, doneCircle.Background),
            ("disabled pending ring", StepPart<Border>(pending, "PART_Indicator").BorderBrush, null),
            ("disabled pending number", StepPart<TextBlock>(pending, "PART_IndicatorText").Foreground, null),
            ("disabled title", StepPart<TextBlock>(done, "StepTitle").Foreground, null));
    }

    [StaFact]
    public void A_fluent_badge_is_an_info_badge_in_the_accent_with_text_on_accent()
    {
        var sut = new Badge { Content = new Border { Width = 32, Height = 32 }, BadgeContent = 5 };
        using var host = Show(sut);

        var badge = Part<Border>(sut, "PART_Badge");
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(badge.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextOnAccentPrimary"), BrushColor(TextElement.GetForeground(Part<ContentPresenter>(sut, "PART_BadgeContent"))));
        Assert.Equal(badge.ActualHeight / 2, badge.CornerRadius.TopLeft, 1);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_badge()
    {
        var sut = new Badge { Content = new Border { Width = 32, Height = 32 }, BadgeContent = 5 };
        using var host = Show(sut);
        var badge = Part<Border>(sut, "PART_Badge");

        FluentHost.UseTheme(host, "Dark");

        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(badge.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextOnAccentPrimary"), BrushColor(TextElement.GetForeground(Part<ContentPresenter>(sut, "PART_BadgeContent"))));
    }

    [StaFact]
    public void A_fluent_breadcrumb_is_a_breadcrumb_bar_with_secondary_items_a_primary_current_item_and_chevrons()
    {
        var sut = CreateBreadcrumb();
        using var host = Show(sut);

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), BrushColor(Text(sut.Items[0]).Foreground));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(Text(sut.Items[2]).Foreground));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(sut.Items[0].HoverForeground));
        Assert.Same(host.Window.FindResource("AtcApps.Styles.Fluent.FocusVisual"), sut.Items[0].FocusVisualStyle);

        var chevron = Chevron(sut, 0);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), BrushColor(chevron.Stroke));
        Assert.Empty(Descendants<TextBlock>(Separator(sut, 0)));
    }

    [StaFact]
    public void A_fluent_breadcrumb_keeps_an_apps_own_separator()
    {
        var sut = CreateBreadcrumb();
        sut.Separator = "|";
        using var host = Show(sut);

        Assert.DoesNotContain(Descendants<System.Windows.Shapes.Path>(Separator(sut, 0)), x => x.IsVisible);
        Assert.Contains(Descendants<TextBlock>(Separator(sut, 0)), x => x.Text == "|");
    }

    [StaFact]
    public void The_chevrons_of_a_fluent_breadcrumb_point_the_other_way_right_to_left()
    {
        var leftToRight = CreateBreadcrumb();
        var rightToLeft = CreateBreadcrumb();

        using (var host = Show(leftToRight))
        {
            Assert.True(ChevronPointsRight(host, leftToRight), "The chevron points left, left to right");
        }

        using (var host = FluentHost.Show(rightToLeft, flowDirection: FlowDirection.RightToLeft))
        {
            Assert.False(ChevronPointsRight(host, rightToLeft), "The chevron points right, right to left");
        }
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_breadcrumb()
    {
        var sut = CreateBreadcrumb();
        using var host = Show(sut);
        var light = BrushColor(Chevron(sut, 0).Stroke);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(Chevron(sut, 0).Stroke);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), dark);
    }

    [StaFact]
    public void A_fluent_divider_draws_its_line_in_the_divider_stroke()
    {
        var sut = new Divider { Content = "Section", Width = 300 };
        using var host = Show(sut);

        var lines = Descendants<System.Windows.Shapes.Line>(sut).ToList();
        Assert.Equal(2, lines.Count);
        Assert.All(lines, x => Assert.Equal(Color(host, "AtcApps.Colors.Fluent.DividerStrokeDefault"), BrushColor(x.Stroke)));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), BrushColor(sut.Foreground));
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_divider()
    {
        var sut = new Divider { Content = "Section", Width = 300 };
        using var host = Show(sut);
        var light = BrushColor(Descendants<System.Windows.Shapes.Line>(sut).First().Stroke);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(Descendants<System.Windows.Shapes.Line>(sut).First().Stroke);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.DividerStrokeDefault"), dark);
    }

    [StaFact]
    public void A_fluent_empty_state_message_has_a_tertiary_glyph_and_secondary_text()
    {
        var sut = CreateEmptyStateMessage();
        using var host = Show(sut);

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextTertiary"), BrushColor(Part<System.Windows.Shapes.Path>(sut, "PART_Icon").Stroke));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(Part<TextBlock>(sut, "PART_Title").Foreground));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), BrushColor(Part<TextBlock>(sut, "PART_Description").Foreground));
        Assert.Equal(Visibility.Visible, Part<Button>(sut, "PART_Button").Visibility);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_empty_state_message()
    {
        var sut = CreateEmptyStateMessage();
        using var host = Show(sut);
        var light = BrushColor(Part<TextBlock>(sut, "PART_Description").Foreground);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(Part<TextBlock>(sut, "PART_Description").Foreground);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), dark);
    }

    [StaFact]
    public void A_fluent_timeline_has_a_divider_line_and_accent_dots()
    {
        var sut = CreateTimeline();
        using var host = Show(sut);

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.DividerStrokeDefault"), BrushColor(sut.LineBrush));
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(sut.DotBrush));
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_timeline()
    {
        var sut = CreateTimeline();
        using var host = Show(sut);
        var light = BrushColor(sut.LineBrush);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(sut.LineBrush);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.DividerStrokeDefault"), dark);
    }

    [StaFact]
    public void A_fluent_carousel_has_subtle_arrow_buttons_and_pips()
    {
        var sut = CreateCarousel();
        using var host = Show(sut);

        var next = Part<Button>(sut, "PART_NextButton");
        var frame = FindNamed<Border>(next, "PART_Border");
        Assert.Equal(new CornerRadius(4), frame.CornerRadius);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), BrushColor(frame.Background));
        Assert.Equal(1, next.Opacity);
        Assert.Same(host.Window.FindResource("AtcApps.Styles.Fluent.FocusVisual"), next.FocusVisualStyle);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(Part<System.Windows.Shapes.Path>(sut, "NextGlyph").Stroke));

        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(sut.IndicatorActiveBrush));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), BrushColor(sut.IndicatorInactiveBrush));
        Assert.Equal(6, sut.IndicatorSize);
    }

    /// <summary>
    /// The pips have one size, so the current one must stand out by its color: the accent (the highlight color in high
    /// contrast, where every text color is the window text color) next to the secondary text color of the others.
    /// </summary>
    [StaTheory]
    [InlineData("Light")]
    [InlineData("Dark")]
    [InlineData("HighContrast")]
    public void The_current_pip_of_a_fluent_carousel_is_drawn_in_the_accent_and_stands_out_from_the_others(
        string theme)
    {
        var sut = CreateCarousel();
        using var host = Show(sut);

        if (theme == "HighContrast")
        {
            FluentHost.UseHighContrast(host);
        }
        else
        {
            FluentHost.UseTheme(host, theme);
        }

        // The shown row of pips (the template has a row for each place the pips can go)
        var pips = Descendants<CarouselIndicator>(sut).Where(x => x.IsVisible).ToList();
        Assert.Equal(3, pips.Count);
        var current = PipColor(host, pips[0]);
        var other = PipColor(host, pips[1]);
        var background = Color(host, "AtcApps.Colors.ThemeBackground");

        Assert.True(pips[0].IsSelected);
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), current);
        Assert.False(FluentHost.SameColor(current, other), $"the current pip {current} and another pip {other}");
        Assert.False(FluentHost.SameColor(other, background), $"another pip {other} on {background}");
    }

    [StaFact]
    public void The_arrows_of_a_fluent_carousel_change_places_and_point_the_other_way_right_to_left()
    {
        var sut = CreateCarousel();
        using var host = FluentHost.Show(sut, flowDirection: FlowDirection.RightToLeft);

        var previous = Bounds(host, Part<Button>(sut, "PART_PreviousButton"));
        var next = Bounds(host, Part<Button>(sut, "PART_NextButton"));
        Assert.True(previous.Left > next.Left, "The previous arrow is not on the right, right to left");

        // The previous glyph is a chevron drawn pointing left (its tip at its left edge): right to left, the tip is on the right.
        var glyph = Part<System.Windows.Shapes.Path>(sut, "PreviousGlyph");
        var tip = glyph.TransformToAncestor(host.Window).Transform(new Point(0, glyph.RenderSize.Height / 2));
        var middle = glyph.TransformToAncestor(host.Window).Transform(new Point(glyph.RenderSize.Width / 2, glyph.RenderSize.Height / 2));
        Assert.True(tip.X > middle.X, "The previous chevron does not point right, right to left");
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_carousel()
    {
        var sut = CreateCarousel();
        using var host = Show(sut);
        var frame = FindNamed<Border>(Part<Button>(sut, "PART_NextButton"), "PART_Border");
        var light = BrushColor(frame.Background);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(frame.Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), dark);
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(sut.IndicatorActiveBrush));
    }

    private static Segmented CreateSegmented()
    {
        var sut = new Segmented();
        sut.Items.Add(new SegmentedItem { Key = "a", Content = "Alpha" });
        sut.Items.Add(new SegmentedItem { Key = "b", Content = "Beta" });
        sut.Items.Add(new SegmentedItem { Key = "c", Content = "Gamma" });
        sut.SelectedIndex = 1;
        return sut;
    }

    private static Stepper CreateStepper()
    {
        var sut = new Stepper { ActiveStepIndex = 1, Width = 400 };
        sut.Items.Add(new StepperItem { Title = "Done" });
        sut.Items.Add(new StepperItem { Title = "Active" });
        sut.Items.Add(new StepperItem { Title = "Pending" });
        return sut;
    }

    private static Breadcrumb CreateBreadcrumb()
    {
        var sut = new Breadcrumb();
        sut.Items.Add(new BreadcrumbItem { Content = "Home" });
        sut.Items.Add(new BreadcrumbItem { Content = "Products" });
        sut.Items.Add(new BreadcrumbItem { Content = "Laptops" });
        return sut;
    }

    private static EmptyStateMessage CreateEmptyStateMessage()
        => new()
        {
            Icon = Geometry.Parse("M4,4 L20,20"),
            Title = "No cameras yet",
            Description = "Add a camera to see it here.",
            CommandText = "Add",
            Command = ApplicationCommands.New,
        };

    private static Timeline CreateTimeline()
    {
        var sut = new Timeline { Width = 300 };
        sut.Items.Add(new TimelineItem { Content = "First" });
        sut.Items.Add(new TimelineItem { Content = "Second" });
        return sut;
    }

    private static Carousel CreateCarousel()
    {
        var sut = new Carousel { Width = 300, Height = 160, IsInfiniteLoop = true };
        sut.Items.Add(new TextBlock { Text = "One" });
        sut.Items.Add(new TextBlock { Text = "Two" });
        sut.Items.Add(new TextBlock { Text = "Three" });
        return sut;
    }

    private static StepperStepPresenter Step(
        Stepper stepper,
        int index)
        => Assert.IsType<StepperStepPresenter>(Part<Panel>(stepper, "PART_ItemsHost").Children[index]);

    private static T StepPart<T>(
        StepperStepPresenter step,
        string name)
        where T : class
        => Assert.IsType<T>(step.ContentTemplate.FindName(name, step), exactMatch: false);

    private static TextBlock Text(BreadcrumbItem item)
        => Descendants<TextBlock>(item).Single();

    private static ContentPresenter Separator(
        Breadcrumb breadcrumb,
        int index)
        => Part<StackPanel>(breadcrumb, "PART_ItemsHost").Children.OfType<ContentPresenter>().ElementAt(index);

    private static System.Windows.Shapes.Path Chevron(
        Breadcrumb breadcrumb,
        int index)
        => Descendants<System.Windows.Shapes.Path>(Separator(breadcrumb, index)).Single();

    private static bool ChevronPointsRight(
        OffScreenHost host,
        Breadcrumb breadcrumb)
    {
        var chevron = Chevron(breadcrumb, 0);

        // Drawn as an open angle with its tip at the right middle of its box.
        var tip = chevron.TransformToAncestor(host.Window).Transform(new Point(chevron.RenderSize.Width, chevron.RenderSize.Height / 2));
        var start = chevron.TransformToAncestor(host.Window).Transform(new Point(0, chevron.RenderSize.Height / 2));
        return tip.X > start.X;
    }

    /// <summary>
    /// The color drawn at the middle of a pip, in a picture of the whole view on the window's background.
    /// </summary>
    private static Color PipColor(
        OffScreenHost host,
        CarouselIndicator pip)
    {
        var picture = host.Picture();
        var centre = pip.TranslatePoint(new Point(pip.ActualWidth / 2, pip.ActualHeight / 2), host.View);
        var pixel = new byte[4];
        picture.CopyPixels(new Int32Rect((int)centre.X, (int)centre.Y, 1, 1), pixel, 4, 0);
        return System.Windows.Media.Color.FromArgb(pixel[3], pixel[2], pixel[1], pixel[0]);
    }

    private static double Luminance(Color color)
        => ((0.2126 * color.R) + (0.7152 * color.G) + (0.0722 * color.B)) / 255;

    private static Rect Bounds(
        OffScreenHost host,
        FrameworkElement element)
        => element.TransformToAncestor(host.Window).TransformBounds(new Rect(element.RenderSize));

    private static T FindNamed<T>(
        Control control,
        string name)
        where T : class
    {
        control.ApplyTemplate();
        return Assert.IsType<T>(control.Template.FindName(name, control), exactMatch: false);
    }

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