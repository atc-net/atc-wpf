#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Works out the ticks and labels of a time ruler: whole local units of a time zone, right across daylight-saving
/// changes, or the time since an origin.
/// </summary>
/// <remarks>
/// Every real UTC offset is a whole number of quarter hours, so ticks of 15 minutes or less are whole local units
/// when they are whole UTC units. Ticks of 30 minutes to 12 hours are found among the UTC quarter hours by their local
/// time: a local hour that does not exist (spring) has no tick, and a local hour that comes twice (autumn) has two,
/// one for each moment. Days, weeks, months and years start at local midnight.
/// </remarks>
internal static class TimeTickGenerator
{
    /// <summary>
    /// The most ticks one call returns.
    /// </summary>
    public const int MaximumTicks = 2000;

    private const int MaximumSteps = 250_000;

    private static readonly TimeSpan OneHour = TimeSpan.FromHours(1);
    private static readonly TimeSpan QuarterHour = TimeSpan.FromMinutes(15);

    private static readonly TimeTickInterval[] ClockIntervals =
    [
        new(TimeTickUnit.Second, 1, TimeSpan.FromSeconds(1)),
        new(TimeTickUnit.Second, 5, TimeSpan.FromSeconds(5)),
        new(TimeTickUnit.Second, 15, TimeSpan.FromSeconds(15)),
        new(TimeTickUnit.Second, 30, TimeSpan.FromSeconds(30)),
        new(TimeTickUnit.Minute, 1, TimeSpan.FromMinutes(1)),
        new(TimeTickUnit.Minute, 5, TimeSpan.FromMinutes(5)),
        new(TimeTickUnit.Minute, 15, TimeSpan.FromMinutes(15)),
        new(TimeTickUnit.Minute, 30, TimeSpan.FromMinutes(30)),
        new(TimeTickUnit.Hour, 1, OneHour),
        new(TimeTickUnit.Hour, 3, TimeSpan.FromHours(2)),
        new(TimeTickUnit.Hour, 6, TimeSpan.FromHours(5)),
        new(TimeTickUnit.Hour, 12, TimeSpan.FromHours(11)),
        new(TimeTickUnit.Day, 1, TimeSpan.FromHours(23)),
        new(TimeTickUnit.Week, 1, TimeSpan.FromDays(7) - OneHour),
        new(TimeTickUnit.Month, 1, TimeSpan.FromDays(28) - OneHour),
        new(TimeTickUnit.Month, 3, TimeSpan.FromDays(89) - OneHour),
        new(TimeTickUnit.Year, 1, TimeSpan.FromDays(365) - OneHour),
        new(TimeTickUnit.Year, 2, TimeSpan.FromDays(730) - OneHour),
        new(TimeTickUnit.Year, 5, TimeSpan.FromDays(1826) - OneHour),
        new(TimeTickUnit.Year, 10, TimeSpan.FromDays(3652) - OneHour),
        new(TimeTickUnit.Year, 25, TimeSpan.FromDays(9131) - OneHour),
        new(TimeTickUnit.Year, 50, TimeSpan.FromDays(18262) - OneHour),
        new(TimeTickUnit.Year, 100, TimeSpan.FromDays(36524) - OneHour),
    ];

    private static readonly TimeSpan[] ElapsedIntervals =
    [
        TimeSpan.FromSeconds(1),
        TimeSpan.FromSeconds(5),
        TimeSpan.FromSeconds(15),
        TimeSpan.FromSeconds(30),
        TimeSpan.FromMinutes(1),
        TimeSpan.FromMinutes(5),
        TimeSpan.FromMinutes(15),
        TimeSpan.FromMinutes(30),
        TimeSpan.FromHours(1),
        TimeSpan.FromHours(3),
        TimeSpan.FromHours(6),
        TimeSpan.FromHours(12),
        TimeSpan.FromDays(1),
        TimeSpan.FromDays(7),
        TimeSpan.FromDays(30),
        TimeSpan.FromDays(365),
    ];

