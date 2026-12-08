namespace Atc.Wpf.Testing;

/// <summary>
/// The root folder of the repository the tests run in: the nearest folder above the test binaries
/// that holds a solution file (<c>.sln</c> or <c>.slnx</c>) or a <c>.git</c> folder.
/// </summary>
/// <remarks>
/// Tests that check source files (such as <see cref="Xaml.XamlRules"/>) name their folders from here, so they
/// work wherever the repository is checked out.
/// </remarks>
public static class RepositoryRoot
{
    private static readonly Lazy<string?> Found = new(
        () => Find(AppContext.BaseDirectory),
        LazyThreadSafetyMode.ExecutionAndPublication);

    /// <summary>
    /// Gets the full path of the repository root.
    /// </summary>
    /// <exception cref="InvalidOperationException">No folder above the test binaries is a repository root.</exception>
    public static string Path
        => Found.Value
           ?? throw new InvalidOperationException(
               $"No folder above '{AppContext.BaseDirectory}' has a solution file (.sln or .slnx) or a .git folder.");

    /// <summary>
    /// Combines the repository root with a path relative to it.
    /// </summary>
    /// <param name="relativePath">The path relative to the repository root, with / or \ between folders.</param>
    /// <returns>The full path.</returns>
    /// <exception cref="InvalidOperationException">No folder above the test binaries is a repository root.</exception>
    public static string Combine(string relativePath)
    {
        ArgumentNullException.ThrowIfNull(relativePath);

        return System.IO.Path.GetFullPath(System.IO.Path.Combine(Path, relativePath));
    }

    /// <summary>
    /// Finds the repository root at or above a folder.
    /// </summary>
    /// <param name="startFolder">The folder to start from.</param>
    /// <returns>The full path of the nearest folder with a solution file or a <c>.git</c> folder; <see langword="null"/> when there is none.</returns>
    public static string? Find(string startFolder)
    {
        ArgumentException.ThrowIfNullOrEmpty(startFolder);

        for (var folder = new DirectoryInfo(startFolder); folder is not null; folder = folder.Parent)
        {
            if (IsRoot(folder))
            {
                return folder.FullName;
            }
        }

        return null;
    }

    internal static string? TryGetPath()
        => Found.Value;

    private static bool IsRoot(DirectoryInfo folder)
    {
        if (!folder.Exists)
        {
            return false;
        }

        return folder.EnumerateFiles("*.sln").Any() ||
               folder.EnumerateFiles("*.slnx").Any() ||
               Directory.Exists(System.IO.Path.Combine(folder.FullName, ".git")) ||
               File.Exists(System.IO.Path.Combine(folder.FullName, ".git"));
    }
}