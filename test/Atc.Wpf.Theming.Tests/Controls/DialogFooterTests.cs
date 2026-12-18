namespace Atc.Wpf.Theming.Tests.Controls;

/// <summary>
/// <see cref="DialogFooter"/>: the buttons in a row with the spacing between the visible ones, and the minimum width
/// and padding for buttons that do not set their own, in the template of each look (centered in the Classic look,
/// sharing the footer's width in the Fluent look). Its behaviour is the same in both looks: it is tested in the Classic
/// one.
/// </summary>
public sealed class DialogFooterTests
{
    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Footer_SpacesTheVisibleChildrenAndSkipsCollapsedOnes(
        AtcLook look)
    {
        // Arrange
        var footer = CreateFooter(
            look,
            new Button { Width = 50, Height = 20 },
            new Button { Width = 50, Height = 20, Visibility = Visibility.Collapsed },
            new Button { Width = 50, Height = 20 });

        // Act
        footer.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));

        // Assert: Classic padding 15 + 50 + spacing 10 + 50 + padding 15; Fluent 24 + 50 + 8 + 50 + 24
        footer.DesiredSize.Width.Should().Be(look == AtcLook.Classic ? 140 : 156);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Footer_SpacingCanBeChanged(AtcLook look)
    {
        // Arrange
        var footer = CreateFooter(
            look,
            new Button { Width = 50, Height = 20 },
            new Button { Width = 50, Height = 20 });
        footer.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));

        // Act
        footer.Spacing = 30;
        footer.UpdateLayout();

        // Assert
        footer.DesiredSize.Width.Should().Be(footer.Padding.Left + 50 + 30 + 50 + footer.Padding.Right);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Footer_GivesButtonsWithoutTheirOwnSizeTheMinimumWidthAndPadding(
        AtcLook look)
    {
        // Arrange
        var plain = new Button { Content = "Close" };
        var ownMinWidth = new Button { Content = "OK", MinWidth = 120, Padding = new Thickness(4) };
        var ownWidth = new Button { Content = "Cancel", Width = 100 };

        // Act
        CreateFooter(look, plain, ownMinWidth, ownWidth);

        // Assert: the Fluent look gives Fluent's button padding
        plain.MinWidth.Should().Be(90);
        plain.Padding.Should().Be(look == AtcLook.Classic ? new Thickness(12, 0, 12, 0) : new Thickness(11, 5, 11, 6));
        ownMinWidth.MinWidth.Should().Be(120);
        ownMinWidth.Padding.Should().Be(new Thickness(4));
        ownWidth.MinWidth.Should().Be(0);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Footer_KeepsANonButtonChildAsItIs(AtcLook look)
    {
        // Arrange
        var child = new TextBlock { Text = "button bar" };

        // Act
        var footer = CreateFooter(look, child);

        // Assert
        footer.ItemContainerGenerator.ContainerFromIndex(0).Should().BeSameAs(child);
        child.Parent.Should().BeSameAs(footer);
    }

    [StaFact]
    public void Footer_InTheFluentLook_StretchedLater_SharesItsWidthAtOnce()
    {
        // Arrange: a row to the left, 24 + 50 + 8 + 70 + 24
        var left = new Button { Width = 50, Height = 20 };
        var right = new Button { Width = 70, Height = 20 };
        var footer = CreateFooter(AtcLook.Fluent, left, right);
        footer.HorizontalContentAlignment = HorizontalAlignment.Left;
        footer.UpdateLayout();
        footer.DesiredSize.Width.Should().Be(176);

        // Act
        footer.HorizontalContentAlignment = HorizontalAlignment.Stretch;
        footer.UpdateLayout();

        // Assert: two equal shares as wide as the widest, 24 + 70 + 8 + 70 + 24
        footer.DesiredSize.Width.Should().Be(196);
    }

    [StaFact]
    public void Footer_InTheClassicLook_Stretched_PlacesTheButtonsWhereLeftDoes()
    {
        // Arrange
        var stretched = CreateFooter(AtcLook.Classic, new Button { Width = 50, Height = 20 }, new Button { Width = 70, Height = 20 });
        var left = CreateFooter(AtcLook.Classic, new Button { Width = 50, Height = 20 }, new Button { Width = 70, Height = 20 });

        // Act
        stretched.HorizontalContentAlignment = HorizontalAlignment.Stretch;
        left.HorizontalContentAlignment = HorizontalAlignment.Left;

        foreach (var footer in new[] { stretched, left })
        {
            footer.Measure(new Size(400, double.PositiveInfinity));
            footer.Arrange(new Rect(0, 0, 400, footer.DesiredSize.Height));
        }

        // Assert: each button its own width, at the same place in both footers, 15 + 50 + 10 + 70 + 15
        stretched.DesiredSize.Width.Should().Be(left.DesiredSize.Width).And.Be(160);

        for (var i = 0; i < 2; i++)
        {
            var stretchedButton = (Button)stretched.Items[i];
            var leftButton = (Button)left.Items[i];
            stretchedButton.ActualWidth.Should().Be(leftButton.ActualWidth);
            stretchedButton.TranslatePoint(default, stretched).Should().Be(leftButton.TranslatePoint(default, left));
        }
    }

    [StaFact]
    public void Footer_InTheFluentLook_Stretched_SharesItsWidth()
    {
        // Arrange: buttons of their own sizes
        var first = new Button { Content = "OK", Height = 20 };
        var second = new Button { Content = "Close without saving the changes", Height = 20 };
        var footer = CreateFooter(AtcLook.Fluent, first, second);

        // Act
        footer.Measure(new Size(600, double.PositiveInfinity));
        footer.Arrange(new Rect(0, 0, 600, footer.DesiredSize.Height));

        // Assert: the Fluent style stretches it, and the two buttons share 600 - 24 - 24 - 8
        footer.HorizontalContentAlignment.Should().Be(HorizontalAlignment.Stretch);
        first.ActualWidth.Should().Be(272);
        second.ActualWidth.Should().Be(272);
        first.TranslatePoint(default, footer).X.Should().Be(24);
        second.TranslatePoint(default, footer).X.Should().Be(24 + 272 + 8);
    }

    [StaTheory]
    [InlineData(2)]
    [InlineData(3)]
    public void Footer_InTheClassicLook_KeepsTheButtonsOwnWidthsInACenteredRow(
        int count)
    {
        // Arrange: the Classic style, nothing set on the footer itself
        var widths = new[] { 50d, 70d, 90d }.Take(count).ToArray();
        var buttons = widths.Select(width => new Button { Width = width, Height = 20 }).ToArray();
        var footer = CreateFooter(AtcLook.Classic, buttons);

        // Act
        footer.Measure(new Size(400, double.PositiveInfinity));
        footer.Arrange(new Rect(0, 0, 400, footer.DesiredSize.Height));

        // Assert: each button its own width, 10 apart, the row centered between the paddings of 15
        footer.ReadLocalValue(Control.HorizontalContentAlignmentProperty).Should().Be(DependencyProperty.UnsetValue);
        footer.HorizontalContentAlignment.Should().Be(HorizontalAlignment.Center);
        var row = widths.Sum() + (10 * (count - 1));
        var x = 15 + ((400 - 30 - row) / 2);

        for (var i = 0; i < count; i++)
        {
            buttons[i].ActualWidth.Should().Be(widths[i]);
            buttons[i].TranslatePoint(default, footer).X.Should().Be(x);
            x += widths[i] + 10;
        }
    }

    [StaFact]
    public void Footer_IsNotAFocusStop()
    {
        // Act
        var footer = new DialogFooter();

        // Assert
        footer.Focusable.Should().BeFalse();
        footer.IsTabStop.Should().BeFalse();
    }

    [StaFact]
    public void DialogResult_OnAButtonOutsideADialog_ClickClosesNothing()
    {
        // Arrange
        var button = new Button();
        DialogFooter.SetDialogResult(button, value: true);
        var window = new Window { Content = button };

        // Act
        button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));

        // Assert
        DialogFooter.GetDialogResult(button).Should().BeTrue();
        window.IsVisible.Should().BeFalse();
    }

    [StaFact]
    public void DialogResult_ClosesTheDialogWithTheResult()
    {
        // Arrange
        var button = new Button();
        DialogFooter.SetDialogResult(button, value: true);
        var window = new Window { Content = button, ShowActivated = false, WindowStartupLocation = WindowStartupLocation.Manual, Left = -10000 };
        window.Loaded += (_, _) => button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));

        // Act
        var result = window.ShowDialog();

        // Assert
        result.Should().BeTrue();
    }

    [StaFact]
    public void DialogResult_ClickHandlerAddedLaterThatMarksItHandled_KeepsTheDialogOpen()
    {
        // Arrange: the attached property is set before the Click handler is added.
        var button = new Button();
        DialogFooter.SetDialogResult(button, value: true);
        button.Click += (_, e) => e.Handled = true;
        var window = new Window { Content = button, ShowActivated = false, WindowStartupLocation = WindowStartupLocation.Manual, Left = -10000 };
        window.Loaded += (_, _) =>
        {
            button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
            _ = window.Dispatcher.BeginInvoke(DispatcherPriority.Background, () => window.DialogResult = false);
        };

        // Act
        var result = window.ShowDialog();

        // Assert
        result.Should().BeFalse();
    }

    [StaFact]
    public void DialogResult_ButtonWithACommand_LeavesTheDialogToTheCommand()
    {
        // Arrange
        var button = new Button { Command = new System.Windows.Input.RoutedCommand() };
        DialogFooter.SetDialogResult(button, value: true);
        var window = new Window { Content = button, ShowActivated = false, WindowStartupLocation = WindowStartupLocation.Manual, Left = -10000 };
        window.Loaded += (_, _) =>
        {
            button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
            _ = window.Dispatcher.BeginInvoke(() => window.DialogResult = false);
        };

        // Act
        var result = window.ShowDialog();

        // Assert
        result.Should().BeFalse();
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void ButtonIcon_IsHiddenByDefault_AndTheContentStaysTheText(
        AtcLook look)
    {
        // Arrange
        var button = new Button { Content = "OK" };
        DialogFooter.SetButtonIcon(button, DialogButtonIcons.Ok);

        // Act
        CreateFooter(look, button);

        // Assert
        button.Content.Should().Be("OK");
        ButtonIconOf(button).Visibility.Should().Be(Visibility.Collapsed);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void ButtonIcon_WithShowButtonIcons_IsShownBeforeTheText(
        AtcLook look)
    {
        // Arrange
        var button = new Button { Content = "OK" };
        DialogFooter.SetButtonIcon(button, DialogButtonIcons.Ok);
        var footer = CreateFooter(look, button);

        // Act
        footer.ShowButtonIcons = true;
        footer.UpdateLayout();

        // Assert
        button.Content.Should().Be("OK");
        ButtonIconOf(button).Visibility.Should().Be(Visibility.Visible);
        ButtonIconOf(button).FlowDirection.Should().Be(FlowDirection.LeftToRight);
    }

    [StaFact]
    public void ButtonIcon_KeepsTheButtonsOwnContentTemplate()
    {
        // Arrange
        var own = new DataTemplate();
        var button = new Button { Content = "OK", ContentTemplate = own };

        // Act
        DialogFooter.SetButtonIcon(button, DialogButtonIcons.Ok);

        // Assert
        button.ContentTemplate.Should().BeSameAs(own);
    }

    [StaFact]
    public void ButtonIcon_Cleared_RemovesTheIconTemplate()
    {
        // Arrange
        var button = new Button { Content = "OK" };
        DialogFooter.SetButtonIcon(button, DialogButtonIcons.Ok);

        // Act
        DialogFooter.SetButtonIcon(button, value: null);

        // Assert
        button.ContentTemplate.Should().BeNull();
    }

    [StaFact]
    public void DefaultShowButtonIcons_IsWhereANewFooterStarts_AndItsOwnValueWins()
    {
        var before = DialogFooter.DefaultShowButtonIcons;

        try
        {
            // Act
            DialogFooter.DefaultShowButtonIcons = true;
            var footer = new DialogFooter();
            var own = new DialogFooter { ShowButtonIcons = false };

            // Assert
            footer.ShowButtonIcons.Should().BeTrue();
            own.ShowButtonIcons.Should().BeFalse();
        }
        finally
        {
            DialogFooter.DefaultShowButtonIcons = before;
        }
    }

    private static Viewbox ButtonIconOf(Button button)
    {
        // Let the bindings that look up the button resolve, as they do in a running application.
        Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.Background);
        return FindDescendants<Viewbox>(button).Single();
    }

    private static IEnumerable<T> FindDescendants<T>(DependencyObject parent)
        where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T match)
            {
                yield return match;
            }

            foreach (var descendant in FindDescendants<T>(child))
            {
                yield return descendant;
            }
        }
    }

    [StaFact]
    public void Footer_ShowsItsButtonsAsButtonsToUiAutomation()
    {
        // Arrange
        var footer = CreateFooter(
            AtcLook.Classic,
            new Button { Content = "OK" },
            new Button { Content = "Cancel" });

        // Act
        var peer = System.Windows.Automation.Peers.UIElementAutomationPeer.CreatePeerForElement(footer);
        var children = peer.GetChildren();

        // Assert: a group of buttons, not a list of data items that hide them
        peer.Should().BeOfType<Atc.Wpf.Theming.Automation.Peers.DialogFooterAutomationPeer>();
        peer.GetAutomationControlType().Should().Be(System.Windows.Automation.Peers.AutomationControlType.Group);
        children.Select(c => c.GetAutomationControlType()).Should().Equal(
            System.Windows.Automation.Peers.AutomationControlType.Button,
            System.Windows.Automation.Peers.AutomationControlType.Button);
        children.Select(c => c.GetName()).Should().Equal("OK", "Cancel");
        children[0].GetPattern(System.Windows.Automation.Peers.PatternInterface.Invoke).Should().NotBeNull();
    }

    private static DialogFooter CreateFooter(
        AtcLook look,
        params UIElement[] children)
    {
        var footer = new DialogFooter();

        if (look == AtcLook.Classic)
        {
            footer.Style = (Style)((ResourceDictionary)Application.LoadComponent(
                new Uri("/Atc.Wpf.Theming;component/Themes/Dialogs/DialogFooter.xaml", UriKind.Relative)))["AtcApps.Styles.DialogFooter"];
        }
        else
        {
            // The whole Fluent dictionary, for the sizes and brushes its style takes as dynamic resources, and the
            // Fluent buttons.
            _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
            footer.Resources = new ResourceDictionary { Source = AtcLooks.GetThemingDictionary(AtcLook.Fluent) };
            footer.Style = Assert.IsType<Style>(footer.Resources["AtcApps.Styles.DialogFooter"]);
        }

        foreach (var child in children)
        {
            footer.Items.Add(child);
        }

        footer.ApplyTemplate();
        footer.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        footer.Arrange(new Rect(footer.DesiredSize));
        return footer;
    }
}