namespace Atc.Wpf.Forms.Abstractions;

/// <summary>
/// Represents a labeled input control for a decimal width and height with a unit.
/// </summary>
public interface ILabelDecimalSizeBox : ILabelDecimalNumberControl
{
    /// <summary>
    /// Gets or sets the text shown before the width value.
    /// </summary>
    string PrefixTextWidth { get; set; }

    /// <summary>
    /// Gets or sets the text shown before the height value.
    /// </summary>
    string PrefixTextHeight { get; set; }

    /// <summary>
    /// Gets or sets the text shown after both values, for example a unit.
    /// </summary>
    string SuffixText { get; set; }

    /// <summary>
    /// Gets or sets the text shown between the width and the height.
    /// </summary>
    string Separator { get; set; }

    /// <summary>
    /// Gets or sets the width value.
    /// </summary>
    decimal ValueWidth { get; set; }

    /// <summary>
    /// Gets or sets the height value.
    /// </summary>
    decimal ValueHeight { get; set; }
}