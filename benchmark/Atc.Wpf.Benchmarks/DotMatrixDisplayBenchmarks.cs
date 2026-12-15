namespace Atc.Wpf.Benchmarks;

/// <summary>
/// Measures what a frame of a dot-matrix display costs. The OLED is a 128 × 64 SSD1306 with its preset (no ghost,
/// slightly rounded dots) showing a pattern with half the dots lit; every change moves the whole pattern by a column,
/// as a hardware scroll step does, so every lit dot moves. The VFD is a 40 × 4 character display (6,400 dots, ghost,
/// round dots and a glow) whose 160 characters all change. <c>Layout_after_change</c> makes the dot geometries again and
/// draws (OnRender runs in the layout); <c>Layout_no_change</c> only draws, so the difference is the rebuild;
/// <c>Render_after_change</c> also rasterizes into a bitmap, which WPF does on its render thread. The LED matrix is eight
/// MAX7219 modules whose picture, a strip of random columns, moves by a column on every step, as a marquee does: a module
/// shows what its neighbour showed eight steps before, so only the module the strip enters shows a new pattern.
/// <c>Led_scroll_step_one_grid</c>
/// draws the same with a lit brush that is not quite opaque, which makes the display build one geometry for the whole
/// grid on every change, as it did before cells.
/// </summary>
[MemoryDiagnoser]
public class DotMatrixDisplayBenchmarks
{
    private const int OledWidth = 640;
    private const int OledHeight = 360;
    private const int VfdWidth = 1_200;
    private const int VfdHeight = 220;
    private const int LedWidth = 1_200;
    private const int LedHeight = 160;
    private const int LedModules = 8;
    private const int LedStripColumns = 4_096;

    private readonly byte[][] oledFrames = new byte[2][];
    private readonly string[] vfdTexts = new string[2];
    private readonly byte[] ledStrip = CreateStrip();
    private OledDisplay oled = null!;
    private CharacterDisplay vfd = null!;
    private RenderTargetBitmap oledBitmap = null!;
    private RenderTargetBitmap vfdBitmap = null!;
    private int oledFrame;
    private int vfdText;
    private LedMatrixDisplay led = null!;
    private LedMatrixDisplay ledOneGrid = null!;
    private int ledStep;
    private int ledOneGridStep;

    [GlobalSetup]
    public void Setup()
    {
        oled = new OledDisplay { Width = OledWidth, Height = OledHeight };
        oledFrames[0] = CreatePattern(shift: 0);
        oledFrames[1] = CreatePattern(shift: 1);
        oled.Buffer.LoadFrame(oledFrames[0]);
        Arrange(oled, OledWidth, OledHeight);

        vfd = new CharacterDisplay
        {
            Columns = 40,
            Rows = 4,
            Kind = CharacterDisplayKind.Vfd,
            Width = VfdWidth,
            Height = VfdHeight,
        };
        vfdTexts[0] = CreateText(first: 'A');
        vfdTexts[1] = CreateText(first: 'a');
        vfd.Text = vfdTexts[0];
        Arrange(vfd, VfdWidth, VfdHeight);

        led = CreateLed();
        ledOneGrid = CreateLed();
        ledOneGrid.LitDotBrush = new SolidColorBrush(Color.FromArgb(254, 0xFF, 0x20, 0x20));
        Redraw(ledOneGrid);

        oledBitmap = new RenderTargetBitmap(OledWidth, OledHeight, 96, 96, PixelFormats.Pbgra32);
        vfdBitmap = new RenderTargetBitmap(VfdWidth, VfdHeight, 96, 96, PixelFormats.Pbgra32);
    }

    [Benchmark]
    [STAThread]
    public int Oled_layout_after_change()
    {
        ChangeOled();
        Redraw(oled);
        return oledFrame;
    }

    [Benchmark]
    [STAThread]
    public int Oled_layout_no_change()
    {
        Redraw(oled);
        return oledFrame;
    }

    [Benchmark]
    [STAThread]
    public int Oled_render_after_change()
    {
        ChangeOled();
        Redraw(oled);
        oledBitmap.Clear();
        oledBitmap.Render(oled);
        return oledBitmap.PixelWidth;
    }

