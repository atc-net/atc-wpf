namespace Atc.Wpf.Theming.Tests.Controls;

/// <summary>
/// <see cref="DialogFooter"/>: the buttons in a centered row with the spacing between the visible ones, and the
/// minimum width and padding for buttons that do not set their own.
/// </summary>
public sealed class DialogFooterTests
{
    [StaFact]
    public void Footer_SpacesTheVisibleChildrenAndSkipsCollapsedOnes()
    {
        // Arrange
        var footer = CreateFooter(
            new Button { Width = 50, Height = 20 },
            new Button { Width = 50, Height = 20, Visibility = Visibility.Collapsed },
            new Button { Width = 50, Height = 20 });

        // Act
        footer.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));

        // Assert: padding 15 + 50 + spacing 10 + 50 + padding 15
        footer.DesiredSize.Width.Should().Be(140);
    }

    [StaFact]
    public void Footer_SpacingCanBeChanged()
    {
        // Arrange
        var footer = CreateFooter(
            new Button { Width = 50, Height = 20 },
            new Button { Width = 50, Height = 20 });
        footer.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));

        // Act
        footer.Spacing = 30;
        footer.UpdateLayout();

        // Assert
        footer.DesiredSize.Width.Should().Be(160);
    }

    [StaFact]
    public void Footer_GivesButtonsWithoutTheirOwnSizeTheMinimumWidthAndPadding()
    {
        // Arrange
        var plain = new Button { Content = "Close" };
        var ownMinWidth = new Button { Content = "OK", MinWidth = 120, Padding = new Thickness(4) };
        var ownWidth = new Button { Content = "Cancel", Width = 100 };

        // Act
        CreateFooter(plain, ownMinWidth, ownWidth);

        // Assert
        plain.MinWidth.Should().Be(90);
        plain.Padding.Should().Be(new Thickness(12, 0, 12, 0));
        ownMinWidth.MinWidth.Should().Be(120);
        ownMinWidth.Padding.Should().Be(new Thickness(4));
        ownWidth.MinWidth.Should().Be(0);
    }

    [StaFact]
    public void Footer_KeepsANonButtonChildAsItIs()
    {
        // Arrange
        var child = new TextBlock { Text = "button bar" };

        // Act
        var footer = CreateFooter(child);

        // Assert
        footer.ItemContainerGenerator.ContainerFromIndex(0).Should().BeSameAs(child);
        child.Parent.Should().BeSameAs(footer);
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

    [StaFact]
    public void ButtonIcon_IsHiddenByDefault_AndTheContentStaysTheText()
    {
        // Arrange
        var button = new Button { Content = "OK" };
        DialogFooter.SetButtonIcon(button, DialogButtonIcons.Ok);

        // Act
        CreateFooter(button);

        // Assert
        button.Content.Should().Be("OK");
        ButtonIconOf(button).Visibility.Should().Be(Visibility.Collapsed);
    }

    [StaFact]
    public void ButtonIcon_WithShowButtonIcons_IsShownBeforeTheText()
    {
        // Arrange
        var button = new Button { Content = "OK" };
        DialogFooter.SetButtonIcon(button, DialogButtonIcons.Ok);
        var footer = CreateFooter(button);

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

    private static DialogFooter CreateFooter(params UIElement[] children)
    {
        var style = (Style)((ResourceDictionary)Application.LoadComponent(
            new Uri("/Atc.Wpf.Theming;component/Themes/Dialogs/DialogFooter.xaml", UriKind.Relative)))["AtcApps.Styles.DialogFooter"];
        var footer = new DialogFooter { Style = style };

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