    /// <summary>
    /// Gets the ticks of a window, from the left.
    /// </summary>
    /// <param name="start">The start of the window.</param>
    /// <param name="end">The end of the window.</param>
    /// <param name="zone">The time zone of the clock labels.</param>
    /// <param name="width">The width of the ruler.</param>
    /// <param name="minimumLabelSpacing">The least room between two labels; the smallest interval that gives it is used.</param>
    /// <param name="mode">Clock labels, or the time since <paramref name="origin"/>.</param>
    /// <param name="origin">The moment 0:00 of elapsed labels.</param>
    /// <param name="culture">How times, days and months are written.</param>
    /// <returns>The ticks, at most <see cref="MaximumTicks"/>.</returns>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The settings of the ruler, in one place.")]
    public static IReadOnlyList<TimeTick> For(
        DateTimeOffset start,
        DateTimeOffset end,
        TimeZoneInfo zone,
        double width,
        double minimumLabelSpacing,
        TimeRulerLabelMode mode,
        DateTimeOffset origin,
        CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(zone);
        ArgumentNullException.ThrowIfNull(culture);

        var ticks = new List<TimeTick>();

        if (!(width > 0) || end <= start)
        {
            return ticks;
        }

        var window = new Window(start, end, width);

        if (mode == TimeRulerLabelMode.Elapsed)
        {
            AddElapsed(ticks, window, PickElapsed(window, minimumLabelSpacing), origin, culture);
            return ticks;
        }

        var interval = PickClock(window, minimumLabelSpacing);

        if (interval.Unit >= TimeTickUnit.Day)
        {
            AddDates(ticks, window, interval, zone, culture);
        }
        else if (interval.Shortest <= QuarterHour)
        {
            AddUtcAligned(ticks, window, interval, zone, culture);
        }
        else
        {
            AddLocalAligned(ticks, window, interval, zone, culture);
        }

        return ticks;
    }

    private static TimeTickInterval PickClock(
        Window window,
        double minimumLabelSpacing)
    {
        foreach (var interval in ClockIntervals)
        {
            if (window.Pixels(interval.Shortest) >= minimumLabelSpacing)
            {
                return interval;
            }
        }

        return ClockIntervals[^1];
    }

    private static TimeSpan PickElapsed(
        Window window,
        double minimumLabelSpacing)
    {
        foreach (var interval in ElapsedIntervals)
        {
            if (window.Pixels(interval) >= minimumLabelSpacing)
            {
                return interval;
            }
        }

        return ElapsedIntervals[^1];
    }

    /// <summary>
    /// Seconds and minutes up to a quarter hour: whole UTC units are whole local units.
    /// </summary>
    private static void AddUtcAligned(
        List<TimeTick> ticks,
        Window window,
        TimeTickInterval interval,
        TimeZoneInfo zone,
        CultureInfo culture)
    {
        var step = interval.Shortest.Ticks;
        var first = CeilingTo(window.Start.UtcTicks, step);

        for (var at = first; at <= window.End.UtcTicks && ticks.Count < MaximumTicks; at += step)
        {
            var moment = new DateTimeOffset(at, TimeSpan.Zero);
            Add(ticks, window, moment, interval.Unit, TimeZoneInfo.ConvertTime(moment, zone), culture);
        }
    }

    /// <summary>
    /// Half hours and hours: the UTC quarter hours whose local time is a whole unit.
    /// </summary>
    private static void AddLocalAligned(
        List<TimeTick> ticks,
        Window window,
        TimeTickInterval interval,
        TimeZoneInfo zone,
        CultureInfo culture)
    {
        var step = QuarterHour.Ticks;
        var first = CeilingTo(window.Start.UtcTicks, step);
        var steps = 0;

        for (var at = first; at <= window.End.UtcTicks && ticks.Count < MaximumTicks && steps < MaximumSteps; at += step, steps++)
        {
            var moment = new DateTimeOffset(at, TimeSpan.Zero);
            var local = TimeZoneInfo.ConvertTime(moment, zone);

            var isWhole = interval.Unit == TimeTickUnit.Minute
                ? local.Minute % interval.Count == 0
                : local.Minute == 0 && local.Hour % interval.Count == 0;

            if (isWhole && local.Second == 0)
            {
                Add(ticks, window, moment, interval.Unit, local, culture);
            }
        }
    }

