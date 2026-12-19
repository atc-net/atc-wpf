namespace Atc.Wpf.Controls.DataGrids;

/// <summary>
/// How the text of a <see cref="DataGridColumnFilterKind.Text"/> filter is compared with the formatted cell text.
/// All comparisons ignore case.
/// </summary>
public enum DataGridTextFilterOperator
{
    /// <summary>
    /// The cell text contains the filter text.
    /// </summary>
    Contains,

    /// <summary>
    /// The cell text equals the filter text.
    /// </summary>
    IsEqualTo,

    /// <summary>
    /// The cell text starts with the filter text.
    /// </summary>
    StartsWith,

    /// <summary>
    /// The cell text doesn't contain the filter text.
    /// </summary>
    DoesNotContain,

    /// <summary>
    /// The cell text doesn't equal the filter text.
    /// </summary>
    IsNotEqualTo,

    /// <summary>
    /// The cell text ends with the filter text.
    /// </summary>
    EndsWith,

    /// <summary>
    /// The cell is empty or only white space; the filter text is not used.
    /// </summary>
    IsEmpty,

    /// <summary>
    /// The cell has text other than white space; the filter text is not used.
    /// </summary>
    IsNotEmpty,
}