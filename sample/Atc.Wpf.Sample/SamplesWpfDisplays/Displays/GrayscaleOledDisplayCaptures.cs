namespace Atc.Wpf.Sample.SamplesWpfDisplays.Displays;

/// <summary>
/// Captures of an ESP32 sketch that initializes a greyscale OLED module and draws one picture, as the common libraries send it over
/// 4-wire SPI: U8g2 for the SSD1322 modules and the Seeed Grove 96 x 96 module, Adafruit_SSD1327 for the 128 x 128 module.
/// </summary>
/// <remarks>
/// The command bytes and the order of the RAM writes are the libraries' (restated as facts, no library code is copied). The SSD1322 takes
/// only a command's first byte with D/C low and its arguments with D/C high; the SSD1327 takes a command and its arguments with D/C low.
/// The ZJY module's remap is sent after U8g2's common SSD1322 init ⚠️ (its driver's own init list is not restated here).
/// </remarks>
public static class GrayscaleOledDisplayCaptures
{
    private const int TileSize = 8;
    private const int TileBytes = TileSize * TileSize / 2;
    private const byte NhdRemap = 0x06;
    private const byte ZjyRemap = 0x16;
    private const byte NhdColumnOffset = 0x1C;
    private const byte ZjyColumnOffset = 0x18;
    private const int SeeedColumnOffset = 16;
    private const int AdafruitRowsPerStep = 8;

    /// <summary>
    /// U8g2's SSD1322 256 x 64 init: each entry is a command and its arguments; the remap (<c>0xA0</c>) is set per module.
    /// </summary>
    private static readonly byte[][] U8g2Ssd1322Init =
    [
        [0xFD, 0x12],
        [0xAE],
        [0xB3, 0x91],
        [0xCA, 0x3F],
        [0xA2, 0x00],
        [0xA1, 0x00],
        [0xA0, NhdRemap, 0x11],
        [0xAB, 0x01],
        [0xB4, 0xA0, 0xFD],
        [0xC1, 0x9F],
        [0xC7, 0x0F],
        [0xB9],
        [0xB1, 0xE2],
        [0xD1, 0xA2, 0x20],
        [0xBB, 0x1F],
        [0xB6, 0x08],
        [0xBE, 0x07],
        [0xA6],
        [0xA9],
        [0xAF],
    ];

    /// <summary>
    /// Adafruit_SSD1327's 128 x 128 init list, in the two runs it sends.
    /// </summary>
    private static readonly byte[][] AdafruitSsd1327Init =
    [
        [0xAE, 0x81, 0x80, 0xA0, 0x51, 0xA1, 0x00, 0xA2, 0x00, 0xA6, 0xA8, 0x7F, 0xB1, 0x11],
        [0xB3, 0x00, 0xAB, 0x01, 0xB6, 0x04, 0xBE, 0x0F, 0xBC, 0x08, 0xD5, 0x62, 0xFD, 0x12, 0xA4, 0xAF],
    ];

    /// <summary>
    /// U8g2's Seeed Grove 96 x 96 init, in the two runs it sends: 96 multiplexed rows and the display offset 0x20.
    /// </summary>
    private static readonly byte[][] U8g2SeeedInit =
    [
        [0xFD, 0x12, 0xAE, 0xA8, 0x5F, 0xA1, 0x00, 0xA2, 0x20, 0xA0, 0x51, 0xAB, 0x01, 0x81, 0x53, 0xB1, 0x51],
        [0xB3, 0x01, 0xB9, 0xBC, 0x08, 0xBE, 0x07, 0xB6, 0x01, 0xD5, 0x62, 0xA4, 0xAF],
    ];

    /// <summary>
    /// Adds the replay of a module's library: its init, then the picture written as the library writes it.
    /// </summary>
    /// <param name="steps">The steps to fill: a description and the action that applies it.</param>
    /// <param name="preset">The module.</param>
    /// <param name="controller">The emulator of the module's chip.</param>
    /// <param name="picture">The picture, the module's size.</param>
    /// <returns>The status text.</returns>
    public static string AddReplay(
        ICollection<(string Description, Action Apply)> steps,
        GrayscaleOledDisplayPreset preset,
        IGraphicDisplayController controller,
        GrayscaleFrameBuffer picture)
    {
        ArgumentNullException.ThrowIfNull(steps);
        ArgumentNullException.ThrowIfNull(preset);
        ArgumentNullException.ThrowIfNull(controller);
        ArgumentNullException.ThrowIfNull(picture);

        var packed = picture.GetFrame();

        if (preset.Chip == DisplayMirrorChip.Ssd1322)
        {
            var isZjy = preset.Wiring == GrayscaleOledDisplayPreset.ZjyWiring;
            AddU8g2Ssd1322(steps, controller, packed, picture.Width, picture.Height, isZjy);
            return isZjy
                ? "U8g2 capture (ZJY 256 x 64) over SPI loaded"
                : "U8g2 capture (NHD 256 x 64) over SPI loaded";
        }

        if (preset.Wiring == GrayscaleOledDisplayPreset.SeeedWiring)
        {
            AddU8g2Seeed(steps, controller, packed, picture.Width, picture.Height);
            return "U8g2 capture (Seeed 96 x 96) over SPI loaded";
        }

        AddAdafruitSsd1327(steps, controller, packed, picture.Width, picture.Height);
        return "Adafruit_SSD1327 capture over SPI loaded";
    }

