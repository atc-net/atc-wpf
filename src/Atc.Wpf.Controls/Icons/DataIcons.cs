namespace Atc.Wpf.Controls.Icons;

/// <summary>
/// Icons for data: charts, a table, a database, a gauge, a hierarchy, … Line drawings in a 24 × 24 box,
/// drawn with a 2-unit round stroke; frozen, so any number of controls share them.
/// </summary>
public static class DataIcons
{
    /// <summary>Gets a bar chart.</summary>
    public static Geometry ChartBar { get; } = IconGeometries.Create("M3,20 H21 M5,20 V12 H9 V20 M10,20 V6 H14 V20 M15,20 V9 H19 V20");

    /// <summary>Gets a line chart.</summary>
    public static Geometry ChartLine { get; } = IconGeometries.Create("M3,3 V21 H21 M7,15 L11,10 L14,13 L20,6");

    /// <summary>Gets a pie chart.</summary>
    public static Geometry ChartPie { get; } = IconGeometries.Create("M11,4 A9,9 0 1 0 20,13 H11 Z M14,2 A8,8 0 0 1 22,10 H14 Z");

    /// <summary>Gets a table.</summary>
    public static Geometry Table { get; } = IconGeometries.Create("M3,4 H21 V20 H3 Z M3,9 H21 M3,14.5 H21 M9,4 V20 M15,4 V20");

    /// <summary>Gets a database.</summary>
    public static Geometry Database { get; } = IconGeometries.Create("M5,6 A7,2.5 0 1 1 19,6 A7,2.5 0 1 1 5,6 Z M5,6 V18 A7,2.5 0 0 0 19,18 V6 M5,10 A7,2.5 0 0 0 19,10 M5,14 A7,2.5 0 0 0 19,14");

    /// <summary>Gets a gauge (dashboard, performance).</summary>
    public static Geometry Gauge { get; } = IconGeometries.Create("M5.07,17 A8,8 0 1 1 18.93,17 M12,13 L15.5,9.5");

    /// <summary>Gets a hierarchy (organisation, site map).</summary>
    public static Geometry Hierarchy { get; } = IconGeometries.Create("M9,3 H15 V8 H9 Z M3,16 H9 V21 H3 Z M15,16 H21 V21 H15 Z M12,8 V12 M6,16 V12 H18 V16");

    /// <summary>Gets an area chart.</summary>
    public static Geometry ChartArea { get; } = IconGeometries.Create("M3,3 V21 H21 M6,18 V13 L10,9 L14,12 L19,6 V18 Z");

    /// <summary>Gets a scatter chart.</summary>
    public static Geometry ChartScatter { get; } = IconGeometries.Create("M3,3 V21 H21 M8,15 H8.1 M11,10 H11.1 M15,13 H15.1 M18,7 H18.1 M8,7 H8.1 M17,17 H17.1");

    /// <summary>Gets a donut chart.</summary>
    public static Geometry ChartDonut { get; } = IconGeometries.Create("M12,3 A9,9 0 1 1 11.99,3 Z M12,8 A4,4 0 1 1 11.99,8 Z M12,3 V8 M15.5,14 L19.8,16.5");

    /// <summary>Gets a candlestick chart.</summary>
    public static Geometry ChartCandlestick { get; } = IconGeometries.Create("M7,3 V7 M7,15 V21 M5,7 H9 V15 H5 Z M17,4 V9 M17,15 V20 M15,9 H19 V15 H15 Z");

    /// <summary>Gets a radar chart.</summary>
    public static Geometry ChartRadar { get; } = IconGeometries.Create("M12,3 L20,7.5 V16.5 L12,21 L4,16.5 V7.5 Z M12,7 L16.5,10.5 L15,16 L8.5,15 L7.5,10 Z");

    /// <summary>Gets a line with points in time (timeline).</summary>
    public static Geometry Timeline { get; } = IconGeometries.Create("M2,12 H4 M8,12 H10 M14,12 H16 M20,12 H22 M6,10 A2,2 0 1 1 5.99,10 Z M12,10 A2,2 0 1 1 11.99,10 Z M18,10 A2,2 0 1 1 17.99,10 Z");

    /// <summary>Gets columns of cards (kanban board).</summary>
    public static Geometry Kanban { get; } = IconGeometries.Create("M4,4 H8 V16 H4 Z M10,4 H14 V11 H10 Z M16,4 H20 V19 H16 Z");

    /// <summary>Gets a table with a turning arrow (pivot table).</summary>
    public static Geometry Pivot { get; } = IconGeometries.Create("M3,3 H21 V21 H3 Z M3,8 H21 M8,3 V21 M18,12 V14 A4,4 0 0 1 14,18 H12 M16,14 L18,12 L20,14 M14,16 L12,18 L14,20");

    /// <summary>Gets a sigma in a box (sum).</summary>
    public static Geometry Sum { get; } = IconGeometries.Create("M3,3 H21 V21 H3 Z M16,7 H8 L12,12 L8,17 H16");

