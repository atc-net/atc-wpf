namespace Atc.Wpf.Controls.Zoom.Internal;

/// <summary>
/// The ticks of a <see cref="ZoomRuler"/> in a unit of length: a labelled major step of a round value of the unit and
/// the number of minor ticks per major step.
/// </summary>
/// <param name="Unit">The unit the labels are in.</param>
/// <param name="MajorStep">The distance between two labelled ticks, in <paramref name="Unit"/>.</param>
/// <param name="MajorEvery">The number of minor steps in a major step (1: no minor ticks).</param>
/// <param name="Decimals">The decimals the labels need at most.</param>
[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Auto)]
internal readonly record struct ZoomRulerStep(
    LengthUnitType Unit,
    double MajorStep,
    int MajorEvery,
    int Decimals)
{
    /// <summary>Gets the distance between two ticks, in <see cref="Unit"/>.</summary>
    public double MinorStep => MajorStep / MajorEvery;
}

/// <summary>
/// Chooses the ticks of a <see cref="ZoomRuler"/> that counts in a unit of length, and formats its labels.
/// </summary>
/// <remarks>
/// The labelled step is the smallest round value that leaves room for a label: 1, 2 or 5 times a power of ten in a
/// metric unit; halves, quarters, eighths ... of an inch, 1, 2 and 6 inches, and 1, 2 and 5 feet (and 10, 20, 50 ...)
/// in imperial. The step between it is the finest that still leaves a few pixels between two ticks.
/// </remarks>
internal static class ZoomRulerScale
{
    /// <summary>The smallest distance between two ticks, in screen units.</summary>
    internal const double MinimumMinorSpacing = 6;

    private const double MillimetersPerInch = 25.4;
    private const double MillimetersPerFoot = 304.8;

    private static readonly int[] Mantissas = [1, 2, 5];
    private static readonly int[] DecimalOneSubdivisions = [10, 5, 2];
    private static readonly int[] DecimalTwoSubdivisions = [10, 4, 2];
    private static readonly int[] DecimalFiveSubdivisions = [10, 5];
    private static readonly int[] InchFractionSubdivisions = [8, 4, 2];
    private static readonly int[] InchSubdivisions = [16, 8, 4, 2];
    private static readonly int[] SixInchSubdivisions = [12, 6, 2];
    private static readonly int[] FootSubdivisions = [12, 4, 2];
    private static readonly int[] TwoFeetSubdivisions = [24, 8, 4, 2];

    /// <summary>
    /// Chooses the ticks for a zoom.
    /// </summary>
    /// <param name="pixelsPerMillimeter">Screen units per millimetre at the current zoom.</param>
    /// <param name="unit">The unit of the labels, or <see langword="null"/> to pick one per zoom.</param>
    /// <param name="measurementSystem">The system to pick the unit from when <paramref name="unit"/> is not given.</param>
    /// <param name="minimumMajorSpacing">The room a label needs, in screen units.</param>
    /// <returns>The ticks, or <see langword="null"/> when the scale is not a positive number.</returns>
    public static ZoomRulerStep? Choose(
        double pixelsPerMillimeter,
        LengthUnitType? unit,
        MeasurementSystemType measurementSystem,
        double minimumMajorSpacing)
    {
        if (!(pixelsPerMillimeter > 0) || double.IsInfinity(pixelsPerMillimeter))
        {
            return null;
        }

        var requiredMillimeters = System.Math.Max(minimumMajorSpacing, 1) / pixelsPerMillimeter;

        Candidate? chosen = null;

        foreach (var candidate in GetCandidates(unit, measurementSystem, requiredMillimeters))
        {
            chosen = candidate;

            if (candidate.MajorMillimeters >= requiredMillimeters * (1 - 1e-9))
            {
                break;
            }
        }

        if (chosen is not { } major)
        {
            return null;
        }

        var majorEvery = 1;

        foreach (var subdivisions in major.Subdivisions)
        {
            if (major.MajorMillimeters / subdivisions * pixelsPerMillimeter >= MinimumMinorSpacing)
            {
                majorEvery = subdivisions;
                break;
            }
        }

        return new ZoomRulerStep(major.Unit, major.MajorStep, majorEvery, major.Decimals);
    }

    /// <summary>
    /// Formats a ruler value: rounded to <paramref name="decimals"/> without trailing zeros, in the culture, and with
    /// the unit symbol when asked for (<c>2.5 m</c>, <c>2,5 m</c> in Danish).
    /// </summary>
    /// <param name="value">The value, in <paramref name="unit"/>.</param>
    /// <param name="decimals">The decimals to show at most.</param>
    /// <param name="unit">The unit of the value.</param>
    /// <param name="showUnit">Whether to add the unit symbol.</param>
    /// <param name="culture">The culture for the decimal separator and the minus sign.</param>
    /// <returns>The label text.</returns>
    public static string FormatValue(
        double value,
        int decimals,
        LengthUnitType unit,
        bool showUnit,
        CultureInfo culture)
    {
        decimals = System.Math.Clamp(decimals, 0, 15);
        var rounded = System.Math.Round(value, decimals, MidpointRounding.AwayFromZero);

        // A value that rounds to zero shows as 0, not -0.
        if (System.Math.Abs(rounded) < 1e-12)
        {
            rounded = 0;
        }

        var format = decimals == 0
            ? "0"
            : "0." + new string('#', decimals);
        var text = rounded.ToString(format, culture);

        return showUnit
            ? text + " " + LengthUnitTypeHelper.GetSymbol(unit)
            : text;
    }

