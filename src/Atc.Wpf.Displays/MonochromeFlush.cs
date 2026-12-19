namespace Atc.Wpf.Displays;

/// <summary>
/// Draws a monochrome controller's RAM into its buffer: the display settings, then the visible pages mapped by the
/// controller, loaded as one frame; a resize of the buffer while drawing is tried once more.
/// </summary>
internal sealed class MonochromeFlush
{
    private const int PageHeight = 8;

    private readonly MonochromeFrameBuffer buffer;
    private readonly ControllerCore core;
    private readonly Mapper map;
    private byte[] visible = [];
    private int mappedWidth;
    private int mappedHeight;

    /// <param name="buffer">The buffer to draw into.</param>
    /// <param name="core">The controller's core, for the warning.</param>
    /// <param name="map">The controller's RAM to panel mapping, made once (a delegate per flush would allocate).</param>
    public MonochromeFlush(
        MonochromeFrameBuffer buffer,
        ControllerCore core,
        Mapper map)
    {
        this.buffer = buffer;
        this.core = core;
        this.map = map;
    }

    /// <summary>
    /// Fills <paramref name="visible"/> (pages of 8 rows, <paramref name="width"/> bytes each) with what the panel shows.
    /// </summary>
    internal delegate void Mapper(
        Span<byte> visible,
        int width,
        int height);

    /// <summary>
    /// Gets or sets a value indicating whether the picture must be drawn again.
    /// </summary>
    public bool IsDirty { get; set; }

    /// <summary>
    /// Gets the width the picture was last drawn for.
    /// </summary>
    public int MappedWidth
        => mappedWidth;

    /// <summary>
    /// Gets a value indicating whether the buffer still has the size the picture was last drawn for.
    /// </summary>
    public bool HasMappedSize
        => buffer.Width == mappedWidth && buffer.Height == mappedHeight;

    /// <summary>
    /// Must be called with the controller's lock held, inside a batch begun outside it, so the buffer raises Changed
    /// after the lock is released. <paramref name="contrast"/> <see langword="null"/> leaves the buffer's contrast.
    /// </summary>
    public void Flush(
        bool isDisplayOn,
        bool isInverted,
        bool isEntireDisplayOn,
        byte? contrast)
    {
        if (!IsDirty)
        {
            return;
        }

        using var batch = buffer.BeginBatch();

        buffer.IsDisplayOn = isDisplayOn;
        buffer.IsInverted = isInverted;
        buffer.IsEntireDisplayOn = isEntireDisplayOn;

        if (contrast is { } value)
        {
            buffer.Contrast = value;
        }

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

            map(visible, width, height);

            try
            {
                buffer.LoadFrame(visible);
                mappedWidth = width;
                mappedHeight = height;
                IsDirty = false;
                return;
            }
            catch (ArgumentException)
            {
                // The buffer was resized meanwhile.
            }
        }

        // Both attempts lost a race with resizes: IsDirty stays set, so the next call (or the resize's Changed) draws again.
        core.Warn("the buffer was resized while drawing; the picture is drawn on the next update.");
    }
}