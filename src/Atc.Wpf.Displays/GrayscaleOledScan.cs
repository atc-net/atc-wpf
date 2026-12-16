namespace Atc.Wpf.Displays;

/// <summary>
/// The row scan of the 128-COM greyscale Solomon chips (SSD1322, SSD1327): which RAM row a pixel row of the panel shows.
/// </summary>
internal static class GrayscaleOledScan
{
    /// <summary>The number of common outputs.</summary>
    public const int ComCount = 128;

    private const int HalfComCount = ComCount / 2;

    /// <summary>
    /// Gets the row of the display (before the start line) a pixel row shows; <see langword="false"/> for a dark row.
    /// </summary>
    /// <remarks>
    /// 1. The wiring gives the scan row and, with the split the module is wired for, the COM pin (SSD1327 Figure 10-5: with the split
    ///    pin p carries scan row 2p below 64 and 2(p - 64) + 1 above; SSD1322 Figure 10-6 is the same arrangement, ⚠️ derived).
    /// 2. The chip's own split setting gives the scan row on that pin.
    /// 3. The display offset, multiplex ratio and COM remap: the SSD1306's derived formula, which reproduces SSD1327 Table 8-9:
    ///    j = (slot + offset) mod 128, or (slot - offset) mod 128 with the remap; dark when j is past the multiplex ratio; the display
    ///    row is j, or ratio - 1 - j with the remap.
    /// </remarks>
    public static bool TryGetDisplayRow(
        int panelRow,
        GrayscaleOledWiring wiring,
        bool isWiredForSplit,
        bool isSplit,
        bool isComRemapped,
        int offset,
        int multiplex,
        out int displayRow)
    {
        displayRow = 0;

        var scanRow = wiring.ScanRowOf(panelRow);
        if (scanRow is < 0 or >= ComCount)
        {
            return false;
        }

        var pin = isWiredForSplit
            ? SplitPinOf(scanRow)
            : scanRow;
        var slot = isSplit
            ? SplitScanRowOf(pin)
            : pin;
        var scan = isComRemapped
            ? (slot - offset + ComCount) % ComCount
            : (slot + offset) % ComCount;
        if (scan >= multiplex)
        {
            return false;
        }

        displayRow = isComRemapped
            ? multiplex - 1 - scan
            : scan;
        return true;
    }

    private static int SplitPinOf(int scanRow)
        => (scanRow % 2) == 0
            ? scanRow / 2
            : HalfComCount + (scanRow / 2);

    private static int SplitScanRowOf(int pin)
        => pin < HalfComCount
            ? 2 * pin
            : (2 * (pin - HalfComCount)) + 1;
}