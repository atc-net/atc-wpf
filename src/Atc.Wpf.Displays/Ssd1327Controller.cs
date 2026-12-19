namespace Atc.Wpf.Displays;

/// <summary>
/// Emulates the command set of an SSD1327 greyscale OLED controller (128 x 128 RAM, 16 grey levels; modules of 128 x 128 and
/// 96 x 96) on a <see cref="GrayscaleFrameBuffer"/>: the command and data bytes a microcontroller sends to the chip are applied to the
/// chip's own display RAM, and the part of the RAM the panel shows is drawn in the buffer, so a desktop app can mirror a real module
/// byte for byte.
/// </summary>
/// <remarks>
/// <para>
/// The SSD1327 takes a command and its arguments as command bytes (D/C low, <see cref="WriteCommand"/> or <see cref="WriteCommands"/>),
/// also across calls; every data byte (D/C high, <see cref="WriteData"/>) goes into the RAM. A byte holds 2 pixels, one column address
/// (0x15); the pointers advance after each byte, horizontally or vertically (0xA0 bit 2), and wrap inside the window set by 0x15 / 0x75.
/// The I2C framing of the SSD1306 is the same, so <see cref="Ssd1306I2cDecoder"/> feeds this controller too.
/// </para>
/// <para>
/// The panel shows the RAM through <see cref="Wiring"/>, by default the common 128 x 128 module that Adafruit_SSD1327 and U8g2 draw
/// upright (remap 0x51). The column remap, nibble remap, COM remap and COM split of 0xA0, the start line (0xA1), display offset (0xA2)
/// and multiplex ratio (0xA8) map the RAM to the panel, so a change re-maps the picture already shown. The display modes 0xA4 to
/// 0xA7 show the RAM, every pixel at level 15, every pixel at level 0 or the inverse levels; 0xAE / 0xAF turn the display off and on;
/// the contrast 0x81 is the buffer's <see cref="GrayscaleFrameBuffer.Contrast"/>. The grey scale table (0xB8, 0xB9) and the timing and
/// voltage commands consume their arguments and are not drawn: the levels are shown linearly. The horizontal scroll setup (0x26 /
/// 0x27) consumes its arguments; scrolling is not emulated, and activating it (0x2F) is written to <see cref="Trace"/> once.
/// </para>
/// <para>
/// The command lock follows the chip: after 0xFD 0x16 every command except 0xFD and every data byte is ignored until 0xFD 0x12. The
/// no-operation commands (0x84 to 0x86, 0xB2, 0xBB) do nothing. A byte that is not a command of the chip is ignored and written to
/// <see cref="Trace"/> the first time each distinct value is seen by this instance. No byte value throws.
/// </para>
/// <para>
/// A new instance and <see cref="Reset"/> apply the chip's power-on state: display off, remap 0x00 (so a module wired for the COM split
/// shows interleaved rows until its init), start line 0, offset 0, multiplex ratio 128, the whole RAM as the window, contrast 0x7F,
/// normal mode, unlocked. A new instance starts with dark RAM; <see cref="Reset"/> leaves the RAM as it is. When the buffer is resized
/// the RAM is kept and drawn again for the new size.
/// </para>
/// <para>
/// Each call that changes something visible ends in one update of the buffer, so the buffer raises
/// <see cref="GrayscaleFrameBuffer.Changed"/> at most once per call. Feed the controller from one thread at a time; the buffer raises
/// <see cref="GrayscaleFrameBuffer.Changed"/> on the calling thread after the controller's lock is released. Dispose the controller
/// to detach it from the buffer; a disposed controller ignores everything sent to it.
/// </para>
/// </remarks>
public sealed class Ssd1327Controller : IGraphicDisplayController
{
    private const int Unknown = -1;
    private const int SegmentCount = 128;
    private const int ColumnAddressCount = SegmentCount / 2;
    private const int LastColumnAddress = ColumnAddressCount - 1;
    private const int RamRows = GrayscaleOledScan.ComCount;
    private const int LastRow = RamRows - 1;
    private const int SixBitMask = 0x3F;
    private const int SevenBitMask = 0x7F;
    private const int MaxParameters = 15;
    private const int ScrollSetupParameters = 7;
    private const byte LockCommand = 0xFD;
    private const byte LockBit = 0x04;
    private const byte ActivateScrollCommand = 0x2F;
    private const byte NormalMode = 0xA4;
    private const byte AllOnMode = 0xA5;
    private const byte AllOffMode = 0xA6;
    private const byte InverseMode = 0xA7;
    private const int ColumnRemapBit = 0x01;
    private const int NibbleRemapBit = 0x02;
    private const int VerticalIncrementBit = 0x04;
    private const int ComRemapBit = 0x10;
    private const int ComSplitBit = 0x40;
    private const int PanelMappingBits = ColumnRemapBit | NibbleRemapBit | ComRemapBit | ComSplitBit;
    private const byte DefaultContrast = 0x7F;
    private const int MinMultiplexRatio = 15;

