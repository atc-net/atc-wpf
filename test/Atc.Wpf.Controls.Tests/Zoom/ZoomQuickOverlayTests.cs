namespace Atc.Wpf.Controls.Tests.Zoom;

[Collection(nameof(PackResourceTestGroup))]
public sealed class ZoomQuickOverlayTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void Show_PutsTheOverlayOverTheZoomBox_AndDismissTakesItAway()
    {
        var zoomBox = new ZoomBox { Content = new Canvas { Width = 800, Height = 600 }, UseAnimations = false };
        var window = ThemedHost.Show(zoomBox, "Styles/Controls.xaml");

        try
        {
            var overlay = ZoomQuickOverlay.Show(zoomBox);

            Assert.NotNull(overlay);
            var layer = AdornerLayer.GetAdornerLayer(zoomBox)!;
            Assert.Contains(overlay, layer.GetAdorners(zoomBox) ?? []);

            overlay.Dismiss();

            Assert.DoesNotContain(overlay, layer.GetAdorners(zoomBox) ?? []);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ARightClick_DismissesTheOverlay()
    {
        var zoomBox = new ZoomBox { Content = new Canvas { Width = 800, Height = 600 }, UseAnimations = false };
        var window = ThemedHost.Show(zoomBox, "Styles/Controls.xaml");

        try
        {
            var overlay = ZoomQuickOverlay.Show(zoomBox)!;

            overlay.RaiseEvent(new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Right)
            {
                RoutedEvent = UIElement.MouseRightButtonDownEvent,
            });

            Assert.DoesNotContain(overlay, AdornerLayer.GetAdornerLayer(zoomBox)!.GetAdorners(zoomBox) ?? []);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Show_OnAZoomBoxWithoutAnAdornerLayer_ReturnsNull()
    {
        var zoomBox = ZoomBoxFactory.CreateTemplated(new Canvas { Width = 800, Height = 600 }, 400, 400);

        Assert.Null(ZoomQuickOverlay.Show(zoomBox));
    }

    [StaFact]
    public void Show_WithoutAZoomBox_Throws()
        => Assert.Throws<ArgumentNullException>(() => ZoomQuickOverlay.Show(null!));
}