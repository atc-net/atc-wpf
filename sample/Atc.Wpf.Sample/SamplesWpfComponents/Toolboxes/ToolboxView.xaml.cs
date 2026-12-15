namespace Atc.Wpf.Sample.SamplesWpfComponents.Toolboxes;

public partial class ToolboxView
{
    private readonly ToolboxDemoViewModel viewModel = new();
    private DesignerItem? placing;
    private int placed;

    public ToolboxView()
    {
        InitializeComponent();
        DataContext = viewModel;

        // Escape during a placement: the canvas puts the item back where the move began, and the sample takes it away.
        Drawing.AddHandler(KeyDownEvent, new KeyEventHandler(OnDrawingKeyDown), handledEventsToo: true);
    }

    private static string NameOf(DesignerItem item)
        => System.Windows.Automation.AutomationProperties.GetName(item);

    private void OnItemDragStarted(
        object? sender,
        ToolboxItemEventArgs e)
        => viewModel.Log("Dragging " + e.Item.Title);

    /// <summary>
    /// The pointer reaches the drawing with an item from the toolbox: put it under the pointer and move it from there.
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
        var designerItem = Create(item, new Point(point.X - (item.Size.Width / 2), point.Y - (item.Size.Height / 2)));
        Drawing.Children.Add(designerItem);

        if (Drawing.BeginMove(designerItem))
        {
            placing = designerItem;
        }
    }

    /// <summary>
    /// A double-click or Enter in the toolbox: no pointer to follow, so the item goes to the middle of the drawing.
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
        var designerItem = Create(
            item,
            new Point(
                (Drawing.Width / 2) - (item.Size.Width / 2) + offset,
                (Drawing.Height / 2) - (item.Size.Height / 2) + offset));
        Drawing.Children.Add(designerItem);
        Drawing.Select(designerItem);
        viewModel.Log("Added " + NameOf(designerItem));
    }

    private void OnItemsMoved(
        object? sender,
        DesignerItemsChangedEventArgs e)
    {
        foreach (var change in e.Changes)
        {
            viewModel.Log(string.Create(
                CultureInfo.CurrentCulture,
                $"{(ReferenceEquals(change.Item, placing) ? "Placed" : "Moved")} {NameOf(change.Item)} at {change.NewBounds.Left:0}, {change.NewBounds.Top:0}"));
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
        if (e.Key != Key.Escape || placing is not { } item)
        {
            return;
        }

        placing = null;
        Drawing.Children.Remove(item);
        viewModel.Log("Took " + NameOf(item) + " away again");
    }

    /// <summary>
    /// The drawing of an item: its icon at the item's size, or its title for a text item.
    /// </summary>
    private DesignerItem Create(
        SampleToolboxItem item,
        Point topLeft)
    {
        placed++;

        FrameworkElement content;

        if (item.IsText)
        {
            var text = new TextBlock
            {
                Text = item.Title,
                FontSize = item.Size.Height / 2,
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis,
            };
            text.SetResourceReference(TextBlock.ForegroundProperty, "AtcApps.Brushes.Text");
            content = text;
        }
        else
        {
            var path = new System.Windows.Shapes.Path
            {
                Data = item.Icon,
                Stretch = Stretch.Uniform,
                StrokeThickness = 3,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                StrokeLineJoin = PenLineJoin.Round,
            };
            path.SetResourceReference(System.Windows.Shapes.Shape.StrokeProperty, "AtcApps.Brushes.Accent");
            content = path;
        }

        var designerItem = new DesignerItem
        {
            Left = System.Math.Max(0, topLeft.X),
            Top = System.Math.Max(0, topLeft.Y),
            Width = item.Size.Width,
            Height = item.Size.Height,
            Content = content,
        };
        System.Windows.Automation.AutomationProperties.SetName(
            designerItem,
            string.Create(CultureInfo.InvariantCulture, $"{item.Title} {placed}"));
        System.Windows.Automation.AutomationProperties.SetAutomationId(
            designerItem,
            string.Create(CultureInfo.InvariantCulture, $"Placed_{item.Key}_{placed}"));
        return designerItem;
    }
}