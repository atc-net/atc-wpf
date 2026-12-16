namespace Atc.Wpf.Sample.SamplesWpfComponents.Toolboxes;

public partial class ToolboxView
{
    private readonly ToolboxDemoViewModel viewModel = new();
    private PlacedShape? placing;
    private int placed;

    public ToolboxView()
    {
        InitializeComponent();
        DataContext = viewModel;

        // Escape during a placement: the canvas puts the item back where the move began, and the sample takes the shape
        // out of the list again.
        Drawing.AddHandler(KeyDownEvent, new KeyEventHandler(OnDrawingKeyDown), handledEventsToo: true);
    }

    private static string NameOf(DesignerItem item)
        => System.Windows.Automation.AutomationProperties.GetName(item);

    private void OnItemDragStarted(
        object? sender,
        ToolboxItemEventArgs e)
        => viewModel.Log("Dragging " + e.Item.Title);

    /// <summary>
    /// The pointer reaches the drawing with an item from the toolbox: add a shape under the pointer to the list and
    /// move the item the drawing made for it from there.
    /// </summary>
    private void OnDrawingMouseMove(
        object sender,
        MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed ||
            ToolboxDragSession.Take<SampleToolboxItem>() is not { } item)
        {
            return;
        }

        var point = e.GetPosition(Drawing);
        var shape = Place(item, new Point(point.X - (item.Size.Width / 2), point.Y - (item.Size.Height / 2)));

        if (Drawing.ContainerFromItem(shape) is { } designerItem &&
            Drawing.BeginMove(designerItem))
        {
            placing = shape;
        }
    }

    /// <summary>
    /// A double-click or Enter in the toolbox: no pointer to follow, so the shape goes to the middle of the drawing.
    /// </summary>
    private void OnItemActivated(
        object? sender,
        ToolboxItemEventArgs e)
    {
        if (e.Item is not SampleToolboxItem item)
        {
            return;
        }

        var offset = (placed % 10) * 16;
        var shape = Place(
            item,
            new Point(
                (Drawing.Width / 2) - (item.Size.Width / 2) + offset,
                (Drawing.Height / 2) - (item.Size.Height / 2) + offset));

        if (Drawing.ContainerFromItem(shape) is { } designerItem)
        {
            Drawing.Select(designerItem);
        }

        viewModel.Log("Added " + shape.Name);
    }

    private void OnItemsMoved(
        object? sender,
        DesignerItemsChangedEventArgs e)
    {
        foreach (var change in e.Changes)
        {
            var isPlacing = placing is not null && ReferenceEquals(Drawing.ItemFromContainer(change.Item), placing);
            viewModel.Log(string.Create(
                CultureInfo.CurrentCulture,
                $"{(isPlacing ? "Placed" : "Moved")} {NameOf(change.Item)} at {change.NewBounds.Left:0}, {change.NewBounds.Top:0}"));
        }
    }

    private void OnDrawingButtonUp(
        object sender,
        MouseButtonEventArgs e)
        => placing = null;

    private void OnDrawingKeyDown(
        object sender,
        KeyEventArgs e)
    {
        if (e.Key != Key.Escape || placing is not { } shape)
        {
            return;
        }

        placing = null;
        viewModel.Placed.Remove(shape);
        viewModel.Log("Took " + shape.Name + " away again");
    }

    /// <summary>
    /// Adds a shape to the list; the drawing makes its item at once.
    /// </summary>
    private PlacedShape Place(
        SampleToolboxItem item,
        Point topLeft)
    {
        placed++;

        var shape = new PlacedShape(item, placed, topLeft);
        viewModel.Placed.Add(shape);
        return shape;
    }
}