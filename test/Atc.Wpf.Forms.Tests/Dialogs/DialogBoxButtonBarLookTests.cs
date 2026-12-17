namespace Atc.Wpf.Forms.Tests.Dialogs;

/// <summary>
/// <see cref="DialogBoxButtonBar"/> in each look. In the Fluent look its buttons are Fluent's: the default button has
/// the accent of the Fluent button style and the others its standard look, unless the app gave a button brushes of its
/// own or the question is destructive; they share the footer's width evenly, 8 apart, as a Windows 11 content dialog's
/// buttons do. In the Classic look the bar is as it always was.
/// </summary>
public sealed class DialogBoxButtonBarLookTests
{
    private const double FooterWidth = 400;

    public DialogBoxButtonBarLookTests()
    {
        _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
    }

    [StaFact]
    public void In_the_fluent_look_the_default_button_has_no_brush_of_its_own_and_shows_the_accent()
    {
        var sut = new DialogBoxButtonBar { Settings = new DialogBoxSettings(DialogBoxType.OkCancel) };
        using var host = Show(sut, Atc.Wpf.Theming.AtcLook.Fluent);
        var ok = sut.GetButton(DialogBoxButton.Affirmative)!;
        var cancel = sut.GetButton(DialogBoxButton.Negative)!;

        Assert.True(ok.IsDefault);
        Assert.Equal(DependencyProperty.UnsetValue, ok.ReadLocalValue(Control.BackgroundProperty));
        Assert.Equal(DependencyProperty.UnsetValue, ok.ReadLocalValue(Control.ForegroundProperty));
        Assert.Equal(DependencyProperty.UnsetValue, cancel.ReadLocalValue(Control.BackgroundProperty));
        Assert.Equal(DependencyProperty.UnsetValue, cancel.ReadLocalValue(Control.ForegroundProperty));

        Assert.Equal(ThemeColor(host, "AtcApps.Colors.AccentBase"), BrushColor(ButtonBorder(ok).Background));
        Assert.Equal(ThemeColor(host, "AtcApps.Colors.Fluent.TextOnAccentPrimary"), BrushColor(ok.Foreground));
        Assert.Equal(ThemeColor(host, "AtcApps.Colors.Fluent.ControlFillDefault"), BrushColor(ButtonBorder(cancel).Background));
    }

    [StaFact]
    public void In_the_fluent_look_a_destructive_question_keeps_the_danger_button()
    {
        var settings = DialogBoxSettings.CreateDestructive("Remove");
        var sut = new DialogBoxButtonBar { Settings = settings };
        using var host = Show(sut, Atc.Wpf.Theming.AtcLook.Fluent);
        var remove = sut.GetButton(DialogBoxButton.Affirmative)!;

        Assert.Equal(settings.AffirmativeButtonBackground.Color, BrushColor(Assert.IsType<SolidColorBrush>(remove.ReadLocalValue(Control.BackgroundProperty))));
        Assert.Equal(settings.AffirmativeButtonForeground.Color, BrushColor(Assert.IsType<SolidColorBrush>(remove.ReadLocalValue(Control.ForegroundProperty))));
        Assert.Equal(settings.AffirmativeButtonBackground.Color, BrushColor(ButtonBorder(remove).Background));
    }

