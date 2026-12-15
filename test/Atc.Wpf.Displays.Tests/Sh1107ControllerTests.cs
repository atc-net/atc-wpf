namespace Atc.Wpf.Displays.Tests;

/// <summary>
/// The SH1107 drives its COM lines from the RAM columns and its segments from the page bits (datasheet: the start line and the display
/// offset are column addresses, the segment remap reverses the pages); the buffer shows the libraries' native frame, x = RAM column and
/// y = page bit. The library streams are the init and per-page writes of Adafruit_SH110X and U8g2 (u8x8_d_sh1107.c), restated as bytes.
/// </summary>
[Collection(nameof(TraceTestGroup))]
public sealed class Sh1107ControllerTests
{
    private const int Pages = 16;

    /// <summary>
    /// Adafruit_SH1107::begin: setContrast(0x2F), then the init list (64 x 128), then 0xAF.
    /// </summary>
    private static readonly byte[] AdafruitInit64X128 =
    [
        0x81, 0x2F, 0xAE, 0xD5, 0x51, 0x20, 0x81, 0x4F, 0xAD, 0x8A, 0xA0, 0xC0, 0xDC, 0x00, 0xD3, 0x60, 0xD9, 0x22, 0xDB, 0x35,
        0xA8, 0x3F, 0xA4, 0xA6,
    ];

    /// <summary>
    /// The 128 x 128 display adds 0xD3 0x00 and 0xA8 0x7F after the list.
    /// </summary>
    private static readonly byte[] AdafruitInit128X128 = [.. AdafruitInit64X128, 0xD3, 0x00, 0xA8, 0x7F];

    /// <summary>
    /// u8x8_d_sh1107_64x128_noname_init_seq (0xDA 0x12 is not an SH1107 command), then power save off (0xAF).
    /// </summary>
    private static readonly byte[] U8g2Init64X128 =
    [
        0xAE, 0xDC, 0x00, 0x81, 0x2F, 0x20, 0xA0, 0xC0, 0xA8, 0x7F, 0xD3, 0x60, 0xD5, 0x51, 0xD9, 0x22, 0xDB, 0x35, 0xB0, 0xDA, 0x12,
        0xA4, 0xA6,
    ];

    /// <summary>
    /// u8x8_d_sh1107_128x128_init_seq (generic, Pimoroni and Seeed): no display offset, clock 0x50.
    /// </summary>
    private static readonly byte[] U8g2Init128X128 =
    [
        0xAE, 0xDC, 0x00, 0x81, 0x2F, 0x20, 0xA0, 0xC0, 0xA8, 0x7F, 0xD5, 0x50, 0xD9, 0x22, 0xDB, 0x35, 0xB0, 0xDA, 0x12, 0xA4, 0xA6,
    ];

    public static TheoryData<string> Libraries
        => ["Adafruit 64x128", "Adafruit 128x128", "U8g2 64x128", "U8g2 Pimoroni 128x128"];

    [Theory]
    [MemberData(nameof(Libraries))]
    public void LibraryInit_ShowsThePictureUpright(string library)
    {
        var (width, init, isU8g2) = Library(library);
        var buffer = new MonochromeFrameBuffer(width, 128);
        using var capture = TraceCapture.Start();
        using var sut = new Sh1107Controller(buffer);

        sut.WriteCommands(init);
        sut.WriteCommand(0xAF);

        if (isU8g2)
        {
            SendU8g2(sut, width, xOffset: 0, Picture(width));
        }
        else
        {
            SendAdafruit(sut, width, Picture(width));
        }

        Assert.True(buffer.IsDisplayOn);
        AssertPicture(buffer, (x, y) => IsLit(width, x, y));

        // U8g2's 0xDA is not a command of the SH1107 (datasheet command table); the 0x12 after it sets the column's high bits.
        Assert.Equal(isU8g2 ? 1 : 0, capture.Count(nameof(Sh1107Controller)));
        Assert.Equal(isU8g2 ? 1 : 0, capture.Count(nameof(Sh1107Controller), "0xDA"));
    }

    [Fact]
    public void U8g2Generic128X128_WithItsColumnOffsetOnTheFirstComLine_IsUpright()
    {
        // The generic U8g2 128 x 128 writes column x + 96 (high nibbles 0x16 to 0x1D, the column kept inside 128): a module whose first
        // line is wired to COM 96.
        var buffer = new MonochromeFrameBuffer(128, 128);
        using var sut = new Sh1107Controller(buffer, firstComLine: 96);

        sut.WriteCommands(U8g2Init128X128);
        sut.WriteCommand(0xAF);
        SendU8g2(sut, 128, xOffset: 96, Picture(128));

        AssertPicture(buffer, (x, y) => IsLit(128, x, y));
    }

