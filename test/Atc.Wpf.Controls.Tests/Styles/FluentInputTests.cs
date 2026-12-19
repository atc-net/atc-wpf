namespace Atc.Wpf.Controls.Tests.Styles;

/// <summary>
/// The Fluent look of Atc's own inputs (Styles/Fluent/*.xaml of Atc.Wpf.Controls): the number boxes have Fluent's text
/// box frame, the toggle switch is Fluent's pill and the range slider has Fluent's track and thumbs, in every theme,
/// in high contrast and right to left.
/// </summary>
public sealed class FluentInputTests
{
    public static TheoryData<string> NumericBoxes()
        => new()
        {
            nameof(NumericBox),
            nameof(IntegerBox),
            nameof(DecimalBox),
            nameof(CurrencyBox),
        };

    [StaTheory]
    [MemberData(nameof(NumericBoxes))]
    public void A_fluent_numeric_box_has_the_frame_of_a_fluent_text_box(
        string boxType)
    {
        var sut = CreateNumericBox(boxType);
        using var host = Show(sut);

        Assert.Equal(32, sut.ActualHeight, 1);
        var frame = Part<Border>(sut, "Base");
        Assert.Equal(new CornerRadius(4), frame.CornerRadius);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), BrushColor(frame.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrokeDefault"), BrushColor(frame.BorderBrush));
        var underline = Part<ClipBorder>(sut, "Underline");
        Assert.Equal(new Thickness(0, 0, 0, 1), underline.BorderThickness);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDefault"), BrushColor(underline.BorderBrush));
        Assert.Null(sut.FocusVisualStyle);
    }

