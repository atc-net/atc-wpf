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