    [Fact]
    public void U8g2FlipMode0_TurnsThePictureBy180Degrees()
    {
        // U8g2's flip0 sequence: 0xA1, 0xC8. Both act on the picture at once.
        var buffer = new MonochromeFrameBuffer(64, 128);
        using var sut = new Sh1107Controller(buffer);
        sut.WriteCommands(U8g2Init64X128);
        sut.WriteCommand(0xAF);
        SendU8g2(sut, 64, xOffset: 0, Picture(64));

        sut.WriteCommands([0xA1, 0xC8]);

        AssertPicture(buffer, (x, y) => IsLit(64, 63 - x, 127 - y));
    }

    [Fact]
    public void Tk078f288Offsets_FitTheDefaultWiringOfAn80ColumnPanel()
    {
        // u8x8_d_sh1107_tk078f288_80x128: display offset 0x68 and multiplex 0x4F, columns from 0.
        var buffer = new MonochromeFrameBuffer(80, 128);
        using var sut = new Sh1107Controller(buffer);

        sut.WriteCommands([0xD3, 0x68, 0xA8, 0x4F, 0xA0, 0xC0, 0xAF]);
        SendAdafruit(sut, 80, Picture(80));

        AssertPicture(buffer, (x, y) => IsLit(80, x, y));
    }

    [Theory]
    [InlineData(64, 96)]
    [InlineData(80, 104)]
    [InlineData(128, 0)]
    [InlineData(132, 0)]
    public void FirstComLine_DefaultsToThePanelCentredOnCom0(
        int width,
        int expected)
    {
        using var sut = new Sh1107Controller(new MonochromeFrameBuffer(width, 128));

        Assert.Equal(expected, sut.FirstComLine);
    }

    [Fact]
    public void ColumnsPastTheRam_AreDark()
    {
        var buffer = new MonochromeFrameBuffer(132, 128);
        using var sut = new Sh1107Controller(buffer, firstComLine: 0);
        FillPage0(sut);

        Assert.True(buffer.GetPixel(127, 0));
        Assert.False(buffer.GetPixel(128, 0));
    }

    [Fact]
    public void MemoryMode_TakesNoParameter()
    {
        var buffer = new MonochromeFrameBuffer(128, 128);
        using var sut = new Sh1107Controller(buffer);

        sut.WriteCommands([0x20, 0xAF]);

        Assert.True(buffer.IsDisplayOn);
    }

    [Fact]
    public void VerticalAddressing_AdvancesThePageAndWrapsItInTheColumn()
    {
        var buffer = new MonochromeFrameBuffer(128, 128);
        using var sut = new Sh1107Controller(buffer);
        sut.WriteCommands([0x21, 0x10, 0x05, 0xBE]);

        sut.WriteData([0x01, 0x01, 0x01]);

        Assert.True(buffer.GetPixel(5, 14 * 8));
        Assert.True(buffer.GetPixel(5, 15 * 8));
        Assert.True(buffer.GetPixel(5, 0));
        Assert.Equal(5, sut.ColumnPointer);
        Assert.Equal(1, sut.PagePointer);
    }

    [Fact]
    public void PageAddressing_WrapsTheColumnInThePage()
    {
        var buffer = new MonochromeFrameBuffer(128, 128);
        using var sut = new Sh1107Controller(buffer);
        sut.WriteCommands([0xAF, 0x17, 0x0F, 0xB2]);

        sut.WriteData([0x01, 0x01]);

        Assert.True(buffer.GetPixel(127, 16));
        Assert.True(buffer.GetPixel(0, 16));
        Assert.Equal(2, sut.PagePointer);
        Assert.Equal(1, sut.ColumnPointer);
    }

    [Fact]
    public void StartLine_IsADoubleByteCommandInColumns_And0X40IsNotACommand()
    {
        var buffer = new MonochromeFrameBuffer(128, 128);
        using var capture = TraceCapture.Start();
        using var sut = new Sh1107Controller(buffer);
        sut.WriteCommands([0xAF, 0x10, 0x05, 0xB0]);
        sut.WriteData([0x01]);

        sut.WriteCommands([0xDC, 0x05, 0x40]);

        Assert.Equal(5, sut.StartLine);
        Assert.True(buffer.GetPixel(0, 0));
        Assert.False(buffer.GetPixel(5, 0));
        Assert.Equal(1, capture.Count(nameof(Sh1107Controller), "0x40"));
    }

    [Fact]
    public void DisplayOffset_PutsTheStartLineOnThatCom()
    {
        // Datasheet: "if COM16 is the display start line, the value should be 10H".
        var buffer = new MonochromeFrameBuffer(128, 128);
        using var sut = new Sh1107Controller(buffer);
        sut.WriteCommands([0xAF, 0x10, 0x00, 0xB0]);
        sut.WriteData([0x01]);

        sut.WriteCommands([0xD3, 0x10]);

        Assert.True(buffer.GetPixel(16, 0));
        Assert.False(buffer.GetPixel(0, 0));
    }

