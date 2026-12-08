#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataGrids;

/// <summary>
/// Splits a search text into the terms a row must contain.
/// </summary>
internal static class DataGridSearchTerms
{
    /// <summary>
    /// Returns the terms of a (trimmed) search text: the whole text for <see cref="DataGridSearchMode.Phrase"/>, the
    /// words for <see cref="DataGridSearchMode.AllWords"/>, where a quoted phrase is one word and a missing closing
    /// quote ends at the end of the text. Duplicates (ignoring case) are left out.
    /// </summary>
    public static IReadOnlyList<string> Split(
        string text,
        DataGridSearchMode mode)
    {
        ArgumentNullException.ThrowIfNull(text);

        if (text.Length == 0)
        {
            return [];
        }

        if (mode != DataGridSearchMode.AllWords)
        {
            return [text];
        }

        var terms = new List<string>();
        var current = new StringBuilder();
        var isQuoted = false;

        foreach (var c in text)
        {
            if (c == '"')
            {
                Add(terms, current);
                isQuoted = !isQuoted;
            }
            else if (char.IsWhiteSpace(c) && !isQuoted)
            {
                Add(terms, current);
            }
            else
            {
                current.Append(c);
            }
        }

        Add(terms, current);
        return terms;
    }

    private static void Add(
        List<string> terms,
        StringBuilder current)
    {
        var term = current.ToString().Trim();
        current.Clear();

        if (term.Length > 0 && !terms.Contains(term, StringComparer.OrdinalIgnoreCase))
        {
            terms.Add(term);
        }
    }
}