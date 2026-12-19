namespace Atc.Wpf.Controls.Tests.Samples;

/// <summary>
/// The sample viewer reads source files and readmes from the root of the gallery's source tree.
/// </summary>
public sealed class SampleReadmeRootTests : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), "Atc.Wpf.Controls.Tests", Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        try
        {
            Directory.Delete(folder, recursive: true);
        }
        catch (DirectoryNotFoundException)
        {
            // Nothing was made.
        }
    }

    [Fact]
    public void A_gallery_outside_a_sample_folder_finds_the_folder_with_its_solution()
    {
        var root = MakeFolder("repo");
        File.WriteAllText(Path.Combine(root, "Gallery.slnx"), "<Solution />");
        var assembly = MakeAssembly("repo", "apps", "Gallery", "bin", "Debug");

        var found = SampleSourceRoot.Find(assembly);

        Assert.Equal(root, found);
    }

    [Fact]
    public void A_folder_whose_name_starts_with_sample_is_not_taken_for_the_sample_folder()
    {
        var root = MakeFolder("samples-and-demos", "repo");
        Directory.CreateDirectory(Path.Combine(root, ".git"));
        var assembly = MakeAssembly("samples-and-demos", "repo", "src", "Gallery", "bin", "Debug");

        var found = SampleSourceRoot.Find(assembly);

        Assert.Equal(root, found);
    }

    [Fact]
    public void Without_a_solution_the_folder_above_a_sample_folder_is_the_root()
    {
        Assert.SkipWhen(
            SampleSourceRoot.FindSolutionRoot(Path.GetTempPath()) is not null,
            "A folder above the temporary folder has a solution file or a .git folder.");
        var root = MakeFolder("checkout");
        var assembly = MakeAssembly("checkout", "Sample", "Gallery", "bin", "Debug");

        var found = SampleSourceRoot.Find(assembly);

        Assert.Equal(root, found);
    }

    [Fact]
    public void Without_a_solution_or_a_sample_folder_the_assemblys_own_folder_is_the_root()
    {
        Assert.SkipWhen(
            SampleSourceRoot.FindSolutionRoot(Path.GetTempPath()) is not null,
            "A folder above the temporary folder has a solution file or a .git folder.");
        var assembly = MakeAssembly("installed", "Gallery");

        var found = SampleSourceRoot.Find(assembly);

        Assert.Equal(Path.GetDirectoryName(assembly), found);
    }

    /// <summary>
    /// A user's own folder kept in git (their settings files) is not the gallery's source tree when the gallery is
    /// installed below it: a source tree's gallery runs from a build folder (bin) below its root.
    /// </summary>
    [Fact]
    public void A_git_folder_above_an_installed_gallery_is_not_its_root()
    {
        Assert.SkipWhen(
            SampleSourceRoot.FindSolutionRoot(Path.GetTempPath()) is not null,
            "A folder above the temporary folder has a solution file or a .git folder.");
        var home = MakeFolder("home");
        Directory.CreateDirectory(Path.Combine(home, ".git"));
        var assembly = MakeAssembly("home", "AppData", "Gallery");

        var found = SampleSourceRoot.Find(assembly);

        Assert.Equal(Path.GetDirectoryName(assembly), found);
    }

    [Fact]
    public void A_git_folder_above_a_built_gallery_is_its_root()
    {
        var root = MakeFolder("checkout");
        File.WriteAllText(Path.Combine(root, ".git"), "gitdir: elsewhere");
        var assembly = MakeAssembly("checkout", "apps", "Gallery", "bin", "Release", "net10.0-windows");

        var found = SampleSourceRoot.Find(assembly);

        Assert.Equal(root, found);
    }

    private string MakeFolder(params string[] names)
    {
        var path = Path.Combine([folder, .. names]);
        Directory.CreateDirectory(path);
        return path;
    }

    private string MakeAssembly(params string[] names)
    {
        var path = Path.Combine(MakeFolder(names), "Gallery.dll");
        File.WriteAllBytes(path, []);
        return path;
    }
}