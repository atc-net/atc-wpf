namespace Atc.Wpf.Sample.SamplesWpfComponents.Layers;

/// <summary>
/// One layer of the sample's drawing: a rectangle, a circle and a label in the layer's colour, each shown as the
/// layer's switches say.
/// </summary>
public sealed class SampleDrawingLayer
{
    public SampleDrawingLayer(
        LayersPanelLayer layer,
        int place,
        Color defaultColor)
    {
        ArgumentNullException.ThrowIfNull(layer);

        Name = layer.Name;
        Label = layer.IsLocked
            ? layer.Name + " (locked)"
            : layer.Name;
        var brush = new SolidColorBrush(layer.Color ?? defaultColor);
        brush.Freeze();
        Brush = brush;
        IsShown = layer.IsShown;
        ShowLabel = layer.IsSwitchOn(LayersPanelDemoViewModel.LabelsKey);
        ShowRectangle = layer.IsContentShown(LayersPanelDemoViewModel.RectanglesKey);
        ShowCircle = layer.IsContentShown(LayersPanelDemoViewModel.CirclesKey);
        Left = 40 + (place * 70);
        Top = 40 + (place * 50);
    }

    public string Name { get; }

    public string Label { get; }

    public Brush Brush { get; }

    public bool IsShown { get; }

    public bool ShowLabel { get; }

    public bool ShowRectangle { get; }

    public bool ShowCircle { get; }

    public double Left { get; }

    public double Top { get; }

    public double CircleLeft
        => Left + 150;

    public double CircleTop
        => Top + 40;

    public double LabelTop
        => Top - 22;
}