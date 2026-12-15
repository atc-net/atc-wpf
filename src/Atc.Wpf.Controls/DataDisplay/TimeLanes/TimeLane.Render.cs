namespace Atc.Wpf.Controls.DataDisplay;

/// <content>
/// Drawing: the data as frozen geometries, the playhead and the now line on a layer of their own.
/// </content>
public sealed partial class TimeLane
{
    /// <inheritdoc />
    protected override void OnRender(DrawingContext drawingContext)
    {
        ArgumentNullException.ThrowIfNull(drawingContext);

        RenderCount++;
        var size = RenderSize;

        // Transparent rather than nothing, so the whole lane takes the mouse.
        drawingContext.DrawRectangle(Brushes.Transparent, pen: null, new Rect(size));

        var timeSize = new Size(TimeWidth, size.Height);
        var scale = Scale(timeSize.Width);

        if (scale.IsEmpty || size.Height <= 0)
        {
            drawing = null;
            RenderOverlay();
            return;
        }

        var current = EnsureDrawing(scale, timeSize);

        // Time starts after the header column; a marker's tip near the edge does not reach into it.
        drawingContext.PushTransform(new TranslateTransform(HeaderColumnWidth, 0));
        drawingContext.PushClip(new RectangleGeometry(new Rect(timeSize)));

        foreach (var (layer, category, geometry) in current.Geometries)
        {
            drawingContext.DrawGeometry(BrushOf(layer, category), pen: null, geometry);
        }

        drawingContext.Pop();
        drawingContext.Pop();
        RenderOverlay();
    }

    private static StreamGeometry RectGeometry(List<Rect> rects)
    {
        var geometry = new StreamGeometry();

        using (var context = geometry.Open())
        {
            foreach (var rect in rects)
            {
                AddRect(context, rect);
            }
        }

        geometry.Freeze();
        return geometry;
    }

    /// <summary>
    /// A line one device pixel wide over the full height, with a small triangle at the band side.
    /// </summary>
    private static StreamGeometry MarkerGeometry(
        List<double> xs,
        double height,
        double pixelsPerDip,
        TimeBandPlacement placement)
    {
        var geometry = new StreamGeometry();
        var half = 0.5 / pixelsPerDip;

        using (var context = geometry.Open())
        {
            foreach (var x in xs)
            {
                AddRect(context, new Rect(x - half, 0, 2 * half, height));

                var baseY = placement == TimeBandPlacement.Bottom ? height : 0;
                var tipY = placement == TimeBandPlacement.Bottom ? height - 5 : 5;
                context.BeginFigure(new Point(x - 3, baseY), isFilled: true, isClosed: true);
                context.LineTo(new Point(x + 3, baseY), isStroked: false, isSmoothJoin: false);
                context.LineTo(new Point(x, tipY), isStroked: false, isSmoothJoin: false);
            }
        }

        geometry.Freeze();
        return geometry;
    }

    private static void AddRect(
        StreamGeometryContext context,
        Rect rect)
    {
        context.BeginFigure(rect.TopLeft, isFilled: true, isClosed: true);
        context.LineTo(rect.TopRight, isStroked: false, isSmoothJoin: false);
        context.LineTo(rect.BottomRight, isStroked: false, isSmoothJoin: false);
        context.LineTo(rect.BottomLeft, isStroked: false, isSmoothJoin: false);
    }

    private TimeLaneScale Scale(double width)
        => Viewport is { } current
            ? new TimeLaneScale(current.VisibleStart, current.VisibleEnd, width, VisualTreeHelper.GetDpi(this).PixelsPerDip)
            : default;

    private TimeLaneValueSettings ValueSettings()
        => new(ValueAggregation, ValueMaximum, ValueScale);

