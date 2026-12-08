// ReSharper disable CheckNamespace
namespace Atc.Wpf.Controls;

/// <summary>
/// How a time lane draws several values that fall in one pixel column.
/// </summary>
public enum TimeValueAggregation
{
    /// <summary>The largest value, so a short peak never disappears when zoomed out.</summary>
    Maximum,

    /// <summary>The average of the measured values.</summary>
    Average,
}