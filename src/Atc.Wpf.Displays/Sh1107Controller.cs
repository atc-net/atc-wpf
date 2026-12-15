namespace Atc.Wpf.Displays;

/// <summary>
/// Emulates the command set of an SH1107 monochrome OLED controller (up to 128 x 128) on a <see cref="MonochromeFrameBuffer"/>:
/// the command and data bytes a microcontroller sends to the chip are applied to the chip's own 128 x 128 display RAM, and the part
/// of the RAM the panel shows is drawn in the buffer, so a desktop app can mirror a real module byte for byte.
/// </summary>
/// <remarks>
/// <para>
/// The SH1107 is turned by 90 degrees from the SSD1306: its 128 COM lines show the RAM columns and its 128 segments the page bits
/// (datasheet: the display start line 0xDC and the display offset 0xD3 are column addresses, and the segment remap 0xA0 / 0xA1 reverses
/// the pages). The buffer shows the frame the libraries draw in (Adafruit_SH110X at rotation 0, U8g2): x is the RAM column and y the
/// row of the page bits, bit 0 of page 0 at the top, upright after the 0xA0 and 0xC0 they send. Line x of the buffer is COM line
/// <see cref="FirstComLine"/> + x; it shows the RAM column the start line, display offset, multiplex ratio and COM scan direction give,
/// or nothing when its line is past the multiplex ratio. The segment remap and the COM scan direction change the picture at once.
/// Columns of the buffer past the 128 COM lines and rows past the 128 segments stay dark. When the buffer is resized the RAM is kept and
/// drawn again for the new size.
/// </para>
/// <para>
/// A new instance and <see cref="Reset"/> apply the chip's power-on state: display off, page addressing, contrast 0x80, normal (not
/// inverted) mode, start line 0, display offset 0, multiplex ratio 128, no segment remap and the normal COM scan. A new instance starts
/// with all RAM bits cleared; <see cref="Reset"/> leaves the RAM as it is.
/// </para>
/// <para>
/// Page addressing (0x20) moves to the next column after each data byte and wraps from column 127 to 0 in the same page; vertical
/// addressing (0x21) moves to the next page and wraps from page 15 to 0 in the same column. 0x20 and 0x21 take no parameter, unlike the
/// SSD1306's 0x20. The higher column address commands 0x10 to 0x1F keep the column inside the 128 columns ⚠️ (the datasheet lists 0x10
/// to 0x17; U8g2's generic 128 x 128 driver sends up to 0x1D). A command with parameters takes them from the following command bytes,
/// also across calls. A byte that is not a command of the chip (for example 0x40, 0x8D or 0xDA) is ignored, takes no parameters and is
/// written to <see cref="Trace"/> the first time each distinct value is seen by this instance. No byte value throws.
/// </para>
/// <para>
/// Each call that changes something visible ends in one update of the buffer, so the buffer raises
/// <see cref="MonochromeFrameBuffer.Changed"/> at most once per call. Feed the controller from one thread at a time; the buffer raises
/// <see cref="MonochromeFrameBuffer.Changed"/> on the calling thread after the controller's lock is released.
/// </para>
/// </remarks>
public sealed class Sh1107Controller : IGraphicDisplayController
{
    private const int Unknown = -1;
    private const int RamColumns = 128;
    private const int PageCount = 16;
    private const int PageHeight = 8;
    private const int RamRows = PageCount * PageHeight;
    private const int LastColumn = RamColumns - 1;
    private const int LastPage = PageCount - 1;
    private const int NibbleBits = 4;
    private const int NibbleMask = 0x0F;
    private const int SevenBitMask = 0x7F;
    private const int ComScanReversedBit = 0x08;
    private const byte DefaultContrast = 0x80;
    private const int DefaultMultiplexRatio = 127;

