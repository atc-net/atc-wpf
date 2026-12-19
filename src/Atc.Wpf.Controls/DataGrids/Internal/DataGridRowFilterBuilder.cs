namespace Atc.Wpf.Controls.DataGrids.Internal;

/// <summary>
/// Translates <see cref="DataGridFilter"/> filters into a <see cref="System.Data.DataView.RowFilter"/> expression, for grids on a
/// <see cref="System.Data.DataTable"/> (a <see cref="BindingListCollectionView"/>, which cannot filter with a predicate).
/// </summary>
/// <remarks>
/// A filter of one column depends on that column's value only, so it is translated exactly by testing each distinct
/// value of the column in the table and listing the ones that pass (or, when shorter, the ones that do not).
/// Values that appear in the table later are matched by that list until the filters are applied again. A long list
/// is written as a tree of comparisons with short lists at its leaves (see <see cref="BuildMembership"/>).
/// </remarks>
internal static class DataGridRowFilterBuilder
{
    /// <summary>
    /// The expression that no row passes.
    /// </summary>
    public const string None = "1 = 0";

    /// <summary>
    /// The most values a list in the expression holds; a longer list is written as a tree of comparisons.
    /// </summary>
    public const int MaxListLength = 32;

    /// <summary>
    /// Returns the data view a collection view filters through <see cref="BindingListCollectionView.CustomFilter"/>,
    /// or <see langword="null"/> when the view is not a custom-filterable view of a <see cref="System.Data.DataView"/>.
    /// </summary>
    public static System.Data.DataView? GetDataView(ICollectionView? view)
        => view is BindingListCollectionView { CanCustomFilter: true, SourceCollection: System.Data.DataView { Table: not null } dataView }
            ? dataView
            : null;

    /// <summary>
    /// Returns the column of the table that an accessor reads, when its values can be written in an expression.
    /// </summary>
    public static System.Data.DataColumn? GetColumn(
        System.Data.DataTable table,
        DataGridColumnValueAccessor accessor)
        => accessor.SinglePropertyName is { } name &&
           table.Columns.Contains(name) &&
           table.Columns[name] is { } column &&
           IsSupportedType(column.DataType)
            ? column
            : null;

    /// <summary>
    /// Builds the expression of the rows whose value in <paramref name="column"/> passes <paramref name="passes"/>,
    /// or returns <see langword="null"/> when every row passes.
    /// </summary>
    public static string? BuildColumnExpression(
        System.Data.DataColumn column,
        Func<object?, bool> passes,
        int maxListLength = MaxListLength)
    {
        ArgumentNullException.ThrowIfNull(column);
        ArgumentNullException.ThrowIfNull(passes);

        var passing = new List<object>();
        var failing = new List<object>();
        var seen = new HashSet<object>();
        var nullPasses = passes(null);

        foreach (System.Data.DataRow row in column.Table!.Rows)
        {
            if (row.RowState is System.Data.DataRowState.Deleted or System.Data.DataRowState.Detached)
            {
                continue;
            }

            var value = row[column];
            if (value == DBNull.Value || !seen.Add(value))
            {
                continue;
            }

            (passes(value) ? passing : failing).Add(value);
        }

        MoveTextTheTableTreatsAsEqual(column, passing, failing);

        var name = QuoteName(column.ColumnName);

        if (failing.Count == 0)
        {
            return nullPasses ? null : $"{name} IS NOT NULL";
        }

        if (passing.Count == 0)
        {
            return nullPasses ? $"{name} IS NULL" : None;
        }

        if (passing.Count <= failing.Count)
        {
            var list = BuildMembership(column, name, "IN", passing, maxListLength);
            return nullPasses ? $"({name} IS NULL OR {list})" : list;
        }

        var notList = BuildMembership(column, name, "NOT IN", failing, maxListLength);
        return nullPasses
            ? $"({name} IS NULL OR {notList})"
            : $"({name} IS NOT NULL AND {notList})";
    }

    /// <summary>
    /// Combines expressions with AND, leaving out the empty ones; <see langword="null"/> when none is left.
    /// </summary>
    public static string? And(IEnumerable<string?> expressions)
    {
        var parts = expressions
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();
        return parts.Count switch
        {
            0 => null,
            1 => parts[0],
            _ => string.Join(" AND ", parts.Select(x => $"({x})")),
        };
    }

    /// <summary>
    /// Writes whether a value is (<c>IN</c>) or is not (<c>NOT IN</c>) one of <paramref name="values"/>. A data view
    /// compares a row with a list one value at a time, so a list longer than <paramref name="maxListLength"/> is
    /// written as a tree, <c>IIF(name &lt; pivot, left, right)</c>, with lists of at most that length at its leaves.
    /// The values are sorted the way the table compares them, so a value goes to the leaf that lists a value equal to
    /// it, if any: the tree passes the rows the flat list passes, also rows added to the table later.
    /// </summary>
    private static string BuildMembership(
        System.Data.DataColumn column,
        string name,
        string listOperator,
        List<object> values,
        int maxListLength)
    {
        if (values.Count <= maxListLength)
        {
            return $"{name} {listOperator} ({FormatList(values)})";
        }

        var sorted = SortAsTheTableCompares(column, values);
        var builder = new StringBuilder(values.Count * 16);
        AppendTree(builder, name, listOperator, sorted, 0, sorted.Count, System.Math.Max(1, maxListLength));
        return builder.ToString();
    }

