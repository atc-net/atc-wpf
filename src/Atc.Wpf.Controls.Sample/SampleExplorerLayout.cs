namespace Atc.Wpf.Controls.Sample;

/// <summary>
/// The remembered layout of a <see cref="SampleExplorer"/>'s sample list: collapsed or expanded, and its width.
/// Reading or writing it never fails the app: a missing, unreadable or broken file counts as no layout.
/// </summary>
/// <param name="IsNavigationExpanded">Whether the sample list is expanded.</param>
/// <param name="NavigationWidth">The width of the expanded sample list.</param>
internal sealed record SampleExplorerLayout(
    bool IsNavigationExpanded,
    double NavigationWidth)
{
    /// <summary>
    /// Reads a layout.
    /// </summary>
    /// <param name="path">The JSON file; <see langword="null"/> for none.</param>
    /// <returns>The layout, or <see langword="null"/> when there is none that can be read.</returns>
    public static SampleExplorerLayout? Load(string? path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return null;
        }

        try
        {
            return File.Exists(path)
                ? System.Text.Json.JsonSerializer.Deserialize<SampleExplorerLayout>(File.ReadAllText(path))
                : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
        {
            return null;
        }
    }

    /// <summary>
    /// Writes a layout (best effort).
    /// </summary>
    /// <param name="path">The JSON file; <see langword="null"/> writes nothing.</param>
    /// <param name="layout">The layout.</param>
    public static void Save(
        string? path,
        SampleExplorerLayout layout)
    {
        if (string.IsNullOrEmpty(path))
        {
            return;
        }

        try
        {
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(path, System.Text.Json.JsonSerializer.Serialize(layout));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Remembering the layout is best effort.
        }
    }
}