namespace Atc.Wpf.Sample.SamplesWpfComponents.Toolboxes;

/// <summary>
/// A shape placed on the drawing: the view model's list holds these, and the drawing makes an item for each.
/// </summary>
public sealed partial class PlacedShape : ObservableObject
{
    [ObservableProperty]
    private double x;

    [ObservableProperty]
    private double y;

    [ObservableProperty]
    private double width;

    [ObservableProperty]
    private double height;

    public PlacedShape(
        SampleToolboxItem item,
        int number,
        Point topLeft)
    {
        ArgumentNullException.ThrowIfNull(item);

        Title = item.Title;
        Icon = item.Icon;
        IsText = item.IsText;
        FontSize = item.Size.Height / 2;
        Name = string.Create(CultureInfo.InvariantCulture, $"{item.Title} {number}");
        AutomationId = string.Create(CultureInfo.InvariantCulture, $"Placed_{item.Key}_{number}");
        X = System.Math.Max(0, topLeft.X);
        Y = System.Math.Max(0, topLeft.Y);
        Width = item.Size.Width;
        Height = item.Size.Height;
    }

    public string Title { get; }

    public Geometry Icon { get; }

    /// <summary>
    /// Gets a value indicating whether the shape is a text: its title is drawn instead of its icon.
    /// </summary>
    public bool IsText { get; }

    public double FontSize { get; }

    public string Name { get; }

    public string AutomationId { get; }
}