    private readonly Lock sync = new();
    private readonly MonochromeFrameBuffer buffer;
    private readonly byte[] ram = new byte[RamColumns * PageCount];
    private readonly bool[] tracedCommands = new bool[byte.MaxValue + 1];
    private byte[] visible = [];
    private int mappedWidth;
    private int mappedHeight;
    private int? firstComLine;
    private bool hasPendingCommand;
    private byte pendingCommand;
    private bool isVerticalAddressing;
    private int columnLowNibble;
    private int columnHighNibble;
    private (int Column, int Page)? readModifyWriteStart;
    private bool isDisplayOn;
    private bool isInverted;
    private bool isEntireDisplayOn;
    private byte contrast;
    private bool isDirty;
    private bool isDisposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="Sh1107Controller"/> class in the chip's power-on state.
    /// </summary>
    /// <param name="buffer">The buffer that shows the visible part of the chip's display RAM.</param>
    /// <param name="firstComLine">
    /// The COM line of the buffer's leftmost column (see <see cref="FirstComLine"/>), 0 to 127; <see langword="null"/> centres the panel
    /// on COM 0 for the buffer's width.
    /// </param>
    /// <exception cref="ArgumentNullException"><paramref name="buffer"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="firstComLine"/> is outside 0 to 127.</exception>
    public Sh1107Controller(
        MonochromeFrameBuffer buffer,
        int? firstComLine = null)
    {
        ArgumentNullException.ThrowIfNull(buffer);

        if (firstComLine is { } line)
        {
            ValidateComLine(line, nameof(firstComLine));
        }

        this.buffer = buffer;
        this.firstComLine = firstComLine;

        using (buffer.BeginBatch())
        {
            lock (sync)
            {
                ResetState();
                Flush();
            }
        }

        buffer.Changed += OnBufferChanged;
    }

    /// <summary>
    /// Gets or sets the COM line wired to the buffer's leftmost column, 0 to 127: column x of the buffer is COM line
    /// (<see cref="FirstComLine"/> + x) mod 128. By default the panel is centred on COM 0, (128 - (128 - width) / 2) mod 128 for the
    /// buffer's width (and follows a resize): 0 for 128 columns, 96 for 64 and 104 for 80, which shows Adafruit_SH110X's 64 x 128 and
    /// 128 x 128 inits and U8g2's 64 x 128, 128 x 128 (Pimoroni, Seeed) and 80 x 128 (TK078F288) inits upright ⚠️ (derived from the
    /// display offsets and multiplex ratios they send, not measured). U8g2's generic 128 x 128 driver writes column x + 96: set 96 for it.
    /// A value set here is kept.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is outside 0 to 127.</exception>
    public int FirstComLine
    {
        get
        {
            lock (sync)
            {
                return firstComLine ?? DefaultFirstComLine(buffer.Width);
            }
        }

        set
        {
            ValidateComLine(value, nameof(value));

            using var batch = BeginBatchOutsideLock();

            lock (sync)
            {
                if (isDisposed || firstComLine == value)
                {
                    return;
                }

                firstComLine = value;
                isDirty = true;
                Flush();
            }
        }
    }

    internal int ColumnPointer { get; private set; }

    internal int PagePointer { get; private set; }

    internal int StartLine { get; private set; }

    internal int DisplayOffset { get; private set; }

    internal int MultiplexRatio { get; private set; }

    internal bool IsSegmentRemapped { get; private set; }

    internal bool IsComScanReversed { get; private set; }

    /// <inheritdoc />
    public void WriteCommand(byte command)
    {
        using var batch = BeginBatchOutsideLock();

        lock (sync)
        {
            if (isDisposed)
            {
                return;
            }

            ApplyCommand(command);
            Flush();
        }
    }

    /// <inheritdoc />
    public void WriteCommands(ReadOnlySpan<byte> commands)
    {
        using var batch = BeginBatchOutsideLock();

        lock (sync)
        {
            if (isDisposed)
            {
                return;
            }

            foreach (var command in commands)
            {
                ApplyCommand(command);
            }

            Flush();
        }
    }

    /// <inheritdoc />
    public void WriteData(ReadOnlySpan<byte> data)
    {
        if (data.IsEmpty)
        {
            return;
        }

        using var batch = BeginBatchOutsideLock();

        lock (sync)
        {
            if (isDisposed)
            {
                return;
            }

            foreach (var value in data)
            {
                ref var cell = ref ram[(PagePointer * RamColumns) + ColumnPointer];
                if (cell != value)
                {
                    cell = value;
                    isDirty = true;
                }

                AdvancePointers();
            }

            Flush();
        }
    }

    /// <inheritdoc />
    /// <remarks>The display RAM is left as it is (its content after a reset is undefined on the chip).</remarks>
    public void Reset()
    {
        using var batch = BeginBatchOutsideLock();

        lock (sync)
        {
            if (isDisposed)
            {
                return;
            }

            ResetState();
            Flush();
        }
    }

    /// <summary>
    /// Detaches the controller from the buffer and makes it inert: the buffer keeps the last picture, and every later write, reset or
    /// setting is ignored (argument checks still apply).
    /// </summary>
    public void Dispose()
    {
        lock (sync)
        {
            if (isDisposed)
            {
                return;
            }

            isDisposed = true;
            buffer.Changed -= OnBufferChanged;
        }
    }

    internal byte[] GetRam()
    {
        lock (sync)
        {
            return (byte[])ram.Clone();
        }
    }

