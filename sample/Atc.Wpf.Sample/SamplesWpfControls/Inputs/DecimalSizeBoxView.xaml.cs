namespace Atc.Wpf.Sample.SamplesWpfControls.Inputs;

public partial class DecimalSizeBoxView
{
    public DecimalSizeBoxView()
    {
        InitializeComponent();
        DataContext = new DecimalSizeBoxDemoViewModel();

        InteractiveBox.ValueWidthLostFocus += LostFocusEventLog.Writer<decimal?>(LostFocusLog, nameof(InteractiveBox.ValueWidthLostFocus));
        InteractiveBox.ValueHeightLostFocus += LostFocusEventLog.Writer<decimal?>(LostFocusLog, nameof(InteractiveBox.ValueHeightLostFocus));
    }
}