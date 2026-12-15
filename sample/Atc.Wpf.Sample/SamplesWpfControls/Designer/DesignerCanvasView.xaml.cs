namespace Atc.Wpf.Sample.SamplesWpfControls.Designer;

public partial class DesignerCanvasView
{
    private readonly DesignerCanvasDemoViewModel viewModel = new();
    private readonly Stack<IReadOnlyList<DesignerItemChange>> undoStack = new();

    public DesignerCanvasView()
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private static string NameOf(DesignerItem item)
        => System.Windows.Automation.AutomationProperties.GetName(item);

    private void OnItemsMoved(
        object? sender,
        DesignerItemsChangedEventArgs e)
        => Record(e, change => string.Create(
            CultureInfo.CurrentCulture,
            $"Moved {NameOf(change.Item)} to {change.NewBounds.Left:0.#}, {change.NewBounds.Top:0.#}"));

    private void OnItemsResized(
        object? sender,
        DesignerItemsChangedEventArgs e)
        => Record(e, change => string.Create(
            CultureInfo.CurrentCulture,
            $"Resized {NameOf(change.Item)} to {change.NewBounds.Width:0.#} × {change.NewBounds.Height:0.#}"));

    private void OnItemsRotated(
        object? sender,
        DesignerItemsChangedEventArgs e)
        => Record(e, change => string.Create(
            CultureInfo.CurrentCulture,
            $"Turned {NameOf(change.Item)} to {change.NewAngle:0.#}°"));

    /// <summary>
    /// Each change has the item's bounds and angle before and after: enough to undo it.
    /// </summary>
    private void Record(
        DesignerItemsChangedEventArgs e,
        Func<DesignerItemChange, string> describe)
    {
        undoStack.Push(e.Changes);

        foreach (var change in e.Changes)
        {
            viewModel.Changes.Insert(0, describe(change));
        }
    }

    private void OnUndo(
        object sender,
        RoutedEventArgs e)
    {
        if (!undoStack.TryPop(out var changes))
        {
            return;
        }

        foreach (var change in changes)
        {
            change.Item.Left = change.OldBounds.Left;
            change.Item.Top = change.OldBounds.Top;
            change.Item.Width = change.OldBounds.Width;
            change.Item.Height = change.OldBounds.Height;
            change.Item.Angle = change.OldAngle;
        }

        viewModel.Changes.Insert(0, "Undone");
    }

    private void OnSelectionChanged(
        object? sender,
        DesignerSelectionChangedEventArgs e)
        => viewModel.SelectionText = e.SelectedItems.Count == 0
            ? "-"
            : string.Join(", ", e.SelectedItems.Select(NameOf));

    private void OnPointerPositionChanged(
        object sender,
        RoutedPropertyChangedEventArgs<Point?> e)
        => viewModel.PointerText = e.NewValue is { } point
            ? string.Create(CultureInfo.CurrentCulture, $"{point.X:0}, {point.Y:0}")
            : "-";
}