    [StaFact]
    public void A_fluent_numeric_box_has_the_accent_underline_while_its_text_is_focused()
    {
        var sut = new NumericBox { Width = 160, Value = 5 };
        using var host = Show(sut);

        var textBox = Part<TextBox>(sut, "PART_TextBox");
        _ = textBox.Focus();
        host.Settle();

        Assert.True(textBox.IsFocused);
        var underline = Part<ClipBorder>(sut, "Underline");
        Assert.Equal(new Thickness(0, 0, 0, 2), underline.BorderThickness);
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(underline.BorderBrush));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillInputActive"), BrushColor(Part<Border>(sut, "Base").Background));
    }

    [StaFact]
    public void The_spin_buttons_of_a_fluent_numeric_box_are_subtle_with_glyphs_in_the_secondary_text_color()
    {
        var sut = new NumericBox { Width = 160, Value = 5 };
        using var host = Show(sut);

        var up = Part<RepeatButton>(sut, "PART_NumericUpButton");
        Assert.Equal(new CornerRadius(4), ControlsHelper.GetCornerRadius(up));
        Assert.Equal(Colors.Transparent.A, BrushColor(up.Background).A);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), BrushColor(Part<System.Windows.Shapes.Path>(sut, "PART_NumericUpButtonIcon").Fill));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), BrushColor(Part<System.Windows.Shapes.Path>(sut, "PART_NumericDownButtonIcon").Fill));
    }

    [StaFact]
    public void A_disabled_fluent_numeric_box_has_the_fluent_disabled_fill_and_text()
    {
        var sut = new NumericBox { Width = 160, Value = 5, IsEnabled = false };
        using var host = Show(sut);

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDisabled"), BrushColor(Part<Border>(sut, "Base").Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextDisabled"), BrushColor(Part<TextBox>(sut, "PART_TextBox").Foreground));
        Assert.Equal(Visibility.Collapsed, Part<ClipBorder>(sut, "Underline").Visibility);
    }

    [StaFact]
    public void An_invalid_fluent_numeric_box_has_the_validation_color_on_its_frame_and_underline()
    {
        var sut = new NumericBox { Width = 160 };
        var binding = new Binding(nameof(FrameworkElement.Tag)) { RelativeSource = RelativeSource.Self };
        sut.SetBinding(NumericBox.ValueProperty, binding);
        using var host = Show(sut);

        Validation.MarkInvalid(
            BindingOperations.GetBindingExpression(sut, NumericBox.ValueProperty)!,
            new ValidationError(new ExceptionValidationRule(), binding));
        host.Settle();

        var validation = BrushColor((Brush)host.Window.FindResource("AtcApps.Brushes.Control.Validation"));
        Assert.Equal(validation, BrushColor(Part<Border>(sut, "Base").BorderBrush));
        Assert.Equal(validation, BrushColor(Part<ClipBorder>(sut, "Underline").BorderBrush));
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_numeric_box()
    {
        var sut = new NumericBox { Width = 160, Value = 5 };
        using var host = Show(sut);
        var frame = Part<Border>(sut, "Base");
        var light = BrushColor(frame.Background);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(frame.Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDefault"), BrushColor(Part<ClipBorder>(sut, "Underline").BorderBrush));
    }

    [StaFact]
    public void A_fluent_numeric_box_keeps_its_frame_and_spin_glyphs_in_high_contrast()
    {
        var sut = new NumericBox { Width = 160, Value = 5 };
        var disabled = new NumericBox { Width = 160, Value = 5, IsEnabled = false };
        using var host = Show(new StackPanel { Children = { sut, disabled } });
        FluentHost.UseHighContrast(host);

        FluentHost.AssertVisible(
            host,
            ("frame", Part<Border>(sut, "Base").BorderBrush, null),
            ("underline", Part<ClipBorder>(sut, "Underline").BorderBrush, null),
            ("up glyph", Part<System.Windows.Shapes.Path>(sut, "PART_NumericUpButtonIcon").Fill, null),
            ("down glyph", Part<System.Windows.Shapes.Path>(sut, "PART_NumericDownButtonIcon").Fill, null),
            ("text", Part<TextBox>(sut, "PART_TextBox").Foreground, null),
            ("disabled frame", Part<Border>(disabled, "Base").BorderBrush, null),
            ("disabled text", Part<TextBox>(disabled, "PART_TextBox").Foreground, null));
    }

    [StaFact]
    public void A_fluent_toggle_switch_is_a_40_by_20_pill_with_a_12_pixel_knob_in_the_secondary_text_color()
    {
        var sut = new ToggleSwitch();
        using var host = Show(sut);

        var pill = Part<FrameworkElement>(sut, "Switch");
        Assert.Equal(40, pill.ActualWidth, 1);
        Assert.Equal(20, pill.ActualHeight, 1);
        var frame = Part<System.Windows.Shapes.Rectangle>(sut, "OuterBorder");
        Assert.Equal(10, frame.RadiusX);
        Assert.Equal(1, frame.StrokeThickness);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDefault"), BrushColor(frame.Stroke));
        var knob = Part<System.Windows.Shapes.Shape>(sut, "SwitchKnobOff");
        Assert.Equal(12, knob.ActualWidth, 1);
        Assert.Equal(12, knob.ActualHeight, 1);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), BrushColor(knob.Fill));
        Assert.Same(host.Window.FindResource("AtcApps.Styles.Fluent.FocusVisual"), sut.FocusVisualStyle);
    }

    [StaFact]
    public void A_fluent_toggle_switch_that_is_on_has_the_accent_fill_and_its_knob_at_the_end_of_the_pill()
    {
        var sut = new ToggleSwitch { IsOn = true };
        using var host = Show(sut);

        var fill = Part<System.Windows.Shapes.Rectangle>(sut, "SwitchKnobBounds");
        Assert.Equal(1, fill.Opacity);
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(fill.Fill));
        Assert.Equal(0, fill.StrokeThickness);
        Assert.Equal(0, Part<System.Windows.Shapes.Rectangle>(sut, "OuterBorder").Opacity);
        var knob = Part<System.Windows.Shapes.Shape>(sut, "SwitchKnobOn");
        Assert.Equal(1, knob.Opacity);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextOnAccentPrimary"), BrushColor(knob.Fill));
        Assert.Equal(20, Part<TranslateTransform>(sut, "KnobTranslateTransform").X, 1);
    }

    [StaFact]
    public void The_knob_of_a_pressed_fluent_toggle_switch_is_wider()
    {
        var sut = new ToggleSwitch();
        using var host = Show(sut);

        sut.IsPressed = true;
        host.Settle();

        var knob = Part<System.Windows.Shapes.Shape>(sut, "SwitchKnobOff");
        Assert.Equal(17, knob.ActualWidth, 1);
        Assert.Equal(14, knob.ActualHeight, 1);
    }

    [StaFact]
    public void A_disabled_fluent_toggle_switch_has_the_fluent_disabled_colors_off_and_on()
    {
        var off = new ToggleSwitch { IsEnabled = false };
        var on = new ToggleSwitch { IsEnabled = false, IsOn = true };
        using var host = Show(new StackPanel { Children = { off, on } });

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDisabled"), BrushColor(Part<System.Windows.Shapes.Rectangle>(off, "OuterBorder").Stroke));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextDisabled"), BrushColor(Part<System.Windows.Shapes.Shape>(off, "SwitchKnobOff").Fill));
        var onFill = Part<System.Windows.Shapes.Rectangle>(on, "SwitchKnobBounds");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.AccentDisabled"), BrushColor(onFill.Fill));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDisabled"), BrushColor(onFill.Stroke));
        Assert.Equal(1, onFill.StrokeThickness);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextOnAccentDisabled"), BrushColor(Part<System.Windows.Shapes.Shape>(on, "SwitchKnobOn").Fill));
    }

    [StaFact]
    public void A_right_to_left_fluent_toggle_switch_that_is_on_has_its_knob_at_the_left_end()
    {
        var sut = new ToggleSwitch { IsOn = true, FlowDirection = FlowDirection.RightToLeft };
        using var host = Show(new Border { Child = sut });

        var pill = Part<FrameworkElement>(sut, "Switch");
        var knob = Part<FrameworkElement>(sut, "SwitchKnob");
        var pillLeft = pill.TransformToAncestor(host.Window).TransformBounds(new Rect(pill.RenderSize));
        var knobCenter = knob.TransformToAncestor(host.Window).TransformBounds(new Rect(knob.RenderSize));

        Assert.Equal(40, pillLeft.Width, 1);
        Assert.Equal(pillLeft.Left + 10, knobCenter.Left + (knobCenter.Width / 2), 1);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_toggle_switch()
    {
        var sut = new ToggleSwitch();
        using var host = Show(sut);
        var knob = Part<System.Windows.Shapes.Shape>(sut, "SwitchKnobOff");
        var light = BrushColor(knob.Fill);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(knob.Fill);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), dark);
    }

    [StaFact]
    public void A_fluent_toggle_switch_keeps_its_frame_and_knob_in_high_contrast()
    {
        var off = new ToggleSwitch();
        var on = new ToggleSwitch { IsOn = true };
        var disabledOff = new ToggleSwitch { IsEnabled = false };
        var disabledOn = new ToggleSwitch { IsEnabled = false, IsOn = true };
        using var host = Show(new StackPanel { Children = { off, on, disabledOff, disabledOn } });
        FluentHost.UseHighContrast(host);

        var onFill = Part<System.Windows.Shapes.Rectangle>(on, "SwitchKnobBounds").Fill;
        FluentHost.AssertVisible(
            host,
            ("off frame", Part<System.Windows.Shapes.Rectangle>(off, "OuterBorder").Stroke, null),
            ("off knob", Part<System.Windows.Shapes.Shape>(off, "SwitchKnobOff").Fill, null),
            ("on fill", onFill, null),
            ("on knob", Part<System.Windows.Shapes.Shape>(on, "SwitchKnobOn").Fill, onFill),
            ("disabled off frame", Part<System.Windows.Shapes.Rectangle>(disabledOff, "OuterBorder").Stroke, null),
            ("disabled off knob", Part<System.Windows.Shapes.Shape>(disabledOff, "SwitchKnobOff").Fill, null),
            ("disabled on frame", Part<System.Windows.Shapes.Rectangle>(disabledOn, "SwitchKnobBounds").Stroke, null),
            ("disabled on knob", Part<System.Windows.Shapes.Shape>(disabledOn, "SwitchKnobOn").Fill, Part<System.Windows.Shapes.Rectangle>(disabledOn, "SwitchKnobBounds").Fill));
    }

    [StaFact]
    public void A_fluent_range_slider_has_round_thumbs_with_an_accent_dot_on_a_fluent_track()
    {
        var sut = new RangeSlider { Width = 300, RangeStart = 25, RangeEnd = 75 };
        using var host = Show(sut);

        Assert.Equal(32, sut.ActualHeight, 1);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongFillDefault"), BrushColor(sut.TrackBackground));
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(sut.RangeHighlightBrush));
        var thumb = Part<Thumb>(sut, "PART_LowerThumb");
        Assert.Equal(20, thumb.ActualWidth, 1);
        var disc = Part<System.Windows.Shapes.Ellipse>(thumb, "Disc");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlSolidFillDefault"), BrushColor(disc.Fill));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrokeDefault"), BrushColor(disc.Stroke));
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(Part<System.Windows.Shapes.Ellipse>(thumb, "Dot").Fill));
        Assert.Same(host.Window.FindResource("AtcApps.Styles.Fluent.FocusVisual"), thumb.FocusVisualStyle);
    }

    [StaFact]
    public void A_disabled_fluent_range_slider_has_the_fluent_disabled_track_and_thumbs()
    {
        var sut = new RangeSlider { Width = 300, RangeStart = 25, RangeEnd = 75, IsEnabled = false };
        using var host = Show(sut);

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDisabled"), BrushColor(sut.TrackBackground));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongFillDisabled"), BrushColor(sut.RangeHighlightBrush));
        var thumb = Part<Thumb>(sut, "PART_UpperThumb");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongFillDisabled"), BrushColor(Part<System.Windows.Shapes.Ellipse>(thumb, "Dot").Fill));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDisabled"), BrushColor(Part<System.Windows.Shapes.Ellipse>(thumb, "Disc").Stroke));
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_range_slider()
    {
        var sut = new RangeSlider { Width = 300, RangeStart = 25, RangeEnd = 75 };
        using var host = Show(sut);
        var disc = Part<System.Windows.Shapes.Ellipse>(Part<Thumb>(sut, "PART_LowerThumb"), "Disc");
        var light = BrushColor(disc.Fill);

        FluentHost.UseTheme(host, "Dark");

        var dark = BrushColor(disc.Fill);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlSolidFillDefault"), dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongFillDefault"), BrushColor(sut.TrackBackground));
    }

    [StaFact]
    public void A_fluent_range_slider_keeps_its_track_and_thumbs_in_high_contrast()
    {
        var sut = new RangeSlider { Width = 300, RangeStart = 25, RangeEnd = 75 };
        var disabled = new RangeSlider { Width = 300, RangeStart = 25, RangeEnd = 75, IsEnabled = false };
        using var host = Show(new StackPanel { Children = { sut, disabled } });
        FluentHost.UseHighContrast(host);

        var thumb = Part<Thumb>(sut, "PART_LowerThumb");
        var disabledThumb = Part<Thumb>(disabled, "PART_LowerThumb");
        FluentHost.AssertVisible(
            host,
            ("track", sut.TrackBackground, null),
            ("range", sut.RangeHighlightBrush, null),
            ("thumb disc", Part<System.Windows.Shapes.Ellipse>(thumb, "Disc").Stroke, null),
            ("thumb dot", Part<System.Windows.Shapes.Ellipse>(thumb, "Dot").Fill, Part<System.Windows.Shapes.Ellipse>(thumb, "Disc").Fill),
            ("disabled track", disabled.TrackBackground, null),
            ("disabled thumb disc", Part<System.Windows.Shapes.Ellipse>(disabledThumb, "Disc").Stroke, null),
            ("disabled thumb dot", Part<System.Windows.Shapes.Ellipse>(disabledThumb, "Dot").Fill, Part<System.Windows.Shapes.Ellipse>(disabledThumb, "Disc").Fill));
    }

    private static NumericBox CreateNumericBox(string boxType)
        => boxType switch
        {
            nameof(IntegerBox) => new IntegerBox { Width = 160 },
            nameof(DecimalBox) => new DecimalBox { Width = 160 },
            nameof(CurrencyBox) => new CurrencyBox { Width = 160 },
            _ => new NumericBox { Width = 160 },
        };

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