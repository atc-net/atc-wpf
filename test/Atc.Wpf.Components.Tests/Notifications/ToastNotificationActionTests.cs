namespace Atc.Wpf.Components.Tests.Notifications;

/// <summary>
/// A toast's action buttons (Undo, Retry, Open) run their action and close the toast without its own click action, and
/// a toast does not expire while the keyboard focus is inside it.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class ToastNotificationActionTests
{
    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Content_WithActions_ShowsAButtonPerActionInOrder(AtcLook look)
    {
        var content = new ToastNotificationContent(ToastNotificationType.Warning, "Upload", "Failed")
        {
            Actions =
            [
                new ToastNotificationAction("Retry", () => { }),
                new ToastNotificationAction("Details", () => { }),
            ],
        };
        using var host = OffScreenHost.Show(new ToastNotification { Content = content, Width = 350 }, new OffScreenHostOptions { Look = look });

        var names = ActionButtons(host).Select(p => p.GetName()).ToList();

        Assert.Equal(["Retry", "Details"], names);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Content_WithoutActions_ShowsOnlyTheCloseButton(AtcLook look)
    {
        var content = new ToastNotificationContent(ToastNotificationType.Information, "Saved", "All changes are saved");
        using var host = OffScreenHost.Show(new ToastNotification { Content = content, Width = 350 }, new OffScreenHostOptions { Look = look });

        Assert.Empty(ActionButtons(host));
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void ActionButton_RunsTheActionAndClosesTheToast_WithoutTheClickAction(
        AtcLook look)
    {
        var ran = 0;
        var clicked = false;
        var content = new ToastNotificationContent(ToastNotificationType.Information, "Deleted", "3 files")
        {
            Actions = [new ToastNotificationAction("Undo", () => ran++)],
        };
        var toast = new ToastNotification { Content = content, Width = 350, ClickAction = () => clicked = true };
        using var host = OffScreenHost.Show(toast, new OffScreenHostOptions { Look = look });

        Invoke(Assert.Single(ActionButtons(host)));
        host.Settle();

        Assert.Equal(1, ran);
        Assert.False(clicked);
        Assert.True(toast.IsClosing);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void ActionButton_OnAClosingToast_DoesNotRunAgain(AtcLook look)
    {
        var ran = 0;
        var content = new ToastNotificationContent(ToastNotificationType.Information, "Deleted", "3 files")
        {
            Actions = [new ToastNotificationAction("Undo", () => ran++)],
        };
        using var host = OffScreenHost.Show(new ToastNotification { Content = content, Width = 350 }, new OffScreenHostOptions { Look = look });
        var undo = Assert.Single(ActionButtons(host));

        Invoke(undo);
        host.Settle();
        Invoke(undo);
        host.Settle();

        Assert.Equal(1, ran);
    }

    [Fact]
    public void Action_WithoutTextOrAction_IsRefused()
    {
        Assert.Throws<ArgumentException>(() => new ToastNotificationAction(" ", () => { }));
        Assert.Throws<ArgumentNullException>(() => new ToastNotificationAction("Undo", null!));
    }

    /// <summary>
    /// A keyboard user who tabs to an action button gets the time to use it.
    /// </summary>
    [StaFact]
    public void WaitForExpiry_KeyboardFocusInside_DoesNotExpireUntilTheFocusLeaves()
    {
        var button = new Button();
        var outside = new Button();
        var toast = new ToastNotification { Content = button };
        var expiry = toast.WaitForExpiryAsync(TimeSpan.FromMilliseconds(100), pauseOnHover: false);

        RaiseFocus(button, Keyboard.GotKeyboardFocusEvent, oldFocus: outside, newFocus: button);
        DispatcherPump.Until(() => expiry.IsCompleted, TimeSpan.FromMilliseconds(400));
        var expiredWhileFocused = expiry.IsCompleted;

        RaiseFocus(button, Keyboard.LostKeyboardFocusEvent, oldFocus: button, newFocus: outside);
        DispatcherPump.Until(() => expiry.IsCompleted, TimeSpan.FromSeconds(2));

        Assert.False(expiredWhileFocused);
        Assert.True(expiry.IsCompleted);
    }

    [StaFact]
    public void WaitForExpiry_FocusMovingInsideTheToast_KeepsItPaused()
    {
        var first = new Button();
        var second = new Button();
        var panel = new StackPanel();
        panel.Children.Add(first);
        panel.Children.Add(second);
        var toast = new ToastNotification { Content = panel };
        var expiry = toast.WaitForExpiryAsync(TimeSpan.FromMilliseconds(100), pauseOnHover: false);

        RaiseFocus(first, Keyboard.GotKeyboardFocusEvent, oldFocus: null, newFocus: first);
        RaiseFocus(first, Keyboard.LostKeyboardFocusEvent, oldFocus: first, newFocus: second);
        RaiseFocus(second, Keyboard.GotKeyboardFocusEvent, oldFocus: first, newFocus: second);
        DispatcherPump.Until(() => expiry.IsCompleted, TimeSpan.FromMilliseconds(400));

        Assert.False(expiry.IsCompleted);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void DuplicateCount_ShowsABadgeOnceTheToastIsMerged(AtcLook look)
    {
        var toast = new ToastNotification
        {
            Content = new ToastNotificationContent(ToastNotificationType.Warning, "Porch", "Connection lost"),
            Width = 350,
        };
        using var host = OffScreenHost.Show(toast, new OffScreenHostOptions { Look = look });
        var badge = host.Find<TextBlock>("PART_DuplicateCount");
        var hiddenAtFirst = badge.Visibility;

        toast.AddDuplicate();
        toast.AddDuplicate();
        host.Settle();

        var culture = CultureInfo.CurrentUICulture;
        Assert.Equal(Visibility.Collapsed, hiddenAtFirst);
        Assert.Equal(Visibility.Visible, badge.Visibility);
        Assert.Equal(3, toast.DuplicateCount);
        Assert.Equal(string.Format(culture, Atc.Wpf.Components.Resources.Miscellaneous.ToastDuplicateBadge1, 3), badge.Text);
        Assert.Equal(string.Format(culture, Atc.Wpf.Components.Resources.Miscellaneous.ToastShownTimes1, 3), AutomationProperties.GetName(badge));
    }

    private static List<AutomationPeer> ActionButtons(OffScreenHost host)
        => host
            .AutomationPeers()
            .Where(p => p is ButtonAutomationPeer { Owner: Button { DataContext: ToastNotificationAction } })
            .ToList();

    private static void Invoke(AutomationPeer peer)
        => ((IInvokeProvider)peer.GetPattern(PatternInterface.Invoke)).Invoke();

    private static void RaiseFocus(
        UIElement target,
        RoutedEvent routedEvent,
        IInputElement? oldFocus,
        IInputElement? newFocus)
        => target.RaiseEvent(new KeyboardFocusChangedEventArgs(Keyboard.PrimaryDevice, 0, oldFocus, newFocus)
        {
            RoutedEvent = routedEvent,
        });
}