    /// <summary>
    /// Days, weeks, months and years: local midnights.
    /// </summary>
    private static void AddDates(
        List<TimeTick> ticks,
        Window window,
        TimeTickInterval interval,
        TimeZoneInfo zone,
        CultureInfo culture)
    {
        var localStart = TimeZoneInfo.ConvertTime(window.Start, zone).DateTime.Date;
        var date = FirstDate(localStart, interval, culture);

        for (var steps = 0; steps < MaximumSteps && ticks.Count < MaximumTicks && date.Year < 9999; steps++)
        {
            var moment = LocalMidnight(date, zone);

            if (moment > window.End)
            {
                break;
            }

            if (moment >= window.Start)
            {
                var local = TimeZoneInfo.ConvertTime(moment, zone);
                var isMajor = interval.Unit switch
                {
                    TimeTickUnit.Day => date.Day == 1,
                    TimeTickUnit.Week => date.Day <= 7,
                    TimeTickUnit.Month => date.Month == 1,
                    _ => date.Year % (interval.Count < 10 ? 10 : 100) == 0,
                };

                ticks.Add(new TimeTick(moment, window.ToX(moment), DateLabel(local, interval.Unit, isMajor, culture), isMajor));
            }

            if (interval.Unit == TimeTickUnit.Year && date.Year > 9998 - interval.Count)
            {
                break;
            }

            date = interval.Unit switch
            {
                TimeTickUnit.Day => date.AddDays(1),
                TimeTickUnit.Week => date.AddDays(7),
                TimeTickUnit.Month => date.AddMonths(interval.Count),
                _ => date.AddYears(interval.Count),
            };
        }
    }

    private static DateTime FirstDate(
        DateTime localStart,
        TimeTickInterval interval,
        CultureInfo culture)
    {
        switch (interval.Unit)
        {
            case TimeTickUnit.Week:
            {
                var date = localStart;
                var firstDay = culture.DateTimeFormat.FirstDayOfWeek;

                while (date.DayOfWeek != firstDay && date > DateTime.MinValue.AddDays(7))
                {
                    date = date.AddDays(-1);
                }

                return date;
            }

            case TimeTickUnit.Month:
            {
                var date = new DateTime(localStart.Year, localStart.Month, 1, 0, 0, 0, DateTimeKind.Unspecified);
                return date.AddMonths(-((date.Month - 1) % interval.Count));
            }

            case TimeTickUnit.Year:
                return new DateTime(System.Math.Max(1, localStart.Year - (localStart.Year % interval.Count)), 1, 1, 0, 0, 0, DateTimeKind.Unspecified);

            default:
                return DateTime.SpecifyKind(localStart, DateTimeKind.Unspecified);
        }
    }

    /// <summary>
    /// The moment a local date starts; where midnight does not exist (a daylight-saving change at midnight), the first
    /// moment that does, and where it comes twice, the first.
    /// </summary>
    private static DateTimeOffset LocalMidnight(
        DateTime date,
        TimeZoneInfo zone)
    {
        var local = DateTime.SpecifyKind(date, DateTimeKind.Unspecified);

        for (var guard = 0; guard < 16 && zone.IsInvalidTime(local); guard++)
        {
            local = local.AddMinutes(15);
        }

        var offset = zone.IsAmbiguousTime(local)
            ? zone.GetAmbiguousTimeOffsets(local).Max()
            : zone.GetUtcOffset(local);

        return new DateTimeOffset(local, offset);
    }

