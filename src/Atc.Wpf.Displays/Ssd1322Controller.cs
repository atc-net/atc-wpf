namespace Atc.Wpf.Displays;

/// <summary>
/// Emulates the command set of an SSD1322 greyscale OLED controller (480 x 128 RAM, 16 grey levels; modules of 256 x 64 and more)
/// on a <see cref="GrayscaleFrameBuffer"/>: the command and data bytes a microcontroller sends to the chip are applied to the chip's
/// own display RAM, and the part of the RAM the panel shows is drawn in the buffer, so a desktop app can mirror a real module byte
/// for byte.
/// </summary>
/// <remarks>
/// <para>
/// The SSD1322 takes only the first byte of a command as a command byte (D/C low, <see cref="WriteCommand"/> or
/// <see cref="WriteCommands"/>); the arguments follow as data bytes (D/C high, <see cref="WriteData"/>), also across calls. Pixels go
/// into the RAM only after the write RAM command 0x5C, until the next command byte; data that is neither an argument nor RAM data is
/// ignored and written to <see cref="Trace"/> once. A column address (0x15) holds 4 pixels in 2 bytes; the pointers advance after the
/// second byte, horizontally or vertically (0xA0 bit 0), and wrap inside the window set by 0x15 / 0x75. A command byte drops a
/// half-received column and the arguments not yet received.
/// </para>
/// <para>
/// The panel shows the RAM through <see cref="Wiring"/>, by default the common 256 x 64 module that U8g2's NHD 3.12" driver draws
/// upright (column offset 0x1C, remap 0x06 0x11). The column remap and nibble remap of 0xA0 (datasheet Figure 10-5), the COM remap and
/// COM split, the start line (0xA1), display offset (0xA2), multiplex ratio (0xCA) and partial display (0xA8 / 0xA9) map the RAM to the
/// panel, so a change re-maps the picture already shown. The dual COM mode changes the wiring of a 64-row panel, not its picture.
/// The display modes 0xA4 to 0xA7 show every pixel at level 0, at level 15, the RAM or the inverse levels; 0xAE / 0xAF turn the
/// display off and on. The contrast current 0xC1 scaled by the master current 0xC7 (<c>(n + 1) / 16</c>) is the buffer's
/// <see cref="GrayscaleFrameBuffer.Contrast"/>. The grey scale table (0xB8, 0xB9, 0x00) and the timing, voltage and GPIO commands
/// consume their arguments and are not drawn: the levels are shown linearly.
/// </para>
/// <para>
/// The command lock follows the chip: after 0xFD 0x16 every command except 0xFD and every RAM write is ignored until 0xFD 0x12. A byte
/// that is not a command of the chip is ignored and written to <see cref="Trace"/> the first time each distinct value is seen by this
/// instance. No byte value throws.
/// </para>
/// <para>
/// A new instance and <see cref="Reset"/> apply the chip's power-on state: display off, remap 0x00 0x01, start line 0, offset 0,
/// multiplex ratio 128, the whole RAM as the window, contrast 0x7F, master current 0x0F, normal mode, partial display off, unlocked.
/// A new instance starts with dark RAM; <see cref="Reset"/> leaves the RAM as it is. When the buffer is resized the RAM is kept and
/// drawn again for the new size.
/// </para>
/// <para>
/// Each call that changes something visible ends in one update of the buffer, so the buffer raises
/// <see cref="GrayscaleFrameBuffer.Changed"/> at most once per call. Feed the controller from one thread at a time; the buffer raises
/// <see cref="GrayscaleFrameBuffer.Changed"/> on the calling thread after the controller's lock is released. Dispose the controller
/// to detach it from the buffer; a disposed controller ignores everything sent to it.
/// </para>
/// </remarks>
public sealed class Ssd1322Controller : IGraphicDisplayController
{
    private const int Unknown = -1;
    private const int SegmentCount = 480;
    private const int ColumnAddressCount = SegmentCount / PixelsPerColumnAddress;
    private const int LastColumnAddress = ColumnAddressCount - 1;
    private const int PixelsPerColumnAddress = 4;
    private const int RowBytes = ColumnAddressCount * 2;
    private const int RamRows = GrayscaleOledScan.ComCount;
    private const int LastRow = RamRows - 1;
    private const int SevenBitMask = 0x7F;
    private const int MaxParameters = 15;
    private const byte WriteRamCommand = 0x5C;
    private const byte LockCommand = 0xFD;
    private const byte LockBit = 0x04;
    private const byte AllOffMode = 0xA4;
    private const byte AllOnMode = 0xA5;
    private const byte NormalMode = 0xA6;
    private const byte InverseMode = 0xA7;
    private const int VerticalIncrementBit = 0x01;
    private const int ColumnRemapBit = 0x02;
    private const int NibbleRemapBit = 0x04;
    private const int ComRemapBit = 0x10;
    private const int ComSplitBit = 0x20;
    private const int PanelMappingBits = ColumnRemapBit | NibbleRemapBit | ComRemapBit | ComSplitBit;
    private const byte DefaultContrast = 0x7F;
    private const int DefaultMasterCurrent = 0x0F;
    private const int MinMultiplexRatio = 15;

