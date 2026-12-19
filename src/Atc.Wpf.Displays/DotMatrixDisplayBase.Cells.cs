namespace Atc.Wpf.Displays;

/// <content>
/// The dots of a grid of cells, drawn cell by cell from geometry kept per pattern of lit dots.
/// </content>
public abstract partial class DotMatrixDisplayBase
{
    /// <summary>
    /// The size of a dot's rounded corners and of its glow, in DIP.
    /// </summary>
    private readonly record struct DotShape(
        double RadiusX,
        double RadiusY,
        double GlowX,
        double GlowY,
        bool HasGlow);

    /// <summary>
    /// The geometries of one pattern of lit dots in a cell, in the coordinates of the first cell.
    /// </summary>
    private sealed class CellPattern(
        StreamGeometry? lit,
        StreamGeometry? glow,
        StreamGeometry? unlit)
    {
        public StreamGeometry? Lit { get; } = lit;

        public StreamGeometry? Glow { get; } = glow;

        public StreamGeometry? Unlit { get; } = unlit;

        /// <summary>
        /// Gets or sets when the pattern was last shown, counted in cells shown.
        /// </summary>
        public long LastShown { get; set; }
    }

    /// <summary>
    /// The dots of a grid of cells (the characters of a character display, the modules of an LED matrix). Each cell's lit
    /// dots are a pattern of up to 64 bits, and the geometry of a pattern is built once and drawn in every cell that shows
    /// it, moved there by a translation: a change of the text builds only the patterns not seen before.
    /// </summary>
    /// <remarks>
    /// At most twice as many patterns as the grid has cells (at least 160) are kept; when they are full, the half shown
    /// longest ago is let go. The patterns of the last frame stay, and so do those a scrolling picture shows again in the
    /// next module a few steps later. The cells are drawn in the same opacity groups as one geometry for the whole grid would be, so a glow that reaches
    /// into a neighbouring cell is not drawn twice as strong. A curved edge moved to its cell by a translation between
    /// pixels is anti-aliased a little differently: some edge pixels of round dots and glows differ by a few levels from
    /// one geometry for the whole grid; square dots are drawn the same.
    /// </remarks>
    private sealed class CellDots
    {
        private const int MaxCellDotCount = 64;

        /// <summary>
        /// A marquee on eight 8 x 8 LED modules shows a pattern again in the next module after 63 other patterns: keeping
        /// the newest half of 160 leaves room for that.
        /// </summary>
        private const int MinCapacity = 160;

        private readonly DotMatrixLayout layout;
        private readonly DotShape shape;
        private readonly int cellWidth;
        private readonly int cellHeight;
        private readonly int cellColumns;
        private readonly TranslateTransform[] offsets;
        private readonly CellPattern?[] shown;
        private readonly Dictionary<ulong, CellPattern> patterns = [];
        private readonly int capacity;
        private long shownCount;
        private bool patternsIncludeUnlit;

        private CellDots(
            DotMatrixLayout layout,
            DotShape shape,
            int cellWidth,
            int cellHeight)
        {
            this.layout = layout;
            this.shape = shape;
            this.cellWidth = cellWidth;
            this.cellHeight = cellHeight;
            cellColumns = layout.DotColumns / cellWidth;

            var cellCount = cellColumns * (layout.DotRows / cellHeight);
            offsets = new TranslateTransform[cellCount];
            shown = new CellPattern?[cellCount];
            capacity = System.Math.Max(MinCapacity, cellCount * 2);

            var origin = layout.GetDotRect(0, 0).TopLeft;

            for (var cell = 0; cell < cellCount; cell++)
            {
                var cellOrigin = layout.GetDotRect(
                    (cell % cellColumns) * cellWidth,
                    (cell / cellColumns) * cellHeight).TopLeft;
                var offset = new TranslateTransform(cellOrigin.X - origin.X, cellOrigin.Y - origin.Y);
                offset.Freeze();
                offsets[cell] = offset;
            }
        }

        /// <summary>
        /// Creates the cells of a grid, or <see langword="null"/> when the grid has no cells, a cell holds more than 64
        /// dots, the dots don't fill whole cells or there is only one cell.
        /// </summary>
        public static CellDots? TryCreate(
            DotMatrixGeometry geometry,
            DotMatrixLayout layout,
            DotShape shape)
        {
            if (geometry.CellWidth <= 0 && geometry.CellHeight <= 0)
            {
                return null;
            }

            var width = geometry.CellWidth > 0 ? geometry.CellWidth : layout.DotColumns;
            var height = geometry.CellHeight > 0 ? geometry.CellHeight : layout.DotRows;
            if ((long)width * height > MaxCellDotCount ||
                layout.DotColumns % width != 0 ||
                layout.DotRows % height != 0 ||
                (layout.DotColumns / width) * (layout.DotRows / height) < 2)
            {
                return null;
            }

            return new CellDots(layout, shape, width, height);
        }

