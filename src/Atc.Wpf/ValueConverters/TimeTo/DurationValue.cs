// ReSharper disable CheckNamespace
namespace Atc.Wpf.ValueConverters;

/// <summary>
/// Reads a bound duration: a <see cref="TimeSpan"/>, or a number of seconds.
/// </summary>
internal static class DurationValue
{
    private static readonly double MaxSeconds = TimeSpan.MaxValue.TotalSeconds;

    public static bool TryGet(
        object? value,
        out TimeSpan duration)
    {
        if (value is TimeSpan span)
        {
            duration = span;
            return true;
        }

        var s = value switch
        {
            double number => number,
            float number => number,
            int number => number,
            long number => number,
            decimal number => (double)number,
            _ => double.NaN,
        };

        if (double.IsNaN(s) ||
            double.IsInfinity(s) ||
            System.Math.Abs(s) >= MaxSeconds)
        {
            duration = TimeSpan.Zero;
            return false;
        }

        duration = TimeSpan.FromSeconds(s);
        return true;
    }
}