namespace Atc.Wpf.Displays;

/// <summary>
/// The picture and display state of a greyscale OLED module (SSD1322, SSD1327 and compatibles): 16 grey levels per pixel, up to
/// 256 x 128 pixels. It is the single source of truth shown by <see cref="GrayscaleOledDisplay"/>; an emulator
/// (<see cref="Ssd1322Controller"/>, <see cref="Ssd1327Controller"/>), a mirror receiver or the app writes into it.
/// </summary>
/// <remarks>
/// <para>
/// A level is 0 (dark) to <see cref="MaxLevel"/> (full brightness). Packed frames hold two pixels per byte, the left pixel in the
/// high nibble, row by row from the top; a row of an odd width ends in a byte whose low nibble is padding (0 when read, ignored when
/// written).
/// </para>
/// <para>
/// The buffer is thread-safe. <see cref="Changed"/> is raised on the thread that made the change, after the buffer's lock is
/// released, once per change or once per <see cref="BeginBatch"/> scope; writes that change nothing raise nothing.
/// </para>
/// </remarks>
public sealed class GrayscaleFrameBuffer
{
    /// <summary>The largest width in pixels.</summary>
    public const int MaxWidth = 256;

    /// <summary>The largest height in pixels.</summary>
    public const int MaxHeight = 128;

    /// <summary>The brightest grey level; 0 is dark.</summary>
    public const int MaxLevel = 15;

    private const byte DefaultContrast = 0x7F;

    private readonly Lock sync = new();
    private readonly DisplayChangeNotifier notifier;
    private byte[] levels;
    private int width;
    private int height;
    private bool isDisplayOn = true;
    private bool isInverted;
    private byte contrast = DefaultContrast;

    /// <summary>
    /// Initializes a new instance of the <see cref="GrayscaleFrameBuffer"/> class: every pixel dark, the display on, not inverted,
    /// contrast 0x7F.
    /// </summary>
    /// <param name="width">The width in pixels, 1 to <see cref="MaxWidth"/>.</param>
    /// <param name="height">The height in pixels, 1 to <see cref="MaxHeight"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The width or height is out of range.</exception>
    public GrayscaleFrameBuffer(
        int width = 256,
        int height = 64)
    {
        ValidateSize(width, height);

        this.width = width;
        this.height = height;
        levels = new byte[width * height];
        notifier = new DisplayChangeNotifier(sync, RaiseChanged);
    }

    /// <summary>
    /// Occurs when the picture, the size or a display setting changes; raised on the thread that made the change.
    /// </summary>
    public event EventHandler? Changed;

    /// <summary>
    /// Gets the width in pixels.
    /// </summary>
    public int Width
    {
        get
        {
            lock (sync)
            {
                return width;
            }
        }
    }

