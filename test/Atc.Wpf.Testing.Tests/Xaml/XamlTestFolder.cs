namespace Atc.Wpf.Testing.Tests.Xaml;

/// <summary>
/// A temporary folder of small XAML files for one test.
/// </summary>
internal sealed class XamlTestFolder : IDisposable
{
    public const string Presentation = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
    public const string XamlNamespace = "http://schemas.microsoft.com/winfx/2006/xaml";
    public const string Translations = "https://github.com/atc-net/atc-wpf/tree/main/schemas/translations";

    public XamlTestFolder()
    {
        Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "atc-xaml-rules", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path);
    }

    public string Path { get; }

    public IReadOnlyList<string> Folders => [Path];

    /// <summary>
    /// Writes a view: the body goes inside a UserControl that maps the WPF, x:, d:, mc: and atcTranslation prefixes.
    /// </summary>
    /// <param name="relativePath">The file in the folder.</param>
    /// <param name="body">The view's content; it starts on line 8.</param>
    /// <param name="className">The view's x:Class, if any.</param>
    /// <returns>The file's full path.</returns>
    public string View(
        string relativePath,
        string body,
        string? className = null)
        => Write(
            relativePath,
            $"""
             <UserControl xmlns="{Presentation}"
                          xmlns:x="{XamlNamespace}"
                          xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
                          xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
                          xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"
                          xmlns:atcTranslation="{Translations}"
                          mc:Ignorable="d"{(className is null ? string.Empty : $" x:Class=\"{className}\"")}>
             {body}
             </UserControl>
             """);

    public string Write(
        string relativePath,
        string content)
    {
        var file = System.IO.Path.Combine(Path, relativePath);
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(file)!);
        File.WriteAllText(file, content);
        return file;
    }

    public void Dispose()
    {
        try
        {
            Directory.Delete(Path, recursive: true);
        }
        catch (IOException)
        {
            // A file still open by a virus scanner; the temp folder is cleaned up later.
        }
        catch (UnauthorizedAccessException)
        {
            // Same.
        }
    }
}