    [StaFact]
    public void In_the_fluent_look_a_destructive_questions_default_no_button_has_the_standard_look()
    {
        var settings = DialogBoxSettings.CreateDestructive("Remove");
        var sut = new DialogBoxButtonBar { Settings = settings };
        using var host = Show(sut, Atc.Wpf.Theming.AtcLook.Fluent);
        var no = sut.GetButton(DialogBoxButton.Negative)!;

        // Enter still clicks No, but only the danger button is filled: No has the standard button look, also on hover.
        Assert.True(no.IsDefault);
        Assert.Equal(ThemeColor(host, "AtcApps.Brushes.Fluent.ControlFillDefault"), BrushColor(ButtonBorder(no).Background));
        Assert.NotEqual(ThemeColor(host, "AtcApps.Colors.AccentBase"), BrushColor(ButtonBorder(no).Background));
        Assert.Equal(ThemeColor(host, "AtcApps.Brushes.Fluent.ControlStrokeDefault"), BrushColor(ButtonBorder(no).BorderBrush));
        Assert.Equal(ThemeColor(host, "AtcApps.Brushes.Fluent.TextPrimary"), BrushColor(no.Foreground));
        Assert.Equal(ThemeColor(host, "AtcApps.Brushes.Fluent.ControlFillSecondary"), BrushColor(Atc.Wpf.Helpers.ControlsHelper.GetMouseOverBackgroundBrush(no)));
        Assert.Equal(ThemeColor(host, "AtcApps.Brushes.Fluent.TextPrimary"), BrushColor(Atc.Wpf.Helpers.ControlsHelper.GetMouseOverForegroundBrush(no)));
        Assert.Equal(ThemeColor(host, "AtcApps.Brushes.Fluent.ControlFillTertiary"), BrushColor(Atc.Wpf.Helpers.ControlsHelper.GetPressedBackgroundBrush(no)));

        var remove = sut.GetButton(DialogBoxButton.Affirmative)!;
        Assert.Equal(settings.AffirmativeButtonBackground.Color, BrushColor(ButtonBorder(remove).Background));
    }

    [StaFact]
    public void In_the_fluent_look_a_default_no_button_of_a_question_that_is_not_destructive_shows_the_accent()
    {
        var settings = new DialogBoxSettings(DialogBoxType.YesNo) { DefaultButton = DialogBoxButton.Negative };
        var sut = new DialogBoxButtonBar { Settings = settings };
        using var host = Show(sut, Atc.Wpf.Theming.AtcLook.Fluent);
        var no = sut.GetButton(DialogBoxButton.Negative)!;

        Assert.True(no.IsDefault);
        Assert.Equal(DependencyProperty.UnsetValue, no.ReadLocalValue(Control.BackgroundProperty));
        Assert.Equal(ThemeColor(host, "AtcApps.Colors.AccentBase"), BrushColor(ButtonBorder(no).Background));
    }

    [StaFact]
    public void In_the_fluent_look_an_apps_own_brushes_stay()
    {
        var background = new SolidColorBrush(Colors.Purple);
        var foreground = new SolidColorBrush(Colors.Yellow);
        var negative = new SolidColorBrush(Colors.Olive);
        var settings = new DialogBoxSettings(DialogBoxType.YesNoCancel)
        {
            AffirmativeButtonBackground = background,
            AffirmativeButtonForeground = foreground,
            NegativeButtonBackground = negative,
        };
        var sut = new DialogBoxButtonBar { Settings = settings };
        using var host = Show(sut, Atc.Wpf.Theming.AtcLook.Fluent);

        var yes = sut.GetButton(DialogBoxButton.Affirmative)!;
        Assert.Same(background, yes.ReadLocalValue(Control.BackgroundProperty));
        Assert.Same(foreground, yes.ReadLocalValue(Control.ForegroundProperty));
        Assert.Equal(Colors.Purple, BrushColor(ButtonBorder(yes).Background));

        // The negative brushes are the No and the Cancel button's: both keep the app's.
        Assert.Same(negative, sut.GetButton(DialogBoxButton.Negative)!.ReadLocalValue(Control.BackgroundProperty));
        Assert.Same(negative, sut.GetButton(DialogBoxButton.Cancel)!.ReadLocalValue(Control.BackgroundProperty));
    }