    private readonly ControllerCore core = new(nameof(Ssd1322Controller));
    private readonly GrayscaleFrameBuffer buffer;
    private readonly GrayscaleFlush flush;
    private readonly byte[] ram = new byte[RamRows * RowBytes];
    private readonly byte[] parameters = new byte[MaxParameters];
    private int[] columnNibbles = [];
    private FeedMode mode;
    private byte pendingCommand;
    private int pendingCount;
    private int collectedCount;
    private bool hasFirstByte;
    private byte firstByte;
    private bool isStrayDataTraced;
    private byte displayMode;
    private bool isDisplayOn;
    private bool isPartial;
    private int partialStart;
    private int partialEnd;

    /// <summary>
    /// Initializes a new instance of the <see cref="Ssd1322Controller"/> class on the common 256 x 64 module
    /// (<see cref="DefaultWiring"/>) and applies the chip's power-on state.
    /// </summary>
    /// <param name="buffer">The buffer that shows the panel.</param>
    /// <exception cref="ArgumentNullException"><paramref name="buffer"/> is <see langword="null"/>.</exception>
    public Ssd1322Controller(GrayscaleFrameBuffer buffer)
        : this(buffer, DefaultWiring)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Ssd1322Controller"/> class on a module wired as given and applies the chip's
    /// power-on state.
    /// </summary>
    /// <param name="buffer">The buffer that shows the panel.</param>
    /// <param name="wiring">How the module wires its panel to the chip's 480 segments and 128 scan rows.</param>
    /// <exception cref="ArgumentNullException"><paramref name="buffer"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The wiring's left segment is not 0 to 479 or its top scan row not 0 to 127.</exception>
    public Ssd1322Controller(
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

    private enum FeedMode
    {
        Ignore,
        Parameters,
        WriteRam,
    }

    /// <summary>
    /// Gets the wiring of the common 256 x 64 module, upright after U8g2's NHD 3.12" init (column offset 0x1C, remap 0x06 0x11):
    /// the left pixel column shows segment 367 and the columns to the right lower segments; the top pixel row shows scan row 0.
    /// </summary>
    public static GrayscaleOledWiring DefaultWiring { get; } = new(367, IsSegmentDescending: true, TopScanRow: 0, IsScanRowDescending: false);

    /// <summary>
    /// Gets how the module wires its panel to the chip.
    /// </summary>
    public GrayscaleOledWiring Wiring { get; }

    internal int StartLine { get; private set; }

    internal int DisplayOffset { get; private set; }

    internal int MultiplexRatio { get; private set; }

    internal byte RemapA { get; private set; }

    internal byte RemapB { get; private set; }

    internal byte ContrastCurrent { get; private set; }

    internal int MasterCurrent { get; private set; }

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

        ApplyCommand(command);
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
            ApplyCommand(command);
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

        if (scope.IsClosed)
        {
            return;
        }

        foreach (var value in data)
        {
            switch (mode)
            {
                case FeedMode.Parameters:
                    AddParameter(value);
                    break;
                case FeedMode.WriteRam:
                    AddRamByte(value);
                    break;
                default:
                    TraceStrayData();
                    break;
            }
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
    /// The number of arguments (datasheet Table 9-1); 0 for a command without, Unknown for a byte that is not a command.
    /// </summary>
    private static int ParameterCount(byte command)
        => command switch
        {
            0x15 or 0x75 or 0xA0 or 0xA8 or 0xB4 or 0xD1 => 2,
            0xB8 => MaxParameters,
            0xA1 or 0xA2 or 0xAB or 0xB1 or 0xB3 or 0xB5 or 0xB6 or 0xBB or 0xBE or 0xC1 or 0xC7 or 0xCA or LockCommand => 1,
            0x00 or WriteRamCommand or 0x5D or (>= AllOffMode and <= InverseMode) or 0xA9 or 0xAE or 0xAF or 0xB9 => 0,
            _ => Unknown,
        };

    private void ApplyCommand(byte command)
    {
        // Datasheet 10.1.3: a command byte ends a RAM write; it also drops a half-received column and the arguments not yet
        // received (⚠️ derived: a command is applied only when all its arguments arrived).
        mode = FeedMode.Ignore;
        hasFirstByte = false;

        // Datasheet Table 9-1 (0xFD): a locked chip takes only 0xFD.
        if (IsLocked && command != LockCommand)
        {
            return;
        }

        var count = ParameterCount(command);
        if (count > 0)
        {
            mode = FeedMode.Parameters;
            pendingCommand = command;
            pendingCount = count;
            collectedCount = 0;
            return;
        }

        if (count == 0)
        {
            ExecuteSimple(command);
            return;
        }

        core.TraceOnce(command, "is not a command of the chip and is ignored");
    }

    private void AddParameter(byte value)
    {
        parameters[collectedCount++] = value;

        if (collectedCount < pendingCount)
        {
            return;
        }

        mode = FeedMode.Ignore;
        Execute(pendingCommand, parameters.AsSpan(0, pendingCount));
    }

    private void ExecuteSimple(byte command)
    {
        switch (command)
        {
            case WriteRamCommand:
                mode = FeedMode.WriteRam;
                return;
            case >= AllOffMode and <= InverseMode:
                SetIfChanged(ref displayMode, command);
                return;
            case 0xA9:
                if (isPartial)
                {
                    isPartial = false;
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

            // 0x00 enable grey scale table, 0x5D read RAM (no reads to emulate), 0xB9 linear grey scale table: nothing drawn changes.
        }
    }

    private void Execute(
        byte command,
        ReadOnlySpan<byte> arguments)
    {
        switch (command)
        {
            case 0x15:
                // Datasheet Table 9-1: 0 to 119; a larger 7-bit value is taken as 119 (⚠️ derived).
                ColumnStart = System.Math.Min(arguments[0] & SevenBitMask, LastColumnAddress);
                ColumnEnd = System.Math.Min(arguments[1] & SevenBitMask, LastColumnAddress);
                ColumnPointer = ColumnStart;
                break;
            case 0x75:
                RowStart = arguments[0] & SevenBitMask;
                RowEnd = arguments[1] & SevenBitMask;
                RowPointer = RowStart;
                break;
            case 0xA0:
                if (((RemapA ^ arguments[0]) & PanelMappingBits) != 0)
                {
                    flush.IsDirty = true;
                }

                RemapA = arguments[0];
                RemapB = arguments[1];
                break;
            case 0xA1:
                SetIfChanged(StartLine, arguments[0] & SevenBitMask, value => StartLine = value);
                break;
            case 0xA2:
                SetIfChanged(DisplayOffset, arguments[0] & SevenBitMask, value => DisplayOffset = value);
                break;
            case 0xA8:
                partialStart = arguments[0] & SevenBitMask;
                partialEnd = arguments[1] & SevenBitMask;
                isPartial = true;
                flush.IsDirty = true;
                break;
            case 0xC1:
                ContrastCurrent = arguments[0];
                flush.IsDirty = true;
                break;
            case 0xC7:
                MasterCurrent = arguments[0] & 0x0F;
                flush.IsDirty = true;
                break;
            case 0xCA:
                // Datasheet Table 9-1: 15 (16 MUX) to 127 (128 MUX); a smaller value is ignored (⚠️ derived).
                var ratio = arguments[0] & SevenBitMask;
                if (ratio >= MinMultiplexRatio)
                {
                    SetIfChanged(MultiplexRatio, ratio, value => MultiplexRatio = value);
                }

                break;
            case LockCommand:
                IsLocked = (arguments[0] & LockBit) != 0;
                break;

            // 0xAB, 0xB1, 0xB3, 0xB4, 0xB5, 0xB6, 0xB8 (grey scale table), 0xBB, 0xBE, 0xD1: timing, voltage, GPIO; not drawn.
        }
    }

    private void SetIfChanged(
        ref byte field,
        byte value)
    {
        if (field != value)
        {
            field = value;
            flush.IsDirty = true;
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

    private void AddRamByte(byte value)
    {
        // A column address holds two bytes; the pair is written and the pointers advance after the second.
        if (!hasFirstByte)
        {
            firstByte = value;
            hasFirstByte = true;
            return;
        }

        hasFirstByte = false;

        var index = (RowPointer * RowBytes) + (ColumnPointer * 2);
        if (ram[index] != firstByte || ram[index + 1] != value)
        {
            ram[index] = firstByte;
            ram[index + 1] = value;
            flush.IsDirty = true;
        }

        AdvancePointers();
    }

    /// <summary>
    /// Datasheet 10.1.6: horizontal increment moves to the next column and, past the window's end column, to its start column and the
    /// next row; vertical increment the other way round; past the window's end the pointer returns to its start.
    /// </summary>
    private void AdvancePointers()
    {
        if ((RemapA & VerticalIncrementBit) == 0)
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

    private void TraceStrayData()
    {
        if (isStrayDataTraced)
        {
            return;
        }

        isStrayDataTraced = true;
        core.Warn("a data byte that is neither an argument nor RAM data after 0x5C is ignored.");
    }

    private void ApplyPowerOnState()
    {
        mode = FeedMode.Ignore;
        hasFirstByte = false;
        isDisplayOn = false;
        displayMode = NormalMode;
        isPartial = false;
        partialStart = 0;
        partialEnd = LastRow;
        RemapA = 0x00;
        RemapB = 0x01;
        StartLine = 0;
        DisplayOffset = 0;
        MultiplexRatio = LastRow;
        ContrastCurrent = DefaultContrast;
        MasterCurrent = DefaultMasterCurrent;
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
        => flush.Flush(isDisplayOn, (byte)(ContrastCurrent * (MasterCurrent + 1) / 16));

    /// <summary>
    /// The RAM to panel mapping. Columns: the wiring gives the segment; datasheet Figure 10-5 gives the nibble that drives it (nibble k
    /// of a column, k = 0 the first byte's high nibble, drives segment base + o with base = 4c, or 476 - 4c with the column remap, and
    /// o = 3 - k, or k when exactly one of the column and nibble remaps is set). Rows: <see cref="GrayscaleOledScan"/>, then the
    /// partial display and the start line.
    /// </summary>
    private void MapToVisible(
        Span<byte> levels,
        int width,
        int height)
    {
        var isColumnRemapped = (RemapA & ColumnRemapBit) != 0;
        var isNibbleRemapped = (RemapA & NibbleRemapBit) != 0;
        var isComRemapped = (RemapA & ComRemapBit) != 0;
        var isSplit = (RemapA & ComSplitBit) != 0;
        var multiplex = MultiplexRatio + 1;

        MapColumns(width, isColumnRemapped, isNibbleRemapped);

        for (var y = 0; y < height; y++)
        {
            if (!GrayscaleOledScan.TryGetDisplayRow(y, Wiring, isWiredForSplit: false, isSplit, isComRemapped, DisplayOffset, multiplex, out var displayRow))
            {
                continue;
            }

            // ⚠️ Derived: the partial display area is counted in display rows.
            if (isPartial && (displayRow < partialStart || displayRow > partialEnd))
            {
                continue;
            }

            var source = ram.AsSpan(((displayRow + StartLine) % RamRows) * RowBytes, RowBytes);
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

            var group = segment / PixelsPerColumnAddress;
            var place = segment % PixelsPerColumnAddress;
            var column = isColumnRemapped ? LastColumnAddress - group : group;
            var nibble = isColumnRemapped ^ isNibbleRemapped ? place : PixelsPerColumnAddress - 1 - place;
            var byteIndex = (column * 2) + (nibble / 2);
            columnNibbles[x] = (byteIndex * 2) + ((nibble % 2) == 0 ? 1 : 0);
        }
    }
}