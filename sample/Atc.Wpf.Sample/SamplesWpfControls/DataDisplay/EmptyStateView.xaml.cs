namespace Atc.Wpf.Sample.SamplesWpfControls.DataDisplay;

public partial class EmptyStateView
{
    public EmptyStateView()
    {
        InitializeComponent();
        DataContext = new EmptyStateDemoViewModel();
    }
}