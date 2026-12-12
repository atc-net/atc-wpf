namespace Atc.Wpf.Controls.Sample;

/// <summary>
/// How <see cref="SampleMarkdownRenderer"/> renders a readme: the theme mode the code is coloured for, the folder
/// relative links and pictures are found from, the document's style and what a clicked link does.
/// </summary>
internal sealed class SampleMarkdownOptions
{
    /// <summary>Gets the theme mode the code blocks are coloured for.</summary>
    public ThemeMode ThemeMode { get; init; } = ThemeMode.Light;

    /// <summary>Gets the folder of the readme: relative links and pictures are found from it.</summary>
    public string? BaseFolder { get; init; }

    /// <summary>Gets the style of the document; its resources dress the parts by their tags.</summary>
    public Style? DocumentStyle { get; init; }

    /// <summary>Gets what a clicked web link does; the default opens it in the browser.</summary>
    public Action<Uri> OpenWebLink { get; init; } = OpenInBrowser;

    /// <summary>Gets what a clicked link to another readme does, with the readme's path and the heading's anchor.</summary>
    public Action<string, string?> OpenMarkdownFile { get; init; } = static (_, _) => { };

    /// <summary>Gets how a link to a heading of the same readme brings the heading into view.</summary>
    public Action<FrameworkContentElement> ScrollTo { get; init; } = static element => element.BringIntoView();

    private static void OpenInBrowser(Uri uri)
    {
        try
        {
            Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true })?.Dispose();
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        {
            Trace.TraceWarning($"The link {uri.AbsoluteUri} could not be opened: {ex.Message}");
        }
    }
}