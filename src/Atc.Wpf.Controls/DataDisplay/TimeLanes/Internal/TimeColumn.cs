#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// One pixel column of a time lane's value strip: the value drawn there, and whether it has measured or unmeasured
/// values.
/// </summary>
internal struct TimeColumn
{
    /// <summary>The largest or the average measured value.</summary>
    public double Value;

    /// <summary>Whether a measured value falls in the column.</summary>
    public bool HasValue;

    /// <summary>Whether an unmeasured value falls in the column.</summary>
    public bool HasMissing;

    /// <summary>How many measured values fall in the column, for the average.</summary>
    public int Count;
}