namespace Atc.Wpf.Controls.Tests.Sample;

/// <summary>
/// The first sample selected used to freeze the app: the readme search walked every file under the repo, about
/// 59,000 of them, mostly in bin and obj. The scanner never enters build output, tool or dot folders.
/// </summary>
public sealed class SourceFileScannerTests : IDisposable
{
    private readonly DirectoryInfo root = Directory.CreateDirectory(
        Path.Combine(Path.GetTempPath(), "atc-source-scan-" + Guid.NewGuid().ToString("N")));

    public void Dispose()
        => root.Delete(recursive: true);

    [Fact]
    public void EnumerateFiles_FindsMatchingFilesInSourceFolders()
    {
        Write("Readme.md");
        Write(@"src\Controls\Badge_Readme.md");
        Write(@"src\Controls\Badge.cs");

        var files = SourceFileScanner.EnumerateFiles(root.FullName, "*.md")
            .Select(x => Path.GetRelativePath(root.FullName, x))
            .Order(StringComparer.Ordinal);

        Assert.Equal([@"Readme.md", @"src\Controls\Badge_Readme.md"], files, StringComparer.Ordinal);
    }

    [Theory]
    [InlineData("bin")]
    [InlineData("obj")]
    [InlineData("BIN")]
    [InlineData("node_modules")]
    [InlineData("TestResults")]
    [InlineData("BenchmarkDotNet.Artifacts")]
    [InlineData(".git")]
    [InlineData(".vs")]
    [InlineData(".claude")]
    public void EnumerateFolders_NeverEntersSkippedFolders(string skipped)
    {
        Write($@"src\{skipped}\Debug\Hidden_Readme.md");
        Write($@"{skipped}\Hidden_Readme.md");
        Write(@"src\Shown_Readme.md");

        var folders = SourceFileScanner.EnumerateFolders(root.FullName).ToList();

        Assert.DoesNotContain(folders, x => x.Contains(skipped, StringComparison.OrdinalIgnoreCase));
        Assert.Contains(Path.Combine(root.FullName, "src"), folders, StringComparer.OrdinalIgnoreCase);
        Assert.Equal(
            [Path.Combine(root.FullName, "src", "Shown_Readme.md")],
            SourceFileScanner.EnumerateFiles(root.FullName, "*.md"),
            StringComparer.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("binaries")]
    [InlineData("objects")]
    [InlineData("Docs")]
    public void EnumerateFolders_EntersFoldersThatOnlyLookLikeSkippedOnes(
        string folder)
    {
        Write($@"{folder}\Shown_Readme.md");

        Assert.Single(SourceFileScanner.EnumerateFiles(root.FullName, "*.md"));
    }

    [Fact]
    public void EnumerateFiles_OfAMissingFolder_IsEmpty()
        => Assert.Empty(SourceFileScanner.EnumerateFiles(Path.Combine(root.FullName, "missing"), "*.md"));

    private void Write(string relativePath)
    {
        var path = Path.Combine(root.FullName, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, "x");
    }
}