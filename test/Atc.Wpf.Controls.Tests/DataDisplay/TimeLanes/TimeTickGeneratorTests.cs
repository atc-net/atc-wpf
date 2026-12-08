namespace Atc.Wpf.Controls.Tests.DataDisplay.TimeLanes;

/// <summary>
/// <see cref="TimeTickGenerator"/> puts ticks on whole local units of a time zone, right across daylight-saving
/// changes and half- and quarter-hour offsets, never closer than the label spacing, and writes clock or elapsed labels.
/// </summary>
public sealed class TimeTickGeneratorTests
{
    private static readonly CultureInfo EnUs = CultureInfo.GetCultureInfo("en-US");
    private static readonly CultureInfo DaDk = CultureInfo.GetCultureInfo("da-DK");

    [Fact]
    public void A_six_hour_window_gets_a_tick_every_hour_with_short_time_labels()
    {
        var start = new DateTimeOffset(2026, 6, 1, 6, 0, 0, TimeSpan.Zero);

        var ticks = Clock(start, start.AddHours(6), TimeZoneInfo.Utc, width: 1000, spacing: 100, EnUs);

        Assert.Equal(7, ticks.Count);
        Assert.Equal(Enumerable.Range(0, 7).Select(h => start.AddHours(h)), ticks.Select(t => t.At));
        Assert.Equal(start.AddHours(1).ToString("t", EnUs), ticks[1].Label);
        Assert.Equal(0, ticks[0].X);
        Assert.Equal(1000, ticks[^1].X, 6);
    }

    [Fact]
    public void Spring_forward_in_copenhagen_has_no_two_oclock_and_no_tick_twice()
    {
        var zone = Copenhagen();
        var start = LocalMidnight(zone, 2026, 3, 29);
        var end = LocalMidnight(zone, 2026, 3, 30);
        Assert.Equal(TimeSpan.FromHours(23), end - start);

        var ticks = Clock(start, end, zone, width: 2300, spacing: 80, EnUs);
        var hours = ticks.Select(t => TimeZoneInfo.ConvertTime(t.At, zone).Hour).ToList();

        Assert.Equal(24, ticks.Count);
        Assert.DoesNotContain(2, hours.Take(23));
        Assert.Equal(ticks.Count, ticks.Select(t => t.At).Distinct().Count());
        Assert.All(ticks, t => Assert.Equal(0, TimeZoneInfo.ConvertTime(t.At, zone).Minute));
        AssertSpacing(ticks, 80);
    }

    [Fact]
    public void Fall_back_in_copenhagen_has_two_ticks_for_the_hour_that_comes_twice()
    {
        var zone = Copenhagen();
        var start = LocalMidnight(zone, 2026, 10, 25);
        var end = LocalMidnight(zone, 2026, 10, 26);
        Assert.Equal(TimeSpan.FromHours(25), end - start);

        var ticks = Clock(start, end, zone, width: 2500, spacing: 80, EnUs);
        var twoOclock = ticks.Where(t => TimeZoneInfo.ConvertTime(t.At, zone).Hour == 2).ToList();

        // One moment each: 02:00 summer time and, an hour later, 02:00 standard time.
        Assert.Equal(26, ticks.Count);
        Assert.Equal(2, twoOclock.Count);
        Assert.Equal(TimeSpan.FromHours(1), twoOclock[1].At - twoOclock[0].At);
        Assert.Equal(twoOclock[0].Label, twoOclock[1].Label);
        AssertSpacing(ticks, 80);
    }

    [Theory]
    [InlineData("Asia/Kolkata", 30)]
    [InlineData("Asia/Kathmandu", 15)]
    public void Half_and_quarter_hour_offsets_get_ticks_on_whole_local_hours(
        string zoneId,
        int utcMinute)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById(zoneId);
        var start = new DateTimeOffset(2026, 6, 1, 0, 0, 0, TimeSpan.Zero);

        var ticks = Clock(start, start.AddHours(12), zone, width: 1200, spacing: 80, EnUs);

