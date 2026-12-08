namespace Atc.Wpf.Sample.SamplesWpfTheming.Window;

/// <summary>
/// The view model of a dialog that closes its window itself: a NiceWindow listens to <c>RequestClose</c>.
/// </summary>
public sealed partial class CloseRequestDialogViewModel : ViewModelDialogBase
{
    [ObservableProperty]
    private string name = "Ann";

    [RelayCommand(CanExecute = nameof(CanSave))]
    private void Save()
        => RequestClose(dialogResult: true);

    private bool CanSave()
        => !string.IsNullOrWhiteSpace(Name);

    [RelayCommand]
    private void Cancel()
        => RequestClose(dialogResult: false);
}