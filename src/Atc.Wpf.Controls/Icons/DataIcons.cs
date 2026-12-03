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
}