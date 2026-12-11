namespace Atc.Wpf.AppVersion.Internal;

/// <summary>
/// The HTTP connections the package's own clients share, and which web addresses it reads from.
/// </summary>
internal static class AppVersionHttp
{
    private static readonly Lazy<SocketsHttpHandler> SharedHandler = new(
        () => new SocketsHttpHandler
        {
            // An app that checks on an interval for weeks picks up DNS changes (a moved CDN, a new server).
            PooledConnectionLifetime = TimeSpan.FromMinutes(5),
        });

    /// <summary>
    /// Gets the handler the package's own clients share: connections are pooled, and renewed every few minutes.
    /// </summary>
    public static SocketsHttpHandler Handler => SharedHandler.Value;

    /// <summary>
    /// Creates a client on the shared handler; disposing it leaves the handler alone.
    /// </summary>
    /// <param name="timeout">How long a request may take.</param>
    /// <returns>The client.</returns>
    public static HttpClient CreateClient(TimeSpan timeout)
        => new(Handler, disposeHandler: false)
        {
            Timeout = timeout,
        };

    /// <summary>
    /// Tells whether an address is a web link: absolute, <c>http</c> or <c>https</c>. Such links may be opened in the
    /// browser, where the user sees where they lead.
    /// </summary>
    /// <param name="uri">The address.</param>
    /// <returns><see langword="true"/> for a web link.</returns>
    public static bool IsWebLink([NotNullWhen(true)] Uri? uri)
        => uri is not null &&
           uri.IsAbsoluteUri &&
           (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp);

    /// <summary>
    /// Tells whether the package may read releases or an installer from an address: <c>https</c>, or plain
    /// <c>http</c> only from this computer (tests and local servers), since what is read there ends up being run.
    /// </summary>
    /// <param name="uri">The address.</param>
    /// <returns><see langword="true"/> when it may be read.</returns>
    public static bool IsTrustedSource([NotNullWhen(true)] Uri? uri)
        => IsWebLink(uri) &&
           (uri.Scheme == Uri.UriSchemeHttps || uri.IsLoopback);
}