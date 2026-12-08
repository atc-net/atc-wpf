namespace Atc.Wpf.Sample.SamplesWpfControls.DataDisplay;

public partial class TimeLaneViewView
{
    public TimeLaneViewView()
    {
        InitializeComponent();
        var viewModel = new TimeLaneViewDemoViewModel();
        DataContext = viewModel;

        // The play timer stops when the sample is left.
        Unloaded += (_, _) => viewModel.IsPlaying = false;
    }
}