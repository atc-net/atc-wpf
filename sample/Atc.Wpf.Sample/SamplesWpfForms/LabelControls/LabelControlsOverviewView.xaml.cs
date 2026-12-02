namespace Atc.Wpf.Sample.SamplesWpfForms.LabelControls;

public partial class LabelControlsOverviewView
{
    public LabelControlsOverviewView()
    {
        InitializeComponent();
        DataContext = new LabelControlsOverviewViewModel();

        // Every tree control gets its own nodes: a node keeps the check state of the one tree it is in.
        var customers = SamplesWpfControls.Selectors.MultiColumnSampleData.CreateCustomers();
        HorizontalCascaderComboBox.Nodes = SamplesWpfControls.Selectors.CascaderSampleData.CreateRegions();
        VerticalCascaderComboBox.Nodes = SamplesWpfControls.Selectors.CascaderSampleData.CreateRegions();
        HorizontalMultiColumnComboBox.ItemsSource = customers;
        VerticalMultiColumnComboBox.ItemsSource = customers;
        HorizontalTreeSelectComboBox.Nodes = SamplesWpfControls.Selectors.CheckTreeSampleData.CreateRegions();
        VerticalTreeSelectComboBox.Nodes = SamplesWpfControls.Selectors.CheckTreeSampleData.CreateRegions();
    }
}