namespace Atc.Wpf.Controls.Internal;

/// <summary>
/// Keeps the text layouts of ruler labels (<see cref="Zoom.ZoomRuler"/>, <see cref="DataDisplay.TimeRuler"/>), which
/// show the same labels on most frames. The layouts are dropped when the font size, the typeface, the brush, the DPI or
/// the culture change, and when the cache is full.
/// </summary>
internal sealed class FormattedLabelCache
{
    private readonly Dictionary<string, FormattedText> labels = new(StringComparer.Ordinal);
    private readonly int capacity;
    private CultureInfo? culture;
    private Typeface? typeface;
    private double fontSize;
    private Brush? brush;
    private double pixelsPerDip;

    /// <summary>
    /// Initializes a new instance of the <see cref="FormattedLabelCache"/> class.
    /// </summary>
    /// <param name="capacity">The most labels kept; one more starts the cache over.</param>
    public FormattedLabelCache(int capacity = 256)
        => this.capacity = capacity;

    /// <summary>
    /// Gets how many labels are kept.
    /// </summary>
    public int Count
        => labels.Count;

    /// <summary>
    /// Returns the layout of a label, laid out now or kept from an earlier call with the same look.
    /// </summary>
    /// <param name="label">The text.</param>
    /// <param name="labelCulture">The culture the text is laid out in.</param>
    /// <param name="labelTypeface">The typeface.</param>
    /// <param name="labelFontSize">The font size.</param>
    /// <param name="labelBrush">The brush; compared by reference, as a theme hands out shared brushes.</param>
    /// <param name="labelPixelsPerDip">The DPI scale of the visual the label is drawn on.</param>
    /// <returns>The layout, laid out left to right.</returns>
    public FormattedText Get(
        string label,
        CultureInfo labelCulture,
        Typeface labelTypeface,
        double labelFontSize,
        Brush labelBrush,
        double labelPixelsPerDip)
    {
        if (System.Math.Abs(labelFontSize - fontSize) > 0.001 ||
            !Equals(labelTypeface, typeface) ||
            !ReferenceEquals(labelBrush, brush) ||
            System.Math.Abs(labelPixelsPerDip - pixelsPerDip) > 0.001 ||
            !Equals(labelCulture, culture) ||
            labels.Count >= capacity)
        {
            labels.Clear();
            culture = labelCulture;
            typeface = labelTypeface;
            fontSize = labelFontSize;
            brush = labelBrush;
            pixelsPerDip = labelPixelsPerDip;
        }

        if (!labels.TryGetValue(label, out var formatted))
        {
            formatted = new FormattedText(
                label,
                labelCulture,
                FlowDirection.LeftToRight,
                labelTypeface,
                labelFontSize,
                labelBrush,
                labelPixelsPerDip);
            labels[label] = formatted;
        }

        return formatted;
    }
}