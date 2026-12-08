namespace Atc.Wpf.Sample.SamplesWpfComponents.DialogBoxes;

public sealed partial class KeyboardShortcutsSheetViewModel : ViewModelBase
{
    [ObservableProperty]
    private string lastShortcut = "none yet";

    [RelayCommand]
    private void Run(string? name)
        => LastShortcut = name ?? string.Empty;
}