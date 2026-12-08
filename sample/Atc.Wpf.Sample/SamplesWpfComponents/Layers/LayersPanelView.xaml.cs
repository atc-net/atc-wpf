namespace Atc.Wpf.Sample.SamplesWpfComponents.Layers;

public partial class LayersPanelView
{
    public LayersPanelView()
    {
        InitializeComponent();
        DataContext = new LayersPanelDemoViewModel();
    }
}