    /// <summary>
    /// Gets the height in pixels.
    /// </summary>
    public int Height
    {
        get
        {
            lock (sync)
            {
                return height;
            }
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the display is on; when off, every pixel is dark. Defaults to <see langword="true"/>.
    /// </summary>
    public bool IsDisplayOn
    {
        get
        {
            lock (sync)
            {
                return isDisplayOn;
            }
        }

        set
        {
            lock (sync)
            {
                if (isDisplayOn == value)
                {
                    return;
                }

                isDisplayOn = value;
            }

            NotifyChanged();
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether every level is shown inverted (level <c>L</c> as <c>15 - L</c>).
    /// </summary>
    /// <remarks>
    /// The emulators write the chips' inverse mode into the levels and leave this setting alone; it is for an app or a mirror
    /// receiver that sends the setting apart from the picture.
    /// </remarks>
    public bool IsInverted
    {
        get
        {
            lock (sync)
            {
                return isInverted;
            }
        }

        set
        {
            lock (sync)
            {
                if (isInverted == value)
                {
                    return;
                }

                isInverted = value;
            }

            NotifyChanged();
        }
    }

    /// <summary>
    /// Gets or sets the contrast, 0 to 255; <see cref="GrayscaleOledDisplay"/> shows it as the brightness of the whole panel.
    /// Defaults to 0x7F.
    /// </summary>
    public byte Contrast
    {
        get
        {
            lock (sync)
            {
                return contrast;
            }
        }

        set
        {
            lock (sync)
            {
                if (contrast == value)
                {
                    return;
                }

                contrast = value;
            }

            NotifyChanged();
        }
    }

    /// <summary>
    /// Changes the size; the levels of the pixels inside both sizes are kept, new pixels are dark.
    /// </summary>
    /// <param name="width">The width in pixels, 1 to <see cref="MaxWidth"/>.</param>
    /// <param name="height">The height in pixels, 1 to <see cref="MaxHeight"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The width or height is out of range.</exception>
    public void Resize(
        int width,
        int height)
    {
        ValidateSize(width, height);

        lock (sync)
        {
            if (this.width == width &&
                this.height == height)
            {
                return;
            }

            var resized = new byte[width * height];
            var keptWidth = System.Math.Min(this.width, width);
            var keptHeight = System.Math.Min(this.height, height);
            for (var y = 0; y < keptHeight; y++)
            {
                levels.AsSpan(y * this.width, keptWidth).CopyTo(resized.AsSpan(y * width));
            }

            this.width = width;
            this.height = height;
            levels = resized;
        }

        NotifyChanged();
    }

    /// <summary>
    /// Begins a batch: changes made until the returned scope is disposed raise <see cref="Changed"/> once, when the outermost scope ends.
    /// </summary>
    /// <returns>The scope to dispose.</returns>
    public IDisposable BeginBatch()
        => notifier.BeginBatch();

    /// <summary>
    /// Replaces the whole picture with packed levels.
    /// </summary>
    /// <param name="packed">Rows of <c>(Width + 1) / 2</c> bytes from the top, the left pixel of a byte in the high nibble.</param>
    /// <exception cref="ArgumentException">The length does not match the size; the picture is left unchanged.</exception>
    public void LoadFrame(ReadOnlySpan<byte> packed)
    {
        bool changed;

        lock (sync)
        {
            var expected = PackedLength(width, height);
            if (packed.Length != expected)
            {
                throw new ArgumentException(
                    $"A frame of {width} x {height} pixels is {expected} bytes, but {packed.Length} bytes were given.",
                    nameof(packed));
            }

            changed = UnpackCore(0, 0, width, height, packed);
        }

        if (changed)
        {
            NotifyChanged();
        }
    }

    /// <summary>
    /// Replaces the levels of a rectangle with packed levels; the rest of the picture stays as it is.
    /// </summary>
    /// <param name="x">The column of the left edge.</param>
    /// <param name="y">The row of the top edge.</param>
    /// <param name="width">The width in pixels, at least 1.</param>
    /// <param name="height">The height in pixels, at least 1.</param>
    /// <param name="packed">Rows of <c>(width + 1) / 2</c> bytes from the top of the rectangle, the left pixel of a byte in the high nibble.</param>
    /// <exception cref="ArgumentOutOfRangeException">The rectangle is empty or not wholly inside the picture; the picture is left unchanged.</exception>
    /// <exception cref="ArgumentException">The length does not match the rectangle; the picture is left unchanged.</exception>
    public void LoadArea(
        int x,
        int y,
        int width,
        int height,
        ReadOnlySpan<byte> packed)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(x);
        ArgumentOutOfRangeException.ThrowIfNegative(y);
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, 1);

        var expected = PackedLength(width, height);
        if (packed.Length != expected)
        {
            throw new ArgumentException(
                $"A rectangle of {width} x {height} pixels is {expected} bytes, but {packed.Length} bytes were given.",
                nameof(packed));
        }

        bool changed;

        lock (sync)
        {
            if ((long)x + width > this.width)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(width),
                    width,
                    $"The rectangle reaches column {(long)x + width - 1}, past the picture's {this.width} columns.");
            }

            if ((long)y + height > this.height)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(height),
                    height,
                    $"The rectangle reaches row {(long)y + height - 1}, past the picture's {this.height} rows.");
            }

