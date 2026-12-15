namespace Atc.Wpf.Tests.Behaviors;

public sealed class MouseEventToCommandBehaviorTests
{
    [StaFact]
    public void LeftDoubleClickCommand_ExecutesOnlyWhenClickCountIsTwo()
    {
        // Arrange
        var element = new Border();
        var command = new CountingCommand();
        MouseEventToCommandBehavior.SetLeftDoubleClickCommand(element, command);

        // Act
        RaiseMouseDown(element, UIElement.PreviewMouseLeftButtonDownEvent, MouseButton.Left, clickCount: 1);
        var afterSingleClick = command.ExecuteCount;
        RaiseMouseDown(element, UIElement.PreviewMouseLeftButtonDownEvent, MouseButton.Left, clickCount: 2);

        // Assert
        Assert.Equal(0, afterSingleClick);
        Assert.Equal(1, command.ExecuteCount);
    }

    [StaFact]
    public void LeftDoubleClickCommand_TwoQuickSingleClicksDoNotExecute()
    {
        // Arrange
        var element = new Border();
        var command = new CountingCommand();
        MouseEventToCommandBehavior.SetLeftDoubleClickCommand(element, command);

        // Act
        RaiseMouseDown(element, UIElement.PreviewMouseLeftButtonDownEvent, MouseButton.Left, clickCount: 1);
        RaiseMouseDown(element, UIElement.PreviewMouseLeftButtonDownEvent, MouseButton.Left, clickCount: 1);

        // Assert
        Assert.Equal(0, command.ExecuteCount);
    }

    [StaFact]
    public void RightDoubleClickCommand_ExecutesOnlyWhenClickCountIsTwo()
    {
        // Arrange
        var element = new Border();
        var command = new CountingCommand();
        MouseEventToCommandBehavior.SetRightDoubleClickCommand(element, command);

        // Act
        RaiseMouseDown(element, UIElement.PreviewMouseRightButtonDownEvent, MouseButton.Right, clickCount: 1);
        var afterSingleClick = command.ExecuteCount;
        RaiseMouseDown(element, UIElement.PreviewMouseRightButtonDownEvent, MouseButton.Right, clickCount: 2);

        // Assert
        Assert.Equal(0, afterSingleClick);
        Assert.Equal(1, command.ExecuteCount);
    }

    [StaFact]
    public void RightDoubleClickCommand_LeftClickFollowedByRightClickDoesNotExecute()
    {
        // Arrange
        var element = new Border();
        var leftCommand = new CountingCommand();
        var rightCommand = new CountingCommand();
        MouseEventToCommandBehavior.SetLeftDoubleClickCommand(element, leftCommand);
        MouseEventToCommandBehavior.SetRightDoubleClickCommand(element, rightCommand);

        // Act
        RaiseMouseDown(element, UIElement.PreviewMouseLeftButtonDownEvent, MouseButton.Left, clickCount: 1);
        RaiseMouseDown(element, UIElement.PreviewMouseRightButtonDownEvent, MouseButton.Right, clickCount: 1);

        // Assert
        Assert.Equal(0, leftCommand.ExecuteCount);
        Assert.Equal(0, rightCommand.ExecuteCount);
    }

    [StaFact]
    public void LeftClickCommand_PressAndRelease_ExecutesOnce()
    {
        // Arrange
        var element = new Border();
        var command = new CountingCommand();
        MouseEventToCommandBehavior.SetLeftClickCommand(element, command);

        // Act
        RaiseMouseDown(element, UIElement.PreviewMouseLeftButtonDownEvent, MouseButton.Left, clickCount: 1);
        var afterPress = command.ExecuteCount;
        RaiseMouseDown(element, UIElement.PreviewMouseLeftButtonUpEvent, MouseButton.Left, clickCount: 1);

        // Assert
        Assert.Equal(0, afterPress);
        Assert.Equal(1, command.ExecuteCount);
    }

    [StaFact]
    public void LeftClickCommand_DoubleClick_RunsTheClickOnceAndTheDoubleClickOnce()
    {
        // Arrange
        var element = new Border();
        var clickCommand = new CountingCommand();
        var doubleClickCommand = new CountingCommand();
        MouseEventToCommandBehavior.SetLeftClickCommand(element, clickCommand);
        MouseEventToCommandBehavior.SetLeftDoubleClickCommand(element, doubleClickCommand);

        // Act
        RaiseMouseDown(element, UIElement.PreviewMouseLeftButtonDownEvent, MouseButton.Left, clickCount: 1);
        RaiseMouseDown(element, UIElement.PreviewMouseLeftButtonUpEvent, MouseButton.Left, clickCount: 1);
        RaiseMouseDown(element, UIElement.PreviewMouseLeftButtonDownEvent, MouseButton.Left, clickCount: 2);
        RaiseMouseDown(element, UIElement.PreviewMouseLeftButtonUpEvent, MouseButton.Left, clickCount: 2);

        // Assert
        Assert.Equal(1, clickCommand.ExecuteCount);
        Assert.Equal(1, doubleClickCommand.ExecuteCount);
    }

    [StaFact]
    public void LeftClickCommand_PressThatLeavesTheElement_DoesNotExecute()
    {
        // Arrange
        var element = new Border();
        var command = new CountingCommand();
        MouseEventToCommandBehavior.SetLeftClickCommand(element, command);

        // Act
        RaiseMouseDown(element, UIElement.PreviewMouseLeftButtonDownEvent, MouseButton.Left, clickCount: 1);
        element.RaiseEvent(new MouseEventArgs(Mouse.PrimaryDevice, timestamp: 0) { RoutedEvent = UIElement.MouseLeaveEvent });
        RaiseMouseDown(element, UIElement.PreviewMouseLeftButtonUpEvent, MouseButton.Left, clickCount: 1);

        // Assert
        Assert.Equal(0, command.ExecuteCount);
    }

