namespace Atc.Wpf.Helpers;

/// <summary>
/// Writes a duration as a media player shows it (<c>1:05</c>, <c>1:02:03</c>) or as a short text in the user's
/// language (<c>45 min</c>, <c>2 h 5 min</c>, <c>3 d 4 h</c>).
/// </summary>
public static class DurationFormatter
{
    private const int SecondsPerMinute = 60;
    private const int MinutesPerHour = 60;
    private const int HoursPerDay = 24;

    /// <summary>
    /// Writes a duration as a media player's clock: <c>m:ss</c> under an hour (<c>0:59</c>, <c>12:05</c>) and
    /// <c>h:mm:ss</c> from an hour (<c>1:02:03</c>, <c>25:00:00</c>). Parts of a second are cut off, as a player does,
    /// and a negative duration starts with <c>-</c>.
    /// </summary>
    /// <param name="value">The duration.</param>
    /// <returns>The clock text.</returns>
    public static string ToClock(TimeSpan value)
    {
        var negative = value < TimeSpan.Zero;
        var totalSeconds = (long)System.Math.Abs(value.TotalSeconds);
        var hours = totalSeconds / (SecondsPerMinute * MinutesPerHour);
        var minutes = (totalSeconds / SecondsPerMinute) % MinutesPerHour;
        var seconds = totalSeconds % SecondsPerMinute;

        var text = hours > 0
            ? string.Format(CultureInfo.InvariantCulture, "{0}:{1:00}:{2:00}", hours, minutes, seconds)
            : string.Format(CultureInfo.InvariantCulture, "{0}:{1:00}", minutes, seconds);

        return negative && totalSeconds > 0
            ? "-" + text
            : text;
    }

    /// <summary>
    /// Writes a duration as a short text with its two largest units: <c>45 s</c>, <c>45 min</c>,
    /// <c>2 h 5 min</c>, <c>3 d 4 h</c>, with the unit names of the culture (<c>2 t 5 min</c> in Danish).
    /// </summary>
    /// <remarks>
    /// The smallest unit shown is rounded (59.6 seconds is <c>1 min</c>, 59 minutes 40 seconds is <c>1 h</c>), a unit
    /// that is 0 after the largest is left out (<c>2 h</c>), and a negative duration starts with <c>-</c>.
    /// </remarks>
    /// <param name="value">The duration.</param>
    /// <param name="culture">The language of the unit names; <see cref="Translation.CultureManager.UiCulture"/> when null.</param>
    /// <returns>The short text.</returns>
    public static string ToShortText(
        TimeSpan value,
        CultureInfo? culture = null)
    {
        culture ??= Translation.CultureManager.UiCulture;

        var negative = value < TimeSpan.Zero;
        var duration = value.Duration();
        string text;

        var totalSeconds = (long)System.Math.Round(duration.TotalSeconds, MidpointRounding.AwayFromZero);
        if (totalSeconds < SecondsPerMinute)
        {
            text = Unit("DurationSeconds1", totalSeconds, culture);
        }
        else
        {
            var totalMinutes = (long)System.Math.Round(duration.TotalMinutes, MidpointRounding.AwayFromZero);
            if (totalMinutes < MinutesPerHour)
            {
                text = Unit("DurationMinutes1", totalMinutes, culture);
            }
            else if (totalMinutes < MinutesPerHour * HoursPerDay)
            {
                text = Join(
                    Unit("DurationHours1", totalMinutes / MinutesPerHour, culture),
                    totalMinutes % MinutesPerHour,
                    "DurationMinutes1",
                    culture);
            }
            else
            {
                var totalHours = (long)System.Math.Round(duration.TotalHours, MidpointRounding.AwayFromZero);
                text = Join(
                    Unit("DurationDays1", totalHours / HoursPerDay, culture),
                    totalHours % HoursPerDay,
                    "DurationHours1",
                    culture);
            }
        }

        return negative && totalSeconds > 0
            ? "-" + text
            : text;
    }

    private static string Join(
        string largest,
        long next,
        string nextKey,
        CultureInfo culture)
        => next == 0
            ? largest
            : largest + " " + Unit(nextKey, next, culture);

    private static string Unit(
        string key,
        long value,
        CultureInfo culture)
        => string.Format(
            culture,
            Atc.Wpf.Resources.Miscellaneous.ResourceManager.GetString(key, culture) ?? "{0}",
            value);
}