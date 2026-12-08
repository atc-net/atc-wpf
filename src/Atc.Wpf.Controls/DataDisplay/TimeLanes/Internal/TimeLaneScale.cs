#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// A time window laid over a width of pixels: times to x and back, as a time lane draws them.
/// </summary>
/// <param name="Start">The start of the window, at x 0.</param>
/// <param name="End">The end of the window, at x <paramref name="Width"/>.</param>
/// <param name="Width">The width in device-independent pixels.</param>
/// <param name="PixelsPerDip">The device pixels per device-independent pixel.</param>
[StructLayout(LayoutKind.Auto)]
internal readonly record struct TimeLaneScale(
    DateTimeOffset Start,
    DateTimeOffset End,
    double Width,
    double PixelsPerDip)
{
    private static readonly long FirstTicks = DateTimeOffset.MinValue.UtcTicks + TimeSpan.TicksPerDay;
    private static readonly long LastTicks = DateTimeOffset.MaxValue.UtcTicks - TimeSpan.TicksPerDay;

    /// <summary>
    /// Gets a value indicating whether the window or the width is empty.
    /// </summary>
    public bool IsEmpty => End <= Start || Width <= 0;

    /// <summary>
    /// Gets the x of a time; outside 0 to <see cref="Width"/> when the time is outside the window.
    /// </summary>
    /// <param name="time">The time.</param>
    /// <returns>The x.</returns>
    public double ToX(DateTimeOffset time)
        => IsEmpty ? 0 : (time.UtcTicks - Start.UtcTicks) / (double)(End - Start).Ticks * Width;

    /// <summary>
    /// Gets the time at an x.
    /// </summary>
    /// <param name="x">The x.</param>
    /// <returns>The time, in the offset of <see cref="Start"/>.</returns>
    public DateTimeOffset ToTime(double x)
    {
        if (IsEmpty || double.IsNaN(x))
        {
            return Start;
        }

        var ticks = Start.UtcTicks + (x / Width * (End - Start).Ticks);
        var utc = new DateTimeOffset((long)System.Math.Clamp(System.Math.Round(ticks), FirstTicks, LastTicks), TimeSpan.Zero);
        return utc.ToOffset(Start.Offset);
    }

    /// <summary>
    /// Gets the time a number of pixels stands for.
    /// </summary>
    /// <param name="pixels">The pixels.</param>
    /// <returns>The time.</returns>
    public TimeSpan ToSpan(double pixels)
        => IsEmpty ? TimeSpan.Zero : TimeSpan.FromTicks((long)(pixels / Width * (End - Start).Ticks));

    /// <summary>
    /// Gets the x extent a stretch is drawn at: at least <paramref name="minimumWidth"/> wide, centred on its middle
    /// when it is narrower.
    /// </summary>
    /// <param name="start">The start of the stretch.</param>
    /// <param name="end">The end of the stretch.</param>
    /// <param name="minimumWidth">The narrowest it is drawn, in pixels.</param>
    /// <returns>The left and right x.</returns>
    public (double Left, double Right) Extent(
        DateTimeOffset start,
        DateTimeOffset end,
        double minimumWidth)
    {
        var left = ToX(start);
        var right = ToX(end);

        if (right - left >= minimumWidth)
        {
            return (left, right);
        }

        var middle = (left + right) / 2;
        return (middle - (minimumWidth / 2), middle + (minimumWidth / 2));
    }

    /// <summary>
    /// Gets an x on the nearest device pixel edge.
    /// </summary>
    /// <param name="x">The x.</param>
    /// <returns>The snapped x.</returns>
    public double Snap(double x)
        => System.Math.Round(x * PixelsPerDip) / PixelsPerDip;
}