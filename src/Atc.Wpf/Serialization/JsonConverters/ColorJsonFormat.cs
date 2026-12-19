namespace Atc.Wpf.Serialization.JsonConverters;

/// <summary>
/// How a color is written as JSON text.
/// </summary>
internal enum ColorJsonFormat
{
    /// <summary>The name of a known color, or the hex value of a color without a name.</summary>
    Name,

    /// <summary>The hex value (for example <c>#FFFF0000</c>).</summary>
    Hex,
}