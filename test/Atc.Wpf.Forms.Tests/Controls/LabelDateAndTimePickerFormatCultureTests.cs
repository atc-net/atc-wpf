namespace Atc.Wpf.Forms.Tests.Controls;

/// <summary>
/// An English UI with Danish dates (FormatCulturePolicy.Regional on a Danish PC, or a format set apart from the
/// language): the pickers show, read and check dates and times in the format culture, as the WPF date picker inside
/// them and a binding's StringFormat do, and follow it when it changes without the language.
/// </summary>
[Collection(nameof(FormatCultureTestGroup))]
public sealed class LabelDateAndTimePickerFormatCultureTests : IDisposable
{
    private static readonly CultureInfo EnUs = CultureInfo.GetCultureInfo("en-US");
    private static readonly CultureInfo DaDk = CultureInfo.GetCultureInfo("da-DK");
    private static readonly CultureInfo DeDe = CultureInfo.GetCultureInfo("de-DE");
    private static readonly DateTime ChristmasEve = new(2026, 12, 24, 14, 30, 0, DateTimeKind.Unspecified);

    private readonly CultureInfo originalUiCulture = CultureManager.UiCulture;
    private readonly FormatCulturePolicy originalPolicy = CultureManager.FormatCulturePolicy;
    private readonly CultureInfo originalFormatCulture = CultureManager.FormatCulture;
    private readonly CultureInfo originalCulture = Thread.CurrentThread.CurrentCulture;

    public LabelDateAndTimePickerFormatCultureTests()
    {
        CultureManager.FormatCulturePolicy = FormatCulturePolicy.Fixed;
        CultureManager.UiCulture = EnUs;
        CultureManager.SetBackendCulture(DaDk);
    }

    public void Dispose()
    {
        CultureManager.FormatCulturePolicy = FormatCulturePolicy.Fixed;
        CultureManager.UiCulture = originalUiCulture;
        CultureManager.SetBackendCulture(originalFormatCulture);
        CultureManager.FormatCulturePolicy = originalPolicy;
        Thread.CurrentThread.CurrentCulture = originalCulture;
        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
    }

    [StaFact]
    public void LabelDatePicker_shows_the_date_in_the_format_culture_and_follows_it()
    {
        var sut = new LabelDatePicker { SelectedDate = ChristmasEve.Date };
        var shown = sut.Text;

        CultureManager.SetBackendCulture(DeDe);

        Assert.Equal(ChristmasEve.ToString(DaDk.DateTimeFormat.ShortDatePattern, DaDk), shown);
        Assert.Equal(ChristmasEve.ToString(DeDe.DateTimeFormat.ShortDatePattern, DeDe), sut.Text);
    }

    [StaFact]
    public void LabelDatePicker_reads_and_checks_a_typed_date_in_the_format_culture()
    {
        var sut = new LabelDatePicker();
        var typed = ChristmasEve.ToString(DaDk.DateTimeFormat.ShortDatePattern, DaDk);

        sut.Text = typed;

        // Day first: the 24th month of an en-US date would not be valid.
        Assert.True(sut.IsValid());
        Assert.Equal(ChristmasEve.Date, sut.SelectedDate);
    }

    /// <summary>
    /// A new language with the same format is no reason to write the pickers' texts again: the date as the user wrote
    /// it stays.
    /// </summary>
    [StaFact]
    public void A_new_language_that_keeps_the_format_leaves_the_text_as_written()
    {
        var sut = new LabelDatePicker { SelectedDate = ChristmasEve.Date };
        sut.Text = "24-12-2026";
        var written = sut.Text;

        CultureManager.UiCulture = DeDe;

        Assert.Equal("24-12-2026", written);
        Assert.Equal("24-12-2026", sut.Text);
    }

    [StaFact]
    public void LabelTimePicker_shows_the_time_in_the_format_culture_and_follows_it()
    {
        var sut = new LabelTimePicker { SelectedTime = ChristmasEve };
        var shown = sut.Text;

        CultureManager.SetBackendCulture(EnUs);

        Assert.Equal(ChristmasEve.ToShortTimeStringUsingSpecificCulture(DaDk), shown);
        Assert.Equal(ChristmasEve.ToShortTimeStringUsingSpecificCulture(EnUs), sut.Text);
    }

    [StaFact]
    public void LabelDateTimePicker_shows_the_date_and_time_in_the_format_culture_and_follows_it()
    {
        var sut = new LabelDateTimePicker { SelectedDate = ChristmasEve };
        var shownDate = sut.TextDate;
        var shownTime = sut.TextTime;

        CultureManager.SetBackendCulture(EnUs);

        Assert.Equal(ChristmasEve.ToString(DaDk.DateTimeFormat.ShortDatePattern, DaDk), shownDate);
        Assert.Equal(ChristmasEve.ToShortTimeStringUsingSpecificCulture(DaDk), shownTime);
        Assert.Equal(ChristmasEve.ToString(EnUs.DateTimeFormat.ShortDatePattern, EnUs), sut.TextDate);
        Assert.Equal(ChristmasEve.ToShortTimeStringUsingSpecificCulture(EnUs), sut.TextTime);
    }
}