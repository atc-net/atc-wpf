namespace Atc.Wpf.Displays;

/// <summary>
/// Draws a colour controller's RAM into its buffer row by row: every row after a resize or a change that moves the
/// picture (<see cref="IsFullRedrawNeeded"/>), otherwise only the panel rows that show a changed RAM row.
/// </summary>
internal sealed class ColorFlush
{
    private readonly ColorFrameBuffer buffer;
    private readonly RowMapper rowOf;
    private readonly RowFiller fill;
    private int[] rowBuffer = [];
    private int mappedWidth;
    private int mappedHeight;
    private int dirtyFirst = int.MaxValue;
    private int dirtyLast = -1;

    /// <param name="buffer">The buffer to draw into.</param>
    /// <param name="rowOf">The controller's panel row to RAM row mapping, made once.</param>
    /// <param name="fill">The controller's RAM row to panel row filling, made once.</param>
    public ColorFlush(
        ColorFrameBuffer buffer,
        RowMapper rowOf,
        RowFiller fill)
    {
        this.buffer = buffer;
        this.rowOf = rowOf;
        this.fill = fill;
    }

    /// <summary>
    /// The RAM row panel row <paramref name="y"/> of a buffer <paramref name="height"/> rows high shows, or -1 for none.
    /// </summary>
    internal delegate int RowMapper(
        int y,
        int height);

    /// <summary>
    /// Fills one panel row with RAM row <paramref name="ramRow"/> (-1: none).
    /// </summary>
    internal delegate void RowFiller(
        Span<int> row,
        int ramRow);

    /// <summary>
    /// Gets or sets a value indicating whether every row must be drawn again.
    /// </summary>
    public bool IsFullRedrawNeeded { get; set; }

    /// <summary>
    /// Gets a value indicating whether the buffer still has the size the picture was last drawn for.
    /// </summary>
    public bool HasMappedSize
        => buffer.Width == mappedWidth && buffer.Height == mappedHeight;

    public void MarkRowDirty(int row)
    {
        if (row < dirtyFirst)
        {
            dirtyFirst = row;
        }

        if (row > dirtyLast)
        {
            dirtyLast = row;
        }
    }

    /// <summary>
    /// Must be called with the controller's lock held, inside a batch begun outside it, after the controller has set
    /// the buffer's display settings, so the buffer raises Changed after the lock is released.
    /// </summary>
    public void Flush()
    {
        var width = buffer.Width;
        var height = buffer.Height;
        if (width != mappedWidth || height != mappedHeight)
        {
            IsFullRedrawNeeded = true;
        }

        if (!IsFullRedrawNeeded && dirtyLast < 0)
        {
            return;
        }

        if (rowBuffer.Length < width)
        {
            rowBuffer = new int[width];
        }

        var row = rowBuffer.AsSpan(0, width);

        for (var y = 0; y < height; y++)
        {
            var ramRow = rowOf(y, height);
            if (!IsFullRedrawNeeded && (ramRow < dirtyFirst || ramRow > dirtyLast))
            {
                continue;
            }

            fill(row, ramRow);

            // A resize between reading the size and this write is clipped by the buffer; its Changed draws again.
            buffer.WriteRow(y, 0, row);
        }

        mappedWidth = width;
        mappedHeight = height;
        IsFullRedrawNeeded = false;
        dirtyFirst = int.MaxValue;
        dirtyLast = -1;
    }
}