    /// <summary>
    /// The datasheet's command table: the number of parameter bytes, or Unknown for a byte that is not a command of the chip.
    /// </summary>
    private static int ParameterCount(byte command)
        => command switch
        {
            <= 0x1F => 0,
            0x20 or 0x21 => 0,
            0x81 or 0xA8 or 0xAD or 0xD3 or 0xD5 or 0xD9 or 0xDB or 0xDC => 1,
            0xA0 or 0xA1 or (>= 0xA4 and <= 0xA7) or 0xAE or 0xAF => 0,
            >= 0xB0 and <= 0xCF => 0,
            0xE0 or 0xE3 or 0xEE => 0,
            _ => Unknown,
        };

    private static int DefaultFirstComLine(int width)
        => (RamColumns - ((RamColumns - System.Math.Min(width, RamColumns)) / 2)) % RamColumns;

    private static void ValidateComLine(
        int value,
        string parameterName)
    {
        if (value is < 0 or > LastColumn)
        {
            throw new ArgumentOutOfRangeException(parameterName, value, "The COM line must be 0 to 127.");
        }
    }

    /// <summary>
    /// Opened before the lock is taken and disposed after it is released: the buffer raises Changed when the outermost batch ends,
    /// so it is never raised while the controller's lock is held.
    /// </summary>
    private IDisposable BeginBatchOutsideLock()
        => buffer.BeginBatch();

    private void ApplyCommand(byte value)
    {
        if (hasPendingCommand)
        {
            hasPendingCommand = false;
            ExecuteWithParameter(pendingCommand, value);
            return;
        }

        var count = ParameterCount(value);
        if (count == Unknown)
        {
            TraceOnce(value);
            return;
        }

        if (count == 0)
        {
            Execute(value);
            return;
        }

        hasPendingCommand = true;
        pendingCommand = value;
    }

    private void Execute(byte command)
    {
        switch (command)
        {
            case <= 0x1F:
                SetColumnNibble(command);
                return;
            case 0x20 or 0x21:
                isVerticalAddressing = command == 0x21;
                return;
            case 0xA0 or 0xA1:
                IsSegmentRemapped = command == 0xA1;
                break;
            case 0xA4 or 0xA5:
                isEntireDisplayOn = command == 0xA5;
                break;
            case 0xA6 or 0xA7:
                isInverted = command == 0xA7;
                break;
            case 0xAE or 0xAF:
                isDisplayOn = command == 0xAF;
                break;
            case >= 0xB0 and <= 0xBF:
                PagePointer = command & NibbleMask;
                return;
            case >= 0xC0 and <= 0xCF:
                IsComScanReversed = (command & ComScanReversedBit) != 0;
                break;
            case 0xE0:
                // Read-modify-write: the addresses return to where it began on 0xEE (there are no reads to emulate).
                readModifyWriteStart = (ColumnPointer, PagePointer);
                return;
            case 0xEE:
                if (readModifyWriteStart is { } start)
                {
                    ColumnPointer = start.Column;
                    PagePointer = start.Page;
                }

                readModifyWriteStart = null;
                return;
            default:
                // 0xE3: no operation.
                return;
        }

        isDirty = true;
    }

    private void ExecuteWithParameter(
        byte command,
        byte argument)
    {
        switch (command)
        {
            case 0x81:
                contrast = argument;
                break;
            case 0xA8:
                MultiplexRatio = argument & SevenBitMask;
                break;
            case 0xD3:
                DisplayOffset = argument & SevenBitMask;
                break;
            case 0xDC:
                StartLine = argument & SevenBitMask;
                break;
            default:
                // 0xAD (DC-DC), 0xD5 (clock), 0xD9 (pre-charge), 0xDB (VCOM deselect): nothing visible changes.
                return;
        }

        isDirty = true;
    }

    private void SetColumnNibble(byte command)
    {
        if (command <= NibbleMask)
        {
            columnLowNibble = command & NibbleMask;
        }
        else
        {
            columnHighNibble = command & NibbleMask;
        }

        ColumnPointer = ((columnHighNibble << NibbleBits) | columnLowNibble) & SevenBitMask;
    }

    private void AdvancePointers()
    {
        if (isVerticalAddressing)
        {
            PagePointer = PagePointer == LastPage ? 0 : PagePointer + 1;
        }
        else
        {
            ColumnPointer = ColumnPointer == LastColumn ? 0 : ColumnPointer + 1;
        }
    }

