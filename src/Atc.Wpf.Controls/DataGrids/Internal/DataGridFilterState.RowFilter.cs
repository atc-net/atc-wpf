namespace Atc.Wpf.Controls.DataGrids.Internal;

/// <content>
/// Whether a row passes: the matchers of the column filters, and a DataTable's RowFilter built from them.
/// </content>
internal sealed partial class DataGridFilterState
{
    /// <summary>
    /// Returns whether the row item passes this grid's column filters and search (the view's owner ANDs the
    /// consumer's filter and the other grids' filters).
    /// </summary>
    public bool Passes(object item)
        => PassesOthers(item, consumer: null, matchers);

    /// <summary>
    /// Returns this grid's column filters and search as a row filter expression of a
    /// <see cref="System.Data.DataTable"/> source, or <see langword="null"/> when they let every row pass.
    /// </summary>
    public string? BuildRowFilter(System.Data.DataTable table)
    {
        var parts = new List<string?>(matchers.Count + 1);

        foreach (var matcher in matchers)
        {
            if (DataGridRowFilterBuilder.GetColumn(table, matcher.Accessor) is { } dataColumn)
            {
                parts.Add(DataGridRowFilterBuilder.BuildColumnExpression(dataColumn, matcher.MatchesValue));
            }
        }

        if (appliedSearchText.Length > 0)
        {
            parts.Add(BuildSearchRowFilter(table));
        }

        return DataGridRowFilterBuilder.And(parts);
    }

    private bool PassesOthers(
        object item,
        Predicate<object>? consumer,
        IReadOnlyList<DataGridColumnFilterMatcher> columnMatchers)
    {
        if (consumer is not null && !consumer(item))
        {
            return false;
        }

        for (var i = 0; i < columnMatchers.Count; i++)
        {
            if (!columnMatchers[i].Matches(item))
            {
                return false;
            }
        }

        return appliedSearchText.Length == 0 || MatchesSearch(item);
    }

    private void RebuildMatchers()
    {
        var culture = DataGridFilter.GetGridCulture(grid);
        var newMatchers = new List<DataGridColumnFilterMatcher>(filters.Count);
        var newSearch = new List<DataGridColumnValueAccessor>();

        foreach (var column in grid.Columns)
        {
            var accessor = (DataGridColumnValueAccessor?)null;

            if (filters.TryGetValue(DataGridFilter.ResolveColumnKey(column), out var filter) &&
                IsColumnSupported(column))
            {
                accessor = DataGridColumnValueAccessor.Create(column, culture);
                if (accessor is not null)
                {
                    newMatchers.Add(new DataGridColumnFilterMatcher(column, filter, accessor));
                }
            }

            if (appliedSearchText.Length > 0 &&
                column.Visibility == Visibility.Visible &&
                column is not DataGridCheckBoxColumn)
            {
                accessor ??= DataGridColumnValueAccessor.Create(column, culture);
                if (accessor is not null)
                {
                    newSearch.Add(accessor);
                }
            }
        }

        matchers = newMatchers;
        searchAccessors = newSearch;
    }
}