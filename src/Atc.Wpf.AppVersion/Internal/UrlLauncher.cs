namespace Atc.Wpf.AppVersion.Internal;

/// <summary>
/// Opens web links in the default browser. Only <c>http</c> and <c>https</c> links are opened.
/// </summary>
internal static class UrlLauncher
{
    /// <summary>
    /// Gets or sets the action that opens a link; tests replace it.
    /// </summary>
    internal static Action<Uri> Open { get; set; } = OpenInBrowser;

    public static bool TryOpen(Uri? uri)
    {
        if (uri is null ||
            !uri.IsAbsoluteUri ||
            (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
        {
            return false;
        }

        Open(uri);
        return true;
    }

    private static void OpenInBrowser(Uri uri)
    {
        using var process = Process.Start(new ProcessStartInfo(uri.AbsoluteUri)
        {
            UseShellExecute = true,
        });
    }
}