    /// <summary>
    /// The power-on state (datasheet: reset circuit and command table POR values). The RAM is not touched.
    /// </summary>
    private void ResetState()
    {
        hasPendingCommand = false;
        isVerticalAddressing = false;
        columnLowNibble = 0;
        columnHighNibble = 0;
        ColumnPointer = 0;
        PagePointer = 0;
        readModifyWriteStart = null;
        isDisplayOn = false;
        isInverted = false;
        isEntireDisplayOn = false;
        contrast = DefaultContrast;
        StartLine = 0;
        DisplayOffset = 0;
        MultiplexRatio = DefaultMultiplexRatio;
        IsSegmentRemapped = false;
        IsComScanReversed = false;
        isDirty = true;
    }

    private void TraceOnce(byte value)
    {
        if (tracedCommands[value])
        {
            return;
        }

        tracedCommands[value] = true;
        Trace.TraceWarning(
            string.Create(
                CultureInfo.InvariantCulture,
                $"{nameof(Sh1107Controller)}: command byte 0x{value:X2} is not a command of the chip and is ignored."));
    }

    private void OnBufferChanged(
        object? sender,
        EventArgs e)
    {
        using var batch = BeginBatchOutsideLock();

        lock (sync)
        {
            if (isDisposed ||
                (buffer.Width == mappedWidth && buffer.Height == mappedHeight))
            {
                return;
            }

            // The buffer was resized: the RAM is kept and drawn again for the new size.
            isDirty = true;
            Flush();
        }
    }

    /// <summary>
    /// Must be called with the lock held, inside a BeginBatchOutsideLock scope, so the buffer raises Changed after the lock is released.
    /// </summary>
    private void Flush()
    {
        if (!isDirty)
        {
            return;
        }

        using var batch = buffer.BeginBatch();

        buffer.IsDisplayOn = isDisplayOn;
        buffer.IsInverted = isInverted;
        buffer.IsEntireDisplayOn = isEntireDisplayOn;
        buffer.Contrast = contrast;

        // A resize of the buffer between reading its size and loading the frame makes the length wrong; try once more.
        for (var attempt = 0; attempt < 2; attempt++)
        {
            var width = buffer.Width;
            var height = buffer.Height;
            var length = width * ((height + PageHeight - 1) / PageHeight);
            if (visible.Length != length)
            {
                visible = new byte[length];
            }

            MapToVisible(visible, width, height);

            try
            {
                buffer.LoadFrame(visible);
                mappedWidth = width;
                mappedHeight = height;
                isDirty = false;
                return;
            }
            catch (ArgumentException)
            {
                // The buffer was resized meanwhile.
            }
        }

        // Both attempts lost a race with resizes: isDirty stays set, so the next call (or the resize's Changed) draws again.
        Trace.TraceWarning(
            string.Create(
                CultureInfo.InvariantCulture,
                $"{nameof(Sh1107Controller)}: the buffer was resized while drawing; the picture is drawn on the next update."));
    }

    private void MapToVisible(
        Span<byte> target,
        int width,
        int height)
    {
        target.Clear();

        var comLine = firstComLine ?? DefaultFirstComLine(width);
        var multiplex = MultiplexRatio + 1;
        var columns = System.Math.Min(width, RamColumns);
        var rows = System.Math.Min(height, RamRows);

        for (var x = 0; x < columns; x++)
        {
            var column = ColumnOfComLine((comLine + x) % RamColumns, multiplex);
            if (column < 0)
            {
                continue;
            }

            for (var y = 0; y < rows; y++)
            {
                // The segment remap reverses the pages and the bits in them (datasheet: "the direction of both page and byte are reversed").
                var row = IsSegmentRemapped
                    ? RamRows - 1 - y
                    : y;
                if (((ram[((row / PageHeight) * RamColumns) + column] >> (row % PageHeight)) & 1) != 0)
                {
                    target[((y / PageHeight) * width) + x] |= (byte)(1 << (y % PageHeight));
                }
            }
        }
    }

    /// <summary>
    /// The RAM column a COM line shows, or -1 for a dark line. The display address of COM c is c, or 127 - c with the reversed scan
    /// (datasheet Table 8); the display offset puts the start line on COM (offset) ("if COM16 is the display start line, the value should
    /// be 10H"), so the line of COM c is (address - offset) mod 128, dark from the multiplex ratio on, and it shows column
    /// (line + start line) mod 128 ⚠️ (derived: the datasheet gives no formula for the reversed scan with a multiplex ratio under 128).
    /// </summary>
    private int ColumnOfComLine(
        int com,
        int multiplex)
    {
        var address = IsComScanReversed
            ? LastColumn - com
            : com;
        var line = (address - DisplayOffset + RamColumns) % RamColumns;
        if (line >= multiplex)
        {
            return -1;
        }

        return (line + StartLine) % RamColumns;
    }
}