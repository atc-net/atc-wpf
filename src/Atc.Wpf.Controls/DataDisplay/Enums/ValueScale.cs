// ReSharper disable CheckNamespace
namespace Atc.Wpf.Controls;

/// <summary>
/// How a value becomes the height of its bar, in a <see cref="DataDisplay.Sparkline"/> and the value strip of a time
/// lane.
/// </summary>
public enum ValueScale
{
    /// <summary>The height grows with the value.</summary>
    Linear,

    /// <summary>The height grows with the square root of the value, so a small value still shows.</summary>
    SquareRoot,
}