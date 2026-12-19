#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Works out the rectangles a time lane draws for a window: ranges and bands per category, value bars and unmeasured
/// blocks per pixel column, and marker positions. Edges are on device pixels; rectangles of one category that touch
/// are merged, so a busy lane is still a few rectangles.
/// </summary>
internal static class TimeLaneShapes
{
    /// <summary>
    /// The largest number of value columns a lane works out, so an enormous width cannot take the UI thread.
    /// </summary>
    public const int MaximumColumns = 16384;

    /// <summary>
    /// Gets the rectangles of the ranges in the window, per category (the empty string for none).
    /// </summary>
    /// <param name="ranges">The ranges.</param>
    /// <param name="scale">The window and its width.</param>
    /// <param name="minimumWidth">The narrowest a range is drawn, in pixels.</param>
    /// <param name="top">The top of the rectangles.</param>
    /// <param name="height">The height of the rectangles.</param>
    /// <returns>The rectangles per category, in the order the categories first appear.</returns>
    public static List<KeyValuePair<string, List<Rect>>> Ranges(
        SortedTimeRanges ranges,
        TimeLaneScale scale,
        double minimumWidth,
        double top,
        double height)
    {
        var byCategory = new List<KeyValuePair<string, List<Rect>>>();

        if (scale.IsEmpty || height <= 0)
        {
            return byCategory;
        }

        minimumWidth = System.Math.Max(minimumWidth, 0);
        var slack = scale.ToSpan(minimumWidth / 2);
        var items = ranges.Items;

        for (var i = ranges.FirstEndingAtOrAfter(scale.Start - slack); i < items.Count; i++)
        {
            var range = items[i];

            if (range.Start > scale.End + slack)
            {
                break;
            }

            var end = SortedTimeRanges.EndOf(range);

            if (end < scale.Start - slack)
            {
                continue;
            }

            // A long range is cut to the window first, so its x stays a small number.
            var (left, right) = end - range.Start < scale.ToSpan(minimumWidth)
                ? scale.Extent(range.Start, end, minimumWidth)
                : (scale.ToX(Max(range.Start, scale.Start - slack)), scale.ToX(Min(end, scale.End + slack)));

            left = System.Math.Max(0, System.Math.Floor(left * scale.PixelsPerDip) / scale.PixelsPerDip);
            right = System.Math.Min(scale.Width, System.Math.Ceiling(right * scale.PixelsPerDip) / scale.PixelsPerDip);

            if (right <= left)
            {
                continue;
            }

            Add(RectsOf(byCategory, range.Category ?? string.Empty), new Rect(left, top, right - left, height));
        }

        return byCategory;
    }

    /// <summary>
    /// Gets the value bars and the unmeasured blocks of the window, one column per device pixel.
    /// </summary>
    /// <param name="values">The values, sorted with their latest ends.</param>
    /// <param name="scale">The window and its width.</param>
    /// <param name="settings">How values become bars.</param>
    /// <param name="top">The top of the value strip.</param>
    /// <param name="bottom">The bottom of the value strip, where the bars stand.</param>
    /// <param name="buffer">Columns to reuse; replaced when too short.</param>
    /// <returns>The bars and the unmeasured blocks.</returns>
    public static (List<Rect> Bars, List<Rect> Missing) Values(
        SortedTimeValues values,
        TimeLaneScale scale,
        TimeLaneValueSettings settings,
        double top,
        double bottom,
        ref TimeColumn[]? buffer)
    {
        var bars = new List<Rect>();
        var missing = new List<Rect>();
        var height = bottom - top;

        if (scale.IsEmpty || height <= 0 || values.Items.Count == 0)
        {
            return (bars, missing);
        }

        var columns = (int)System.Math.Clamp(System.Math.Floor(scale.Width * scale.PixelsPerDip), 1, MaximumColumns);

        if (buffer is null || buffer.Length < columns)
        {
            buffer = new TimeColumn[columns];
        }

        var filled = TimeValueColumns.Fill(values, scale.Start, scale.End, columns, settings.Aggregation, buffer);
        var maximum = settings.Maximum > 0 && !double.IsInfinity(settings.Maximum) ? settings.Maximum : 1;
        var columnWidth = scale.Width / columns;

        for (var i = 0; i < filled; i++)
        {
            var column = buffer[i];
            var left = scale.Snap(i * columnWidth);
            var right = scale.Snap((i + 1) * columnWidth);

            if (right <= left)
            {
                continue;
            }

            if (column.HasValue)
            {
                var pixels = BarPixels(column.Value, maximum, settings.Scale, height * scale.PixelsPerDip);

                if (pixels > 0)
                {
                    var barTop = bottom - (pixels / scale.PixelsPerDip);
                    Add(bars, new Rect(left, barTop, right - left, bottom - barTop));
                }
            }
            else if (column.HasMissing)
            {
                Add(missing, new Rect(left, top, right - left, height));
            }
        }

        return (bars, missing);
    }

