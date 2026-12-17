namespace Atc.Wpf.Theming.Tests.Styles;

/// <summary>
/// The dialog parts of the Fluent look, as WinUI's content dialog: a header without a band, its title in WinUI's
/// Subtitle; a footer that is the command space, on the base background below a line, its buttons 8 apart and sharing
/// its width; a dialog box whose content area stands out from that footer. Each follows a theme switch, shows in high
/// contrast and mirrors right to left.
/// </summary>
public sealed class FluentDialogTests
{
    private const string DisplayFamily = "Segoe UI Variable Display, Segoe UI";
    private const string ThemingStyles = "pack://application:,,,/Atc.Wpf.Theming;component/";

    public FluentDialogTests()
    {
        _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
    }

    [StaFact]
    public void A_fluent_dialog_header_has_no_band_and_a_semibold_title()
    {
        var header = new DialogHeader { Title = "Log Viewer", Subtitle = "Check for updates", IconGeometry = Geometry.Parse("M4,20 V16 L16,4") };
        using var host = Show(header, width: 400);

        // No band: the header lies on the dialog's own background, with no line below it.
        Assert.Equal(Colors.Transparent, BrushColor(header.Background));
        Assert.Equal(new Thickness(0), header.BorderThickness);
        Assert.Equal(new Thickness(24, 24, 24, 0), header.Padding);
        Assert.Equal(0, header.MinHeight);
        Assert.Equal(BaseValueSource.Style, DependencyPropertyHelper.GetValueSource(header, FrameworkElement.MinHeightProperty).BaseValueSource);
        Assert.Equal(BaseValueSource.Style, DependencyPropertyHelper.GetValueSource(header, Control.BorderBrushProperty).BaseValueSource);

        // WinUI's Subtitle: 20 SemiBold in the Display family, the primary text; the subtitle in the secondary text.
        var title = Part<TextBlock>(header, "PART_Title");
        Assert.Equal(20d, title.FontSize);
        Assert.Equal(FontWeights.SemiBold, title.FontWeight);
        Assert.Equal(DisplayFamily, title.FontFamily.Source);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(title.Foreground));

