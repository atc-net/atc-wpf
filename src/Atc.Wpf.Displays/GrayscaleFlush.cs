namespace Atc.Wpf.Displays;

/// <summary>
/// Draws a greyscale controller's RAM into its buffer: the display settings, then the levels mapped by the controller, loaded as
/// one frame; a resize of the buffer while drawing is tried once more.
/// </summary>
internal sealed class GrayscaleFlush
{
    private readonly GrayscaleFrameBuffer buffer;
    private readonly ControllerCore core;
    private readonly Mapper map;
    private byte[] visible = [];
    private int mappedWidth;
    private int mappedHeight;

    /// <param name="buffer">The buffer to draw into.</param>
    /// <param name="core">The controller's core, for the warning.</param>
    /// <param name="map">The controller's RAM to panel mapping, made once (a delegate per flush would allocate).</param>
    public GrayscaleFlush(
        GrayscaleFrameBuffer buffer,
        ControllerCore core,
        Mapper map)
    {
        this.buffer = buffer;
        this.core = core;
        this.map = map;
    }

    /// <summary>
    /// Fills <paramref name="levels"/> (one level per pixel, <paramref name="width"/> per row, cleared) with what the panel shows.
    /// </summary>
    internal delegate void Mapper(
        Span<byte> levels,
        int width,
        int height);

    /// <summary>
    /// Gets or sets a value indicating whether the picture must be drawn again.
    /// </summary>
    public bool IsDirty { get; set; }

    /// <summary>
    /// Gets a value indicating whether the buffer still has the size the picture was last drawn for.
    /// </summary>
    public bool HasMappedSize
        => buffer.Width == mappedWidth && buffer.Height == mappedHeight;

    /// <summary>
    /// Must be called with the controller's lock held, inside a batch begun outside it, so the buffer raises Changed after the
    /// lock is released.
    /// </summary>
    public void Flush(
        bool isDisplayOn,
        byte contrast)
    {
        if (!IsDirty)
        {
            return;
        }

        using var batch = buffer.BeginBatch();

        buffer.IsDisplayOn = isDisplayOn;
        buffer.Contrast = contrast;

        // A resize of the buffer between reading its size and loading the frame makes the length wrong; try once more.
        for (var attempt = 0; attempt < 2; attempt++)
        {
            var width = buffer.Width;
            var height = buffer.Height;
            if (visible.Length != width * height)
            {
                visible = new byte[width * height];
            }
            else
            {
                Array.Clear(visible);
            }

            map(visible, width, height);

            try
            {
                buffer.LoadLevels(visible);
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