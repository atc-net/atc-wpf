namespace Atc.Wpf.Sample.SamplesWpfComponents.DialogBoxes;

public partial class StandardDialogBoxView
{
    public StandardDialogBoxView()
    {
        InitializeComponent();
        CbShowButtonIcons.IsChecked = DialogFooter.DefaultShowButtonIcons;
        DataContext = new StandardDialogBoxViewModel();
    }

    private void OnShowButtonIconsChanged(
        object sender,
        RoutedEventArgs e)
        => DialogFooter.DefaultShowButtonIcons = CbShowButtonIcons.IsChecked == true;
}