namespace Atc.Wpf.Components.Tests.Notifications;

/// <summary>
/// A screen reader hears a toast when it appears (its kind, title and message), and its close button has a name.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class ToastNotificationAccessibilityTests
{
    [StaFact]
    public void Announcement_OfAToastContent_IsTheKindTitleAndMessage()
    {
        var text = ToastNotification.GetAnnouncement(
            new ToastNotificationContent(ToastNotificationType.Warning, "Porch", "Connection lost"));

        Assert.Equal($"{Atc.Wpf.Components.Resources.Miscellaneous.NotificationTypeWarning}: Porch. Connection lost", text);
    }

    [Fact]
    public void Announcement_OfAText_IsTheText()
        => Assert.Equal("Saved", ToastNotification.GetAnnouncement("Saved"));

    [Fact]
    public void Announcement_OfOtherContent_IsEmpty()
        => Assert.Equal(string.Empty, ToastNotification.GetAnnouncement(new object()));

    /// <summary>
    /// UI tests find a toast's title and close button as children of the area, so a toast without a click action adds no element between.
    /// </summary>
    [StaFact]
    public void Toast_HasNoAutomationPeerOfItsOwn()
        => Assert.Null(UIElementAutomationPeer.CreatePeerForElement(new ToastNotification { Content = "Saved" }));

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void CloseButton_IsNamedClose(AtcLook look)
    {
        using var host = OffScreenHost.Show(new ToastNotification { Content = "Saved", Width = 300 }, new OffScreenHostOptions { Look = look });

        var close = Assert.Single(host.AutomationPeers(), x => x.GetAutomationId() == "PART_CloseButton");

        Assert.Equal(AutomationControlType.Button, close.GetAutomationControlType());
        Assert.Equal(Atc.Wpf.Resources.Word.Close, close.GetName());
    }
}