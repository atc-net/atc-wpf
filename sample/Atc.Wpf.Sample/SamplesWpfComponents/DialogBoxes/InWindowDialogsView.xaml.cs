namespace Atc.Wpf.Sample.SamplesWpfComponents.DialogBoxes;

public partial class InWindowDialogsView
{
    public InWindowDialogsView()
    {
        InitializeComponent();
        CbShowButtonIcons.IsChecked = DialogFooter.DefaultShowButtonIcons;

        DataContext = new InWindowDialogsViewModel();
    }

    private void OnShowButtonIconsChanged(
        object sender,
        RoutedEventArgs e)
        => DialogFooter.DefaultShowButtonIcons = CbShowButtonIcons.IsChecked == true;
}