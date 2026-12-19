namespace Atc.Wpf.Displays.Tests;

[Collection(nameof(TraceTestGroup))]
public sealed class Ssd1327ControllerTests
{
    private const int Size = 128;

    [Fact]
    public void AdafruitInit_AFrameWrittenAsTheLibraryWritesIt_IsUpright()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Size, Size);

        AdafruitInit(sut);
        WriteLikeAdafruit(sut, picture);

        Assert.True(buffer.IsDisplayOn);
        GrayscalePatterns.AssertShows(picture, buffer);
    }

    [Fact]
    public void U8g2Init_AFrameWrittenAsTheLibraryWritesIt_IsUpright()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Size, Size);

        U8g2MidasInit(sut);
        WriteTilesLikeU8g2(sut, picture, Size, Size, columnOffset: 0);

        GrayscalePatterns.AssertShows(picture, buffer);
    }

    [Fact]
    public void U8g2FlipMode_ShowsThePictureTurnedHalfARound()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Size, Size);
        U8g2MidasInit(sut);

        // U8g2's flip mode 1: offset 0, then remap 0x42 (nibble remap and the COM split, no column or COM remap).
        sut.WriteCommands([0xA2, 0x00, 0xA0, 0x42]);
        WriteTilesLikeU8g2(sut, picture, Size, Size, columnOffset: 0);

        GrayscalePatterns.AssertShows(GrayscalePatterns.Rotate180(picture, Size, Size), buffer);
    }

    [Fact]
    public void SeeedWiring_WithItsLibraryInit_IsUpright()
    {
        // U8g2's Seeed Grove 96 x 96 driver: offset 0x20 and the panel 16 pixels from the RAM's edge.
        const int side = 96;
        var buffer = new GrayscaleFrameBuffer(side, side);
        using var sut = new Ssd1327Controller(buffer, new GrayscaleOledWiring(111, IsSegmentDescending: true, TopScanRow: 127, IsScanRowDescending: true));
        var picture = GrayscalePatterns.Create(side, side);

        sut.WriteCommands([0xFD, 0x12, 0xAE, 0xA8, 0x5F, 0xA1, 0x00, 0xA2, 0x20, 0xA0, 0x51, 0xAB, 0x01, 0x81, 0x53, 0xB1, 0x51]);
        sut.WriteCommands([0xB3, 0x01, 0xB9, 0xBC, 0x08, 0xBE, 0x07, 0xB6, 0x01, 0xD5, 0x62, 0xA4, 0xAF]);
        WriteTilesLikeU8g2(sut, picture, side, side, columnOffset: 16);

        GrayscalePatterns.AssertShows(picture, buffer);
    }

    [Fact]
    public void StartLine_ShiftsThePictureUpWithWrap()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Size, Size);
        AdafruitInit(sut);
        WriteLikeAdafruit(sut, picture);

        sut.WriteCommands([0xA1, 5]);

        GrayscalePatterns.AssertShows(GrayscalePatterns.MapRows(picture, Size, Size, y => (y + 5) % Size), buffer);
    }

    [Fact]
    public void DisplayOffset_WithTheComRemap_ShiftsThePictureUpWithWrap()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Size, Size);
        AdafruitInit(sut);
        WriteLikeAdafruit(sut, picture);

        sut.WriteCommands([0xA2, 4]);

        GrayscalePatterns.AssertShows(GrayscalePatterns.MapRows(picture, Size, Size, y => (y + 4) % Size), buffer);
    }

    [Fact]
    public void ComSplitOff_InterleavesTheTwoHalvesOfTheRam()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Size, Size);
        AdafruitInit(sut);
        WriteLikeAdafruit(sut, picture);

        // Datasheet Figure 10-4 and 10-5: the module is wired for the split, so without it the rows of the halves alternate.
        sut.WriteCommands([0xA0, 0x11]);

        GrayscalePatterns.AssertShows(
            GrayscalePatterns.MapRows(picture, Size, Size, y => (y % 2) == 0 ? y / 2 : 64 + (y / 2)),
            buffer);
    }

    [Fact]
    public void MultiplexRatio_DarkensTheRowsPastIt()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Size, Size);
        AdafruitInit(sut);
        WriteLikeAdafruit(sut, picture);

        sut.WriteCommands([0xA8, 63]);

        // ⚠️ Derived: with the COM remap the scan runs from COM63 back to COM0, which the module wires to its bottom half,
        // so rows 64 to 127 show RAM rows 0 to 63 and the top half is dark.
        GrayscalePatterns.AssertShows(GrayscalePatterns.MapRows(picture, Size, Size, y => y >= 64 ? y - 64 : null), buffer);
    }

    [Fact]
    public void DisplayModes_NormalAllOnAllOffAndInverse()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Size, Size);
        AdafruitInit(sut);
        WriteLikeAdafruit(sut, picture);

        sut.WriteCommand(0xA5);
        GrayscalePatterns.AssertShows(GrayscalePatterns.Map(picture, _ => 15), buffer);

        sut.WriteCommand(0xA6);
        GrayscalePatterns.AssertShows(new byte[Size * Size], buffer);

        sut.WriteCommand(0xA7);
        GrayscalePatterns.AssertShows(GrayscalePatterns.Map(picture, level => (byte)(15 - level)), buffer);

        sut.WriteCommand(0xA4);
        GrayscalePatterns.AssertShows(picture, buffer);
    }

    [Fact]
    public void Contrast_ReachesTheBuffer()
    {
        var (sut, buffer) = Create();

        Assert.Equal(0x7F, buffer.Contrast);

        sut.WriteCommands([0x81, 0x2F]);

        Assert.Equal(0x2F, buffer.Contrast);
    }

    [Fact]
    public void NoRemap_ShowsTheLowNibbleOnTheLowerSegment()
    {
        var (sut, buffer) = Create();
        AdafruitInit(sut);

        // Datasheet Table 8-6: D0[3:0] drives SEG0 and D0[7:4] SEG1; the panel's left column is SEG127.
        sut.WriteCommands([0xA0, 0x50, 0x15, 0x00, 0x00, 0x75, 0x00, 0x00]);
        sut.WriteData([0x12]);

        Assert.Equal(2, buffer.GetLevel(127, 0));
        Assert.Equal(1, buffer.GetLevel(126, 0));
    }

    [Fact]
    public void NibbleRemapOnly_SwapsTheNibblesOfAByte()
    {
        var (sut, buffer) = Create();
        AdafruitInit(sut);

        sut.WriteCommands([0xA0, 0x52, 0x15, 0x00, 0x00, 0x75, 0x00, 0x00]);
        sut.WriteData([0x12]);

        Assert.Equal(1, buffer.GetLevel(127, 0));
        Assert.Equal(2, buffer.GetLevel(126, 0));
    }

    [Fact]
    public void AddressWindow_WrapsInsideTheWindow()
    {
        var (sut, buffer) = Create();
        AdafruitInit(sut);

        sut.WriteCommands([0x15, 0x08, 0x09, 0x75, 0x10, 0x11]);
        sut.WriteData([0x11, 0x11, 0x22, 0x22, 0x33]);

        // Columns 8 and 9 are panel columns 16 to 19; the fifth byte wrapped to the window's start.
        Assert.Equal(3, buffer.GetLevel(16, 0x10));
        Assert.Equal(3, buffer.GetLevel(17, 0x10));
        Assert.Equal(1, buffer.GetLevel(18, 0x10));
        Assert.Equal(2, buffer.GetLevel(16, 0x11));
        Assert.Equal(0, buffer.GetLevel(20, 0x10));
    }

    [Fact]
    public void VerticalAddressIncrement_FillsAColumnBeforeTheNext()
    {
        var (sut, buffer) = Create();
        AdafruitInit(sut);

        sut.WriteCommands([0xA0, 0x55, 0x15, 0x00, 0x01, 0x75, 0x00, 0x01]);
        sut.WriteData([0x11, 0x22, 0x33, 0x44]);

        Assert.Equal(1, buffer.GetLevel(0, 0));
        Assert.Equal(2, buffer.GetLevel(0, 1));
        Assert.Equal(3, buffer.GetLevel(2, 0));
        Assert.Equal(4, buffer.GetLevel(2, 1));
    }

    [Fact]
    public void Arguments_ArriveAsCommandBytesAlsoAcrossCalls()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Size, Size);
        AdafruitInit(sut);
        WriteLikeAdafruit(sut, picture);

        sut.WriteCommand(0xA1);
        sut.WriteCommands([]);
        sut.WriteCommand(5);

        GrayscalePatterns.AssertShows(GrayscalePatterns.MapRows(picture, Size, Size, y => (y + 5) % Size), buffer);
    }

    [Fact]
    public void I2cTransactions_ThroughTheDecoder_DrawThePicture()
    {
        var (sut, buffer) = Create();
        var decoder = new Ssd1306I2cDecoder(sut);
        var picture = GrayscalePatterns.Create(Size, Size);
        var packed = GrayscalePatterns.Pack(picture, Size, Size);

        decoder.Write([0x00, 0xAE, 0x81, 0x80, 0xA0, 0x51, 0xA1, 0x00, 0xA2, 0x00, 0xA4, 0xA8, 0x7F, 0xFD, 0x12, 0xAF]);
        decoder.Write([0x00, 0x75, 0x00, 0x7F, 0x15, 0x00, 0x3F]);
        var data = new byte[packed.Length + 1];
        data[0] = 0x40;
        packed.CopyTo(data, 1);
        decoder.Write(data);

        GrayscalePatterns.AssertShows(picture, buffer);
    }

    [Fact]
    public void CommandLock_IgnoresCommandsAndDataButTheUnlock()
    {
        var (sut, buffer) = Create();
        AdafruitInit(sut);

        sut.WriteCommands([0xFD, 0x16, 0xA5]);
        sut.WriteData([0xFF]);
        Assert.All(buffer.GetFrame(), b => Assert.Equal(0, b));

        sut.WriteCommands([0xFD, 0x12, 0xA5]);
        Assert.All(buffer.GetFrame(), b => Assert.Equal(0xFF, b));
    }

    [Fact]
    public void UnknownCommand_IsIgnoredAndTracedOnce_NoOperationsAreNot()
    {
        using var capture = TraceCapture.Start();
        var (sut, _) = Create();

        sut.WriteCommands([0x40, 0x40, 0xB2, 0xBB, 0x84, 0x85, 0x86]);

        Assert.Equal(1, capture.Count(nameof(Ssd1327Controller)));
        Assert.Equal(1, capture.Count(nameof(Ssd1327Controller), "0x40"));
    }

    [Fact]
    public void Scrolling_TakesItsArgumentsAndIsTracedOnceAsNotEmulated()
    {
        using var capture = TraceCapture.Start();
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Size, Size);
        AdafruitInit(sut);
        WriteLikeAdafruit(sut, picture);

        sut.WriteCommands([0x26, 0x00, 0x00, 0x00, 0x7F, 0x00, 0x3F, 0x00, 0x2F, 0x2E, 0x2F]);
        sut.WriteCommands([0xA1, 5]);

        Assert.Equal(1, capture.Count(nameof(Ssd1327Controller), "scroll"));
        GrayscalePatterns.AssertShows(GrayscalePatterns.MapRows(picture, Size, Size, y => (y + 5) % Size), buffer);
    }

    [Fact]
    public void Reset_TurnsTheDisplayOffAndKeepsTheRam()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Size, Size);
        AdafruitInit(sut);
        WriteLikeAdafruit(sut, picture);
        var ram = sut.GetRam();

        sut.Reset();

        Assert.False(buffer.IsDisplayOn);
        Assert.Equal(ram, sut.GetRam());

        AdafruitInit(sut);
        GrayscalePatterns.AssertShows(picture, buffer);
    }

    [Fact]
    public void Disposed_IgnoresEverything()
    {
        var (sut, buffer) = Create();
        AdafruitInit(sut);

        sut.Dispose();
        sut.WriteCommand(0xA5);

        Assert.All(buffer.GetFrame(), b => Assert.Equal(0, b));
    }

    [Theory]
    [InlineData(128, 127)]
    [InlineData(-1, 127)]
    [InlineData(127, -1)]
    public void Wiring_OutOfRange_Throws(
        int leftSegment,
        int topScanRow)
        => Assert.Throws<ArgumentOutOfRangeException>(
            () => new Ssd1327Controller(
                new GrayscaleFrameBuffer(Size, Size),
                new GrayscaleOledWiring(leftSegment, IsSegmentDescending: true, topScanRow, IsScanRowDescending: true)));

    private static (Ssd1327Controller Sut, GrayscaleFrameBuffer Buffer) Create()
    {
        var buffer = new GrayscaleFrameBuffer(Size, Size);
        return (new Ssd1327Controller(buffer), buffer);
    }

    /// <summary>
    /// Adafruit_SSD1327's init_128x128 (command bytes with their arguments), then display on.
    /// </summary>
    private static void AdafruitInit(Ssd1327Controller sut)
    {
        sut.WriteCommands([0xAE, 0x81, 0x80, 0xA0, 0x51, 0xA1, 0x00, 0xA2, 0x00, 0xA6, 0xA8, 0x7F, 0xB1, 0x11]);
        sut.WriteCommands([0xB3, 0x00, 0xAB, 0x01, 0xB6, 0x04, 0xBE, 0x0F, 0xBC, 0x08, 0xD5, 0x62, 0xFD, 0x12, 0xA4, 0xAF]);
    }

    /// <summary>
    /// Adafruit_SSD1327's display(): the row window, the column window, then 64 bytes per row, the left pixel in the high nibble.
    /// </summary>
    private static void WriteLikeAdafruit(
        Ssd1327Controller sut,
        byte[] picture)
    {
        var packed = GrayscalePatterns.Pack(picture, Size, Size);

        sut.WriteCommands([0x75, 0x00, 0x7F, 0x15, 0x00, 0x3F]);

        for (var row = 0; row < Size; row++)
        {
            sut.WriteData(packed.AsSpan(row * (Size / 2), Size / 2));
        }
    }

    /// <summary>
    /// U8g2's u8x8_d_ssd1327_128x128_init_seq (MIDAS), then power save off.
    /// </summary>
    private static void U8g2MidasInit(Ssd1327Controller sut)
    {
        sut.WriteCommands([0xFD, 0x12, 0xAE, 0xA8, 0x7F, 0xA1, 0x00, 0xA2, 0x00, 0xA0, 0x51, 0xAB, 0x01, 0x81, 0x53, 0xB1, 0x51]);
        sut.WriteCommands([0xB3, 0x01, 0xB9, 0xBC, 0x08, 0xBE, 0x07, 0xB6, 0x01, 0xD5, 0x62, 0xA4, 0xAF]);
    }

    /// <summary>
    /// Writes the picture tile by tile as U8g2's u8x8_d_ssd1327_96x96_generic does: per 8 x 8 tile the rows, then a window of
    /// four column bytes, then four bytes per row, the left pixel in the high nibble.
    /// </summary>
    private static void WriteTilesLikeU8g2(
        Ssd1327Controller sut,
        byte[] picture,
        int width,
        int height,
        int columnOffset)
    {
        var packed = GrayscalePatterns.Pack(picture, width, height);
        var rowBytes = width / 2;
        var tile = new byte[32];

        for (var tileY = 0; tileY < height / 8; tileY++)
        {
            sut.WriteCommands([0x75, (byte)(tileY * 8), (byte)((tileY * 8) + 7)]);

            for (var tileX = 0; tileX < width / 8; tileX++)
            {
                for (var row = 0; row < 8; row++)
                {
                    packed.AsSpan((((tileY * 8) + row) * rowBytes) + (tileX * 4), 4).CopyTo(tile.AsSpan(row * 4));
                }

                var column = (byte)((tileX * 4) + (columnOffset / 2));
                sut.WriteCommands([0x15, column, (byte)(column + 3)]);
                sut.WriteData(tile);
            }
        }
    }
}