    private readonly ControllerCore core = new(nameof(Ssd1327Controller));
    private readonly GrayscaleFrameBuffer buffer;
    private readonly GrayscaleFlush flush;
    private readonly byte[] ram = new byte[RamRows * ColumnAddressCount];
    private readonly byte[] parameters = new byte[MaxParameters];
    private int[] columnNibbles = [];
    private byte pendingCommand;
    private int pendingCount;
    private int collectedCount;
    private byte displayMode;
    private bool isDisplayOn;
    private byte contrast;

    /// <summary>
    /// Initializes a new instance of the <see cref="Ssd1327Controller"/> class on the common 128 x 128 module
    /// (<see cref="DefaultWiring"/>) and applies the chip's power-on state.
    /// </summary>
    /// <param name="buffer">The buffer that shows the panel.</param>
    /// <exception cref="ArgumentNullException"><paramref name="buffer"/> is <see langword="null"/>.</exception>
    public Ssd1327Controller(GrayscaleFrameBuffer buffer)
        : this(buffer, DefaultWiring)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Ssd1327Controller"/> class on a module wired as given and applies the chip's
    /// power-on state.
    /// </summary>
    /// <param name="buffer">The buffer that shows the panel.</param>
    /// <param name="wiring">How the module wires its panel to the chip's 128 segments and 128 scan rows (with the COM split).</param>
    /// <exception cref="ArgumentNullException"><paramref name="buffer"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The wiring's left segment or top scan row is not 0 to 127.</exception>
    public Ssd1327Controller(
        GrayscaleFrameBuffer buffer,
        GrayscaleOledWiring wiring)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        wiring.Validate(SegmentCount, nameof(wiring));

        this.buffer = buffer;
        Wiring = wiring;
        flush = new GrayscaleFlush(buffer, core, MapToVisible);

        using (core.Enter(buffer.BeginBatch()))
        {
            ApplyPowerOnState();
            Flush();
        }

