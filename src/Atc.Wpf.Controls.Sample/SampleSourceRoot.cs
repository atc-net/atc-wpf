namespace Atc.Wpf.Controls.Sample;

/// <summary>
/// Finds the root of a sample gallery's source tree, where the viewer looks for source files and readmes: the nearest
/// folder above the gallery's assembly with a solution file (<c>.sln</c> or <c>.slnx</c>) or a <c>.git</c> folder;
/// else the folder that holds a folder named <c>sample</c> on the way up; else the assembly's own folder.
/// </summary>
internal static class SampleSourceRoot
{
    private const string SampleFolderName = "sample";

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
    /// Finds the nearest folder at or above a folder with a solution file or a <c>.git</c> folder (or file, in a worktree).
    /// </summary>
    /// <param name="startFolder">The folder to start from.</param>
    /// <returns>The full path of that folder; <see langword="null"/> when there is none.</returns>
    public static string? FindSolutionRoot(string startFolder)
    {
        ArgumentException.ThrowIfNullOrEmpty(startFolder);

        for (var folder = new DirectoryInfo(startFolder); folder is not null; folder = folder.Parent)
        {
            if (IsSolutionRoot(folder))
            {
                return folder.FullName;
            }
        }

        return null;
    }

    private static bool IsSolutionRoot(DirectoryInfo folder)
    {
        try
        {
            return folder.Exists &&
                   (folder.EnumerateFiles("*.sln").Any() ||
                    folder.EnumerateFiles("*.slnx").Any() ||
                    Directory.Exists(Path.Combine(folder.FullName, ".git")) ||
                    File.Exists(Path.Combine(folder.FullName, ".git")));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            return false;
        }
    }
}