namespace Atc.Wpf.Sample.SamplesWpfControls.DataDisplay;

public partial class SparklineDemoViewModel : ViewModelBase
{
    private static readonly string[] Places = ["Front door", "Garage", "Garden", "Driveway", "Back yard", "Hallway", "Shed"];
    private int hour;

    [ObservableProperty]
    private ValueScale scale = ValueScale.SquareRoot;

    [ObservableProperty]
    private double highlightThreshold = 20;

    [ObservableProperty]
    private double barSpacing = 1;

    public SparklineDemoViewModel()
    {
        for (var row = 0; row < 300; row++)
        {
            Cameras.Add(new SparklineDemoCamera(
                $"{Places[row % Places.Length]} {(row / Places.Length) + 1}",
                Enumerable.Range(0, 24).Select(h => Level(row, h))));
        }

        hour = 24;
    }

    public IReadOnlyList<ValueScale> Scales { get; } = Enum.GetValues<ValueScale>();

    public ObservableCollection<SparklineDemoCamera> Cameras { get; } = [];

    public IReadOnlyList<double?> TemperaturesWithGaps { get; } = [12.5, 13, 14.2, null, null, 15.8, 17.1, 18, 17.4, double.NaN, 15, 13.6];

    public IReadOnlyList<decimal> SalesPerDay { get; } = [1200m, 950m, 1430m, 2210m, 1980m, 3050m, 2870m, 640m, 1720m, 2400m];

    public IReadOnlyList<int> ThousandValues { get; } = Enumerable.Range(0, 1000).Select(i => i % 97 == 0 ? 100 : (i * 7) % 30).ToArray();

    /// <summary>
    /// A busy hour per row, quieter around it, and a little noise: the same picture every time.
    /// </summary>
    private static int Level(
        int row,
        int hourOfDay)
    {
        var peak = (row * 5) % 24;
        var distance = System.Math.Min(System.Math.Abs(hourOfDay - peak), 24 - System.Math.Abs(hourOfDay - peak));
        var busy = System.Math.Max(0, 90 - (distance * 25));
        var noise = ((row * 37) + (hourOfDay * 11)) % 9;
        return System.Math.Min(100, busy + noise);
    }

    [RelayCommand]
    private void NextHour()
    {
        // The first rows get a new hour: the oldest value goes, the new one comes, and only their sparklines redraw.
        for (var row = 0; row < 5; row++)
        {
            var levels = Cameras[row].ActivityLevels;
            levels.RemoveAt(0);
            levels.Add(Level(row, hour % 24));
        }

        hour++;
    }
}