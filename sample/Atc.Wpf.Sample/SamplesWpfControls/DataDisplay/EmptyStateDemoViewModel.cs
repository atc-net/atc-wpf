namespace Atc.Wpf.Sample.SamplesWpfControls.DataDisplay;

public partial class EmptyStateDemoViewModel : ViewModelBase
{
    private static readonly string[] Places = ["Front door", "Garage", "Garden", "Driveway", "Back yard", "Hallway", "Shed"];
    private int cameraCount;
    private int fileCount;

    [ObservableProperty]
    private string searchText = string.Empty;

    public ObservableCollection<EmptyStateDemoCamera> Cameras { get; } = [];

    public ObservableCollection<string> RecentFiles { get; } = [];

    [RelayCommand]
    private void AddCamera()
    {
        var place = Places[cameraCount % Places.Length];
        cameraCount++;
        Cameras.Add(new EmptyStateDemoCamera(place, $"192.168.1.{100 + cameraCount}", cameraCount % 3 == 0 ? "Offline" : "Online"));
    }

    [RelayCommand]
    private void AddThreeCameras()
    {
        for (var i = 0; i < 3; i++)
        {
            AddCamera();
        }
    }

    [RelayCommand]
    private void RemoveAllCameras()
        => Cameras.Clear();

    [RelayCommand]
    private void ClearSearch()
        => SearchText = string.Empty;

    [RelayCommand]
    private void OpenFile()
    {
        fileCount++;
        RecentFiles.Insert(0, $"Report {fileCount}.xlsx");
    }

    [RelayCommand]
    private void ClearRecentFiles()
        => RecentFiles.Clear();
}