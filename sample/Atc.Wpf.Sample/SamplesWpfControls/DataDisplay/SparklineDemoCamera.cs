namespace Atc.Wpf.Sample.SamplesWpfControls.DataDisplay;

public sealed class SparklineDemoCamera(
    string name,
    IEnumerable<int> activityLevels)
{
    public string Name { get; } = name;

    public ObservableCollection<int> ActivityLevels { get; } = new(activityLevels);

    public int Recordings => ActivityLevels.Count(level => level >= 20);
}