namespace Atc.Wpf.Controls.DataGrids;

/// <summary>
/// How the search of a <see cref="DataGrid"/> (<c>DataGridFilter.SearchText</c>) decides which rows pass.
/// </summary>
public enum DataGridSearchMode
{
    /// <summary>
    /// The row passes when the whole search text is found in one of its visible columns (the default).
    /// </summary>
    Phrase,

    /// <summary>
    /// The row passes when every word of the search text is found in one of its visible columns; the words can be in
    /// different columns ("garden offline" finds the camera named Garden that is offline). A quoted phrase
    /// (<c>"front door"</c>) counts as one word.
    /// </summary>
    AllWords,
}