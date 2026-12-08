namespace Atc.Wpf.Sample.SamplesWpfControls.Pickers;

/// <summary>
/// The recent folders and files of the picker samples, kept in the sample app's data folder.
/// </summary>
public static class SampleRecentStores
{
    private static readonly string DataFolder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Atc.Wpf.Sample");

    public static RecentItemsStore Folders { get; } = new(Path.Combine(DataFolder, "recent-folders.json"), capacity: 5);

    public static RecentItemsStore Files { get; } = new(Path.Combine(DataFolder, "recent-files.json"), capacity: 5);
}