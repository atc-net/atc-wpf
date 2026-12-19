#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Works out the bars of a <see cref="Sparkline"/> from its values and size, snapped to device pixels.
/// </summary>
internal static class SparklineLayout
{
    /// <summary>
    /// Reads the values as numbers: any number type; <see langword="null"/>, NaN and anything else is a gap.
    /// </summary>
    public static double[] ReadNumbers(IEnumerable? values)
    {
        if (values is null)
        {
            return [];
        }

        var numbers = new List<double>();

        foreach (var value in values)
        {
            numbers.Add(ToNumber(value));
        }

        return numbers.ToArray();
    }

    public static double ToNumber(object? value)
        => value switch
        {
            double d => d,
            float f => f,
            int i => i,
            long l => l,
            decimal m => (double)m,
            short s => s,
            byte b => b,
            uint ui => ui,
            ulong ul => ul,
            ushort us => us,
            sbyte sb => sb,
            _ => double.NaN,
        };

    /// <summary>
    /// The bars for the numbers in a box of <paramref name="width"/> by <paramref name="height"/>.
    /// </summary>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The settings of the control, in one place.")]
    public static List<SparklineBar> Compute(
        IReadOnlyList<double> numbers,
        double width,
        double height,
        double pixelsPerDip,
        double minimum,
        double? maximum,
        ValueScale scale,
        double? highlightThreshold,
        double barSpacing,
        double minimumBarHeight)
    {
        var bars = new List<SparklineBar>();

        if (numbers.Count == 0 || !(width > 0) || !(height > 0))
        {
            return bars;
        }

        pixelsPerDip = pixelsPerDip > 0 ? pixelsPerDip : 1;
        var shown = ReduceToPixels(numbers, (int)System.Math.Floor(width * pixelsPerDip));
        var top = maximum ?? MaxOf(shown);

        if (double.IsNaN(top))
        {
            return bars;
        }

        var range = top - minimum;
        var slot = width / shown.Length;
        var pixel = 1 / pixelsPerDip;
        var spacing = System.Math.Max(0, barSpacing);
        var bottom = Snap(height, pixelsPerDip);
        var lowest = System.Math.Min(System.Math.Max(0, minimumBarHeight), height);

        for (var i = 0; i < shown.Length; i++)
        {
            var value = shown[i];

            // A gap, or a value at or below the minimum: no bar.
            if (double.IsNaN(value) || value <= minimum)
            {
                continue;
            }

            var fraction = range > 0 ? System.Math.Clamp((value - minimum) / range, 0, 1) : 1;

            if (scale == ValueScale.SquareRoot)
            {
                fraction = System.Math.Sqrt(fraction);
            }

            var barHeight = System.Math.Max(fraction * height, lowest);
            var left = Snap(i * slot, pixelsPerDip);
            var right = Snap(((i + 1) * slot) - spacing, pixelsPerDip);
            right = System.Math.Max(right, left + pixel);
            var barTop = System.Math.Min(Snap(bottom - barHeight, pixelsPerDip), bottom - pixel);

            bars.Add(new SparklineBar(
                new Rect(left, barTop, right - left, bottom - barTop),
                highlightThreshold is { } threshold && value >= threshold));
        }

        return bars;
    }

    /// <summary>
    /// More values than device pixels: one bar per pixel, the largest value of the ones it stands for.
    /// </summary>
    private static double[] ReduceToPixels(
        IReadOnlyList<double> numbers,
        int pixels)
    {
        if (pixels < 1 || numbers.Count <= pixels)
        {
            return pixels < 1 ? [MaxOf(numbers)] : numbers.ToArray();
        }

        var reduced = new double[pixels];

        for (var j = 0; j < pixels; j++)
        {
            var start = (int)((long)j * numbers.Count / pixels);
            var end = (int)((long)(j + 1) * numbers.Count / pixels);
            var max = double.NaN;

            for (var k = start; k < end; k++)
            {
                if (!double.IsNaN(numbers[k]) && (double.IsNaN(max) || numbers[k] > max))
                {
                    max = numbers[k];
                }
            }

            reduced[j] = max;
        }

        return reduced;
    }

    private static double MaxOf(IReadOnlyList<double> numbers)
    {
        var max = double.NaN;

        foreach (var number in numbers)
        {
            if (!double.IsNaN(number) && (double.IsNaN(max) || number > max))
            {
                max = number;
            }
        }

        return max;
    }

    private static double Snap(
        double value,
        double pixelsPerDip)
        => System.Math.Round(value * pixelsPerDip) / pixelsPerDip;
}