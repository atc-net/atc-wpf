namespace Atc.Wpf.AppVersion.Tests;

/// <summary>
/// Release JSON recorded from the GitHub releases of the consumer applications.
/// </summary>
internal static class TestDataFiles
{
    public static string GetPath(string fileName)
        => Path.Combine(AppContext.BaseDirectory, "TestData", fileName);

    public static string Read(string fileName)
        => File.ReadAllText(GetPath(fileName));
}