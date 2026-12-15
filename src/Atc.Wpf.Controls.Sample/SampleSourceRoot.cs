namespace Atc.Wpf.Controls.Sample;

/// <summary>
/// Finds the root of a sample gallery's source tree, where the viewer looks for source files and readmes: the nearest
/// folder above the gallery's assembly with a solution file (<c>.sln</c> or <c>.slnx</c>), or with a <c>.git</c> folder
/// when the assembly runs from a build folder (<c>bin</c>) below it; else the folder that holds a folder named
/// <c>sample</c> on the way up; else the assembly's own folder.
/// </summary>
/// <remarks>
/// A <c>.git</c> folder alone also marks a user's own folder kept in git, such as their settings files; a gallery
/// installed below it is not running from its source tree, so it is not taken for one.
/// </remarks>
internal static class SampleSourceRoot
{
    private const string SampleFolderName = "sample";
    private const string BuildFolderName = "bin";

    /// <summary>
    /// Finds the root of the source tree for a gallery's assembly.
    /// </summary>
    /// <param name="assemblyLocation">The full path of the gallery's assembly.</param>
    /// <returns>The full path of the root folder.</returns>
    public static string Find(string assemblyLocation)
    {
        ArgumentException.ThrowIfNullOrEmpty(assemblyLocation);

        var assemblyFolder = Path.GetDirectoryName(Path.GetFullPath(assemblyLocation)) ?? assemblyLocation;

        if (FindSolutionRoot(assemblyFolder) is { } solutionRoot)
        {
            return solutionRoot;
        }

        for (var folder = new DirectoryInfo(assemblyFolder); folder.Parent is not null; folder = folder.Parent)
        {
            if (SampleFolderName.Equals(folder.Name, StringComparison.OrdinalIgnoreCase))
            {
                return folder.Parent.FullName;
            }
        }

        return assemblyFolder;
    }

    /// <summary>
    /// Finds the nearest folder at or above a folder with a solution file, or with a <c>.git</c> folder (or file, in a
    /// worktree) when a <c>bin</c> folder lies between it and the start folder.
    /// </summary>
    /// <param name="startFolder">The folder to start from.</param>
    /// <returns>The full path of that folder; <see langword="null"/> when there is none.</returns>
    public static string? FindSolutionRoot(string startFolder)
    {
        ArgumentException.ThrowIfNullOrEmpty(startFolder);

        var passedBuildFolder = false;

        for (var folder = new DirectoryInfo(Path.GetFullPath(startFolder)); folder is not null; folder = folder.Parent)
        {
            if (HasSolutionFile(folder) ||
                (passedBuildFolder && HasGitFolder(folder)))
            {
                return folder.FullName;
            }

            passedBuildFolder |= BuildFolderName.Equals(folder.Name, StringComparison.OrdinalIgnoreCase);
        }

        return null;
    }

    private static bool HasSolutionFile(DirectoryInfo folder)
        => Try(() => folder.Exists &&
                     (folder.EnumerateFiles("*.sln").Any() ||
                      folder.EnumerateFiles("*.slnx").Any()));

    private static bool HasGitFolder(DirectoryInfo folder)
        => Try(() => Directory.Exists(Path.Combine(folder.FullName, ".git")) ||
                     File.Exists(Path.Combine(folder.FullName, ".git")));

    private static bool Try(Func<bool> check)
    {
        try
        {
            return check();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            return false;
        }
    }
}