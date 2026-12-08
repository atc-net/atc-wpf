#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Draws a playhead and a now line over a time lane, or over all lanes of a view.
/// </summary>
internal static class TimeLaneOverlay
{
    /// <summary>
    /// The width of the lines, in pixels.
    /// </summary>
    public const double LineWidth = 2;

    /// <summary>
    /// Draws the now line and, over it, the playhead; a line outside the window is not drawn.
    /// </summary>
    /// <param name="context">Where to draw.</param>
    /// <param name="scale">The window and its width.</param>
    /// <param name="height">The height of the lines.</param>
    /// <param name="position">The playhead, if any.</param>
    /// <param name="playheadBrush">The brush of the playhead.</param>
    /// <param name="now">The now line, if any.</param>
    /// <param name="nowBrush">The brush of the now line.</param>
    public static void Draw(
        DrawingContext context,
        TimeLaneScale scale,
        double height,
        DateTimeOffset? position,
        Brush playheadBrush,
        DateTimeOffset? now,
        Brush nowBrush)
    {
        if (scale.IsEmpty || height <= 0)
        {
            return;
        }

        DrawLine(context, scale, height, now, nowBrush);
        DrawLine(context, scale, height, position, playheadBrush);
    }

    /// <summary>
    /// Gets the rectangle of a line at a moment, on device pixels; <see langword="null"/> outside the window.
    /// </summary>
    /// <param name="scale">The window and its width.</param>
    /// <param name="height">The height of the line.</param>
    /// <param name="moment">The moment.</param>
    /// <returns>The rectangle, or <see langword="null"/>.</returns>
    public static Rect? LineRect(
        TimeLaneScale scale,
        double height,
        DateTimeOffset moment)
    {
        var x = scale.ToX(moment);

        if (x < -LineWidth || x > scale.Width + LineWidth)
        {
            return null;
        }

        var left = scale.Snap(x - (LineWidth / 2));
        var right = System.Math.Max(scale.Snap(x + (LineWidth / 2)), left + (1 / scale.PixelsPerDip));
        return new Rect(left, 0, right - left, height);
    }

    private static void DrawLine(
        DrawingContext context,
        TimeLaneScale scale,
        double height,
        DateTimeOffset? moment,
        Brush brush)
    {
        if (moment is { } at &&
            LineRect(scale, height, at) is { } rect)
        {
            context.DrawRectangle(brush, pen: null, rect);
        }
    }
}