        /// <summary>
        /// Reads every cell's lit dots and finds or builds the geometry of its pattern.
        /// </summary>
        public void Update(
            DotMatrixDisplayBase owner,
            bool includeUnlit)
        {
            if (patternsIncludeUnlit != includeUnlit)
            {
                patterns.Clear();
                patternsIncludeUnlit = includeUnlit;
            }

            for (var cell = 0; cell < shown.Length; cell++)
            {
                shown[cell] = GetPattern(ReadPattern(owner, cell), includeUnlit);
            }
        }

        /// <summary>
        /// Draws the ghost, the glow and the lit dots of every cell, each layer in one opacity group.
        /// </summary>
        public void Draw(
            DrawingContext drawingContext,
            Brush? ghostBrush,
            double ghostOpacity,
            Brush? litBrush,
            double brightness)
        {
            if (ghostBrush is not null && ghostOpacity > 0 && patternsIncludeUnlit)
            {
                DrawLayer(drawingContext, ghostBrush, ghostOpacity, static x => x.Unlit);
            }

            if (litBrush is null)
            {
                return;
            }

            DrawLayer(drawingContext, litBrush, GlowOpacity * brightness, static x => x.Glow);
            DrawLayer(drawingContext, litBrush, brightness, static x => x.Lit);
        }

        private static StreamGeometry? Finish(
            StreamGeometry geometry,
            bool hasDots)
        {
            if (!hasDots)
            {
                return null;
            }

            geometry.Freeze();
            return geometry;
        }

        private CellPattern GetPattern(
            ulong bits,
            bool includeUnlit)
        {
            if (!patterns.TryGetValue(bits, out var pattern))
            {
                if (patterns.Count >= capacity)
                {
                    LetGoOfTheLeastRecentlyShown();
                }

                pattern = Build(bits, includeUnlit);
                patterns[bits] = pattern;
            }

            pattern.LastShown = ++shownCount;
            return pattern;
        }

        /// <summary>
        /// Lets go of the half of the patterns shown longest ago: those of the last frame were shown within the last
        /// cell count of lookups, which is at most half the capacity, so they all stay.
        /// </summary>
        private void LetGoOfTheLeastRecentlyShown()
        {
            var lastShown = new long[patterns.Count];
            var index = 0;

            foreach (var pattern in patterns.Values)
            {
                lastShown[index++] = pattern.LastShown;
            }

            Array.Sort(lastShown);
            var keepFrom = lastShown[lastShown.Length / 2];

            foreach (var (bits, pattern) in patterns)
            {
                if (pattern.LastShown < keepFrom)
                {
                    patterns.Remove(bits);
                }
            }
        }

        private ulong ReadPattern(
            DotMatrixDisplayBase owner,
            int cell)
        {
            var left = (cell % cellColumns) * cellWidth;
            var top = (cell / cellColumns) * cellHeight;
            var bits = 0UL;

            for (var y = 0; y < cellHeight; y++)
            {
                for (var x = 0; x < cellWidth; x++)
                {
                    if (owner.IsDotLit(left + x, top + y))
                    {
                        bits |= 1UL << ((y * cellWidth) + x);
                    }
                }
            }

            return bits;
        }

        private CellPattern Build(
            ulong bits,
            bool includeUnlit)
        {
            var lit = CreateGeometry();
            var glow = shape.HasGlow ? CreateGeometry() : null;
            var unlit = includeUnlit ? CreateGeometry() : null;
            var hasLit = false;
            var hasUnlit = false;

            using (var litContext = lit.Open())
            using (var glowContext = glow?.Open())
            using (var unlitContext = unlit?.Open())
            {
                for (var y = 0; y < cellHeight; y++)
                {
                    for (var x = 0; x < cellWidth; x++)
                    {
                        var rect = layout.GetDotRect(x, y);

                        if ((bits & (1UL << ((y * cellWidth) + x))) == 0)
                        {
                            if (unlitContext is not null)
                            {
                                AddDot(unlitContext, rect, shape.RadiusX, shape.RadiusY);
                                hasUnlit = true;
                            }

                            continue;
                        }

                        AddDot(litContext, rect, shape.RadiusX, shape.RadiusY);
                        hasLit = true;

                        if (glowContext is not null)
                        {
                            rect.Inflate(shape.GlowX, shape.GlowY);
                            AddDot(glowContext, rect, rect.Width / 2, rect.Height / 2);
                        }
                    }
                }
            }

            return new CellPattern(
                Finish(lit, hasLit),
                glow is null ? null : Finish(glow, hasLit),
                unlit is null ? null : Finish(unlit, hasUnlit));
        }

        private void DrawLayer(
            DrawingContext drawingContext,
            Brush brush,
            double opacity,
            Func<CellPattern, StreamGeometry?> select)
        {
            drawingContext.PushOpacity(opacity);

            for (var cell = 0; cell < shown.Length; cell++)
            {
                if (shown[cell] is { } pattern &&
                    select(pattern) is { } geometry)
                {
                    drawingContext.PushTransform(offsets[cell]);
                    drawingContext.DrawGeometry(brush, pen: null, geometry);
                    drawingContext.Pop();
                }
            }

            drawingContext.Pop();
        }
    }
}