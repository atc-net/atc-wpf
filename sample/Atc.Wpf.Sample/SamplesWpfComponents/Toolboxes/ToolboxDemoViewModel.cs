namespace Atc.Wpf.Sample.SamplesWpfComponents.Toolboxes;

public partial class ToolboxDemoViewModel : ViewModelBase
{
    [ObservableProperty]
    private string sessionText = "-";

    public ToolboxDemoViewModel()
    {
        Toolbox.Show(
        [
            ShapesTab(),
            ElectronicsTab(),
            TextTab(),
        ]);

        // A weak event: it lives as long as this view model.
        ToolboxDragSession.Changed += OnSessionChanged;
    }

    public ToolboxViewModel Toolbox { get; } = new();

    public ObservableCollection<string> Events { get; } = [];

    /// <summary>
    /// Gets the shapes on the drawing: the drawing makes an item for each and follows the list.
    /// </summary>
    public ObservableCollection<PlacedShape> Placed { get; } = [];

    public void Log(string text)
        => Events.Insert(0, text);

    private static ToolboxTab ShapesTab()
        => new(
            "Shapes",
            "Shapes",
            ShapeIcons.Hexagon,
            [
                Shape("Rectangle", "Rectangle", "Polygons", "Straight", ShapeIcons.Rectangle),
                Shape("RoundedRectangle", "Rounded rectangle", "Polygons", "Round", ShapeIcons.RoundedRectangle),
                Shape("Triangle", "Triangle", "Polygons", "Straight", ShapeIcons.Triangle),
                Shape("Rhombus", "Rhombus", "Polygons", "Straight", ShapeIcons.Rhombus),
                Shape("Hexagon", "Hexagon", "Polygons", "Straight", ShapeIcons.Hexagon),
                Shape("Circle", "Circle", "Curves", "Round", ShapeIcons.Circle),
                Shape("Ellipse", "Ellipse", "Curves", "Round", ShapeIcons.Ellipse),
                Shape("Arc", "Arc", "Curves", "Round", ShapeIcons.Arc),
            ],
            categories:
            [
                new ToolboxCategory("Straight", "Straight sides", ShapeIcons.Rectangle),
                new ToolboxCategory("Round", "Round sides", ShapeIcons.Circle),
            ],
            categoryOf: KindOf);

    private static ToolboxTab ElectronicsTab()
        => new(
            "Electronics",
            "Electronics",
            HardwareIcons.CircuitBoard,
            [
                Shape("Resistor", "Resistor", "Passive", "Parts", HardwareIcons.Resistor),
                Shape("Capacitor", "Capacitor", "Passive", "Parts", HardwareIcons.Capacitor),
                Shape("Inductor", "Inductor", "Passive", "Parts", HardwareIcons.Inductor),
                Shape("Diode", "Diode", "Active", "Parts", HardwareIcons.Diode),
                Shape("Transistor", "Transistor", "Active", "Parts", HardwareIcons.Transistor),
                Shape("Led", "LED", "Active", "Parts", HardwareIcons.Led),
                Shape("AndGate", "AND gate", "Logic", "Gates", HardwareIcons.AndGate),
                Shape("OrGate", "OR gate", "Logic", "Gates", HardwareIcons.OrGate),
                Shape("NotGate", "NOT gate", "Logic", "Gates", HardwareIcons.NotGate),
            ],
            categories:
            [
                new ToolboxCategory("Parts", "Parts", HardwareIcons.Resistor),
                new ToolboxCategory("Gates", "Logic gates", HardwareIcons.AndGate),
            ],
            categoryOf: KindOf);

    /// <summary>
    /// No groups and no categories: a plain list.
    /// </summary>
    private static ToolboxTab TextTab()
        => new(
            "Text",
            "Text",
            TextIcons.Font,
            [
                new SampleToolboxItem("Heading", "Heading", groupName: null, kind: null, TextIcons.Heading, new Size(240, 48)),
                new SampleToolboxItem("Label", "Label", groupName: null, kind: null, TextIcons.Font, new Size(160, 32)),
                new SampleToolboxItem("Quote", "Quote", groupName: null, kind: null, TextIcons.Quote, new Size(220, 60)),
            ]);

    private static SampleToolboxItem Shape(
        string key,
        string title,
        string groupName,
        string kind,
        Geometry icon)
        => new(key, title, groupName, kind, icon, new Size(96, 96));

    private static string? KindOf(IToolboxItem item)
        => (item as SampleToolboxItem)?.Kind;

    private void OnSessionChanged(
        object? sender,
        EventArgs e)
        => SessionText = ToolboxDragSession.Current?.Title ?? "-";
}