    private static IEnumerable<Candidate> GetCandidates(
        LengthUnitType? unit,
        MeasurementSystemType measurementSystem,
        double requiredMillimeters)
        => unit switch
        {
            LengthUnitType.Inch => GetInchCandidates(requiredMillimeters),
            { } fixedUnit => GetDecimalCandidates(fixedUnit, requiredMillimeters),
            null when measurementSystem == MeasurementSystemType.Imperial => GetImperialCandidates(requiredMillimeters),
            _ => GetMetricCandidates(requiredMillimeters),
        };

    /// <summary>
    /// 1, 2 and 5 times a power of ten of a fixed unit, from just below the required size.
    /// </summary>
    private static IEnumerable<Candidate> GetDecimalCandidates(
        LengthUnitType unit,
        double requiredMillimeters)
    {
        var millimetersPerUnit = LengthUnitTypeHelper.ToMillimeters(1, unit);
        var exponent = StartExponent(requiredMillimeters / millimetersPerUnit);

        for (var i = 0; i < 40; i++, exponent++)
        {
            foreach (var mantissa in Mantissas)
            {
                var step = mantissa * System.Math.Pow(10, exponent);
                yield return new Candidate(
                    unit,
                    step,
                    step * millimetersPerUnit,
                    System.Math.Max(0, -exponent),
                    GetDecimalSubdivisions(mantissa));
            }
        }
    }

    /// <summary>
    /// In millimetres while the step is below a metre, then in metres, then in kilometres.
    /// </summary>
    private static IEnumerable<Candidate> GetMetricCandidates(
        double requiredMillimeters)
    {
        var exponent = StartExponent(requiredMillimeters);

        for (var i = 0; i < 40; i++, exponent++)
        {
            foreach (var mantissa in Mantissas)
            {
                var millimeters = mantissa * System.Math.Pow(10, exponent);
                var (unit, shift) = millimeters switch
                {
                    < 1_000 => (LengthUnitType.Millimeter, 0),
                    < 1_000_000 => (LengthUnitType.Meter, 3),
                    _ => (LengthUnitType.Kilometer, 6),
                };

                yield return new Candidate(
                    unit,
                    mantissa * System.Math.Pow(10, exponent - shift),
                    millimeters,
                    System.Math.Max(0, shift - exponent),
                    GetDecimalSubdivisions(mantissa));
            }
        }
    }

    /// <summary>
    /// Fractions of an inch, then 1, 2 and 6 inches, then feet: 1, 2 and 5, and 1, 2 and 5 times a power of ten.
    /// </summary>
    private static IEnumerable<Candidate> GetImperialCandidates(
        double requiredMillimeters)
    {
        foreach (var candidate in GetInchFractionCandidates())
        {
            yield return candidate;
        }

        yield return Inches(1, InchSubdivisions);
        yield return Inches(2, InchSubdivisions);
        yield return Inches(6, SixInchSubdivisions);
        yield return Feet(1, FootSubdivisions);
        yield return Feet(2, TwoFeetSubdivisions);
        yield return Feet(5, DecimalFiveSubdivisions);

        if (requiredMillimeters <= 5 * MillimetersPerFoot)
        {
            yield break;
        }

        for (var exponent = 1; exponent < 15; exponent++)
        {
            foreach (var mantissa in Mantissas)
            {
                yield return Feet(mantissa * System.Math.Pow(10, exponent), GetDecimalSubdivisions(mantissa));
            }
        }
    }

    /// <summary>
    /// A ruler fixed to inches: fractions, 1 and 2 inches, then 5, 10, 20, 50 ... inches.
    /// </summary>
    private static IEnumerable<Candidate> GetInchCandidates(
        double requiredMillimeters)
    {
        foreach (var candidate in GetInchFractionCandidates())
        {
            yield return candidate;
        }

        yield return Inches(1, InchSubdivisions);
        yield return Inches(2, InchSubdivisions);
        yield return Inches(5, DecimalFiveSubdivisions);

        if (requiredMillimeters <= 5 * MillimetersPerInch)
        {
            yield break;
        }

        for (var exponent = 1; exponent < 15; exponent++)
        {
            foreach (var mantissa in Mantissas)
            {
                yield return Inches(mantissa * System.Math.Pow(10, exponent), GetDecimalSubdivisions(mantissa));
            }
        }
    }

    /// <summary>
    /// 1/64, 1/32, 1/16, 1/8, 1/4 and 1/2 inch.
    /// </summary>
    private static IEnumerable<Candidate> GetInchFractionCandidates()
    {
        for (var power = 6; power >= 1; power--)
        {
            var inches = 1.0 / (1 << power);
            yield return new Candidate(
                LengthUnitType.Inch,
                inches,
                inches * MillimetersPerInch,
                power,
                InchFractionSubdivisions);
        }
    }

    private static Candidate Inches(
        double inches,
        int[] subdivisions)
        => new(
            LengthUnitType.Inch,
            inches,
            inches * MillimetersPerInch,
            Decimals: 0,
            subdivisions);

    private static Candidate Feet(
        double feet,
        int[] subdivisions)
        => new(
            LengthUnitType.Foot,
            feet,
            feet * MillimetersPerFoot,
            Decimals: 0,
            subdivisions);

    private static int[] GetDecimalSubdivisions(int mantissa)
        => mantissa switch
        {
            1 => DecimalOneSubdivisions,
            2 => DecimalTwoSubdivisions,
            _ => DecimalFiveSubdivisions,
        };

    /// <summary>
    /// One power of ten below the required size, so the first candidates are too small and the right one is found.
    /// </summary>
    private static int StartExponent(double required)
        => (int)System.Math.Clamp(System.Math.Floor(System.Math.Log10(required)) - 1, -15, 15);

    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Auto)]
    private readonly record struct Candidate(
        LengthUnitType Unit,
        double MajorStep,
        double MajorMillimeters,
        int Decimals,
        int[] Subdivisions);
}