    private static void AppendTree(
        StringBuilder builder,
        string name,
        string listOperator,
        List<object> sorted,
        int start,
        int end,
        int maxListLength)
    {
        if (end - start <= maxListLength)
        {
            builder.Append(name).Append(' ').Append(listOperator).Append(" (");

            for (var i = start; i < end; i++)
            {
                if (i > start)
                {
                    builder.Append(", ");
                }

                builder.Append(FormatLiteral(sorted[i]));
            }

            builder.Append(')');
            return;
        }

        // Every value before the middle one sorts at or before it, and every value from it on at or after it: a value
        // less than it can only equal one on the left, and any other value one on the right (the middle one included).
        var middle = start + ((end - start) / 2);
        builder.Append("IIF(").Append(name).Append(" < ").Append(FormatLiteral(sorted[middle])).Append(", ");
        AppendTree(builder, name, listOperator, sorted, start, middle, maxListLength);
        builder.Append(", ");
        AppendTree(builder, name, listOperator, sorted, middle, end, maxListLength);
        builder.Append(')');
    }

    /// <summary>
    /// Sorts the values with the table's own comparison (its locale, case sensitivity and the trailing spaces it
    /// leaves out), which the row filter's <c>&lt;</c> uses too: through a sorted data view of a table like it.
    /// </summary>
    private static List<object> SortAsTheTableCompares(
        System.Data.DataColumn column,
        List<object> values)
    {
        var table = column.Table!;
        using var sortTable = new System.Data.DataTable
        {
            Locale = table.Locale,
            CaseSensitive = table.CaseSensitive,
        };

        sortTable.Columns.Add("Value", column.DataType);
        sortTable.BeginLoadData();

        foreach (var value in values)
        {
            sortTable.Rows.Add(value);
        }

        sortTable.EndLoadData();

        using var view = new System.Data.DataView(sortTable, RowFilter: null, Sort: "Value", System.Data.DataViewRowState.CurrentRows);
        var sorted = new List<object>(values.Count);

        foreach (System.Data.DataRowView row in view)
        {
            sorted.Add(row[0]);
        }

        return sorted;
    }

    /// <summary>
    /// A table that is not <see cref="System.Data.DataTable.CaseSensitive"/> compares text ignoring case, so a list cannot keep
    /// "Alice" and drop "alice": such a failing text passes with the passing one.
    /// </summary>
    private static void MoveTextTheTableTreatsAsEqual(
        System.Data.DataColumn column,
        List<object> passing,
        List<object> failing)
    {
        var table = column.Table!;
        if (column.DataType != typeof(string) || table.CaseSensitive || passing.Count == 0 || failing.Count == 0)
        {
            return;
        }

        var comparer = table.Locale.CompareInfo.GetStringComparer(
            CompareOptions.IgnoreCase | CompareOptions.IgnoreKanaType | CompareOptions.IgnoreWidth);
        var passingTexts = new HashSet<string>(passing.Cast<string>(), comparer);
        var equal = failing.FindAll(x => passingTexts.Contains((string)x));
        failing.RemoveAll(equal.Contains);
        passing.AddRange(equal);
    }

    private static bool IsSupportedType(Type type)
        => type == typeof(string) ||
           type == typeof(char) ||
           type == typeof(bool) ||
           type == typeof(DateTime) ||
           type == typeof(Guid) ||
           type == typeof(decimal) ||
           type == typeof(double) ||
           type == typeof(float) ||
           type == typeof(byte) ||
           type == typeof(sbyte) ||
           type == typeof(short) ||
           type == typeof(ushort) ||
           type == typeof(int) ||
           type == typeof(uint) ||
           type == typeof(long) ||
           type == typeof(ulong);

    private static string FormatList(List<object> values)
        => string.Join(", ", values.Select(FormatLiteral));

    private static string FormatLiteral(object value)
        => value switch
        {
            string text => Quote(text),
            char c => $"CONVERT({Quote(c.ToString())}, 'System.Char')",
            bool b => b ? "true" : "false",
            DateTime date => "#" + date.ToString("yyyy-MM-ddTHH:mm:ss.fffffff", CultureInfo.InvariantCulture) + "#",
            Guid guid => $"CONVERT({Quote(guid.ToString("D"))}, 'System.Guid')",
            double d => FormatFloating(d),
            float f => FormatFloating(f),
            IFormattable formattable => formattable.ToString(format: null, CultureInfo.InvariantCulture),
            _ => Quote(value.ToString() ?? string.Empty),
        };

    private static string FormatFloating(double value)
        => $"CONVERT({Quote(value.ToString("R", CultureInfo.InvariantCulture))}, 'System.Double')";

    private static string Quote(string text)
        => "'" + text.Replace("'", "''", StringComparison.Ordinal) + "'";

    private static string QuoteName(string name)
        => "[" + name
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("]", "\\]", StringComparison.Ordinal) + "]";
}