namespace Atc.Wpf.Displays.Tests.TestSupport;

/// <summary>
/// Grey test pictures for the greyscale emulators: one level per pixel, row by row, and the packed form the libraries send
/// (two pixels per byte, the left pixel in the high nibble).
/// </summary>
internal static class GrayscalePatterns
{
    /// <summary>
    /// A picture whose every pixel differs from its neighbours and from its mirror images, so a flipped, shifted or nibble-swapped
    /// picture never matches by chance.
    /// </summary>
    public static byte[] Create(
        int width,
        int height)
    {
        var levels = new byte[width * height];

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                levels[(y * width) + x] = (byte)((x + (3 * y) + (x / 16) + (y / 5)) % 16);
            }
        }

        return levels;
    }

    public static byte[] Pack(
        byte[] levels,
        int width,
        int height)
    {
        var rowBytes = (width + 1) / 2;
        var packed = new byte[rowBytes * height];

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var level = levels[(y * width) + x];
                packed[(y * rowBytes) + (x / 2)] |= (x % 2) == 0
                    ? (byte)(level << 4)
                    : level;
            }
        }

        return packed;
    }

    public static byte[] Rotate180(
        byte[] levels,
        int width,
        int height)
    {
        var turned = new byte[levels.Length];

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                turned[(y * width) + x] = levels[((height - 1 - y) * width) + (width - 1 - x)];
            }
        }

        return turned;
    }

    /// <summary>
    /// The picture with row y showing the given row of the source, or dark for <see langword="null"/>.
    /// </summary>
    public static byte[] MapRows(
        byte[] levels,
        int width,
        int height,
        Func<int, int?> sourceRow)
    {
        var mapped = new byte[levels.Length];

        for (var y = 0; y < height; y++)
        {
            if (sourceRow(y) is { } row && row >= 0 && row < height)
            {
                levels.AsSpan(row * width, width).CopyTo(mapped.AsSpan(y * width));
            }
        }

        return mapped;
    }

    public static byte[] Map(
        byte[] levels,
        Func<byte, byte> level)
    {
        var mapped = new byte[levels.Length];

        for (var i = 0; i < levels.Length; i++)
        {
            mapped[i] = level(levels[i]);
        }

        return mapped;
    }

    /// <summary>
    /// Asserts the buffer shows the levels, naming the first pixel that differs.
    /// </summary>
    public static void AssertShows(
        byte[] expected,
        GrayscaleFrameBuffer buffer)
    {
        var actual = buffer.GetLevels(out var width, out _);
        Assert.Equal(expected.Length, actual.Length);

        for (var i = 0; i < expected.Length; i++)
        {
            if (expected[i] != actual[i])
            {
                Assert.Fail($"Pixel ({i % width}, {i / width}) shows level {actual[i]}, expected {expected[i]}.");
            }
        }
    }
}