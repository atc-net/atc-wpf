namespace Atc.Wpf.Controls.Tests.DataDisplay.TimeLanes;

/// <summary>
/// <see cref="TimeRuler"/> writes its labels and its visible window in the app's language and follows a change
/// without a reload. Changing the UI culture is process-wide, so these tests don't run alongside others.
/// </summary>
[Collection(nameof(UiCultureTestGroup))]
public sealed class TimeRulerCultureTests : WpfTestBase
{
    private static readonly CultureInfo EnUs = CultureInfo.GetCultureInfo("en-US");
    private static readonly CultureInfo DaDk = CultureInfo.GetCultureInfo("da-DK");
    private static readonly DateTimeOffset Day = new(2026, 6, 1, 0, 0, 0, TimeSpan.Zero);

    private readonly CultureInfo originalUiCulture = Atc.Wpf.Translation.CultureManager.UiCulture;

    public TimeRulerCultureTests()
        => Atc.Wpf.Translation.CultureManager.UiCulture = EnUs;

    [StaFact]
    public void The_labels_and_the_visible_window_follow_the_apps_language_without_a_reload()
    {
        var start = Day.AddHours(6);
        var end = Day.AddHours(18);
        var ruler = new TimeRuler
        {
            Viewport = new TimeViewport(start, end) { TimeZone = TimeZoneInfo.Utc },
            Width = 600,
            HorizontalAlignment = HorizontalAlignment.Left,
        };
        var window = ThemedHost.Show(ruler, "DataDisplay/TimeLanes/TimeRuler.xaml", (typeof(TimeRuler), "AtcApps.Styles.TimeRuler"));

        try
        {
            AssertLabelsIn(ruler, EnUs);
            Assert.Equal(WindowText(start, end, EnUs), ruler.GetVisibleWindowText());

            var renders = ruler.RenderCount;
            Atc.Wpf.Translation.CultureManager.UiCulture = DaDk;
            ThemedHost.Pump();

            Assert.True(ruler.RenderCount > renders);
            AssertLabelsIn(ruler, DaDk);
            Assert.Equal(WindowText(start, end, DaDk), ruler.GetVisibleWindowText());
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_window_over_two_days_names_both_dates()
    {
        var start = Day.AddHours(-2);
        var end = Day.AddHours(2);
        var ruler = new TimeRuler { Viewport = new TimeViewport(start, end) { TimeZone = TimeZoneInfo.Utc } };

        Assert.Equal(start.ToString("g", EnUs) + " – " + end.ToString("g", EnUs), ruler.GetVisibleWindowText());
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Atc.Wpf.Translation.CultureManager.UiCulture = originalUiCulture;
        }

        base.Dispose(disposing);
    }

    private static string WindowText(
        DateTimeOffset start,
        DateTimeOffset end,
        CultureInfo culture)
        => start.ToString("d", culture) + " " + start.ToString("t", culture) + " – " + end.ToString("t", culture);

    private static void AssertLabelsIn(
        TimeRuler ruler,
        CultureInfo culture)
    {
        var minor = ruler.Labels.Where(l => !l.Tick.IsMajor).ToList();

        Assert.NotEmpty(minor);
        Assert.All(minor, l => Assert.Equal(l.Tick.At.ToString("t", culture), l.Tick.Label));
    }
}