            changed = UnpackCore(x, y, width, height, packed);
        }

        if (changed)
        {
            NotifyChanged();
        }
    }

    /// <summary>
    /// Gets a copy of the picture, packed.
    /// </summary>
    /// <returns>Rows of <c>(Width + 1) / 2</c> bytes from the top, the left pixel of a byte in the high nibble.</returns>
    public byte[] GetFrame()
    {
        lock (sync)
        {
            var rowBytes = (width + 1) / 2;
            var packed = new byte[rowBytes * height];

            for (var y = 0; y < height; y++)
            {
                var row = levels.AsSpan(y * width, width);
                var target = packed.AsSpan(y * rowBytes, rowBytes);

                for (var x = 0; x < width; x++)
                {
                    target[x / 2] |= (x % 2) == 0
                        ? (byte)(row[x] << 4)
                        : row[x];
                }
            }

            return packed;
        }
    }

    /// <summary>
    /// Gets the level of a pixel.
    /// </summary>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    /// <returns>The level, 0 to <see cref="MaxLevel"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The pixel is outside the buffer.</exception>
    public int GetLevel(
        int x,
        int y)
    {
        lock (sync)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(x);
            ArgumentOutOfRangeException.ThrowIfNegative(y);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(x, width);
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(y, height);

            return levels[(y * width) + x];
        }
    }

    /// <summary>
    /// Sets the level of a pixel; a pixel outside the buffer is ignored.
    /// </summary>
    /// <param name="x">The column.</param>
    /// <param name="y">The row.</param>
    /// <param name="level">The level, 0 to <see cref="MaxLevel"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The level is out of range.</exception>
    public void SetLevel(
        int x,
        int y,
        int level)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(level);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(level, MaxLevel);

        lock (sync)
        {
            if (x < 0 || x >= width || y < 0 || y >= height)
            {
                return;
            }

            var index = (y * width) + x;
            if (levels[index] == level)
            {
                return;
            }

            levels[index] = (byte)level;
        }

        NotifyChanged();
    }

    /// <summary>
    /// Makes every pixel dark.
    /// </summary>
    public void Clear()
    {
        lock (sync)
        {
            if (!levels.AsSpan().ContainsAnyExcept((byte)0))
            {
                return;
            }

            Array.Clear(levels);
        }

        NotifyChanged();
    }

    /// <summary>
    /// Replaces the whole picture with one level per pixel, row by row; the emulators' flush.
    /// </summary>
    /// <exception cref="ArgumentException">The length is not <see cref="Width"/> times <see cref="Height"/> (the buffer was resized).</exception>
    internal void LoadLevels(ReadOnlySpan<byte> source)
    {
        bool changed;

        lock (sync)
        {
            if (source.Length != levels.Length)
            {
                throw new ArgumentException(
                    $"A frame of {width} x {height} pixels is {levels.Length} levels, but {source.Length} were given.",
                    nameof(source));
            }

            changed = !source.SequenceEqual(levels);
            if (changed)
            {
                source.CopyTo(levels);
            }
        }

        if (changed)
        {
            NotifyChanged();
        }
    }

    /// <summary>
    /// Gets a copy of the levels and the size they belong to, read under one lock; the control's snapshot.
    /// </summary>
    internal byte[] GetLevels(
        out int frameWidth,
        out int frameHeight)
    {
        lock (sync)
        {
            frameWidth = width;
            frameHeight = height;
            return (byte[])levels.Clone();
        }
    }

    private static int PackedLength(
        int width,
        int height)
        => ((width + 1) / 2) * height;

    private static void ValidateSize(
        int width,
        int height)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(width, MaxWidth);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(height, MaxHeight);
    }

    private bool UnpackCore(
        int left,
        int top,
        int areaWidth,
        int areaHeight,
        ReadOnlySpan<byte> packed)
    {
        var rowBytes = (areaWidth + 1) / 2;
        var changed = false;

        for (var row = 0; row < areaHeight; row++)
        {
            var source = packed.Slice(row * rowBytes, rowBytes);
            var target = levels.AsSpan(((top + row) * width) + left, areaWidth);

            for (var column = 0; column < areaWidth; column++)
            {
                var value = source[column / 2];
                var level = (column % 2) == 0
                    ? (byte)(value >> 4)
                    : (byte)(value & 0x0F);
                if (target[column] != level)
                {
                    target[column] = level;
                    changed = true;
                }
            }
        }

        return changed;
    }

    private void NotifyChanged()
        => notifier.Notify();

    private void RaiseChanged()
        => Changed?.Invoke(this, EventArgs.Empty);
}