    [Benchmark]
    [STAThread]
    public int Vfd_layout_after_change()
    {
        ChangeVfd();
        Redraw(vfd);
        return vfdText;
    }

    [Benchmark]
    [STAThread]
    public int Vfd_layout_no_change()
    {
        Redraw(vfd);
        return vfdText;
    }

    [Benchmark]
    [STAThread]
    public int Vfd_render_after_change()
    {
        ChangeVfd();
        Redraw(vfd);
        vfdBitmap.Clear();
        vfdBitmap.Render(vfd);
        return vfdBitmap.PixelWidth;
    }

    [Benchmark]
    [STAThread]
    public int Led_scroll_step()
    {
        ledStep = ScrollLed(led, ledStep);
        Redraw(led);
        return ledStep;
    }

    [Benchmark]
    [STAThread]
    public int Led_scroll_step_one_grid()
    {
        ledOneGridStep = ScrollLed(ledOneGrid, ledOneGridStep);
        Redraw(ledOneGrid);
        return ledOneGridStep;
    }

    private static LedMatrixDisplay CreateLed()
    {
        // A text that draws nothing turns the modules on (scan limit, intensity, out of shutdown)
        var display = new LedMatrixDisplay
        {
            ModuleCount = LedModules,
            Width = LedWidth,
            Height = LedHeight,
            Text = " ",
        };

        Arrange(display, LedWidth, LedHeight);
        return display;
    }

    /// <summary>
    /// One byte per column, a bit per row, from a fixed xorshift sequence.
    /// </summary>
    private static byte[] CreateStrip()
    {
        var strip = new byte[LedStripColumns];
        var state = 0x2545F491u;

        for (var column = 0; column < strip.Length; column++)
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
            strip[column] = (byte)state;
        }

        return strip;
    }

    private static void Arrange(
        FrameworkElement element,
        double width,
        double height)
    {
        element.Measure(new Size(width, height));
        element.Arrange(new Rect(0, 0, width, height));
        element.UpdateLayout();
    }

    /// <summary>
    /// The display asks the dispatcher for a redraw, which never runs here: the redraw is asked for directly.
    /// </summary>
    private static void Redraw(UIElement element)
    {
        element.InvalidateVisual();
        element.UpdateLayout();
    }

    /// <summary>
    /// Columns of alternating dots: half the dots lit, and a shift of one column moves every lit dot.
    /// </summary>
    private static byte[] CreatePattern(int shift)
    {
        var frame = new byte[128 * 8];

        for (var page = 0; page < 8; page++)
        {
            for (var x = 0; x < 128; x++)
            {
                frame[(page * 128) + x] = ((x + shift) % 2) == 0 ? (byte)0xAA : (byte)0x55;
            }
        }

        return frame;
    }

    private static string CreateText(char first)
        => new([.. Enumerable.Range(0, 160).Select(i => (char)(first + (i % 26)))]);

    private void ChangeOled()
    {
        oledFrame = 1 - oledFrame;
        oled.Buffer.LoadFrame(oledFrames[oledFrame]);
    }

    /// <summary>
    /// Shows the strip from the next column on: every module's picture moves by a column.
    /// </summary>
    private int ScrollLed(
        LedMatrixDisplay display,
        int step)
    {
        step = (step + 1) % (LedStripColumns - (LedModules * 8));
        var buffer = display.Buffer;

        using (buffer.BeginBatch())
        {
            for (var device = 0; device < LedModules; device++)
            {
                for (var digit = 0; digit < 8; digit++)
                {
                    var value = 0;

                    for (var bit = 0; bit < 8; bit++)
                    {
                        if ((ledStrip[step + (device * 8) + bit] & (1 << digit)) != 0)
                        {
                            value |= 1 << bit;
                        }
                    }

                    buffer.SetDigit(device, digit, (byte)value);
                }
            }
        }

        return step;
    }

    private void ChangeVfd()
    {
        vfdText = 1 - vfdText;
        vfd.Text = vfdTexts[vfdText];
    }
}