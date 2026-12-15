namespace Atc.Wpf.Sample.SamplesWpf.Helpers;

public sealed partial class SelectionHelperViewModel : ViewModelBase
{
    public SelectionHelperViewModel()
    {
        SelectedStations.CollectionChanged += (_, _) => RaisePropertyChanged(nameof(SelectionText));
    }

    public IReadOnlyList<TrainStation> Stations { get; } =
    [
        new("Aarhus H", 7),
        new("Copenhagen Central", 12),
        new("Fredericia", 5),
        new("Odense", 6),
        new("Roskilde", 4),
        new("Vejle", 3),
        new("Aalborg", 3),
    ];

    public ObservableCollection<TrainStation> SelectedStations { get; } = [];

    public string SelectionText
        => SelectedStations.Count == 0
            ? "The view model's list is empty."
            : $"The view model's list holds {SelectedStations.Count}: {string.Join(", ", SelectedStations.Select(s => s.Name))}";

    [RelayCommand]
    private void SelectLargeStations()
    {
        SelectedStations.Clear();

        foreach (var station in Stations.Where(s => s.Tracks >= 4))
        {
            SelectedStations.Add(station);
        }
    }

    [RelayCommand]
    private void ClearSelection()
        => SelectedStations.Clear();
}