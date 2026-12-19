namespace Atc.Wpf.Sample.SamplesWpfDisplays.Displays;

/// <summary>
/// A greyscale OLED card: GrayArea packets load the buffer (a whole frame or a part of it); Commands, Data, Reset and I2cWrite packets
/// drive an SSD1322 or SSD1327 emulator (created on the first such packet) and its I2C decoder.
/// </summary>
public sealed class DisplayMirrorGrayCard : DisplayMirrorCard
{
    private readonly DisplayMirrorLazyTarget? emulator;

    /// <summary>
    /// Initializes a new instance of the <see cref="DisplayMirrorGrayCard"/> class.
    /// </summary>
    /// <param name="displayId">The display id.</param>
    /// <param name="describe">The description: its width and height must fit a <see cref="GrayscaleFrameBuffer"/>.</param>
    /// <param name="chip">The chip to emulate, or <see langword="null"/> to take GrayArea packets only.</param>
    /// <param name="color">The colour of a lit pixel.</param>
    /// <param name="wiring">The module's wiring, or <see langword="null"/> for the chip's common module.</param>
    public DisplayMirrorGrayCard(
        byte displayId,
        DisplayMirrorDescribe describe,
        DisplayMirrorChip? chip,
        OledDisplayColor color,
        GrayscaleOledWiring? wiring)
        : base(displayId, describe)
    {
        ArgumentNullException.ThrowIfNull(describe);

        Buffer = new GrayscaleFrameBuffer(describe.Width, describe.Height);
        Color = color;

        if (chip is { } emulatedChip)
        {
            emulator = new DisplayMirrorLazyTarget(() =>
            {
                var controller = GrayscaleOledDisplayPreset.CreateController(emulatedChip, Buffer, wiring);
                var decoder = new Ssd1306I2cDecoder(controller);
                return (DisplayMirrorTargets.Combine(DisplayMirrorTargets.For(controller), DisplayMirrorTargets.For(decoder)), controller);
            });
            Target = DisplayMirrorTargets.Combine(DisplayMirrorTargets.For(Buffer), emulator);
        }
        else
        {
            Target = DisplayMirrorTargets.For(Buffer);
        }
    }

    /// <summary>
    /// Gets the buffer the control shows.
    /// </summary>
    public GrayscaleFrameBuffer Buffer { get; }

    /// <summary>
    /// Gets the pixel columns.
    /// </summary>
    public int PixelColumns => Buffer.Width;

    /// <summary>
    /// Gets the pixel rows.
    /// </summary>
    public int PixelRows => Buffer.Height;

    /// <summary>
    /// Gets the colour of a lit pixel.
    /// </summary>
    public OledDisplayColor Color { get; }

    /// <inheritdoc />
    public override IDisplayMirrorTarget? Target { get; }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            emulator?.Dispose();
        }

        base.Dispose(disposing);
    }
}