    /// <summary>
    /// Gets the x of the markers in the window (with a few pixels to spare), per category (the empty string for none).
    /// </summary>
    /// <param name="markers">The markers, sorted by time.</param>
    /// <param name="scale">The window and its width.</param>
    /// <returns>The marker x per category, on the middle of a device pixel.</returns>
    public static List<KeyValuePair<string, List<double>>> Markers(
        IReadOnlyList<TimeMarker> markers,
        TimeLaneScale scale)
    {
        var byCategory = new List<KeyValuePair<string, List<double>>>();

        if (scale.IsEmpty)
        {
            return byCategory;
        }

        var slack = scale.ToSpan(4);

        for (var i = FirstMarkerAtOrAfter(markers, scale.Start - slack); i < markers.Count; i++)
        {
            var marker = markers[i];

            if (marker.At > scale.End + slack)
            {
                break;
            }

            var x = (System.Math.Floor(scale.ToX(marker.At) * scale.PixelsPerDip) + 0.5) / scale.PixelsPerDip;
            XsOf(byCategory, marker.Category ?? string.Empty).Add(x);
        }

        return byCategory;
    }

    /// <summary>
    /// Gets the index of the first marker at or after a moment.
    /// </summary>
    /// <param name="markers">The markers, sorted by time.</param>
    /// <param name="moment">The moment.</param>
    /// <returns>The index; the count when every marker is before it.</returns>
    public static int FirstMarkerAtOrAfter(
        IReadOnlyList<TimeMarker> markers,
        DateTimeOffset moment)
    {
        var low = 0;
        var high = markers.Count;

        while (low < high)
        {
            var middle = (low + high) / 2;

            if (markers[middle].At < moment)
            {
                low = middle + 1;
            }
            else
            {
                high = middle;
            }
        }

        return low;
    }

    /// <summary>
    /// Gets the height of a bar in device pixels: a value above 0 is at least one pixel high.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="maximum">The value of a full-height bar.</param>
    /// <param name="scale">Linear or square-root heights.</param>
    /// <param name="fullPixels">The full height in device pixels.</param>
    /// <returns>The height in whole device pixels.</returns>
    public static double BarPixels(
        double value,
        double maximum,
        ValueScale scale,
        double fullPixels)
    {
        if (double.IsNaN(value) || value <= 0)
        {
            return 0;
        }

        var fraction = System.Math.Min(value / maximum, 1);

        if (scale == ValueScale.SquareRoot)
        {
            fraction = System.Math.Sqrt(fraction);
        }

        return System.Math.Max(1, System.Math.Round(fraction * fullPixels));
    }

    private static DateTimeOffset Max(
        DateTimeOffset a,
        DateTimeOffset b)
        => a > b ? a : b;

    private static DateTimeOffset Min(
        DateTimeOffset a,
        DateTimeOffset b)
        => a < b ? a : b;

    /// <summary>
    /// Merges with the last rectangle when they touch on one row; the input comes in x order.
    /// </summary>
    private static void Add(
        List<Rect> rects,
        Rect rect)
    {
        if (rects.Count > 0)
        {
            var last = rects[^1];

            if (rect.Left <= last.Right + 0.0001 &&
                System.Math.Abs(rect.Top - last.Top) < 0.0001 &&
                System.Math.Abs(rect.Bottom - last.Bottom) < 0.0001)
            {
                rects[^1] = new Rect(last.Left, last.Top, System.Math.Max(last.Right, rect.Right) - last.Left, last.Height);
                return;
            }
        }

        rects.Add(rect);
    }

    private static List<Rect> RectsOf(
        List<KeyValuePair<string, List<Rect>>> byCategory,
        string category)
    {
        foreach (var pair in byCategory)
        {
            if (string.Equals(pair.Key, category, StringComparison.Ordinal))
            {
                return pair.Value;
            }
        }

        var rects = new List<Rect>();
        byCategory.Add(new KeyValuePair<string, List<Rect>>(category, rects));
        return rects;
    }

    private static List<double> XsOf(
        List<KeyValuePair<string, List<double>>> byCategory,
        string category)
    {
        foreach (var pair in byCategory)
        {
            if (string.Equals(pair.Key, category, StringComparison.Ordinal))
            {
                return pair.Value;
            }
        }

        var xs = new List<double>();
        byCategory.Add(new KeyValuePair<string, List<double>>(category, xs));
        return xs;
    }
}