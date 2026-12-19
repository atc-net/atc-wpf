namespace Atc.Wpf.Displays.Tests;

/// <summary>
/// The GC9A01, ST7796S and ILI9488: each library's init stream byte for byte (TFT_eSPI's TFT_Drivers/GC9A01_Init.h, ST7796_Init.h and
/// ILI9488_Init.h with their *_Rotation.h, and Adafruit_GC9A01A's initcmd table), then setRotation(0) and a marker drawn as the libraries
/// draw a pixel. The stream must run without a trace warning, switch the display on and show the marker upright at the top-left.
/// In the trace group because the tests count trace messages.
/// </summary>
[Collection(nameof(TraceTestGroup))]
public sealed class TftControllerChipTests
{
    private const int Black = 0x000000;
    private const int Red = 0xFF0000;
    private const int Green = 0x00FF00;
    private const int Blue = 0x0000FF;

    /// <summary>
    /// TFT_eSPI GC9A01_Init.h, in order. It sends no MADCTL: rotation 0 (0x08, BGR only) follows. B6 00 20 sets SS, the source scan
    /// direction S360 to S1 (GC9A01 datasheet 6.3.3), which mirrors the columns in place of MADCTL's MX.
    /// </summary>
    private static readonly (byte Command, byte[] Data)[] TftEspiGc9a01Init =
    [
        (0xEF, []), (0xEB, [0x14]), (0xFE, []), (0xEF, []), (0xEB, [0x14]),
        (0x84, [0x40]), (0x85, [0xFF]), (0x86, [0xFF]), (0x87, [0xFF]), (0x88, [0x0A]), (0x89, [0x21]), (0x8A, [0x00]), (0x8B, [0x80]),
        (0x8C, [0x01]), (0x8D, [0x01]), (0x8E, [0xFF]), (0x8F, [0xFF]),
        (0xB6, [0x00, 0x20]), (0x3A, [0x05]), (0x90, [0x08, 0x08, 0x08, 0x08]), (0xBD, [0x06]), (0xBC, [0x00]), (0xFF, [0x60, 0x01, 0x04]),
        (0xC3, [0x13]), (0xC4, [0x13]), (0xC9, [0x22]), (0xBE, [0x11]), (0xE1, [0x10, 0x0E]), (0xDF, [0x21, 0x0C, 0x02]),
        (0xF0, [0x45, 0x09, 0x08, 0x08, 0x26, 0x2A]), (0xF1, [0x43, 0x70, 0x72, 0x36, 0x37, 0x6F]),
        (0xF2, [0x45, 0x09, 0x08, 0x08, 0x26, 0x2A]), (0xF3, [0x43, 0x70, 0x72, 0x36, 0x37, 0x6F]),
        (0xED, [0x1B, 0x0B]), (0xAE, [0x77]), (0xCD, [0x63]), (0x70, [0x07, 0x07, 0x04, 0x0E, 0x0F, 0x09, 0x07, 0x08, 0x03]), (0xE8, [0x34]),
        (0x62, [0x18, 0x0D, 0x71, 0xED, 0x70, 0x70, 0x18, 0x0F, 0x71, 0xEF, 0x70, 0x70]),
        (0x63, [0x18, 0x11, 0x71, 0xF1, 0x70, 0x70, 0x18, 0x13, 0x71, 0xF3, 0x70, 0x70]),
        (0x64, [0x28, 0x29, 0xF1, 0x01, 0xF1, 0x00, 0x07]), (0x66, [0x3C, 0x00, 0xCD, 0x67, 0x45, 0x45, 0x10, 0x00, 0x00, 0x00]),
        (0x67, [0x00, 0x3C, 0x00, 0x00, 0x00, 0x01, 0x54, 0x10, 0x32, 0x98]), (0x74, [0x10, 0x85, 0x80, 0x00, 0x00, 0x4E, 0x00]),
        (0x98, [0x3E, 0x07]), (0x35, []), (0x21, []), (0x11, []), (0x29, []),
        (0x36, [0x08]),
    ];

