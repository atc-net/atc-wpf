namespace Atc.Wpf.Components.Tests.Notifications;

/// <summary>
/// A toast with a click action can be used without a mouse: it takes the focus, Enter and Space run the action
/// and close it, and UI Automation can invoke it.
/// </summary>
public sealed class ToastNotificationClickActionTests
{
    [StaFact]
    public void ClickAction_Set_MakesTheToastATabStop()
    {
        // Arrange & Act
        var toast = new ToastNotification { ClickAction = () => { } };

        // Assert
        Assert.True(toast.Focusable);
        Assert.True(toast.IsTabStop);
    }

    [StaFact]
    public void ClickAction_None_LeavesTheToastOutOfTheTabOrder()
    {
        // Arrange & Act
        var toast = new ToastNotification();

        // Assert
        Assert.False(toast.Focusable);
    }

    [StaFact]
    public void ClickAction_Removed_TakesTheToastOutOfTheTabOrderAgain()
    {
        // Arrange
        var toast = new ToastNotification { ClickAction = () => { } };

        // Act
        toast.ClickAction = null;

        // Assert
        Assert.False(toast.Focusable);
    }

    [StaTheory]
    [InlineData(Key.Enter)]
    [InlineData(Key.Space)]
    public void Key_RunsTheActionOnceAndClosesTheToast(Key key)
    {
        // Arrange
        var count = 0;
        var toast = new ToastNotification { ClickAction = () => count++ };

        // Act
        var handled = KeyPress.Send(toast, key);

        // Assert
        Assert.True(handled);
        Assert.Equal(1, count);
        Assert.True(toast.IsClosing);
    }

    [StaFact]
    public void OtherKey_IsLeftAlone()
    {
        // Arrange
        var count = 0;
        var toast = new ToastNotification { ClickAction = () => count++ };

        // Act
        var handled = KeyPress.Send(toast, Key.A);

        // Assert
        Assert.False(handled);
        Assert.Equal(0, count);
        Assert.False(toast.IsClosing);
    }

    [StaFact]
    public void Enter_WithoutAnAction_IsLeftAlone()
    {
        // Arrange
        var toast = new ToastNotification();

        // Act
        var handled = KeyPress.Send(toast, Key.Enter);

        // Assert
        Assert.False(handled);
        Assert.False(toast.IsClosing);
    }

    [StaFact]
    public void MouseClick_RunsTheActionAndClosesTheToast()
    {
        // Arrange
        var count = 0;
        var toast = new ToastNotification { ClickAction = () => count++ };

        // Act
        toast.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left)
        {
            RoutedEvent = UIElement.MouseLeftButtonDownEvent,
        });

        // Assert
        Assert.Equal(1, count);
        Assert.True(toast.IsClosing);
    }

    [StaFact]
    public void MouseClick_AlreadyHandledByAButtonInside_RunsNothing()
    {
        // Arrange
        var count = 0;
        var toast = new ToastNotification { ClickAction = () => count++ };

        // Act
        toast.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left)
        {
            RoutedEvent = UIElement.MouseLeftButtonDownEvent,
            Handled = true,
        });

        // Assert
        Assert.Equal(0, count);
        Assert.False(toast.IsClosing);
    }

    [StaFact]
    public void Peer_WithAnAction_CanBeInvoked()
    {
        // Arrange
        var count = 0;
        var toast = new ToastNotification
        {
            ClickAction = () => count++,
            Content = "Saved",
        };

        // Act
        var peer = UIElementAutomationPeer.CreatePeerForElement(toast);
        var invoke = peer.GetPattern(PatternInterface.Invoke) as IInvokeProvider;
        invoke?.Invoke();
        DispatcherPump.Until(() => count > 0, TimeSpan.FromSeconds(2));

        // Assert
        Assert.NotNull(invoke);
        Assert.Equal(AutomationControlType.Button, peer.GetAutomationControlType());
        Assert.Equal("Saved", peer.GetName());
        Assert.Equal(1, count);
        Assert.True(toast.IsClosing);
    }

    [StaFact]
    public void Peer_WithoutAnAction_DoesNotExist()
    {
        // Arrange
        var toast = new ToastNotification { Content = "Saved" };

        // Act
        var peer = UIElementAutomationPeer.CreatePeerForElement(toast);

        // Assert
        Assert.Null(peer);
    }
}