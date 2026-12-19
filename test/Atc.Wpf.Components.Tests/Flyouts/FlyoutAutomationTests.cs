namespace Atc.Wpf.Components.Tests.Flyouts;

/// <summary>
/// UI Automation sees a <see cref="FlyoutHost"/> as the layer of its open flyouts, and each <see cref="Flyout"/>
/// as a pane named after its header, not as data items of a list named after their content.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class FlyoutAutomationTests
{
    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void OpenFlyout_IsAPaneNamedAfterItsHeader_HoldingItsContent(
        AtcLook look)
    {
        // Arrange
        using var sut = FlyoutWindow.Show(look: look);
        var flyout = Open(sut.Host, "Settings", new Button { Content = "Inside" });

        // Act
        var hostPeer = UIElementAutomationPeer.CreatePeerForElement(sut.Host);
        var children = hostPeer.GetChildren();

        // Assert: the host is only a layer; the flyout is a pane, and the button in it is a button
        Assert.IsType<FlyoutHostAutomationPeer>(hostPeer);
        Assert.False(hostPeer.IsControlElement());
        var flyoutPeer = Assert.IsType<FlyoutAutomationPeer>(Assert.Single(children));
        Assert.Same(flyout, flyoutPeer.Owner);
        Assert.Equal(AutomationControlType.Pane, flyoutPeer.GetAutomationControlType());
        Assert.Equal("Settings", flyoutPeer.GetName());
        var inside = Assert.Single(Descendants(flyoutPeer), x => x.GetName() == "Inside" && x.GetAutomationControlType() == AutomationControlType.Button);
        Assert.NotNull(inside.GetPattern(PatternInterface.Invoke));
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void ClosedFlyouts_AreLeftOut(AtcLook look)
    {
        // Arrange
        using var sut = FlyoutWindow.Show(look: look);
        sut.Host.Items.Add(new Flyout { Header = "Closed", Content = new Button { Content = "Hidden" } });
        Open(sut.Host, "Open", new Button { Content = "Shown" });

        // Act
        var children = UIElementAutomationPeer.CreatePeerForElement(sut.Host).GetChildren();

        // Assert
        Assert.Equal("Open", Assert.Single(children).GetName());
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void CloseButton_HasANameAndCanBeInvoked(AtcLook look)
    {
        // Arrange
        using var sut = FlyoutWindow.Show(look: look);
        var flyout = Open(sut.Host, "Settings", new Button { Content = "Inside" });

        // Act
        var close = Assert.Single(
            Descendants(UIElementAutomationPeer.CreatePeerForElement(flyout)),
            x => x.GetAutomationId() == "FlyoutClose");

        // Assert
        Assert.Equal(AutomationControlType.Button, close.GetAutomationControlType());
        Assert.Equal(Atc.Wpf.Resources.Word.Close, close.GetName());
        Assert.NotNull(close.GetPattern(PatternInterface.Invoke));
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void AnAutomationName_WinsOverTheHeader(AtcLook look)
    {
        // Arrange
        using var sut = FlyoutWindow.Show(look: look);
        var flyout = new Flyout { Header = "Settings", Content = new Button { Content = "Inside" } };
        System.Windows.Automation.AutomationProperties.SetName(flyout, "Application settings");

        // Act
        Open(sut.Host, flyout);

        // Assert
        Assert.Equal("Application settings", UIElementAutomationPeer.CreatePeerForElement(flyout).GetName());
    }

    private static Flyout Open(
        FlyoutHost host,
        string header,
        object content)
        => Open(host, new Flyout { Header = header, Content = content });

    private static Flyout Open(
        FlyoutHost host,
        Flyout flyout)
    {
        host.Items.Add(flyout);
        host.OpenFlyout(flyout);
        Assert.True(FlyoutWindow.WaitUntil(() => flyout.IsLoaded && flyout.ActualHeight > 0), "The flyout did not open.");
        return flyout;
    }

    private static IEnumerable<AutomationPeer> Descendants(AutomationPeer peer)
    {
        foreach (var child in peer.GetChildren() ?? [])
        {
            yield return child;

            foreach (var descendant in Descendants(child))
            {
                yield return descendant;
            }
        }
    }
}