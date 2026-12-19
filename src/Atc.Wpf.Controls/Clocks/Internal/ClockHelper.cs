namespace Atc.Wpf.Controls.Clocks.Internal;

/// <summary>
/// Shared helpers for the clock controls.
/// </summary>
internal static class ClockHelper
{
    /// <summary>
    /// Wraps a time into a time of day (0:00:00 up to, but not including, 24:00:00).
    /// </summary>
    public static TimeSpan ToTimeOfDay(TimeSpan time)
    {
        var ticks = time.Ticks % TimeSpan.TicksPerDay;
        if (ticks < 0)
        {
            ticks += TimeSpan.TicksPerDay;
        }

        return TimeSpan.FromTicks(ticks);
    }

    /// <summary>
    /// Gets the time of day as a screen reader reads it, in the format culture: <c>HH:mm</c>, or <c>h:mm tt</c>
    /// for 12-hour time, with the seconds when they are shown.
    /// </summary>
    /// <param name="time">The time (wrapped into a time of day).</param>
    /// <param name="twelveHour">Whether 12-hour time with the AM/PM designator is read.</param>
    /// <param name="seconds">Whether the seconds are read.</param>
    /// <returns>The text.</returns>
    public static string ToSpokenTime(
        TimeSpan time,
        bool twelveHour,
        bool seconds)
    {
        var pattern = (twelveHour ? "h:mm" : "HH:mm") +
                      (seconds ? ":ss" : string.Empty) +
                      (twelveHour ? " tt" : string.Empty);

        return DateTime.MinValue
            .Add(ToTimeOfDay(time))
            .ToString(pattern, CultureManager.FormatCulture);
    }

    /// <summary>
    /// Gets the AM or PM designator of the format culture, or the invariant one when the culture has none.
    /// </summary>
    /// <param name="isAm">Whether the time is before noon.</param>
    /// <returns>The designator.</returns>
    public static string Designator(bool isAm)
    {
        var format = CultureManager.FormatCulture.DateTimeFormat;
        var invariant = CultureInfo.InvariantCulture.DateTimeFormat;
        var designator = isAm ? format.AMDesignator : format.PMDesignator;

        return string.IsNullOrWhiteSpace(designator)
            ? (isAm ? invariant.AMDesignator : invariant.PMDesignator)
            : designator;
    }

    /// <summary>
    /// Gets the hex text (#AARRGGBB) of a solid colour brush, or <see langword="null"/> for any other brush.
    /// </summary>
    public static string? ToHex(Brush? brush)
        => brush is SolidColorBrush solidColorBrush
            ? solidColorBrush.Color.ToString(CultureInfo.InvariantCulture)
            : null;

    /// <summary>
    /// Sets a brush property from a hex colour. An empty value restores the theme brush
    /// (or clears the property when there is no theme brush).
    /// </summary>
    public static void SetBrushFromHex(
        FrameworkElement element,
        DependencyProperty property,
        string? hexValue,
        string? themeResourceKey)
    {
        if (string.IsNullOrWhiteSpace(hexValue))
        {
            if (themeResourceKey is null)
            {
                element.ClearValue(property);
            }
            else
            {
                element.SetResourceReference(property, themeResourceKey);
            }

            return;
        }

        element.SetValue(property, SolidColorBrushHelper.GetBrushFromHex(hexValue));
    }
}