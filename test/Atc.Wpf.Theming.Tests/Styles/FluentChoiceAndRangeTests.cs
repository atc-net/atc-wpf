namespace Atc.Wpf.Theming.Tests.Styles;

/// <summary>
/// The choice and range controls of the Fluent look: a check box of 20 with corners of 4 and the accent when checked,
/// a radio circle of 20 with an accent fill and a dot of 12 when checked, a round slider thumb of 20 on a track of 4, a
/// thin progress bar with a rounded accent indicator, a scroll bar whose thumb is thin until the mouse is over it, and
/// all of them visible in high contrast, also when disabled.
/// </summary>
public sealed class FluentChoiceAndRangeTests
{
    [StaFact]
    public void A_fluent_check_box_has_a_box_of_20_with_corners_of_4_and_a_strong_stroke()
    {
        var checkBox = new CheckBox { Content = "Option", IsChecked = false };
        using var host = Show(checkBox);

        var check = Part<FrameworkElement>(checkBox, "Check");
        Assert.Equal(20, check.ActualWidth, 1);
        Assert.Equal(20, check.ActualHeight, 1);
        var box = Part<Rectangle>(checkBox, "NormalRectangle");
        Assert.Equal(4, box.RadiusX);
        Assert.Equal(4, box.RadiusY);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDefault"), BrushColor(box.Stroke));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlAltFillSecondary"), BrushColor(box.Fill));
    }

    [StaTheory]
    [InlineData(true)]
    [InlineData(null)]
    public void A_checked_or_indeterminate_fluent_check_box_has_the_accent_fill_and_a_glyph_in_the_text_on_accent(
        bool? isChecked)
    {
        var checkBox = new CheckBox { Content = "Option", IsThreeState = true, IsChecked = isChecked };
        using var host = Show(checkBox);

        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(Part<Rectangle>(checkBox, "NormalRectangle").Fill));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextOnAccentPrimary"), BrushColor(Part<ContentControl>(checkBox, "CheckGlyph").Foreground));
    }

    [StaFact]
    public void A_fluent_check_mark_is_not_mirrored_right_to_left()
    {
        var checkBox = new CheckBox { Content = "Option", IsChecked = true, FlowDirection = FlowDirection.RightToLeft };
        using var host = Show(checkBox);

        var transform = Assert.IsType<ScaleTransform>(Part<FrameworkElement>(checkBox, "Check").LayoutTransform);
        Assert.Equal(-1, transform.ScaleX);
    }

    [StaFact]
    public void A_fluent_radio_button_has_a_circle_of_20_with_an_accent_fill_and_a_dot_of_12_when_checked()
    {
        var radioButton = new RadioButton { Content = "Option" };
        using var host = Show(radioButton);

        var outer = Part<Ellipse>(radioButton, "OuterEllipse");
        Assert.Equal(20, outer.ActualWidth, 1);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDefault"), BrushColor(outer.Stroke));

        radioButton.IsChecked = true;
        host.Settle();

        var checkedOuter = Part<Ellipse>(radioButton, "CheckOuterEllipse");
        var glyph = Part<Ellipse>(radioButton, "CheckGlyph");
        Assert.Equal(1, checkedOuter.Opacity);
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(checkedOuter.Fill));
        Assert.Equal(1, glyph.Opacity);
        Assert.Equal(12, glyph.ActualWidth, 1);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextOnAccentPrimary"), BrushColor(glyph.Fill));
    }

    [StaTheory]
    [InlineData(Orientation.Horizontal)]
    [InlineData(Orientation.Vertical)]
    public void A_fluent_slider_has_a_round_thumb_of_20_on_a_track_of_4(
        Orientation orientation)
    {
        var slider = new Slider { Orientation = orientation, Minimum = 0, Maximum = 10, Value = 4 };

        if (orientation == Orientation.Horizontal)
        {
            slider.Width = 200;
        }
        else
        {
            slider.Height = 200;
        }

        using var host = Show(slider);

        var thumb = Part<Thumb>(slider, orientation + "Thumb");
        Assert.Equal(20, thumb.ActualWidth, 1);
        Assert.Equal(20, thumb.ActualHeight, 1);
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(thumb.Background));

        var decrease = Part<RepeatButton>(slider, orientation + "TrackDecrease");
        var track = Assert.IsType<Border>(decrease.Template.FindName("TrackFill", decrease), exactMatch: false);
        Assert.Equal(4, orientation == Orientation.Horizontal ? track.ActualHeight : track.ActualWidth, 1);
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(track.Background));
    }

    [StaFact]
    public void A_fluent_progress_bar_has_a_thin_track_and_a_rounded_accent_indicator()
    {
        var progressBar = new ProgressBar { Width = 200, Minimum = 0, Maximum = 100, Value = 60, IsIndeterminate = false };
        using var host = Show(progressBar);

        Assert.Equal(3, progressBar.ActualHeight, 1);
        var track = Part<FrameworkElement>(progressBar, "PART_Track");
        Assert.Equal(1, track.ActualHeight, 1);
        Assert.Equal(120, Part<FrameworkElement>(progressBar, "PART_Indicator").ActualWidth, 1);
        var indicator = Part<Border>(progressBar, "DeterminateIndicator");
        Assert.Equal(Visibility.Visible, indicator.Visibility);
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(indicator.Background));
        Assert.True(indicator.CornerRadius.TopLeft > 0, "The indicator has rounded ends.");
    }

    [StaFact]
    public void A_fluent_progress_bar_is_indeterminate_by_default_and_shows_its_moving_segment()
    {
        var progressBar = new ProgressBar { Width = 200 };
        using var host = Show(progressBar);

        Assert.True(progressBar.IsIndeterminate);
        Assert.Equal(Visibility.Collapsed, Part<Border>(progressBar, "DeterminateIndicator").Visibility);
        Assert.Equal(Visibility.Visible, Part<FrameworkElement>(progressBar, "IndeterminateRoot").Visibility);
    }

    [StaTheory]
    [InlineData(Orientation.Vertical)]
    [InlineData(Orientation.Horizontal)]
    public void A_fluent_scroll_bar_is_thin_until_the_mouse_is_over_it(
        Orientation orientation)
    {
        var scrollBar = new ScrollBar { Orientation = orientation, Minimum = 0, Maximum = 10, ViewportSize = 3 };
        var isVertical = orientation == Orientation.Vertical;
        if (isVertical)
        {
            scrollBar.Height = 200;
        }
        else
        {
            scrollBar.Width = 200;
        }

        using var host = Show(scrollBar);

        // The bar keeps its size, so content beside it does not move; only the drawn thumb is thin.
        Assert.Equal(12, isVertical ? scrollBar.ActualWidth : scrollBar.ActualHeight, 1);
        var thumb = scrollBar.Track.Thumb;
        Assert.Equal(12, isVertical ? thumb.ActualWidth : thumb.ActualHeight, 1);
        var visual = Assert.IsType<FrameworkElement>(thumb.Template.FindName("ThumbVisual", thumb), exactMatch: false);
        Assert.Equal(4, isVertical ? visual.ActualWidth : visual.ActualHeight, 1);

        string[] arrows = isVertical
            ? ["VerticalSmallDecrease", "VerticalSmallIncrease"]
            : ["HorizontalSmallDecrease", "HorizontalSmallIncrease"];
        foreach (var arrow in arrows)
        {
            Assert.Equal(0, Part<RepeatButton>(scrollBar, arrow).Opacity);
        }

        // The mouse cannot be over an off-screen window: the template's mouse-over trigger is read instead.
        var mouseOver = scrollBar.Template.Triggers
            .OfType<Trigger>()
            .Single(t => t.Property == UIElement.IsMouseOverProperty && Equals(t.Value, true));
        var setters = mouseOver.Setters.OfType<Setter>().ToList();

        foreach (var arrow in arrows)
        {
            Assert.Contains(setters, s => s.TargetName == arrow && s.Property == UIElement.OpacityProperty && Equals(s.Value, 1.0));
        }

        var padding = setters.Single(s => s.TargetName == "Thumb" && s.Property == Control.PaddingProperty);
        thumb.Padding = (Thickness)Resolve(host, padding.Value);
        host.Settle();

        Assert.Equal(8, isVertical ? visual.ActualWidth : visual.ActualHeight, 1);
    }

    [StaTheory]
    [InlineData(typeof(CheckBox))]
    [InlineData(typeof(RadioButton))]
    [InlineData(typeof(Slider))]
    public void A_fluent_choice_or_range_control_shows_fluents_focus_visual(
        Type type)
    {
        var control = (Control)Activator.CreateInstance(type)!;
        control.Width = 200;
        using var host = Show(control);

        var focusVisual = host.Window.TryFindResource("AtcApps.Styles.Fluent.FocusVisual");
        Assert.NotNull(focusVisual);
        Assert.Same(focusVisual, control.FocusVisualStyle);
    }

    [StaFact]
    public void In_high_contrast_the_fluent_choices_and_ranges_stand_out_from_what_is_behind_them()
    {
        var uncheckedBox = new CheckBox { Content = "Unchecked" };
        var indeterminateBox = new CheckBox { Content = "Indeterminate", IsThreeState = true, IsChecked = null };
        var disabledUncheckedBox = new CheckBox { Content = "Disabled", IsEnabled = false };
        var disabledCheckedBox = new CheckBox { Content = "Disabled", IsChecked = true, IsEnabled = false };
        var radioOff = new RadioButton { Content = "Off", GroupName = "a" };
        var disabledRadioOn = new RadioButton { Content = "Disabled", GroupName = "b", IsChecked = true, IsEnabled = false };
        var disabledSlider = new Slider { Width = 200, Maximum = 10, Value = 4, IsEnabled = false };
        var scrollBar = new ScrollBar { Orientation = Orientation.Horizontal, Width = 200, Maximum = 10, ViewportSize = 3 };
        var panel = new StackPanel
        {
            Children = { uncheckedBox, indeterminateBox, disabledUncheckedBox, disabledCheckedBox, radioOff, disabledRadioOn, disabledSlider, scrollBar },
        };
        using var host = Show(panel);
        UseHighContrast(host);

        // Each part against what is drawn behind it: the window, or for the dash the box it sits in (in high
        // contrast the dash has the highlight text color on the highlight, and the highlight text may be the window's).
        var window = Color(host, "AtcApps.Colors.ThemeBackground");
        var indeterminateFill = Part<Rectangle>(indeterminateBox, "NormalRectangle").Fill;
        var drawn = new (string What, Brush Brush, Brush? Behind)[]
        {
            ("unchecked box", Part<Rectangle>(uncheckedBox, "NormalRectangle").Stroke, null),
            ("indeterminate box", indeterminateFill, null),
            ("indeterminate dash", Part<ContentControl>(indeterminateBox, "CheckGlyph").Foreground, indeterminateFill),
            ("disabled unchecked box", Part<Rectangle>(disabledUncheckedBox, "NormalRectangle").Stroke, null),
            ("disabled checked box", Part<Rectangle>(disabledCheckedBox, "NormalRectangle").Stroke, null),
            ("disabled check mark", Part<ContentControl>(disabledCheckedBox, "CheckGlyph").Foreground, null),
            ("radio-off circle", Part<Ellipse>(radioOff, "OuterEllipse").Stroke, null),
            ("disabled radio circle", Part<Ellipse>(disabledRadioOn, "CheckOuterEllipse").Stroke, null),
            ("disabled radio dot", Part<Ellipse>(disabledRadioOn, "CheckGlyph").Fill, null),
            ("disabled slider thumb", Part<Thumb>(disabledSlider, "HorizontalThumb").Background, null),
            ("disabled slider value", Part<RepeatButton>(disabledSlider, "HorizontalTrackDecrease").Foreground, null),
            ("disabled slider track", Part<RepeatButton>(disabledSlider, "HorizontalTrackIncrease").Foreground, null),
            ("scroll bar thumb", scrollBar.Track.Thumb.Background, null),
        };

        var invisible = drawn
            .Where(x => x.Brush is not SolidColorBrush { Color: var color } ||
                        color.A == 0 ||
                        SameColor(color, x.Behind is null ? window : BrushColor(x.Behind)))
            .Select(x => x.What)
            .ToList();
        Assert.True(invisible.Count == 0, "Drawn in the color behind it: " + string.Join(", ", invisible));
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_check_box()
    {
        var checkBox = new CheckBox { Content = "Option" };
        using var host = Show(checkBox);
        var light = BrushColor(Part<Rectangle>(checkBox, "NormalRectangle").Stroke);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(Part<Rectangle>(checkBox, "NormalRectangle").Stroke);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDefault"), dark);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_radio_button()
    {
        var radioButton = new RadioButton { Content = "Option" };
        using var host = Show(radioButton);
        var light = BrushColor(Part<Ellipse>(radioButton, "OuterEllipse").Stroke);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(Part<Ellipse>(radioButton, "OuterEllipse").Stroke);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDefault"), dark);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_slider()
    {
        var slider = new Slider { Width = 200, Maximum = 10, Value = 4 };
        using var host = Show(slider);
        var light = BrushColor(Part<RepeatButton>(slider, "HorizontalTrackIncrease").Foreground);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(Part<RepeatButton>(slider, "HorizontalTrackIncrease").Foreground);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongFillDefault"), dark);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_progress_bar()
    {
        var progressBar = new ProgressBar { Width = 200, Value = 60, IsIndeterminate = false };
        using var host = Show(progressBar);
        var light = BrushColor(progressBar.Background);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(progressBar.Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDefault"), dark);
        Assert.Same(progressBar.Background, ((Border)Part<FrameworkElement>(progressBar, "PART_Track")).Background);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_scroll_bar()
    {
        var scrollBar = new ScrollBar { Height = 200, Maximum = 10, ViewportSize = 3 };
        using var host = Show(scrollBar);
        var light = BrushColor(scrollBar.Track.Thumb.Background);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(scrollBar.Track.Thumb.Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongFillDefault"), dark);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_scroll_viewer()
    {
        var scrollViewer = new ScrollViewer
        {
            Width = 150,
            Height = 100,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Content = new Border { Height = 400 },
        };
        using var host = Show(scrollViewer);
        var scrollBar = Part<ScrollBar>(scrollViewer, "PART_VerticalScrollBar");
        Assert.Equal(Visibility.Visible, scrollBar.Visibility);
        var light = BrushColor(scrollBar.Track.Thumb.Background);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(scrollBar.Track.Thumb.Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongFillDefault"), dark);
        Assert.Equal(12, scrollBar.ActualWidth, 1);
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
                Height = 400,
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

    private static object Resolve(
        OffScreenHost host,
        object value)
        => value is DynamicResourceExtension dynamic
            ? host.Window.FindResource(dynamic.ResourceKey)
            : value;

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

    private static Color BrushColor(Brush brush)
        => Assert.IsType<SolidColorBrush>(brush, exactMatch: false).Color;

    private static bool SameColor(
        Color color,
        Color other)
        => color.R == other.R && color.G == other.G && color.B == other.B;
}