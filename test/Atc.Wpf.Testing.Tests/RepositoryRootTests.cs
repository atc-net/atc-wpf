namespace Atc.Wpf.Testing.Tests;

public sealed class RepositoryRootTests
{
    [Fact]
    public void The_root_is_the_folder_with_the_solution()
    {
        Assert.True(File.Exists(System.IO.Path.Combine(RepositoryRoot.Path, "Atc.Wpf.slnx")));
        Assert.True(Directory.Exists(RepositoryRoot.Combine("src/Atc.Wpf.Testing")));
        Assert.Equal(System.IO.Path.Combine(RepositoryRoot.Path, "src", "Atc.Wpf"), RepositoryRoot.Combine("src/Atc.Wpf"));
    }

    [Fact]
    public void A_root_is_found_by_a_solution_file_or_a_git_folder()
    {
        var top = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "atc-repository-root", Guid.NewGuid().ToString("N"));
        var withSolution = System.IO.Path.Combine(top, "app");
        var withGit = System.IO.Path.Combine(top, "lib");

        try
        {
            Directory.CreateDirectory(System.IO.Path.Combine(withSolution, "src", "views"));
            File.WriteAllText(System.IO.Path.Combine(withSolution, "App.sln"), string.Empty);
            Directory.CreateDirectory(System.IO.Path.Combine(withGit, ".git"));
            Directory.CreateDirectory(System.IO.Path.Combine(withGit, "test"));

            Assert.Equal(withSolution, RepositoryRoot.Find(System.IO.Path.Combine(withSolution, "src", "views")));
            Assert.Equal(withGit, RepositoryRoot.Find(System.IO.Path.Combine(withGit, "test")));
        }
        finally
        {
            Directory.Delete(top, recursive: true);
        }
    }
}