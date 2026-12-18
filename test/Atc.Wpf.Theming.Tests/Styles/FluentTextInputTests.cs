namespace Atc.Wpf.Theming.Tests.Styles;

/// <summary>
/// The text inputs of the Fluent look: 32 high with corners of 4, Fluent's fills, a strong bottom line that becomes the
/// 2 px accent underline while focused, a text box inside another control left plain, and drop-downs on Fluent's
/// rounded flyout surface with a shadow layer of their own.
/// </summary>
public sealed class FluentTextInputTests
{
    [StaFact]
    public void A_fluent_text_box_is_32_high_with_corners_of_4_and_a_strong_bottom_line()
    {
        using var host = Show(new TextBox { Text = "Text", Width = 200 });
        var textBox = (TextBox)host.View;

        Assert.Equal(32, textBox.ActualHeight, 1);
        var border = Part<Border>(textBox, "PART_Border");
        Assert.Equal(new CornerRadius(4), border.CornerRadius);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), BrushColor(border.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrokeDefault"), BrushColor(border.BorderBrush));
        var underline = Part<ClipBorder>(textBox, "Underline");
        Assert.Equal(Visibility.Visible, underline.Visibility);
        Assert.Equal(new Thickness(0, 0, 0, 1), underline.BorderThickness);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDefault"), BrushColor(underline.BorderBrush));
    }

