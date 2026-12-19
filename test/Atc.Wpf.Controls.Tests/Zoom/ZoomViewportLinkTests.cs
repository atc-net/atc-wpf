namespace Atc.Wpf.Controls.Tests.Zoom;

[Collection(nameof(PackResourceTestGroup))]
public sealed class ZoomViewportLinkTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void Mirror_GivesTheSecondaryTheSameZoomAndOffsets()
    {
        var (primary, secondary) = CreatePair();
        primary.ZoomTo(2d);
        primary.ContentOffsetX = 100;
        primary.ContentOffsetY = 50;

        using var link = ZoomViewportLink.Create(primary, secondary, ViewportLinkMode.Mirror);

        Assert.Equal(2d, secondary.ViewportZoom, 6);
        Assert.Equal(100d, secondary.ContentOffsetX, 6);
        Assert.Equal(50d, secondary.ContentOffsetY, 6);
    }

    [StaFact]
    public void Mirror_FollowsAZoomOfThePrimary()
    {
        var (primary, secondary) = CreatePair();
        using var link = ZoomViewportLink.Create(primary, secondary, ViewportLinkMode.Mirror);

        primary.ZoomAboutPoint(3d, new Point(300, 200));

        Assert.Equal(3d, secondary.ViewportZoom, 6);
        Assert.Equal(primary.ContentOffsetX, secondary.ContentOffsetX, 6);
        Assert.Equal(primary.ContentOffsetY, secondary.ContentOffsetY, 6);
    }

    [StaFact]
    public void FollowPan_CopiesTheOffsets_AndKeepsTheSecondarysZoom()
    {
        var (primary, secondary) = CreatePair();
        secondary.ZoomTo(1.5d);
        var zoom = secondary.ViewportZoom;
        using var link = ZoomViewportLink.Create(primary, secondary, ViewportLinkMode.FollowPan);

        primary.ContentOffsetX = 120;
        primary.ContentOffsetY = 80;

        Assert.Equal(zoom, secondary.ViewportZoom, 6);
        Assert.Equal(120d, secondary.ContentOffsetX, 6);
        Assert.Equal(80d, secondary.ContentOffsetY, 6);
    }

    [StaFact]
    public void Independent_LeavesTheSecondaryAlone()
    {
        var (primary, secondary) = CreatePair();
        secondary.ContentOffsetX = 10;
        secondary.ContentOffsetY = 20;
        using var link = ZoomViewportLink.Create(primary, secondary, ViewportLinkMode.Independent);

        primary.ContentOffsetX = 120;
        primary.ContentOffsetY = 80;

        Assert.Equal(10d, secondary.ContentOffsetX, 6);
        Assert.Equal(20d, secondary.ContentOffsetY, 6);
    }

    [StaFact]
    public void Dispose_Unlinks()
    {
        var (primary, secondary) = CreatePair();
        var link = ZoomViewportLink.Create(primary, secondary, ViewportLinkMode.FollowPan);

        link.Dispose();
        primary.ContentOffsetX = 120;

        Assert.NotEqual(120d, secondary.ContentOffsetX);
    }

    [StaFact]
    public void Create_ThePrimaryAsItsOwnSecondary_Throws()
    {
        var (primary, _) = CreatePair();

        Assert.Throws<ArgumentException>(() => ZoomViewportLink.Create(primary, primary, ViewportLinkMode.Mirror));
    }

    private static (ZoomBox Primary, ZoomBox Secondary) CreatePair()
    {
        var primary = ZoomBoxFactory.CreateTemplated(new Canvas { Width = 800, Height = 600 }, 400, 400);
        var secondary = ZoomBoxFactory.CreateTemplated(new Canvas { Width = 800, Height = 600 }, 400, 400);
        primary.UseAnimations = false;
        secondary.UseAnimations = false;

        // Offsets are kept as given, whatever the zoom.
        primary.ConstraintMode = ZoomConstraintMode.Free;
        secondary.ConstraintMode = ZoomConstraintMode.Free;
        return (primary, secondary);
    }
}