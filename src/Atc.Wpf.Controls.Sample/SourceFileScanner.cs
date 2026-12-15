namespace Atc.Wpf.Controls.Sample;

/// <summary>
/// Finds source files under a folder without entering build output (<c>bin</c>, <c>obj</c>), tool folders
/// (<c>node_modules</c>, <c>TestResults</c>, <c>BenchmarkDotNet.Artifacts</c>) or dot folders (<c>.git</c>,
/// <c>.vs</c>, …). Those hold most of the files in a repo, so skipping them keeps a scan fast.
/// </summary>
internal static class SourceFileScanner
{
    private static readonly HashSet<string> SkippedFolderNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "bin",
        "obj",
        "node_modules",
        "TestResults",
        "BenchmarkDotNet.Artifacts",
    };

    /// <summary>Gets the files under a folder that match a pattern, skipping build output, tool and dot folders.</summary>
    /// <param name="root">The folder to search.</param>
    /// <param name="searchPattern">The file name pattern, e.g. <c>*.md</c>.</param>
    /// <returns>The full paths of the files; none when the folder does not exist.</returns>
    public static IEnumerable<string> EnumerateFiles(
        string root,
        string searchPattern)
        => EnumerateFolders(root).SelectMany(folder => SafeEnumerate(() => Directory.EnumerateFiles(folder, searchPattern)));

    /// <summary>Gets the folder and every folder under it that a scan enters.</summary>
    /// <param name="root">The folder to start in.</param>
    /// <returns>The full paths of the folders; none when the folder does not exist.</returns>
    public static IEnumerable<string> EnumerateFolders(string root)
    {
        if (!Directory.Exists(root))
        {
            yield break;
        }

        var pending = new Stack<string>();
        pending.Push(root);

        while (pending.Count > 0)
        {
            var folder = pending.Pop();
            yield return folder;

            foreach (var child in SafeEnumerate(() => Directory.EnumerateDirectories(folder)))
            {
                if (!IsSkipped(Path.GetFileName(child)))
                {
                    pending.Push(child);
                }
            }
        }
    }

    private static bool IsSkipped(string folderName)
        => folderName.StartsWith('.') ||
           SkippedFolderNames.Contains(folderName);

    /// <summary>
    /// A folder that cannot be read (no access, removed meanwhile) is left out instead of ending the scan.
    /// </summary>
    private static List<string> SafeEnumerate(
        Func<IEnumerable<string>> enumerate)
    {
        try
        {
            return enumerate().ToList();
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            return [];
        }
    }
}