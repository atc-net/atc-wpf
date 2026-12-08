namespace Atc.Wpf.Sample.SamplesWpfComponents.DialogBoxes;

public partial class KeyboardShortcutsSheetView
{
    public KeyboardShortcutsSheetView()
    {
        InitializeComponent();

        DataContext = new KeyboardShortcutsSheetViewModel();
    }

    private void OnShowAsDialogBoxClick(
        object sender,
        RoutedEventArgs e)
    {
        if (Window.GetWindow(this) is { } window)
        {
            KeyboardShortcutsSheet.ShowDialog(window);
        }
    }
}