    [StaFact]
    public void LeftClickCommand_ReleaseWithoutPress_DoesNotExecute()
    {
        // Arrange
        var element = new Border();
        var command = new CountingCommand();
        MouseEventToCommandBehavior.SetLeftClickCommand(element, command);

        // Act
        RaiseMouseDown(element, UIElement.PreviewMouseLeftButtonUpEvent, MouseButton.Left, clickCount: 1);

        // Assert
        Assert.Equal(0, command.ExecuteCount);
    }

    [StaFact]
    public void RightClickCommand_PressAndRelease_ExecutesOnce()
    {
        // Arrange
        var element = new Border();
        var command = new CountingCommand();
        MouseEventToCommandBehavior.SetRightClickCommand(element, command);

        // Act
        RaiseMouseDown(element, UIElement.PreviewMouseRightButtonDownEvent, MouseButton.Right, clickCount: 1);
        var afterPress = command.ExecuteCount;
        RaiseMouseDown(element, UIElement.PreviewMouseRightButtonUpEvent, MouseButton.Right, clickCount: 1);

        // Assert
        Assert.Equal(0, afterPress);
        Assert.Equal(1, command.ExecuteCount);
    }

    [StaFact]
    public void LeftClickCommand_ReleaseFurtherAwayThanTheDragDistance_DoesNotExecute()
    {
        // Arrange
        var (element, source) = HostedElement();
        using var _ = source;
        var command = new CountingCommand();
        MouseEventToCommandBehavior.SetLeftClickCommand(element, command);

        // Act: the element moves under the pointer, so the release is further from the press than a drag starts.
        RaiseMouseDown(element, UIElement.PreviewMouseLeftButtonDownEvent, MouseButton.Left, clickCount: 1);
        MoveElement(element, SystemParameters.MinimumHorizontalDragDistance + 1);
        RaiseMouseDown(element, UIElement.PreviewMouseLeftButtonUpEvent, MouseButton.Left, clickCount: 1);

        // Assert
        Assert.Equal(0, command.ExecuteCount);
    }

    [StaFact]
    public void LeftClickCommand_ReleaseWithinTheDragDistance_Executes()
    {
        // Arrange
        var (element, source) = HostedElement();
        using var _ = source;
        var command = new CountingCommand();
        MouseEventToCommandBehavior.SetLeftClickCommand(element, command);

        // Act
        RaiseMouseDown(element, UIElement.PreviewMouseLeftButtonDownEvent, MouseButton.Left, clickCount: 1);
        MoveElement(element, SystemParameters.MinimumHorizontalDragDistance - 1);
        RaiseMouseDown(element, UIElement.PreviewMouseLeftButtonUpEvent, MouseButton.Left, clickCount: 1);

        // Assert
        Assert.Equal(1, command.ExecuteCount);
    }

    [StaFact]
    public void RightClickCommand_ReleaseFurtherAwayThanTheDragDistance_DoesNotExecute()
    {
        // Arrange
        var (element, source) = HostedElement();
        using var _ = source;
        var command = new CountingCommand();
        MouseEventToCommandBehavior.SetRightClickCommand(element, command);

        // Act
        RaiseMouseDown(element, UIElement.PreviewMouseRightButtonDownEvent, MouseButton.Right, clickCount: 1);
        MoveElement(element, SystemParameters.MinimumHorizontalDragDistance + 1);
        RaiseMouseDown(element, UIElement.PreviewMouseRightButtonUpEvent, MouseButton.Right, clickCount: 1);

        // Assert
        Assert.Equal(0, command.ExecuteCount);
    }

    /// <summary>
    /// An element in a window, so the mouse's position relative to it can change: moving the element moves the
    /// position as moving the pointer would.
    /// </summary>
    private static (Border Element, HwndSource Source) HostedElement()
    {
        var element = new Border
        {
            Width = 100,
            Height = 100,
            Background = Brushes.Transparent,
            RenderTransform = new TranslateTransform(),
        };

        var source = new HwndSource(new HwndSourceParameters("ClickTestHost") { Width = 200, Height = 200, WindowStyle = 0 })
        {
            RootVisual = new Grid { Children = { element } },
        };

        element.UpdateLayout();
        return (element, source);
    }

    private static void MoveElement(
        Border element,
        double distance)
    {
        ((TranslateTransform)element.RenderTransform).X += distance;
        element.UpdateLayout();
    }

    private static void RaiseMouseDown(
        UIElement element,
        RoutedEvent routedEvent,
        MouseButton button,
        int clickCount)
    {
        var args = new MouseButtonEventArgs(Mouse.PrimaryDevice, timestamp: 0, button)
        {
            RoutedEvent = routedEvent,
        };

        typeof(MouseButtonEventArgs)
            .GetProperty(nameof(MouseButtonEventArgs.ClickCount))!
            .SetValue(args, clickCount);

        element.RaiseEvent(args);
    }

    private sealed class CountingCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add
            {
                // Not needed for the tests.
            }

            remove
            {
                // Not needed for the tests.
            }
        }

        public int ExecuteCount { get; private set; }

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter) => ExecuteCount++;
    }
}