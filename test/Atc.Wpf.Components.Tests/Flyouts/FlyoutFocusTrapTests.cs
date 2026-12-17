namespace Atc.Wpf.Components.Tests.Flyouts;

/// <summary>
/// An open <see cref="Flyout"/> keeps Tab inside: it moves to the next control the user can reach, never to one in a
/// collapsed panel (where focus can't go, which left Tab stuck), and in the order of <c>TabIndex</c>.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class FlyoutFocusTrapTests
{
    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Tab_SkipsAButtonInACollapsedPanel(AtcLook look)
    {
        // Arrange
        using var sut = FlyoutWindow.Show(look: look);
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

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Tab_FollowsTabIndex(AtcLook look)
    {
        // Arrange
        using var sut = FlyoutWindow.Show(look: look);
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

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Tab_SkipsAPanelThatTakesNoTabs(AtcLook look)
    {
        // Arrange
        using var sut = FlyoutWindow.Show(look: look);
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

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Tab_InALargeFlyout_LooksOnlyNearTheFocusedElement(AtcLook look)
    {
        // Arrange: 100 groups of 10 buttons
        using var sut = FlyoutWindow.Show(look: look);
        var groups = new List<CountingPanel>();
        var content = new StackPanel();

        for (var i = 0; i < 100; i++)
        {
            var group = new CountingPanel { Orientation = Orientation.Horizontal };

            for (var j = 0; j < 10; j++)
            {
                group.Children.Add(new Button { Content = $"{i}.{j}" });
            }

            groups.Add(group);
            content.Children.Add(group);
        }

        Open(sut.Host, content);
        var first = (Button)groups[0].Children[0];
        Assert.True(FlyoutWindow.WaitUntil(() => first.Focus() && first.IsKeyboardFocused), "The first button did not get the focus.");
        FlyoutWindow.Pump();
        groups.ForEach(x => x.Reads = 0);

        // Act
        var handled = KeyPress.Send(first, Key.Tab);

        // Assert: the next button got the focus without a walk through the other 99 groups
        Assert.True(handled);
        Assert.True(groups[0].Children[1].IsKeyboardFocused, "Tab did not move to the next button.");
        var visited = groups.Count(x => x.Reads > 0);
        Assert.True(visited <= 2, $"Tab looked into {visited} of the {groups.Count} groups.");
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Tab_FromTheFlyoutItself_MovesIntoItsContent(AtcLook look)
    {
        // Arrange
        using var sut = FlyoutWindow.Show(look: look);
        var only = new Button { Content = "Only" };
        var content = new StackPanel();
        content.Children.Add(only);
        var flyout = Open(sut.Host, content);
        Assert.True(FlyoutWindow.WaitUntil(() => flyout.Focus() && flyout.IsKeyboardFocused), "The flyout did not get the focus.");

        // Act
        var handled = KeyPress.Send(flyout, Key.Tab);

        // Assert
        Assert.True(handled);
        Assert.True(flyout.IsKeyboardFocusWithin && !flyout.IsKeyboardFocused, "Tab did not move into the flyout.");
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Tab_FromTheLastElement_WrapsToTheFirst(AtcLook look)
    {
        // Arrange
        using var sut = FlyoutWindow.Show(look: look);
        var first = new Button { Content = "First", TabIndex = 1 };
        var last = new Button { Content = "Last", TabIndex = 2 };
        var content = new StackPanel();
        content.Children.Add(first);
        content.Children.Add(last);
        var flyout = Open(sut.Host, content);
        Assert.True(FlyoutWindow.WaitUntil(() => last.Focus() && last.IsKeyboardFocused), "The last button did not get the focus.");

        // Act
        KeyPress.Send(last, Key.Tab);

        // Assert: still inside the flyout, never on the page under it
        Assert.True(flyout.IsKeyboardFocusWithin, "Tab left the flyout.");
        Assert.False(sut.PageButton.IsKeyboardFocused);
        Assert.False(last.IsKeyboardFocused, "Tab stayed on the last button.");
    }

    private static Flyout Open(
        FlyoutHost host,
        object content)
    {
        var flyout = new Flyout { Header = "Settings", Content = content };
        host.Items.Add(flyout);
        host.OpenFlyout(flyout);
        Assert.True(FlyoutWindow.WaitUntil(() => flyout.IsLoaded && flyout.ActualHeight > 0), "The flyout did not open.");
        return flyout;
    }

    /// <summary>
    /// A panel that counts how often its children are looked at.
    /// </summary>
    private sealed class CountingPanel : StackPanel
    {
        public int Reads { get; set; }

        protected override int VisualChildrenCount
        {
            get
            {
                Reads++;
                return base.VisualChildrenCount;
            }
        }

        protected override Visual GetVisualChild(int index)
        {
            Reads++;
            return base.GetVisualChild(index);
        }
    }
}