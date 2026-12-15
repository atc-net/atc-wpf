namespace Atc.Wpf.Controls.Tests.DataGrids;

/// <summary>
/// A column filter on a <see cref="DataTable"/> lists the values that pass (or the ones that fail) in a row filter. A
/// <see cref="DataView"/> compares a row with such a list one value at a time, so a long list is written as a tree of
/// comparisons with short lists at its leaves. The tree passes the same rows as the flat list, also rows added later.
/// </summary>
public sealed class DataGridRowFilterBuilderTests
{
    [Fact]
    public void A_long_list_has_no_list_longer_than_the_limit()
    {
        using var table = CreateTable(typeof(string), Enumerable.Range(0, 4_000).Select(i => (object)Text("Customer", i)));

        var expression = DataGridRowFilterBuilder.BuildColumnExpression(table.Columns["Value"]!, x => Index(x) % 2 == 0);

        Assert.NotNull(expression);
        Assert.InRange(LongestList(expression), 1, DataGridRowFilterBuilder.MaxListLength);
    }

    [Fact]
    public void A_short_list_is_written_as_a_flat_list()
    {
        using var table = CreateTable(typeof(string), ["A", "B", "C", "D", "E", "F", "G"]);

        var expression = DataGridRowFilterBuilder.BuildColumnExpression(table.Columns["Value"]!, x => x is "A" or "C" or "E");

        Assert.Equal("[Value] IN ('A', 'C', 'E')", expression);
    }