    [Fact]
    public void MultiplexRatio_DarkensTheLinesPastIt()
    {
        var buffer = new MonochromeFrameBuffer(128, 128);
        using var sut = new Sh1107Controller(buffer);
        FillPage0(sut);

        sut.WriteCommands([0xA8, 0x3F]);

        Assert.True(buffer.GetPixel(63, 0));
        Assert.False(buffer.GetPixel(64, 0));
        Assert.Equal(63, sut.MultiplexRatio);
    }

    [Fact]
    public void ComScanReversed_MirrorsTheColumnsAtOnce()
    {
        var buffer = new MonochromeFrameBuffer(128, 128);
        using var sut = new Sh1107Controller(buffer);
        sut.WriteCommands([0xAF, 0x10, 0x02, 0xB0]);
        sut.WriteData([0x01]);

        sut.WriteCommand(0xCF);

        Assert.True(sut.IsComScanReversed);
        Assert.True(buffer.GetPixel(125, 0));
        Assert.False(buffer.GetPixel(2, 0));
    }

    [Fact]
    public void SegmentRemap_ReversesThePageBitsAtOnce()
    {
        var buffer = new MonochromeFrameBuffer(128, 128);
        using var sut = new Sh1107Controller(buffer);
        sut.WriteCommands([0xAF, 0x10, 0x00, 0xB0]);
        sut.WriteData([0x02]);

        sut.WriteCommand(0xA1);

        Assert.True(buffer.GetPixel(0, 126));
        Assert.False(buffer.GetPixel(0, 1));
    }

    [Fact]
    public void DcDcSetting_ConsumesItsParameter()
    {
        var buffer = new MonochromeFrameBuffer(128, 128);
        using var capture = TraceCapture.Start();
        using var sut = new Sh1107Controller(buffer);

        sut.WriteCommands([0xAD, 0x8A, 0xAF]);

        Assert.True(buffer.IsDisplayOn);
        Assert.Equal(0, capture.Count(nameof(Sh1107Controller)));
    }

    [Fact]
    public void ReadModifyWrite_ReturnsTheColumnOnEnd()
    {
        var buffer = new MonochromeFrameBuffer(128, 128);
        using var sut = new Sh1107Controller(buffer);
        sut.WriteCommands([0x10, 0x07, 0xB0, 0xE0]);
        sut.WriteData([0x01, 0x01, 0x01]);

        sut.WriteCommand(0xEE);

        Assert.Equal(7, sut.ColumnPointer);
    }

    [Fact]
    public void ContrastInvertAndEntireDisplayOn_ReachTheBuffer()
    {
        var buffer = new MonochromeFrameBuffer(128, 128);
        using var sut = new Sh1107Controller(buffer);

        Assert.Equal(0x80, buffer.Contrast);

        sut.WriteCommands([0x81, 0x2F, 0xA7, 0xA5]);

        Assert.Equal(0x2F, buffer.Contrast);
        Assert.True(buffer.IsInverted);
        Assert.True(buffer.IsEntireDisplayOn);
    }

    [Fact]
    public void Reset_RestoresThePowerOnStateAndKeepsTheRam()
    {
        var buffer = new MonochromeFrameBuffer(128, 128);
        using var sut = new Sh1107Controller(buffer);
        sut.WriteCommands([0xAF, 0x81, 0x10, 0xD3, 0x10, 0xDC, 0x03, 0xA8, 0x3F, 0xA1, 0xC8, 0x21, 0x10, 0x00, 0xB0]);
        sut.WriteData([0x01]);

        sut.Reset();

        Assert.False(buffer.IsDisplayOn);
        Assert.Equal(0x80, buffer.Contrast);
        Assert.Equal(0, sut.DisplayOffset);
        Assert.Equal(0, sut.StartLine);
        Assert.Equal(127, sut.MultiplexRatio);
        Assert.False(sut.IsSegmentRemapped);
        Assert.False(sut.IsComScanReversed);
        Assert.Equal(0x01, sut.GetRam()[0]);

        // Page addressing again: a write advances the column.
        sut.WriteData([0x00]);
        Assert.Equal(1, sut.ColumnPointer);
    }

    [Fact]
    public void UnknownCommand_IsTracedOnceAndTakesNoParameter()
    {
        var buffer = new MonochromeFrameBuffer(128, 128);
        using var capture = TraceCapture.Start();
        using var sut = new Sh1107Controller(buffer);

        sut.WriteCommands([0x8D, 0x14, 0x8D, 0xAF]);

        Assert.True(buffer.IsDisplayOn);
        Assert.Equal(1, capture.Count(nameof(Sh1107Controller), "0x8D"));
    }

