namespace Atc.Wpf.Sample.SamplesWpfDisplays.Displays;

/// <summary>
/// A common greyscale OLED module: its size in pixels, its controller chip, its colour and how its panel is wired to the chip.
/// </summary>
/// <param name="Name">The name shown in the sample.</param>
/// <param name="Columns">The pixel columns.</param>
/// <param name="Rows">The pixel rows.</param>
/// <param name="Chip">The controller chip: <see cref="DisplayMirrorChip.Ssd1322"/> or <see cref="DisplayMirrorChip.Ssd1327"/>.</param>
/// <param name="Color">The colour of a lit pixel.</param>
/// <param name="Wiring">The segment and scan row of the panel's first pixel, and their directions.</param>
public sealed record GrayscaleOledDisplayPreset(
    string Name,
    int Columns,
    int Rows,
    DisplayMirrorChip Chip,
    OledDisplayColor Color,
    GrayscaleOledWiring Wiring)
{
    /// <summary>
    /// Gets the wiring of the ZJY 256 x 64 SSD1322 modules (U8g2's ZJY driver): the panel 4 columns further left, the scan reversed.
    /// </summary>
    public static GrayscaleOledWiring ZjyWiring { get; } = new(383, IsSegmentDescending: true, TopScanRow: 63, IsScanRowDescending: true);

    /// <summary>
    /// Gets the wiring of the Seeed Grove 1.12" 96 x 96 SSD1327 module (U8g2's Seeed driver): the panel 16 pixels from the RAM's edge.
    /// </summary>
    public static GrayscaleOledWiring SeeedWiring { get; } = new(111, IsSegmentDescending: true, TopScanRow: 127, IsScanRowDescending: true);

    /// <summary>
    /// Gets the presets of the common modules.
    /// </summary>
    public static IReadOnlyList<GrayscaleOledDisplayPreset> All { get; } =
    [
        new("3.12\" 256 x 64 SSD1322 (white)", 256, 64, DisplayMirrorChip.Ssd1322, OledDisplayColor.White, Ssd1322Controller.DefaultWiring),
        new("3.12\" 256 x 64 SSD1322 (yellow)", 256, 64, DisplayMirrorChip.Ssd1322, OledDisplayColor.Yellow, Ssd1322Controller.DefaultWiring),
        new("256 x 64 SSD1322, ZJY wiring (blue)", 256, 64, DisplayMirrorChip.Ssd1322, OledDisplayColor.Blue, ZjyWiring),
        new("1.5\" 128 x 128 SSD1327 (white)", 128, 128, DisplayMirrorChip.Ssd1327, OledDisplayColor.White, Ssd1327Controller.DefaultWiring),
        new("1.12\" 96 x 96 SSD1327, Seeed Grove (white)", 96, 96, DisplayMirrorChip.Ssd1327, OledDisplayColor.White, SeeedWiring),
    ];

    /// <summary>
    /// Gets a value indicating whether a chip is one of the greyscale OLED chips the presets use.
    /// </summary>
    /// <param name="chip">The chip.</param>
    /// <returns><see langword="true"/> for the SSD1322 and SSD1327.</returns>
    public static bool IsGrayscaleChip(DisplayMirrorChip chip)
        => chip is DisplayMirrorChip.Ssd1322 or DisplayMirrorChip.Ssd1327;

    /// <summary>
    /// Creates the emulator of a greyscale OLED chip on a buffer.
    /// </summary>
    /// <param name="chip">The chip.</param>
    /// <param name="buffer">The buffer it draws in.</param>
    /// <param name="wiring">The module's wiring, or <see langword="null"/> for the chip's common module.</param>
    /// <returns>The emulator in the chip's power-on state.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="chip"/> is not a greyscale OLED chip (see <see cref="IsGrayscaleChip"/>).</exception>
    public static IGraphicDisplayController CreateController(
        DisplayMirrorChip chip,
        GrayscaleFrameBuffer buffer,
        GrayscaleOledWiring? wiring = null)
        => chip switch
        {
            DisplayMirrorChip.Ssd1322 => new Ssd1322Controller(buffer, wiring ?? Ssd1322Controller.DefaultWiring),
            DisplayMirrorChip.Ssd1327 => new Ssd1327Controller(buffer, wiring ?? Ssd1327Controller.DefaultWiring),
            _ => throw new ArgumentOutOfRangeException(nameof(chip), chip, "Not a greyscale OLED chip."),
        };

    /// <summary>
    /// Creates the emulator of the module's chip, wired as the module, on a buffer.
    /// </summary>
    /// <param name="buffer">The buffer it draws in.</param>
    /// <returns>The emulator in the chip's power-on state.</returns>
    public IGraphicDisplayController CreateController(
        GrayscaleFrameBuffer buffer)
        => CreateController(Chip, buffer, Wiring);

    /// <inheritdoc />
    public override string ToString()
        => Name;
}