namespace Atc.Wpf.Sample.SamplesWpfDisplays.Displays;

/// <summary>
/// Draws the pictures of the greyscale OLED samples into a <see cref="GrayscaleFrameBuffer"/>: text, a bar per grey level and a shaded ball.
/// Wrap a run of calls in <see cref="GrayscaleFrameBuffer.BeginBatch"/> so the buffer raises one <c>Changed</c> event.
/// </summary>
public static class GrayscaleOledScene
{
    /// <summary>
    /// The rows from one line of text to the next.
    /// </summary>
    public const int LineHeight = 8;

    private const int LevelCount = GrayscaleFrameBuffer.MaxLevel + 1;
    private const int DarkestBallLevel = 3;

    /// <summary>
    /// Draws text at one level with the 5 x 8 glyphs of the HD44780 ROM A00; <c>\n</c> starts a new line 8 rows down.
    /// The text is drawn through a <see cref="MonochromeFrameBuffer"/>, so the part more than 132 pixels to the right of
    /// <paramref name="x"/> is cut.
    /// </summary>
    /// <param name="target">The buffer to draw in.</param>
    /// <param name="x">The column of the left edge of the first glyph.</param>
    /// <param name="y">The row of the top edge of the first glyph.</param>
    /// <param name="text">The text.</param>
    /// <param name="level">The level of the glyph dots, 0 to 15; the background is left as it is.</param>
    public static void DrawText(
        GrayscaleFrameBuffer target,
        int x,
        int y,
        string text,
        int level)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(text);

        if (x >= target.Width || y >= target.Height)
        {
            return;
        }

        var glyphs = new MonochromeFrameBuffer(
            System.Math.Clamp(target.Width - x, 1, MonochromeFrameBuffer.MaxWidth),
            System.Math.Clamp(target.Height - y, 1, MonochromeFrameBuffer.MaxHeight));
        glyphs.DrawText(0, 0, text);

        for (var row = 0; row < glyphs.Height; row++)
        {
            for (var column = 0; column < glyphs.Width; column++)
            {
                if (glyphs.GetPixel(column, row))
                {
                    target.SetLevel(x + column, y + row, level);
                }
            }
        }
    }

    /// <summary>
    /// Draws 16 bars side by side, level 0 on the left to level 15 on the right, moved <paramref name="shift"/> pixels to the left
    /// with wrap.
    /// </summary>
    /// <param name="target">The buffer to draw in.</param>
    /// <param name="top">The first row of the bars.</param>
    /// <param name="height">The rows of the bars.</param>
    /// <param name="shift">How far the bars are moved to the left.</param>
    public static void DrawLevelBars(
        GrayscaleFrameBuffer target,
        int top,
        int height,
        int shift)
    {
        ArgumentNullException.ThrowIfNull(target);

        var width = target.Width;
        var bottom = System.Math.Min(top + height, target.Height);

        for (var x = 0; x < width; x++)
        {
            var level = ((((x + shift) % width) + width) % width) * LevelCount / width;

            for (var y = System.Math.Max(top, 0); y < bottom; y++)
            {
                target.SetLevel(x, y, level);
            }
        }
    }

    /// <summary>
    /// Fills a ball lit from the top left: level 15 at the highlight, falling to 3 at the far edge.
    /// </summary>
    /// <param name="target">The buffer to draw in; the part outside it is clipped.</param>
    /// <param name="centerX">The column of the centre.</param>
    /// <param name="centerY">The row of the centre.</param>
    /// <param name="radius">The radius in pixels.</param>
    public static void FillShadedBall(
        GrayscaleFrameBuffer target,
        double centerX,
        double centerY,
        double radius)
    {
        ArgumentNullException.ThrowIfNull(target);

        var highlightX = centerX - (radius / 3);
        var highlightY = centerY - (radius / 3);
        var falloff = radius * 4 / 3;

        for (var y = (int)System.Math.Floor(centerY - radius); y <= (int)System.Math.Ceiling(centerY + radius); y++)
        {
            for (var x = (int)System.Math.Floor(centerX - radius); x <= (int)System.Math.Ceiling(centerX + radius); x++)
            {
                var dx = x + 0.5 - centerX;
                var dy = y + 0.5 - centerY;
                if ((dx * dx) + (dy * dy) > radius * radius)
                {
                    continue;
                }

                var distance = System.Math.Sqrt(System.Math.Pow(x + 0.5 - highlightX, 2) + System.Math.Pow(y + 0.5 - highlightY, 2)) / falloff;
                var level = (int)System.Math.Round(GrayscaleFrameBuffer.MaxLevel - ((GrayscaleFrameBuffer.MaxLevel - DarkestBallLevel) * distance));
                target.SetLevel(x, y, System.Math.Clamp(level, DarkestBallLevel, GrayscaleFrameBuffer.MaxLevel));
            }
        }
    }

    /// <summary>
    /// Draws the still picture of the samples: the text at the top left and the 16 level bars along the bottom.
    /// </summary>
    /// <param name="target">The buffer to draw in; it is cleared first.</param>
    /// <param name="text">The text.</param>
    public static void DrawStill(
        GrayscaleFrameBuffer target,
        string text)
    {
        ArgumentNullException.ThrowIfNull(target);

        var barHeight = System.Math.Max(target.Height / 6, 4);

        target.Clear();
        DrawText(target, 2, 2, text, GrayscaleFrameBuffer.MaxLevel);
        DrawLevelBars(target, target.Height - barHeight, barHeight, shift: 0);
    }
}