    /// <summary>Gets curly braces (JSON).</summary>
    public static Geometry Json { get; } = IconGeometries.Create("M9,4 H8 A2,2 0 0 0 6,6 V10 L4,12 L6,14 V18 A2,2 0 0 0 8,20 H9 M15,4 H16 A2,2 0 0 1 18,6 V10 L20,12 L18,14 V18 A2,2 0 0 1 16,20 H15");

    /// <summary>Gets a database with a plus (add a database).</summary>
    public static Geometry DatabaseAdd { get; } = IconGeometries.Create("M3,6 A6,2.5 0 1 1 15,6 A6,2.5 0 1 1 3,6 Z M3,6 V17 A6,2.5 0 0 0 9,19.5 M15,6 V12 M3,11.5 A6,2.5 0 0 0 15,11.5 M18,15 V21 M15,18 H21");

    /// <summary>Gets a database with a magnifying glass (search a database).</summary>
    public static Geometry DatabaseSearch { get; } = IconGeometries.Create("M3,6 A6,2.5 0 1 1 15,6 A6,2.5 0 1 1 3,6 Z M3,6 V17 A6,2.5 0 0 0 9,19.5 M15,6 V12 M3,11.5 A6,2.5 0 0 0 15,11.5 M17,14 A3,3 0 1 1 16.99,14 Z M19.2,19.2 L21.5,21.5");

    /// <summary>Gets two nodes joined by a line (data flow).</summary>
    public static Geometry DataFlow { get; } = IconGeometries.Create("M3,4 H9 V9 H3 Z M15,15 H21 V20 H15 Z M6,9 V17.5 H15");

    /// <summary>Gets a matrix in brackets.</summary>
    public static Geometry Matrix { get; } = IconGeometries.Create("M7,4 H4 V20 H7 M17,4 H20 V20 H17 M9,9 H9.1 M15,9 H15.1 M9,15 H9.1 M15,15 H15.1");

    /// <summary>Gets a histogram.</summary>
    public static Geometry Histogram { get; } = IconGeometries.Create("M3,21 H21 M4,21 V14 H8 V8 H12 V5 H16 V11 H20 V21 M8,14 V21 M12,8 V21 M16,11 V21");

    /// <summary>Gets a zigzag line going up (rising trend).</summary>
    public static Geometry TrendingUp { get; } = IconGeometries.Create("M3,17 L9,11 L13,15 L21,7 M15,7 H21 V13");

    /// <summary>Gets a zigzag line going down (falling trend).</summary>
    public static Geometry TrendingDown { get; } = IconGeometries.Create("M3,7 L9,13 L13,9 L21,17 M15,17 H21 V11");

    /// <summary>Gets tally marks with a cross (wrong count).</summary>
    public static Geometry CountError { get; } = IconGeometries.Create("M5,3 V13 M9,3 V13 M13,3 V13 M17,3 V13 M3,11 L19,5 M15,16 L20,21 M20,16 L15,21");

    /// <summary>Gets a table column with a plus on its left (insert a column to the left).</summary>
    public static Geometry ColumnInsertLeft { get; } = IconGeometries.Create("M11,3 H21 V21 H11 Z M11,9 H21 M11,15 H21 M3,12 H8 M5.5,9.5 V14.5");

    /// <summary>Gets a table column with a plus on its right (insert a column to the right).</summary>
    public static Geometry ColumnInsertRight { get; } = IconGeometries.Create("M3,3 H13 V21 H3 Z M3,9 H13 M3,15 H13 M16,12 H21 M18.5,9.5 V14.5");

    /// <summary>Gets a table row with a plus above it (insert a row above).</summary>
    public static Geometry RowInsertAbove { get; } = IconGeometries.Create("M3,11 H21 V21 H3 Z M9,11 V21 M15,11 V21 M9.5,5.5 H14.5 M12,3 V8");

    /// <summary>Gets a table row with a plus below it (insert a row below).</summary>
    public static Geometry RowInsertBelow { get; } = IconGeometries.Create("M3,3 H21 V13 H3 Z M9,3 V13 M15,3 V13 M9.5,18.5 H14.5 M12,16 V21");

    /// <summary>Gets a table column with a cross beside it (remove a column).</summary>
    public static Geometry ColumnRemove { get; } = IconGeometries.Create("M3,3 H13 V21 H3 Z M3,9 H13 M3,15 H13 M16,9.5 L21,14.5 M21,9.5 L16,14.5");

    /// <summary>Gets a table row with a cross below it (remove a row).</summary>
    public static Geometry RowRemove { get; } = IconGeometries.Create("M3,3 H21 V13 H3 Z M9,3 V13 M15,3 V13 M9.5,16 L14.5,21 M14.5,16 L9.5,21");

    /// <summary>Gets a table with an eraser (clear the cell contents).</summary>
    public static Geometry CellsClear { get; } = IconGeometries.Create("M11,19 H3 V3 H19 V10 M3,11 H10 M11,3 V10 M13,21 H21 M11,17 L17,11 L21,15 L16,20 H13 Z");
}