    /// <summary>
    /// The shapes are worked out again only when the window, the size, the DPI, the data or a layout setting changed.
    /// </summary>
    private LaneDrawing EnsureDrawing(
        TimeLaneScale scale,
        Size size)
    {
        EnsureSorted();
        var key = new DrawingKey(
            scale.Start,
            scale.End,
            size,
            scale.PixelsPerDip,
            dataVersion,
            ValueSettings(),
            BandPlacement,
            BandHeight,
            MinimumRangeWidth);

        if (drawing is not null && key == drawingKey)
        {
            return drawing;
        }

        var bandStrip = sortedBands.Items.Count > 0 ? System.Math.Clamp(BandHeight, 0, size.Height) : 0;
        var bandsAtBottom = BandPlacement == TimeBandPlacement.Bottom;
        var bandTop = bandsAtBottom ? size.Height - bandStrip : 0;
        var valueTop = bandsAtBottom ? 0 : bandStrip;
        var valueBottom = bandsAtBottom ? size.Height - bandStrip : size.Height;

        var rangeRects = TimeLaneShapes.Ranges(sortedRanges, scale, MinimumRangeWidth, 0, size.Height);
        var bandRects = TimeLaneShapes.Ranges(sortedBands, scale, MinimumRangeWidth, bandTop, bandStrip);
        var (bars, missing) = TimeLaneShapes.Values(sortedValues, scale, ValueSettings(), valueTop, valueBottom, ref columnBuffer);
        var markerXs = TimeLaneShapes.Markers(sortedMarkers, scale);

        drawing = new LaneDrawing
        {
            Ranges = rangeRects,
            Bands = bandRects,
            Bars = bars,
            Missing = missing,
            Markers = markerXs,
            Geometries = Geometries(rangeRects, bandRects, bars, missing, markerXs, size.Height, scale.PixelsPerDip),
        };
        drawingKey = key;
        LayoutCount++;
        return drawing;
    }

    /// <summary>
    /// The layers bottom to top: ranges, unmeasured blocks, value bars, bands, markers.
    /// </summary>
    private List<(LaneLayer Layer, string Category, Geometry Geometry)> Geometries(
        List<KeyValuePair<string, List<Rect>>> rangeRects,
        List<KeyValuePair<string, List<Rect>>> bandRects,
        List<Rect> bars,
        List<Rect> missing,
        List<KeyValuePair<string, List<double>>> markerXs,
        double height,
        double pixelsPerDip)
    {
        var geometries = new List<(LaneLayer Layer, string Category, Geometry Geometry)>();

        foreach (var (category, rects) in rangeRects)
        {
            geometries.Add((LaneLayer.Range, category, RectGeometry(rects)));
        }

        if (missing.Count > 0)
        {
            geometries.Add((LaneLayer.Missing, string.Empty, RectGeometry(missing)));
        }

        if (bars.Count > 0)
        {
            geometries.Add((LaneLayer.Value, string.Empty, RectGeometry(bars)));
        }

        foreach (var (category, rects) in bandRects)
        {
            geometries.Add((LaneLayer.Band, category, RectGeometry(rects)));
        }

        foreach (var (category, xs) in markerXs)
        {
            geometries.Add((LaneLayer.Marker, category, MarkerGeometry(xs, height, pixelsPerDip, BandPlacement)));
        }

        return geometries;
    }

    /// <summary>
    /// A category's own brush wins over the lane's brush for the layer.
    /// </summary>
    private Brush BrushOf(
        LaneLayer layer,
        string category)
    {
        if (category.Length > 0 &&
            CategoryBrushes is { } map &&
            map.TryGetValue(category, out var own) &&
            own is not null)
        {
            return own;
        }

        return layer switch
        {
            LaneLayer.Range => RangeBrush ?? FallbackRangeBrush,
            LaneLayer.Missing => MissingValueBrush ?? FallbackMissingValueBrush,
            LaneLayer.Value => ValueBrush ?? FallbackValueBrush,
            LaneLayer.Band => BandBrush ?? FallbackBandBrush,
            _ => MarkerBrush ?? FallbackBandBrush,
        };
    }

    /// <summary>
    /// Only the playhead and the now line: a moving playhead does not draw the data again.
    /// </summary>
    private void RenderOverlay()
    {
        OverlayRenderCount++;

        using var context = overlay.RenderOpen();
        var size = new Size(TimeWidth, RenderSize.Height);

        if (!drawsOverlay ||
            size.Height <= 0 ||
            size.Width <= 0)
        {
            return;
        }

        // The layer starts after the header column (its offset); the lines stay inside the time area.
        context.PushClip(new RectangleGeometry(new Rect(size)));
        TimeLaneOverlay.Draw(
            context,
            Scale(size.Width),
            size.Height,
            Position,
            PlayheadBrush ?? FallbackPlayheadBrush,
            Now,
            NowBrush ?? FallbackNowBrush);
        context.Pop();
    }
}