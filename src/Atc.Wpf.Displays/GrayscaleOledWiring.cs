namespace Atc.Wpf.Displays;

/// <summary>
/// How a greyscale OLED module wires its panel to the chip: which segment output each pixel column shows and which row of the
/// chip's scan each pixel row shows. <see cref="Ssd1322Controller.DefaultWiring"/> and <see cref="Ssd1327Controller.DefaultWiring"/>
/// are the common modules; another module needs its own.
/// </summary>
/// <remarks>
/// <para>
/// Pixel column <c>x</c> shows segment <see cref="LeftSegment"/> - <c>x</c> when <see cref="IsSegmentDescending"/> is set, else
/// <see cref="LeftSegment"/> + <c>x</c>. Pixel row <c>y</c> shows scan row <see cref="TopScanRow"/> - <c>y</c> when
/// <see cref="IsScanRowDescending"/> is set, else <see cref="TopScanRow"/> + <c>y</c>. A pixel past the chip's segments or its 128
/// scan rows stays dark.
/// </para>
/// <para>
/// A scan row is a row of the chip's common outputs (ROW0 to ROW127 in the datasheets' pin figures) with the COM odd/even split the
/// module is wired for: SSD1322 modules are wired without the split, SSD1327 modules with it. A split set otherwise interleaves the
/// rows as on the module.
/// </para>
/// <para>
/// The values that make a library's frame upright are found from its init: for example U8g2's ZJY 256 x 64 SSD1322 driver
/// (column offset 0x18, remap 0x16) is <c>new(383, true, 63, true)</c>, and its Seeed 96 x 96 SSD1327 driver (column offset 16,
/// display offset 0x20) is <c>new(111, true, 127, true)</c>.
/// </para>
/// </remarks>
/// <param name="LeftSegment">The segment output the left pixel column shows.</param>
/// <param name="IsSegmentDescending">Whether the columns to the right show lower segments.</param>
/// <param name="TopScanRow">The scan row the top pixel row shows, 0 to 127.</param>
/// <param name="IsScanRowDescending">Whether the rows below show lower scan rows.</param>
public readonly record struct GrayscaleOledWiring(
    int LeftSegment,
    bool IsSegmentDescending,
    int TopScanRow,
    bool IsScanRowDescending)
{
    /// <summary>
    /// Gets the segment pixel column <paramref name="x"/> shows; it may be outside the chip's segments.
    /// </summary>
    /// <param name="x">The pixel column.</param>
    /// <returns>The segment.</returns>
    public int SegmentOf(int x)
        => IsSegmentDescending
            ? LeftSegment - x
            : LeftSegment + x;

    /// <summary>
    /// Gets the scan row pixel row <paramref name="y"/> shows; it may be outside the 128 scan rows.
    /// </summary>
    /// <param name="y">The pixel row.</param>
    /// <returns>The scan row.</returns>
    public int ScanRowOf(int y)
        => IsScanRowDescending
            ? TopScanRow - y
            : TopScanRow + y;

    internal void Validate(
        int segmentCount,
        string parameterName)
    {
        if (LeftSegment < 0 || LeftSegment >= segmentCount)
        {
            throw new ArgumentOutOfRangeException(
                parameterName,
                LeftSegment,
                $"The left segment must be 0 to {segmentCount - 1}.");
        }

        if (TopScanRow is < 0 or >= GrayscaleOledScan.ComCount)
        {
            throw new ArgumentOutOfRangeException(
                parameterName,
                TopScanRow,
                $"The top scan row must be 0 to {GrayscaleOledScan.ComCount - 1}.");
        }
    }
}