    private static void AddElapsed(
        List<TimeTick> ticks,
        Window window,
        TimeSpan interval,
        DateTimeOffset origin,
        CultureInfo culture)
    {
        var step = interval.Ticks;
        var fromOrigin = window.Start.UtcTicks - origin.UtcTicks;
        var first = origin.UtcTicks + (CeilingDivide(fromOrigin, step) * step);
        var withHours = System.Math.Max(System.Math.Abs(fromOrigin), System.Math.Abs(window.End.UtcTicks - origin.UtcTicks)) >= TimeSpan.TicksPerHour;
        var majorEvery = MajorEvery(interval);

        for (var at = first; at <= window.End.UtcTicks && ticks.Count < MaximumTicks; at += step)
        {
            var moment = new DateTimeOffset(at, origin.Offset);
            var elapsed = at - origin.UtcTicks;
            ticks.Add(new TimeTick(moment, window.ToX(moment), ElapsedLabel(elapsed, withHours, culture), elapsed % majorEvery == 0));
        }
    }

    /// <summary>
    /// A tick of a whole minute among seconds, a whole hour among minutes, a whole day among hours is major.
    /// </summary>
    private static long MajorEvery(TimeSpan interval)
    {
        if (interval < TimeSpan.FromMinutes(1))
        {
            return TimeSpan.TicksPerMinute;
        }

        return interval < OneHour ? TimeSpan.TicksPerHour : TimeSpan.TicksPerDay;
    }

    private static void Add(
        List<TimeTick> ticks,
        Window window,
        DateTimeOffset moment,
        TimeTickUnit unit,
        DateTimeOffset local,
        CultureInfo culture)
    {
        var isMidnight = local.TimeOfDay == TimeSpan.Zero;
        var isMajor = unit switch
        {
            TimeTickUnit.Second => local.Second == 0,
            TimeTickUnit.Minute => local.Minute == 0,
            _ => isMidnight,
        };

        string label;

        if (isMidnight)
        {
            label = local.ToString("ddd d", culture);
        }
        else
        {
            label = local.ToString(unit == TimeTickUnit.Second ? "T" : "t", culture);
        }

        ticks.Add(new TimeTick(moment, window.ToX(moment), label, isMajor));
    }

    private static string DateLabel(
        DateTimeOffset local,
        TimeTickUnit unit,
        bool isMajor,
        CultureInfo culture)
        => unit switch
        {
            TimeTickUnit.Day when !isMajor => local.ToString("ddd d", culture),
            TimeTickUnit.Day or TimeTickUnit.Week => local.ToString(ShortMonthDayPattern(culture), culture),
            TimeTickUnit.Month => local.ToString(isMajor ? "MMM yyyy" : "MMM", culture),
            _ => local.ToString("yyyy", culture),
        };

    /// <summary>
    /// The culture's month and day ("MMMM d", "d. MMMM") with the short month name.
    /// </summary>
    private static string ShortMonthDayPattern(CultureInfo culture)
        => culture.DateTimeFormat.MonthDayPattern.Replace("MMMM", "MMM", StringComparison.Ordinal);

    internal static string ElapsedLabel(
        long elapsedTicks,
        bool withHours,
        CultureInfo culture)
    {
        var sign = elapsedTicks < 0 ? culture.NumberFormat.NegativeSign : string.Empty;
        var elapsed = TimeSpan.FromTicks(System.Math.Abs(elapsedTicks));

        return withHours
            ? string.Create(CultureInfo.InvariantCulture, $"{sign}{(long)elapsed.TotalHours}:{elapsed.Minutes:00}:{elapsed.Seconds:00}")
            : string.Create(CultureInfo.InvariantCulture, $"{sign}{(long)elapsed.TotalMinutes}:{elapsed.Seconds:00}");
    }

    private static long CeilingTo(
        long value,
        long step)
        => CeilingDivide(value, step) * step;

    private static long CeilingDivide(
        long value,
        long divisor)
        => value >= 0
            ? (value / divisor) + (value % divisor == 0 ? 0 : 1)
            : -(-value / divisor);

    [StructLayout(LayoutKind.Auto)]
    private readonly record struct Window(
        DateTimeOffset Start,
        DateTimeOffset End,
        double Width)
    {
        public double Pixels(TimeSpan time)
            => Width * (time / (End - Start));

        public double ToX(DateTimeOffset moment)
            => Width * ((moment - Start) / (End - Start));
    }
}