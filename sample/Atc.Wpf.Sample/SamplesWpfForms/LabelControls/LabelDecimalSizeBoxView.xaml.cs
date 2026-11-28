namespace Atc.Wpf.Sample.SamplesWpfForms.LabelControls;

public partial class LabelDecimalSizeBoxView
{
    public LabelDecimalSizeBoxView()
    {
        InitializeComponent();

        DataContext = new LabelControlDemoViewModel();

        InteractiveBox.ValueWidthLostFocus += LostFocusEventLog.Writer<decimal?>(LostFocusLog, nameof(InteractiveBox.ValueWidthLostFocus));
        InteractiveBox.ValueHeightLostFocus += LostFocusEventLog.Writer<decimal?>(LostFocusLog, nameof(InteractiveBox.ValueHeightLostFocus));
    }
}