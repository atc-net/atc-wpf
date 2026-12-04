namespace Atc.Wpf.Sample.SamplesWpfComponents.DialogBoxes;

public partial class InWindowDialogsView
{
    public InWindowDialogsView()
    {
        InitializeComponent();
        CbShowButtonIcons.IsChecked = DialogFooter.DefaultShowButtonIcons;

        // In an app the flyout and dialog services are usually registered in DI for the main window.
        var flyoutService = new FlyoutService(DialogHost);
        DataContext = new InWindowDialogsViewModel(new InWindowDialogService(flyoutService));
    }

    private void OnShowButtonIconsChanged(
        object sender,
        RoutedEventArgs e)
        => DialogFooter.DefaultShowButtonIcons = CbShowButtonIcons.IsChecked == true;
}