    /// <summary>
    /// Adafruit_GC9A01A initcmd (software reset first, as without a reset pin; the 0x70 line is commented out there), then setRotation(0) = 0x48
    /// (MX | BGR). B6 00 00 leaves SS off: MADCTL's MX mirrors the columns instead.
    /// </summary>
    private static readonly (byte Command, byte[] Data)[] AdafruitGc9a01aInit =
    [
        (0x01, []),
        (0xEF, []), (0xEB, [0x14]), (0xFE, []), (0xEF, []), (0xEB, [0x14]),
        (0x84, [0x40]), (0x85, [0xFF]), (0x86, [0xFF]), (0x87, [0xFF]), (0x88, [0x0A]), (0x89, [0x21]), (0x8A, [0x00]), (0x8B, [0x80]),
        (0x8C, [0x01]), (0x8D, [0x01]), (0x8E, [0xFF]), (0x8F, [0xFF]),
        (0xB6, [0x00, 0x00]), (0x36, [0x48]), (0x3A, [0x05]), (0x90, [0x08, 0x08, 0x08, 0x08]), (0xBD, [0x06]), (0xBC, [0x00]),
        (0xFF, [0x60, 0x01, 0x04]), (0xC3, [0x13]), (0xC4, [0x13]), (0xC9, [0x22]), (0xBE, [0x11]), (0xE1, [0x10, 0x0E]),
        (0xDF, [0x21, 0x0C, 0x02]),
        (0xF0, [0x45, 0x09, 0x08, 0x08, 0x26, 0x2A]), (0xF1, [0x43, 0x70, 0x72, 0x36, 0x37, 0x6F]),
        (0xF2, [0x45, 0x09, 0x08, 0x08, 0x26, 0x2A]), (0xF3, [0x43, 0x70, 0x72, 0x36, 0x37, 0x6F]),
        (0xED, [0x1B, 0x0B]), (0xAE, [0x77]), (0xCD, [0x63]), (0xE8, [0x34]),
        (0x62, [0x18, 0x0D, 0x71, 0xED, 0x70, 0x70, 0x18, 0x0F, 0x71, 0xEF, 0x70, 0x70]),
        (0x63, [0x18, 0x11, 0x71, 0xF1, 0x70, 0x70, 0x18, 0x13, 0x71, 0xF3, 0x70, 0x70]),
        (0x64, [0x28, 0x29, 0xF1, 0x01, 0xF1, 0x00, 0x07]), (0x66, [0x3C, 0x00, 0xCD, 0x67, 0x45, 0x45, 0x10, 0x00, 0x00, 0x00]),
        (0x67, [0x00, 0x3C, 0x00, 0x00, 0x00, 0x01, 0x54, 0x10, 0x32, 0x98]), (0x74, [0x10, 0x85, 0x80, 0x00, 0x00, 0x4E, 0x00]),
        (0x98, [0x3E, 0x07]), (0x35, []), (0x21, []), (0x11, []), (0x29, []),
        (0x36, [0x48]),
    ];

    /// <summary>
    /// TFT_eSPI ST7796_Init.h, in order (the delays left out), then setRotation(0) = 0x48 (MX | BGR, the default colour order).
    /// </summary>
    private static readonly (byte Command, byte[] Data)[] TftEspiSt7796Init =
    [
        (0x01, []), (0x11, []), (0xF0, [0xC3]), (0xF0, [0x96]), (0x36, [0x48]), (0x3A, [0x55]), (0xB4, [0x01]), (0xB6, [0x80, 0x02, 0x3B]),
        (0xE8, [0x40, 0x8A, 0x00, 0x00, 0x29, 0x19, 0xA5, 0x33]), (0xC1, [0x06]), (0xC2, [0xA7]), (0xC5, [0x18]),
        (0xE0, [0xF0, 0x09, 0x0B, 0x06, 0x04, 0x15, 0x2F, 0x54, 0x42, 0x3C, 0x17, 0x14, 0x18, 0x1B]),
        (0xE1, [0xE0, 0x09, 0x0B, 0x06, 0x04, 0x03, 0x2B, 0x43, 0x42, 0x3B, 0x16, 0x14, 0x17, 0x1B]),
        (0xF0, [0x3C]), (0xF0, [0x69]), (0x29, []),
        (0x36, [0x48]),
    ];