    private static void AddU8g2Ssd1322(
        ICollection<(string Description, Action Apply)> steps,
        IGraphicDisplayController controller,
        byte[] packed,
        int width,
        int height,
        bool isZjy)
    {
        foreach (var entry in U8g2Ssd1322Init)
        {
            steps.Add((DescribeCommand(entry), () => SendCommand(controller, entry)));
        }

        if (isZjy)
        {
            byte[] remap = [0xA0, ZjyRemap, 0x11];
            steps.Add(("ZJY module: " + DescribeCommand(remap), () => SendCommand(controller, remap)));
        }

        var columnOffset = isZjy ? ZjyColumnOffset : NhdColumnOffset;
        var rowBytes = width / 2;
        var tilesPerRow = width / TileSize;

        for (var tileRow = 0; tileRow < height / TileSize; tileRow++)
        {
            var top = tileRow * TileSize;
            steps.Add((
                string.Create(CultureInfo.InvariantCulture, $"Tile row {tileRow}: {tilesPerRow} tiles, each 0x15, 0x75, 0x5C and {TileBytes} data bytes"),
                () =>
                {
                    var tile = new byte[TileBytes];

                    for (var tileX = 0; tileX < tilesPerRow; tileX++)
                    {
                        CopyTile(packed, rowBytes, top, tileX, tile);

                        // A column address holds 4 pixels: a tile is two addresses wide.
                        var column = (byte)(columnOffset + (tileX * 2));
                        SendCommand(controller, [0x15, column, (byte)(column + 1)]);
                        SendCommand(controller, [0x75, (byte)top, (byte)(top + TileSize - 1)]);
                        controller.WriteCommand(0x5C);
                        controller.WriteData(tile);
                    }
                }));
        }
    }

    private static void AddAdafruitSsd1327(
        ICollection<(string Description, Action Apply)> steps,
        IGraphicDisplayController controller,
        byte[] packed,
        int width,
        int height)
    {
        foreach (var run in AdafruitSsd1327Init)
        {
            steps.Add((DescribeRun(run), () => controller.WriteCommands(run)));
        }

        // display(): the whole RAM window, then the buffer row after row (a column address holds 2 pixels).
        byte[] window = [0x75, 0x00, (byte)(height - 1), 0x15, 0x00, (byte)((width / 2) - 1)];
        steps.Add((DescribeRun(window), () => controller.WriteCommands(window)));

        var rowBytes = width / 2;

        for (var top = 0; top < height; top += AdafruitRowsPerStep)
        {
            var start = top * rowBytes;
            var length = System.Math.Min(AdafruitRowsPerStep, height - top) * rowBytes;
            steps.Add((
                string.Create(CultureInfo.InvariantCulture, $"Data, rows {top} to {top + (length / rowBytes) - 1} ({length} bytes)"),
                () => controller.WriteData(packed.AsSpan(start, length))));
        }
    }

    private static void AddU8g2Seeed(
        ICollection<(string Description, Action Apply)> steps,
        IGraphicDisplayController controller,
        byte[] packed,
        int width,
        int height)
    {
        foreach (var run in U8g2SeeedInit)
        {
            steps.Add((DescribeRun(run), () => controller.WriteCommands(run)));
        }

        var rowBytes = width / 2;
        var tilesPerRow = width / TileSize;

        for (var tileRow = 0; tileRow < height / TileSize; tileRow++)
        {
            var top = tileRow * TileSize;
            steps.Add((
                string.Create(CultureInfo.InvariantCulture, $"Tile row {tileRow}: 0x75, then {tilesPerRow} tiles, each 0x15 and {TileBytes} data bytes"),
                () =>
                {
                    var tile = new byte[TileBytes];
                    controller.WriteCommands([0x75, (byte)top, (byte)(top + TileSize - 1)]);

                    for (var tileX = 0; tileX < tilesPerRow; tileX++)
                    {
                        CopyTile(packed, rowBytes, top, tileX, tile);

                        // A column address holds 2 pixels: a tile is four addresses wide.
                        var column = (byte)((tileX * 4) + (SeeedColumnOffset / 2));
                        controller.WriteCommands([0x15, column, (byte)(column + 3)]);
                        controller.WriteData(tile);
                    }
                }));
        }
    }

    private static void CopyTile(
        byte[] packed,
        int rowBytes,
        int top,
        int tileX,
        byte[] tile)
    {
        for (var row = 0; row < TileSize; row++)
        {
            packed.AsSpan(((top + row) * rowBytes) + (tileX * 4), 4).CopyTo(tile.AsSpan(row * 4));
        }
    }

    /// <summary>
    /// Sends a command as the SSD1322 takes it: its first byte with D/C low, its arguments with D/C high.
    /// </summary>
    private static void SendCommand(
        IGraphicDisplayController controller,
        byte[] entry)
    {
        controller.WriteCommand(entry[0]);

        if (entry.Length > 1)
        {
            controller.WriteData(entry.AsSpan(1));
        }
    }

    private static string DescribeCommand(byte[] entry)
        => entry.Length == 1
            ? string.Create(CultureInfo.InvariantCulture, $"Command {entry[0]:X2}")
            : string.Create(CultureInfo.InvariantCulture, $"Command {entry[0]:X2}, data {string.Join(' ', entry.Skip(1).Select(b => b.ToString("X2", CultureInfo.InvariantCulture)))}");

    private static string DescribeRun(byte[] run)
        => string.Create(CultureInfo.InvariantCulture, $"Commands {string.Join(' ', run.Select(b => b.ToString("X2", CultureInfo.InvariantCulture)))}");
}