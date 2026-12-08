namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Times as text for screen readers and tool tips: a moment or a window, on the clock of a time zone or as the time
/// elapsed since an origin.
/// </summary>
internal static class TimeText
{
    private const string Dash = " – ";

    /// <summary>
    /// A window such as "01-06-2026 06:00 – 18:00", "01-06-2026 22:00 – 02-06-2026 02:00" or "0:00 – 3:00".
    /// </summary>
    public static string Window(
        DateTimeOffset start,
        DateTimeOffset end,
        TimeZoneInfo zone,
        TimeRulerLabelMode mode,
        DateTimeOffset origin,
        CultureInfo culture)
    {
        if (mode == TimeRulerLabelMode.Elapsed)
        {
            var withHours = WithHours(start - origin) || WithHours(end - origin);
            return Elapsed(start - origin, withHours, culture) + Dash + Elapsed(end - origin, withHours, culture);
        }

        var localStart = TimeZoneInfo.ConvertTime(start, zone);
        var localEnd = TimeZoneInfo.ConvertTime(end, zone);

        return localStart.Date == localEnd.Date
            ? localStart.ToString("d", culture) + " " + localStart.ToString("t", culture) + Dash + localEnd.ToString("t", culture)
            : localStart.ToString("g", culture) + Dash + localEnd.ToString("g", culture);
    }

    /// <summary>
    /// A moment with its seconds: the date and time in the time zone, or the time elapsed since the origin.
    /// </summary>
    public static string Moment(
        DateTimeOffset at,
        TimeZoneInfo zone,
        TimeRulerLabelMode mode,
        DateTimeOffset origin,
        CultureInfo culture)
        => mode == TimeRulerLabelMode.Elapsed
            ? Elapsed(at - origin, WithHours(at - origin), culture)
            : TimeZoneInfo.ConvertTime(at, zone).ToString("G", culture);

    private static bool WithHours(TimeSpan elapsed)
        => elapsed.Duration() >= TimeSpan.FromHours(1);

    private static string Elapsed(
        TimeSpan elapsed,
        bool withHours,
        CultureInfo culture)
        => TimeTickGenerator.ElapsedLabel(elapsed.Ticks, withHours, culture);
}