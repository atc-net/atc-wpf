namespace Atc.Wpf.Controls.Tests.Internal;

/// <summary>
/// The rulers draw the same labels on most frames; a label's text layout is reused while nothing that shapes it
/// changes.
/// </summary>
public sealed class FormattedLabelCacheTests
{
    private static readonly Typeface SegoeUi = new("Segoe UI");
    private static readonly CultureInfo EnUs = CultureInfo.GetCultureInfo("en-US");

    [StaFact]
    public void The_same_label_with_the_same_look_is_laid_out_once()
    {
        var sut = new FormattedLabelCache();

        var first = Get(sut, "12:00");
        var second = Get(sut, "12:00");

        Assert.Same(first, second);
        Assert.NotSame(first, Get(sut, "13:00"));
    }

    [StaFact]
    public void A_change_of_size_typeface_brush_DPI_or_culture_lays_the_label_out_again()
    {
        var sut = new FormattedLabelCache();
        var before = Get(sut, "12:00");

        var larger = Get(sut, "12:00", fontSize: 14);
        var otherTypeface = Get(sut, "12:00", fontSize: 14, typeface: new Typeface("Consolas"));
        var otherBrush = Get(sut, "12:00", fontSize: 14, typeface: new Typeface("Consolas"), brush: Brushes.Red);
        var otherDpi = Get(sut, "12:00", fontSize: 14, typeface: new Typeface("Consolas"), brush: Brushes.Red, pixelsPerDip: 1.5);
        var otherCulture = Get(
            sut,
            "12:00",
            fontSize: 14,
            typeface: new Typeface("Consolas"),
            brush: Brushes.Red,
            pixelsPerDip: 1.5,
            culture: CultureInfo.GetCultureInfo("da-DK"));

        Assert.Equal(6, new object[] { before, larger, otherTypeface, otherBrush, otherDpi, otherCulture }.Distinct().Count());
        Assert.True(larger.Height > before.Height);
        Assert.Equal(1.5, otherDpi.PixelsPerDip);
    }

    [StaFact]
    public void An_equal_typeface_made_again_keeps_the_layouts()
    {
        var sut = new FormattedLabelCache();
        var before = Get(sut, "12:00", typeface: new Typeface("Consolas"));

        var after = Get(sut, "12:00", typeface: new Typeface("Consolas"));

        Assert.Same(before, after);
    }

    [StaFact]
    public void Past_its_capacity_the_cache_starts_over()
    {
        var sut = new FormattedLabelCache(capacity: 3);
        var first = Get(sut, "1");
        Get(sut, "2");
        Get(sut, "3");

        Get(sut, "4");

        Assert.Equal(1, sut.Count);
        Assert.NotSame(first, Get(sut, "1"));
    }

    private static FormattedText Get(
        FormattedLabelCache sut,
        string label,
        double fontSize = 11,
        Typeface? typeface = null,
        Brush? brush = null,
        double pixelsPerDip = 1.0,
        CultureInfo? culture = null)
        => sut.Get(label, culture ?? EnUs, typeface ?? SegoeUi, fontSize, brush ?? Brushes.Black, pixelsPerDip);
}