    /// <summary>
    /// TFT_eSPI ILI9488_Init.h, in order, with the plain SPI branch of COLMOD (0x66, 18 bits per pixel), then setRotation(0) = 0x48.
    /// </summary>
    private static readonly (byte Command, byte[] Data)[] TftEspiIli9488Init =
    [
        (0xE0, [0x00, 0x03, 0x09, 0x08, 0x16, 0x0A, 0x3F, 0x78, 0x4C, 0x09, 0x0A, 0x08, 0x16, 0x1A, 0x0F]),
        (0xE1, [0x00, 0x16, 0x19, 0x03, 0x0F, 0x05, 0x32, 0x45, 0x46, 0x04, 0x0E, 0x0D, 0x35, 0x37, 0x0F]),
        (0xC0, [0x17, 0x15]), (0xC1, [0x41]), (0xC5, [0x00, 0x12, 0x80]), (0x36, [0x48]), (0x3A, [0x66]), (0xB0, [0x00]), (0xB1, [0xA0]),
        (0xB4, [0x02]), (0xB6, [0x02, 0x02, 0x3B]), (0xB7, [0xC6]), (0xF7, [0xA9, 0x51, 0x2C, 0x82]), (0x11, []), (0x29, []),
        (0x36, [0x48]),
    ];

    private static readonly byte[] Red565 = [0xF8, 0x00];
    private static readonly byte[] Green565 = [0x07, 0xE0];
    private static readonly byte[] Blue565 = [0x00, 0x1F];
    private static readonly byte[] Red666 = [0xFC, 0x00, 0x00];
    private static readonly byte[] Green666 = [0x00, 0xFC, 0x00];
    private static readonly byte[] Blue666 = [0x00, 0x00, 0xFC];

    public static TheoryData<string> LibraryInits
        => ["TFT_eSPI GC9A01", "Adafruit_GC9A01A", "TFT_eSPI ST7796", "TFT_eSPI ILI9488"];

    [Theory]
    [MemberData(nameof(LibraryInits))]
    public void LibraryInit_Rotation0_ShowsTheMarkerUprightWithoutWarnings(
        string library)
    {
        var (chip, width, height, init, is18Bit) = Library(library);
        var buffer = new ColorFrameBuffer(width, height);
        using var capture = TraceCapture.Start();
        using var controller = new TftController(buffer, chip);

        Send(controller, init);
        DrawMarker(controller, is18Bit);

        Assert.Equal(0, capture.Count(nameof(TftController), $"({chip})"));
        Assert.True(buffer.IsDisplayOn);
        Assert.False(buffer.IsSleeping);
        Assert.False(buffer.IsInverted);
        AssertMarkerAt(buffer, mirrorColumns: false, mirrorRows: false);
    }

    [Theory]
    [InlineData(TftChip.Gc9a01, 240, 240, true, true)]
    [InlineData(TftChip.St7796, 320, 480, true, false)]
    [InlineData(TftChip.Ili9488, 320, 480, true, false)]
    public void Chip_HasItsRamAndPanel(
        TftChip chip,
        int ramWidth,
        int ramHeight,
        bool isPanelBgr,
        bool isPanelInverted)
    {
        using var controller = new TftController(new ColorFrameBuffer(ramWidth, ramHeight), chip);

        Assert.Equal(ramWidth, controller.RamWidth);
        Assert.Equal(ramHeight, controller.RamHeight);
        Assert.Equal(isPanelBgr, controller.IsPanelBgr);
        Assert.Equal(isPanelInverted, controller.IsPanelInverted);
    }

