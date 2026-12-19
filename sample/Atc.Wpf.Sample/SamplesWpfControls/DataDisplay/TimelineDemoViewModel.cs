namespace Atc.Wpf.Sample.SamplesWpfControls.DataDisplay;

public partial class TimelineDemoViewModel : ViewModelBase
{
    [PropertyDisplay("Orientation", "Layout", 1)]
    [ObservableProperty]
    private Orientation orientation = Orientation.Vertical;

    [PropertyDisplay("Mode", "Layout", 2)]
    [ObservableProperty]
    private TimelineMode mode = TimelineMode.Left;

    [PropertyDisplay("Connector Style", "Appearance", 1)]
    [ObservableProperty]
    private TimelineConnectorStyle connectorStyle = TimelineConnectorStyle.Solid;

    [PropertyDisplay("Dot Size", "Appearance", 2)]
    [PropertyRange(4, 40, 2)]
    [PropertyEditorHint(EditorHint.Slider)]
    [ObservableProperty]
    private double dotSize = 12;

    [PropertyDisplay("Line Thickness", "Appearance", 3)]
    [PropertyRange(1, 8, 0.5)]
    [PropertyEditorHint(EditorHint.Slider)]
    [ObservableProperty]
    private double lineThickness = 2;

    [PropertyDisplay("Item Spacing", "Layout", 3)]
    [PropertyRange(0, 60, 4)]
    [PropertyEditorHint(EditorHint.Slider)]
    [ObservableProperty]
    private double itemSpacing = 20;

    private int added;

    /// <summary>
    /// Gets the events of the timeline made from a list: it follows every change of the list.
    /// </summary>
    public ObservableCollection<TimelineSampleEvent> Events { get; } =
    [
        new("Order received", "08:15", Brushes.SteelBlue),
        new("Packed", "09:40", Brushes.SteelBlue),
        new("Shipped", "11:05", Brushes.SeaGreen),
    ];

    [RelayCommand]
    private void AddEvent()
    {
        added++;
        Events.Add(new TimelineSampleEvent(
            string.Create(CultureInfo.CurrentCulture, $"Update {added}"),
            DateTime.Now.ToString("t", CultureInfo.CurrentCulture),
            added % 2 == 0 ? Brushes.SeaGreen : Brushes.Orange));
    }

    [RelayCommand]
    private void RemoveFirstEvent()
    {
        if (Events.Count > 0)
        {
            Events.RemoveAt(0);
        }
    }
}