    [StaFact]
    public void A_focused_fluent_text_box_has_the_accent_underline_and_the_active_fill()
    {
        using var host = Show(new TextBox { Text = "Text", Width = 200 });
        var textBox = (TextBox)host.View;

        _ = textBox.Focus();
        host.Settle();

        Assert.True(textBox.IsFocused);
        var underline = Part<ClipBorder>(textBox, "Underline");
        Assert.Equal(new Thickness(0, 0, 0, 2), underline.BorderThickness);
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(underline.BorderBrush));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillInputActive"), BrushColor(Part<Border>(textBox, "PART_Border").Background));
    }

    [StaFact]
    public void A_focused_fluent_text_box_with_a_validation_error_keeps_the_error_color_on_its_frame_and_underline()
    {
        var textBox = new TextBox { Text = "Text", Width = 200 };
        TextBoxHelper.SetHasValidationError(textBox, value: true);
        using var host = Show(textBox);

        _ = textBox.Focus();
        host.Settle();

        Assert.True(textBox.IsFocused);
        var error = BrushColor((Brush)host.Window.FindResource("AtcApps.Brushes.Control.Validation"));
        var underline = Part<ClipBorder>(textBox, "Underline");
        Assert.Equal(error, BrushColor(underline.BorderBrush));
        Assert.Equal(new Thickness(0, 0, 0, 2), underline.BorderThickness);
        Assert.Equal(error, BrushColor(Part<Border>(textBox, "PART_Border").BorderBrush));
    }

    [StaFact]
    public void A_borderless_fluent_text_box_inside_another_control_draws_no_underline_or_state_fill()
    {
        // As a number box hosts its text box: no border, no background, and the host draws the frame.
        var textBox = new TextBox { Text = "12", Width = 200, BorderThickness = new Thickness(0), Background = null };
        using var host = Show(textBox);

        _ = textBox.Focus();
        host.Settle();

        Assert.True(textBox.IsFocused);
        Assert.Equal(Visibility.Collapsed, Part<ClipBorder>(textBox, "Underline").Visibility);
        Assert.Null(Part<Border>(textBox, "PART_Border").Background);
        Assert.True(textBox.ActualHeight < 32, $"A borderless text box keeps the height of its text, not {textBox.ActualHeight}");
    }

    [StaFact]
    public void A_disabled_fluent_text_box_has_the_disabled_fill_and_text_and_no_bottom_line()
    {
        using var host = Show(new TextBox { Text = "Text", Width = 200, IsEnabled = false });
        var textBox = (TextBox)host.View;

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDisabled"), BrushColor(Part<Border>(textBox, "PART_Border").Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextDisabled"), BrushColor(textBox.Foreground));
        Assert.Equal(Visibility.Collapsed, Part<ClipBorder>(textBox, "Underline").Visibility);
    }

    [StaFact]
    public void The_watermark_of_a_disabled_fluent_input_has_the_disabled_text_color()
    {
        var textBox = new TextBox { IsEnabled = false };
        var passwordBox = new PasswordBox { IsEnabled = false };
        var comboBox = new ComboBox { IsEnabled = false, Items = { "One" } };
        var editableComboBox = new ComboBox { IsEnabled = false, IsEditable = true, Items = { "One" } };
        var panel = new StackPanel { Width = 200 };

        foreach (var control in new Control[] { textBox, passwordBox, comboBox, editableComboBox })
        {
            TextBoxHelper.SetWatermark(control, "Watermark");
            panel.Children.Add(control);
        }

        using var host = Show(panel);
        var disabled = Color(host, "AtcApps.Colors.Fluent.TextDisabled");

        Assert.Equal(disabled, BrushColor(Part<TextBlock>(textBox, "PART_Message").Foreground));
        Assert.Equal(disabled, BrushColor(Part<TextBlock>(passwordBox, "PART_Message").Foreground));
        Assert.Equal(disabled, BrushColor(Part<TextBlock>(comboBox, "PART_Message").Foreground));
        var editableTextBox = Part<TextBox>(editableComboBox, "PART_EditableTextBox");
        Assert.Equal(disabled, BrushColor(Part<TextBlock>(editableTextBox, "PART_Message").Foreground));
    }

    [StaFact]
    public void A_disabled_fluent_text_box_whose_host_draws_the_disabled_look_keeps_its_fill()
    {
        var textBox = new TextBox { Text = "Text", Width = 200, IsEnabled = false };
        ControlsHelper.SetDisabledVisualElementVisibility(textBox, Visibility.Collapsed);
        using var host = Show(textBox);

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), BrushColor(Part<Border>(textBox, "PART_Border").Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(textBox.Foreground));
    }

    [StaFact]
    public void A_fluent_text_box_shows_its_watermark_in_the_secondary_text_color()
    {
        var textBox = new TextBox { Width = 200 };
        TextBoxHelper.SetWatermark(textBox, "Watermark");
        using var host = Show(textBox);

        var message = Part<TextBlock>(textBox, "PART_Message");
        Assert.Equal(Visibility.Visible, message.Visibility);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), BrushColor(message.Foreground));
    }

    [StaFact]
    public void A_fluent_password_box_is_32_high_with_corners_of_4_and_a_strong_bottom_line()
    {
        using var host = Show(new PasswordBox { Password = "secret", Width = 200 });
        var passwordBox = (PasswordBox)host.View;

        Assert.Equal(32, passwordBox.ActualHeight, 1);
        var border = Part<Border>(passwordBox, "Base");
        Assert.Equal(new CornerRadius(4), border.CornerRadius);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), BrushColor(border.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDefault"), BrushColor(Part<ClipBorder>(passwordBox, "Underline").BorderBrush));
    }

    [StaFact]
    public void A_focused_fluent_password_box_has_the_accent_underline_and_no_focus_rectangle()
    {
        using var host = Show(new PasswordBox { Password = "secret", Width = 200 });
        var passwordBox = (PasswordBox)host.View;

        _ = passwordBox.Focus();
        host.Settle();

        Assert.True(passwordBox.IsFocused);
        Assert.Null(passwordBox.FocusVisualStyle);
        var underline = Part<ClipBorder>(passwordBox, "Underline");
        Assert.Equal(new Thickness(0, 0, 0, 2), underline.BorderThickness);
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(underline.BorderBrush));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillInputActive"), BrushColor(Part<Border>(passwordBox, "Base").Background));
    }

    [StaFact]
    public void The_reveal_button_of_a_fluent_password_box_shows_once_there_is_a_password()
    {
        var passwordBox = new PasswordBox { Width = 200 };
        passwordBox.SetResourceReference(FrameworkElement.StyleProperty, "AtcApps.Styles.PasswordBox.Revealed");
        using var host = Show(passwordBox);

        Assert.Equal(32, passwordBox.ActualHeight, 1);
        Assert.Equal(Visibility.Collapsed, Part<Button>(passwordBox, "PART_RevealTextButton").Visibility);
        Assert.NotNull(Part<TextBox>(passwordBox, "RevealedPassword"));

        passwordBox.Password = "secret";
        host.Settle();

        Assert.Equal(Visibility.Visible, Part<Button>(passwordBox, "PART_RevealTextButton").Visibility);
    }

    [StaFact]
    public void A_fluent_combo_box_is_32_high_with_corners_of_4_and_fluents_fill_and_focus_visual()
    {
        using var host = Show(new ComboBox { Items = { "One", "Two" }, SelectedIndex = 0, Width = 200 });
        var comboBox = (ComboBox)host.View;

        Assert.Equal(32, comboBox.ActualHeight, 1);
        var border = Part<Border>(comboBox, "Border");
        Assert.Equal(new CornerRadius(4), border.CornerRadius);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), BrushColor(border.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrokeSecondary"), BrushColor(Part<ClipBorder>(comboBox, "Underline").BorderBrush));
        Assert.Same(host.Window.FindResource("AtcApps.Styles.Fluent.FocusVisual"), comboBox.FocusVisualStyle);
    }

    [StaFact]
    public void An_editable_fluent_combo_box_has_the_accent_underline_while_its_text_is_focused()
    {
        using var host = Show(new ComboBox { Items = { "One", "Two" }, IsEditable = true, Width = 200 });
        var comboBox = (ComboBox)host.View;
        var underline = Part<ClipBorder>(comboBox, "Underline");

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDefault"), BrushColor(underline.BorderBrush));

        var editableTextBox = Part<TextBox>(comboBox, "PART_EditableTextBox");
        _ = editableTextBox.Focus();
        host.Settle();

        Assert.True(editableTextBox.IsFocused);
        Assert.Equal(new Thickness(0, 0, 0, 2), underline.BorderThickness);
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(underline.BorderBrush));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillInputActive"), BrushColor(Part<Border>(comboBox, "Border").Background));
    }

    [StaFact]
    public void The_drop_down_of_a_fluent_combo_box_is_a_rounded_flyout_with_a_shadow_layer_of_its_own()
    {
        using var host = Show(new ComboBox { Items = { "One", "Two" }, SelectedIndex = 0, Width = 200 });
        var comboBox = (ComboBox)host.View;

        var popup = Part<Popup>(comboBox, "PART_Popup");
        Assert.Equal(PopupCornerPreference.Default, PopupCornerHelper.GetPreference(popup));
        var surface = Part<ClipBorder>(comboBox, "PopupBorder");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.FlyoutBackground"), BrushColor(surface.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SurfaceStrokeFlyout"), BrushColor(surface.BorderBrush));
        Assert.Equal(new Thickness(1), surface.BorderThickness);
        Assert.Equal(new CornerRadius(8), surface.CornerRadius);

        comboBox.IsDropDownOpen = true;
        host.Settle();

        try
        {
            Assert.True(popup.IsOpen);
            AssertOnlyTheShadowLayer(popup.Child);
        }
        finally
        {
            comboBox.IsDropDownOpen = false;
            host.Settle();
        }
    }

    [StaFact]
    public void A_selected_fluent_combo_box_item_shows_the_accent_pill_at_its_start()
    {
        var item = new ComboBoxItem { Content = "One", IsSelected = true, Width = 200 };
        using var host = Show(item);

        var pill = Part<Rectangle>(item, "Pill");
        Assert.Equal(Visibility.Visible, pill.Visibility);
        Assert.Equal(3, pill.ActualWidth, 1);
        Assert.Equal(16, pill.ActualHeight, 1);
        Assert.Equal(HorizontalAlignment.Left, pill.HorizontalAlignment);
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(pill.Fill));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SubtleFillSecondary"), BrushColor(Part<ClipBorder>(item, "Background").Background));

        item.IsSelected = false;
        host.Settle();

        Assert.Equal(Visibility.Collapsed, pill.Visibility);
    }

    [StaFact]
    public void A_fluent_date_picker_is_32_high_with_corners_of_4_and_a_strong_bottom_line()
    {
        using var host = Show(new DatePicker { SelectedDate = new DateTime(2026, 12, 16, 0, 0, 0, DateTimeKind.Local), Width = 200 });
        var datePicker = (DatePicker)host.View;

        Assert.Equal(32, datePicker.ActualHeight, 1);
        var border = Part<Border>(datePicker, "Border");
        Assert.Equal(new CornerRadius(4), border.CornerRadius);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), BrushColor(border.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongStrokeDefault"), BrushColor(Part<ClipBorder>(datePicker, "Underline").BorderBrush));
    }

    [StaFact]
    public void The_drop_down_of_a_fluent_date_picker_is_a_rounded_flyout_calendar_with_a_shadow_layer_of_its_own()
    {
        using var host = Show(new DatePicker { SelectedDate = new DateTime(2026, 12, 16, 0, 0, 0, DateTimeKind.Local), Width = 200 });
        var datePicker = (DatePicker)host.View;

        var popup = Part<Popup>(datePicker, "PART_Popup");
        Assert.Equal(PopupCornerPreference.Default, PopupCornerHelper.GetPreference(popup));

        datePicker.IsDropDownOpen = true;
        host.Settle();

        try
        {
            Assert.True(popup.IsOpen);
            var calendar = Assert.IsType<System.Windows.Controls.Calendar>(popup.Child);
            Assert.Equal(Color(host, "AtcApps.Colors.Fluent.FlyoutBackground"), BrushColor(calendar.Background));
            Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SurfaceStrokeFlyout"), BrushColor(calendar.BorderBrush));
            Assert.Equal(new CornerRadius(8), ControlsHelper.GetCornerRadius(calendar));
            AssertOnlyTheShadowLayer(calendar);
        }
        finally
        {
            datePicker.IsDropDownOpen = false;
            host.Settle();
        }
    }

    [StaFact]
    public void A_fluent_calendar_has_the_input_surface_with_corners_of_4()
    {
        using var host = Show(new System.Windows.Controls.Calendar { DisplayDate = new DateTime(2026, 12, 16, 0, 0, 0, DateTimeKind.Local) });
        var calendar = (System.Windows.Controls.Calendar)host.View;

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillInputActive"), BrushColor(calendar.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrokeDefault"), BrushColor(calendar.BorderBrush));
        Assert.Equal(new CornerRadius(4), ControlsHelper.GetCornerRadius(calendar));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(calendar.Foreground));
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_text_box()
    {
        using var host = Show(new TextBox { Text = "Text", Width = 200 });
        var textBox = (TextBox)host.View;
        var light = BrushColor(Part<Border>(textBox, "PART_Border").Background);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(Part<Border>(textBox, "PART_Border").Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), dark);
    }

    private static OffScreenHost Show(FrameworkElement view)
    {
        // At the top left, so the control has its own height instead of the window's.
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

    private static T Part<T>(
        Control control,
        string name)
        where T : FrameworkElement
    {
        control.ApplyTemplate();
        return Assert.IsType<T>(control.Template.FindName(name, control), exactMatch: false);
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

        Assert.True(shadows.Count == 0, "Another drop shadow in the drop-down: " + string.Join(", ", shadows));
        Assert.Single(elements, element => element is Border { Name: "FlyoutShadow", Effect: System.Windows.Media.Effects.DropShadowEffect });
    }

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

    private static Color BrushColor(Brush? brush)
        => Assert.IsType<SolidColorBrush>(brush).Color;

    private static Color Color(
        OffScreenHost host,
        string key)
        => (Color)host.Window.FindResource(key);
}