    [Theory]
    [InlineData((byte)0x08, (byte)0x00, true, false)]
    [InlineData((byte)0x08, (byte)0x20, false, false)]
    [InlineData((byte)0x48, (byte)0x00, false, false)]
    [InlineData((byte)0x48, (byte)0x20, true, false)]
    [InlineData((byte)0x48, (byte)0x40, false, true)]
    [InlineData((byte)0x48, (byte)0x60, true, true)]
    public void Gc9a01_SourceAndGateScanDirection_MirrorThePanel(
        byte madctl,
        byte scan,
        bool mirrorColumns,
        bool mirrorRows)
    {
        // GC9A01 datasheet 6.3.3: B6's second parameter holds GS (bit 6, the gate scan G32 to G1) and SS (bit 5, the source scan S360 to S1).
        var buffer = new ColorFrameBuffer(240, 240);
        using var controller = new TftController(buffer, TftChip.Gc9a01);
        Send(controller, [(0x11, []), (0x29, []), (0x3A, [0x55]), (0xB6, [0x00, scan]), (0x36, [madctl])]);

        DrawMarker(controller, is18Bit: false);

        AssertMarkerAt(buffer, mirrorColumns, mirrorRows);
    }

    [Fact]
    public void St7796_SourceScanDirection_IsTheSecondOfThreeParameters()
    {
        // ST7796S datasheet 9.3.7: DFC (B6) takes three parameters; GS (bit 6) and SS (bit 5) are in the second.
        var buffer = new ColorFrameBuffer(320, 480);
        using var controller = new TftController(buffer, TftChip.St7796);
        Send(controller, [(0x11, []), (0x29, []), (0x3A, [0x55]), (0xB6, [0x80, 0x22, 0x3B]), (0x36, [0x08])]);

        DrawMarker(controller, is18Bit: false);

        AssertMarkerAt(buffer, mirrorColumns: false, mirrorRows: false);
    }

    [Theory]
    [InlineData(TftChip.Gc9a01)]
    [InlineData(TftChip.St7796)]
    [InlineData(TftChip.Ili9488)]
    public void SoftwareReset_KeepsMadctl(TftChip chip)
    {
        // GC9A01 and ST7796S datasheets: MADCTL is "No change" after a software reset. The power-on format is 18 bits per pixel.
        var buffer = new ColorFrameBuffer(chip == TftChip.Gc9a01 ? 240 : 320, chip == TftChip.Gc9a01 ? 240 : 480);
        using var controller = new TftController(buffer, chip);
        Send(controller, [(0x36, [0x48]), (0x01, []), (0x11, []), (0x29, [])]);

        DrawMarker(controller, is18Bit: true);

        AssertMarkerAt(buffer, mirrorColumns: false, mirrorRows: false);
    }

    [Fact]
    public void Gc9a01_HardwareReset_ClearsTheScanDirection()
    {
        // GC9A01 datasheet 6.3.3: GS and SS are 0 after power-on and a hardware reset (it lists no software reset value: kept).
        var buffer = new ColorFrameBuffer(240, 240);
        using var controller = new TftController(buffer, TftChip.Gc9a01);
        Send(controller, [(0xB6, [0x00, 0x20]), (0x01, [])]);
        controller.Reset();
        Send(controller, [(0x11, []), (0x29, []), (0x3A, [0x55]), (0x36, [0x08])]);

        DrawMarker(controller, is18Bit: false);

        AssertMarkerAt(buffer, mirrorColumns: true, mirrorRows: false);
    }

    [Fact]
    public void Gc9a01_SoftwareReset_KeepsTheScanDirection()
    {
        var buffer = new ColorFrameBuffer(240, 240);
        using var controller = new TftController(buffer, TftChip.Gc9a01);
        Send(controller, [(0xB6, [0x00, 0x20]), (0x01, []), (0x11, []), (0x29, []), (0x3A, [0x55]), (0x36, [0x08])]);

        DrawMarker(controller, is18Bit: false);

        AssertMarkerAt(buffer, mirrorColumns: false, mirrorRows: false);
    }