        Assert.Equal(12, ticks.Count);
        Assert.All(ticks, t =>
        {
            Assert.Equal(0, TimeZoneInfo.ConvertTime(t.At, zone).Minute);
            Assert.Equal(utcMinute, t.At.UtcDateTime.Minute);
        });
    }

    [Fact]
    public void Three_hour_ticks_stay_on_whole_local_hours_and_apart_over_spring_forward()
    {
        var zone = Copenhagen();
        var start = LocalMidnight(zone, 2026, 3, 28);
        var end = LocalMidnight(zone, 2026, 3, 31);

        var ticks = Clock(start, end, zone, width: 1400, spacing: 30, EnUs);
        var locals = ticks.Select(t => TimeZoneInfo.ConvertTime(t.At, zone)).ToList();

        Assert.All(locals, l => Assert.Equal(0, l.Hour % 3));
        Assert.Equal(25, ticks.Count);
        AssertSpacing(ticks, 30);
    }

    [Fact]
    public void Midnights_are_major_and_labelled_with_the_day()
    {
        var start = new DateTimeOffset(2026, 6, 1, 0, 0, 0, TimeSpan.Zero);

        var ticks = Clock(start, start.AddDays(3), TimeZoneInfo.Utc, width: 1200, spacing: 70, EnUs);

        Assert.All(ticks, t => Assert.Equal(t.At.TimeOfDay == TimeSpan.Zero, t.IsMajor));
        Assert.Equal(4, ticks.Count(t => t.IsMajor));
        Assert.Equal(start.AddDays(1).ToString("ddd d", EnUs), ticks.First(t => t.At == start.AddDays(1)).Label);
    }

    [Theory]
    [InlineData(500, 70)]
    [InlineData(1600, 70)]
    [InlineData(3000, 120)]
    [InlineData(800, 40)]
    public void Labels_are_never_closer_than_the_spacing(
        double width,
        double spacing)
    {
        var zone = Copenhagen();
        var start = LocalMidnight(zone, 2026, 3, 1);

        foreach (var span in new[] { TimeSpan.FromMinutes(3), TimeSpan.FromHours(2), TimeSpan.FromDays(1), TimeSpan.FromDays(40), TimeSpan.FromDays(400), TimeSpan.FromDays(4000) })
        {
            var ticks = Clock(start, start + span, zone, width, spacing, EnUs);

            Assert.NotEmpty(ticks);
            AssertSpacing(ticks, spacing);
        }
    }

    [Fact]
    public void Weeks_start_on_the_cultures_first_day_and_months_name_the_year_in_january()
    {
        var start = new DateTimeOffset(2026, 6, 1, 0, 0, 0, TimeSpan.Zero);

        var weeksUs = Clock(start, start.AddDays(60), TimeZoneInfo.Utc, width: 900, spacing: 90, EnUs);
        var weeksDk = Clock(start, start.AddDays(60), TimeZoneInfo.Utc, width: 900, spacing: 90, DaDk);

        Assert.All(weeksUs, t => Assert.Equal(DayOfWeek.Sunday, t.At.DayOfWeek));
        Assert.All(weeksDk, t => Assert.Equal(DayOfWeek.Monday, t.At.DayOfWeek));

        var months = Clock(start, start.AddDays(400), TimeZoneInfo.Utc, width: 1200, spacing: 70, EnUs);
        var january = months.Single(t => t.At.Month == 1);

        Assert.All(months, t => Assert.Equal(1, t.At.Day));
        Assert.True(january.IsMajor);
        Assert.Equal(january.At.ToString("MMM yyyy", EnUs), january.Label);
        Assert.Equal(start.ToString("MMM", EnUs), months[0].Label);
    }

    [Fact]
    public void The_culture_writes_the_labels()
    {
        var start = new DateTimeOffset(2026, 6, 1, 6, 0, 0, TimeSpan.Zero);

        var us = Clock(start, start.AddHours(6), TimeZoneInfo.Utc, 1000, 100, EnUs);
        var dk = Clock(start, start.AddHours(6), TimeZoneInfo.Utc, 1000, 100, DaDk);

        Assert.Equal(start.AddHours(1).ToString("t", DaDk), dk[1].Label);
        Assert.NotEqual(us[1].Label, dk[1].Label, StringComparer.Ordinal);
    }

    [Fact]
    public void Elapsed_labels_count_from_the_origin()
    {
        var origin = new DateTimeOffset(2026, 6, 1, 12, 0, 7, TimeSpan.Zero);

        var ticks = TimeTickGenerator.For(origin, origin.AddMinutes(3), TimeZoneInfo.Utc, 600, 70, TimeRulerLabelMode.Elapsed, origin, EnUs);

        Assert.Equal(["0:00", "0:30", "1:00", "1:30", "2:00", "2:30", "3:00"], ticks.Select(t => t.Label), StringComparer.Ordinal);
        Assert.Equal([true, false, true, false, true, false, true], ticks.Select(t => t.IsMajor));

        var hours = TimeTickGenerator.For(origin.AddMinutes(-90), origin.AddHours(2), TimeZoneInfo.Utc, 300, 70, TimeRulerLabelMode.Elapsed, origin, EnUs);

        Assert.Equal(["-1:00:00", "0:00:00", "1:00:00", "2:00:00"], hours.Select(t => t.Label), StringComparer.Ordinal);
    }

    [Fact]
    public void A_hundred_years_in_tiny_steps_stops_at_the_most_ticks()
    {
        var start = new DateTimeOffset(1950, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var watch = Stopwatch.StartNew();

        var tiny = TimeTickGenerator.For(start, start.AddYears(100), TimeZoneInfo.Utc, 1e9, 1, TimeRulerLabelMode.Clock, start, EnUs);
        var normal = TimeTickGenerator.For(start, start.AddYears(100), TimeZoneInfo.Utc, 1000, 70, TimeRulerLabelMode.Clock, start, EnUs);

        Assert.Equal(TimeTickGenerator.MaximumTicks, tiny.Count);
        Assert.InRange(normal.Count, 2, 20);
        Assert.True(watch.ElapsedMilliseconds < 5000, $"{watch.ElapsedMilliseconds} ms");
    }

    [Fact]
    public void An_empty_window_or_no_width_gives_no_ticks()
    {
        var start = new DateTimeOffset(2026, 6, 1, 0, 0, 0, TimeSpan.Zero);

        Assert.Empty(Clock(start, start, TimeZoneInfo.Utc, 1000, 70, EnUs));
        Assert.Empty(Clock(start, start.AddHours(-1), TimeZoneInfo.Utc, 1000, 70, EnUs));
        Assert.Empty(Clock(start, start.AddHours(1), TimeZoneInfo.Utc, 0, 70, EnUs));
    }

    private static IReadOnlyList<TimeTick> Clock(
        DateTimeOffset start,
        DateTimeOffset end,
        TimeZoneInfo zone,
        double width,
        double spacing,
        CultureInfo culture)
        => TimeTickGenerator.For(start, end, zone, width, spacing, TimeRulerLabelMode.Clock, start, culture);

    private static TimeZoneInfo Copenhagen()
        => TimeZoneInfo.FindSystemTimeZoneById("Europe/Copenhagen");

    private static DateTimeOffset LocalMidnight(
        TimeZoneInfo zone,
        int year,
        int month,
        int day)
    {
        var local = new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Unspecified);
        return new DateTimeOffset(local, zone.GetUtcOffset(local));
    }

    private static void AssertSpacing(
        IReadOnlyList<TimeTick> ticks,
        double spacing)
    {
        for (var i = 1; i < ticks.Count; i++)
        {
            Assert.True(ticks[i].X - ticks[i - 1].X >= spacing - 1e-6, $"{ticks[i - 1].At:o} and {ticks[i].At:o} are {ticks[i].X - ticks[i - 1].X} apart");
        }
    }
}