    [StaTheory]
    [InlineData(DialogBoxType.OkCancel)]
    [InlineData(DialogBoxType.YesNoCancel)]
    public void In_the_fluent_look_the_buttons_share_the_footers_width_8_apart(
        DialogBoxType type)
    {
        var sut = new DialogBoxButtonBar { Settings = new DialogBoxSettings(type) };
        using var host = Show(sut, Atc.Wpf.Theming.AtcLook.Fluent);
        var buttons = Buttons(sut);

        // The room inside the footer's padding (24 on each side), shared evenly with 8 between the buttons.
        var width = (FooterWidth - 48 - (8 * (buttons.Count - 1))) / buttons.Count;

        for (var i = 0; i < buttons.Count; i++)
        {
            var bounds = Bounds(buttons[i], host.View);
            Assert.Equal(24 + (i * (width + 8)), bounds.Left, 1);
            Assert.Equal(width, bounds.Width, 1);
            Assert.Equal(32, bounds.Height, 1);
        }
    }

    [StaFact]
    public void In_the_fluent_look_a_lone_button_takes_the_end_half()
    {
        var sut = new DialogBoxButtonBar { Settings = new DialogBoxSettings(DialogBoxType.Ok) };
        using var host = Show(sut, Atc.Wpf.Theming.AtcLook.Fluent);

        var bounds = Bounds(sut.GetButton(DialogBoxButton.Affirmative)!, host.View);
        Assert.Equal(FooterWidth - 24 - 172, bounds.Left, 1);
        Assert.Equal(172, bounds.Width, 1);
    }

    [StaFact]
    public void In_the_fluent_look_the_copy_button_keeps_its_place_and_size_before_the_shared_buttons()
    {
        var sut = new DialogBoxButtonBar { Settings = new DialogBoxSettings(DialogBoxType.OkCancel) { ShowCopyButton = true } };
        using var host = Show(sut, Atc.Wpf.Theming.AtcLook.Fluent);
        var copy = Bounds(sut.GetCopyButton()!, host.View);
        var ok = Bounds(sut.GetButton(DialogBoxButton.Affirmative)!, host.View);
        var cancel = Bounds(sut.GetButton(DialogBoxButton.Negative)!, host.View);

        Assert.Equal(24, copy.Left, 1);
        Assert.Equal(copy.Height, copy.Width, 1);
        Assert.Equal(copy.Right + 8, ok.Left, 1);
        Assert.Equal(ok.Width, cancel.Width, 1);
        Assert.Equal(ok.Right + 8, cancel.Left, 1);
        Assert.Equal(FooterWidth - 24, cancel.Right, 1);
    }

    [StaFact]
    public void In_the_classic_look_the_bar_is_as_it_always_was()
    {
        var settings = new DialogBoxSettings(DialogBoxType.YesNoCancel) { ShowCopyButton = true };
        var sut = new DialogBoxButtonBar { Settings = settings };
        using var host = Show(sut, Atc.Wpf.Theming.AtcLook.Classic);

        var panel = Assert.IsType<Atc.Wpf.Controls.Layouts.UniformSpacingPanel>(sut.Content);
        Assert.Equal(Orientation.Horizontal, panel.Orientation);
        Assert.Equal(20d, panel.Spacing);
        Assert.Equal(HorizontalAlignment.Center, sut.HorizontalAlignment);

        foreach (var button in Buttons(sut))
        {
            Assert.Equal(100d, button.MinWidth);
            Assert.Equal(30d, button.Height);
            Assert.Equal(new Thickness(10, 0, 10, 0), button.Padding);
            Assert.IsType<SolidColorBrush>(button.ReadLocalValue(Control.BackgroundProperty));
            Assert.IsType<SolidColorBrush>(button.ReadLocalValue(Control.ForegroundProperty));
        }

        Assert.Equal(settings.AffirmativeButtonBackground.Color, BrushColor(sut.GetButton(DialogBoxButton.Affirmative)!.Background));
        Assert.Equal(settings.NegativeButtonBackground.Color, BrushColor(sut.GetButton(DialogBoxButton.Cancel)!.Background));

        var copy = sut.GetCopyButton()!;
        Assert.Equal(30d, copy.Width);
        Assert.Equal(30d, copy.Height);
        Assert.Equal(new Thickness(0), copy.Padding);
    }

