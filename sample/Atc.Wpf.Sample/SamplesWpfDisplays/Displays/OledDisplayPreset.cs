namespace Atc.Wpf.Sample.SamplesWpfDisplays.Displays;

/// <summary>
/// A common monochrome OLED module: its size in pixels, its controller chip and its colour.
/// </summary>
/// <param name="Name">The name shown in the sample.</param>
/// <param name="Columns">The pixel columns.</param>
/// <param name="Rows">The pixel rows.</param>
/// <param name="Chip">The controller chip: <see cref="DisplayMirrorChip.Ssd1306"/>, <see cref="DisplayMirrorChip.Ssd1309"/>,
/// <see cref="DisplayMirrorChip.Sh1106"/> or <see cref="DisplayMirrorChip.Sh1107"/>.</param>
/// <param name="Color">The pixel colour.</param>
public sealed record OledDisplayPreset(
    string Name,
    int Columns,
    int Rows,
    DisplayMirrorChip Chip,
    OledDisplayColor Color)
{
    /// <summary>
    /// Gets the presets of the common modules.
    /// </summary>
    public static IReadOnlyList<OledDisplayPreset> All { get; } =
    [
        new("0.91\" 128 x 32 SSD1306 (white)", 128, 32, DisplayMirrorChip.Ssd1306, OledDisplayColor.White),
        new("0.96\" 128 x 64 SSD1306 (white)", 128, 64, DisplayMirrorChip.Ssd1306, OledDisplayColor.White),
        new("0.96\" 128 x 64 SSD1306 (blue)", 128, 64, DisplayMirrorChip.Ssd1306, OledDisplayColor.Blue),
        new("0.96\" 128 x 64 SSD1306 (yellow-blue)", 128, 64, DisplayMirrorChip.Ssd1306, OledDisplayColor.YellowBlue),
        new("1.3\" 128 x 64 SH1106 (white)", 128, 64, DisplayMirrorChip.Sh1106, OledDisplayColor.White),
        new("1.54\" 128 x 64 SSD1309 (white)", 128, 64, DisplayMirrorChip.Ssd1309, OledDisplayColor.White),
        new("2.42\" 128 x 64 SSD1309 (yellow)", 128, 64, DisplayMirrorChip.Ssd1309, OledDisplayColor.Yellow),
        new("1.12\" 128 x 128 SH1107 (white)", 128, 128, DisplayMirrorChip.Sh1107, OledDisplayColor.White),
        new("1.3\" 64 x 128 SH1107 (white)", 64, 128, DisplayMirrorChip.Sh1107, OledDisplayColor.White),
    ];

    /// <summary>
    /// Gets a value indicating whether a chip is one of the monochrome OLED chips the presets use.
    /// </summary>
    /// <param name="chip">The chip.</param>
    /// <returns><see langword="true"/> for the SSD1306, SSD1309, SH1106 and SH1107.</returns>
    public static bool IsOledChip(DisplayMirrorChip chip)
        => chip is DisplayMirrorChip.Ssd1306 or DisplayMirrorChip.Ssd1309 or DisplayMirrorChip.Sh1106 or DisplayMirrorChip.Sh1107;

    /// <summary>
    /// Creates the emulator of an OLED chip on a buffer: an <see cref="Sh1107Controller"/> for the SH1107, an
    /// <see cref="Ssd1306Controller"/> for the SSD1306, SSD1309 and SH1106.
    /// </summary>
    /// <param name="chip">The chip.</param>
    /// <param name="buffer">The buffer it draws in.</param>
    /// <returns>The emulator in the chip's power-on state.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="chip"/> is not an OLED chip (see <see cref="IsOledChip"/>).</exception>
    public static IGraphicDisplayController CreateController(
        DisplayMirrorChip chip,
        MonochromeFrameBuffer buffer)
        => chip switch
        {
            DisplayMirrorChip.Sh1107 => new Sh1107Controller(buffer),
            DisplayMirrorChip.Sh1106 => new Ssd1306Controller(buffer, OledChip.Sh1106),
            DisplayMirrorChip.Ssd1309 => new Ssd1306Controller(buffer, OledChip.Ssd1309),
            DisplayMirrorChip.Ssd1306 => new Ssd1306Controller(buffer),
            _ => throw new ArgumentOutOfRangeException(nameof(chip), chip, "Not a monochrome OLED chip."),
        };

    /// <summary>
    /// Creates the emulator of the module's chip on a buffer.
    /// </summary>
    /// <param name="buffer">The buffer it draws in.</param>
    /// <returns>The emulator in the chip's power-on state.</returns>
    public IGraphicDisplayController CreateController(
        MonochromeFrameBuffer buffer)
        => CreateController(Chip, buffer);

    /// <inheritdoc />
    public override string ToString()
        => Name;
}