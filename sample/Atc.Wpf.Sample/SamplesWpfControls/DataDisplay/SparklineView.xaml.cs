namespace Atc.Wpf.Sample.SamplesWpfControls.DataDisplay;

public partial class SparklineView
{
    public SparklineView()
    {
        InitializeComponent();
        DataContext = new SparklineDemoViewModel();
    }
}