    /// <summary>
    /// A row filter has no character literal, and a character column cannot be compared with text.
    /// </summary>
    [Fact]
    public void A_character_column_is_filtered()
    {
        using var table = CreateTable(typeof(char), ['a', 'b', 'c', 'd']);

        var expression = DataGridRowFilterBuilder.BuildColumnExpression(table.Columns["Value"]!, x => x is 'b' or 'd');

        using var view = new DataView(table, expression, "Id", DataViewRowState.CurrentRows);
        Assert.Equal([1, 3], view.Cast<DataRowView>().Select(x => (int)x["Id"]));
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void A_long_list_passes_the_rows_of_the_flat_list(
        string name,
        int mode)
    {
        var (type, values, later, configure) = Case(name);
        using var table = CreateTable(type, values);
        configure(table);
        var mostPass = mode is 1 or 3;
        var nullPasses = mode is 1 or 2;
        var order = values.Select((value, index) => (value, index)).ToDictionary(x => x.value, x => x.index);

        bool Passes(object? value)
            => value is null
                ? nullPasses
                : (order.TryGetValue(value, out var index) ? index : 0) % 3 == 0 != mostPass;

        var column = table.Columns["Value"]!;
        var flat = DataGridRowFilterBuilder.BuildColumnExpression(column, Passes, maxListLength: int.MaxValue);
        var tree = DataGridRowFilterBuilder.BuildColumnExpression(column, Passes);

        Assert.NotNull(flat);
        Assert.NotEqual(flat, tree, StringComparer.Ordinal);
        AssertSameRows(table, flat, tree!);

        foreach (var value in later)
        {
            table.Rows.Add(table.Rows.Count, value);
        }

        AssertSameRows(table, flat, tree!);
    }

    public static TheoryData<string, int> Cases()
    {
        var data = new TheoryData<string, int>();

        foreach (var name in CaseNames)
        {
            for (var mode = 0; mode < 4; mode++)
            {
                data.Add(name, mode);
            }
        }

        return data;
    }

    private static readonly string[] CaseNames =
    [
        "string", "string ignoring case", "string with case", "string da-DK", "char", "DateTime", "Guid", "decimal",
        "double", "float", "byte", "sbyte", "short", "ushort", "int", "uint", "long", "ulong",
    ];

    private static (Type Type, List<object> Values, List<object> Later, Action<DataTable> Configure) Case(
        string name)
    {
        var even = Enumerable.Range(0, 300).Select(i => i * 2).ToList();
        var odd = Enumerable.Range(0, 300).Select(i => (i * 2) + 1).ToList();

        return name switch
        {
            "string" => (typeof(string), [.. even.Select(i => Text("Customer", i)), string.Empty, "  ", "Trailing  "], [.. odd.Select(i => Text("Customer", i)), "Trailing", "zzz"], _ => { }),
            "string ignoring case" => (typeof(string), [.. even.Select(i => Text("Alice", i)), .. even.Take(40).Select(i => Text("alice", i))], [.. odd.Select(i => Text("ALICE", i))], x => x.CaseSensitive = false),
            "string with case" => (typeof(string), [.. even.Select(i => Text("Alice", i)), .. even.Take(40).Select(i => Text("alice", i))], [.. odd.Select(i => Text("ALICE", i))], x => x.CaseSensitive = true),
            "string da-DK" => (typeof(string), [.. even.Select(i => Text(Danish(i), i))], [.. odd.Select(i => Text(Danish(i), i)), "aa", "å", "æ", "ø", "z"], x => x.Locale = CultureInfo.GetCultureInfo("da-DK")),
            "char" => (typeof(char), [.. even.Select(i => (object)(char)('!' + i))], [.. odd.Select(i => (object)(char)('!' + i))], _ => { }),
            "DateTime" => (typeof(DateTime), [.. even.Select(i => (object)new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).AddMinutes(i))], [.. odd.Select(i => (object)new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Unspecified).AddMinutes(i))], _ => { }),
            "Guid" => (typeof(Guid), [.. even.Select(i => (object)Guid(i))], [.. odd.Select(i => (object)Guid(i))], _ => { }),
            "decimal" => (typeof(decimal), [.. even.Select(i => (object)((i * 0.01m) - 3m)), 1234567890.123456789m], [.. odd.Select(i => (object)((i * 0.01m) - 3m)), 1234567890.123456788m], _ => { }),
            "double" => (typeof(double), [.. even.Select(i => (object)((i * 0.5) - 100)), double.NaN, double.MaxValue, double.MinValue, double.Epsilon], [.. odd.Select(i => (object)((i * 0.5) - 100)), 0.1 + 0.2], _ => { }),
            "float" => (typeof(float), [.. even.Select(i => (object)((i * 0.25f) - 50f))], [.. odd.Select(i => (object)((i * 0.25f) - 50f))], _ => { }),
            "byte" => (typeof(byte), [.. even.Where(i => i <= byte.MaxValue).Select(i => (object)(byte)i)], [.. odd.Where(i => i <= byte.MaxValue).Select(i => (object)(byte)i)], _ => { }),
            "sbyte" => (typeof(sbyte), [.. even.Where(i => i <= byte.MaxValue).Select(i => (object)(sbyte)(i - 128))], [.. odd.Where(i => i <= byte.MaxValue).Select(i => (object)(sbyte)(i - 128))], _ => { }),
            "short" => (typeof(short), [.. even.Select(i => (object)(short)(i - 300))], [.. odd.Select(i => (object)(short)(i - 300))], _ => { }),
            "ushort" => (typeof(ushort), [.. even.Select(i => (object)(ushort)(ushort.MaxValue - i))], [.. odd.Select(i => (object)(ushort)(ushort.MaxValue - i))], _ => { }),
            "int" => (typeof(int), [.. even.Select(i => (object)(i - 300)), int.MinValue, int.MaxValue], [.. odd.Select(i => (object)(i - 300))], _ => { }),
            "uint" => (typeof(uint), [.. even.Select(i => (object)(uint.MaxValue - (uint)i))], [.. odd.Select(i => (object)(uint.MaxValue - (uint)i)), 7u], _ => { }),
            "long" => (typeof(long), [.. even.Select(i => (object)(long.MaxValue - i)), .. even.Select(i => (object)(long.MinValue + i))], [.. odd.Select(i => (object)(long.MaxValue - i)), 0L], _ => { }),
            "ulong" => (typeof(ulong), [.. even.Select(i => (object)(ulong.MaxValue - (ulong)i)), .. even.Select(i => (object)(ulong)i)], [.. odd.Select(i => (object)(ulong.MaxValue - (ulong)i)), (ulong)long.MaxValue + 1], _ => { }),
            _ => throw new ArgumentOutOfRangeException(nameof(name), name, message: null),
        };
    }

    private static string Text(
        string prefix,
        int index)
        => prefix + " " + index.ToString("D4", CultureInfo.InvariantCulture);

    private static string Danish(int index)
        => (index % 6) switch
        {
            0 => "aa",
            1 => "Aa",
            2 => "å",
            3 => "æ",
            4 => "ø",
            _ => "z",
        };

    private static Guid Guid(int index)
    {
        var bytes = new byte[16];
        BitConverter.GetBytes(index * 7919).CopyTo(bytes, 0);
        BitConverter.GetBytes(index).CopyTo(bytes, 12);
        return new Guid(bytes);
    }

    /// <summary>
    /// A table with an Id column and a Value column; the values in their order, then a row without a value.
    /// </summary>
    private static DataTable CreateTable(
        Type type,
        IEnumerable<object> values)
    {
        var table = new DataTable("Rows") { Locale = CultureInfo.GetCultureInfo("en-US") };
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Value", type);

        foreach (var value in values)
        {
            table.Rows.Add(table.Rows.Count, value);
        }

        table.Rows.Add(table.Rows.Count, DBNull.Value);
        table.AcceptChanges();
        return table;
    }

    private static int Index(object? value)
        => value is string text && int.TryParse(text.AsSpan(text.LastIndexOf(' ') + 1), CultureInfo.InvariantCulture, out var index)
            ? index
            : -1;

    private static void AssertSameRows(
        DataTable table,
        string flat,
        string tree)
    {
        using var flatView = new DataView(table, flat, "Id", DataViewRowState.CurrentRows);
        using var treeView = new DataView(table, tree, "Id", DataViewRowState.CurrentRows);

        Assert.Equal(
            flatView.Cast<DataRowView>().Select(x => (int)x["Id"]),
            treeView.Cast<DataRowView>().Select(x => (int)x["Id"]));
    }

    /// <summary>
    /// The number of values in the longest IN list of an expression (its values hold no commas).
    /// </summary>
    private static int LongestList(string expression)
    {
        var longest = 0;
        var start = expression.IndexOf("IN (", StringComparison.Ordinal);

        while (start >= 0)
        {
            var end = expression.IndexOf(')', start);
            var count = expression.AsSpan(start, end - start).Count(',') + 1;
            longest = System.Math.Max(longest, count);
            start = expression.IndexOf("IN (", end, StringComparison.Ordinal);
        }

        return longest;
    }
}