    [StaFact]
    public void A_bar_built_before_it_is_in_a_fluent_window_takes_the_fluent_look_when_it_loads_and_keeps_its_buttons()
    {
        var sut = new DialogBoxButtonBar { Settings = new DialogBoxSettings(DialogBoxType.OkCancel) };
        var ok = sut.GetButton(DialogBoxButton.Affirmative)!;

        // Built away from any window: the Classic look. A dialog may have changed a button meanwhile.
        Assert.IsType<Atc.Wpf.Controls.Layouts.UniformSpacingPanel>(sut.Content);
        ok.IsEnabled = false;

        using var host = Show(sut, Atc.Wpf.Theming.AtcLook.Fluent);

        Assert.Same(ok, sut.GetButton(DialogBoxButton.Affirmative));
        Assert.False(ok.IsEnabled);
        Assert.Equal(DependencyProperty.UnsetValue, ok.ReadLocalValue(Control.BackgroundProperty));
        Assert.IsNotType<Atc.Wpf.Controls.Layouts.UniformSpacingPanel>(sut.Content);
    }

    [StaFact]
    public void A_bar_placed_by_its_owner_keeps_that_place_in_the_fluent_look()
    {
        // As an in-window dialog places it: at the end, at the width its buttons ask for.
        var sut = new DialogBoxButtonBar { Settings = new DialogBoxSettings(DialogBoxType.OkCancel), HorizontalAlignment = HorizontalAlignment.Right };
        using var host = Show(sut, Atc.Wpf.Theming.AtcLook.Fluent);

        Assert.Equal(HorizontalAlignment.Right, sut.HorizontalAlignment);
        Assert.True(sut.ActualWidth < FooterWidth - 48, $"The bar is {sut.ActualWidth} wide");
        Assert.Equal(sut.GetButton(DialogBoxButton.Affirmative)!.ActualWidth, sut.GetButton(DialogBoxButton.Negative)!.ActualWidth, 1);
    }

    private static OffScreenHost Show(
        DialogBoxButtonBar bar,
        Atc.Wpf.Theming.AtcLook look)
    {
        // In a dialog's footer, as Atc's dialog boxes have it.
        var footer = new Atc.Wpf.Theming.Controls.DialogFooter
        {
            Width = FooterWidth,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,
        };
        footer.Items.Add(bar);

        return OffScreenHost.Show(
            footer,
            new OffScreenHostOptions
            {
                Look = look,
                Width = FooterWidth + 40,
                Height = 200,
            });
    }

    private static List<Button> Buttons(DialogBoxButtonBar bar)
        => new[] { DialogBoxButton.Affirmative, DialogBoxButton.Negative, DialogBoxButton.Cancel }
            .Select(bar.GetButton)
            .OfType<Button>()
            .ToList();

    private static Atc.Wpf.Theming.Decorators.ClipBorder ButtonBorder(
        Button button)
    {
        button.ApplyTemplate();
        return Assert.IsType<Atc.Wpf.Theming.Decorators.ClipBorder>(button.Template.FindName("Border", button));
    }

    private static Rect Bounds(
        FrameworkElement element,
        Visual ancestor)
        => element.TransformToAncestor(ancestor).TransformBounds(new Rect(element.RenderSize));

    private static Color ThemeColor(
        OffScreenHost host,
        string key)
        => host.Window.FindResource(key) switch
        {
            Color color => color,
            SolidColorBrush brush => brush.Color,
            var other => throw new InvalidOperationException($"{key} is {other}"),
        };

    private static Color BrushColor(Brush? brush)
        => Assert.IsType<SolidColorBrush>(brush, exactMatch: false).Color;
}