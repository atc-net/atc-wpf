namespace Atc.Wpf.Sample.SamplesWpfTheming.Window;

public partial class DialogFooterView
{
    public DialogFooterView()
    {
        InitializeComponent();
    }

    private void OnOpenDialogClick(
        object sender,
        RoutedEventArgs e)
    {
        var result = DialogHeaderFooterSample.ShowDialog(System.Windows.Window.GetWindow(this));
        TbResult.Text = $"DialogResult: {result?.ToString() ?? "null"}";
    }
}