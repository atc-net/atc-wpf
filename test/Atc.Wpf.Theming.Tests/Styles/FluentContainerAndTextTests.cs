namespace Atc.Wpf.Theming.Tests.Styles;

/// <summary>
/// The containers and text of the Fluent look: an expander is a card header with a chevron at its end that turns, and
/// its content in a card beside it, for each way it opens and right to left; a group box is a card with its header as
/// text in it; a grid splitter is a rounded thumb on a clear background; a label is primary text; the text styles follow
/// WinUI's type ramp; the validation error frames the control with its own corners; and all of them follow a theme
/// switch and show in high contrast.
/// </summary>
public sealed class FluentContainerAndTextTests
{
    private const string DisplayFamily = "Segoe UI Variable Display, Segoe UI";
    private const string TextFamily = "Segoe UI Variable Text, Segoe UI";

    [StaFact]
    public void The_fluent_text_styles_follow_the_type_ramp()
    {
        var heading = Styled("Heading", "AtcApps.Styles.TextBlock.Heading");
        var subheading = Styled("Subheading", "AtcApps.Styles.TextBlock.Subheading");
        var caption = Styled("Caption", "AtcApps.Styles.TextBlock.Caption");
        using var host = Show(new StackPanel { Children = { heading, subheading, caption } });

        // WinUI's Subtitle in the Display family, Body Large strong and Caption in the Text family.
        Assert.Equal(20d, heading.FontSize);
        Assert.Equal(FontWeights.SemiBold, heading.FontWeight);
        Assert.Equal(DisplayFamily, heading.FontFamily.Source);
        Assert.Equal(16d, subheading.FontSize);
        Assert.Equal(FontWeights.SemiBold, subheading.FontWeight);
        Assert.Equal(TextFamily, subheading.FontFamily.Source);
        Assert.Equal(12d, caption.FontSize);
        Assert.Equal(FontWeights.Normal, caption.FontWeight);
        Assert.Equal(TextFamily, caption.FontFamily.Source);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), BrushColor(caption.Foreground));
    }

    [StaFact]
    public void The_fluent_watermark_text_style_is_the_placeholder_text_of_the_text_boxes()
    {
        var watermark = Styled("Watermark", "AtcApps.Styles.TextBlock.Watermark");
        var disabled = Styled("Disabled", "AtcApps.Styles.TextBlock.Watermark");
        using var host = Show(new StackPanel { Children = { watermark, new Border { IsEnabled = false, Child = disabled } } });

        // WinUI's TextControlPlaceholderForeground, as the Fluent text boxes draw their own watermark.
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), BrushColor(watermark.Foreground));
        Assert.Equal(1d, watermark.Opacity);
        Assert.False(watermark.IsHitTestVisible);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextDisabled"), BrushColor(disabled.Foreground));
    }

    [StaFact]
    public void A_text_block_in_a_fluent_accent_button_keeps_the_buttons_text_color()
    {
        // A text block an app puts in a button takes the implicit TextBlock style, so a Foreground there would win over
        // the button's white text on the accent.
        var text = new TextBlock { Text = "OK" };
        using var host = Show(new Button { IsDefault = true, Content = text });

        Assert.Equal(BaseValueSource.Inherited, DependencyPropertyHelper.GetValueSource(text, TextBlock.ForegroundProperty).BaseValueSource);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextOnAccentPrimary"), BrushColor(text.Foreground));

        var forbidden = new[] { TextBlock.ForegroundProperty, TextBlock.FontSizeProperty, TextBlock.FontFamilyProperty, FrameworkElement.MarginProperty };

        for (var style = (Style?)host.Window.FindResource(typeof(TextBlock)); style is not null; style = style.BasedOn)
        {
            var setters = style.Setters.OfType<Setter>().Where(setter => forbidden.Contains(setter.Property)).Select(setter => setter.Property.Name).ToList();
            Assert.True(setters.Count == 0, "The implicit TextBlock style sets " + string.Join(", ", setters));
        }
    }

    [StaFact]
    public void A_fluent_group_box_is_a_card_with_its_header_as_text_in_it()
    {
        var content = new TextBlock { Text = "Content" };
        var groupBox = new GroupBox { Header = "Group", Content = content, Width = 200 };
        using var host = ShowOnceLoaded(groupBox);

        var card = Assert.IsType<Border>(VisualTreeHelper.GetChild(groupBox, 0), exactMatch: false);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardBackgroundDefault"), BrushColor(card.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardStrokeDefault"), BrushColor(card.BorderBrush));
        Assert.Equal(new Thickness(1), card.BorderThickness);
        Assert.Equal(new CornerRadius(4), card.CornerRadius);

        var header = Part<ContentControlEx>(groupBox, "HeaderContent");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(TextElement.GetForeground(header)));
        Assert.Equal(16d, header.FontSize);
        Assert.Null(Part<Border>(groupBox, "HeaderSite").Background);

        // The header's font weight is inherited by the headers inside the group box (a toggle switch's, a tab's): the
        // group box leaves it as it is.
        Assert.Equal(FontWeights.Normal, HeaderedControlHelper.GetHeaderFontWeight(content));

        var cardBounds = Bounds(card, host.Window);
        var headerBounds = Bounds(header, host.Window);
        Assert.True(cardBounds.Contains(headerBounds), $"The header {headerBounds} is inside the card {cardBounds}");

        groupBox.IsEnabled = false;
        host.Settle();

        var disabled = Color(host, "AtcApps.Colors.Fluent.TextDisabled");
        Assert.Equal(disabled, BrushColor(TextElement.GetForeground(header)));
        Assert.Equal(disabled, BrushColor(content.Foreground));
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void A_group_box_header_follows_its_helpers_in_each_look(
        AtcLook look)
    {
        var tinted = new GroupBox { Header = "Tinted", Width = 200 };
        HeaderedControlHelper.SetHeaderBackground(tinted, Brushes.DarkBlue);
        var colored = new GroupBox { Header = "Colored", Width = 200 };
        HeaderedControlHelper.SetHeaderForeground(colored, Brushes.Orange);
        var shaped = new GroupBox { Header = "Shaped", Width = 200 };
        HeaderedControlHelper.SetHeaderFontSize(shaped, 18);
        HeaderedControlHelper.SetHeaderFontWeight(shaped, FontWeights.Bold);
        HeaderedControlHelper.SetHeaderMargin(shaped, new Thickness(7));
        ControlsHelper.SetContentCharacterCasing(shaped, CharacterCasing.Upper);
        ControlsHelper.SetCornerRadius(shaped, new CornerRadius(8));
        using var host = OffScreenHost.Show(
            new StackPanel { Children = { tinted, colored, shaped } },
            new OffScreenHostOptions { Look = look, Width = 400, Height = 600 });

        Assert.Equal(Colors.DarkBlue, BrushColor(Part<Border>(tinted, "HeaderSite").Background));
        Assert.Equal(Colors.White, BrushColor(TextElement.GetForeground(Part<ContentControlEx>(tinted, "HeaderContent"))));
        Assert.Equal(Colors.Orange, BrushColor(TextElement.GetForeground(Part<ContentControlEx>(colored, "HeaderContent"))));

        var header = Part<ContentControlEx>(shaped, "HeaderContent");
        Assert.Equal(18d, header.FontSize);
        Assert.Equal(FontWeights.Bold, header.FontWeight);
        Assert.Equal(new Thickness(7), header.Margin);
        Assert.Contains(Descendants(header).OfType<TextBlock>(), x => x.Text == "SHAPED");
        Assert.Equal(8d, Part<Border>(shaped, "HeaderSite").CornerRadius.TopLeft);
    }

    [StaTheory]
    [InlineData(ExpandDirection.Down, 4, 4, 0, 0, 0, 0, 4, 4, 1, 0, 1, 1)]
    [InlineData(ExpandDirection.Up, 0, 0, 4, 4, 4, 4, 0, 0, 1, 1, 1, 0)]
    [InlineData(ExpandDirection.Left, 0, 4, 4, 0, 4, 0, 0, 4, 1, 1, 0, 1)]
    [InlineData(ExpandDirection.Right, 4, 0, 0, 4, 0, 4, 4, 0, 0, 1, 1, 1)]
    public void An_open_fluent_expander_is_a_card_header_with_its_content_in_a_card_beside_it(
        ExpandDirection direction,
        double headerTopLeft,
        double headerTopRight,
        double headerBottomRight,
        double headerBottomLeft,
        double contentTopLeft,
        double contentTopRight,
        double contentBottomRight,
        double contentBottomLeft,
        double contentLeft,
        double contentTop,
        double contentRight,
        double contentBottom)
    {
        var expander = new Expander { Header = "Open", IsExpanded = true, ExpandDirection = direction, Content = new TextBlock { Text = "Content" } };
        using var host = Show(expander);

        var header = HeaderCard(expander);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardBackgroundDefault"), BrushColor(header.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardStrokeDefault"), BrushColor(header.BorderBrush));
        Assert.Equal(new CornerRadius(headerTopLeft, headerTopRight, headerBottomRight, headerBottomLeft), header.CornerRadius);

        var content = ContentCard(expander);
        Assert.True(content.IsVisible);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardBackgroundSecondary"), BrushColor(content.Background));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardStrokeDefault"), BrushColor(content.BorderBrush));
        Assert.Equal(new CornerRadius(contentTopLeft, contentTopRight, contentBottomRight, contentBottomLeft), content.CornerRadius);
        Assert.Equal(new Thickness(contentLeft, contentTop, contentRight, contentBottom), content.BorderThickness);

        // The content card touches the header card on the side the expander opens to.
        var headerBounds = Bounds(header, host.Window);
        var contentBounds = Bounds(content, host.Window);
        var touches = direction switch
        {
            ExpandDirection.Down => System.Math.Abs(contentBounds.Top - headerBounds.Bottom),
            ExpandDirection.Up => System.Math.Abs(contentBounds.Bottom - headerBounds.Top),
            ExpandDirection.Left => System.Math.Abs(contentBounds.Right - headerBounds.Left),
            _ => System.Math.Abs(contentBounds.Left - headerBounds.Right),
        };
        Assert.True(touches < 1, $"The content {contentBounds} lies beside the header {headerBounds}");
    }

    [StaFact]
    public void A_closed_fluent_expander_is_a_rounded_card_header_alone()
    {
        var expander = new Expander { Header = "Closed", Content = new TextBlock { Text = "Content" } };
        using var host = Show(expander);

        Assert.Equal(new CornerRadius(4), HeaderCard(expander).CornerRadius);
        Assert.False(ContentCard(expander).IsVisible);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(expander.Foreground));
    }

    [StaTheory]
    [InlineData(FlowDirection.LeftToRight)]
    [InlineData(FlowDirection.RightToLeft)]
    public void A_fluent_expanders_chevron_is_at_the_end_of_its_header(
        FlowDirection flowDirection)
    {
        var expander = new Expander { Header = "Header", Width = 200 };
        using var host = Show(new StackPanel { FlowDirection = flowDirection, Children = { expander } });

        // Against the left-to-right window: a right-to-left panel mirrors what it draws.
        var chevron = Bounds(Chevron(expander), host.Window);
        var header = Bounds(Part<ContentPresenter>(Part<ToggleButton>(expander, "HeaderSite"), "ContentPresenter"), host.Window);
        var card = Bounds(HeaderCard(expander), host.Window);

        if (flowDirection == FlowDirection.LeftToRight)
        {
            Assert.True(chevron.Left > header.Left, $"The chevron {chevron} comes after the header {header}");
            Assert.True(card.Right - chevron.Right < 20, $"The chevron {chevron} is at the end of the card {card}");
        }
        else
        {
            Assert.True(chevron.Right < header.Right, $"The chevron {chevron} comes after the header {header}");
            Assert.True(chevron.Left - card.Left < 20, $"The chevron {chevron} is at the end of the card {card}");
        }
    }

    [StaTheory]
    [InlineData(ExpandDirection.Down, FlowDirection.LeftToRight, "down", "up")]
    [InlineData(ExpandDirection.Up, FlowDirection.LeftToRight, "up", "down")]
    [InlineData(ExpandDirection.Left, FlowDirection.LeftToRight, "left", "right")]
    [InlineData(ExpandDirection.Right, FlowDirection.LeftToRight, "right", "left")]
    [InlineData(ExpandDirection.Down, FlowDirection.RightToLeft, "down", "up")]
    [InlineData(ExpandDirection.Right, FlowDirection.RightToLeft, "left", "right")]
    public void A_fluent_expanders_chevron_points_the_way_it_opens_and_turns_when_it_opens(
        ExpandDirection direction,
        FlowDirection flowDirection,
        string closedWay,
        string openWay)
    {
        var expander = new Expander { Header = "Header", ExpandDirection = direction, Content = new TextBlock { Text = "Content" } };
        using var host = Show(new StackPanel { FlowDirection = flowDirection, Children = { expander } });

        Assert.Equal(closedWay, Way(Chevron(expander), host.Window));

        expander.IsExpanded = true;
        host.Settle();

        Assert.Equal(openWay, Way(Chevron(expander), host.Window));
    }

    [StaFact]
    public void A_disabled_fluent_expander_shows_its_header_and_chevron_in_the_disabled_text_color()
    {
        var expander = new Expander { Header = "Disabled", IsEnabled = false };
        using var host = Show(expander);

        var disabled = Color(host, "AtcApps.Colors.Fluent.TextDisabled");
        var header = Part<ContentPresenter>(Part<ToggleButton>(expander, "HeaderSite"), "ContentPresenter");
        Assert.Equal(disabled, BrushColor(TextElement.GetForeground(header)));
        Assert.Equal(disabled, BrushColor(Chevron(expander).Stroke));
    }

    [StaFact]
    public void The_fluent_expander_header_and_grid_splitter_show_fluents_keyboard_focus()
    {
        var expander = new Expander { Header = "Header" };
        var splitter = new GridSplitter { Width = 100, Height = 8 };
        using var host = Show(new StackPanel { Children = { expander, splitter } });
        var focusVisual = (Style)host.Window.FindResource("AtcApps.Styles.Fluent.FocusVisual");

        var headerFocus = Part<ToggleButton>(expander, "HeaderSite").FocusVisualStyle;
        Assert.True(ReferenceEquals(headerFocus, focusVisual) || ReferenceEquals(headerFocus?.BasedOn, focusVisual), "The header has the Fluent focus visual");
        Assert.Same(focusVisual, splitter.FocusVisualStyle);
    }

    [StaTheory]
    [InlineData(GridResizeDirection.Columns, 4, 24)]
    [InlineData(GridResizeDirection.Rows, 24, 4)]
    public void A_fluent_grid_splitter_is_a_rounded_thumb_on_a_clear_background(
        GridResizeDirection direction,
        double thumbWidth,
        double thumbHeight)
    {
        var splitter = direction == GridResizeDirection.Columns
            ? new GridSplitter { ResizeDirection = direction, Width = 8, Height = 100 }
            : new GridSplitter { ResizeDirection = direction, Width = 100, Height = 8 };
        var disabled = new GridSplitter { ResizeDirection = direction, Width = 100, Height = 8, IsEnabled = false };
        using var host = Show(new StackPanel { Children = { splitter, disabled } });

        Assert.Equal(0, BrushColor(splitter.Background).A);
        var thumb = Part<Rectangle>(splitter, "Thumb");
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongFillDefault"), BrushColor(thumb.Fill));
        Assert.Equal(2d, thumb.RadiusX);
        Assert.Equal(2d, thumb.RadiusY);
        Assert.Equal(thumbWidth, thumb.ActualWidth, 1);
        Assert.Equal(thumbHeight, thumb.ActualHeight, 1);

        // In the middle of the splitter.
        var bounds = Bounds(thumb, splitter);
        Assert.Equal(splitter.ActualWidth / 2, bounds.Left + (bounds.Width / 2), 1);
        Assert.Equal(splitter.ActualHeight / 2, bounds.Top + (bounds.Height / 2), 1);

        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongFillDisabled"), BrushColor(Part<Rectangle>(disabled, "Thumb").Fill));
    }

    [StaFact]
    public void A_fluent_label_is_primary_text_on_a_clear_background()
    {
        var label = new Label { Content = "Label" };
        var disabled = new Label { Content = "Disabled", IsEnabled = false };
        using var host = Show(new StackPanel { Children = { label, disabled } });

        Assert.Equal(0, BrushColor(label.Background).A);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), BrushColor(label.Foreground));
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextDisabled"), BrushColor(disabled.Foreground));
    }

    [StaFact]
    public void The_fluent_validation_error_frames_the_control_with_its_own_corners()
    {
        var textBox = Invalid(new TextBox { Text = "Invalid", Width = 200 }, TextBox.TextProperty);
        var comboBox = Invalid(new ComboBox { Items = { "One", "Two" }, Width = 200, IsEditable = true, Text = "One" }, ComboBox.TextProperty);
        using var host = Show(new StackPanel { Children = { textBox, new Border { Height = 30 }, comboBox } });

        var validation = Color(host, "AtcApps.Brushes.Control.Validation");

        foreach (var control in new Control[] { textBox, comboBox })
        {
            Assert.True(Validation.GetHasError(control));
            var frame = Frame(control);
            Assert.Equal(validation, BrushColor(frame.BorderBrush));
            Assert.Equal(new CornerRadius(4), frame.CornerRadius);
            Assert.Equal(control.ActualWidth, frame.ActualWidth, 1);
            Assert.Equal(control.ActualHeight, frame.ActualHeight, 1);
            Assert.False(frame.IsHitTestVisible);

            var message = Message(control);
            Assert.Equal("Not valid", message.Text);
            Assert.Equal(validation, BrushColor(message.Foreground));
        }
    }

    [StaFact]
    public void In_high_contrast_the_fluent_containers_and_text_show_their_parts()
    {
        var groupBox = new GroupBox { Header = "Group", Content = new TextBlock { Text = "Content" }, Width = 200 };
        var expander = new Expander { Header = "Open", IsExpanded = true, Content = new TextBlock { Text = "Content" } };
        var disabledExpander = new Expander { Header = "Disabled", IsEnabled = false };
        var splitter = new GridSplitter { Width = 100, Height = 8 };
        var disabledSplitter = new GridSplitter { Width = 100, Height = 8, IsEnabled = false };
        var disabledLabel = new Label { Content = "Disabled", IsEnabled = false };
        var caption = Styled("Caption", "AtcApps.Styles.TextBlock.Caption");
        var watermark = Styled("Watermark", "AtcApps.Styles.TextBlock.Watermark");
        using var host = Show(new StackPanel { Children = { groupBox, expander, disabledExpander, splitter, disabledSplitter, disabledLabel, caption, watermark } });
        UseHighContrast(host);

        var window = Color(host, "AtcApps.Colors.ThemeBackground");
        var drawn = new (string What, Brush Brush)[]
        {
            ("group box frame", ((Border)VisualTreeHelper.GetChild(groupBox, 0)).BorderBrush),
            ("group box header", TextElement.GetForeground(Part<ContentControlEx>(groupBox, "HeaderContent"))),
            ("expander header frame", HeaderCard(expander).BorderBrush),
            ("expander content frame", ContentCard(expander).BorderBrush),
            ("expander chevron", Chevron(expander).Stroke),
            ("disabled expander header", TextElement.GetForeground(Part<ContentPresenter>(Part<ToggleButton>(disabledExpander, "HeaderSite"), "ContentPresenter"))),
            ("grid splitter thumb", Part<Rectangle>(splitter, "Thumb").Fill),
            ("disabled grid splitter thumb", Part<Rectangle>(disabledSplitter, "Thumb").Fill),
            ("disabled label", disabledLabel.Foreground),
            ("caption", caption.Foreground),
            ("watermark", watermark.Foreground),
        };

        var invisible = drawn
            .Where(x => x.Brush is not SolidColorBrush { Color: var color } ||
                        color.A == 0 ||
                        SameColor(color, window))
            .Select(x => x.What)
            .ToList();
        Assert.True(invisible.Count == 0, "Drawn in the window color: " + string.Join(", ", invisible));
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_expander()
    {
        var expander = new Expander { Header = "Header" };
        using var host = Show(expander);
        var light = BrushColor(HeaderCard(expander).Background);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(HeaderCard(expander).Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardBackgroundDefault"), dark);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_group_box()
    {
        var groupBox = new GroupBox { Header = "Group", Width = 200 };
        using var host = Show(groupBox);
        var light = BrushColor(((Border)VisualTreeHelper.GetChild(groupBox, 0)).Background);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(((Border)VisualTreeHelper.GetChild(groupBox, 0)).Background);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.CardBackgroundDefault"), dark);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_grid_splitter()
    {
        var splitter = new GridSplitter { Width = 100, Height = 8 };
        using var host = Show(splitter);
        var light = BrushColor(Part<Rectangle>(splitter, "Thumb").Fill);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(Part<Rectangle>(splitter, "Thumb").Fill);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.ControlStrongFillDefault"), dark);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_label()
    {
        var label = new Label { Content = "Label" };
        using var host = Show(label);
        var light = BrushColor(label.Foreground);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), light);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(label.Foreground);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextPrimary"), dark);
    }

    [StaFact]
    public void A_theme_switch_restyles_a_fluent_text_block()
    {
        var caption = Styled("Caption", "AtcApps.Styles.TextBlock.Caption");
        using var host = Show(caption);
        var light = BrushColor(caption.Foreground);

        FluentGallery.UseTheme(host, "Dark");

        var dark = BrushColor(caption.Foreground);
        Assert.NotEqual(light, dark);
        Assert.Equal(Color(host, "AtcApps.Colors.Fluent.TextSecondary"), dark);
    }

    [StaFact]
    public void A_fluent_validation_error_looks_up_the_current_validation_brush_after_a_theme_switch()
    {
        // Every theme sets the validation brush to the same red (the Fluent text box's own frame and underline and the
        // Classic look use it too), so a theme switch shows no new color: the test checks that the frame and the message
        // look the brush up in the window's resources after the switch, and again after the brush itself changes.
        var textBox = Invalid(new TextBox { Text = "Invalid", Width = 200 }, TextBox.TextProperty);
        using var host = Show(textBox);

        FluentGallery.UseTheme(host, "Dark");

        Assert.Equal(Color(host, "AtcApps.Brushes.Control.Validation"), BrushColor(Frame(textBox).BorderBrush));
        Assert.Equal(Color(host, "AtcApps.Brushes.Control.Validation"), BrushColor(Message(textBox).Foreground));

        host.Window.Resources["AtcApps.Brushes.Control.Validation"] = new SolidColorBrush(Colors.Purple);
        host.Settle();

        Assert.Equal(Colors.Purple, BrushColor(Frame(textBox).BorderBrush));
        Assert.Equal(Colors.Purple, BrushColor(Message(textBox).Foreground));
    }

    private static TextBlock Styled(
        string text,
        string styleKey)
    {
        var textBlock = new TextBlock { Text = text };
        textBlock.SetResourceReference(FrameworkElement.StyleProperty, styleKey);
        return textBlock;
    }

    /// <summary>
    /// Marks <paramref name="control"/> invalid once it is loaded, as a binding's own validation would: the error
    /// template needs the window's adorner layer.
    /// </summary>
    private static T Invalid<T>(
        T control,
        DependencyProperty property)
        where T : Control
    {
        var source = new FluentGallery.Holder { Value = (string)control.GetValue(property) };
        BindingOperations.SetBinding(control, property, new Binding(nameof(FluentGallery.Holder.Value)) { Source = source });

        control.Loaded += (_, _) =>
        {
            var expression = BindingOperations.GetBindingExpression(control, property)!;
            Validation.MarkInvalid(expression, new ValidationError(new ExceptionValidationRule(), expression, "Not valid", exception: null));
        };

        return control;
    }

    private static Border Frame(Control control)
        => Assert.Single(Adorned(control).OfType<Border>(), x => x.BorderThickness.Left > 0);

    private static TextBlock Message(Control control)
        => Assert.Single(Adorned(control).OfType<TextBlock>());

    private static IEnumerable<DependencyObject> Adorned(Control control)
    {
        var layer = AdornerLayer.GetAdornerLayer(control);
        Assert.NotNull(layer);
        var adorners = layer.GetAdorners(control);
        Assert.NotNull(adorners);
        return adorners.SelectMany(Descendants).ToList();
    }

    private static Border HeaderCard(Expander expander)
        => Assert.IsType<Border>(VisualTreeHelper.GetParent(Part<ToggleButton>(expander, "HeaderSite")), exactMatch: false);

    private static Border ContentCard(Expander expander)
        => Assert.IsType<Border>(VisualTreeHelper.GetParent(Part<ContentPresenter>(expander, "ExpandSite")), exactMatch: false);

    private static System.Windows.Shapes.Path Chevron(Expander expander)
        => Part<System.Windows.Shapes.Path>(Part<ToggleButton>(expander, "HeaderSite"), "arrow");

    /// <summary>
    /// The way a chevron drawn pointing down points on the screen, after its turn and the mirroring of a right-to-left
    /// panel.
    /// </summary>
    private static string Way(
        System.Windows.Shapes.Path chevron,
        Visual ancestor)
    {
        var bounds = chevron.RenderedGeometry.Bounds;
        var toAncestor = chevron.TransformToAncestor(ancestor);
        var back = toAncestor.Transform(new Point(bounds.Left + (bounds.Width / 2), bounds.Top));
        var tip = toAncestor.Transform(new Point(bounds.Left + (bounds.Width / 2), bounds.Bottom));
        var x = tip.X - back.X;
        var y = tip.Y - back.Y;

        return System.Math.Abs(x) > System.Math.Abs(y)
            ? x > 0 ? "right" : "left"
            : y > 0 ? "down" : "up";
    }

    private static Rect Bounds(
        FrameworkElement element,
        Visual ancestor)
        => element.TransformToAncestor(ancestor).TransformBounds(new Rect(element.RenderSize));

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
                Height = 600,
            });
    }

    /// <summary>
    /// Shows <paramref name="view"/> in a window that is already shown. Seen in both looks: a group box that is the only
    /// control in a window, and takes its implicit style from the window's resources when the window is first shown,
    /// keeps the foreground it inherits until the property is read again (a label or an expander does not; the group
    /// boxes of the gallery do not). The foreground of the style is what this test reads.
    /// </summary>
    private static OffScreenHost ShowOnceLoaded(FrameworkElement view)
    {
        var panel = new StackPanel();
        var host = Show(panel);
        panel.Children.Add(view);
        host.Settle();
        return host;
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
        => host.Window.FindResource(key) switch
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