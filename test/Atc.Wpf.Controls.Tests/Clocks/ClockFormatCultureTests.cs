namespace Atc.Wpf.Controls.Tests.Clocks;

/// <summary>
/// The clocks write AM and PM in the format culture, and again when it changes, also while the time stands still.
/// </summary>
[Collection(nameof(UiCultureTestGroup))]
public sealed class ClockFormatCultureTests : IDisposable
{
    private static readonly CultureInfo EnUs = CultureInfo.GetCultureInfo("en-US");
    private static readonly CultureInfo JaJp = CultureInfo.GetCultureInfo("ja-JP");

    private readonly CultureInfo originalUiCulture = Atc.Wpf.Translation.CultureManager.UiCulture;
    private readonly CultureInfo originalCulture = Thread.CurrentThread.CurrentCulture;
    private readonly Atc.Wpf.Translation.FormatCulturePolicy originalPolicy = Atc.Wpf.Translation.CultureManager.FormatCulturePolicy;
    private readonly CultureInfo originalFormatCulture = Atc.Wpf.Translation.CultureManager.FormatCulture;

    public ClockFormatCultureTests()
    {
        Atc.Wpf.Translation.CultureManager.UiCulture = EnUs;
        Atc.Wpf.Translation.CultureManager.FormatCulturePolicy = Atc.Wpf.Translation.FormatCulturePolicy.Fixed;
        Atc.Wpf.Translation.CultureManager.SetBackendCulture(EnUs);
    }

    public void Dispose()
    {
        Atc.Wpf.Translation.CultureManager.FormatCulturePolicy = Atc.Wpf.Translation.FormatCulturePolicy.Fixed;
        Atc.Wpf.Translation.CultureManager.UiCulture = originalUiCulture;
        Atc.Wpf.Translation.CultureManager.SetBackendCulture(originalFormatCulture);
        Atc.Wpf.Translation.CultureManager.FormatCulturePolicy = originalPolicy;
        Thread.CurrentThread.CurrentCulture = originalCulture;
        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
    }

    [StaFact]
    public void DigitalClock_FormatCultureChanges_TheDesignatorFollowsWhileTheTimeStandsStill()
    {
        var sut = new DigitalClock { FollowCurrentTime = false, ShowAmPm = true };
        sut.SetTime(new TimeSpan(13, 5, 0));
        Assert.Equal(EnUs.DateTimeFormat.PMDesignator, sut.AmPmText.Text);

        Atc.Wpf.Translation.CultureManager.SetBackendCulture(JaJp);
        ThemedHost.Pump();

        Assert.Equal(JaJp.DateTimeFormat.PMDesignator, sut.AmPmText.Text);
    }

    [StaFact]
    public void AnalogClock_FormatCultureChanges_TheDesignatorFollowsWhileTheTimeStandsStill()
    {
        var sut = new AnalogClock { FollowCurrentTime = false };
        sut.SetTime(new TimeSpan(13, 5, 0));
        Assert.Equal(EnUs.DateTimeFormat.PMDesignator, sut.AmPmText.Text);

        Atc.Wpf.Translation.CultureManager.SetBackendCulture(JaJp);
        ThemedHost.Pump();

        Assert.Equal(JaJp.DateTimeFormat.PMDesignator, sut.AmPmText.Text);
    }

    [StaFact]
    public void AnalogClock_FormatCultureApartFromTheThreadsCulture_WritesTheFormatCulturesDesignator()
    {
        Atc.Wpf.Translation.CultureManager.SetBackendCulture(JaJp);
        Thread.CurrentThread.CurrentCulture = EnUs;

        var sut = new AnalogClock { FollowCurrentTime = false };
        sut.SetTime(new TimeSpan(13, 5, 0));

        Assert.Equal(JaJp.DateTimeFormat.PMDesignator, sut.AmPmText.Text);
    }
}