    [Fact]
    public void BufferResize_DrawsTheRamAgain()
    {
        var buffer = new MonochromeFrameBuffer(64, 128);
        using var sut = new Sh1107Controller(buffer, firstComLine: 0);
        sut.WriteCommands([0xAF, 0x10, 0x00, 0xB0]);
        sut.WriteData([0x01]);

        buffer.Resize(128, 128);

        Assert.True(buffer.GetPixel(0, 0));
    }

    [Fact]
    public void Dispose_MakesTheControllerInert()
    {
        var buffer = new MonochromeFrameBuffer(128, 128);
        var sut = new Sh1107Controller(buffer);

        sut.Dispose();
        sut.WriteCommand(0xAF);
        sut.Reset();

        Assert.False(buffer.IsDisplayOn);
    }

    [Fact]
    public void FirstComLine_IsChecked()
    {
        using var sut = new Sh1107Controller(new MonochromeFrameBuffer(128, 128));

        Assert.Throws<ArgumentOutOfRangeException>(() => sut.FirstComLine = 128);
        Assert.Throws<ArgumentOutOfRangeException>(() => new Sh1107Controller(new MonochromeFrameBuffer(128, 128), firstComLine: -1));
        Assert.Throws<ArgumentNullException>(() => new Sh1107Controller(null!));
    }

    private static (int Width, byte[] Init, bool IsU8g2) Library(string library)
        => library switch
        {
            "Adafruit 64x128" => (64, AdafruitInit64X128, false),
            "Adafruit 128x128" => (128, AdafruitInit128X128, false),
            "U8g2 64x128" => (64, U8g2Init64X128, true),
            _ => (128, U8g2Init128X128, true),
        };

    /// <summary>
    /// Lights the top row of every RAM column.
    /// </summary>
    private static void FillPage0(Sh1107Controller controller)
    {
        controller.WriteCommands([0xAF, 0x10, 0x00, 0xB0]);
        controller.WriteData(Enumerable.Repeat((byte)0x01, 128).ToArray());
    }

    /// <summary>
    /// An asymmetric picture: three dots at the top left, one in the middle and one at the bottom right.
    /// </summary>
    private static bool IsLit(
        int width,
        int x,
        int y)
        => (x, y) is (0, 0) or (2, 0) or (0, 3) or (5, 64) || (x == width - 1 && y == 127);

    private static byte[] Picture(int width)
    {
        var pages = new byte[width * Pages];

        for (var y = 0; y < 128; y++)
        {
            for (var x = 0; x < width; x++)
            {
                if (IsLit(width, x, y))
                {
                    pages[((y / 8) * width) + x] |= (byte)(1 << (y % 8));
                }
            }
        }

        return pages;
    }

    /// <summary>
    /// Adafruit_SH110X::display(): per page 0xB0 + p, 0x10 + (column >> 4), column &amp; 0xF, then WIDTH data bytes.
    /// </summary>
    private static void SendAdafruit(
        Sh1107Controller controller,
        int width,
        byte[] pages)
    {
        for (var page = 0; page < Pages; page++)
        {
            controller.WriteCommands([(byte)(0xB0 + page), 0x10, 0x00]);
            controller.WriteData(pages.AsSpan(page * width, width));
        }
    }

    /// <summary>
    /// U8g2's DRAW_TILE: 0x10 | (x >> 4), x &amp; 15, 0xB0 | page, then 8 bytes, with x = tile * 8 + x offset.
    /// </summary>
    private static void SendU8g2(
        Sh1107Controller controller,
        int width,
        int xOffset,
        byte[] pages)
    {
        for (var page = 0; page < Pages; page++)
        {
            for (var tile = 0; tile < width / 8; tile++)
            {
                var x = (tile * 8) + xOffset;
                controller.WriteCommands([(byte)(0x10 | (x >> 4)), (byte)(x & 15), (byte)(0xB0 | page)]);
                controller.WriteData(pages.AsSpan((page * width) + (tile * 8), 8));
            }
        }
    }

    private static void AssertPicture(
        MonochromeFrameBuffer buffer,
        Func<int, int, bool> expected)
    {
        var wrong = new List<string>();

        for (var y = 0; y < buffer.Height; y++)
        {
            for (var x = 0; x < buffer.Width; x++)
            {
                if (buffer.GetPixel(x, y) != expected(x, y))
                {
                    wrong.Add($"({x}, {y})");
                }
            }
        }

        Assert.True(wrong.Count == 0, $"{wrong.Count} wrong pixels, first: {string.Join(" ", wrong.Take(8))}");
    }
}