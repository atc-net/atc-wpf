namespace Atc.Wpf.Controls.Sample;

/// <summary>
/// Where a link in a readme leads: a web page, another readme next to it (with a heading's anchor) or a heading of the
/// same readme. Any other link, such as a local program or a script, is not followed.
/// </summary>
internal sealed class SampleMarkdownLink
{
    private SampleMarkdownLink(
        Uri? webUri,
        string? markdownFile,
        string? anchor)
    {
        WebUri = webUri;
        MarkdownFile = markdownFile;
        Anchor = anchor;
    }

    /// <summary>Gets the web page (http or https).</summary>
    public Uri? WebUri { get; }

    /// <summary>Gets the full path of the readme the link leads to.</summary>
    public string? MarkdownFile { get; }

    /// <summary>Gets the anchor of the heading the link leads to.</summary>
    public string? Anchor { get; }

    /// <summary>Gets the text that tells where the link leads.</summary>
    public string Description
        => WebUri?.AbsoluteUri ?? MarkdownFile ?? "#" + Anchor;

    /// <summary>
    /// Resolves a link of a readme in <paramref name="baseFolder"/>.
    /// </summary>
    /// <param name="url">The link.</param>
    /// <param name="baseFolder">The readme's folder, or <see langword="null"/> when relative links can't be followed.</param>
    /// <returns>Where the link leads, or <see langword="null"/> when it is not followed.</returns>
    public static SampleMarkdownLink? Resolve(
        string? url,
        string? baseFolder)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return null;
        }

        if (url.StartsWith('#'))
        {
            return url.Length > 1
                ? new SampleMarkdownLink(webUri: null, markdownFile: null, Uri.UnescapeDataString(url[1..]))
                : null;
        }

        if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            return uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps
                ? new SampleMarkdownLink(uri, markdownFile: null, anchor: null)
                : null;
        }

        var hashIndex = url.IndexOf('#', StringComparison.Ordinal);
        var path = hashIndex < 0 ? url : url[..hashIndex];
        var anchor = hashIndex < 0 || hashIndex == url.Length - 1 ? null : Uri.UnescapeDataString(url[(hashIndex + 1)..]);
        var file = ResolveLocalFile(path, baseFolder);

        if (file is null ||
            !string.Equals(Path.GetExtension(file), ".md", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return new SampleMarkdownLink(webUri: null, file, anchor);
    }

    /// <summary>
    /// Resolves a relative path of a readme in <paramref name="baseFolder"/> to a file that exists.
    /// </summary>
    /// <param name="relativePath">The path, with forward slashes and escapes as in markdown.</param>
    /// <param name="baseFolder">The readme's folder.</param>
    /// <returns>The file's full path, or <see langword="null"/> when there is no such file.</returns>
    public static string? ResolveLocalFile(
        string? relativePath,
        string? baseFolder)
    {
        if (string.IsNullOrWhiteSpace(relativePath) ||
            string.IsNullOrWhiteSpace(baseFolder) ||
            Uri.TryCreate(relativePath, UriKind.Absolute, out _) ||
            Path.IsPathRooted(relativePath))
        {
            return null;
        }

        try
        {
            var path = Path.GetFullPath(
                Path.Combine(
                    baseFolder,
                    Uri.UnescapeDataString(relativePath).Replace('/', Path.DirectorySeparatorChar)));
            return File.Exists(path) ? path : null;
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException or UriFormatException)
        {
            return null;
        }
    }
}