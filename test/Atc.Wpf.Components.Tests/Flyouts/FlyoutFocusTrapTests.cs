namespace Atc.Wpf.Components.Tests.Flyouts;

/// <summary>
/// An open <see cref="Flyout"/> keeps Tab inside: it moves to the next control the user can reach, never to one in a
/// collapsed panel (where focus can't go, which left Tab stuck), and in the order of <c>TabIndex</c>.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class FlyoutFocusTrapTests
{
    [StaFact]
    public void Tab_SkipsAButtonInACollapsedPanel()
    {
        // Arrange
        using var sut = FlyoutWindow.Show();
        var first = new Button { Content = "First" };
        var last = new Button { Content = "Last" };
        var collapsed = new StackPanel { Visibility = Visibility.Collapsed };
        collapsed.Children.Add(new Button { Content = "Hidden" });
        var content = new StackPanel();
        content.Children.Add(first);
        content.Children.Add(collapsed);
        content.Children.Add(last);
        Open(sut.Host, content);
        Assert.True(FlyoutWindow.WaitUntil(() => first.Focus() && first.IsKeyboardFocused), "The first button did not get the focus.");

        // Act
        var handled = KeyPress.Send(first, Key.Tab);

        // Assert
        Assert.True(handled);
        Assert.True(last.IsKeyboardFocused, "Tab did not move to the next reachable button.");
    }

    [StaFact]
    public void Tab_FollowsTabIndex()
    {
        // Arrange
        using var sut = FlyoutWindow.Show();
        var second = new Button { Content = "Second", TabIndex = 2 };
        var first = new Button { Content = "First", TabIndex = 1 };
        var third = new Button { Content = "Third", TabIndex = 3 };
        var content = new StackPanel();
        content.Children.Add(second);
        content.Children.Add(first);
        content.Children.Add(third);
        Open(sut.Host, content);
        Assert.True(FlyoutWindow.WaitUntil(() => first.Focus() && first.IsKeyboardFocused), "The first button did not get the focus.");

        // Act
        KeyPress.Send(first, Key.Tab);

        // Assert
        Assert.True(second.IsKeyboardFocused, "Tab did not follow TabIndex.");
    }

    [StaFact]
    public void Tab_SkipsAPanelThatTakesNoTabs()
    {
        // Arrange
        using var sut = FlyoutWindow.Show();
        var first = new Button { Content = "First" };
        var last = new Button { Content = "Last" };
        var noTabs = new StackPanel();
        KeyboardNavigation.SetTabNavigation(noTabs, KeyboardNavigationMode.None);
        noTabs.Children.Add(new Button { Content = "Not by Tab" });
        var content = new StackPanel();
        content.Children.Add(first);
        content.Children.Add(noTabs);
        content.Children.Add(last);
        Open(sut.Host, content);
        Assert.True(FlyoutWindow.WaitUntil(() => first.Focus() && first.IsKeyboardFocused), "The first button did not get the focus.");

        // Act
        KeyPress.Send(first, Key.Tab);

        // Assert
        Assert.True(last.IsKeyboardFocused, "Tab went into a panel that takes no tabs.");
    }

    private static void Open(
        FlyoutHost host,
        object content)
    {
        var flyout = new Flyout { Header = "Settings", Content = content };
        host.Items.Add(flyout);
        host.OpenFlyout(flyout);
        Assert.True(FlyoutWindow.WaitUntil(() => flyout.IsLoaded && flyout.ActualHeight > 0), "The flyout did not open.");
    }
}