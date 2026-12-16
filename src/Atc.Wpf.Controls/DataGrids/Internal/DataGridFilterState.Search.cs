namespace Atc.Wpf.Controls.DataGrids.Internal;

/// <content>
/// The search: a debounced text that a row matches as a phrase or with every word in some column.
/// </content>
internal sealed partial class DataGridFilterState
{
    /// <summary>
    /// Gets a value indicating whether a search is pending (debounced).
    /// </summary>
    public bool IsSearchPending => searchTimer is { IsEnabled: true };

    /// <summary>
    /// Takes a new search text: applies it after the grid's search delay (or at once for a zero delay).
    /// </summary>
    public void OnSearchTextChanged()
    {
        var delay = DataGridFilter.GetSearchDelay(grid);
        if (delay <= TimeSpan.Zero)
        {
            ApplySearchNow();
            return;
        }

        searchTimer ??= CreateSearchTimer();
        searchTimer.Stop();
        searchTimer.Interval = delay;
        searchTimer.Start();
    }

    /// <summary>
    /// Applies a pending (debounced) search now.
    /// </summary>
    public void ApplySearchNow()
    {
        searchTimer?.Stop();
        var text = (DataGridFilter.GetSearchText(grid) ?? string.Empty).Trim();
        var mode = DataGridFilter.GetSearchMode(grid);
        if (string.Equals(text, appliedSearchText, StringComparison.Ordinal) &&
            mode == appliedSearchMode)
        {
            return;
        }

        appliedSearchText = text;
        appliedSearchMode = mode;
        appliedSearchTerms = DataGridSearchTerms.Split(text, mode);

        // A search typed elsewhere (or a debounce tick) does not commit a half-typed row: it waits for the edit.
        Apply(commitEdit: false);
    }

    /// <summary>
    /// Re-applies the search after a column was shown or hidden (the search covers the visible columns; the column
    /// filters do not depend on visibility, so without a search nothing is refreshed).
    /// </summary>
    public void ReapplySearch()
    {
        if (appliedSearchText.Length > 0)
        {
            Apply();
        }
    }

    /// <summary>
    /// Returns the row filter of the search: every term must be found in some column.
    /// </summary>
    private string? BuildSearchRowFilter(System.Data.DataTable table)
    {
        var parts = new List<string?>(appliedSearchTerms.Count);

        foreach (var term in appliedSearchTerms)
        {
            var part = BuildSearchTermRowFilter(table, term);
            if (string.Equals(part, DataGridRowFilterBuilder.None, StringComparison.Ordinal))
            {
                return DataGridRowFilterBuilder.None;
            }

            parts.Add(part);
        }

        return DataGridRowFilterBuilder.And(parts);
    }

    private string? BuildSearchTermRowFilter(
        System.Data.DataTable table,
        string term)
    {
        var alternatives = new List<string>();

        foreach (var accessor in searchAccessors)
        {
            if (DataGridRowFilterBuilder.GetColumn(table, accessor) is not { } dataColumn)
            {
                continue;
            }

            var expression = DataGridRowFilterBuilder.BuildColumnExpression(
                dataColumn,
                value => accessor.Format(value).Contains(term, StringComparison.OrdinalIgnoreCase));
            if (expression is null)
            {
                // Every row has a match in this column.
                return null;
            }

            if (!string.Equals(expression, DataGridRowFilterBuilder.None, StringComparison.Ordinal))
            {
                alternatives.Add(expression);
            }
        }

        return alternatives.Count == 0
            ? DataGridRowFilterBuilder.None
            : string.Join(" OR ", alternatives.Select(x => $"({x})"));
    }

    private bool MatchesSearch(object item)
    {
        var terms = appliedSearchTerms;
        if (terms.Count == 1)
        {
            foreach (var accessor in searchAccessors)
            {
                if (accessor.GetText(item).Contains(terms[0], StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        // Several words: each cell text is read once and reused for the next words.
        if (searchTextBuffer.Length != searchAccessors.Count)
        {
            searchTextBuffer = new string?[searchAccessors.Count];
        }
        else
        {
            Array.Clear(searchTextBuffer);
        }

        foreach (var term in terms)
        {
            if (!ContainsInSomeColumn(item, term))
            {
                return false;
            }
        }

        return true;
    }

    private bool ContainsInSomeColumn(
        object item,
        string term)
    {
        for (var i = 0; i < searchAccessors.Count; i++)
        {
            var text = searchTextBuffer[i] ??= searchAccessors[i].GetText(item);
            if (text.Contains(term, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private DispatcherTimer CreateSearchTimer()
    {
        var timer = new DispatcherTimer(DispatcherPriority.Background, grid.Dispatcher);
        timer.Tick += (_, _) => ApplySearchNow();
        return timer;
    }
}