        buffer.Changed += OnBufferChanged;
    }

    /// <summary>
    /// Gets the wiring of the common 128 x 128 module, upright after Adafruit_SSD1327's and U8g2's init (remap 0x51): the left pixel
    /// column shows segment 127 and the columns to the right lower segments; the top pixel row shows scan row 127 and the rows below
    /// lower scan rows.
    /// </summary>
    public static GrayscaleOledWiring DefaultWiring { get; } = new(127, IsSegmentDescending: true, TopScanRow: 127, IsScanRowDescending: true);

    /// <summary>
    /// Gets how the module wires its panel to the chip.
    /// </summary>
    public GrayscaleOledWiring Wiring { get; }

    internal int StartLine { get; private set; }

    internal int DisplayOffset { get; private set; }

    internal int MultiplexRatio { get; private set; }

    internal byte Remap { get; private set; }

    internal bool IsLocked { get; private set; }

    internal int ColumnStart { get; private set; }

    internal int ColumnEnd { get; private set; }

    internal int RowStart { get; private set; }

    internal int RowEnd { get; private set; }

    internal int ColumnPointer { get; private set; }

    internal int RowPointer { get; private set; }

    /// <inheritdoc />
    public void WriteCommand(byte command)
    {
        using var scope = core.Enter(buffer.BeginBatch());

        if (scope.IsClosed)
        {
            return;
        }

        ApplyCommandByte(command);
        Flush();
    }

    /// <inheritdoc />
    public void WriteCommands(ReadOnlySpan<byte> commands)
    {
        using var scope = core.Enter(buffer.BeginBatch());

        if (scope.IsClosed)
        {
            return;
        }

        foreach (var command in commands)
        {
            ApplyCommandByte(command);
        }

        Flush();
    }

    /// <inheritdoc />
    public void WriteData(ReadOnlySpan<byte> data)
    {
        if (data.IsEmpty)
        {
            return;
        }

        using var scope = core.Enter(buffer.BeginBatch());

        if (scope.IsClosed || IsLocked)
        {
            return;
        }

        foreach (var value in data)
        {
            var index = (RowPointer * ColumnAddressCount) + ColumnPointer;
            if (ram[index] != value)
            {
                ram[index] = value;
                flush.IsDirty = true;
            }

            AdvancePointers();
        }

        Flush();
    }

    /// <inheritdoc />
    /// <remarks>The power-on state; the RAM is kept.</remarks>
    public void Reset()
    {
        using var scope = core.Enter(buffer.BeginBatch());

        if (scope.IsClosed)
        {
            return;
        }

        ApplyPowerOnState();
        Flush();
    }

    /// <summary>
    /// Detaches the controller from its buffer; every later call is ignored. The buffer keeps its picture.
    /// </summary>
    public void Dispose()
    {
        if (core.TryClose())
        {
            buffer.Changed -= OnBufferChanged;
        }
    }

    internal byte[] GetRam()
    {
        lock (core.Sync)
        {
            return (byte[])ram.Clone();
        }
    }

    /// <summary>
    /// The number of arguments (datasheet section 9); 0 for a command without, Unknown for a byte that is not a command.
    /// </summary>
    private static int ParameterCount(byte command)
        => command switch
        {
            0x15 or 0x75 => 2,
            0x26 or 0x27 => ScrollSetupParameters,
            0xB8 => MaxParameters,
            0x81 or 0xA0 or 0xA1 or 0xA2 or 0xA8 or 0xAB or 0xB1 or 0xB3 or 0xB6 or 0xBC or 0xBE or 0xD5 or LockCommand => 1,
            0x2E or ActivateScrollCommand or (>= 0x84 and <= 0x86) or (>= NormalMode and <= InverseMode) or 0xAE or 0xAF or 0xB2 or 0xB9 or 0xBB => 0,
            _ => Unknown,
        };

    private void ApplyCommandByte(byte value)
    {
        if (pendingCount > 0)
        {
            parameters[collectedCount++] = value;

            if (collectedCount < pendingCount)
            {
                return;
            }

            pendingCount = 0;
            Execute(pendingCommand, parameters.AsSpan(0, collectedCount));
            return;
        }

        // Datasheet 10.1.31 (0xFD): a locked chip takes only 0xFD.
        if (IsLocked && value != LockCommand)
        {
            return;
        }

        var count = ParameterCount(value);
        if (count > 0)
        {
            pendingCommand = value;
            pendingCount = count;
            collectedCount = 0;
            return;
        }

        if (count == 0)
        {
            ExecuteSimple(value);
            return;
        }

        core.TraceOnce(value, "is not a command of the chip and is ignored");
    }

    private void ExecuteSimple(byte command)
    {
        switch (command)
        {
            case >= NormalMode and <= InverseMode:
                if (displayMode != command)
                {
                    displayMode = command;
                    flush.IsDirty = true;
                }

                return;
            case 0xAE or 0xAF:
                if (isDisplayOn != (command == 0xAF))
                {
                    isDisplayOn = command == 0xAF;
                    flush.IsDirty = true;
                }

                return;
            case ActivateScrollCommand:
                core.TraceOnce(command, "starts scrolling, which is not emulated; the picture stays where it is");
                return;

            // 0x2E deactivate scroll, 0x84 to 0x86, 0xB2 and 0xBB no operation, 0xB9 linear grey scale table: nothing drawn changes.
        }
    }

    private void Execute(
        byte command,
        ReadOnlySpan<byte> arguments)
    {
        switch (command)
        {
            case 0x15:
                ColumnStart = arguments[0] & SixBitMask;
                ColumnEnd = arguments[1] & SixBitMask;
                ColumnPointer = ColumnStart;
                break;
            case 0x75:
                RowStart = arguments[0] & SevenBitMask;
                RowEnd = arguments[1] & SevenBitMask;
                RowPointer = RowStart;
                break;
            case 0x81:
                if (contrast != arguments[0])
                {
                    contrast = arguments[0];
                    flush.IsDirty = true;
                }

                break;
            case 0xA0:
                if (((Remap ^ arguments[0]) & PanelMappingBits) != 0)
                {
                    flush.IsDirty = true;
                }

                Remap = arguments[0];
                break;
            case 0xA1:
                SetIfChanged(StartLine, arguments[0] & SevenBitMask, value => StartLine = value);
                break;
            case 0xA2:
                SetIfChanged(DisplayOffset, arguments[0] & SevenBitMask, value => DisplayOffset = value);
                break;
            case 0xA8:
                // Datasheet: 15 (16 MUX) to 127 (128 MUX); 0 to 14 are invalid and ignored (⚠️ derived).
                var ratio = arguments[0] & SevenBitMask;
                if (ratio >= MinMultiplexRatio)
                {
                    SetIfChanged(MultiplexRatio, ratio, value => MultiplexRatio = value);
                }

                break;
            case LockCommand:
                IsLocked = (arguments[0] & LockBit) != 0;
                break;

            // 0x26 / 0x27 scroll setup, 0xAB, 0xB1, 0xB3, 0xB6, 0xB8 (grey scale table), 0xBC, 0xBE, 0xD5: not drawn.
        }
    }

    private void SetIfChanged(
        int current,
        int value,
        Action<int> set)
    {
        if (current != value)
        {
            set(value);
            flush.IsDirty = true;
        }
    }

    /// <summary>
    /// Datasheet 10.1.3: horizontal increment moves to the next column and, past the window's end column, to its start column and the
    /// next row; vertical increment the other way round; past the window's end the pointer returns to its start.
    /// </summary>
    private void AdvancePointers()
    {
        if ((Remap & VerticalIncrementBit) == 0)
        {
            if (ColumnPointer < ColumnEnd)
            {
                ColumnPointer++;
                return;
            }

            ColumnPointer = ColumnStart;
            RowPointer = RowPointer < RowEnd ? RowPointer + 1 : RowStart;
            return;
        }

        if (RowPointer < RowEnd)
        {
            RowPointer++;
            return;
        }

        RowPointer = RowStart;
        ColumnPointer = ColumnPointer < ColumnEnd ? ColumnPointer + 1 : ColumnStart;
    }

    private void ApplyPowerOnState()
    {
        pendingCount = 0;
        isDisplayOn = false;
        displayMode = NormalMode;
        contrast = DefaultContrast;
        Remap = 0x00;
        StartLine = 0;
        DisplayOffset = 0;
        MultiplexRatio = LastRow;
        IsLocked = false;
        ColumnStart = 0;
        ColumnEnd = LastColumnAddress;
        RowStart = 0;
        RowEnd = LastRow;
        ColumnPointer = 0;
        RowPointer = 0;
        flush.IsDirty = true;
    }

    private void OnBufferChanged(
        object? sender,
        EventArgs e)
    {
        using var scope = core.Enter(buffer.BeginBatch());

        if (scope.IsClosed || flush.HasMappedSize)
        {
            return;
        }

        // The buffer was resized: the RAM is kept and drawn again for the new size.
        flush.IsDirty = true;
        Flush();
    }

    private void Flush()
        => flush.Flush(isDisplayOn, contrast);

    /// <summary>
    /// The RAM to panel mapping. Columns: the wiring gives the segment; datasheet Table 8-6 and section 10.1.5 give the nibble that
    /// drives it (without a remap the low nibble of column c drives segment 2c and the high nibble 2c + 1; the column remap takes column
    /// 63 - c instead, the nibble remap swaps the nibbles). Rows: <see cref="GrayscaleOledScan"/> with the module wired for the COM
    /// split, then the start line.
    /// </summary>
    private void MapToVisible(
        Span<byte> levels,
        int width,
        int height)
    {
        var isColumnRemapped = (Remap & ColumnRemapBit) != 0;
        var isNibbleRemapped = (Remap & NibbleRemapBit) != 0;
        var isComRemapped = (Remap & ComRemapBit) != 0;
        var isSplit = (Remap & ComSplitBit) != 0;
        var multiplex = MultiplexRatio + 1;

        MapColumns(width, isColumnRemapped, isNibbleRemapped);

        for (var y = 0; y < height; y++)
        {
            if (!GrayscaleOledScan.TryGetDisplayRow(y, Wiring, isWiredForSplit: true, isSplit, isComRemapped, DisplayOffset, multiplex, out var displayRow))
            {
                continue;
            }

            var source = ram.AsSpan(((displayRow + StartLine) % RamRows) * ColumnAddressCount, ColumnAddressCount);
            var target = levels.Slice(y * width, width);

            for (var x = 0; x < width; x++)
            {
                var place = columnNibbles[x];
                if (place < 0)
                {
                    continue;
                }

                var value = source[place / 2];
                var level = (place % 2) == 1 ? value >> 4 : value & 0x0F;
                target[x] = displayMode switch
                {
                    AllOffMode => 0,
                    AllOnMode => GrayscaleFrameBuffer.MaxLevel,
                    InverseMode => (byte)(GrayscaleFrameBuffer.MaxLevel - level),
                    _ => (byte)level,
                };
            }
        }
    }

    /// <summary>
    /// Fills the column table: per pixel column the nibble of a RAM row it shows (the byte times 2, plus 1 for the high nibble), or
    /// -1 outside the segments.
    /// </summary>
    private void MapColumns(
        int width,
        bool isColumnRemapped,
        bool isNibbleRemapped)
    {
        if (columnNibbles.Length != width)
        {
            columnNibbles = new int[width];
        }

        for (var x = 0; x < width; x++)
        {
            var segment = Wiring.SegmentOf(x);
            if (segment is < 0 or >= SegmentCount)
            {
                columnNibbles[x] = -1;
                continue;
            }

            var group = segment / 2;
            var column = isColumnRemapped ? LastColumnAddress - group : group;
            var isHigh = (segment % 2 == 1) ^ isNibbleRemapped;
            columnNibbles[x] = (column * 2) + (isHigh ? 1 : 0);
        }
    }
}