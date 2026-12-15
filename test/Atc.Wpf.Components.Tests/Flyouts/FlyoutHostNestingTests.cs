namespace Atc.Wpf.Components.Tests.Flyouts;

/// <summary>
/// A <see cref="FlyoutHost"/> says why it refuses a flyout past <see cref="FlyoutHost.MaxNestingDepth"/>, and keeps
/// track of its open flyouts while it is unloaded (another tab, moved in its window).
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class FlyoutHostNestingTests
{
    [StaFact]
    public void AFlyoutPastTheMaxNestingDepth_IsRefusedWithATraceWarning()
    {
        // Arrange
        var host = UntemplatedFlyouts.Apply(new FlyoutHost { MaxNestingDepth = 1 });
        var service = new FlyoutService(host);
        _ = service.ShowAsync("First", new TextBlock());
        using var capture = TraceCapture.Start();

        // Act
        var second = service.ShowAsync("Second", new TextBlock());

        // Assert
        Assert.True(second.IsCompleted);
        Assert.Equal(1, capture.Count(nameof(FlyoutHost.MaxNestingDepth)));

        service.CloseAllFlyouts();
    }

    [StaFact]
    public void OpenFlyout_PastTheMaxNestingDepth_IsRefusedWithATraceWarning()
    {
        // Arrange
        var host = UntemplatedFlyouts.Apply(new FlyoutHost { MaxNestingDepth = 1 });
        var first = new Flyout();
        var second = new Flyout();
        host.Items.Add(first);
        host.Items.Add(second);
        Assert.True(host.OpenFlyout(first));
        using var capture = TraceCapture.Start();

        // Act
        var opened = host.OpenFlyout(second);

        // Assert
        Assert.False(opened);
        Assert.Equal(1, capture.Count(nameof(FlyoutHost.MaxNestingDepth)));
    }

    [StaFact]
    public void Unloading_KeepsTheFlyoutsThatStayOpen()
    {
        // Arrange
        using var sut = FlyoutWindow.Show();
        var flyout = Open(sut.Host);
        var root = (Grid)sut.Window.Content;

        // Act
        root.Children.Remove(sut.Host);
        Assert.True(FlyoutWindow.WaitUntil(() => !sut.Host.IsLoaded), "The host did not unload.");

        // Assert
        Assert.True(flyout.IsOpen);
        Assert.Equal(1, sut.Host.OpenFlyoutCount);
        Assert.True(sut.Host.IsAnyFlyoutOpen);
        Assert.Same(flyout, sut.Host.TopFlyout);
    }

    [StaFact]
    public void AFlyoutClosedWhileTheHostWasUnloaded_IsNoLongerCountedWhenItLoads()
    {
        // Arrange
        using var sut = FlyoutWindow.Show();
        var flyout = Open(sut.Host);
        var root = (Grid)sut.Window.Content;
        root.Children.Remove(sut.Host);
        Assert.True(FlyoutWindow.WaitUntil(() => !sut.Host.IsLoaded), "The host did not unload.");

        // Act
        flyout.IsOpen = false;
        root.Children.Add(sut.Host);
        Assert.True(FlyoutWindow.WaitUntil(() => sut.Host.IsLoaded), "The host did not load again.");

        // Assert
        Assert.Equal(0, sut.Host.OpenFlyoutCount);
        Assert.False(sut.Host.IsAnyFlyoutOpen);
        Assert.Null(sut.Host.TopFlyout);
    }

    [StaFact]
    public void AFlyoutClosedWhileTheHostIsUnloaded_IsNoLongerCountedAtOnce()
    {
        // Arrange
        using var sut = FlyoutWindow.Show();
        var flyout = Open(sut.Host);
        var root = (Grid)sut.Window.Content;
        root.Children.Remove(sut.Host);
        Assert.True(FlyoutWindow.WaitUntil(() => !sut.Host.IsLoaded), "The host did not unload.");

        // Act
        flyout.IsOpen = false;

        // Assert
        Assert.True(FlyoutWindow.WaitUntil(() => sut.Host.OpenFlyoutCount == 0), "The closed flyout is still counted.");
        Assert.False(sut.Host.IsAnyFlyoutOpen);
        Assert.Null(sut.Host.TopFlyout);
        Assert.False(sut.Host.IsLoaded);
    }

    [StaFact]
    public void AFlyoutOpenedWhileTheHostIsUnloaded_IsCounted()
    {
        // Arrange
        using var sut = FlyoutWindow.Show();
        var flyout = new Flyout { Header = "Settings", Content = new Button { Content = "Inside" } };
        sut.Host.Items.Add(flyout);
        var root = (Grid)sut.Window.Content;
        root.Children.Remove(sut.Host);
        Assert.True(FlyoutWindow.WaitUntil(() => !sut.Host.IsLoaded), "The host did not unload.");

        // Act
        flyout.IsOpen = true;

        // Assert
        Assert.Equal(1, sut.Host.OpenFlyoutCount);
        Assert.Same(flyout, sut.Host.TopFlyout);

        flyout.IsOpen = false;
    }

    private static Flyout Open(FlyoutHost host)
    {
        var flyout = new Flyout { Header = "Settings", Content = new Button { Content = "Inside" } };
        host.Items.Add(flyout);
        Assert.True(host.OpenFlyout(flyout));
        Assert.True(FlyoutWindow.WaitUntil(() => flyout.IsLoaded && flyout.ActualHeight > 0), "The flyout did not open.");
        return flyout;
    }
}