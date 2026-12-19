namespace Atc.Wpf.Theming.Tests.Styles;

/// <summary>
/// The buttons of the Fluent look: 32 high with corners of 4, Fluent's fills, the accent for a default button and a
/// checked toggle button, Fluent's focus visual, and Atc's helper properties working as in the Classic look.
/// </summary>
public sealed class FluentButtonTests
{
    [StaFact]
    public void A_fluent_button_is_32_high_with_corners_of_4_and_fluents_fill()
    {
        using var host = Show(new Button { Content = "OK" });
        var button = (Button)host.View;

        Assert.Equal(32, button.ActualHeight, 1);
        var border = Border(button);
        Assert.Equal(new CornerRadius(4), border.CornerRadius);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), ((SolidColorBrush)border.Background).Color);
    }

    [StaFact]
    public void A_default_fluent_button_has_the_accent_fill_and_the_text_on_accent()
    {
        using var host = Show(new Button { Content = "OK", IsDefault = true });
        var button = (Button)host.View;

        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), ((SolidColorBrush)Border(button).Background).Color);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextOnAccentPrimary"), ((SolidColorBrush)button.Foreground).Color);
    }

    [StaFact]
    public void A_checked_fluent_toggle_button_has_the_accent_fill()
    {
        using var host = Show(new ToggleButton { Content = "On", IsChecked = true });
        var toggle = (ToggleButton)host.View;

        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), ((SolidColorBrush)Border(toggle).Background).Color);

        toggle.IsChecked = false;
        host.Settle();

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), ((SolidColorBrush)Border(toggle).Background).Color);
    }

    [StaTheory]
    [InlineData(typeof(Button))]
    [InlineData(typeof(ToggleButton))]
    [InlineData(typeof(RepeatButton))]
    public void A_fluent_button_shows_fluents_focus_visual(Type type)
    {
        using var host = Show((ButtonBase)Activator.CreateInstance(type)!);

        var focusVisual = host.Window.TryFindResource("AtcApps.Styles.Fluent.FocusVisual");
        Assert.NotNull(focusVisual);
        Assert.Same(focusVisual, host.View.FocusVisualStyle);
    }

    [StaFact]
    public void The_corner_radius_helper_rounds_a_fluent_button()
    {
        var button = new Button { Content = "OK" };
        ControlsHelper.SetCornerRadius(button, new CornerRadius(10));
        using var host = Show(button);

        Assert.Equal(new CornerRadius(10), Border(button).CornerRadius);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_button()
    {
        using var host = Show(new Button { Content = "OK" });
        var button = (Button)host.View;
        var light = ((SolidColorBrush)Border(button).Background).Color;

        FluentGallery.UseTheme(host, "Dark");

        var dark = ((SolidColorBrush)Border(button).Background).Color;
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), dark);
    }

    private static OffScreenHost Show(FrameworkElement view)
    {
        // At the top left, so the button has its own height instead of the window's.
        view.HorizontalAlignment = HorizontalAlignment.Left;
        view.VerticalAlignment = VerticalAlignment.Top;

        return OffScreenHost.Show(
            view,
            new OffScreenHostOptions
            {
                Look = AtcLook.Fluent,
                Width = 200,
                Height = 100,
            });
    }

    private static Atc.Wpf.Theming.Decorators.ClipBorder Border(Control control)
        => Assert.IsType<Atc.Wpf.Theming.Decorators.ClipBorder>(control.Template.FindName("Border", control));

    private static Color Color(
        OffScreenHost host,
        string key)
        => (Color)host.Window.FindResource(key);
}