        var subtitle = Part<TextBlock>(header, "PART_Subtitle");
        Assert.Equal(14d, subtitle.FontSize);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), BrushColor(subtitle.Foreground));
        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(header.IconBrush));
        Assert.Equal(32d, Part<Viewbox>(header, "PART_IconGeometry").ActualWidth);
    }

    [StaFact]
    public void A_fluent_dialog_header_keeps_an_apps_own_title_size()
    {
        var header = new DialogHeader { Title = "Log Viewer", TitleFontSize = 28 };
        using var host = Show(header, width: 400);

        Assert.Equal(28d, Part<TextBlock>(header, "PART_Title").FontSize);
    }

    [StaFact]
    public void A_fluent_dialog_footer_is_the_command_space()
    {
        var footer = Footer(new Button { Content = "OK" });
        using var host = Show(footer, width: 400);

        // WinUI's command space: the base background below a card stroke, 24 around the buttons.
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SolidBackgroundBase"), BrushColor(footer.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardStrokeDefault"), BrushColor(footer.BorderBrush));
        Assert.Equal(new Thickness(0, 1, 0, 0), footer.BorderThickness);
        Assert.Equal(new Thickness(24), footer.Padding);
        Assert.Equal(8d, footer.Spacing);
        Assert.Equal(0, footer.MinHeight);
        Assert.Equal(BaseValueSource.Style, DependencyPropertyHelper.GetValueSource(footer, FrameworkElement.MinHeightProperty).BaseValueSource);

        // 24 + a 32 high button + 24.
        Assert.Equal(81d, footer.ActualHeight, 1);
    }

    [StaFact]
    public void A_fluent_dialog_footer_gives_its_buttons_fluents_padding()
    {
        var button = new Button { Content = "OK" };
        using var host = Show(Footer(button), width: 400);

        Assert.Equal(new Thickness(11, 5, 11, 6), button.Padding);
        Assert.Equal(32d, button.ActualHeight, 1);
    }

    [StaTheory]
    [InlineData(2)]
    [InlineData(3)]
    public void The_buttons_of_a_fluent_dialog_footer_share_its_width_8_apart(
        int count)
    {
        var buttons = Enumerable.Range(0, count).Select(i => new Button { Content = "Button " + i }).ToArray();
        var footer = Footer(buttons);
        using var host = Show(footer, width: 400);

        // The room inside the padding, shared evenly with 8 between the buttons.
        var width = (400 - 48 - (8 * (count - 1))) / (double)count;

        for (var i = 0; i < count; i++)
        {
            var bounds = Bounds(buttons[i], footer);
            Assert.Equal(24 + (i * (width + 8)), bounds.Left, 1);
            Assert.Equal(width, bounds.Width, 1);
        }
    }

    [StaFact]
    public void A_lone_button_of_a_fluent_dialog_footer_takes_the_end_half()
    {
        var button = new Button { Content = "Close" };
        var footer = Footer(button);
        using var host = Show(footer, width: 400);

        var bounds = Bounds(button, footer);
        Assert.Equal(400 - 24 - 172, bounds.Left, 1);
        Assert.Equal(172, bounds.Width, 1);
    }

    [StaFact]
    public void A_collapsed_button_takes_no_share_of_a_fluent_dialog_footer()
    {
        var first = new Button { Content = "Retry" };
        var collapsed = new Button { Content = "Download", Visibility = Visibility.Collapsed };
        var last = new Button { Content = "Close" };
        var footer = Footer(first, collapsed, last);
        using var host = Show(footer, width: 400);

        // Below the footer's line, 24 in.
        Assert.Equal(new Rect(24, 25, 172, 32), Round(Bounds(first, footer)));
        Assert.Equal(new Rect(204, 25, 172, 32), Round(Bounds(last, footer)));
    }

    [StaFact]
    public void A_lone_child_that_is_no_button_keeps_its_own_place_in_a_fluent_dialog_footer()
    {
        // A button bar of its own (the dialog boxes' bar is one child) is centered as it asks.
        var bar = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Children = { new Button { Content = "OK", Width = 100 } } };
        var footer = Footer(bar);
        using var host = Show(footer, width: 400);

        Assert.Equal(150, Bounds(bar, footer).Left, 1);
    }

    [StaFact]
    public void The_default_button_of_a_fluent_dialog_footer_has_the_accent()
    {
        var ok = new Button { Content = "OK", IsDefault = true };
        var cancel = new Button { Content = "Cancel", IsCancel = true };
        using var host = Show(Footer(ok, cancel), width: 400);

        Assert.Equal(Color(host, "AtcApps.Colors.AccentBase"), BrushColor(ButtonBorder(ok).Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextOnAccentPrimary"), BrushColor(ok.Foreground));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlFillDefault"), BrushColor(ButtonBorder(cancel).Background));
    }

    [StaFact]
    public void The_button_icons_of_a_fluent_dialog_footer_show_before_the_text_when_asked()
    {
        var ok = new Button { Content = "OK" };
        DialogFooter.SetButtonIcon(ok, DialogButtonIcons.Ok);
        var footer = Footer(ok);
        using var host = Show(footer, width: 400);

        var icon = Descendants(ok).OfType<Viewbox>().Single();
        Assert.Equal(Visibility.Collapsed, icon.Visibility);

        footer.ShowButtonIcons = true;
        host.Settle();

        Assert.Equal(Visibility.Visible, icon.Visibility);
        Assert.Equal("OK", ok.Content);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_dialog_header()
    {
        var header = new DialogHeader { Title = "Log Viewer", Subtitle = "Check for updates" };
        using var host = Show(header, width: 400);
        var light = BrushColor(Part<TextBlock>(header, "PART_Title").Foreground);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(Part<TextBlock>(header, "PART_Title").Foreground);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), BrushColor(Part<TextBlock>(header, "PART_Subtitle").Foreground));
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_dialog_footer()
    {
        var footer = Footer(new Button { Content = "OK" });
        using var host = Show(footer, width: 400);
        var light = BrushColor(footer.Background);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(footer.Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.SolidBackgroundBase"), dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardStrokeDefault"), BrushColor(footer.BorderBrush));
    }

    [StaFact]
    public void A_fluent_nice_dialog_box_has_its_content_area_stand_out_from_the_footer_and_round_corners()
    {
        var dialog = Dialog(AtcLook.Fluent);

        // The opaque equal of WinUI's LayerFillAlt over the base background: white in Light, above the footer's gray.
        Assert.Equal(ThemeColor(dialog, "AtcApps.Colors.Fluent.SolidBackgroundQuarternary"), BrushColor(dialog.Background));
        Assert.NotEqual(ThemeColor(dialog, "AtcApps.Colors.Fluent.SolidBackgroundBase"), BrushColor(dialog.Background));
        Assert.Equal(ThemeColor(dialog, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(dialog.Foreground));
        Assert.Equal(ControlzEx.Behaviors.WindowCornerPreference.Round, dialog.CornerPreference);

        // NiceWindow's own template (the title bar stays) and its default opacity.
        Assert.Equal(BaseValueSource.DefaultStyle, DependencyPropertyHelper.GetValueSource(dialog, Control.TemplateProperty).BaseValueSource);
        Assert.Equal(1d, dialog.Opacity);
        Assert.False(dialog.ShowInTaskbar);
        Assert.Equal(350d, dialog.Width);
    }

    [StaFact]
    public void A_classic_nice_dialog_box_stays_a_nice_window()
    {
        var dialog = Dialog(AtcLook.Classic);

        // The Classic look gives a dialog box no style of its own: the window's theme style draws it.
        Assert.Equal(ThemeColor(dialog, "AtcApps.Colors.ThemeBackground"), BrushColor(dialog.Background));
        Assert.Equal(BaseValueSource.DefaultStyle, DependencyPropertyHelper.GetValueSource(dialog, Control.BackgroundProperty).BaseValueSource);
        Assert.Equal(1d, dialog.Opacity);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_nice_dialog_box()
    {
        var dialog = Dialog(AtcLook.Fluent);
        var light = BrushColor(dialog.Background);

        dialog.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(ThemingStyles + "Styles/Themes/Dark.Blue.xaml", UriKind.Absolute) });

        var dark = BrushColor(dialog.Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(ThemeColor(dialog, "AtcApps.Colors.Fluent.SolidBackgroundQuarternary"), dark);
    }

    [StaFact]
    public void The_footer_line_the_default_button_and_the_header_text_stay_visible_in_high_contrast()
    {
        var header = new DialogHeader { Title = "Log Viewer", Subtitle = "Check for updates" };
        var ok = new Button { Content = "OK", IsDefault = true };
        var footer = Footer(ok, new Button { Content = "Cancel" });
        using var host = Show(new DockPanel { Width = 400, Children = { Docked(header, Dock.Top), Docked(footer, Dock.Bottom), new Border { Height = 40 } } }, width: 400);
        host.Window.Background = Brushes.Transparent;
        UseHighContrast(host);

        var window = Color(host, "AtcApps.Colors.Fluent.SolidBackgroundBase");
        Assert.False(SameColor(window, BrushColor(footer.BorderBrush)), "The footer line is drawn in the footer's own color");
        Assert.False(SameColor(BrushColor(footer.Background), BrushColor(footer.BorderBrush)), "The footer line is drawn in the footer's own color");
        Assert.False(SameColor(BrushColor(footer.Background), BrushColor(ButtonBorder(ok).Background)), "The default button is the footer's color");
        Assert.False(SameColor(BrushColor(ButtonBorder(ok).Background), BrushColor(ok.Foreground)), "The default button's text is its fill's color");
        Assert.False(SameColor(window, BrushColor(Part<TextBlock>(header, "PART_Title").Foreground)), "The title is the window's color");
        Assert.False(SameColor(window, BrushColor(Part<TextBlock>(header, "PART_Subtitle").Foreground)), "The subtitle is the window's color");
    }

    [StaFact]
    public void A_fluent_dialog_footer_and_header_mirror_right_to_left()
    {
        var header = new DialogHeader { Title = "Log Viewer", IconGeometry = Geometry.Parse("M4,20 V16 L16,4") };
        var button = new Button { Content = "Close" };
        var footer = Footer(button);
        using var host = Show(
            new DockPanel { Width = 400, Children = { Docked(header, Dock.Top), Docked(footer, Dock.Bottom) } },
            width: 400,
            FlowDirection.RightToLeft);

        // Against the left-to-right window: the lone button takes the end half, which is the left one; the icon comes
        // before the title, on its right.
        var buttonBounds = Bounds(button, host.Window);
        Assert.True(buttonBounds.Right <= 200, $"The button {buttonBounds} is in the left half");
        Assert.Equal(24, buttonBounds.Left, 1);

        var icon = Bounds(Part<Viewbox>(header, "PART_IconGeometry"), host.Window);
        var title = Bounds(Part<TextBlock>(header, "PART_Title"), host.Window);
        Assert.True(icon.Left > title.Right, $"The icon {icon} is right of the title {title}");
        Assert.Equal(400 - 24, icon.Right, 1);
    }

    [Theory]
    [InlineData("DialogHeader.xaml")]
    [InlineData("DialogFooter.xaml")]
    [InlineData("NiceDialogBox.xaml")]
    public void Every_template_part_of_a_classic_dialog_part_is_in_its_fluent_style(
        string name)
    {
        var classic = RepositoryRoot.Combine("src/Atc.Wpf.Theming/Themes/Dialogs/" + name);
        var fluent = RepositoryRoot.Combine("src/Atc.Wpf.Theming/Styles/Fluent/Dialogs/" + name);
        Assert.True(System.IO.File.Exists(fluent), $"{name} has no Fluent file");

        var fluentParts = PartNames(fluent);
        var missing = PartNames(classic).Where(part => !fluentParts.Contains(part)).ToList();
        Assert.True(missing.Count == 0, $"{name} lacks the template parts " + string.Join(", ", missing));
    }

    [StaFact]
    public void The_fluent_dialog_sizes_are_winuis()
    {
        var sizes = new ResourceDictionary { Source = new Uri(ThemingStyles + "Styles/Fluent/Sizes.xaml", UriKind.Absolute) };

        Assert.Equal(new Thickness(24, 24, 24, 0), sizes["AtcApps.Fluent.Padding.DialogHeader"]);
        Assert.Equal(new Thickness(24, 12, 24, 24), sizes["AtcApps.Fluent.Padding.DialogContent"]);
        Assert.Equal(new Thickness(24), sizes["AtcApps.Fluent.Padding.DialogFooter"]);
        Assert.Equal(8d, sizes["AtcApps.Fluent.Spacing.DialogButton"]);
    }

    private static DialogFooter Footer(params UIElement[] children)
    {
        var footer = new DialogFooter();

        foreach (var child in children)
        {
            footer.Items.Add(child);
        }

        return footer;
    }

    private static T Docked<T>(
        T element,
        Dock dock)
        where T : UIElement
    {
        DockPanel.SetDock(element, dock);
        return element;
    }

    /// <summary>
    /// A dialog box that is never shown, with the look's dictionary in its own resources as an app has it in its own.
    /// </summary>
    private static NiceDialogBox Dialog(AtcLook look)
    {
        var dialog = new NiceDialogBox();
        dialog.BeginInit();
        dialog.Resources = new ResourceDictionary { MergedDictionaries = { new ResourceDictionary { Source = AtcLooks.GetThemingDictionary(look) } } };
        dialog.EndInit();
        return dialog;
    }

    private static OffScreenHost Show(
        FrameworkElement view,
        double width,
        FlowDirection flowDirection = FlowDirection.LeftToRight)
    {
        // In a left-to-right window, so the bounds of a right-to-left view against it are mirrored as on the screen.
        view.Width = width;
        view.FlowDirection = flowDirection;
        view.HorizontalAlignment = HorizontalAlignment.Left;
        view.VerticalAlignment = VerticalAlignment.Top;

        return OffScreenHost.Show(
            view,
            new OffScreenHostOptions
            {
                Look = AtcLook.Fluent,
                Width = width + 40,
                Height = 300,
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

    private static Atc.Wpf.Theming.Decorators.ClipBorder ButtonBorder(
        Button button)
        => Assert.IsType<Atc.Wpf.Theming.Decorators.ClipBorder>(button.Template.FindName("Border", button));

    private static T Part<T>(
        Control control,
        string name)
        where T : class
    {
        control.ApplyTemplate();
        return Assert.IsType<T>(control.Template.FindName(name, control), exactMatch: false);
    }

    private static Rect Bounds(
        FrameworkElement element,
        Visual ancestor)
        => element.TransformToAncestor(ancestor).TransformBounds(new Rect(element.RenderSize));

    private static Rect Round(Rect rect)
        => new(System.Math.Round(rect.X), System.Math.Round(rect.Y), System.Math.Round(rect.Width), System.Math.Round(rect.Height));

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

    private static HashSet<string> PartNames(string file)
        => Regex
            .Matches(System.IO.File.ReadAllText(file), "x:Name=\"(?<part>PART_[A-Za-z0-9_]+)\"", RegexOptions.ExplicitCapture, TimeSpan.FromSeconds(5))
            .Select(match => match.Groups["part"].Value)
            .ToHashSet(StringComparer.Ordinal);

    private static Color Color(
        OffScreenHost host,
        string key)
        => ThemeColor(host.Window, key);

    private static Color ThemeColor(
        FrameworkElement element,
        string key)
        => element.FindResource(key) switch
        {
            Color color => color,
            SolidColorBrush brush => brush.Color,
            var other => throw new InvalidOperationException($"{key} is {other}"),
        };

    private static Color BrushColor(Brush? brush)
        => Assert.IsType<SolidColorBrush>(brush, exactMatch: false).Color;

    private static bool SameColor(
        Color color,
        Color other)
        => color.R == other.R && color.G == other.G && color.B == other.B;
}