    [Theory]
    [InlineData(TftChip.Gc9a01, 0)]
    [InlineData(TftChip.St7796, 1)]
    [InlineData(TftChip.Ili9488, 1)]
    public void Colmod12Bit_IsAFormatOnlyWhereTheChipHasIt(
        TftChip chip,
        int expectedWarnings)
    {
        // GC9A01 datasheet 6.2.22: DBI 011 = 12 bits per pixel. ST7796S datasheet 9.2.32: 16, 18 and 24 bits only.
        // ILI9488: no 12-bit format (⚠️ derived from the ILI9341; no datasheet read).
        using var capture = TraceCapture.Start();
        using var controller = new TftController(new ColorFrameBuffer(240, 240), chip);

        Send(controller, [(0x3A, [0x03])]);

        Assert.Equal(expectedWarnings, capture.Count(nameof(TftController), $"({chip})", "pixel format"));
    }

    [Fact]
    public void Constructor_UnknownChip_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new TftController(new ColorFrameBuffer(240, 240), (TftChip)99));

    private static (TftChip Chip, int Width, int Height, (byte Command, byte[] Data)[] Init, bool Is18Bit) Library(
        string library)
        => library switch
        {
            "TFT_eSPI GC9A01" => (TftChip.Gc9a01, 240, 240, TftEspiGc9a01Init, false),
            "Adafruit_GC9A01A" => (TftChip.Gc9a01, 240, 240, AdafruitGc9a01aInit, false),
            "TFT_eSPI ST7796" => (TftChip.St7796, 320, 480, TftEspiSt7796Init, false),
            "TFT_eSPI ILI9488" => (TftChip.Ili9488, 320, 480, TftEspiIli9488Init, true),
            _ => throw new ArgumentOutOfRangeException(nameof(library), library, message: null),
        };

    private static void Send(
        TftController controller,
        (byte Command, byte[] Data)[] stream)
    {
        foreach (var (command, data) in stream)
        {
            controller.WriteCommand(command);

            if (data.Length > 0)
            {
                controller.WriteData(data);
            }
        }
    }

    /// <summary>
    /// Red at logical (0, 0), green at (1, 0), blue at (0, 1), each as the libraries draw a pixel: CASET and RASET of one pixel, then RAMWR.
    /// </summary>
    private static void DrawMarker(
        TftController controller,
        bool is18Bit)
    {
        (int X, int Y, byte[] Color)[] marker = is18Bit
            ? [(0, 0, Red666), (1, 0, Green666), (0, 1, Blue666)]
            : [(0, 0, Red565), (1, 0, Green565), (0, 1, Blue565)];

        foreach (var (x, y, color) in marker)
        {
            Send(controller, [(0x2A, [0, (byte)x, 0, (byte)x]), (0x2B, [0, (byte)y, 0, (byte)y]), (0x2C, color)]);
        }
    }

    private static void AssertMarkerAt(
        ColorFrameBuffer buffer,
        bool mirrorColumns,
        bool mirrorRows)
    {
        int X(int x) => mirrorColumns ? buffer.Width - 1 - x : x;
        int Y(int y) => mirrorRows ? buffer.Height - 1 - y : y;

        Assert.Equal(Red, Rgb(buffer, X(0), Y(0)));
        Assert.Equal(Green, Rgb(buffer, X(1), Y(0)));
        Assert.Equal(Blue, Rgb(buffer, X(0), Y(1)));
        Assert.Equal(Black, Rgb(buffer, X(1), Y(1)));
        Assert.Equal(Black, Rgb(buffer, X(buffer.Width - 1), Y(0)));
        Assert.Equal(Black, Rgb(buffer, X(0), Y(buffer.Height - 1)));
    }

    private static int Rgb(
        ColorFrameBuffer buffer,
        int x,
        int y)
    {
        var color = buffer.GetPixel(x, y);
        return (color.R << 16) | (color.G << 8) | color.B;
    }
}