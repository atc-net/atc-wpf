namespace Atc.Wpf.Displays.Tests;

[Collection(nameof(TraceTestGroup))]
public sealed class Ssd1322ControllerTests
{
    private const int Width = 256;
    private const int Height = 64;

    /// <summary>
    /// U8g2's NHD 3.12" 256 x 64 driver: the first RAM column of the panel.
    /// </summary>
    private const byte U8g2ColumnOffset = 0x1C;

    [Fact]
    public void U8g2Init_AFrameWrittenAsTheLibraryWritesIt_IsUpright()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Width, Height);

        U8g2Init(sut);
        WriteTilesLikeU8g2(sut, picture, U8g2ColumnOffset);

        Assert.True(buffer.IsDisplayOn);
        GrayscalePatterns.AssertShows(picture, buffer);
    }

    [Fact]
    public void U8g2FlipMode_ShowsThePictureTurnedHalfARound()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Width, Height);
        U8g2Init(sut);

        // U8g2's flip mode 1: no column remap, nibble remap, COM scan reversed; the same column offset.
        Send(sut, 0xA0, 0x14, 0x11);
        WriteTilesLikeU8g2(sut, picture, U8g2ColumnOffset);

        GrayscalePatterns.AssertShows(GrayscalePatterns.Rotate180(picture, Width, Height), buffer);
    }

    [Fact]
    public void ZjyWiring_WithItsLibraryInit_IsUpright()
    {
        // U8g2's ZJY 256 x 64 driver: COM scan reversed and the panel 4 columns further left.
        var buffer = new GrayscaleFrameBuffer(Width, Height);
        using var sut = new Ssd1322Controller(buffer, new GrayscaleOledWiring(383, IsSegmentDescending: true, TopScanRow: 63, IsScanRowDescending: true));
        var picture = GrayscalePatterns.Create(Width, Height);

        U8g2Init(sut);
        Send(sut, 0xA0, 0x16, 0x11);
        WriteTilesLikeU8g2(sut, picture, 0x18);

        GrayscalePatterns.AssertShows(picture, buffer);
    }

    [Fact]
    public void StartLine_ShowsTheRamFromThatRow()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Width, Height);
        U8g2Init(sut);
        WriteTilesLikeU8g2(sut, picture, U8g2ColumnOffset);

        Send(sut, 0xA1, 5);

        // RAM rows 64 to 68 were never written.
        GrayscalePatterns.AssertShows(GrayscalePatterns.MapRows(picture, Width, Height, y => y + 5), buffer);
    }

    [Fact]
    public void StartLine_WrapsAroundTheRam()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Width, Height);
        U8g2Init(sut);
        WriteTilesLikeU8g2(sut, picture, U8g2ColumnOffset);

        Send(sut, 0xA1, 126);

        GrayscalePatterns.AssertShows(GrayscalePatterns.MapRows(picture, Width, Height, y => (y + 126) % 128), buffer);
    }

    [Fact]
    public void DisplayOffset_MovesThePictureUpAndDarkensTheRowsPastTheMultiplexRatio()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Width, Height);
        U8g2Init(sut);
        WriteTilesLikeU8g2(sut, picture, U8g2ColumnOffset);

        Send(sut, 0xA2, 4);

        GrayscalePatterns.AssertShows(GrayscalePatterns.MapRows(picture, Width, Height, y => y < 60 ? y + 4 : null), buffer);
    }

    [Fact]
    public void MultiplexRatio_DarkensTheRowsPastIt()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Width, Height);
        U8g2Init(sut);
        WriteTilesLikeU8g2(sut, picture, U8g2ColumnOffset);

        Send(sut, 0xCA, 31);

        GrayscalePatterns.AssertShows(GrayscalePatterns.MapRows(picture, Width, Height, y => y < 32 ? y : null), buffer);
    }

    [Fact]
    public void DisplayModes_AllOffAllOnInverseAndNormal()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Width, Height);
        U8g2Init(sut);
        WriteTilesLikeU8g2(sut, picture, U8g2ColumnOffset);

        sut.WriteCommand(0xA4);
        GrayscalePatterns.AssertShows(new byte[Width * Height], buffer);

        sut.WriteCommand(0xA5);
        GrayscalePatterns.AssertShows(GrayscalePatterns.Map(picture, _ => 15), buffer);

        sut.WriteCommand(0xA7);
        GrayscalePatterns.AssertShows(GrayscalePatterns.Map(picture, level => (byte)(15 - level)), buffer);

        sut.WriteCommand(0xA6);
        GrayscalePatterns.AssertShows(picture, buffer);
    }

    [Fact]
    public void SleepMode_TurnsTheDisplayOffAndOn()
    {
        var (sut, buffer) = Create();
        U8g2Init(sut);

        sut.WriteCommand(0xAE);
        Assert.False(buffer.IsDisplayOn);

        sut.WriteCommand(0xAF);
        Assert.True(buffer.IsDisplayOn);
    }

    [Fact]
    public void ContrastCurrent_IsScaledByTheMasterCurrent()
    {
        var (sut, buffer) = Create();

        Assert.Equal(0x7F, buffer.Contrast);

        Send(sut, 0xC1, 0x80);
        Assert.Equal(0x80, buffer.Contrast);

        Send(sut, 0xC7, 0x07);
        Assert.Equal(0x40, buffer.Contrast);
    }

    [Fact]
    public void ColumnRemapWithoutNibbleRemap_ShowsTheNibblesOfAColumnInTheDatasheetOrder()
    {
        var (sut, buffer) = Create();
        U8g2Init(sut);

        // Datasheet Figure 10-5, A[1] = 1 and A[2] = 0: the first byte's high nibble is the right-most of the four pixels.
        Send(sut, 0xA0, 0x02, 0x11);
        Send(sut, 0x15, U8g2ColumnOffset, U8g2ColumnOffset);
        Send(sut, 0x75, 0, 0);
        sut.WriteCommand(0x5C);
        sut.WriteData([0x12, 0x34]);

        Assert.Equal(4, buffer.GetLevel(0, 0));
        Assert.Equal(3, buffer.GetLevel(1, 0));
        Assert.Equal(2, buffer.GetLevel(2, 0));
        Assert.Equal(1, buffer.GetLevel(3, 0));
    }

    [Fact]
    public void AddressWindow_WrapsInsideTheWindow()
    {
        var (sut, buffer) = Create();
        U8g2Init(sut);

        Send(sut, 0x15, 0x20, 0x21);
        Send(sut, 0x75, 0x10, 0x11);
        sut.WriteCommand(0x5C);
        sut.WriteData([0x11, 0x11, 0x11, 0x11, 0x22, 0x22, 0x22, 0x22]);
        sut.WriteData([0x33, 0x33]);

        // Columns 0x20 and 0x21 are panel columns 16 to 23; the 9th and 10th bytes wrapped to the window's start.
        Assert.Equal(3, buffer.GetLevel(16, 0x10));
        Assert.Equal(3, buffer.GetLevel(19, 0x10));
        Assert.Equal(1, buffer.GetLevel(20, 0x10));
        Assert.Equal(2, buffer.GetLevel(16, 0x11));
        Assert.Equal(0, buffer.GetLevel(24, 0x10));
        Assert.Equal(0, buffer.GetLevel(16, 0x12));
    }

    [Fact]
    public void VerticalAddressIncrement_FillsAColumnBeforeTheNext()
    {
        var (sut, buffer) = Create();
        U8g2Init(sut);

        Send(sut, 0xA0, 0x07, 0x11);
        Send(sut, 0x15, U8g2ColumnOffset, U8g2ColumnOffset + 1);
        Send(sut, 0x75, 0, 1);
        sut.WriteCommand(0x5C);
        sut.WriteData([0x11, 0x11, 0x22, 0x22, 0x33, 0x33, 0x44, 0x44]);

        Assert.Equal(1, buffer.GetLevel(0, 0));
        Assert.Equal(2, buffer.GetLevel(0, 1));
        Assert.Equal(3, buffer.GetLevel(4, 0));
        Assert.Equal(4, buffer.GetLevel(4, 1));
    }

    [Fact]
    public void Arguments_ArriveAsDataAlsoAcrossCalls()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Width, Height);
        U8g2Init(sut);
        WriteTilesLikeU8g2(sut, picture, U8g2ColumnOffset);

        sut.WriteCommand(0xA1);
        sut.WriteData([]);
        sut.WriteData([5]);

        GrayscalePatterns.AssertShows(GrayscalePatterns.MapRows(picture, Width, Height, y => y + 5), buffer);
    }

    [Fact]
    public void ACommandByte_DropsTheArgumentsNotYetReceived()
    {
        var (sut, buffer) = Create();
        U8g2Init(sut);

        sut.WriteCommand(0x15);
        sut.WriteData([0x20]);
        sut.WriteCommand(0x5C);
        sut.WriteData([0xFF, 0xFF]);

        // The column window was not changed: the RAM write went to column 0, outside the panel.
        Assert.All(buffer.GetFrame(), b => Assert.Equal(0, b));
    }

    [Fact]
    public void DataOutsideARamWrite_IsIgnoredAndTracedOnce()
    {
        using var capture = TraceCapture.Start();
        var (sut, buffer) = Create();
        U8g2Init(sut);

        sut.WriteData([0xFF, 0xFF]);
        sut.WriteData([0xFF]);

        Assert.All(buffer.GetFrame(), b => Assert.Equal(0, b));
        Assert.Equal(1, capture.Count(nameof(Ssd1322Controller), "data"));
    }

    [Fact]
    public void CommandLock_IgnoresEverythingButTheUnlock()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Width, Height);
        U8g2Init(sut);
        WriteTilesLikeU8g2(sut, picture, U8g2ColumnOffset);

        Send(sut, 0xFD, 0x16);
        sut.WriteCommand(0xA7);
        GrayscalePatterns.AssertShows(picture, buffer);

        Send(sut, 0xFD, 0x12);
        sut.WriteCommand(0xA7);
        GrayscalePatterns.AssertShows(GrayscalePatterns.Map(picture, level => (byte)(15 - level)), buffer);
    }

    [Fact]
    public void UnknownCommand_IsIgnoredAndTracedOnce()
    {
        using var capture = TraceCapture.Start();
        var (sut, _) = Create();

        sut.WriteCommand(0x40);
        sut.WriteCommands([0x40, 0x41]);

        Assert.Equal(1, capture.Count(nameof(Ssd1322Controller), "0x40"));
        Assert.Equal(1, capture.Count(nameof(Ssd1322Controller), "0x41"));
    }

    [Fact]
    public void GreyScaleTable_TakesItsFifteenArguments()
    {
        using var capture = TraceCapture.Start();
        var (sut, _) = Create();

        sut.WriteCommand(0xB8);
        sut.WriteData(new byte[15]);
        sut.WriteCommand(0x00);

        Assert.Equal(0, capture.Count(nameof(Ssd1322Controller)));

        sut.WriteCommand(0xB8);
        sut.WriteData(new byte[16]);

        Assert.Equal(1, capture.Count(nameof(Ssd1322Controller), "data"));
    }

    [Fact]
    public void Reset_TurnsTheDisplayOffAndKeepsTheRam()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Width, Height);
        U8g2Init(sut);
        WriteTilesLikeU8g2(sut, picture, U8g2ColumnOffset);
        var ram = sut.GetRam();

        sut.Reset();

        Assert.False(buffer.IsDisplayOn);
        Assert.Equal(ram, sut.GetRam());

        U8g2Init(sut);
        GrayscalePatterns.AssertShows(picture, buffer);
    }

    [Fact]
    public void BufferResized_IsDrawnAgainForTheNewSize()
    {
        var (sut, buffer) = Create();
        var picture = GrayscalePatterns.Create(Width, Height);
        U8g2Init(sut);
        WriteTilesLikeU8g2(sut, picture, U8g2ColumnOffset);

        buffer.Resize(128, 32);

        var expected = new byte[128 * 32];

        for (var y = 0; y < 32; y++)
        {
            picture.AsSpan(y * Width, 128).CopyTo(expected.AsSpan(y * 128));
        }

        GrayscalePatterns.AssertShows(expected, buffer);
    }

    [Fact]
    public void Disposed_IgnoresEverything()
    {
        var (sut, buffer) = Create();
        U8g2Init(sut);

        sut.Dispose();
        sut.WriteCommand(0xA5);

        Assert.All(buffer.GetFrame(), b => Assert.Equal(0, b));
    }

    [Theory]
    [InlineData(480, 0)]
    [InlineData(-1, 0)]
    [InlineData(367, 128)]
    public void Wiring_OutOfRange_Throws(
        int leftSegment,
        int topScanRow)
        => Assert.Throws<ArgumentOutOfRangeException>(
            () => new Ssd1322Controller(
                new GrayscaleFrameBuffer(),
                new GrayscaleOledWiring(leftSegment, IsSegmentDescending: true, topScanRow, IsScanRowDescending: false)));

    private static (Ssd1322Controller Sut, GrayscaleFrameBuffer Buffer) Create()
    {
        var buffer = new GrayscaleFrameBuffer(Width, Height);
        return (new Ssd1322Controller(buffer), buffer);
    }

    private static void Send(
        Ssd1322Controller sut,
        byte command,
        params byte[] arguments)
    {
        sut.WriteCommand(command);

        if (arguments.Length > 0)
        {
            sut.WriteData(arguments);
        }
    }

    /// <summary>
    /// U8g2's u8x8_d_ssd1322_256x64_init_seq (NHD 3.12"), then power save off.
    /// </summary>
    private static void U8g2Init(Ssd1322Controller sut)
    {
        Send(sut, 0xFD, 0x12);
        Send(sut, 0xAE);
        Send(sut, 0xB3, 0x91);
        Send(sut, 0xCA, 0x3F);
        Send(sut, 0xA2, 0x00);
        Send(sut, 0xA1, 0x00);
        Send(sut, 0xA0, 0x06, 0x11);
        Send(sut, 0xAB, 0x01);
        Send(sut, 0xB4, 0xA0, 0xFD);
        Send(sut, 0xC1, 0x9F);
        Send(sut, 0xC7, 0x0F);
        Send(sut, 0xB9);
        Send(sut, 0xB1, 0xE2);
        Send(sut, 0xD1, 0xA2, 0x20);
        Send(sut, 0xBB, 0x1F);
        Send(sut, 0xB6, 0x08);
        Send(sut, 0xBE, 0x07);
        Send(sut, 0xA6);
        Send(sut, 0xA9);
        Send(sut, 0xAF);
    }

    /// <summary>
    /// Writes the picture tile by tile as U8g2's u8x8_d_ssd1322_common does: per 8 x 8 tile a window of two column addresses
    /// and eight rows, 0x5C, then four bytes per row, the left pixel in the high nibble.
    /// </summary>
    private static void WriteTilesLikeU8g2(
        Ssd1322Controller sut,
        byte[] picture,
        byte columnOffset)
    {
        var packed = GrayscalePatterns.Pack(picture, Width, Height);
        var rowBytes = Width / 2;
        var tile = new byte[32];

        for (var tileY = 0; tileY < Height / 8; tileY++)
        {
            for (var tileX = 0; tileX < Width / 8; tileX++)
            {
                for (var row = 0; row < 8; row++)
                {
                    packed.AsSpan((((tileY * 8) + row) * rowBytes) + (tileX * 4), 4).CopyTo(tile.AsSpan(row * 4));
                }

                var column = (byte)(columnOffset + (tileX * 2));
                Send(sut, 0x15, column, (byte)(column + 1));
                Send(sut, 0x75, (byte)(tileY * 8), (byte)((tileY * 8) + 7));
                sut.WriteCommand(0x5C);
                sut.WriteData(tile);
            }
        }
    }
}