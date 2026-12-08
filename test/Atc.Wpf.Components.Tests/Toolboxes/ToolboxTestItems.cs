namespace Atc.Wpf.Components.Tests.Toolboxes;

/// <summary>
/// Items and tabs for the toolbox tests: shapes in groups and kinds, a round shape (a type of its own, for the
/// template lookup by base type) and a text item.
/// </summary>
internal static class ToolboxTestItems
{
    public static ShapeItem Square { get; } = new("Square", "Basic", "Straight");

    public static ShapeItem Triangle { get; } = new("Triangle", "Basic", "Straight");

    public static RoundShapeItem Circle { get; } = new("Circle", "Basic", "Round");

    public static ShapeItem Arrow { get; } = new("Arrow", "Arrows", "Straight");

    public static ToolboxCategory Straight { get; } = new("Straight", "Straight shapes", ShapeIcons.Triangle);

    public static ToolboxCategory Round { get; } = new("Round", "Round shapes", ShapeIcons.Circle);

    public static ToolboxCategory Curly { get; } = new("Curly", "Curly shapes", text: "~");

    public static ToolboxTab ShapesTab()
        => new(
            "Shapes",
            "Shapes",
            ShapeIcons.Circle,
            [Square, Triangle, Circle, Arrow],
            categories: [Straight, Round, Curly],
            categoryOf: x => (x as ShapeItem)?.Kind);

    public static ToolboxTab TextTab()
        => new("Text", "Text", TextIcons.Bold, [new TextItem("Label"), new TextItem("Heading")]);

    internal class ShapeItem : IToolboxItem
    {
        public ShapeItem(
            string name,
            string? groupName,
            string? kind)
        {
            Title = name;
            GroupName = groupName;
            Kind = kind;
        }

        public string AutomationId
            => "Shape_" + Title;

        public string Title { get; }

        public string? GroupName { get; }

        public string? ToolTip
            => Title + " shape";

        public string? Kind { get; }
    }

    internal sealed class RoundShapeItem(
        string name,
        string? groupName,
        string? kind)
        : ShapeItem(name, groupName, kind);

    internal sealed class TextItem(string title) : IToolboxItem
    {
        public string AutomationId
            => "Text_" + Title;

        public string Title { get; } = title;

        public string? GroupName
            => null;

        public string? ToolTip
            => null;
    }
}