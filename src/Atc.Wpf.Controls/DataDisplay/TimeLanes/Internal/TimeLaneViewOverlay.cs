#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// The one playhead and now line of a <see cref="TimeLaneView"/>, over the time column of all its lanes. It is an
/// element of its own, so a moving playhead redraws two lines and not the lanes.
/// </summary>
internal sealed class TimeLaneViewOverlay : FrameworkElement
{
    private readonly TimeLaneView view;

    /// <summary>
    /// Initializes a new instance of the <see cref="TimeLaneViewOverlay"/> class.
    /// </summary>
    /// <param name="view">The view whose playhead and now line it draws.</param>
    public TimeLaneViewOverlay(TimeLaneView view)
    {
        this.view = view;
        IsHitTestVisible = false;
        SnapsToDevicePixels = true;
    }

    /// <summary>
    /// Gets how many times the overlay was drawn, for tests.
    /// </summary>
    internal int RenderCount { get; private set; }

    /// <inheritdoc />
    protected override void OnRender(DrawingContext drawingContext)
    {
        RenderCount++;

        if (view.Viewport is not { } current)
        {
            return;
        }

        var scale = new TimeLaneScale(
            current.VisibleStart,
            current.VisibleEnd,
            ActualWidth,
            VisualTreeHelper.GetDpi(this).PixelsPerDip);

        TimeLaneOverlay.Draw(
            drawingContext,
            scale,
            ActualHeight,
            view.Position,
            view.PlayheadBrush ?? TimeLane.FallbackPlayheadBrush,
            view.Now,
            view.NowBrush ?? TimeLane.FallbackNowBrush);
    }

    /// <inheritdoc />
    protected override void OnDpiChanged(
        DpiScale oldDpi,
        DpiScale newDpi)
    {
        base.OnDpiChanged(oldDpi, newDpi);
        InvalidateVisual();
    }
}